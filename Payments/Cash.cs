using ECommerceAPI.Interfaces;

namespace ECommerceAPI.Payments
{
    public class Cash :IPayment
    {
        public bool ProcessPayment(decimal amount)
        {
            return amount > 0;
        }
    }
}
