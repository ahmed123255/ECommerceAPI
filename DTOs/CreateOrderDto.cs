    namespace ECommerceAPI.DTOs
    {
    public class CreateOrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateOrderDto
    {
        public string? ShippingAddress { get; set; }

        public string PaymentMethod { get; set; } = "Cash";

        public List<CreateOrderItemDto> Items { get; set; } = new List<CreateOrderItemDto>();
    }
}

