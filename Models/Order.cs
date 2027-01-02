using static ECommerceAPI.enums.OrderStatusClass;

namespace ECommerceAPI.Models
{
    public class Order
    {
        public int ID { get; set; }
        public decimal TotalPrice { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? ShippingAddress { get; set; }

        public string PaymentMethod { get; set; } = "Cash";

        public bool IsPaid { get; set; } = false;

        public int UserId { get; set; }
        public User User { get; set; }

        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
