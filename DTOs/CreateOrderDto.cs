using System.ComponentModel.DataAnnotations;
using ECommerceAPI.Data;

    namespace ECommerceAPI.DTOs
    {
    public class CreateOrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class CreateOrderDto
    {
        [StringLength(Limits.ShippingAddress)]
        public string? ShippingAddress { get; set; }

        [StringLength(Limits.PaymentMethod)]
        public string PaymentMethod { get; set; } = "Cash";

        public List<CreateOrderItemDto> Items { get; set; } = new List<CreateOrderItemDto>();
    }
}

