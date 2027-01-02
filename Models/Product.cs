namespace ECommerceAPI.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }

        public int Stock { get; set; }

        // رابط صورة المنتج
        public string? ImageUrl { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();


    }
}
