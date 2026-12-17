using System;

namespace ChudoObuv.Services
{
    public static class PriceCalculator
    {
        public const decimal DiscountRate = 0.25m;

        public static DateTime GetPreviousMonthStart(DateTime calculationDate)
        {
            return GetPreviousMonthEnd(calculationDate).AddMonths(-1);
        }

        // Граница не входит в период: это первое число текущего месяца.
        public static DateTime GetPreviousMonthEnd(DateTime calculationDate)
        {
            return new DateTime(calculationDate.Year, calculationDate.Month, 1);
        }

        public static decimal CalculateDiscountedPrice(decimal price, bool hasOrdersInPreviousMonth)
        {
            if (price < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(price), "Цена не может быть отрицательной.");
            }

            if (hasOrdersInPreviousMonth)
            {
                return price;
            }

            return Math.Round(price * (1 - DiscountRate), 2, MidpointRounding.AwayFromZero);
        }
    }
}
