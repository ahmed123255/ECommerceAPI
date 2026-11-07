using ECommerceAPI.Data;
using ECommerceAPI.Interfaces;
using ECommerceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        /*  مسؤول عن:
            EF Core
            Include
            SaveChanges
            Queries */

        private readonly AppDbContext context;
        public OrderRepository(AppDbContext context)
        {
            this.context = context;
        }

        public void AddOrder(Order order)
        {
            context.Orders.Add(order);
            context.SaveChanges();
        }

        public Order? GetOrderWithItems(int orderId)
        {
            return context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.ID == orderId);
        }

        public List<Order> GetAllOrdersWithItems()
        {
            return context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .ToList();
        }

        public List<Order> GetOrdersWithItemsByUser(int userId)
        {
            return context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId)
                .ToList();
        }

        public Product? GetProductById(int productId)
        {
            return context.Products.FirstOrDefault(p => p.Id == productId);
        }

        public void SaveChanges()
        {
            context.SaveChanges();
        }
    }
}
