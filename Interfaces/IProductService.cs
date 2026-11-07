using ECommerceAPI.DTOs;

namespace ECommerceAPI.Interfaces
{
    public interface IProductService
    {

        Task<List<ProductDto>> GetAllProducts();
        Task<ProductDto?> GetById(int id);
        Task<List<ProductDto>> GetExpensiveProducts();
        Task<List<ProductDto>> GetByCategory(string category);
        Task<List<ProductDto>> GetSorted();
        Task<List<ProductDto>> Search(string name);
        Task<List<ProductDto>> GetCheapestProducts();
        Task AddProduct(CreateProductDto dto);
        Task<bool> UpdateProduct(int id, UpdateProductDto dto);
        Task DeleteProduct(int id);
    }
}