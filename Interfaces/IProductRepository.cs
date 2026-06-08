using ECommerceAPI.Models;

namespace ECommerceAPI.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAll();
        Task Add(Product product);
        Task Delete(int id);
    }
}
