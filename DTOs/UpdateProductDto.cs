using System.ComponentModel.DataAnnotations;
using ECommerceAPI.Data;

namespace ECommerceAPI.DTOs
{
    public class UpdateProductDto
    {
        [StringLength(Limits.ProductName)]
        public string? ProductName { get; set; }
        [Price]
        public decimal? Price { get; set; }
        [StringLength(Limits.Category)]
        public string? Category { get; set; }
        [Range(0, int.MaxValue)]
        public int? Stock { get; set; }
        [StringLength(Limits.ImageUrl)]
        public string? ImageUrl { get; set; }
    }
}
