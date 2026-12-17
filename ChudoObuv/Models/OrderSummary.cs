using System;

namespace ChudoObuv.Models
{
    public class OrderSummary
    {
        public int Id { get; set; }

        public DateTime OrderDate { get; set; }

        public string CustomerFullName { get; set; }

        public int PairCount { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
