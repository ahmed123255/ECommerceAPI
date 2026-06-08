using ECommerceAPI.DTOs;
using ECommerceAPI.Models;

namespace ECommerceAPI.Interfaces
{
    public interface IOrderRepository
    {
        double CalculateTotalProducts(int orderId);
        void CreateOrder();
        void AddProductToOrder(int orderId, int productId);
        List<Order> GetOrdersWithProducts();

        List<OrderDto> GetOrdersDto();

    }
}
