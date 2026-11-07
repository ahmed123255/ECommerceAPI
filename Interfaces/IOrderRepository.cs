using ECommerceAPI.DTOs;
using ECommerceAPI.Models;

namespace ECommerceAPI.Interfaces
{
    public interface IOrderRepository
    {
        void AddOrder(Order order);
        Order? GetOrderWithItems(int orderId);
        List<Order> GetAllOrdersWithItems();
        List<Order> GetOrdersWithItemsByUser(int userId);
        Product? GetProductById(int productId);
        void SaveChanges();

    }
}
