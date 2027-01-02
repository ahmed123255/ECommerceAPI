namespace ECommerceAPI.Data
{
    /// <summary>Text lengths shared by the database columns and the request validation.</summary>
    public static class Limits
    {
        public const int Username = 100;
        public const int Email = 256;
        public const int ProductName = 200;
        public const int Category = 100;
        public const int ImageUrl = 2048;
        public const int ShippingAddress = 500;
        public const int PaymentMethod = 50;
    }
}
