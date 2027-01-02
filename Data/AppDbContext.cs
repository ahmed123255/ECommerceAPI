using ECommerceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<User> Users { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder builder)
        {
            builder.Properties<decimal>().HavePrecision(18, 2);
        }

        // The API validates first. These rules also hold for bugs, scripts and simultaneous requests.
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<User>(user =>
            {
                user.ToTable(t => t.HasCheckConstraint("CK_Users_Role", "[Role] IN (0, 1)"));
                user.Property(u => u.Username).HasMaxLength(Limits.Username);
                user.Property(u => u.Email).HasMaxLength(Limits.Email);
                user.Property(u => u.PasswordHash).HasMaxLength(256);
                user.HasIndex(u => u.Email).IsUnique();
            });

            builder.Entity<Product>(product =>
            {
                product.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Products_Price", "[Price] >= 0");
                    t.HasCheckConstraint("CK_Products_Stock", "[Stock] >= 0");
                });
                product.Property(p => p.ProductName).HasMaxLength(Limits.ProductName);
                product.Property(p => p.Category).HasMaxLength(Limits.Category);
                product.Property(p => p.ImageUrl).HasMaxLength(Limits.ImageUrl);
            });

            builder.Entity<Order>(order =>
            {
                order.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_Orders_TotalPrice", "[TotalPrice] >= 0");
                    t.HasCheckConstraint("CK_Orders_Status", "[Status] BETWEEN 0 AND 4");
                });
                order.Property(o => o.ShippingAddress).HasMaxLength(Limits.ShippingAddress);
                order.Property(o => o.PaymentMethod).HasMaxLength(Limits.PaymentMethod);

                // Sales history must survive, so a user with orders cannot be deleted.
                order.HasOne(o => o.User).WithMany().HasForeignKey(o => o.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<OrderItem>(item =>
            {
                item.ToTable("OrderItems", t =>
                {
                    t.HasCheckConstraint("CK_OrderItems_Quantity", "[Quantity] > 0");
                    t.HasCheckConstraint("CK_OrderItems_UnitPrice", "[UnitPrice] >= 0");
                });

                // Items mean nothing without their order, but a product in an order cannot be deleted.
                item.HasOne(i => i.Order).WithMany(o => o.OrderItems).HasForeignKey(i => i.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
                item.HasOne(i => i.Product).WithMany(p => p.OrderItems).HasForeignKey(i => i.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
