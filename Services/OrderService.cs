using ECommerceAPI.Data;
using ECommerceAPI.DTOs;
using ECommerceAPI.Interfaces;
using ECommerceAPI.Interfaces.IOrderService;
using ECommerceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Services
{
    public class OrderService : IOrderService
    {
        /*  Service:
           مسؤول  عن  
          business logic
             validation
          rules */

        private readonly IOrderRepository orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            this.orderRepository = orderRepository;
        }

        public double CalculateTotalProducts(int orderId)
        {
            return orderRepository.CalculateTotalProducts(orderId);
        }

        public void CreateOrder()
        {
            orderRepository.CreateOrder();
        }

        public void AddProductToOrder(int orderId, int productId)
        {
            orderRepository.AddProductToOrder(orderId, productId);
        }

        public List<OrderDto> GetOrdersDto()
        {
            return orderRepository.GetOrdersDto();
        }

        /*
         كدا احنا لو غيرنا الداتا بيز 
         التغيير يحصل في Repository فقط.
         */
    }
}