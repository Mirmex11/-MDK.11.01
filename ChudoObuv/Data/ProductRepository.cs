using System;
using System.Collections.Generic;
using System.Data.Common;
using ChudoObuv.Models;
using ChudoObuv.Services;

namespace ChudoObuv.Data
{
    public class ProductRepository
    {
        private const string SelectProductsSql = @"
SELECT p.ProductId,
       p.ProductName,
       c.CategoryId,
       c.CategoryName,
       s.SubcategoryName,
       m.ManufacturerName,
       p.Description,
       p.Composition,
       p.ImageFileName,
       p.Price,
       COALESCE((SELECT SUM(si.Quantity)
                 FROM dbo.StockItems AS si
                 WHERE si.ProductId = p.ProductId), 0) AS TotalQuantity,
       CASE WHEN EXISTS (SELECT 1
                         FROM dbo.OrderItems AS oi
                         INNER JOIN dbo.Orders AS o ON o.OrderId = oi.OrderId
                         INNER JOIN dbo.StockItems AS si ON si.StockItemId = oi.StockItemId
                         WHERE si.ProductId = p.ProductId
                           AND o.OrderDate >= @PeriodStart
                           AND o.OrderDate < @PeriodEnd)
            THEN 1 ELSE 0 END AS HasRecentOrders
FROM dbo.Products AS p
INNER JOIN dbo.Subcategories AS s ON s.SubcategoryId = p.SubcategoryId
INNER JOIN dbo.Categories AS c ON c.CategoryId = s.CategoryId
INNER JOIN dbo.Manufacturers AS m ON m.ManufacturerId = p.ManufacturerId
ORDER BY p.ProductId";

        private const string SelectStockItemsSql = @"
SELECT si.StockItemId, si.ProductId, z.SizeValue, si.Quantity
FROM dbo.StockItems AS si
INNER JOIN dbo.Sizes AS z ON z.SizeId = si.SizeId
WHERE si.ProductId = @ProductId
ORDER BY z.SizeValue";

        private const string SelectCategoriesSql =
            "SELECT CategoryId, CategoryName FROM dbo.Categories ORDER BY CategoryName";

        public List<Product> GetProducts(DateTime calculationDate)
        {
            return Database.Execute(connection =>
            {
                using (DbCommand command = Database.CreateCommand(connection, null, SelectProductsSql))
                {
                    Database.AddParameter(command, "@PeriodStart", PriceCalculator.GetPreviousMonthStart(calculationDate));
                    Database.AddParameter(command, "@PeriodEnd", PriceCalculator.GetPreviousMonthEnd(calculationDate));
                    List<Product> products = new List<Product>();

                    using (DbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(ReadProduct(reader));
                        }
                    }

                    return products;
                }
            });
        }

        public List<StockItem> GetStockItems(int productId)
        {
            return Database.Execute(connection =>
            {
                using (DbCommand command = Database.CreateCommand(connection, null, SelectStockItemsSql))
                {
                    Database.AddParameter(command, "@ProductId", productId);
                    List<StockItem> stockItems = new List<StockItem>();

                    using (DbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            stockItems.Add(new StockItem
                            {
                                Id = Convert.ToInt32(reader["StockItemId"]),
                                ProductId = Convert.ToInt32(reader["ProductId"]),
                                Size = Convert.ToDecimal(reader["SizeValue"]),
                                Quantity = Convert.ToInt32(reader["Quantity"])
                            });
                        }
                    }

                    return stockItems;
                }
            });
        }

        public List<Category> GetCategories()
        {
            return Database.Execute(connection =>
            {
                using (DbCommand command = Database.CreateCommand(connection, null, SelectCategoriesSql))
                {
                    List<Category> categories = new List<Category>();

                    using (DbDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categories.Add(new Category
                            {
                                Id = Convert.ToInt32(reader["CategoryId"]),
                                Name = Convert.ToString(reader["CategoryName"])
                            });
                        }
                    }

                    return categories;
                }
            });
        }

        private static Product ReadProduct(DbDataReader reader)
        {
            decimal price = Convert.ToDecimal(reader["Price"]);
            bool hasRecentOrders = Convert.ToInt32(reader["HasRecentOrders"]) == 1;

            return new Product
            {
                Id = Convert.ToInt32(reader["ProductId"]),
                Name = Convert.ToString(reader["ProductName"]),
                CategoryId = Convert.ToInt32(reader["CategoryId"]),
                CategoryName = Convert.ToString(reader["CategoryName"]),
                SubcategoryName = Convert.ToString(reader["SubcategoryName"]),
                ManufacturerName = Convert.ToString(reader["ManufacturerName"]),
                Description = Convert.ToString(reader["Description"]),
                Composition = Convert.ToString(reader["Composition"]),
                ImageFileName = Convert.ToString(reader["ImageFileName"]),
                Price = price,
                DiscountedPrice = PriceCalculator.CalculateDiscountedPrice(price, hasRecentOrders),
                TotalQuantity = Convert.ToInt32(reader["TotalQuantity"])
            };
        }
    }
}
