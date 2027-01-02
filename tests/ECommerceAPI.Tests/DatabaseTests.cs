using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ECommerceAPI.Data;
using ECommerceAPI.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Xunit;
using static ECommerceAPI.enums.UserRoleClass;

namespace ECommerceAPI.Tests;

/// <summary>Runs only when a test server is configured, so a plain "dotnet test" needs no database.</summary>
public sealed class SqlServerFactAttribute : FactAttribute
{
    public SqlServerFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(TestDatabase.Server))
            Skip = $"Set {TestDatabase.Variable} to a SQL Server connection string to run this test.";
    }
}

/// <summary>Creates a database with a random name through the real migrations, and removes only that one.</summary>
public sealed class TestDatabase : IAsyncLifetime
{
    public const string Variable = "ECOMMERCE_TEST_SQLSERVER";
    private readonly string name = $"ECommerceApi_Test_{Guid.NewGuid():N}";

    public static string? Server => Environment.GetEnvironmentVariable(Variable);

    // Any database named in the variable is replaced, so the tests never touch it.
    public string ConnectionString => new SqlConnectionStringBuilder(Server) { InitialCatalog = name }.ConnectionString;

    public AppDbContext Open() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(ConnectionString).Options);

    public async Task InitializeAsync()
    {
        if (string.IsNullOrWhiteSpace(Server)) return;
        await using var db = Open();
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        if (string.IsNullOrWhiteSpace(Server)) return;
        await using var db = Open();
        await db.Database.EnsureDeletedAsync();
    }
}

public class MigrationTests
{
    private static AppDbContext Offline() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer("Server=unused").Options);

    [Fact]
    public void Migrations_match_the_models()
    {
        using var db = Offline();
        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Fact]
    public void Initial_migration_only_creates()
    {
        using var db = Offline();
        var migrations = db.GetService<IMigrationsAssembly>();
        var (id, type) = migrations.Migrations.First();

        Assert.EndsWith("_InitialCreate", id);
        Assert.All(migrations.CreateMigration(type, db.Database.ProviderName!).UpOperations,
            operation => Assert.True(operation is CreateTableOperation or CreateIndexOperation, operation.GetType().Name));
    }
}

public class DatabaseTests(TestDatabase database) : IClassFixture<TestDatabase>
{
    private const string Password = "a-test-password";

    private WebApplicationFactory<Program> StartApi() => new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
    {
        b.UseSetting("ConnectionStrings:DefaultConnection", database.ConnectionString);
        b.UseSetting("Jwt:Key", new string('k', 64));
    });

    private static string NewEmail() => $"{Guid.NewGuid():N}@example.test";

    private static Task<HttpResponseMessage> Register(HttpClient client, string email, string username = "test") =>
        client.PostAsJsonAsync("/api/auth/register", new { username, email, password = Password });

    private async Task<string> SignIn(HttpClient client, UserRole role)
    {
        var email = NewEmail();
        (await Register(client, email)).EnsureSuccessStatusCode();

        if (role == UserRole.Admin)
        {
            await using var db = database.Open();
            Assert.Equal(1, await db.Users.Where(u => u.Email == email)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.Role, UserRole.Admin)));
        }

        var login = await client.PostAsJsonAsync("/api/auth/login", new { email, password = Password });
        var token = (await login.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("token").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return email;
    }

    private async Task<Product> SaveProduct(decimal price = 99.99m, int stock = 10)
    {
        await using var db = database.Open();
        var product = new Product { ProductName = "قلم", Category = "test", Price = price, Stock = stock };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return product;
    }

    private async Task<Order> SaveOrder(Product product)
    {
        await using var db = database.Open();
        var order = new Order
        {
            TotalPrice = product.Price,
            User = new User { Username = "test", Email = NewEmail(), PasswordHash = "x" },
            OrderItems = { new OrderItem { ProductId = product.Id, Quantity = 1, UnitPrice = product.Price } }
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return order;
    }

    [SqlServerFact]
    public async Task An_empty_server_gets_every_table()
    {
        await using var db = database.Open();
        var tables = await db.Database.SqlQueryRaw<string>("SELECT name AS Value FROM sys.tables").ToListAsync();

        Assert.Equal(["OrderItems", "Orders", "Products", "Users", "__EFMigrationsHistory"],
            tables.Order(StringComparer.Ordinal));
        Assert.Empty(await db.Database.GetPendingMigrationsAsync());
    }

    [SqlServerFact]
    public async Task Admin_adds_a_product_and_a_customer_orders_it()
    {
        using var api = StartApi();
        using var admin = api.CreateClient();
        using var customer = api.CreateClient();
        await SignIn(admin, UserRole.Admin);
        await SignIn(customer, UserRole.Customer);
        var name = $"product-{Guid.NewGuid():N}";
        var product = new { productName = name, price = 99.99m, category = "test", stock = 5 };

        Assert.Equal(HttpStatusCode.Forbidden, (await customer.PostAsJsonAsync("/api/product", product)).StatusCode);
        (await admin.PostAsJsonAsync("/api/product", product)).EnsureSuccessStatusCode();
        var id = (await customer.GetFromJsonAsync<JsonElement>($"/api/product/search?name={name}"))[0].GetProperty("id").GetInt32();
        (await customer.PostAsJsonAsync("/api/order", new { items = new[] { new { productId = id, quantity = 3 } } }))
            .EnsureSuccessStatusCode();

        var order = Assert.Single((await customer.GetFromJsonAsync<JsonElement>("/api/order/my_orders")).EnumerateArray());
        Assert.Equal("299.97", order.GetProperty("totalPrice").GetRawText());
        Assert.Equal("99.99", order.GetProperty("items")[0].GetProperty("unitPrice").GetRawText());
        await using var db = database.Open();
        Assert.Equal(2, (await db.Products.SingleAsync(p => p.Id == id)).Stock);
    }

    [SqlServerFact]
    public async Task Simultaneous_registrations_create_one_account()
    {
        using var api = StartApi();
        using var client = api.CreateClient();
        var email = NewEmail();

        // Different letter case on purpose: it is the same address.
        var answers = await Task.WhenAll(Enumerable.Range(0, 8)
            .Select(i => Register(client, i % 2 == 0 ? email : email.ToUpperInvariant())));

        Assert.Single(answers, a => a.StatusCode == HttpStatusCode.OK);
        Assert.Equal(7, answers.Count(a => a.StatusCode == HttpStatusCode.BadRequest));
        await using var db = database.Open();
        Assert.Equal(1, await db.Users.CountAsync(u => u.Email == email));
    }

    [SqlServerFact]
    public async Task The_database_itself_rejects_a_repeated_email()
    {
        var email = NewEmail();
        await using var db = database.Open();
        db.Users.AddRange(
            new User { Username = "a", Email = email, PasswordHash = "x" },
            new User { Username = "b", Email = email.ToUpperInvariant(), PasswordHash = "x" });

        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        Assert.Equal(2601, Assert.IsType<SqlException>(error.InnerException).Number);
    }

    [SqlServerFact]
    public async Task The_database_rejects_impossible_values()
    {
        var order = await SaveOrder(await SaveProduct());
        await using var db = database.Open();

        foreach (var (sql, constraint) in new[]
        {
            ("UPDATE Products SET Price = -1 WHERE Id = {0}", "CK_Products_Price"),
            ("UPDATE Products SET Stock = -1 WHERE Id = {0}", "CK_Products_Stock"),
            ("UPDATE OrderItems SET Quantity = 0 WHERE ProductId = {0}", "CK_OrderItems_Quantity"),
            ("UPDATE OrderItems SET UnitPrice = -1 WHERE ProductId = {0}", "CK_OrderItems_UnitPrice"),
            ("UPDATE Orders SET TotalPrice = -1 WHERE ID = {1}", "CK_Orders_TotalPrice"),
            ("UPDATE Orders SET Status = 99 WHERE ID = {1}", "CK_Orders_Status"),
            ("UPDATE Users SET Role = 77 WHERE Id = {2}", "CK_Users_Role")
        })
        {
            var error = await Assert.ThrowsAsync<SqlException>(() =>
                db.Database.ExecuteSqlRawAsync(sql, order.OrderItems[0].ProductId, order.ID, order.UserId));
            Assert.Contains(constraint, error.Message);
        }
    }

    [SqlServerFact]
    public async Task Invalid_products_get_400()
    {
        using var api = StartApi();
        using var admin = api.CreateClient();
        await SignIn(admin, UserRole.Admin);
        var existing = await SaveProduct();

        foreach (var (name, price, stock) in new[]
        {
            ("ok", -1m, 1), ("ok", 10.005m, 1), ("ok", 1m, -1), (new string('x', Limits.ProductName + 1), 1m, 1)
        })
        {
            var body = new { productName = name, price, stock, category = "test" };
            Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsJsonAsync("/api/product", body)).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await admin.PutAsJsonAsync($"/api/product/{existing.Id}", body)).StatusCode);
        }
    }

    [SqlServerFact]
    public async Task A_product_in_an_order_cannot_be_deleted()
    {
        using var api = StartApi();
        using var admin = api.CreateClient();
        await SignIn(admin, UserRole.Admin);
        var ordered = await SaveProduct();
        var unused = await SaveProduct();
        var order = await SaveOrder(ordered);

        Assert.Equal(HttpStatusCode.Conflict, (await admin.DeleteAsync($"/api/product/{ordered.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.DeleteAsync($"/api/product/{unused.Id}")).StatusCode);

        await using var db = database.Open();
        Assert.Equal(1, await db.Set<OrderItem>().CountAsync(i => i.OrderId == order.ID));
        Assert.True(await db.Products.AnyAsync(p => p.Id == ordered.Id));
        Assert.False(await db.Products.AnyAsync(p => p.Id == unused.Id));
    }

    [SqlServerFact]
    public async Task A_user_with_orders_cannot_be_deleted()
    {
        var order = await SaveOrder(await SaveProduct());
        await using var db = database.Open();

        var error = await Assert.ThrowsAsync<SqlException>(() => db.Users.Where(u => u.Id == order.UserId).ExecuteDeleteAsync());

        Assert.Equal(547, error.Number);
        Assert.True(await db.Orders.AnyAsync(o => o.ID == order.ID));
    }

    [Fact]
    public void A_new_user_is_a_customer_by_default() => Assert.Equal(UserRole.Customer, new User().Role);
}
