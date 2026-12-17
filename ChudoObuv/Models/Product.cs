namespace ChudoObuv.Models
{
    public class Product
    {
        private const int ManyThreshold = 5;
        private const int LowStockThreshold = 3;

        public int Id { get; set; }

        public string Name { get; set; }

        public int CategoryId { get; set; }

        public string CategoryName { get; set; }

        public string SubcategoryName { get; set; }

        public string ManufacturerName { get; set; }

        public string Description { get; set; }

        public string Composition { get; set; }

        public string ImageFileName { get; set; }

        public decimal Price { get; set; }

        public decimal DiscountedPrice { get; set; }

        public int TotalQuantity { get; set; }

        public bool HasDiscount
        {
            get { return DiscountedPrice < Price; }
        }

        public bool IsLowStock
        {
            get { return TotalQuantity <= LowStockThreshold; }
        }

        public string QuantityDescription
        {
            get { return TotalQuantity > ManyThreshold ? "много" : "мало"; }
        }
    }
}
