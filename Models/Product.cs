namespace ECommerceAPI.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public double Price { get; set; }
        public string Category { get; set; }

        public int OrderId { get; set; }
        public Order MyOrder { get; set; }

    }
}
