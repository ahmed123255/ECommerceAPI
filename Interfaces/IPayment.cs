namespace ECommerceAPI.Interfaces
{
    public interface IPayment
    {
        bool ProcessPayment(decimal amount);

    }
}
