using System.Collections.Generic;
using System.Linq;
using ChudoObuv.Models;

namespace ChudoObuv.Services
{
    // Формируемый заказ. До подтверждения хранится только в памяти и не влияет на остатки.
    public class Cart
    {
        private readonly List<CartItem> items = new List<CartItem>();

        public IReadOnlyList<CartItem> Items
        {
            get { return items; }
        }

        public bool IsEmpty
        {
            get { return items.Count == 0; }
        }

        public int PairCount
        {
            get { return items.Sum(item => item.Quantity); }
        }

        public decimal TotalAmount
        {
            get { return items.Sum(item => item.Amount); }
        }

        public int GetQuantity(int stockItemId)
        {
            CartItem existingItem = items.FirstOrDefault(item => item.StockItemId == stockItemId);
            return existingItem == null ? 0 : existingItem.Quantity;
        }

        public void Add(Product product, StockItem stockItem, int quantity)
        {
            int requestedQuantity = GetQuantity(stockItem.Id) + quantity;

            if (quantity <= 0)
            {
                throw new OrderProcessingException("Количество пар должно быть больше нуля.");
            }

            if (requestedQuantity > stockItem.Quantity)
            {
                throw new OrderProcessingException(string.Format(
                    "Нельзя добавить столько пар: {0}.\nРазмер {1}: доступно {2}, в текущем заказе уже {3}.\n\n" +
                    "Уменьшите количество или выберите другой размер.",
                    quantity,
                    stockItem.SizeText,
                    stockItem.Quantity,
                    GetQuantity(stockItem.Id)));
            }

            CartItem existingItem = items.FirstOrDefault(item => item.StockItemId == stockItem.Id);

            if (existingItem != null)
            {
                existingItem.Quantity = requestedQuantity;
                existingItem.AvailableQuantity = stockItem.Quantity;
                existingItem.UnitPrice = product.DiscountedPrice;
                return;
            }

            items.Add(new CartItem
            {
                StockItemId = stockItem.Id,
                ProductName = product.Name,
                ManufacturerName = product.ManufacturerName,
                Size = stockItem.Size,
                Quantity = quantity,
                UnitPrice = product.DiscountedPrice,
                AvailableQuantity = stockItem.Quantity
            });
        }

        public void Remove(CartItem item)
        {
            items.Remove(item);
        }

        public void Clear()
        {
            items.Clear();
        }
    }
}
