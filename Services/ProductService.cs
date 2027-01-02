using ECommerceAPI.DTOs;
using ECommerceAPI.Interfaces;
using ECommerceAPI.Models;

namespace ECommerceAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository repo;

        public ProductService(IProductRepository repo)
        {
            this.repo = repo;
        }

        private ProductDto ToDto(Product p) => new ProductDto
        {
            Id = p.Id,
            Name = p.ProductName,
            Price = p.Price,
            Category = p.Category,
            Stock = p.Stock,
            ImageUrl = p.ImageUrl
        };

        public async Task<ProductDto?> GetById(int id)
        {
            var product = await repo.GetById(id);
            return product == null ? null : ToDto(product);
        }

        public async Task<List<ProductDto>> GetAllProducts()
            => (await repo.GetAll()).Select(ToDto).ToList();

        public async Task<List<ProductDto>> GetExpensiveProducts()
            => (await repo.GetAll())
                .Where(p => p.Price > 100)
                .Select(ToDto).ToList();

        public async Task<List<ProductDto>> GetByCategory(string category)
            => (await repo.GetAll())
                .Where(p => p.Category == category)
                .Select(ToDto).ToList();

        public async Task<List<ProductDto>> GetSorted()
            => (await repo.GetAll())
                .OrderBy(p => p.Price)
                .Select(ToDto).ToList();

        public async Task<List<ProductDto>> Search(string name)
            => (await repo.GetAll())
                .Where(p => p.ProductName.ToLower().Contains(name.ToLower()))
                .Select(ToDto).ToList();

        public async Task<List<ProductDto>> GetCheapestProducts()
            => (await repo.GetAll())
                .Where(p => p.Price < 100)
                .Select(ToDto).ToList();

        public async Task AddProduct(CreateProductDto dto)
        {
            var product = new Product
            {
                ProductName = dto.ProductName,
                Price = dto.Price,
                Category = dto.Category,
                Stock = dto.Stock,
                ImageUrl = dto.ImageUrl
            };
            await repo.Add(product);
        }

        public async Task<bool> UpdateProduct(int id, UpdateProductDto dto)
        {
            var product = await repo.GetById(id);
            if (product == null) return false;

            if (dto.ProductName != null) product.ProductName = dto.ProductName;
            if (dto.Price.HasValue) product.Price = dto.Price.Value;
            if (dto.Category != null) product.Category = dto.Category;
            if (dto.Stock.HasValue) product.Stock = dto.Stock.Value;
            if (dto.ImageUrl != null) product.ImageUrl = dto.ImageUrl;

            await repo.Update(product);
            return true;
        }

        public async Task<bool> DeleteProduct(int id)
            => await repo.Delete(id);
    }
}