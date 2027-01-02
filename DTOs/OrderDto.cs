namespace ECommerceAPI.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string ProductName {  get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? ShippingAddress { get; set; }
        public string PaymentMethod { get; set; }
        public bool IsPaid { get; set; }
        public decimal TotalPrice { get; set; }
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }
}
