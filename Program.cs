using ECommerceAPI.Configuration;
using ECommerceAPI.Data;
using ECommerceAPI.Interfaces;
using ECommerceAPI.Interfaces.IOrderService;
using ECommerceAPI.Repositories;
using ECommerceAPI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── DbContext ──────────────────────────────────────────
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        "ConnectionStrings:DefaultConnection is missing. Set the environment variable " +
        "ConnectionStrings__DefaultConnection, or run with ASPNETCORE_ENVIRONMENT=Development.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        connectionString,
        sqlOptions => sqlOptions.EnableRetryOnFailure() // ✅ أضف السطر ده
    ));

// ── Repositories ──────────────────────────────────────
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// ── Services ──────────────────────────────────────────
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<AuthService>();

// ── JWT Authentication ─────────────────────────────────
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); // ✅ اتنقلت هنا
builder.Services.AddSwaggerGen();           // ✅ اتنقلت هنا

// ── Build ──────────────────────────────────────────────
var app = builder.Build();

// ── Pipeline ──────────────────────────────────────────
// Swagger describes every endpoint, including admin ones, so only expose it in development.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();       // ✅ اتنقلت هنا
    app.UseSwaggerUI();     // ✅ اتنقلت هنا
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run(); // ← الـ Run دايماً آخر سطر