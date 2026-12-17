namespace ChudoObuv.Models
{
    public class StockItem
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public decimal Size { get; set; }

        public int Quantity { get; set; }

        public string SizeText
        {
            get { return Size.ToString("0.#"); }
        }
    }
}
