using ECommerceAPI.Models;

namespace ECommerceAPI.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAll();
        Task<Product?> GetById(int id);
        Task Add(Product product);
        Task Update(Product product);
        /// <returns>False when orders still refer to the product, so it was not deleted.</returns>
        Task<bool> Delete(int id);
    }
}
