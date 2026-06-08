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
            Category = p.Category
        };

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
                Category = dto.Category
            };
            await repo.Add(product);
        }

        public async Task DeleteProduct(int id)
            => await repo.Delete(id);
    }
}