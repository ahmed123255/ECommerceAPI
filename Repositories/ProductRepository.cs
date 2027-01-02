using ECommerceAPI.Data;
using ECommerceAPI.Interfaces;
using ECommerceAPI.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext context;

        public ProductRepository(AppDbContext context)
        {
            this.context = context;
        }

        public async Task<List<Product>> GetAll()
        {
            return await context.Products.ToListAsync();
        }

        public async Task<Product?> GetById(int id)
        {
            return await context.Products.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task Add(Product product)
        {
            context.Products.Add(product);
            await context.SaveChangesAsync();
        }

        public async Task Update(Product product)
        {
            context.Products.Update(product);
            await context.SaveChangesAsync();
        }

        public async Task<bool> Delete(int id)
        {
            var product = await context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product != null)
            {
                context.Products.Remove(product);

                try
                {
                    await context.SaveChangesAsync();
                }
                // 547: a foreign key blocked the delete.
                catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
                {
                    return false;
                }
            }

            return true;
        }
    }
}