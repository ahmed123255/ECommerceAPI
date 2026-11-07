using ECommerceAPI.Interfaces;

namespace ECommerceAPI.Payments
{
    public class Visa : IPayment
    {
        public bool ProcessPayment(decimal amount)
        {
            if (amount <= 0)
                return false;

            return true;
        }
    }
}
