using System;

namespace ChudoObuv.Services
{
    // Нарушение правил оформления заказа. Текст сообщения предназначен для пользователя.
    public class OrderProcessingException : Exception
    {
        public OrderProcessingException(string message)
            : base(message)
        {
        }
    }
}
