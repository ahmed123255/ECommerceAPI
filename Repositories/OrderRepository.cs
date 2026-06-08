using ECommerceAPI.Data;
using ECommerceAPI.DTOs;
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
        public double CalculateTotalProducts(int orderId)
        {
            var order = context.Orders //هاتلي جدول الأوردرات
                .Include(o => o.Products) //هات المنتجات المرتبطة بكل أوردر
                .FirstOrDefault(o => o.ID == orderId);

            if (order == null)
                return 0;

            return order.Products.Sum(p => p.Price);
        }
        public void CreateOrder()
        {
            var newOrder = new Order();

            context.Orders.Add(newOrder);
            context.SaveChanges();
        }
        public void AddProductToOrder(int orderId, int productId)
        {
            var order = context.Orders
                .Include(o => o.Products)
                .FirstOrDefault(o => o.ID == orderId);

            var product = context.Products
                .FirstOrDefault(p => p.Id == productId);

            if (order == null || product == null)
                return;

            order.Products.Add(product);

            context.SaveChanges();
        }
        public List<Order> GetOrdersWithProducts()
        {
            return context.Orders
                .Include(o => o.Products)
                .ToList();
        }

        public List<OrderDto> GetOrdersDto()
        {
            return context.Orders
                .Include(o => o.Products)
                .Select(o => new OrderDto
                {
                    Id = o.ID,
                    ProductNames = o.Products.Select(p => p.ProductName).ToList()
                })
                .ToList();
        }
    }
}
