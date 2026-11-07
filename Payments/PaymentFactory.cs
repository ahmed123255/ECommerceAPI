using ECommerceAPI.Interfaces;

namespace ECommerceAPI.Payments
{
    public static class PaymentFactory
    {
        public static IPayment Create(string method)
        {
            return method?.Trim().ToLower() switch
            {
                "cash" => new Cash(),
                "visa" => new Visa(),
                _ => throw new InvalidOperationException("طريقة دفع غير مدعومة")
            };
        }

    }
}
