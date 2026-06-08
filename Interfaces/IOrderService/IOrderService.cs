using ECommerceAPI.DTOs;

namespace ECommerceAPI.Interfaces.IOrderService
{
    public interface IOrderService
    {
        void CreateOrder();
        void AddProductToOrder(int orderId, int productId);
        List<OrderDto> GetOrdersDto();
        double CalculateTotalProducts(int orderId);
    }
}
