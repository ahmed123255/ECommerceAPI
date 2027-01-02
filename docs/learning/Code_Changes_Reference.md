# مرجع تغييرات الكود

هذا المرجع يجيب عن سؤال واحد: **ماذا حدث لهذا الملف، في أي commit، ولماذا؟** الشرح التفصيلي للكود في `ECommerceAPI_Complete_Learning_Guide.md`، والعمود «الشرح» يحدد القسم.

النسخ المقارنة:

| الاسم | الـ commit | المعنى |
| --- | --- | --- |
| يونيو | `fc2078c` | أول commit |
| نوفمبر | `239f254` | آخر نسخة قبل PR #1، وهي «الأصل» في المقارنة |
| بعد PR #1 | `05eefc6` | الأمان |
| الحالي | `cde5c0a` | بعد PR #2 |

لرؤية أي فرق بنفسك (قراءة فقط):

```powershell
git diff 239f254 05eefc6 -- Program.cs    # أثر PR #1
git diff 05eefc6 cde5c0a -- Program.cs    # أثر PR #2
```

## 1. الـ commits

| Commit | المؤلف | الموضوع | النطاق |
| --- | --- | --- | --- |
| `fc2078c` | ahmed123255 | Initial commit | المشروع كله، مع `bin` و `obj` |
| `3788b7c` | ahmed123255 | Add gitignore and remove build files | أنشأ ‎`.gitignore.txt` بالاسم الخطأ |
| `c73e502` | ahmed123255 | Fix gitignore file | أنشأ ‎`.gitignore` الصحيح |
| `239f254` | ahmed123255 | Fix bugs | إعادة تصميم الطلبات: 47 ملفًا، 541 إضافة و 105 حذف |
| `e714682` | Claude | Stop tracking build output | إزالة 220 ملف build وملف ‎`.user` |
| `2c0b898` | Claude | Load the JWT key from outside the repository | جوهر PR #1 |
| `aaf9ebc` | Claude | Record the Git history clean-up | ADR 001 فقط |
| `fa7b481` | Claude | Limit Swagger, test key revocation, drop packages | نتيجة مراجعتك |
| `fcfad22` | Claude | Shorten access tokens to 1 hour | قرارك على مدة الـ token |
| `05eefc6` | Ahmed | Merge PR #1 | |
| `4c9804e` | Claude | Create the schema in its own database | جوهر PR #2: 32 ملفًا |
| `8b6a523` | Claude | Make the setup steps safe | README و ADR 002، بعد ملاحظتك |
| `cde5c0a` | Ahmed | Merge PR #2 | |

## 2. الملفات الجديدة

| الملف | PR | المسؤولية | لماذا أضيف؟ | الشرح |
| --- | --- | --- | --- | --- |
| `Configuration/JwtOptions.cs` | #1 | إعدادات الـ JWT ومدققها | الفشل مبكرًا ورفض المفتاح المنشور | 6.2 |
| `Configuration/JwtAuthenticationExtensions.cs` | #1 | ربط الإعدادات بالـ authentication | مصدر واحد للتوقيع والتحقق | 6.3 |
| `README.md` | #1 ثم #2 | التشغيل والإعداد | لم يكن موجودًا | 6.23 |
| `docs/decisions/001-jwt-key-and-secrets.md` | #1 | ADR الأسرار | توثيق السبب | 6.23 |
| `tests/ECommerceAPI.Tests/ECommerceAPI.Tests.csproj` | #1 | مشروع الاختبارات | لم تكن هناك اختبارات | 7.3 |
| `tests/ECommerceAPI.Tests/JwtConfigurationTests.cs` | #1 | الإعدادات والـ tokens | إثبات الإصلاح | 7.5 |
| `tests/ECommerceAPI.Tests/PublishedJwtKeyTests.cs` | #1 | رفض المفتاح المسرب | بدون كتابة المفتاح | 7.5 |
| `tests/ECommerceAPI.Tests/SwaggerTests.cs` | #1 | الـ Swagger حسب البيئة | | 7.5 |
| `Data/Limits.cs` | #2 | أطوال النصوص | رقم واحد للعمود والـ validation | 6.8 |
| `DTOs/PriceAttribute.cs` | #2 | قاعدة السعر | منع التقريب الصامت | 6.12 |
| `Migrations/20270102002202_InitialCreate.cs` | #2 | إنشاء المخطط | القديمة لا تطابق الـ models | 6.10 |
| `Migrations/20270102002202_InitialCreate.Designer.cs` | #2 | صورة الـ model (مولّد) | يرافق الـ migration | 6.10 |
| `docs/decisions/002-separate-database.md` | #2 | ADR قاعدة البيانات | | 6.23 |
| `tests/ECommerceAPI.Tests/DatabaseTests.cs` | #2 | اختبارات المخطط والمسار الكامل | | 7.4 و 7.5 |

## 3. الملفات المعدلة

| الملف | PR | التغيير | السبب | الشرح |
| --- | --- | --- | --- | --- |
| `Program.cs` | #1 | فحص نص الاتصال، `AddJwtAuthentication`، Swagger في Development | فشل واضح وأمان | 6.1 |
| `Services/AuthService.cs` | #1 | `IOptions<JwtOptions>`‎، ساعة بدل 24 | الأمان | 6.4 |
| `Services/AuthService.cs` | #2 | معالجة 2601 و 2627 | سباق التسجيل | 6.4 |
| `appsettings.json` | #1 | حذف `Jwt:Key` ونص الاتصال | الأسرار خارج الكود | 6.21 |
| `appsettings.Development.json` | #1 ثم #2 | نص الاتصال، ثم الاسم `ECommerceApiDb` | قاعدة منفصلة | 6.21 |
| `ECommerceAPI.csproj` | #1 | `UserSecretsId`، الحزم، استثناء الاختبارات | | 6.21 |
| `Data/AppDbContext.cs` | #2 | `ConfigureConventions` و `OnModelCreating` | القيود والعلاقات | 6.9 |
| `Migrations/AppDbContextModelSnapshot.cs` | #2 | أعيد توليده | يطابق الـ models | 6.10 |
| `Models/User.cs` | #2 | `Role` افتراضيًا `Customer` | الـ default كان Admin | 6.6 |
| `Models/Product.cs` و `Order.cs` و `OrderItem.cs` | #2 | `double` إلى `decimal` | دقة المال | 6.7 |
| `DTOs/ProductDto.cs` و `OrderDto.cs` و `OrderItemDto.cs` | #2 | `double` إلى `decimal` | | 6.12 |
| `DTOs/CreateProductDto.cs` و `UpdateProductDto.cs` | #2 | `decimal` و ‎`[Price]`‎ و ‎`[Range]`‎ و ‎`[StringLength]`‎ | `400` بدل `500` | 6.12 |
| `DTOs/RegisterDto.cs` و `CreateOrderDto.cs` | #2 | ‎`[StringLength]`‎ | تطابق الأعمدة | 6.12 |
| `Interfaces/IProductRepository.cs` و `IProductService.cs` | #2 | `Task` إلى `Task<bool>`‎ في الحذف | الرفض نتيجة متوقعة | 6.13 |
| `Interfaces/IOrderService/IOrderService.cs` | #2 | `decimal CalculateTotalProducts` | | 6.13 |
| `Repositories/ProductRepository.cs` | #2 | معالجة 547 في `Delete` | | 6.16 |
| `Services/ProductService.cs` | #2 | تمرير الـ `bool` | | 6.15 |
| `Controllers/ProductController.cs` | #2 | `409 Conflict` | | 6.14 |
| `Services/OrderService.cs` | #2 | `decimal` في ثلاثة مواضع | | 6.18 |
| `README.md` | #2 | خطوات القاعدة الجديدة الآمنة | | 6.23 |

## 4. الملفات المحذوفة

| الملف | PR | لماذا حُذف؟ | من تولى دوره؟ |
| --- | --- | --- | --- |
| `Data/AppDbContextFactory.cs` | #2 | نص اتصال ثابت مختلف عن الـ API | `Program.cs` |
| `Migrations/20260608182525_AddUserIdToOrder.cs` و ‎`.Designer.cs` | #2 | تصميم يونيو القديم | `InitialCreate` |
| 220 ملفًا في `bin/`‎ و `obj/`‎ | #1 | ناتج build، وكان فيها نسخة من المفتاح | يعيد إنشاءها `dotnet build` |
| `ECommerceAPI.csproj.user` | #1 | إعدادات شخصية | كل مطور له ملفه |
| ‎`.gitignore.txt` | `239f254` | اسم خاطئ | ‎`.gitignore` |

## 5. الملفات التي لم تغيرها الـ PRs

| الملف | آخر تغيير منك | ملاحظة | الشرح |
| --- | --- | --- | --- |
| `Controllers/AuthController.cs` | `239f254` | تنسيق | 6.5 |
| `Controllers/OrderController.cs` | `239f254` | ❌ ثلاثة endpoints بلا فحص ملكية | 6.17 |
| `Repositories/OrderRepository.cs` | `239f254` | المنطق انتقل إلى الـ service | 6.19 |
| `Interfaces/IOrderRepository.cs` | `239f254` | يرجع entities لا DTOs | 6.13 |
| `DTOs/LoginDto.cs` | `fc2078c` | | 6.12 |
| `Payments/*.cs` و `Interfaces/IPayment.cs` | `239f254` | ❌ دفع شكلي | 6.20 |
| `enums/OrderStatusClass.cs` | `239f254` | | 5.7 |
| `enums/UserRoleClass.cs` | `fc2078c` | Admin = 0 | 6.6 |
| `Properties/launchSettings.json` و `ECommerceAPI.http` | `fc2078c` | | 6.21 |
| `WeatherForecast.cs` و `WeatherForecastController.cs` | `fc2078c` | قالب | 6.22 |
| `Interfaces/INotificationObserver.cs` | `fc2078c` | غير مستخدم | 6.22 |
| `.gitignore` | `c73e502` | | 6.21 |

## 6. قبل وبعد لأهم التغييرات

### 6.1 مصدر المفتاح في AuthService

**قبل (commit `239f254`): `Services/AuthService.cs` الأسطر 65–68**

```csharp
private string GenerateToken(User user)
{
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
```
**الكود الحالي: `Services/AuthService.cs` الأسطر 77–79**

```csharp
private string GenerateToken(User user)
{
    var credentials = new SigningCredentials(_jwt.CreateSigningKey(), SecurityAlgorithms.HmacSha256);
```

**الأثر:** المفتاح مُتحقق منه قبل أول طلب، ويبنيه كود واحد للتوقيع والتحقق.

### 6.2 حفظ المستخدم

**قبل (commit `239f254`): `Services/AuthService.cs` الأسطر 43–45**

```csharp
_context.Users.Add(user);
_context.SaveChanges();
return true;
```
**الكود الحالي: `Services/AuthService.cs` الأسطر 46–57**

```csharp
_context.Users.Add(user);
try
{
    _context.SaveChanges();
}
// Two requests can both pass the check above, so the unique index has the final word.
catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
{
    return false;
}

return true;
```

**الأثر:** الخاسر في السباق يرى `400` مفهومة بدل `500`.

### 6.3 إعداد الـ JWT

**قبل (commit `239f254`): `Program.cs` الأسطر 29–45**

```csharp
// ── JWT Authentication ─────────────────────────────────
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true
        };
    });
```
**الكود الحالي: `Program.cs` الأسطر 33–34**

```csharp
// ── JWT Authentication ─────────────────────────────────
builder.Services.AddJwtAuthentication(builder.Configuration);
```

**الأثر:** التفاصيل انتقلت إلى `Configuration/`‎، وأضيف تقييد الخوارزمية.

### 6.4 الـ Swagger

**قبل (commit `239f254`): `Program.cs` الأسطر 54–56**

```csharp
// ── Pipeline ──────────────────────────────────────────
app.UseSwagger();       // ✅ اتنقلت هنا
app.UseSwaggerUI();     // ✅ اتنقلت هنا
```
**الكود الحالي: `Program.cs` الأسطر 43–49**

```csharp
// ── Pipeline ──────────────────────────────────────────
// Swagger describes every endpoint, including admin ones, so only expose it in development.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();       // ✅ اتنقلت هنا
    app.UseSwaggerUI();     // ✅ اتنقلت هنا
}
```

### 6.5 حذف المنتج

**قبل (commit `239f254`): `Repositories/ProductRepository.cs` الأسطر 39–49**

```csharp
public async Task Delete(int id)
{
    var product = await context.Products
        .FirstOrDefaultAsync(p => p.Id == id);

    if (product != null)
    {
        context.Products.Remove(product);
        await context.SaveChangesAsync();
    }
}
```
**الكود الحالي: `Repositories/ProductRepository.cs` الأسطر 40–61**

```csharp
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
```
**قبل (commit `239f254`): `Controllers/ProductController.cs` الأسطر 97–98**

```csharp
await service.DeleteProduct(id);
return Ok("تم الحذف بنجاح");
```
**الكود الحالي: `Controllers/ProductController.cs` الأسطر 97–101**

```csharp
var deleted = await service.DeleteProduct(id);
if (!deleted)
    return Conflict("مينفعش تحذف منتج موجود في أوردرات");

return Ok("تم الحذف بنجاح");
```

**الأثر:** قبل: يُمحى السطر من الطلبات القديمة بـ cascade. بعد: `409` ويبقى التاريخ.

### 6.6 الدور الافتراضي

**قبل (commit `239f254`): `Models/User.cs` الأسطر 15–15**

```csharp
public UserRole Role { get; set; }
```
**الكود الحالي: `Models/User.cs` الأسطر 15–16**

```csharp
// Admin is 0, so without this default a user saved without a role would be an admin.
public UserRole Role { get; set; } = UserRole.Customer;
```

### 6.7 وصف قاعدة البيانات

**قبل (commit `239f254`): `Data/AppDbContext.cs` الأسطر 13–17**

```csharp
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}
```
**الكود الحالي: `Data/AppDbContext.cs` الأسطر 18–45**

```csharp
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
```

### 6.8 الـ DTO للمنتج

**قبل (commit `239f254`): `DTOs/CreateProductDto.cs` الأسطر 3–11**

```csharp
public class CreateProductDto
{
    public string ProductName { get; set; }
    public double Price { get; set; }
    public string Category { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }

}
```
**الكود الحالي: `DTOs/CreateProductDto.cs` الأسطر 6–19**

```csharp
public class CreateProductDto
{
    [StringLength(Limits.ProductName)]
    public string ProductName { get; set; }
    [Price]
    public decimal Price { get; set; }
    [StringLength(Limits.Category)]
    public string Category { get; set; }
    [Range(0, int.MaxValue)]
    public int Stock { get; set; }
    [StringLength(Limits.ImageUrl)]
    public string? ImageUrl { get; set; }

}
```

### 6.9 الأنواع المالية في OrderService

**قبل (commit `239f254`): `Services/OrderService.cs` الأسطر 82–83**

```csharp
var payment = PaymentFactory.Create(dto.PaymentMethod ?? "Cash");
var paid = payment.ProcessPayment((decimal)total);
```
**الكود الحالي: `Services/OrderService.cs` الأسطر 82–83**

```csharp
var payment = PaymentFactory.Create(dto.PaymentMethod ?? "Cash");
var paid = payment.ProcessPayment(total);
```

**الأثر:** اختفى التحويل ‎`(decimal)total`. كان الحساب بـ `double` ثم يُحوّل، فيُحوّل معه خطأ التقريب.

### 6.10 تغييرك الكبير: من Product.OrderId إلى OrderItem (نوفمبر)

**قبل (commit `fc2078c`): `Repositories/OrderRepository.cs` الأسطر 40–55**

```csharp
public void AddProductToOrder(int orderId, int productId)
{
    var order = context.Orders
        .Include(o => o.Products)
        .FirstOrDefault(o => o.ID == orderId);

    var product = context.Products
        .FirstOrDefault(p => p.Id == productId);

    if (order == null || product == null)
        return;

    order.Products.Add(product);

    context.SaveChanges();
}
```
**قبل (commit `239f254`): `Services/OrderService.cs` الأسطر 120–135**

```csharp
product.Stock -= quantity;

var existing = order.OrderItems.FirstOrDefault(oi => oi.ProductId == productId);
if (existing != null)
{
    existing.Quantity += quantity;
}
else
{
    order.OrderItems.Add(new OrderItem
    {
        ProductId = productId,
        Quantity = quantity,
        UnitPrice = product.Price
    });
}
```

**الأثر:** المنتج يباع لأكثر من طلب، وصارت هناك كمية وسعر وقت الشراء ومخزون.

## 7. التغييرات الكاسرة (Breaking Changes)

| التغيير | PR | من يتأثر |
| --- | --- | --- |
| يلزم `Jwt:Key` خارجي | #1 | كل من يشغل المشروع |
| كل الـ tokens القديمة مرفوضة | #1 | المستخدمون |
| الـ token ينتهي بعد ساعة | #1 | العملاء |
| الـ Swagger يرجع `404` خارج Development | #1 | |
| السعر السالب أو بأكثر من رقمين عشريين يعطي `400` | #2 | من ينشئ المنتجات |
| حذف منتج له طلبات يعطي `409` | #2 | الـ Admin |
| لا يعمل الكود على قاعدة بنتها الـ migration القديمة | #2 | أي قاعدة قديمة |

## 8. تأثير كل PR بالأرقام

| | PR #1 | PR #2 |
| --- | --- | --- |
| الملفات (بدون `bin` و `obj`) | 14 | 32 |
| الأسطر | +467 و −50 | +1062 و −305 |
| الاختبارات بعد الدمج | 16 | 27 |
| تغيير في قاعدة البيانات | لا | نعم، مخطط جديد |
