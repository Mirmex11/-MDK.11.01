using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Data
{
    public class OrderRepository
    {
        private const string SelectOrdersSql = @"
SELECT o.OrderId,
       o.OrderDate,
       u.LastName,
       u.FirstName,
       u.MiddleName,
       COALESCE(SUM(oi.Quantity), 0) AS PairCount,
       COALESCE(SUM(oi.Quantity * oi.UnitPrice), 0) AS TotalAmount
FROM dbo.Orders AS o
INNER JOIN dbo.Users AS u ON u.UserId = o.UserId
LEFT JOIN dbo.OrderItems AS oi ON oi.OrderId = o.OrderId
GROUP BY o.OrderId, o.OrderDate, u.LastName, u.FirstName, u.MiddleName
ORDER BY o.OrderDate DESC, o.OrderId DESC";

        private const string SelectOrderItemsSql = @"
SELECT oi.OrderItemId,
       oi.StockItemId,
       p.ProductName,
       m.ManufacturerName,
       z.SizeValue,
       oi.Quantity,
       oi.UnitPrice
FROM dbo.OrderItems AS oi
INNER JOIN dbo.StockItems AS si ON si.StockItemId = oi.StockItemId
INNER JOIN dbo.Products AS p ON p.ProductId = si.ProductId
INNER JOIN dbo.Manufacturers AS m ON m.ManufacturerId = p.ManufacturerId
INNER JOIN dbo.Sizes AS z ON z.SizeId = si.SizeId
WHERE oi.OrderId = @OrderId
ORDER BY oi.OrderItemId";

        // Условие по количеству не даёт двум одновременным заказам увести остаток в минус.
        private const string ReserveStockSql = @"
UPDATE dbo.StockItems
SET Quantity = Quantity - @Quantity
WHERE StockItemId = @StockItemId
  AND Quantity >= @Quantity";

        private const string ReturnStockSql = @"
UPDATE dbo.StockItems
SET Quantity = Quantity + @Quantity
WHERE StockItemId = @StockItemId";

        private const string InsertOrderSql = @"
INSERT INTO dbo.Orders (OrderDate, UserId) VALUES (@OrderDate, @UserId);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

        private const string InsertOrderItemSql = @"
INSERT INTO dbo.OrderItems (OrderId, StockItemId, Quantity, UnitPrice)
VALUES (@OrderId, @StockItemId, @Quantity, @UnitPrice)";

        public List<OrderSummary> GetOrders()
        {
            return Database.Execute(connection =>
            {
                using (DbCommand command = Database.CreateCommand(connection, null, SelectOrdersSql))
                {
                    List<OrderSummary> orders = new List<OrderSummary>();

                    using (DbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new OrderSummary
                            {
                                Id = Convert.ToInt32(reader["OrderId"]),
                                OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                                CustomerFullName = string.Join(
                                    " ",
                                    reader["LastName"],
                                    reader["FirstName"],
                                    reader["MiddleName"]).Trim(),
                                PairCount = Convert.ToInt32(reader["PairCount"]),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"])
                            });
                        }
                    }

                    return orders;
                }
            });
        }

        public List<OrderItem> GetOrderItems(int orderId)
        {
            return Database.Execute(connection => ReadOrderItems(connection, null, orderId));
        }

        public int CreateOrder(int customerId, DateTime orderDate, IReadOnlyList<CartItem> items)
        {
            if (items.Count == 0)
            {
                throw new OrderProcessingException("Заказ пуст. Добавьте хотя бы одну товарную позицию из каталога.");
            }

            return Database.ExecuteInTransaction((connection, transaction) =>
            {
                int orderId = InsertOrder(connection, transaction, customerId, orderDate);

                foreach (CartItem item in items)
                {
                    ReserveStock(connection, transaction, item);
                    InsertOrderItem(connection, transaction, orderId, item);
                }

                return orderId;
            });
        }

        public void UpdateOrder(int orderId, DateTime orderDate, IReadOnlyCollection<int> removedItemIds)
        {
            Database.ExecuteInTransaction((connection, transaction) =>
            {
                List<OrderItem> items = ReadOrderItems(connection, transaction, orderId);
                List<OrderItem> removedItems = items.Where(item => removedItemIds.Contains(item.Id)).ToList();

                if (items.Count == 0)
                {
                    throw new OrderProcessingException("Заказ уже удалён другим пользователем. Обновите список заказов.");
                }

                if (removedItems.Count == items.Count)
                {
                    throw new OrderProcessingException(
                        "В заказе должна остаться хотя бы одна позиция. Чтобы убрать всё, удалите заказ целиком.");
                }

                using (DbCommand command = Database.CreateCommand(
                    connection,
                    transaction,
                    "UPDATE dbo.Orders SET OrderDate = @OrderDate WHERE OrderId = @OrderId"))
                {
                    Database.AddParameter(command, "@OrderDate", orderDate.Date);
                    Database.AddParameter(command, "@OrderId", orderId);
                    command.ExecuteNonQuery();
                }

                foreach (OrderItem item in removedItems)
                {
                    ReturnStock(connection, transaction, item);
                    DeleteById(connection, transaction, "DELETE FROM dbo.OrderItems WHERE OrderItemId = @Id", item.Id);
                }

                return removedItems.Count;
            });
        }

        public void DeleteOrder(int orderId)
        {
            Database.ExecuteInTransaction((connection, transaction) =>
            {
                foreach (OrderItem item in ReadOrderItems(connection, transaction, orderId))
                {
                    ReturnStock(connection, transaction, item);
                }

                // Позиции заказа удаляет каскадное правило внешнего ключа FK_OrderItems_Orders.
                int deletedCount = DeleteById(
                    connection,
                    transaction,
                    "DELETE FROM dbo.Orders WHERE OrderId = @Id",
                    orderId);

                // Исключение отменяет транзакцию, поэтому пары не вернутся на остаток дважды.
                if (deletedCount == 0)
                {
                    throw new OrderProcessingException("Заказ уже удалён другим пользователем. Список заказов будет обновлён.");
                }

                return deletedCount;
            });
        }

        private static List<OrderItem> ReadOrderItems(DbConnection connection, DbTransaction transaction, int orderId)
        {
            using (DbCommand command = Database.CreateCommand(connection, transaction, SelectOrderItemsSql))
            {
                Database.AddParameter(command, "@OrderId", orderId);
                List<OrderItem> items = new List<OrderItem>();

                using (DbDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new OrderItem
                        {
                            Id = Convert.ToInt32(reader["OrderItemId"]),
                            StockItemId = Convert.ToInt32(reader["StockItemId"]),
                            ProductName = Convert.ToString(reader["ProductName"]),
                            ManufacturerName = Convert.ToString(reader["ManufacturerName"]),
                            Size = Convert.ToDecimal(reader["SizeValue"]),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            UnitPrice = Convert.ToDecimal(reader["UnitPrice"])
                        });
                    }
                }

                return items;
            }
        }

        private static int InsertOrder(
            DbConnection connection,
            DbTransaction transaction,
            int customerId,
            DateTime orderDate)
        {
            using (DbCommand command = Database.CreateCommand(connection, transaction, InsertOrderSql))
            {
                Database.AddParameter(command, "@OrderDate", orderDate.Date);
                Database.AddParameter(command, "@UserId", customerId);
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private static void InsertOrderItem(
            DbConnection connection,
            DbTransaction transaction,
            int orderId,
            CartItem item)
        {
            using (DbCommand command = Database.CreateCommand(connection, transaction, InsertOrderItemSql))
            {
                Database.AddParameter(command, "@OrderId", orderId);
                Database.AddParameter(command, "@StockItemId", item.StockItemId);
                Database.AddParameter(command, "@Quantity", item.Quantity);
                Database.AddParameter(command, "@UnitPrice", item.UnitPrice);
                command.ExecuteNonQuery();
            }
        }

        private static void ReserveStock(DbConnection connection, DbTransaction transaction, CartItem item)
        {
            if (ChangeStock(connection, transaction, ReserveStockSql, item) == 0)
            {
                throw new OrderProcessingException(string.Format(
                    "Товар «{0}», размер {1}: запрошено пар {2}, но на складе их уже меньше. Возможно, их заказал другой клиент.\n\n" +
                    "Заказ не оформлен. Уменьшите количество или удалите эту позицию.",
                    item.ProductName,
                    item.SizeText,
                    item.Quantity));
            }
        }

        private static void ReturnStock(DbConnection connection, DbTransaction transaction, OrderItem item)
        {
            ChangeStock(connection, transaction, ReturnStockSql, item);
        }

        private static int ChangeStock(
            DbConnection connection,
            DbTransaction transaction,
            string commandText,
            OrderItem item)
        {
            using (DbCommand command = Database.CreateCommand(connection, transaction, commandText))
            {
                Database.AddParameter(command, "@StockItemId", item.StockItemId);
                Database.AddParameter(command, "@Quantity", item.Quantity);
                return command.ExecuteNonQuery();
            }
        }

        private static int DeleteById(DbConnection connection, DbTransaction transaction, string commandText, int id)
        {
            using (DbCommand command = Database.CreateCommand(connection, transaction, commandText))
            {
                Database.AddParameter(command, "@Id", id);
                return command.ExecuteNonQuery();
            }
        }
    }
}
