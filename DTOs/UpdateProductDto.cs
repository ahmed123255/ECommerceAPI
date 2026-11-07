namespace ECommerceAPI.DTOs
{
    public class UpdateProductDto
    {
        public string? ProductName { get; set; }
        public double? Price { get; set; }
        public string? Category { get; set; }
        public int? Stock { get; set; }
        public string? ImageUrl { get; set; }
    }
}
