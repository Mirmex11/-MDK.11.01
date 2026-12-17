namespace ChudoObuv.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        public int StockItemId { get; set; }

        public string ProductName { get; set; }

        public string ManufacturerName { get; set; }

        public decimal Size { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public string SizeText
        {
            get { return Size.ToString("0.#"); }
        }

        public decimal Amount
        {
            get { return UnitPrice * Quantity; }
        }
    }
}
