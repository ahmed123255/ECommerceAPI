namespace ECommerceAPI.Interfaces
{
    internal interface IPayment
    {
        bool ProcessPayment(decimal amount);

    }
}
