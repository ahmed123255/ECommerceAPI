namespace ECommerceAPI.Models
{
    // جدول وسيط بين Order و Product (many-to-many) بدل الربط المباشر الغلط اللي كان موجود
    public class OrderItem
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int Quantity { get; set; }

        // بنسجل السعر وقت الشراء عشان لو سعر المنتج اتغير بعدين، الأوردر القديم يفضل بسعره الأصلي
        public decimal UnitPrice { get; set; }
    }
}
