namespace ECommerceAPI.Models
{
    public class Order
    {
        public int ID { get; set; }
        public double TotalPrice { get; set; }

        // ✅ ربط الأوردر بالـ User
        public int UserId { get; set; }
        public User User { get; set; }

        public List<Product> Products { get; set; } = new List<Product>();
    }
}
