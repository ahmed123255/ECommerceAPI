using ECommerceAPI.Data;
using ECommerceAPI.DTOs;
using ECommerceAPI.Interfaces;
using ECommerceAPI.Interfaces.IOrderService;
using ECommerceAPI.Models;
using ECommerceAPI.Payments;
using Microsoft.EntityFrameworkCore;
using static ECommerceAPI.enums.OrderStatusClass;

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
            var order = orderRepository.GetOrderWithItems(orderId);
            if (order == null) return 0;
            return order.OrderItems.Sum(oi => oi.UnitPrice * oi.Quantity);
        }

        public OrderDto CreateOrder(int userId, CreateOrderDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
            {
                throw new InvalidOperationException("لازم تضيف منتج واحد على الأقل في الأوردر");
            }
            var order = new Order
            {
                UserId = userId,
                ShippingAddress = dto.ShippingAddress,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            double total = 0;

            foreach (var item in dto.Items)
            {
                var product = orderRepository.GetProductById(item.ProductId);
                if (product == null)
                {
                    throw new InvalidOperationException($"المنتج رقم {item.ProductId} مش موجود");

                }
                if (item.Quantity <= 0)
                {
                    throw new InvalidOperationException("الكمية لازم تكون أكبر من صفر");
                }

                if (product.Stock < item.Quantity)
                {
                    throw new InvalidOperationException($"الكمية المتاحة من \"{product.ProductName}\" أقل من المطلوب");
                }

                product.Stock -= item.Quantity;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });

                total += product.Price * item.Quantity;
            }

            order.TotalPrice = total;

            var payment = PaymentFactory.Create(dto.PaymentMethod ?? "Cash");
            var paid = payment.ProcessPayment((decimal)total);

            if (!paid)
            {
                throw new InvalidOperationException("فشلت عملية الدفع");
            }

            order.PaymentMethod = dto.PaymentMethod ?? "Cash";
            order.IsPaid = paid;

            orderRepository.AddOrder(order);

            return MapToDto(order);
        }

        public void AddProductToOrder(int orderId, int productId, int quantity)
        {
            var order = orderRepository.GetOrderWithItems(orderId);
            var product = orderRepository.GetProductById(productId);

            if (order == null)
            {
                throw new InvalidOperationException("الأوردر مش موجود");
            }
            if (product == null)
            {
                throw new InvalidOperationException("المنتج مش موجود");
            }
            if (quantity <= 0)
            {
                throw new InvalidOperationException("الكمية لازم تكون أكبر من صفر");
            }
            if (product.Stock < quantity)
            {
                throw new InvalidOperationException("الكمية المتاحة غير كافية");
            }

            product.Stock -= quantity;

            var existing = order.OrderItems.FirstOrDefault(oi => oi.ProductId == productId);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = product.Price
                });
            }
               

            order.TotalPrice = order.OrderItems.Sum(oi => oi.UnitPrice * oi.Quantity);

            orderRepository.SaveChanges();
        }

        public List<OrderDto> GetOrdersDto()
        {
            return orderRepository.GetAllOrdersWithItems().Select(MapToDto).ToList();
        }
        public List<OrderDto> GetOrdersDtoByUser(int userId)
        {
            return orderRepository.GetOrdersWithItemsByUser(userId).Select(MapToDto).ToList();
        }

        public bool UpdateOrderStatus(int orderId, OrderStatus status)
        {
            var order = orderRepository.GetOrderWithItems(orderId);
            if (order == null) return false;

            order.Status = status;
            orderRepository.SaveChanges();
            return true;
        }

        private static OrderDto MapToDto(Order o) => new OrderDto
        {
            Id = o.ID,
            UserId = o.UserId,
            Status = o.Status.ToString(),
            CreatedAt = o.CreatedAt,
            ShippingAddress = o.ShippingAddress,
            PaymentMethod = o.PaymentMethod,
            IsPaid = o.IsPaid,
            TotalPrice = o.TotalPrice,
            Items = o.OrderItems.Select(oi => new OrderItemDto
            {
                ProductId = oi.ProductId,
                ProductName = oi.Product?.ProductName ?? "",
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice
            }).ToList()
        };

        /*
         كدا احنا لو غيرنا الداتا بيز 
         التغيير يحصل في Repository فقط.
         */
    }
}