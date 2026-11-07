using ECommerceAPI.DTOs;
using static ECommerceAPI.enums.OrderStatusClass;

namespace ECommerceAPI.Interfaces.IOrderService
{
    public interface IOrderService
    {
        OrderDto CreateOrder(int userId, CreateOrderDto dto);
        void AddProductToOrder(int orderId, int productId, int quantity);
        List<OrderDto> GetOrdersDto();
        List<OrderDto> GetOrdersDtoByUser(int userId);
        double CalculateTotalProducts(int orderId);
        bool UpdateOrderStatus(int orderId, OrderStatus status);
    }
}
