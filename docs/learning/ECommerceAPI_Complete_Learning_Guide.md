# دليل التعلم الكامل لمشروع ECommerceAPI

هذا الدليل يشرح الكود الموجود فعلًا في المشروع، لا كودًا مثاليًا. كل مقطع كود هنا منسوخ آليًا من الـ repository عند الـ commit `cde5c0a` (نتيجة دمج PR #2)، وفوقه اسم الملف وأرقام الأسطر. افتح الملف بجانب الدليل واقرأ الاثنين معًا.

## كيف تستخدم هذه المواد

| الملف | متى تستخدمه |
| --- | --- |
| `ECommerceAPI_Backend_Masterclass.pptx` | للمذاكرة السريعة والمراجعة البصرية |
| `ECommerceAPI_Complete_Learning_Guide.md` | للفهم العميق، وهو هذا الملف |
| `Architecture_Diagrams.md` | عندما تريد رؤية المسار كاملًا في رسم واحد |
| `Code_Changes_Reference.md` | عندما تسأل: ماذا تغير في هذا الملف ولماذا؟ |

اقرأ كل Module بهذا الترتيب: اقرأ الشرح، ثم افتح الكود الحقيقي، ثم أغلق الاثنين واشرح الفكرة بصوتك، ثم أجب عن أسئلة المقابلة قبل قراءة الإجابة. إذا لم تستطع الشرح بدون النظر، فأعد القراءة.

### خطة مذاكرة مقترحة

| اليوم | المحتوى | دليل الفهم |
| --- | --- | --- |
| 1 | Module 1 و 2 | ترسم الطبقات من الذاكرة |
| 2 | Module 3 | ترسم الجداول الأربعة والعلاقات والقيود |
| 3 | Module 4 | تشرح رحلة الـ token من login إلى endpoint محمي |
| 4 | Module 5 | تتتبع إنشاء order حتى جمل الـ SQL |
| 5 إلى 7 | Module 6 | تشرح كل ملف دون النظر إلى الشرح |
| 8 | Module 7 | تشغل الاختبارات وتشرح سبب الـ 8 skipped |
| 9 | Module 8 | تشرح كل مشكلة مفتوحة وحلها المقترح |
| 10 | Module 9 ثم بنك الأسئلة | تجيب عن الأسئلة دون مساعدة |

### رموز الحالة والأدلة

| الرمز | المعنى |
| --- | --- |
| ✅ | مُنفَّذ، وتم التحقق منه بتجربة أو اختبار |
| ⚠️ | مُنفَّذ جزئيًا |
| ❌ | مشكلة مفتوحة أو غير منفذة |

عندما ترى كلمة **مُجرَّب** فهذا يعني أن السلوك ظهر فعلًا عند تشغيل الـ API الحالي على SQL Server 2022 مؤقت يوم 2 يناير 2027. هذا الخادم ليس جهازك.

### ما لا يمكن التحقق منه

- **السطر الأصلي لمفتاح `Jwt:Key`:** تاريخ الـ Git أُعيدت كتابته يوم 1 يناير 2027 لحذف المفتاح المسرب، لذلك تظهر القيمة ‎`***REMOVED***`‎ في كل الـ commits القديمة. هذه ليست القيمة الأصلية، ولن تجد المفتاح في هذه المواد.
- **قاعدة البيانات على جهازك:** لا توجد نتيجة مسجلة تثبت أنك نفذت أوامر إنشاء `ECommerceApiDb` على SQL Server عندك. كل المخرجات المعروضة هنا من الخادم المؤقت.
- **ما قبل 8 يونيو 2026:** أول commit يحتوي مشروعًا كاملًا، فلا يمكن معرفة كيف كُتب خطوة بخطوة قبل ذلك.
- **تعليقات مثل «✅ اتنقلت هنا» في `Program.cs`:** تشير إلى تعديل أقدم من أول commit، ولا يوجد دليل على شكله السابق.

### من كتب ماذا؟

هذا مهم في المقابلة، لأن الأمانة في وصف دورك أفضل من الادعاء.

| المرحلة | الـ commits | المحتوى |
| --- | --- | --- |
| يونيو 2026 | `fc2078c` و `3788b7c` و `c73e502` | النسخة الأولى منك: كل product ينتمي إلى order واحد |
| نوفمبر 2026 | `239f254` | إعادة تصميمك الكبيرة: `OrderItem` و `Stock` والدفع و roles |
| PR #1 | من `e714682` إلى `fcfad22` | الأمان والإعدادات، كتبها Claude |
| PR #2 | `4c9804e` و `8b6a523` | قاعدة البيانات والـ migration الجديدة، كتبها Claude |

# Module 1: نظرة عامة على المشروع

## 1.1 ما هو ECommerceAPI؟

هو **Web API** لمتجر إلكتروني مبني بـ ASP.NET Core على .NET 10، ويستخدم EF Core للتعامل مع SQL Server. لا توجد واجهة رسومية: البرنامج يستقبل HTTP requests ويرد بـ JSON. الواجهة (مثل React لاحقًا) ستكون برنامجًا منفصلًا يستهلك هذا الـ API.

**المشكلة التي يحلها:** أي متجر يحتاج مكانًا واحدًا موثوقًا يجيب عن أسئلة مثل: من هذا المستخدم؟ ما المنتجات المتاحة؟ كم بقي في المخزون؟ كم ثمن هذا الطلب؟ لو تركنا هذه القواعد في الواجهة، لاستطاع أي شخص تغيير السعر من المتصفح. لذلك توضع القواعد في الـ backend.

## 1.2 المزايا وحالتها الحقيقية

| الميزة | الـ endpoint | من يستطيع | الحالة |
| --- | --- | --- | --- |
| التسجيل | `POST /api/auth/register` | الجميع | ✅ يعمل، لكن ⚠️ يقبل email غير صالح وكلمة مرور من حرف واحد |
| تسجيل الدخول | `POST /api/auth/login` | الجميع | ✅ ولا يوجد حد للمحاولات ❌ |
| عرض المنتجات والبحث | `GET /api/product` وفروعه | أي مستخدم مسجل | ⚠️ القرار أن يكون عامًا، والكود ما زال يطلب token |
| إدارة المنتجات | `POST` و `PUT` و `DELETE` على ‎`/api/product` | Admin | ✅ |
| إنشاء طلب | `POST /api/order` | أي مستخدم مسجل | ⚠️ يعمل، مع مشاكل التزامن والدفع |
| طلباتي | `GET /api/order/my_orders` | صاحب الطلبات | ✅ |
| كل الطلبات | `GET /api/order` | أي مستخدم مسجل | ❌ يجب أن يكون للـ Admin فقط |
| إجمالي طلب | `GET /api/order/{id}/total` | أي مستخدم مسجل | ❌ لا يفحص الملكية |
| إضافة منتج لطلب | `POST /api/order/{id}/add-product` | أي مستخدم مسجل | ❌ لا يفحص الملكية |
| تغيير حالة الطلب | `PUT /api/order/{id}/status` | Admin | ⚠️ يقبل أي انتقال بين الحالات |

## 1.3 المعمارية

المشروع **Layered Monolith**: برنامج واحد يُنشر كوحدة واحدة (monolith)، وداخله طبقات منظمة بالمجلدات (layered). كل طبقة تكلم التي تحتها.

```text
Client (Swagger / React)
   │  HTTP + JSON
   ▼
Middleware pipeline      Program.cs
   ▼
Controllers              يفهم HTTP فقط
   ▼  عبر interface
Services                 قواعد العمل
   ▼  عبر interface
Repositories             أسئلة البيانات
   ▼
AppDbContext (EF Core)   يحول LINQ إلى SQL
   ▼
SQL Server               ECommerceApiDb
```

**من معرفتك السابقة:** في الـ OOP تعلمت أن الـ class الجيد له مسؤولية واحدة. الطبقات هي نفس الفكرة على مستوى المشروع كله.

**الاستثناء الذي يجب أن تعرفه:** `AuthService` يستخدم `AppDbContext` مباشرة بدون repository، وليس له interface. سنناقش ذلك في Module 2.

## 1.4 خريطة المجلدات

| المجلد | مسؤوليته | لا يجب أن يحتوي |
| --- | --- | --- |
| `Controllers/`‎ | استقبال الطلب، فحص الدخول والدور، اختيار الـ status code | حسابات أو SQL |
| `Services/`‎ | قواعد العمل: المخزون، السعر، كلمات المرور | تفاصيل HTTP |
| `Repositories/`‎ | قراءة وكتابة البيانات عبر EF Core | قرارات تجارية |
| `Interfaces/`‎ | العقود بين الطبقات | تنفيذ |
| `Models/`‎ | الـ entities التي تصبح جداول | شكل الـ JSON |
| `DTOs/`‎ | شكل الـ request والـ response وقواعد التحقق | منطق عمل |
| `Data/`‎ | `AppDbContext` وحدود الأطوال `Limits` | |
| `Configuration/`‎ | إعدادات الـ JWT والتحقق منها | القيم السرية نفسها |
| `Migrations/`‎ | تاريخ تغيرات شكل قاعدة البيانات | |
| `Payments/`‎ | `Cash` و `Visa` و `PaymentFactory` | |
| `enums/`‎ | `OrderStatus` و `UserRole` | |
| `tests/`‎ | مشروع اختبارات منفصل | |
| `docs/decisions/`‎ | سجل القرارات المعمارية (ADR) | |

## 1.5 كيف تتواصل المكونات؟

مثال واحد يلخص المشروع: العميلة Sara تشتري 3 أقلام بسعر 99.99.

1. يرسل العميل `POST /api/order` ومعه token في الـ header.
2. الـ middleware يتحقق من الـ token ويملأ `User`.
3. الـ `OrderController` يقرأ رقم المستخدم من الـ token، لا من الـ body.
4. الـ `OrderService` يفحص الكمية والمخزون، ويأخذ السعر من قاعدة البيانات، لا من العميل.
5. الـ `OrderRepository` ينادي `SaveChanges()`‎ مرة واحدة.
6. يرسل EF Core جمل `INSERT` و `UPDATE` داخل transaction واحدة.
7. يرجع الرد `200` ومعه `totalPrice: 299.97`. **مُجرَّب.**

## 1.6 أسئلة مقابلة

**س: صف مشروعك في 30 ثانية.**
ج: Web API لمتجر بـ ASP.NET Core و EF Core و SQL Server. مقسم إلى controllers و services و repositories تتواصل عبر interfaces و Dependency Injection. يستخدم JWT مع دورين، Customer و Admin. قاعدة البيانات تُبنى من migration وتفرض قيودها بنفسها. المشروع غير جاهز للنشر، لأن فحص ملكية الطلبات ومنع البيع الزائد لم يُنفذا بعد.

**س: لماذا monolith وليس microservices؟**
ج: الحجم صغير: أربعة جداول ومطور واحد. الـ microservices تضيف شبكة ونشرًا ومراقبة واتساق بيانات موزعًا دون فائدة هنا. الطبقات الواضحة تسمح بالفصل لاحقًا إذا ظهرت حاجة.

# Module 2: أساسيات المعمارية

كل مفهوم هنا مشروح بنفس الترتيب: التعريف، المشكلة، ربطه بما تعرفه، مثاله في المشروع، المزايا والعيوب، الأخطاء الشائعة، ثم سؤال مقابلة.

## 2.1 ASP.NET Core Web API

**التعريف:** إطار عمل يستقبل HTTP requests ويوجه كل طلب إلى method في C#، ثم يحول النتيجة إلى JSON.

**المشكلة التي يحلها:** بدونه ستكتب بنفسك فتح المنفذ، وقراءة النص القادم من الشبكة، وتحليل الـ JSON، ومعالجة آلاف الطلبات المتزامنة.

**من معرفتك السابقة:** الـ `Main` في برنامج console ينتهي بعد آخر سطر. هنا `app.Run()`‎ يبقي البرنامج حيًا ينتظر الطلبات.

**في المشروع:** ملف `Program.cs` له نصفان. قبل `builder.Build()`‎ نسجل الخدمات، وبعده نرتب الـ middleware.

**المزايا:** أداء جيد، وأدوات أمان وإعدادات جاهزة. **العيوب:** أشياء كثيرة تحدث «في الخفاء» مثل الـ model binding، فيصعب التتبع في البداية.

**خطأ شائع:** محاولة تسجيل خدمة بعد `Build()`‎. في هذه المرحلة يكون الـ container قد أُغلق.

## 2.2 Controllers

**التعريف:** class ترث من `ControllerBase`، وكل method عامة فيها يمكن أن تكون endpoint.

**المشكلة:** نحتاج مترجمًا بين لغة HTTP (verbs و status codes و headers) ولغة C#.

**الكود الحالي: `Controllers/ProductController.cs` الأسطر 79–102**

```csharp
[HttpPut("{id}")]
[Authorize(Roles = "Admin")]
public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
{
    var success = await service.UpdateProduct(id, dto);
    if (!success)
        return NotFound("المنتج مش موجود");

    return Ok("تم التحديث");
}

[HttpDelete("{id}")]
[Authorize(Roles ="Admin")]
public async Task<IActionResult> Delete(int id)
{
    if (id <= 0)
        return BadRequest("ID غلط");

    var deleted = await service.DeleteProduct(id);
    if (!deleted)
        return Conflict("مينفعش تحذف منتج موجود في أوردرات");

    return Ok("تم الحذف بنجاح");
}
```

**كيف يعمل:**

1. الـ ‎`[Route("api/[controller]")]`‎ على الـ class يستبدل ‎`[controller]`‎ باسم الـ class بدون كلمة Controller، فيصبح `api/product`.
2. الـ ‎`[HttpPut("{id}")]`‎ يعني: طلب PUT على `api/product/5` يشغل هذه الـ method و `id = 5`.
3. الـ ‎`[FromBody]`‎ يحول الـ JSON إلى `UpdateProductDto`.
4. الـ ‎`[ApiController]`‎ يفحص قواعد الـ DTO قبل دخول الـ method، ويرد `400` تلقائيًا عند الخطأ.
5. الـ controller يترجم نتيجة الـ service إلى `200` أو `404` أو `409`.

**المزايا:** رقيق وسهل القراءة. **العيب:** ترجمة كل نتيجة يدويًا تتكرر، ولهذا يستخدم البعض معالجًا مركزيًا للأخطاء.

**أخطاء شائعة:** وضع حسابات السعر في الـ controller، أو إرجاع `200` دائمًا مع رسالة خطأ في النص.

**مثال حقيقي على خطأ باقٍ:** حذف منتج غير موجود يرجع `200` و«تم الحذف بنجاح»، لأن `Delete` ترجع `true` عندما لا تجد المنتج. **مُجرَّب.**

## 2.3 Service Layer

**التعريف:** طبقة تحتوي قواعد العمل، أي الجمل التي يفهمها صاحب المتجر: «لا تبع أكثر من المتاح»، «السعر وقت الشراء يبقى ثابتًا».

**المشكلة:** إذا وُضعت القواعد في الـ controller، فلن تستطيع استخدامها من background job أو اختبارها بدون HTTP.

**الكود الحالي: `Services/OrderService.cs` الأسطر 50–78**

```csharp
foreach (var item in dto.Items)
{
    var product = orderRepository.GetProductById(item.ProductId);
    if (product == null)
    {
        throw new InvalidOperationException($"المنتج رقم {item.ProductId} مش موجود");

    }
    if (item.Quantity <= 0)
    {
        throw new InvalidOperationException("الكمية لازم تكون أكبر من صفر");
    }

    if (product.Stock < item.Quantity)
    {
        throw new InvalidOperationException($"الكمية المتاحة من \"{product.ProductName}\" أقل من المطلوب");
    }

    product.Stock -= item.Quantity;

    order.OrderItems.Add(new OrderItem
    {
        ProductId = product.Id,
        Quantity = item.Quantity,
        UnitPrice = product.Price
    });

    total += product.Price * item.Quantity;
}
```

**في المشروع:** هذا الجزء لا يعرف شيئًا عن HTTP أو SQL. يعرف فقط منتجًا وكمية وقاعدة.

**العيب الظاهر:** `OrderService.CreateOrder` تفعل أشياء كثيرة معًا: التحقق والمخزون والسعر والدفع والتحويل إلى DTO. هذا يضعف مبدأ Single Responsibility.

**خطأ شائع:** service لا تفعل إلا تمرير النداء. هكذا كان `OrderService` في يونيو: كل method سطر واحد ينادي الـ repository، والمنطق كله في الـ repository.

## 2.4 Repository Pattern

**التعريف:** class تخفي طريقة تخزين البيانات خلف methods لها أسماء مفهومة مثل `GetOrdersWithItemsByUser`.

**المشكلة:** تكرار نفس الاستعلامات في أماكن كثيرة، وارتباط منطق العمل بتفاصيل EF Core.

**الكود الحالي: `Repositories/OrderRepository.cs` الأسطر 28–51**

```csharp
public Order? GetOrderWithItems(int orderId)
{
    return context.Orders
        .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
        .FirstOrDefault(o => o.ID == orderId);
}

public List<Order> GetAllOrdersWithItems()
{
    return context.Orders
        .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
        .ToList();
}

public List<Order> GetOrdersWithItemsByUser(int userId)
{
    return context.Orders
        .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
        .Where(o => o.UserId == userId)
        .ToList();
}
```

**المزايا:** الاستعلام في مكان واحد، ويمكن استبداله بـ fake في الاختبار.

**العيب الذي يسأل عنه المحاورون:** الـ `DbContext` نفسه يطبق بالفعل Unit of Work، والـ `DbSet` يشبه Repository. إضافة طبقة أخرى قد تكون تكرارًا. الرد المتزن: نقبل التكلفة هنا لأن لها فائدة في تسمية الاستعلامات وعزل الـ services، لكنها ليست إلزامية في كل مشروع.

**خطأ شائع في المشروع نفسه:** `IProductRepository.GetAll()`‎ ترجع كل المنتجات، ثم يصفّي `ProductService` في الذاكرة. الـ repository هنا أخفى المشكلة بدل حلها.

## 2.5 Interfaces

**التعريف:** عقد يصف ماذا يمكن أن تطلب، دون كيف يُنفذ.

**من معرفتك السابقة:** هو نفس الـ `interface` في OOP. الجديد هنا أن الـ framework هو من يختار الـ class المنفذة.

**الكود الحالي: `Interfaces/IProductRepository.cs` الأسطر 5–13**

```csharp
public interface IProductRepository
{
    Task<List<Product>> GetAll();
    Task<Product?> GetById(int id);
    Task Add(Product product);
    Task Update(Product product);
    /// <returns>False when orders still refer to the product, so it was not deleted.</returns>
    Task<bool> Delete(int id);
}
```

**المزايا:** يقلل الارتباط (loose coupling) ويسهل الاختبار. **العيب:** ملفات أكثر، و interface له تنفيذ واحد فقط قد لا يضيف شيئًا.

**لاحظ:** `AuthService` مسجل كـ class بدون interface. هذا ليس خطأ وظيفيًا، لكنه غير متسق مع بقية المشروع.

## 2.6 Models و Entities و DTOs

| | Entity (`Models/`) | DTO (`DTOs/`) |
| --- | --- | --- |
| تمثل | صفًا في جدول | شكل JSON داخل أو خارج |
| تتغير بسبب | تصميم قاعدة البيانات | احتياج العميل |
| مثال | `User` فيه `PasswordHash` | `RegisterDto` فيه `Password` |

**المشكلة التي تحلها الـ DTOs:**

1. **تسريب البيانات:** لو رجعنا `User` مباشرة لظهر `PasswordHash`.
2. **الـ over-posting:** لو استقبلنا `User` من العميل، لأرسل ‎`"role": 0` وأصبح Admin. الـ `RegisterDto` لا يحتوي `Role` أصلًا.
3. **الدوائر في الـ JSON:** الـ `Order` يشير إلى `OrderItems` وكل item يشير إلى `Order`.

**التحويل** بين الاثنين يتم يدويًا في `ToDto` و `MapToDto`. البديل مكتبة مثل AutoMapper. اليدوي أوضح وأسهل في التتبع لهذا الحجم.

**خطأ باقٍ في المشروع:** الخاصية `OrderDto.ProductName` لا يملؤها أي كود، فتظهر دائمًا `null`. **مُجرَّب.**

## 2.7 Dependency Injection (DI)

**التعريف:** الـ class لا تنشئ ما تحتاجه بـ `new`، بل تطلبه في الـ constructor، وشيء خارجي (الـ DI container) يعطيها إياه.

**المشكلة:** لو كتبت `new OrderRepository(new AppDbContext(...))`‎ داخل الـ service، فستعرف الـ service تفاصيل الاتصال، ولن تستطيع استبداله في الاختبار.

**من معرفتك السابقة:** هو الـ constructor العادي في OOP، لكن من يناديه هو الـ framework.

**الكود الحالي: `Program.cs` الأسطر 24–34**

```csharp
// ── Repositories ──────────────────────────────────────
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// ── Services ──────────────────────────────────────────
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<AuthService>();

// ── JWT Authentication ─────────────────────────────────
builder.Services.AddJwtAuthentication(builder.Configuration);
```

**خطوات التنفيذ عند وصول طلب إلى `OrderController`:**

1. الـ controller يطلب `IOrderService`.
2. الـ container يجد أن المسجل هو `OrderService`، وهي تطلب `IOrderRepository`.
3. المسجل هو `OrderRepository`، وهو يطلب `AppDbContext`.
4. الـ container يبني السلسلة من الأسفل إلى الأعلى ثم يسلم الـ controller جاهزًا.

**الـ Lifetimes:**

| النوع | متى يُنشأ | في المشروع |
| --- | --- | --- |
| Transient | كل مرة يُطلب | غير مستخدم صراحة |
| Scoped | مرة لكل HTTP request | الـ services والـ repositories والـ `AppDbContext` |
| Singleton | مرة لعمر البرنامج | `JwtOptionsValidator` |

**لماذا Scoped مهم هنا؟** داخل نفس الطلب، كل من يطلب `AppDbContext` يأخذ نفس الـ object. لذلك عندما يقرأ الـ repository المنتج ثم يخصم الـ service من `Stock`، يلاحظ نفس الـ context التغيير ويحفظه مع الطلب في `SaveChanges()`‎ واحدة.

**أخطاء شائعة:**

- حقن خدمة Scoped داخل Singleton (تسمى captive dependency)، فيعيش الـ `DbContext` للأبد ويستخدمه أكثر من طلب في نفس الوقت، وهو غير آمن لذلك.
- نسيان التسجيل، فيظهر الخطأ `Unable to resolve service for type ...`‎.

**العيب:** الخطأ يظهر وقت التشغيل، لا وقت الـ compile.

## 2.8 Middleware

**التعريف:** قطع كود مرتبة، يمر عليها كل طلب داخلًا ثم خارجًا. كل قطعة إما تكمل أو توقف الطلب.

**المشكلة:** أشياء مثل التحقق من الهوية مطلوبة في كل endpoint، ولا نريد تكرارها.

**الكود الحالي: `Program.cs` الأسطر 43–57**

```csharp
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
```

**ترتيب التنفيذ:**

1. الـ Swagger في بيئة Development فقط.
2. الـ `UseHttpsRedirection` يحول HTTP إلى HTTPS.
3. الـ `UseAuthentication` يقرأ الـ token ويملأ `HttpContext.User`. يجيب عن: من أنت؟
4. الـ `UseAuthorization` يقارن `User` مع ‎`[Authorize]`‎. يجيب عن: هل مسموح لك؟
5. الـ `MapControllers` يوصل الطلب إلى الـ action.

**خطأ شائع:** وضع `UseAuthorization` قبل `UseAuthentication`. عندها لا يكون `User` معروفًا وقت الفحص.

**ناقص في المشروع:** لا يوجد middleware لمعالجة الأخطاء (`UseExceptionHandler`) ولا CORS ولا rate limiting. سيحتاج الـ React frontend إلى CORS إذا عمل من origin مختلف.

## 2.9 Separation of Concerns و SOLID

**الـ Separation of Concerns:** كل جزء يهتم بأمر واحد. اختبار سريع: «إذا تغير X، كم ملفًا أعدل؟»

| المبدأ | المعنى | مثال جيد هنا | مثال يحتاج تحسينًا |
| --- | --- | --- | --- |
| **S** Single Responsibility | سبب واحد للتغيير | `JwtOptionsValidator` يتحقق فقط | `OrderService.CreateOrder` تجمع خمس مسؤوليات |
| **O** Open/Closed | تضيف دون تعديل القديم | إضافة class جديدة تنفذ `IPayment` | `PaymentFactory` تحتاج تعديل الـ `switch` لكل طريقة |
| **L** Liskov Substitution | أي تنفيذ يصلح مكان الآخر | `Cash` و `Visa` لهما نفس السلوك الخارجي | نجاح `Visa` الدائم يخدع من يعتمد على معنى العقد |
| **I** Interface Segregation | عقود صغيرة | `IPayment` فيه method واحدة | `IOrderRepository` فيه `GetProductById` الخاصة بالمنتجات |
| **D** Dependency Inversion | اعتمد على تجريد | الـ controllers تعتمد على `IOrderService` | `PaymentFactory` static، فلا يمكن حقن بديل لها |

## 2.10 Synchronous و Asynchronous

**التعريف:** الـ `await` يحرر الـ thread أثناء انتظار قاعدة البيانات، بدل أن يبقى واقفًا.

**من معرفتك السابقة:** تخيل نادلًا يأخذ طلبك ثم يخدم طاولة أخرى أثناء الطبخ، بدل الوقوف أمام المطبخ.

**في المشروع:** مسار المنتجات كله `async`، أما `AuthService` و `OrderService` فمتزامنان (`SaveChanges()`‎ وليس `SaveChangesAsync()`‎). النتيجة تحت ضغط عالٍ: threads كثيرة متوقفة بلا عمل. هذا استنتاج من قراءة الكود، ولم يُقَس بـ load test.

**خطأ شائع:** استخدام ‎`.Result` أو ‎`.Wait()`‎ لتحويل async إلى sync.

## 2.11 أسئلة مقابلة

**س: ما الفرق بين الـ service والـ repository؟**
ج: الـ service تقرر، والـ repository يجلب ويحفظ. «هل الكمية كافية؟» قرار في `OrderService`. «هات الطلب مع عناصره» استعلام في `OrderRepository`.

**س: لماذا `AddScoped` للـ `DbContext`؟**
ج: لأنه يمثل وحدة عمل واحدة وليس thread-safe. نسخة لكل request تجعل التغييرات المترابطة تُحفظ معًا وتمنع مشاركته بين الطلبات.

**س: هل الـ repository ضروري مع EF Core؟**
ج: لا. EF Core يوفر الفكرة أصلًا. أستخدمه هنا لتسمية الاستعلامات وعزلها، وأعرف تكلفته: كود إضافي، وخطر إخفاء استعلام سيئ مثل `GetAll` ثم التصفية في الذاكرة.

**س: كيف تختبر `OrderService` بدون قاعدة بيانات؟**
ج: أكتب fake ينفذ `IOrderRepository` ويرجع منتجات من الذاكرة. لا يوجد هذا الاختبار في المشروع حاليًا. الاختبارات الموجودة integration tests على قاعدة بيانات حقيقية.

# Module 3: قاعدة البيانات و EF Core

## 3.1 EF Core والـ ORM

**التعريف:** EF Core هو **ORM** (Object-Relational Mapper): يترجم بين objects في C# وصفوف في SQL Server.

**المشكلة:** بدونه تكتب SQL كنص، وتقرأ كل عمود بيدك، وتنسى parameter فتفتح باب SQL Injection.

**من معرفتك السابقة:** أنت تعرف `SELECT` و `JOIN`. الـ EF Core يكتبها لك من LINQ، ويمكنك رؤيتها في الـ log.

**الكود الحالي: `Repositories/OrderRepository.cs` الأسطر 53–56**

```csharp
public Product? GetProductById(int productId)
{
    return context.Products.FirstOrDefault(p => p.Id == productId);
}
```

الـ SQL الذي أرسله فعلًا (**مُجرَّب**، منقول من الـ log):

```sql
SELECT TOP(1) [p].[Id], [p].[Category], [p].[ImageUrl], [p].[Price], [p].[ProductName], [p].[Stock]
FROM [Products] AS [p]
WHERE [p].[Id] = @productId
```

لاحظ ‎`@productId`: القيمة ترسل كـ parameter، لا ملصوقة في النص. هذا يمنع SQL Injection هنا.

## 3.2 DbContext و DbSet

**الكود الحالي: `Data/AppDbContext.cs` الأسطر 6–21**

```csharp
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
```

- **الـ `DbContext`:** جلسة عمل مع قاعدة البيانات. يعرف الاتصال، ويتتبع التغييرات، ويحفظها.
- **الـ `DbSet<Product>`‎:** يمثل الجدول `Products` ونقطة بداية الاستعلامات.
- **الـ constructor:** يستقبل `DbContextOptions`، وفيها نوع قاعدة البيانات ونص الاتصال. الـ context نفسه لا يعرف من أين جاءت.
- **الـ `ConfigureConventions`:** قاعدة عامة: كل `decimal` يصبح `decimal(18,2)`‎.

**لا يوجد `DbSet<OrderItem>`‎**، ومع ذلك يوجد جدول `OrderItems`. السبب أن EF Core اكتشف الـ entity من العلاقة `Order.OrderItems`، ثم سميناه صراحة بـ `ToTable("OrderItems", ...)`‎.

### Change Tracking، أهم فكرة في الـ module

عندما تقرأ entity بدون `AsNoTracking()`‎، يحفظ الـ context نسخة من قيمها الأصلية. عند `SaveChanges()`‎ يقارن، ثم يكتب `UPDATE` لما تغير فقط.

```text
product = context.Products.First(...)     الحالة: Unchanged
product.Stock -= 3                        تغيير في الذاكرة فقط
context.SaveChanges()                     يقارن ثم يرسل UPDATE Products SET Stock = ...
```

هذا يفسر لماذا لا يوجد في `OrderService` أي سطر يقول «احفظ المنتج». المنتج مُتتبع، فحُفظ مع الطلب.

**مثال معاكس من المشروع:** `ProductRepository.Update` ينادي `context.Products.Update(product)`‎، وهذا يعلّم **كل** الأعمدة كمعدلة. عندما غيرت اسم المنتج فقط، كان الـ SQL (**مُجرَّب**):

```sql
UPDATE [Products] SET [Category] = @p0, [ImageUrl] = @p1, [Price] = @p2, [ProductName] = @p3, [Stock] = @p4
OUTPUT 1
WHERE [Id] = @p5;
```

المشكلة: لو بيعت قطعة بين قراءة المنتج وحفظ الاسم، فسيُكتب `Stock` القديم فوق الجديد. بما أن المنتج مُتتبع أصلًا، كان `SaveChangesAsync()`‎ وحده كافيًا.

## 3.3 Code First

**التعريف:** الـ classes هي المصدر، وقاعدة البيانات تُولد منها. العكس يسمى Database First.

**في المشروع:** `Models/`‎ مع `AppDbContext` هما المصدر. لا تعدل الجداول بيدك في SSMS، وإلا اختلفت عن الكود.

### كيف يصبح الـ entity جدولًا؟

ثلاث طبقات من القواعد، والأخيرة تغلب:

| الطبقة | مثال | النتيجة |
| --- | --- | --- |
| Conventions | خاصية اسمها `Id` أو `ID` | Primary Key مع `IDENTITY` |
| Conventions | `string?`‎ مقابل `string` مع ‎`<Nullable>enable` | `NULL` مقابل `NOT NULL` |
| Data Annotations | غير مستخدمة على الـ models هنا | |
| Fluent API | `HasMaxLength(200)`‎ في `OnModelCreating` | `nvarchar(200)`‎ |

| نوع C# | نوع SQL في المشروع | ملاحظة |
| --- | --- | --- |
| `int` | `int` | |
| `decimal` | `decimal(18,2)`‎ | 16 رقمًا قبل الفاصلة ورقمان بعدها |
| `string` | `nvarchar(n)`‎ | الحرف `n` يعني Unicode، وهو ضروري للعربية |
| `bool` | `bit` | 0 أو 1 |
| `DateTime` | `datetime2` | لا يحفظ المنطقة الزمنية |
| `enum` | `int` | يُحفظ الرقم لا الاسم |
| `List<OrderItem>`‎ | لا عمود له | علاقة، والمفتاح في الجدول الآخر |

**أثر خفي للـ `datetime2` (مُجرَّب):** عند إنشاء الطلب يرجع ‎`"2027-01-02T01:20:02.1703953Z"`‎، وعند قراءته لاحقًا يرجع نفس الوقت **بدون `Z`**. حرف `Z` يعني UTC، وهو معلومة في `DateTime.Kind` لا يحفظها `datetime2`. قد يفهمه المتصفح كتوقيت محلي فيظهر بفارق ساعات. مشكلة صغيرة غير محلولة.

## 3.4 مخطط قاعدة البيانات ECommerceApiDb

```mermaid
erDiagram
    Users ||--o{ Orders : "places (RESTRICT)"
    Orders ||--o{ OrderItems : "contains (CASCADE)"
    Products ||--o{ OrderItems : "sold as (RESTRICT)"
    Users {
        int Id PK
        nvarchar_100 Username
        nvarchar_256 Email UK
        nvarchar_256 PasswordHash
        int Role "CHECK 0 or 1"
    }
    Products {
        int Id PK
        nvarchar_200 ProductName
        decimal_18_2 Price "CHECK >= 0"
        nvarchar_100 Category
        int Stock "CHECK >= 0"
        nvarchar_2048 ImageUrl "NULL"
    }
    Orders {
        int ID PK
        decimal_18_2 TotalPrice "CHECK >= 0"
        int Status "CHECK 0..4"
        datetime2 CreatedAt
        nvarchar_500 ShippingAddress "NULL"
        nvarchar_50 PaymentMethod
        bit IsPaid
        int UserId FK
    }
    OrderItems {
        int Id PK
        int OrderId FK
        int ProductId FK
        int Quantity "CHECK > 0"
        decimal_18_2 UnitPrice "CHECK >= 0"
    }
```

يوجد أيضًا جدول خامس ‎`__EFMigrationsHistory`، ينشئه EF Core ليعرف ما طُبق من migrations.

## 3.5 المفاتيح والعلاقات

**الـ Primary Key:** يميز كل صف. الـ `IDENTITY(1,1)`‎ يعني أن SQL Server يولد الرقم.

**الـ Foreign Key:** عمود يشير إلى Primary Key في جدول آخر، ويرفض SQL Server قيمة لا وجود لها.

**الـ One-to-Many:** مستخدم واحد له طلبات كثيرة. المفتاح يوضع دائمًا في جهة «الكثير»: `Orders.UserId`.

**الـ Many-to-Many عبر جدول وسيط:** الطلب فيه منتجات كثيرة، والمنتج يظهر في طلبات كثيرة. الحل `OrderItems`، وفيه بيانات تخص العلاقة نفسها: `Quantity` و `UnitPrice`.

**قبل (commit `fc2078c`): `Models/Product.cs` الأسطر 3–13**

```csharp
public class Product
{
    public int Id { get; set; }
    public string ProductName { get; set; }
    public double Price { get; set; }
    public string Category { get; set; }

    public int OrderId { get; set; }
    public Order MyOrder { get; set; }

}
```

في يونيو كان المنتج يحمل `OrderId` واحدًا، أي أن القلم يباع مرة واحدة في التاريخ! وكان نقله إلى طلب آخر يحذفه من الأول. في نوفمبر أضفت أنت `OrderItem`، وهذا كان التصحيح الأهم في التصميم.

**الكود الحالي: `Models/OrderItem.cs` الأسطر 3–18**

```csharp
// جدول وسيط بين Order و Product (many-to-many) بدل الربط المباشر الغلط اللي كان موجود
public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; }

    public int Quantity { get; set; }

    // بنسجل السعر وقت الشراء عشان لو سعر المنتج اتغير بعدين، الأوردر القديم يفضل بسعره الأصلي
    public decimal UnitPrice { get; set; }
}
```

**لماذا `UnitPrice` مكرر رغم وجود `Products.Price`؟** لأنهما معلومتان مختلفتان: السعر الآن، والسعر وقت الشراء. لو رفعت السعر غدًا فلا يجب أن تتغير فاتورة أمس. هذا ليس تكرارًا خاطئًا (denormalization مقصود).

## 3.6 القيود: الـ API يتحقق أولًا، وقاعدة البيانات لها الكلمة الأخيرة

**الكود الحالي: `Data/AppDbContext.cs` الأسطر 23–45**

```csharp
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

### Unique Constraint عبر Unique Index

**المشكلة:** الكود يفحص «هل الـ email موجود؟» ثم يضيف. طلبان في نفس اللحظة قد يجدان أنه غير موجود، فيضيفان معًا. هذا النوع يسمى **check-then-act race condition**.

**الحل:** `HasIndex(u => u.Email).IsUnique()`‎. قاعدة البيانات هي المكان الوحيد الذي يرى الطلبين، فترفض الثاني بالخطأ 2601.

### Check Constraint

شرط يجب أن يحققه كل صف، مهما كان مصدره: الـ API أو script أو تعديل يدوي.

| القيد | الشرط |
| --- | --- |
| `CK_Users_Role` | `[Role] IN (0, 1)` |
| `CK_Products_Price` | `[Price] >= 0` |
| `CK_Products_Stock` | `[Stock] >= 0` |
| `CK_Orders_TotalPrice` | `[TotalPrice] >= 0` |
| `CK_Orders_Status` | `[Status] BETWEEN 0 AND 4` |
| `CK_OrderItems_Quantity` | `[Quantity] > 0` |
| `CK_OrderItems_UnitPrice` | `[UnitPrice] >= 0` |

**تكلفة:** إذا أضفت حالة سادسة إلى `OrderStatus`، فستحتاج migration تعدل `CK_Orders_Status`.

**حد مهم:** القيد `Stock >= 0` **لا يمنع البيع الزائد**. سترى السبب في Module 5.

## 3.7 Delete Behaviors

**الكود الحالي: `Data/AppDbContext.cs` الأسطر 57–75**

```csharp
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
```

| العلاقة | السلوك | المعنى |
| --- | --- | --- |
| User ← Orders | `Restrict` | لا يمكن حذف مستخدم له طلبات |
| Product ← OrderItems | `Restrict` | لا يمكن حذف منتج ظهر في طلب |
| Order ← OrderItems | `Cascade` | حذف الطلب يحذف عناصره |

**لماذا؟** الافتراضي في EF Core للعلاقة الإلزامية هو `Cascade`. قبل PR #2 كان حذف منتج يمحو سطره من الطلبات القديمة، بينما يبقى `TotalPrice` كما هو، فلا يتطابق الطلب مع مجموعه.

**ملاحظة دقيقة:** الـ `Restrict` في C# يظهر في SQL كـ `ON DELETE NO ACTION`. SQL Server لا يعرف كلمة RESTRICT.

**خطأ شائع:** الاعتقاد أن `Cascade` دائمًا أسهل. اسأل أولًا: هل لهذا الصف قيمة بعد حذف الأصل؟

## 3.8 Indexes

**التعريف:** بنية مرتبة تشبه فهرس الكتاب، تسمح بالوصول للصف دون قراءة الجدول كله.

| الـ index | النوع | يفيد في |
| --- | --- | --- |
| `PK_*`‎ | Clustered و unique | القراءة بالرقم. الجدول نفسه مرتب به |
| `IX_Users_Email` | Nonclustered و unique | login، ومنع تكرار الـ email |
| `IX_Orders_UserId` | Nonclustered | `my_orders` |
| `IX_OrderItems_OrderId` | Nonclustered | تحميل عناصر الطلب |
| `IX_OrderItems_ProductId` | Nonclustered | فحص هل المنتج مستخدم قبل حذفه |

الثلاثة الأخيرة أنشأها EF Core تلقائيًا لأنها foreign keys.

**الثمن:** كل `INSERT` و `UPDATE` يحدّث الـ indexes أيضًا.

**لماذا `HasMaxLength` شرط للـ index على Email؟** الطول الافتراضي `nvarchar(max)`‎ لا يمكن استخدامه كمفتاح index في SQL Server.

**خطأ شائع:** إضافة index على `Category` الآن. لن يفيد، لأن الـ API يقرأ كل المنتجات ثم يصفّي في الذاكرة. يجب نقل التصفية إلى SQL أولًا.

## 3.9 لماذا decimal(18,2) وليس double؟

الـ `double` يخزن الأرقام بالنظام الثنائي، ولا يستطيع تمثيل 0.1 بدقة، مثلما لا تستطيع كتابة 1/3 بالعشري. في فحص المشروع قبل التغيير أعطى `3 × 0.1` القيمة `0.30000000000000004`.

الـ `decimal` يخزن بالنظام العشري. الآن `3 × 99.99 = 299.97` تمامًا. **مُجرَّب.**

**ماذا لو أرسل العميل 10.005؟** كان SQL Server سيقربها بصمت. لذلك يرفضها `PriceAttribute` بـ `400` قبل أن تصل.

## 3.10 الـ Migrations

**التعريف:** ملف C# يصف خطوة تغيير في شكل قاعدة البيانات. هو بمثابة Git لشكل الجداول.

**المشكلة:** كيف تعرف كل نسخة من قاعدة البيانات ما ينقصها؟ وكيف يصل زميلك لنفس الشكل؟

| الملف | دوره |
| --- | --- |
| `20270102002202_InitialCreate.cs` | الـ `Up()`‎ ينفذ والـ `Down()`‎ يتراجع |
| `20270102002202_InitialCreate.Designer.cs` | صورة الـ model وقت هذه الـ migration |
| `AppDbContextModelSnapshot.cs` | صورة الـ model بعد آخر migration. تُقارن بها التغييرات القادمة |

**كيف يُولد؟** الأمر `dotnet ef migrations add Name` يقارن الـ models الحالية بالـ snapshot ويكتب الفرق.

### لماذا استُبدلت الـ migration القديمة؟

الـ migration القديمة `AddUserIdToOrder` وصفت تصميم يونيو. في نوفمبر تغيرت الـ models ولم تُنشأ migration جديدة. الكود كان يُبنى بلا خطأ، لكن طلبات المنتجات والطلبات كانت ترجع `500` على قاعدة مبنية من الـ migration.

الأخطر: عند توليد migration جديدة فوق القديمة، خمّن EF Core أن `Products.OrderId` **أُعيدت تسميته** إلى `Stock`، لأن الاثنين `int`. كان رقم الطلب 41 سيصبح مخزونًا قدره 41.

**الحل المختار:** قاعدة جديدة فارغة، وحذف القديمة، وتوليد `InitialCreate` بلا snapshot سابق. عندما يقارن EF Core مع «لا شيء»، لا يستطيع إلا أن ينشئ. وهذا آمن فقط لأن لا قاعدة مهمة تعتمد على الـ migration القديمة.

### ماذا حدث داخل SQL Server؟

هذا ما ظهر عند تشغيل `dotnet ef database update` على الخادم المؤقت:

1. إن لم توجد القاعدة: `CREATE DATABASE [ECommerceApiDb];`‎
2. أخذ قفل حتى لا تطبق عمليتان نفس الـ migration معًا (`Acquiring an exclusive lock for migration application`).
3. إنشاء ‎`__EFMigrationsHistory` إن لم يوجد، وقراءة ما طُبق.
4. بدء transaction، ثم إنشاء الجداول بالترتيب: `Products` و `Users`، ثم `Orders`، ثم `OrderItems`. الترتيب ضروري لأن الـ foreign key يحتاج الجدول المشار إليه أولًا.
5. إنشاء الـ indexes الأربعة.
6. إضافة صف إلى ‎`__EFMigrationsHistory`، ثم `COMMIT`.

جزء من الـ SQL الحقيقي (من `dotnet ef migrations script`):

```sql
BEGIN TRANSACTION;
CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY,
    [Username] nvarchar(100) NOT NULL,
    [Email] nvarchar(256) NOT NULL,
    [PasswordHash] nvarchar(256) NOT NULL,
    [Role] int NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
    CONSTRAINT [CK_Users_Role] CHECK ([Role] IN (0, 1))
);
-- باقي الجداول والـ indexes
CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20270102002202_InitialCreate', N'10.0.16');

COMMIT;
```

**إذا شغلت الأمر مرة ثانية:** يجد الصف في ‎`__EFMigrationsHistory` فلا يفعل شيئًا.

### قصة الاتصال الخاطئ، درس عملي

كان عندك في User Secrets نص اتصال يشير إلى `ECommerceDB2`، وهو يغلب `appsettings.Development.json`. أنت من لاحظ ذلك في المراجعة. لو شغلت `dotnet ef database update` دون انتباه لذهب إلى القاعدة الخطأ. عند تجربة هذا الموقف على قاعدة بديلة فشل الأمر، لكنه ترك جدول ‎`__EFMigrationsHistory` فارغًا هناك.

لذلك يطلب الـ README ثلاث خطوات: استبدال الـ secret، ثم التحقق بـ `dotnet ef dbcontext info`، ثم التنفيذ مع ‎`--connection` صريح.

## 3.11 إعداد SQL Server في Program.cs

**الكود الحالي: `Program.cs` الأسطر 11–22**

```csharp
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
```

- نقرأ نص الاتصال، ونوقف البرنامج برسالة واضحة إن غاب.
- الـ `UseSqlServer` يختار الـ provider.
- الـ `EnableRetryOnFailure` يعيد المحاولة عند أخطاء الاتصال المؤقتة. القيم الافتراضية: 6 محاولات كحد أقصى.

**أثر مستقبلي:** مع `EnableRetryOnFailure` لا يمكنك فتح transaction يدوية بـ `BeginTransaction()`‎ مباشرة. يجب تشغيلها داخل `CreateExecutionStrategy().Execute(...)`‎، لأن إعادة المحاولة يجب أن تعيد الكتلة كلها.

## 3.12 أسئلة مقابلة

**س: ما الفرق بين `DbContext` و `DbSet`؟**
ج: الـ `DbContext` هو الجلسة: اتصال وتتبع وحفظ. الـ `DbSet` باب لجدول واحد داخلها.

**س: متى تُرسل جملة الـ SQL؟**
ج: عند تنفيذ الاستعلام بـ `ToList` أو `FirstOrDefault` أو `Any`، وعند `SaveChanges`. بناء الـ `Where` وحده لا يرسل شيئًا، وهذا يسمى deferred execution.

**س: لماذا الـ unique index إذا كان الكود يفحص الـ email؟**
ج: الفحص ثم الإضافة خطوتان، وقد يدخل بينهما طلب آخر. الـ index يجعلهما قرارًا واحدًا داخل قاعدة البيانات. الفحص في الكود يبقى للرسالة السريعة.

**س: ماذا يحدث لو فشلت الـ migration في المنتصف؟**
ج: كل migration هنا في transaction، فيتراجع ما أنشأته من جداول. لكن إنشاء قاعدة البيانات نفسها وجدول التاريخ يتمان قبلها.

**س: لماذا لا ينادي المشروع `Migrate()`‎ عند بدء التشغيل؟**
ج: تغيير الـ schema خطوة تحتاج قرارًا ومراجعة، وعند تشغيل أكثر من نسخة قد تحاول كلها معًا، كما أن حساب التطبيق سيحتاج صلاحية تعديل الجداول.

# Module 4: Authentication والأمان

## 4.1 Authentication مقابل Authorization

| | Authentication | Authorization |
| --- | --- | --- |
| السؤال | من أنت؟ | هل مسموح لك؟ |
| المثال | email وكلمة مرور، ثم token | ‎`[Authorize(Roles = "Admin")]`‎ |
| عند الفشل | `401 Unauthorized` | `403 Forbidden` |
| في الـ pipeline | `UseAuthentication` | `UseAuthorization` |

**فخ في الأسماء:** الكود `401` اسمه Unauthorized لكنه يعني «لم أعرف من أنت».

يوجد مستوى ثالث ينقص المشروع: **ملكية المورد** (resource ownership). Omar مسجل ودوره صحيح، لكن هل الطلب رقم 1 ملكه؟ الـ ‎`[Authorize]`‎ لا يستطيع الإجابة، لأن الإجابة في قاعدة البيانات.

## 4.2 تخزين كلمات المرور

**المشكلة:** لو تسربت قاعدة البيانات وفيها كلمات المرور نصًا، ضاع كل حساب، وغالبًا حسابات المستخدم في مواقع أخرى.

**الـ Hashing:** دالة باتجاه واحد. تستطيع حساب الـ hash من كلمة المرور، ولا تستطيع العكس. يختلف عن **Encryption** الذي يمكن فكه بالمفتاح.

المشروع يستخدم `PasswordHasher<User>`‎ من ASP.NET Core Identity. الصيغة الافتراضية (V3) هي:

| الجزء | القيمة | الفائدة |
| --- | --- | --- |
| الخوارزمية | PBKDF2 مع HMAC-SHA512 | مصممة لكلمات المرور |
| الـ Salt | 128 بت عشوائي لكل مستخدم | نفس كلمة المرور تعطي hash مختلفًا |
| التكرار | 100,000 مرة | يبطئ التخمين |
| الناتج | 84 حرف Base64 يبدأ بـ `AQAAAA` | يحتوي الـ salt والإعدادات مع الـ hash |

الطول 84 والبداية `AQAAAA` ظهرا فعلًا في الجدول (**مُجرَّب**)، وهذا يفسر لماذا يكفي `nvarchar(256)`‎.

**خطأ شائع:** استخدام SHA-256 مباشرة لكلمات المرور. هو سريع جدًا، والسرعة هنا في صالح المهاجم.

**لاحظ استخدامين مختلفين في المشروع:** الـ SHA-256 مستخدم في `JwtOptions.HashKey` للتعرف على مفتاح قديم عشوائي، وهذا مقبول. أما كلمات المرور فلها `PasswordHasher`.

## 4.3 تتبع التسجيل (Registration)

**الكود الحالي: `Services/AuthService.cs` الأسطر 31–58**

```csharp
public bool Register(RegisterDto dto)
{
    // لو الإيميل موجود  قبل كدا
    if (_context.Users.Any(u => u.Email == dto.Email))
        return false;

    var user = new User
    {
        Username = dto.Username,
        Email = dto.Email,
        Role = ECommerceAPI.enums.UserRoleClass.UserRole.Customer
    };

    user.PasswordHash = _hasher.HashPassword(user, dto.Password);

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
}
```

مسار `POST /api/auth/register`:

1. الـ model binding يحول الـ JSON إلى `RegisterDto`.
2. الـ ‎`[ApiController]`‎ يفحص ‎`[StringLength]`‎ والحقول الإلزامية. الحقل الناقص يعطي `400` قبل دخول الكود.
3. الـ `AuthController.Register` ينادي ‎`_authService.Register(dto)`‎.
4. الـ `Any(...)`‎ يرسل استعلام `EXISTS`. إن وُجد الـ email ترجع `false`.
5. يُنشأ `User` بدور `Customer` مكتوب في الكود. العميل لا يستطيع اختيار دوره.
6. الـ `HashPassword` ينتج الـ hash. كلمة المرور الأصلية لا تُحفظ.
7. الـ `SaveChanges()`‎ يرسل `INSERT`.
8. إن سبقنا طلب آخر بنفس الـ email، يرمي SQL Server الخطأ 2601، فيحوله الـ `catch` إلى `false`.
9. الـ controller يرجع `200` أو `400`.

**الـ exception filter:** الجزء `when (ex.InnerException is SqlException { Number: 2601 or 2627 })`‎ يعني: أمسك هذا الخطأ تحديدًا، واترك أي خطأ آخر يظهر. الرقم 2601 لـ unique index، و 2627 لـ unique constraint أو primary key.

**ناقص:** لا يوجد ‎`[EmailAddress]`‎ ولا حد أدنى لكلمة المرور. التسجيل بـ `not-an-email` وكلمة مرور `1` نجح. **مُجرَّب.**

## 4.4 تتبع تسجيل الدخول (Login)

**الكود الحالي: `Services/AuthService.cs` الأسطر 60–75**

```csharp
public string? Login(LoginDto dto)
{
    var user = _context.Users.FirstOrDefault(u => u.Email == dto.Email);
    if (user == null)
    {
        return null;
    }

    var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
    if (result == PasswordVerificationResult.Failed)
    {
        return null;
    }

    return GenerateToken(user);
}
```

1. البحث بالـ email. هذا يستخدم `IX_Users_Email`.
2. غير موجود: ترجع `null`.
3. الـ `VerifyHashedPassword` تقرأ الـ salt من الـ hash المخزن، وتعيد الحساب على كلمة المرور المرسلة، وتقارن.
4. فشل: `null`. الـ controller يحول `null` إلى `401` برسالة واحدة للحالتين.
5. نجاح: `GenerateToken(user)`‎.

**لماذا رسالة واحدة؟** حتى لا يعرف المهاجم هل الـ email مسجل. لكن الحماية غير كاملة: الـ email غير الموجود يرد أسرع لأنه لا يحسب hash. قيس ذلك في الفحص الأول: حوالي 7 ms مقابل 64 ms. كما أن التسجيل نفسه يقول «الإيميل مستخدم بالفعل».

## 4.5 ما هو JWT؟

**التعريف:** JSON Web Token، نص موقّع يحمل معلومات عن المستخدم.

**المشكلة:** الـ HTTP لا يتذكر. بعد login كيف يعرف الطلب التالي من أنت؟ الحل التقليدي session محفوظة في الخادم. الـ JWT يضع المعلومات عند العميل مع توقيع يمنع تعديلها، فلا يحتاج الخادم أن يحفظ شيئًا (stateless).

**من معرفتك السابقة:** يشبه بطاقة طالب مختومة. أي موظف يقرأها، والختم يثبت أنها أصلية. ومن يملك الختم يصنع بطاقات، وهذه كانت مشكلة المفتاح المسرب بالضبط.

### البنية: ثلاثة أجزاء بينها نقطة

`header.payload.signature`

هذا token حقيقي من التجربة بعد فك الترميز:

```json
{"alg":"HS256","typ":"JWT"}
```

```json
{
  "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier": "2",
  "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name": "sara",
  "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress": "sara@example.test",
  "http://schemas.microsoft.com/ws/2008/06/identity/claims/role": "Customer",
  "exp": 1798856401,
  "iss": "ECommerceAPI",
  "aud": "ECommerceClient"
}
```

الأسماء الطويلة هي قيم `ClaimTypes.NameIdentifier` وأخواتها في .NET.

**تحذير:** الـ payload **ليس مشفرًا**، بل مرمّز بـ Base64Url فقط. أي شخص يقرؤه. لا تضع فيه سرًا.

## 4.6 إنشاء الـ token

**الكود الحالي: `Services/AuthService.cs` الأسطر 77–98**

```csharp
private string GenerateToken(User user)
{
    var credentials = new SigningCredentials(_jwt.CreateSigningKey(), SecurityAlgorithms.HmacSha256);

    var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name,           user.Username),
        new Claim(ClaimTypes.Email,          user.Email),
        new Claim(ClaimTypes.Role,           user.Role.ToString())
    };

    var token = new JwtSecurityToken(
        issuer: _jwt.Issuer,
        audience: _jwt.Audience,
        claims: claims,
        expires: DateTime.UtcNow.AddHours(1),
        signingCredentials: credentials
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
}
```

- **الـ Claims:** جمل عن المستخدم: رقمه واسمه و email ودوره. الـ `OrderController` يقرأ `NameIdentifier` ليعرف صاحب الطلب.
- **الـ Issuer:** من أصدر الـ token (`ECommerceAPI`).
- **الـ Audience:** لمن هو موجه (`ECommerceClient`).
- **الـ Expiration:** ساعة واحدة، بـ `UtcNow` لا `Now`.
- **الـ Signing Key:** السر الذي يُنتج التوقيع.

**الـ HS256 = HMAC + SHA-256:** خوارزمية متماثلة (symmetric): نفس المفتاح يوقّع ويتحقق.

```text
signature = HMACSHA256( base64url(header) + "." + base64url(payload), key )
```

لو غيّر المهاجم `Customer` إلى `Admin`، يتغير المدخل فلا يطابق التوقيع. ولحساب توقيع جديد يحتاج المفتاح.

| | HS256 | RS256 |
| --- | --- | --- |
| المفاتيح | مفتاح واحد سري | خاص للتوقيع وعام للتحقق |
| يناسب | API واحد يوقّع ويتحقق، مثل مشروعنا | خدمات كثيرة تتحقق فقط |

## 4.7 التحقق من الـ token

**الكود الحالي: `Configuration/JwtAuthenticationExtensions.cs` الأسطر 24–34**

```csharp
bearer.TokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuerSigningKey = true,
    IssuerSigningKey = jwt.CreateSigningKey(),
    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
    ValidateIssuer = true,
    ValidIssuer = jwt.Issuer,
    ValidateAudience = true,
    ValidAudience = jwt.Audience,
    ValidateLifetime = true
};
```

| الإعداد | يمنع |
| --- | --- |
| `IssuerSigningKey` | token موقّع بمفتاح آخر |
| `ValidAlgorithms` | خوارزمية غير متوقعة |
| `ValidateIssuer` | token أصدره نظام آخر |
| `ValidateAudience` | token موجه لتطبيق آخر |
| `ValidateLifetime` | token منتهي |

**تفصيل يعرفه القليل:** قيمة `ClockSkew` الافتراضية 5 دقائق، لتعويض فروق الساعات. المشروع لم يغيرها، فالـ token يُقبل عمليًا حتى حوالي 65 دقيقة.

**ماذا يحدث عند طلب محمي؟**

1. العميل يرسل `Authorization: Bearer <token>`‎.
2. الـ `UseAuthentication` يستخرج الـ token ويتحقق من كل ما سبق، ويبني `User` من الـ claims.
3. الـ `UseAuthorization` يرى ‎`[Authorize(Roles = "Admin")]`‎ ويبحث عن claim الدور.
4. لا token أو token فاسد: `401`. دور خاطئ: `403`. **مُجرَّب.**

عند العبث بآخر ثلاثة أحرف من التوقيع كان الرد (**مُجرَّب**):

```text
401  WWW-Authenticate: Bearer error="invalid_token", error_description="The signature key was not found"
```

**نتيجة مهمة:** الدور يُقرأ من الـ token، لا من قاعدة البيانات. لو سحبت صلاحية Admin من شخص، فسيبقى Admin حتى ينتهي الـ token. لذلك كان تقصير المدة من 24 ساعة إلى ساعة ذا قيمة. ولنفس السبب يجب أن يسجل الدخول من جديد من أصبح Admin.

## 4.8 الإعدادات والأسرار

### Configuration Providers

‏ASP.NET Core يقرأ الإعدادات من مصادر بالترتيب، **والأخير يغلب**:

1. `appsettings.json`
2. `appsettings.{Environment}.json`
3. الـ User Secrets، في Development فقط
4. الـ Environment variables
5. الـ Command line

المفتاح `Jwt:Key` يُكتب في متغيرات البيئة `Jwt__Key` بشرطتين سفليتين.

### User Secrets

ملف JSON في ملف المستخدم على جهازك، خارج مجلد المشروع، فلا يدخل Git. يربطه بالمشروع `UserSecretsId` في ‎`.csproj`.

**سوء فهم شائع:** User Secrets **ليست مشفرة**. تحميك من النشر بالخطأ في Git، لا ممن يملك جهازك. للإنتاج نستخدم متغيرات البيئة أو secret provider مثل Azure Key Vault.

## 4.9 ماذا غيّر PR #1 ولماذا؟

**المشكلة الأصلية:** مفتاح التوقيع كان في `appsettings.json` في repository عام. أي قارئ يستطيع توقيع token بدور Admin. في الفحص الأول جُرب ذلك على نسخة محلية ونجح.

| التغيير | السبب | الأثر |
| --- | --- | --- |
| حذف المفتاح من `appsettings.json` | السر لا يعيش مع الكود | تحتاج إنشاء مفتاحك محليًا |
| `JwtOptions` بدل قراءة نصوص متفرقة | مكان واحد مكتوب النوع | التوقيع والتحقق يستخدمان نفس القيم |
| `JwtOptionsValidator` مع `ValidateOnStart` | الفشل مبكرًا وبوضوح | البرنامج لا يبدأ بإعداد ناقص |
| رفض المفتاح المنشور بالـ hash | قد ينسخه أحد من نسخة قديمة | المفتاح القديم ميت للأبد |
| `ValidAlgorithms = [HmacSha256]`‎ | قبول ما نتوقعه فقط | HS512 مرفوض |
| مدة ساعة بدل 24 | لا يوجد إلغاء للـ token | تسجيل دخول أكثر |
| نص الاتصال إلى ملف Development | لا ترجع بيئة أخرى بصمت لقاعدة محلية | فشل واضح إن غاب |
| الـ Swagger في Development فقط | يسرد كل الـ endpoints | `404` في Production |
| ملفات `bin` و `obj` خارج التتبع | مخرجات build لا مصدر | 220 ملفًا أقل |
| تحديث EF Core و Swashbuckle | تحذيرات أمنية في NuGet | |
| حذف `Microsoft.AspNetCore.OpenApi` | غير مستخدم | |
| أول مشروع اختبارات | إثبات كل ما سبق | 16 اختبارًا |

### هل حذف المفتاح من Git يكفي؟

لا. Git يحفظ كل نسخة، وربما نسخه أحد. العلاج الحقيقي هو **rotation**: مفتاح جديد يجعل القديم بلا قيمة. تنظيف التاريخ كان خطوة إضافية، تمت بإعادة كتابة الـ commits ونشرها في repository جديد بنفس الاسم.

**ممنوع:** لا ترفع (push) من أي نسخة محلية أقدم من 1 يناير 2027، لأنها تحتوي المفتاح القديم.

## 4.10 أسئلة مقابلة

**س: هل يستطيع المستخدم تعديل دوره داخل الـ JWT؟**
ج: يستطيع تعديل النص، لكن التوقيع لن يطابق فيُرفض بـ `401`. الحماية كلها في سرية المفتاح.

**س: كيف تلغي JWT قبل انتهائه؟**
ج: لا يمكن مباشرة لأنه stateless. الخيارات: عمر قصير مع refresh token محفوظ في الخادم، أو denylist، أو رقم نسخة للمستخدم يُفحص مع كل طلب. المشروع يستخدم العمر القصير فقط حاليًا.

**س: ما الفرق بين 401 و 403؟**
ج: 401: لم تثبت هويتك. 403: عرفتك لكن لا تملك الصلاحية.

**س: لماذا salt؟**
ج: يجعل كلمتي مرور متطابقتين تنتجان hash مختلفًا، فيفشل rainbow table، ولا يكشف الجدول من يشترك في نفس الكلمة.

**س: سربت مفتاحًا في GitHub، ماذا تفعل؟**
ج: أغيّره فورًا أولًا. ثم أبحث عن استخدام غير مشروع، وأنقل السر خارج الكود، وأمنع تكرار ذلك بفحص آلي. تنظيف التاريخ مفيد لكنه ليس الحماية.

# Module 5: المنتجات والطلبات

## 5.1 مسار أي طلب

```text
HTTP Request → Middleware → Controller → Service → Repository → EF Core → SQL Server
HTTP Response ← JSON ← DTO ← Entity ← Rows
```

## 5.2 عمليات المنتجات

| العملية | Controller | Service | Repository | SQL |
| --- | --- | --- | --- | --- |
| الكل | `GetAll` | `GetAllProducts` | `GetAll` | `SELECT` بدون `WHERE` |
| بحث | `Search` | `Search` | `GetAll` | `SELECT` بدون `WHERE` |
| حسب الفئة | `GetByCategory` | `GetByCategory` | `GetAll` | `SELECT` بدون `WHERE` |
| إضافة | `AddProduct` | `AddProduct` | `Add` | `INSERT` |
| تعديل | `Update` | `UpdateProduct` | `GetById` ثم `Update` | `SELECT` ثم `UPDATE` |
| حذف | `Delete` | `DeleteProduct` | `Delete` | `SELECT` ثم `DELETE` |

لاحظ أن البحث والتصفية لا يصلان إلى SQL:

**الكود الحالي: `Services/ProductService.cs` الأسطر 40–53**

```csharp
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
```

الـ `await repo.GetAll()`‎ تنتهي بـ `ToListAsync()`‎، فتصل كل الصفوف إلى الذاكرة، ثم يعمل `Where` على `List` عادية. مع 10 منتجات لا تشعر بشيء. مع 20,000 منتج قرأ الفحص الأول الجدول كله ليرجع صفًا واحدًا.

**الفرق بين `IQueryable` و `IEnumerable`:** الأول يبني SQL ويصفّي في قاعدة البيانات، والثاني يعمل في ذاكرة البرنامج. هذا سؤال مقابلة شائع، ومشروعك فيه المثال الحي.

### تتبع إضافة منتج: `POST /api/product`

1. الـ ‎`[Authorize(Roles = "Admin")]`‎: الـ Customer يأخذ `403`. **مُجرَّب.**
2. الـ validation من `CreateProductDto`: سعر `10.005` يرجع `400` مع `Price must be between 0 and ... with at most two decimals.`‎ **مُجرَّب.**
3. الـ `ProductService.AddProduct` ينشئ `Product` من الـ DTO.
4. الـ `ProductRepository.Add` ينادي `Add` ثم `SaveChangesAsync`.
5. الـ SQL: `INSERT INTO [Products] (...) OUTPUT INSERTED.[Id] VALUES (...)`‎. الـ `OUTPUT` يعيد الرقم المولد إلى الـ object.
6. الرد `200` ومعه نفس الـ DTO. **ملاحظة:** لا يرجع رقم المنتج الجديد. الأفضل `201 Created` مع الـ `Id`.

### تتبع الحذف: `DELETE /api/product/{id}`‎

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

1. قراءة المنتج.
2. محاولة `DELETE`.
3. إن كان في طلب، يرفض الـ foreign key بالخطأ 547.
4. يصعد `false` إلى الـ service ثم الـ controller، فيصبح `409 Conflict`. **مُجرَّب.**

**لماذا لا نفحص أولًا هل له طلبات؟** لأن طلبًا قد يدخل بين الفحص والحذف. نحاول ونترك قاعدة البيانات تقرر. نفس فكرة الـ email.

## 5.3 إنشاء الطلب

**الكود الحالي: `Controllers/OrderController.cs` الأسطر 36–49**

```csharp
[HttpPost]
[Authorize]
public IActionResult CreateOrder([FromBody] CreateOrderDto OrderDTO)
{
    try
    {
        var order = service.CreateOrder(GetUserId(), OrderDTO);
        return Ok(order);
    }
    catch (InvalidOperationException ex)
    {
        return BadRequest(ex.Message);
    }
}
```

**أهم سطر أمني:** `service.CreateOrder(GetUserId(), OrderDTO)`‎. رقم المستخدم يأتي من الـ token الموقّع، لا من الـ body. لو كان في الـ DTO لاشترى أي شخص باسم غيره.

**الكود الحالي: `Services/OrderService.cs` الأسطر 34–96**

```csharp
public OrderDto CreateOrder(int userId, CreateOrderDto dto)
{
    if (dto.Items == null || !dto.Items.Any())
    {
        throw new InvalidOperationException("لازم تضيف منتج واحد على الأقل في الأوردر");
    }
    var order = new Order
    {
        UserId = userId,
        ShippingAddress = dto.ShippingAddress,
        Status = OrderStatus.Pending,
        CreatedAt = DateTime.UtcNow
    };

    decimal total = 0;

    foreach (var item in dto.Items)
    {
        var product = orderRepository.GetProductById(item.ProductId);
        if (product == null)
        {
            throw new InvalidOperationException($"المنتج رقم {item.ProductId} مش موجود");

        }
        if (item.Quantity <= 0)
        {
            throw new InvalidOperationException("الكمية لازم تكون أكبر من صفر");
        }

        if (product.Stock < item.Quantity)
        {
            throw new InvalidOperationException($"الكمية المتاحة من \"{product.ProductName}\" أقل من المطلوب");
        }

        product.Stock -= item.Quantity;

        order.OrderItems.Add(new OrderItem
        {
            ProductId = product.Id,
            Quantity = item.Quantity,
            UnitPrice = product.Price
        });

        total += product.Price * item.Quantity;
    }

    order.TotalPrice = total;

    var payment = PaymentFactory.Create(dto.PaymentMethod ?? "Cash");
    var paid = payment.ProcessPayment(total);

    if (!paid)
    {
        throw new InvalidOperationException("فشلت عملية الدفع");
    }

    order.PaymentMethod = dto.PaymentMethod ?? "Cash";
    order.IsPaid = paid;

    orderRepository.AddOrder(order);

    return MapToDto(order);
}
```

### التتبع خطوة بخطوة

المثال: 3 أقلام بسعر 99.99، والمخزون 10.

| الخطوة | السطر | ماذا يحدث | قاعدة البيانات |
| --- | --- | --- | --- |
| 1 | 36 | رفض الطلب الفارغ | لا شيء |
| 2 | 40 | `Order` جديد بحالة `Pending` | لا شيء |
| 3 | 52 | قراءة المنتج | `SELECT` |
| 4 | 53 إلى 66 | فحص الوجود والكمية والمخزون | لا شيء |
| 5 | 68 | `Stock` يصبح 7 **في الذاكرة** | لا شيء |
| 6 | 70 | إضافة `OrderItem` بسعر المنتج الحالي | لا شيء |
| 7 | 77 | الإجمالي 299.97 | لا شيء |
| 8 | 82 | «الدفع» | لا شيء |
| 9 | 93 | `AddOrder` ثم `SaveChanges` | كل الكتابة هنا |
| 10 | 95 | تحويل إلى `OrderDto` | لا شيء |

### الـ SQL الفعلي للحفظ (مُجرَّب)

```sql
INSERT INTO [Orders] ([CreatedAt], [IsPaid], [PaymentMethod], [ShippingAddress], [Status], [TotalPrice], [UserId])
OUTPUT INSERTED.[ID]
VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6);
UPDATE [Products] SET [Stock] = @p7
OUTPUT 1
WHERE [Id] = @p8;
```

ثم بعد معرفة رقم الطلب:

```sql
INSERT INTO [OrderItems] ([OrderId], [ProductId], [Quantity], [UnitPrice])
OUTPUT INSERTED.[Id]
VALUES (@p9, @p10, @p11, @p12);
```

### الـ Atomicity: ما يعمل فعلًا ✅

الـ `SaveChanges()`‎ الواحدة تغلف كل الجمل في **transaction** واحدة. إما يُحفظ الطلب وعناصره وخصم المخزون معًا، أو لا شيء. وإذا رُمي exception قبلها (مثل طريقة دفع غير معروفة)، فالخصم كان في الذاكرة فقط ويختفي مع انتهاء الطلب.

**من أين جاء اسم المنتج في الرد؟** الـ `OrderItem` أُنشئ بـ `ProductId` فقط، ومع ذلك ظهر ‎`"productName": "Pen"`‎. السبب أن المنتج مُتتبع في نفس الـ context، فربط EF Core الخاصية `Product` تلقائيًا. يسمى ذلك relationship fixup.

## 5.4 المشكلة الكبرى: البيع الزائد ❌

**التجربة على الكود الحالي:** منتج مخزونه 10، و 40 طلب شراء متزامن، كل طلب قطعة.

| المتوقع | الفعلي |
| --- | --- |
| 10 طلبات ناجحة | **40** طلبًا ناجحًا |
| المخزون 0 | المخزون **5** |

**لماذا؟** انظر إلى `UPDATE` بالأعلى: يكتب ‎`[Stock] = @p7`، أي **قيمة محسوبة مسبقًا**، لا `Stock - 1`.

```text
الزمن   طلب A                     طلب B                     قاعدة البيانات
t1      يقرأ Stock = 10                                     10
t2                                يقرأ Stock = 10           10
t3      10 >= 1 مقبول             10 >= 1 مقبول             10
t4      يكتب Stock = 9                                      9
t5                                يكتب Stock = 9            9   ← بيعت قطعتان ونقص واحد
```

هذه **Lost Update**. الـ transaction لا تمنعها، لأن الـ isolation level الافتراضي (`READ COMMITTED`) لا يقفل الصف بين القراءة والكتابة. والقيد `Stock >= 0` لا يراها، لأن 9 رقم صحيح.

**الحل المقترح (غير منفذ):** جملة واحدة تفحص وتخصم معًا:

```sql
UPDATE Products SET Stock = Stock - @q WHERE Id = @id AND Stock >= @q
```

إن كان عدد الصفوف المتأثرة 0، فالمخزون غير كافٍ. البدائل: optimistic concurrency بعمود `rowversion` مع إعادة المحاولة، أو قفل متشائم بـ `UPDLOCK`.

## 5.5 إضافة منتج إلى طلب موجود

**الكود الحالي: `Services/OrderService.cs` الأسطر 98–141**

```csharp
public void AddProductToOrder(int orderId, int productId, int quantity)
{
    var order = orderRepository.GetOrderWithItems(orderId);
    var product = orderRepository.GetProductById(productId);

    if (order == null)
    {
        throw new InvalidOperationException("الأوردر مش موجود");
    }
    if (product == null)
    {
        throw new InvalidOperationException("المنتج مش موجود");
    }
    if (quantity <= 0)
    {
        throw new InvalidOperationException("الكمية لازم تكون أكبر من صفر");
    }
    if (product.Stock < quantity)
    {
        throw new InvalidOperationException("الكمية المتاحة غير كافية");
    }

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


    order.TotalPrice = order.OrderItems.Sum(oi => oi.UnitPrice * oi.Quantity);

    orderRepository.SaveChanges();
}
```

**الجيد:** يدمج نفس المنتج في سطر واحد، ويعيد حساب الإجمالي من العناصر، ويحفظ كل شيء مرة واحدة.

**المشاكل (كلها مُجرَّبة):**

- لا يفحص أن الطلب ملك المستخدم. Omar أضاف منتجًا إلى طلب Sara، فارتفع إجماليها من 299.97 إلى 399.97.
- يقبل الإضافة إلى طلب ملغي.
- يبقى `IsPaid = true` رغم زيادة الإجمالي.
- إذا زاد سطر موجود، يُحسب الجديد بالسعر **القديم** المحفوظ، حتى لو تغير سعر المنتج. هذا من قراءة الكود، وقد يكون مقصودًا، لكنه قرار عمل غير مكتوب.

**عدم اتساق صغير:** `CreateOrder` لا تدمج السطور المتكررة. طلب فيه نفس المنتج مرتين أنتج سطرين.

## 5.6 الدفع ❌

**الكود الحالي: `Payments/PaymentFactory.cs` الأسطر 5–17**

```csharp
public static class PaymentFactory
{
    public static IPayment Create(string method)
    {
        return method?.Trim().ToLower() switch
        {
            "cash" => new Cash(),
            "visa" => new Visa(),
            _ => throw new InvalidOperationException("طريقة دفع غير مدعومة")
        };
    }

}
```

الـ **Factory pattern:** مكان واحد يقرر أي class تُنشأ حسب نص.

**الكود الحالي: `Payments/Visa.cs` الأسطر 5–14**

```csharp
public class Visa : IPayment
{
    public bool ProcessPayment(decimal amount)
    {
        if (amount <= 0)
            return false;

        return true;
    }
}
```

الاسم `ProcessPayment` يوحي بالدفع، لكن الكود يفحص فقط أن المبلغ أكبر من صفر. لا يوجد اتصال بأي بنك. لذلك كان `IsPaid = true` في كل الطلبات الـ 43 في التجربة، نقدًا وبطاقة.

**قرار المشروع للخطوة القادمة:** النقد عند الاستلام يبقى غير مدفوع حتى يحدث الاستلام، والبطاقة لا تُعتبر مدفوعة إلا بتأكيد من مزود حقيقي.

**أثر جانبي:** منتج سعره 0 مسموح في `PriceAttribute`، لكن طلبه يفشل بـ «فشلت عملية الدفع». **مُجرَّب.**

## 5.7 حالة الطلب ⚠️

**الكود الحالي: `enums/OrderStatusClass.cs` الأسطر 5–12**

```csharp
public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped,
    Delivered,
    Cancelled
}
```

**الكود الحالي: `Services/OrderService.cs` الأسطر 152–160**

```csharp
public bool UpdateOrderStatus(int orderId, OrderStatus status)
{
    var order = orderRepository.GetOrderWithItems(orderId);
    if (order == null) return false;

    order.Status = status;
    orderRepository.SaveChanges();
    return true;
}
```

التحقق الوحيد أن القيمة ضمن الـ enum: القيمة `99` رُفضت بـ `400`. لكن (**مُجرَّب**):

- الانتقال من Cancelled إلى Delivered قُبل.
- نسيان `status` في الطلب أعاده إلى `Pending`، لأن القيمة الافتراضية للـ enum هي 0.
- الإلغاء **لم يُرجع المخزون**: بقي 5 و 3 قبل الإلغاء وبعده.

الانتقالات المنطقية المقترحة (غير منفذة وتحتاج قرارك):

```mermaid
stateDiagram-v2
    [*] --> Pending
    Pending --> Confirmed
    Confirmed --> Shipped
    Shipped --> Delivered
    Pending --> Cancelled
    Confirmed --> Cancelled
```

## 5.8 ملكية الطلب ❌

‏`my_orders` صحيح لأنه يصفّي بـ `GetUserId()`‎ داخل SQL:

**الكود الحالي: `Repositories/OrderRepository.cs` الأسطر 44–51**

```csharp
public List<Order> GetOrdersWithItemsByUser(int userId)
{
    return context.Orders
        .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
        .Where(o => o.UserId == userId)
        .ToList();
}
```

لكن ثلاثة endpoints لا تستخدم رقم المستخدم أصلًا: `GetOrders` و `CalculateTotalProducts` و `AddProduct`. النتيجة أن Omar، الذي ليس له أي طلب، رأى كل طلبات Sara وعنوان الشحن «Cairo». اسم هذه الثغرة في OWASP: **Broken Object Level Authorization** أو **IDOR**.

**كيف تُصلح؟** نمرر `userId` إلى الـ service، ونضيفه إلى شرط الاستعلام، ونرجع `404` لطلب الآخرين حتى لا نكشف وجوده، ونجعل «كل الطلبات» للـ Admin فقط.

## 5.9 أسئلة مقابلة

**س: لماذا تأخذ السعر من قاعدة البيانات لا من الـ request؟**
ج: كل ما يرسله العميل قابل للتزوير. الـ `CreateOrderItemDto` فيه `ProductId` و `Quantity` فقط.

**س: لديك transaction، فلماذا يحدث البيع الزائد؟**
ج: الـ transaction تضمن أن الكتابات تنجح معًا أو تفشل معًا. لا تضمن أن القيمة التي قرأتها ما زالت صحيحة وقت الكتابة. نحتاج تحديثًا شرطيًا أو concurrency token أو قفلًا.

**س: ماذا يحدث لو ضغط العميل «شراء» مرتين؟**
ج: يُنشأ طلبان. **مُجرَّب.** الحل idempotency key: رقم يرسله العميل ويُحفظ بقيد unique.

**س: لماذا لا يكفي إخفاء الزر في الواجهة؟**
ج: لأن أي شخص يستطيع نداء الـ API مباشرة. الواجهة للراحة، والحماية في الخادم.

# Module 6: شرح الكود ملفًا بملف

هذا أهم جزء. كل ملف له نفس البنية: **Purpose**، ثم **Code** القديم والجديد، ثم **Explanation**، ثم **Why**، ثم **Backend Concepts**، ثم **What if we removed it**، ثم **Interview Questions**.

الترتيب يتبع رحلة الطلب: بدء التشغيل، ثم الأمان، ثم البيانات، ثم الـ DTOs، ثم المنتجات، ثم الطلبات، ثم الباقي.

المقارنة «قبل» تستخدم `239f254` (آخر نسخة منك قبل PR #1)، أو `fc2078c` (نسخة يونيو) عندما يكون التطور أقدم.

## 6.1 File: Program.cs

*‏*Purpose:** نقطة البداية. يجمع المكونات، ويسجلها، ويرتب الـ pipeline. يسمى هذا الدور **Composition Root**.

*‏*Code قبل:**

**قبل (commit `239f254`): `Program.cs` الأسطر 13–18**

```csharp
// ── DbContext ──────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.EnableRetryOnFailure() // ✅ أضف السطر ده
    ));
```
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
**قبل (commit `239f254`): `Program.cs` الأسطر 54–60**

```csharp
// ── Pipeline ──────────────────────────────────────────
app.UseSwagger();       // ✅ اتنقلت هنا
app.UseSwaggerUI();     // ✅ اتنقلت هنا

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
```

*‏*Code بعد:**

**الكود الحالي: `Program.cs` الأسطر 9–38**

```csharp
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
```
**الكود الحالي: `Program.cs` الأسطر 40–57**

```csharp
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
```

**Explanation:**

1. الـ `CreateBuilder(args)`‎ يجهز الإعدادات والـ logging والـ DI والخادم Kestrel.
2. الأسطر 12 إلى 16: قراءة نص الاتصال والتوقف برسالة تقول بالضبط ما الناقص. قبل ذلك كان `null` يمر إلى `UseSqlServer` ولا يظهر الخطأ إلا عند أول استعلام.
3. الأسطر 18 إلى 22: تسجيل الـ `DbContext` كـ Scoped.
4. الأسطر 25 إلى 31: ربط كل interface بتنفيذه.
5. السطر 34: استُبدلت 17 سطرًا من إعداد الـ JWT بـ method واحدة مفهومة الاسم.
6. السطر 36: الـ `AddControllers` يسجل الـ controllers والـ model binding والـ validation.
7. السطر 41: الـ `Build()`‎ يغلق مرحلة التسجيل.
8. الأسطر 45 إلى 49: الـ Swagger في Development فقط.
9. الأسطر 51 إلى 55: ترتيب الـ middleware.
10. السطر 57: الـ `Run()`‎ يبدأ الخادم. هنا أيضًا يعمل `ValidateOnStart`.

*‏*Why:** الملف كان يخلط بين «ماذا نستخدم» و«كيف يُضبط الـ JWT». الفصل جعله قابلًا للقراءة كقائمة. الـ Swagger يعرض كل الـ endpoints بما فيها الإدارية، فلا داعي لعرضه للعالم.

*‏*Alternatives:** إبقاء الـ Swagger خلف تسجيل دخول في الإنتاج، أو نقل كل التسجيل إلى extension methods. الثاني مبالغة لهذا الحجم.

*‏*Backend Concepts:** top-level statements، الـ DI container، الـ middleware pipeline، والـ fail fast.

*‏*What if we removed it:** حذف سطر `AddScoped<IOrderService, OrderService>()`‎ يعطي `500` عند أول نداء لأي order endpoint. حذف `UseAuthentication()`‎ صراحة قد يربكك: في .NET الحديث يضيفه `WebApplication` تلقائيًا إذا سُجلت الخدمات، لكن كتابته تجعل الترتيب واضحًا وتحت سيطرتك.

**Interview Questions:**

- **س: ماذا يعني fail fast؟** ج: اكتشاف الإعداد الخاطئ عند البدء، لا بعد ساعات عند أول مستخدم. عند تشغيل البرنامج بلا نص اتصال توقف فورًا باسم الإعداد الناقص. **مُجرَّب.**
- **س: ما الفرق بين ما قبل `Build()`‎ وما بعده؟** ج: قبله أسجل services، وبعده أبني الـ pipeline.

## 6.2 File: Configuration/JwtOptions.cs (جديد في PR #1)

*‏*Purpose:** يحمل إعدادات الـ JWT بأنواع واضحة، ويتحقق منها قبل أن يستقبل البرنامج أي طلب.

*‏*Code قبل:** لم يكن الملف موجودًا. كانت القيم تُقرأ نصوصًا من مكانين:

**قبل (commit `239f254`): `Services/AuthService.cs` الأسطر 65–68**

```csharp
private string GenerateToken(User user)
{
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
```
**قبل (commit `239f254`): `Program.cs` الأسطر 30–30**

```csharp
var key = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!);
```

علامة ‎`!`‎ تقول للـ compiler: «ثق بي، ليست null». كانت وعدًا بلا ضمان.

*‏*Code بعد، الجزء الأول:**

**الكود الحالي: `Configuration/JwtOptions.cs` الأسطر 8–17**

```csharp
public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = "";
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";

    public SymmetricSecurityKey CreateSigningKey() => new(Encoding.UTF8.GetBytes(Key));
}
```

*‏*Explanation:** الأسماء تطابق مفاتيح القسم `Jwt` في الإعدادات، فيملؤها الـ binder. الـ `SectionName` ثابت حتى لا يتكرر النص. الـ `CreateSigningKey()`‎ تضمن أن التوقيع والتحقق يبنيان المفتاح بنفس الطريقة، أي UTF-8.

*‏*Code بعد، الجزء الثاني:**

**الكود الحالي: `Configuration/JwtOptions.cs` الأسطر 21–39**

```csharp
public class JwtOptionsValidator : IValidateOptions<JwtOptions>
{
    // HMAC-SHA256 needs a key at least as long as its 256-bit output.
    private const int MinimumKeyBytes = 32;

    // SHA-256 of the key that was published in this repository's Git history.
    // The key is compromised forever, so refuse it if someone copies it back.
    public const string PublishedKeyHash =
        "A6BC1E45B2F51E51B1615912A528A5D011BBA259F6301649ECA7ADFD15421C86";

    private readonly string _revokedKeyHash;

    public JwtOptionsValidator() : this(PublishedKeyHash) { }

    // Lets tests prove the check with a throwaway key, so the real one stays out of the repository.
    internal JwtOptionsValidator(string revokedKeyHash) => _revokedKeyHash = revokedKeyHash;

    public static string HashKey(string key) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
```

**Explanation:**

- الرقم 32 بايت = 256 بت، وهو طول ناتج SHA-256. مفتاح أقصر يضعف HMAC.
- الـ `PublishedKeyHash` بصمة المفتاح المسرب. البصمة لا تكشف المفتاح لأنه كان طويلًا وعشوائيًا بما يكفي، لكنها تكفي للتعرف عليه. **لا يمكننا نشر المفتاح لرفضه، فننشر بصمته.**
- يوجد constructor عام يستخدم البصمة الحقيقية، وآخر `internal` للاختبارات ليجرب بصمة مفتاح عشوائي. الوصول من مشروع الاختبارات يسمح به `InternalsVisibleTo` في ‎`.csproj`.

*‏*Code بعد، الجزء الثالث:**

**الكود الحالي: `Configuration/JwtOptions.cs` الأسطر 41–66**

```csharp
public ValidateOptionsResult Validate(string? name, JwtOptions options)
{
    var errors = new List<string>();

    if (string.IsNullOrWhiteSpace(options.Key))
    {
        errors.Add("Jwt:Key is missing. In development run 'dotnet user-secrets set \"Jwt:Key\" <value>'; " +
                   "elsewhere set the environment variable Jwt__Key.");
    }
    else
    {
        if (Encoding.UTF8.GetByteCount(options.Key) < MinimumKeyBytes)
            errors.Add($"Jwt:Key is too short. Use at least {MinimumKeyBytes} random bytes.");
        if (HashKey(options.Key) == _revokedKeyHash)
            errors.Add("Jwt:Key is the old key that was published in Git. Generate a new one.");
    }

    if (string.IsNullOrWhiteSpace(options.Issuer))
        errors.Add("Jwt:Issuer is missing.");
    if (string.IsNullOrWhiteSpace(options.Audience))
        errors.Add("Jwt:Audience is missing.");

    return errors.Count > 0
        ? ValidateOptionsResult.Fail(errors)
        : ValidateOptionsResult.Success;
}
```

*‏*Explanation:** نجمع كل الأخطاء في قائمة بدل التوقف عند الأول، فترى المشاكل كلها مرة واحدة. الفحوص على الطول والبصمة داخل `else` لأنها بلا معنى لمفتاح غائب. الرسائل تذكر اسم الإعداد وطريقة إصلاحه، ولا تذكر القيمة أبدًا.

*‏*Why:** الـ **Options pattern** هو الطريقة القياسية للإعدادات المترابطة. البديل ‎`[Required]`‎ و ‎`[MinLength]`‎ مع `ValidateDataAnnotations()`‎ أقصر، لكنه لا يحسب البايتات ولا يقارن البصمة.

*‏*What if we removed it:** بدون المدقق، مفتاح ناقص لن يوقف البرنامج بوضوح، وقد يظهر كـ `500` عند أول login. وبدون البصمة، قد ينسخ أحد المفتاح القديم من نسخة عنده فتعود الثغرة.

**Interview Questions:**

- **س: هل نشر hash المفتاح آمن؟** ج: مقبول هنا لأن المفتاح ملغى أصلًا، والهدف رفضه لا حمايته. لا أفعل ذلك مع سر ما زال مستخدمًا أو قصيرًا قابلًا للتخمين.
- **س: لماذا نعد البايتات لا الأحرف؟** ج: التوقيع يعمل على بايتات. الحرف العربي في UTF-8 بايتان، فعدد الأحرف مضلل.

## 6.3 File: Configuration/JwtAuthenticationExtensions.cs (جديد في PR #1)

*‏*Purpose:** يربط الإعدادات المُتحقق منها بنظام الـ authentication.

*‏*Code قبل:** كتلة `AddJwtBearer` في `Program.cs` كما رأيت في 6.1.

*‏*Code بعد:**

**الكود الحالي: `Configuration/JwtAuthenticationExtensions.cs` الأسطر 7–39**

```csharp
public static class JwtAuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IValidateOptions<JwtOptions>, JwtOptionsValidator>();
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateOnStart();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        // Signing (AuthService) and validation read the same validated options.
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = jwt.CreateSigningKey(),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateLifetime = true
                };
            });

        return services;
    }
}
```

**Explanation:**

1. الكلمة `this IServiceCollection services` تجعلها **extension method**، فتُنادى كأنها جزء من `builder.Services`.
2. السطر 12: تسجيل المدقق. الـ framework يجد كل `IValidateOptions<JwtOptions>`‎ ويشغلها.
3. الأسطر 13 إلى 15: ربط القسم `Jwt`، وطلب التحقق عند البدء.
4. السطر 17: تسجيل الـ scheme الافتراضي `Bearer`.
5. الأسطر 20 إلى 35: ضبط `JwtBearerOptions` **بعد** أن يتوفر `IOptions<JwtOptions>`‎ من الـ DI. لهذا لا نقرأ `configuration` هنا مباشرة.
6. السطر 23: قراءة `jwtOptions.Value` تشغل التحقق أيضًا. لا طريق لقيمة غير صالحة.
7. السطر 28: قبول HS256 فقط. لم يكن موجودًا قبل PR #1.

*‏*Why:** مصدر واحد للحقيقة. لو اختلف المفتاح بين التوقيع والتحقق لفشل كل token ولصعب اكتشاف السبب.

*‏*Backend Concepts:** الـ extension methods، والـ Options pattern، والـ authentication schemes، والـ lambda المؤجلة (الكود داخل `Configure` لا يعمل وقت التسجيل بل وقت الحاجة).

*‏*What if we removed it:** حذف ‎`.ValidateOnStart()`‎ يجعل التحقق يحدث عند أول استخدام فقط. حذف `ValidAlgorithms` يسمح بخوارزميات HMAC أخرى بنفس المفتاح. ليس اختراقًا مباشرًا، لكنه توسيع بلا داعٍ.

**Interview Questions:**

- **س: هل يحتاج `dotnet ef` إلى `Jwt:Key`؟** ج: لا. الأداة تبني البرنامج ولا تبدأ الخادم، فلا يعمل `ValidateOnStart`. لكنها تحتاج نص الاتصال لأن فحصه يحدث أثناء البناء. **مُجرَّب.**

## 6.4 File: Services/AuthService.cs

*‏*Purpose:** التسجيل، والتحقق من كلمة المرور، وإصدار الـ token.

*‏*Code قبل:** كان يحقن `IConfiguration` كاملًا، ويقرأ المفتاح كنص، ويحفظ بدون معالجة للسباق.

**قبل (commit `239f254`): `Services/AuthService.cs` الأسطر 18–26**

```csharp
private readonly AppDbContext _context;
private readonly IConfiguration _config;
private readonly PasswordHasher<User> _hasher = new();

public AuthService(AppDbContext context, IConfiguration config)
{
    _context = context;
    _config = config;
}
```

*‏*Code بعد، الحقول والـ constructor:**

**الكود الحالي: `Services/AuthService.cs` الأسطر 21–29**

```csharp
private readonly AppDbContext _context;
private readonly JwtOptions _jwt;
private readonly PasswordHasher<User> _hasher = new();

public AuthService(AppDbContext context, IOptions<JwtOptions> jwt)
{
    _context = context;
    _jwt = jwt.Value;
}
```

*‏*Explanation:** الآن يأخذ `IOptions<JwtOptions>`‎ فقط، فيعلن بوضوح ما يحتاجه. الـ `IConfiguration` كان يعطيه كل إعدادات البرنامج. الكلمة `readonly` تمنع تغيير المرجع بعد الـ constructor.

*‏*Code بعد، الـ methods:** معروضة ومشروحة كاملة في الأقسام 4.3 و 4.4 و 4.6. ملخص الفرق:

| الجزء | قبل | بعد | في |
| --- | --- | --- | --- |
| مصدر المفتاح | ‎`_config["Jwt:Key"]!`‎ | ‎`_jwt.CreateSigningKey()`‎ | PR #1 |
| المدة | `AddHours(24)`‎ | `AddHours(1)`‎ | PR #1 |
| الحفظ | ‎`_context.SaveChanges();`‎ | داخل `try/catch` للخطأين 2601 و 2627 | PR #2 |

الكتلة الجديدة في التسجيل:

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

*‏*Why:** بعد إضافة الـ unique index، الطلب الخاسر في السباق سيرمي exception. بدون الـ `catch` سيرى المستخدم `500` لموقف طبيعي. الرسالة الآن هي نفس رسالة الـ email المكرر.

*‏*Alternatives:** حذف فحص `Any` والاعتماد على الـ index وحده. أبسط، لكن كل email مكرر سيكلف حساب hash ومحاولة إضافة. أو استخدام ASP.NET Core Identity كاملًا، وهو يوفر قفل الحساب وتأكيد الـ email مقابل جداول وتعقيد أكثر.

*‏*Trade-offs باقية:** لا interface، و `DbContext` مباشرة، وكل النداءات متزامنة.

*‏*What if we removed it:** لو حذفنا شرط `when` وكتبنا `catch (DbUpdateException)`‎ فقط، لتحول أي فشل في الحفظ إلى «الإيميل مستخدم»، حتى لو كان السبب اسمًا أطول من العمود.

**Interview Questions:**

- **س: كيف تثبت أن السباق محلول؟** ج: اختبار `Simultaneous_registrations_create_one_account` يرسل 8 طلبات متزامنة بنفس الـ email، بأحرف كبيرة وصغيرة، ويتوقع نجاحًا واحدًا و 7 مرات `400` وصفًا واحدًا.
- **س: هل مقارنة الـ email حساسة لحالة الأحرف؟** ج: يحدد ذلك الـ collation في SQL Server. المعتاد غير حساس. الكود لا يوحد الحالة بنفسه.

## 6.5 File: Controllers/AuthController.cs (لم يتغير في الـ PRs)

*‏*Purpose:** يترجم بين HTTP و `AuthService`.

**الكود الحالي: `Controllers/AuthController.cs` الأسطر 7–46**

```csharp
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterDto dto)
    {
        var success = _authService.Register(dto);
        if (!success)
        {
            return BadRequest("الإيميل مستخدم بالفعل");
        }


        return Ok("تم التسجيل بنجاح");
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto dto)
    {
        var token = _authService.Login(dto);
        if (token == null)
        {
            return Unauthorized("إيميل أو باسورد غلط");
        }

        return Ok(new { Token = token });

        /*  يدور على المستخدم في DB
        يقارن الباسورد
       لو صح يطلع  JWT Token */
    }
}
```

**Explanation:**

- لا يوجد ‎`[Authorize]`‎ لأن المستخدم لا يملك token بعد.
- كلتا العمليتين `POST` لأن كلمة المرور يجب ألا تظهر في الـ URL، فالـ URLs تُسجل في logs.
- الـ `new { Token = token }`‎ هو anonymous object يتحول إلى ‎`{"token": "..."}`‎. الاسم يصبح camelCase تلقائيًا.

*‏*Why:** الفرق بين نسخة يونيو ونوفمبر تنسيق فقط (أقواس).

**يحتاج تحسينًا:** الـ email المكرر يناسبه `409 Conflict` أكثر من `400`. لا يوجد rate limiting، وفي الفحص الأول نجحت 50 محاولة خاطئة متتالية ثم الصحيحة.

*‏*What if we removed it:** حذف ‎`[ApiController]`‎ يوقف الرد التلقائي بـ `400`، فيصل `dto` غير صالح إلى الـ service.

**Interview Questions:**

- **س: لماذا الـ controller لا يستخدم `DbContext` مباشرة؟** ج: حتى يبقى مسؤولًا عن HTTP فقط، ويمكن استخدام منطق التسجيل من مكان آخر.

## 6.6 File: Models/User.cs و enums/UserRoleClass.cs

*‏*Purpose:** الـ entity الذي يصبح جدول `Users`.

*‏*Code قبل:** السطر كان `public UserRole Role { get; set; }`‎ بدون قيمة.

**الكود الحالي: `enums/UserRoleClass.cs` الأسطر 3–11**

```csharp
public class UserRoleClass
{
    public enum UserRole
    {
        Admin,
        Customer
    }

}
```
**الكود الحالي: `Models/User.cs` الأسطر 5–17**

```csharp
public class User
{
    public int Id { get; set; }

    public string Username { get; set; }

    public string Email { get; set; }

    public string PasswordHash { get; set; }

    // Admin is 0, so without this default a user saved without a role would be an admin.
    public UserRole Role { get; set; } = UserRole.Customer;
}
```

*‏*Explanation:** القيمة الأولى في أي `enum` رقمها 0، والقيمة الافتراضية لأي `enum` هي 0. إذن `new User()`‎ كان يعطي **Admin** افتراضيًا! الكود لم يكن مخترقًا لأن `Register` يحدد الدور صراحة، لكن أي كود جديد ينسى ذلك كان سينشئ مديرًا.

*‏*Why:** مبدأ **secure by default**: النسيان يجب أن يؤدي إلى الأقل صلاحية.

*‏*Alternatives:** جعل `Customer = 0` في الـ enum. أنظف، لكنه يقلب معنى الأرقام المخزنة في أي قاعدة موجودة. لذلك اختير تغيير الـ default.

*‏*What if we removed it:** سيفشل اختبار `A_new_user_is_a_customer_by_default`.

**ملاحظة أسلوب:** الـ enum موضوع داخل class، فاحتجنا `using static`. الأبسط وضعه مباشرة في الـ namespace.

**Interview Questions:**

- **س: هل تحفظ الـ enum رقمًا أم نصًا؟** ج: هنا رقمًا، أصغر وأسرع، لكنه غير مقروء في SQL ويتأثر بإعادة الترتيب. لهذا أضيف `CK_Users_Role`.

## 6.7 File: Models/Product.cs و Models/Order.cs و Models/OrderItem.cs

*‏*Purpose:** قلب الـ domain.

**التطور على ثلاث مراحل:**

| | يونيو `fc2078c` | نوفمبر `239f254` | PR #2 |
| --- | --- | --- | --- |
| الربط | `Product.OrderId` | جدول `OrderItem` | نفسه مع delete rules |
| المخزون | لا يوجد | `Stock` | مع `CHECK` |
| السعر | `double` | `double` | `decimal` |
| الحالة والدفع | لا يوجد | `Status` و `IsPaid` و `PaymentMethod` | مع `CHECK` على الحالة |

**قبل (commit `fc2078c`): `Models/Order.cs` الأسطر 3–13**

```csharp
public class Order
{
    public int ID { get; set; }
    public double TotalPrice { get; set; }

    // ✅ ربط الأوردر بالـ User
    public int UserId { get; set; }
    public User User { get; set; }

    public List<Product> Products { get; set; } = new List<Product>();
}
```
**الكود الحالي: `Models/Order.cs` الأسطر 5–24**

```csharp
public class Order
{
    public int ID { get; set; }
    public decimal TotalPrice { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string? ShippingAddress { get; set; }

    public string PaymentMethod { get; set; } = "Cash";

    public bool IsPaid { get; set; } = false;

    public int UserId { get; set; }
    public User User { get; set; }

    public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
```
**الكود الحالي: `Models/Product.cs` الأسطر 3–17**

```csharp
public class Product
{
    public int Id { get; set; }
    public string ProductName { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; }

    public int Stock { get; set; }

    // رابط صورة المنتج
    public string? ImageUrl { get; set; }
    public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();


}
```

**Explanation:**

- الـ `UserId` هو الـ foreign key، والـ `User` هو **navigation property** للوصول إلى الـ object نفسه. لا يُملأ إلا إذا طلبته بـ `Include` أو كان متتبعًا.
- الـ ‎`= new List<OrderItem>()`‎ يمنع `NullReferenceException` عند أول `Add`.
- الـ `DateTime.UtcNow` وليس `Now`، فالخادم قد يكون في بلد آخر.
- الخصائص `string` غير القابلة لـ null تعطي 21 تحذيرًا من النوع CS8618 عند البناء، لأن الـ compiler يرى أنها قد تبقى null. الحل الحديث كلمة `required`.

*‏*Trade-off:** هذه **Anemic Domain Model**: بيانات بلا سلوك. أي كود يستطيع كتابة `order.Status = Delivered`. البديل methods مثل `order.Cancel()`‎ تحمي القواعد، وهو اقتراح لخطوة order lifecycle.

*‏*What if we removed it:** حذف `UnitPrice` يجعل إجمالي الفواتير القديمة يتغير مع كل تعديل سعر.

**Interview Questions:**

- **س: لماذا `TotalPrice` مخزن ويمكن حسابه؟** ج: يوفر الحساب عند القراءة ويثبت المبلغ، والثمن خطر الاختلاف عن العناصر. الكود يعيد حسابه عند كل إضافة.

## 6.8 File: Data/Limits.cs (جديد في PR #2)

*‏*Purpose:** أطوال النصوص في مكان واحد تستخدمه قاعدة البيانات والـ validation معًا.

**الكود الحالي: `Data/Limits.cs` الأسطر 3–13**

```csharp
/// <summary>Text lengths shared by the database columns and the request validation.</summary>
public static class Limits
{
    public const int Username = 100;
    public const int Email = 256;
    public const int ProductName = 200;
    public const int Category = 100;
    public const int ImageUrl = 2048;
    public const int ShippingAddress = 500;
    public const int PaymentMethod = 50;
}
```

*‏*Code قبل:** لم تكن هناك أطوال. كل النصوص `nvarchar(max)`‎.

*‏*Explanation:** الـ `static class` لا يُنشأ منها object. والـ `const` ضروري: الـ attributes مثل ‎`[StringLength(Limits.Email)]`‎ تقبل فقط قيمًا معروفة وقت الـ compile، فلا يصلح `static readonly`.

*‏*Why:** لو كتبنا 200 في الـ DTO و 200 في الـ `DbContext`، فسيغير أحدهم واحدة وينسى الأخرى. النتيجة: الـ API يقبل 250 حرفًا وقاعدة البيانات ترفضها بـ `500`.

هذا الملف لم يكن في الخطة المعتمدة، وذُكر صراحة في وصف PR #2.

**اختيار الأرقام:** 256 للـ email قريب من الحد العملي، و 2048 للـ URL عرف شائع. الباقي تقدير معقول.

*‏*What if we removed it:** الكود لن يُبنى. ولو استبدلناه بأرقام، لعمل اليوم وانكسر بصمت لاحقًا.

**Interview Questions:**

- **س: ما مبدأ هذا الملف؟** ج: الـ DRY بمعناه الصحيح: لا تكرر **المعرفة**. الرقم نفسه معلومة واحدة لها مكان واحد.
- **س: هل تغيير الرقم يكفي؟** ج: لا. يتغير الـ validation فورًا، لكن العمود يحتاج migration جديدة. الاختبار `Migrations_match_the_models` سيفشل وينبهك.

## 6.9 File: Data/AppDbContext.cs

*‏*Purpose:** وصف قاعدة البيانات لـ EF Core: الجداول والأطوال والقيود والعلاقات.

*‏*Code قبل:** الملف كله كان 18 سطرًا بلا أي إعداد:

**قبل (commit `239f254`): `Data/AppDbContext.cs` الأسطر 6–17**

```csharp
public class AppDbContext : DbContext
{
    public DbSet<Product> Products { get; set; }

    public DbSet<Order> Orders { get; set; }
    public DbSet<User> Users { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}
```

*‏*Code بعد:** أضيف `ConfigureConventions` و `OnModelCreating`. الأجزاء الأولى مشروحة في 3.2 و 3.6، وهذا جزء الطلبات:

**الكود الحالي: `Data/AppDbContext.cs` الأسطر 47–75**

```csharp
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
```

**Explanation:**

1. الأسطر 49 إلى 53: الـ `ToTable` مع builder لإضافة check constraints. النص داخلها SQL خام، فتُكتب الأعمدة بأقواس مربعة.
2. السطر 58: `HasOne(User).WithMany()`‎ بدون parameter، لأن `User` ليس فيه قائمة `Orders`. العلاقة موجودة في قاعدة البيانات حتى لو لم يمثلها الكود من الجهتين.
3. السطر 64: تسمية الجدول `OrderItems`. بدونها سيكون اسمه `OrderItem`، لأن EF Core يأخذ الاسم من الـ `DbSet`، ولا يوجد واحد هنا.
4. الأسطر 71 إلى 74: علاقتان بسلوكين مختلفين للحذف.

*‏*Why Fluent API وليس Data Annotations؟** الـ check constraints وسلوك الحذف غير متاحين كـ annotations بسيطة، وهكذا تبقى الـ models نظيفة من تفاصيل التخزين.

*‏*Trade-off:** الملف يكبر مع الجداول. عند الحاجة يمكن فصله إلى classes تنفذ `IEntityTypeConfiguration<T>`‎.

*‏*What if we removed it:** حذف `OnDelete(Restrict)`‎ من المنتج يعيد الـ default وهو `Cascade`، فيمحو حذف المنتج سطوره من الطلبات القديمة.

**Interview Questions:**

- **س: الـ API يتحقق، فلماذا نكرر في قاعدة البيانات؟** ج: الـ API يعطي رسالة جيدة، وقاعدة البيانات تعطي ضمانًا. الثانية تغطي الـ bugs والـ scripts والطلبات المتزامنة. يسمى ذلك defense in depth.

## 6.10 File: Migrations/20270102002202_InitialCreate.cs (جديد في PR #2)

*‏*Purpose:** ينشئ المخطط كله على قاعدة فارغة.

**الكود الحالي: `Migrations/20270102002202_InitialCreate.cs` الأسطر 33–48**

```csharp
migrationBuilder.CreateTable(
    name: "Users",
    columns: table => new
    {
        Id = table.Column<int>(type: "int", nullable: false)
            .Annotation("SqlServer:Identity", "1, 1"),
        Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
        Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
        PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
        Role = table.Column<int>(type: "int", nullable: false)
    },
    constraints: table =>
    {
        table.PrimaryKey("PK_Users", x => x.Id);
        table.CheckConstraint("CK_Users_Role", "[Role] IN (0, 1)");
    });
```

**Explanation:**

- الـ `migrationBuilder` يجمع عمليات، ثم يترجمها الـ provider إلى SQL.
- الـ `columns: table => new { ... }`‎ كل عمود بنوعه وطوله وقابليته لـ NULL.
- الـ `Annotation("SqlServer:Identity", "1, 1")`‎ تعني ابدأ من 1 وزد 1.
- الـ `constraints` فيها المفتاح الأساسي والـ check.

العلاقات:

**الكود الحالي: `Migrations/20270102002202_InitialCreate.cs` الأسطر 88–105**

```csharp
constraints: table =>
{
    table.PrimaryKey("PK_OrderItems", x => x.Id);
    table.CheckConstraint("CK_OrderItems_Quantity", "[Quantity] > 0");
    table.CheckConstraint("CK_OrderItems_UnitPrice", "[UnitPrice] >= 0");
    table.ForeignKey(
        name: "FK_OrderItems_Orders_OrderId",
        column: x => x.OrderId,
        principalTable: "Orders",
        principalColumn: "ID",
        onDelete: ReferentialAction.Cascade);
    table.ForeignKey(
        name: "FK_OrderItems_Products_ProductId",
        column: x => x.ProductId,
        principalTable: "Products",
        principalColumn: "Id",
        onDelete: ReferentialAction.Restrict);
});
```

الـ unique index والتراجع:

**الكود الحالي: `Migrations/20270102002202_InitialCreate.cs` الأسطر 122–143**

```csharp
    migrationBuilder.CreateIndex(
        name: "IX_Users_Email",
        table: "Users",
        column: "Email",
        unique: true);
}

/// <inheritdoc />
protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.DropTable(
        name: "OrderItems");

    migrationBuilder.DropTable(
        name: "Orders");

    migrationBuilder.DropTable(
        name: "Products");

    migrationBuilder.DropTable(
        name: "Users");
}
```

**لاحظ ترتيب الـ `Down`:** يحذف `OrderItems` أولًا ثم `Orders`، عكس الإنشاء، حتى لا يبقى foreign key يشير إلى جدول محذوف.

**تحذير:** الـ `Down` يحذف الجداول ببياناتها. الأمر `dotnet ef database update 0` ينفذه.

**ماذا يوجد في `Designer.cs` و `AppDbContextModelSnapshot.cs`؟** وصف مولّد للـ model. لا تعدلهما بيدك. إذا حدث merge conflict في الـ snapshot، فالأفضل حذف الـ migration وتوليدها من جديد.

*‏*Why:** شُرحت في 3.10.

*‏*What if we removed it:** لن تستطيع إنشاء القاعدة. ولو حذفت صفها من ‎`__EFMigrationsHistory` فقط، لحاول EF Core إنشاء جداول موجودة وفشل.

**Interview Questions:**

- **س: هل تعدل migration بعد أن طبقها غيرك؟** ج: لا. أضيف واحدة جديدة. استبدالها هنا كان مقبولًا لأن لا قاعدة مهمة اعتمدت عليها.
- **س: هل تثق بالكود المولد؟** ج: أقرؤه سطرًا سطرًا. المثال من مشروعي: EF Core كان سيحول أرقام الطلبات إلى مخزون.

## 6.11 الملفات المحذوفة

### File: Data/AppDbContextFactory.cs (حُذف في PR #2)

**قبل (commit `239f254`): `Data/AppDbContextFactory.cs` الأسطر 11–21**

```csharp
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        optionsBuilder.UseSqlServer("Server=.;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True;");

        return new AppDbContext(optionsBuilder.Options);
    }
}
```

**دوره السابق:** أدوات `dotnet ef` تحتاج `AppDbContext` دون تشغيل الـ API. الـ `IDesignTimeDbContextFactory` تخبرها كيف تنشئه.

**لماذا حُذف؟** نص الاتصال مكتوب بداخله. فكان الـ API يقرأ من الإعدادات والأدوات تستخدم قيمة أخرى ثابتة. قد تحدّث قاعدة وتشغل البرنامج على غيرها.

**ما البديل؟** الأدوات تشغل الآن `Program.cs` حتى `Build()`‎ وتأخذ الـ context من الـ DI. مصدر واحد للاتصال.

**الثمن:** أي خطأ في بداية `Program.cs` سيوقف الأدوات أيضًا.

### File: Migrations/20260608182525_AddUserIdToOrder.cs (حُذف في PR #2)

**قبل (commit `239f254`): `Migrations/20260608182525_AddUserIdToOrder.cs` الأسطر 49–69**

```csharp
migrationBuilder.CreateTable(
    name: "Products",
    columns: table => new
    {
        Id = table.Column<int>(type: "int", nullable: false)
            .Annotation("SqlServer:Identity", "1, 1"),
        ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
        Price = table.Column<double>(type: "float", nullable: false),
        Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
        OrderId = table.Column<int>(type: "int", nullable: false)
    },
    constraints: table =>
    {
        table.PrimaryKey("PK_Products", x => x.Id);
        table.ForeignKey(
            name: "FK_Products_Orders_OrderId",
            column: x => x.OrderId,
            principalTable: "Orders",
            principalColumn: "ID",
            onDelete: ReferentialAction.Cascade);
    });
```

**لماذا حُذف؟** يصف تصميم يونيو: `Products.OrderId`، وأسعار `float`، و `Cascade` في كل مكان. استبدله `InitialCreate`. ما زال محفوظًا في Git، وهكذا عرضناه هنا.

### ملفات bin و obj و ECommerceAPI.csproj.user (أُزيلت من التتبع في PR #1)

220 ملفًا ناتجًا من الـ build، وملف إعدادات شخصية لـ Visual Studio. كان ‎`.gitignore` يذكرها، لكنه **لا يؤثر على ملف متتبع فعلًا**. يجب إزالته من التتبع أولًا بـ `git rm --cached`.

**لماذا تهم؟** كانت نسخة من `appsettings.json` داخل `bin` تحمل المفتاح المسرب أيضًا.

## 6.12 الـ DTOs

### File: DTOs/RegisterDto.cs و DTOs/LoginDto.cs

*‏*Purpose:** ما يرسله المستخدم للتسجيل والدخول.

**قبل (commit `239f254`): `DTOs/RegisterDto.cs` الأسطر 3–8**

```csharp
public class RegisterDto
{
    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}
```
**الكود الحالي: `DTOs/RegisterDto.cs` الأسطر 6–13**

```csharp
public class RegisterDto
{
    [StringLength(Limits.Username)]
    public string Username { get; set; }
    [StringLength(Limits.Email)]
    public string Email { get; set; }
    public string Password { get; set; }
}
```
**الكود الحالي: `DTOs/LoginDto.cs` الأسطر 3–7**

```csharp
public class LoginDto
{
    public string Email { get; set; }
    public string Password { get; set; }
}
```

*‏*Explanation:** أضيف ‎`[StringLength]`‎ في PR #2 ليطابق طول العمود. لا يوجد ‎`[Required]`‎، ومع ذلك الحقل الناقص يعطي `400`. السبب ‎`<Nullable>enable</Nullable>`‎: النوع `string` بدون ‎`?`‎ يعتبره ASP.NET Core إلزاميًا ضمنيًا. **مُجرَّب.**

*‏*Why:** بدون الحد، اسم طوله 300 حرف سيصل إلى SQL Server ويفشل بـ `500`. الآن `400` برسالة مفهومة.

**ناقص:** ‎`[EmailAddress]`‎ وحد أدنى لطول كلمة المرور. ويُستحسن حد أقصى لها أيضًا.

*‏*What if we removed it:** لو استقبلنا `User` مباشرة بدل الـ DTO، لاستطاع العميل إرسال ‎`"role": 0`.

### File: DTOs/CreateProductDto.cs و DTOs/UpdateProductDto.cs و DTOs/ProductDto.cs

**قبل (commit `239f254`): `DTOs/CreateProductDto.cs` الأسطر 3–10**

```csharp
public class CreateProductDto
{
    public string ProductName { get; set; }
    public double Price { get; set; }
    public string Category { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }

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
**الكود الحالي: `DTOs/UpdateProductDto.cs` الأسطر 6–18**

```csharp
public class UpdateProductDto
{
    [StringLength(Limits.ProductName)]
    public string? ProductName { get; set; }
    [Price]
    public decimal? Price { get; set; }
    [StringLength(Limits.Category)]
    public string? Category { get; set; }
    [Range(0, int.MaxValue)]
    public int? Stock { get; set; }
    [StringLength(Limits.ImageUrl)]
    public string? ImageUrl { get; set; }
}
```

*‏*Explanation:** ثلاثة DTOs لمنتج واحد لأن الأسئلة مختلفة:

- **الـ Create:** كل شيء إلزامي ما عدا الصورة.
- **الـ Update:** كل شيء اختياري (`decimal?`‎، `string?`‎). الـ `null` يعني «لا تغيره».
- **الـ ProductDto:** ما يخرج للعميل، وفيه `Id` و `Name` بدل `ProductName`.

**تفصيل مهم:** لا تستطيع مسح `ImageUrl` عبر `PUT`، لأن `null` تعني «اتركه». كما أن `PUT` في العرف يستبدل المورد كله، وهذا السلوك أقرب إلى `PATCH`.

**ملاحظة على `int Stock`:** لو نسيه العميل في الإنشاء، يصبح 0 دون خطأ، لأن `int` لا تكون null.

**Interview Questions:**

- **س: لماذا `decimal?`‎ في التعديل؟** ج: لأميز بين «لم يرسل السعر» و«السعر صفر».

### File: DTOs/PriceAttribute.cs (جديد في PR #2)

*‏*Purpose:** قاعدة validation خاصة: اقبل فقط ما يستطيع `decimal(18,2)`‎ تخزينه بدقة.

**الكود الحالي: `DTOs/PriceAttribute.cs` الأسطر 5–18**

```csharp
/// <summary>Accepts only values that decimal(18,2) stores exactly. SQL Server would otherwise round them silently.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class PriceAttribute : ValidationAttribute
{
    private const decimal Max = 9999999999999999.99m;

    public PriceAttribute()
        : base("{0} must be between 0 and 9999999999999999.99, with at most two decimals.")
    {
    }

    public override bool IsValid(object? value) =>
        value is null || (value is decimal price && price is >= 0 and <= Max && decimal.Round(price, 2) == price);
}
```

**Explanation:**

1. الوراثة من `ValidationAttribute` تجعل الـ framework يناديها مثل ‎`[Range]`‎.
2. الـ `AttributeUsage` يحصرها في الخصائص، و `sealed` تمنع الوراثة منها.
3. الـ ‎`{0}`‎ في الرسالة يُستبدل باسم الخاصية.
4. الـ `value is null` مقبول، حتى تعمل مع `decimal?`‎. الإلزام مسؤولية أخرى.
5. الـ `value is decimal price` هو pattern matching: فحص النوع والتحويل معًا.
6. الـ `is >= 0 and <= Max` شرط الحدود.
7. الـ `decimal.Round(price, 2) == price` صحيح فقط إن لم توجد أرقام بعد الخانة الثانية. جرب: 10.005 يقرب إلى 10.00 فلا يساوي.

*‏*Why:** لو مر 10.005، لخزنه SQL Server مقربًا دون إخبار أحد، واختلف الرد عن المخزن.

*‏*Alternatives:** ‎`[Range(typeof(decimal), ...)]`‎ يفحص الحدود لا عدد الخانات. و ‎`[RegularExpression]`‎ يعمل على النص وهو أقل وضوحًا. ومكتبة FluentValidation أقوى لكنها dependency جديدة من أجل قاعدة واحدة.

**هذا الملف لم يكن في الخطة المعتمدة، وذُكر في وصف PR #2.**

*‏*What if we removed it:** سعر سالب يصل إلى قاعدة البيانات، فيرفضه `CK_Products_Price`، لكن كـ `500` بدل `400`. لا فساد في البيانات، لكن تجربة سيئة.

**Interview Questions:**

- **س: متى تكتب custom attribute؟** ج: عندما تتكرر القاعدة على أكثر من خاصية ولا يعبر عنها attribute جاهز، ولا تحتاج قاعدة بيانات.

### File: DTOs/CreateOrderDto.cs و DTOs/OrderDto.cs و DTOs/OrderItemDto.cs

**الكود الحالي: `DTOs/CreateOrderDto.cs` الأسطر 6–21**

```csharp
public class CreateOrderItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CreateOrderDto
{
    [StringLength(Limits.ShippingAddress)]
    public string? ShippingAddress { get; set; }

    [StringLength(Limits.PaymentMethod)]
    public string PaymentMethod { get; set; } = "Cash";

    public List<CreateOrderItemDto> Items { get; set; } = new List<CreateOrderItemDto>();
}
```
**الكود الحالي: `DTOs/OrderDto.cs` الأسطر 3–15**

```csharp
public class OrderDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string ProductName {  get; set; }
    public string Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ShippingAddress { get; set; }
    public string PaymentMethod { get; set; }
    public bool IsPaid { get; set; }
    public decimal TotalPrice { get; set; }
    public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
}
```
**الكود الحالي: `DTOs/OrderItemDto.cs` الأسطر 3–9**

```csharp
public class OrderItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

*‏*Explanation:** ما **لا** يوجد في `CreateOrderDto` أهم مما يوجد: لا `UserId` ولا `UnitPrice` ولا `TotalPrice` ولا `IsPaid`. كلها يحددها الخادم.

**التغيير في PR #2:** أطوال النصوص، و `double` إلى `decimal`. الـ JSON ما زال أرقامًا، فلا ينكسر العميل.

**مشاكل باقية:** `OrderDto.ProductName` لا تُملأ أبدًا. و `Items` تقبل عنصرًا null، فإرسال ‎`{"items":[null]}`‎ يعطي `500` مع `NullReferenceException` عند السطر 52 في `OrderService`. **مُجرَّب.** وفي Development يظهر الـ stack trace للعميل.

## 6.13 الـ Interfaces

### File: Interfaces/IProductService.cs و Interfaces/IProductRepository.cs

**قبل (commit `239f254`): `Interfaces/IProductRepository.cs` الأسطر 5–12**

```csharp
public interface IProductRepository
{
    Task<List<Product>> GetAll();
    Task<Product?> GetById(int id);
    Task Add(Product product);
    Task Update(Product product);
    Task Delete(int id);
}
```
**الكود الحالي: `Interfaces/IProductRepository.cs` الأسطر 5–13**

```csharp
public interface IProductRepository
{
    Task<List<Product>> GetAll();
    Task<Product?> GetById(int id);
    Task Add(Product product);
    Task Update(Product product);
    /// <returns>False when orders still refer to the product, so it was not deleted.</returns>
    Task<bool> Delete(int id);
}
```

*‏*Explanation:** الفرق أن `Task Delete` أصبح `Task<bool> Delete`. الأول يقول «انتهيت»، والثاني يقول «نجحت أو رُفضت». وكذلك `IProductService.DeleteProduct`.

*‏*Why `bool` وليس exception؟** رفض الحذف نتيجة متوقعة. الـ exceptions للحالات غير المتوقعة. **عيب الـ `bool`:** لا يميز «غير موجود» عن «حُذف»، ولهذا يرجع حذف منتج غير موجود `200`. نوع مثل enum فيه `Deleted` و `NotFound` و `InUse` يحل ذلك.

### File: Interfaces/IOrderService/IOrderService.cs و Interfaces/IOrderRepository.cs

**قبل (commit `fc2078c`): `Interfaces/IOrderRepository.cs` الأسطر 6–15**

```csharp
public interface IOrderRepository
{
    double CalculateTotalProducts(int orderId);
    void CreateOrder();
    void AddProductToOrder(int orderId, int productId);
    List<Order> GetOrdersWithProducts();

    List<OrderDto> GetOrdersDto();

}
```
**الكود الحالي: `Interfaces/IOrderRepository.cs` الأسطر 6–15**

```csharp
public interface IOrderRepository
{
    void AddOrder(Order order);
    Order? GetOrderWithItems(int orderId);
    List<Order> GetAllOrdersWithItems();
    List<Order> GetOrdersWithItemsByUser(int userId);
    Product? GetProductById(int productId);
    void SaveChanges();

}
```
**الكود الحالي: `Interfaces/IOrderService/IOrderService.cs` الأسطر 6–14**

```csharp
public interface IOrderService
{
    OrderDto CreateOrder(int userId, CreateOrderDto dto);
    void AddProductToOrder(int orderId, int productId, int quantity);
    List<OrderDto> GetOrdersDto();
    List<OrderDto> GetOrdersDtoByUser(int userId);
    decimal CalculateTotalProducts(int orderId);
    bool UpdateOrderStatus(int orderId, OrderStatus status);
}
```

*‏*Explanation:** في يونيو كان الـ repository يحسب الإجمالي ويرجع DTOs، أي منطق عمل في المكان الخطأ. في نوفمبر نقلت أنت المنطق إلى الـ service، وصار الـ repository يرجع entities فقط. هذا refactoring حقيقي تستطيع الحديث عنه.

في PR #2 تغير `double CalculateTotalProducts` إلى `decimal` فقط.

*‏*What if we removed it:** لو حذفت الـ interfaces وسجلت الـ classes مباشرة، لعمل المشروع. ستخسر سهولة استبدالها في الاختبارات.

**ملاحظة تنظيم:** المجلد `Interfaces/IOrderService/`‎ يجعل الـ namespace بنفس اسم الـ interface، وهذا مربك ولا يتبعه باقي المشروع.

## 6.14 File: Controllers/ProductController.cs

*‏*Purpose:** endpoints المنتجات.

*‏*Code قبل:**

**قبل (commit `239f254`): `Controllers/ProductController.cs` الأسطر 90–99**

```csharp
[HttpDelete("{id}")]
[Authorize(Roles ="Admin")]
public async Task<IActionResult> Delete(int id)
{
    if (id <= 0)
        return BadRequest("ID غلط");

    await service.DeleteProduct(id);
    return Ok("تم الحذف بنجاح");
}
```

*‏*Code بعد:**

**الكود الحالي: `Controllers/ProductController.cs` الأسطر 90–102**

```csharp
[HttpDelete("{id}")]
[Authorize(Roles ="Admin")]
public async Task<IActionResult> Delete(int id)
{
    if (id <= 0)
        return BadRequest("ID غلط");

    var deleted = await service.DeleteProduct(id);
    if (!deleted)
        return Conflict("مينفعش تحذف منتج موجود في أوردرات");

    return Ok("تم الحذف بنجاح");
}
```
**الكود الحالي: `Controllers/ProductController.cs` الأسطر 20–37**

```csharp
//هنعمل ايندبوينت للقراءه عشان اي حد مش مسجل الدخول يقدر يخش يشوف المنتجات
[HttpGet]
[Authorize]
public async Task<IActionResult> GetAll()
{
    var products = await service.GetAllProducts();
    if (!products.Any())
    {
        return NotFound("مفيش منتجات");

    }
    return Ok(products);
}

[HttpGet("expensive")]
[Authorize]
public async Task<IActionResult> GetExpensive()
    => Ok(await service.GetExpensiveProducts());
```

**Explanation:**

- الـ `Conflict` = `409`: الطلب مفهوم، لكنه يتعارض مع حالة البيانات.
- التعليق فوق `GetAll` يقول إن غير المسجل يستطيع رؤية المنتجات، بينما ‎`[Authorize]`‎ يمنعه. **الكود هو الحقيقة لا التعليق.** قرارك أن تكون عامة، والتنفيذ مؤجل لخطوة الـ catalogue.
- القائمة الفارغة ترجع `404`. العرف أنها `200` مع ‎`[]`‎، لأن البحث نجح ولم يجد شيئًا. لاحظ عدم الاتساق: `expensive` ترجع `200` مع ‎`[]`‎. **مُجرَّب.**
- الفحص `dto == null` في `AddProduct` لا يصل إليه التنفيذ، لأن ‎`[ApiController]`‎ يرد قبله. وكذلك فحص الاسم الفارغ في `Search`. **مُجرَّب.**

*‏*Why:** قبل PR #2 كانت قاعدة البيانات تسمح بالحذف وتمحو السطور. الآن ترفض، فاحتاج الـ API طريقة لإخبار العميل.

*‏*What if we removed it:** لو تجاهلنا `deleted`، لقال الـ API «تم الحذف» والمنتج ما زال موجودًا. الكذب في الـ API أسوأ من الخطأ.

**Interview Questions:**

- **س: متى 400 ومتى 409؟** ج: 400 الطلب نفسه خاطئ وسيفشل دائمًا. 409 الطلب سليم لكن الحالة الحالية تمنعه.

## 6.15 File: Services/ProductService.cs

*‏*Purpose:** قواعد المنتجات والتحويل إلى DTO.

**الكود الحالي: `Services/ProductService.cs` الأسطر 16–38**

```csharp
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
```
**الكود الحالي: `Services/ProductService.cs` الأسطر 73–89**

```csharp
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
```

**Explanation:**

- الـ `ToDto` مكان واحد للتحويل، و `Select(ToDto)`‎ يمرر الـ method نفسها كـ delegate.
- الـ ‎`=>`‎ في `GetAllProducts` تسمى expression-bodied member.
- الـ `UpdateProduct` يطبق partial update: يغير فقط ما أُرسل.
- الرقم 100 في «غالي ورخيص» رقم سحري. ومنتج سعره 100 بالضبط لا يظهر في أي منهما، لأن الشرطين ‎`> 100` و ‎`< 100`.

**التغيير في PR #2:** سطر واحد، `DeleteProduct` يمرر الـ `bool`.

**تطورها في نوفمبر:** أضفت أنت `GetById` و `UpdateProduct` والمخزون والصورة. ملاحظة: `GetById` في الـ service لا يناديها أي controller حاليًا.

*‏*Alternative:** نقل التصفية إلى الـ repository: `context.Products.Where(p => p.Category == category).ToListAsync()`‎. هنا يصبح `WHERE` داخل SQL.

**Interview Questions:**

- **س: ما مشكلة الأداء هنا؟** ج: كل بحث يحمّل الجدول كله. أنقل `Where` إلى `IQueryable` وأضيف pagination، ثم أقيس قبل إضافة index.

## 6.16 File: Repositories/ProductRepository.cs

*‏*Code قبل:**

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

*‏*Code بعد:** معروض في 5.2. الفرق هو `try/catch` والنوع الراجع.

**الكود الحالي: `Repositories/ProductRepository.cs` الأسطر 28–38**

```csharp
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
```

**Explanation:**

- الـ `Add` يغير الحالة إلى Added في الذاكرة، والـ `SaveChangesAsync` يرسل `INSERT`.
- الـ `Update` يعلّم كل الأعمدة كمعدلة، وخطره مشروح في 3.2.
- الرقم 547 في `Delete` هو خطأ كسر constraint من نوع foreign key أو check. عند الحذف السبب الوحيد الممكن هو الـ foreign key.

*‏*Why نمسك الخطأ في الـ repository؟** لأن `SqlException` تفصيل يخص SQL Server. لو وصل إلى الـ controller لتسربت تفاصيل التخزين إلى طبقة HTTP.

**لاحظ التناقض:** الـ `AuthService` يمسك `SqlException` في الـ service، لأنه بلا repository.

*‏*What if we removed it:** حذف المنتج المستخدم يعطي `500`.

## 6.17 File: Controllers/OrderController.cs

*‏*Purpose:** endpoints الطلبات.

*‏*Code قبل:** في يونيو كان `CreateOrder` لا يأخذ شيئًا:

**قبل (commit `fc2078c`): `Controllers/OrderController.cs` الأسطر 30–36**

```csharp
[HttpPost]
[Authorize]
public IActionResult CreateOrder()
{
    service.CreateOrder();
    return Ok("Order created");
}
```

كان ينشئ `new Order()`‎ بـ `UserId = 0`، أي طلب بلا صاحب. والمتوقع من الـ schema أن يرفضه الـ foreign key (استنتاج من الكود، لم يُجرَّب).

*‏*Code بعد (من commit نوفمبر، ولم تغيره الـ PRs):**

**الكود الحالي: `Controllers/OrderController.cs` الأسطر 25–34**

```csharp
private int GetUserId() =>
    int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

[HttpGet("{orderId}/total")]
[Authorize]
public IActionResult CalculateTotalProducts(int orderId)
{
    var total = service.CalculateTotalProducts(orderId);
    return Ok(total);
}
```
**الكود الحالي: `Controllers/OrderController.cs` الأسطر 51–57**

```csharp
[HttpGet]
[Authorize]
public IActionResult GetOrders()
{
    var orders = service.GetOrdersDto();
    return Ok(orders);
}
```
**الكود الحالي: `Controllers/OrderController.cs` الأسطر 75–92**

```csharp
[HttpGet("my_orders")]
[Authorize]
public IActionResult GetMyProducts()
{
    var orders = service.GetOrdersDtoByUser(GetUserId());
    return Ok(orders);
}

[HttpPut("{orderId}/status")]
[Authorize(Roles = "Admin")]
public IActionResult UpdateStatus(int orderId, [FromQuery] OrderStatus status)
{
    var success = service.UpdateOrderStatus(orderId, status);
    if (!success)
        return NotFound("الأوردر مش موجود");

    return Ok("تم تحديث الحالة");
}
```

**Explanation:**

- الـ `GetUserId()`‎ يقرأ claim الرقم. الـ ‎`!`‎ آمن عمليًا لأن ‎`[Authorize]`‎ يضمن token صالحًا، وكل token نصدره فيه هذا الـ claim.
- الـ ‎`[FromQuery] OrderStatus status` يقبل الاسم `Cancelled` أو الرقم.
- الـ `try/catch (InvalidOperationException)`‎ يحول أخطاء القواعد إلى `400`.

**خطر في هذا الأسلوب:** الـ `InvalidOperationException` ترميها مكتبات كثيرة أيضًا، منها EF Core. قد يظهر خطأ داخلي للعميل كـ `400` مع رسالته. الأفضل exception خاص بالمشروع أو result type.

**❌ المشكلة الأهم:** قارن `GetMyProducts` التي تستخدم `GetUserId()`‎ مع `GetOrders` و `CalculateTotalProducts` اللتين لا تستخدمانه. شُرحت في 5.8.

**Interview Questions:**

- **س: كيف تكتشف IDOR في code review؟** ج: أبحث عن كل endpoint فيه id في المسار، وأسأل: أين يقارن هذا بالمستخدم الحالي؟ إن لم أجد، فهي ثغرة.

## 6.18 File: Services/OrderService.cs

*‏*Purpose:** قلب المتجر.

*‏*Code قبل:** في يونيو كانت تمرر النداء فقط:

**قبل (commit `fc2078c`): `Services/OrderService.cs` الأسطر 25–38**

```csharp
public double CalculateTotalProducts(int orderId)
{
    return orderRepository.CalculateTotalProducts(orderId);
}

public void CreateOrder()
{
    orderRepository.CreateOrder();
}

public void AddProductToOrder(int orderId, int productId)
{
    orderRepository.AddProductToOrder(orderId, productId);
}
```

والمنطق كان في الـ repository. في نوفمبر كتبت أنت `CreateOrder` الحالي وكل القواعد. تغييرات PR #2 محدودة: `double` إلى `decimal` في ثلاثة مواضع.

*‏*Code بعد:** الـ `CreateOrder` مشروح سطرًا سطرًا في 5.3، و `AddProductToOrder` في 5.5. بقي التحويل:

**الكود الحالي: `Services/OrderService.cs` الأسطر 162–179**

```csharp
private static OrderDto MapToDto(Order o) => new OrderDto
{
    Id = o.ID,
    UserId = o.UserId,
    Status = o.Status.ToString(),
    CreatedAt = o.CreatedAt,
    ShippingAddress = o.ShippingAddress,
    PaymentMethod = o.PaymentMethod,
    IsPaid = o.IsPaid,
    TotalPrice = o.TotalPrice,
    Items = o.OrderItems.Select(oi => new OrderItemDto
    {
        ProductId = oi.ProductId,
        ProductName = oi.Product?.ProductName ?? "",
        Quantity = oi.Quantity,
        UnitPrice = oi.UnitPrice
    }).ToList()
};
```

**Explanation:**

- الـ `static` لأنها لا تحتاج حالة من الـ object.
- الـ `o.Status.ToString()`‎ يرسل ‎`"Pending"`‎ بدل 0، وهو أوضح للعميل.
- الـ `oi.Product?.ProductName ?? ""`‎: إن لم يُحمّل المنتج نرجع نصًا فارغًا بدل خطأ.

**لماذا `throw` وليس `return false`؟** لأن الأسباب كثيرة ولكل منها رسالة. الـ `bool` لا يحملها.

**نقطة قوة تستحق الذكر:** `SaveChanges` مرة واحدة في النهاية، فلا يوجد طلب نصف محفوظ.

**قائمة المشاكل المفتوحة هنا:** البيع الزائد، والدفع الوهمي، والملكية، والانتقالات، وعدم إرجاع المخزون، والعنصر الـ null. كلها في Module 8.

*‏*What if we changed it:** لو نقلنا `AddOrder` إلى داخل الـ `foreach`، لحُفظ الطلب قبل اكتمال الفحوص، وفقدنا الـ atomicity.

**Interview Questions:**

- **س: كيف تحسن هذه الـ class؟** ج: أفصل الدفع خلف interface يُحقن، وأنقل قواعد الحالة إلى `Order`، وأجعل خصم المخزون جملة SQL شرطية داخل transaction، وأمرر `userId` لكل عملية. كل تغيير في PR مستقل مع اختباره.

## 6.19 File: Repositories/OrderRepository.cs

*‏*Code قبل:**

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

*‏*Code بعد:**

**الكود الحالي: `Repositories/OrderRepository.cs` الأسطر 22–34**

```csharp
public void AddOrder(Order order)
{
    context.Orders.Add(order);
    context.SaveChanges();
}

public Order? GetOrderWithItems(int orderId)
{
    return context.Orders
        .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
        .FirstOrDefault(o => o.ID == orderId);
}
```

**Explanation:**

- الـ `Include` يحمّل العناصر مع الطلب، و `ThenInclude` ينزل مستوى إلى المنتج. يسمى **eager loading**.
- بدونهما ستكون `OrderItems` فارغة، وسيحسب الإجمالي صفرًا دون خطأ!
- الـ SQL استعلام واحد بـ `LEFT JOIN`، فلا توجد مشكلة **N+1** (استعلام إضافي لكل طلب).
- الـ `FirstOrDefault` يرجع `null` إن لم يجد، أما `First` فترمي exception.

*‏*Why:** الـ repository صار يجيب عن أسئلة بيانات فقط.

**تحسينات ممكنة:** `AsNoTracking()`‎ للقراءة، و async، و pagination لـ `GetAllOrdersWithItems`.

**Interview Questions:**

- **س: ما مشكلة N+1؟** ج: استعلام لجلب N طلبًا ثم استعلام لعناصر كل طلب. الحل `Include` أو projection بـ `Select`.
- **س: ما الفرق بين eager و lazy loading؟** ج: الأول يجلب المرتبط مع الاستعلام، والثاني يجلبه عند أول وصول. المشروع لا يفعّل lazy loading.

## 6.20 File: Payments/ و Interfaces/IPayment.cs

**التطور:** في يونيو كانت `Cash` و `Visa` فارغتين، و `IPayment` معرفة `internal` بلا منفذ. في نوفمبر أضفت التنفيذ والـ factory.

**الكود الحالي: `Interfaces/IPayment.cs` الأسطر 3–7**

```csharp
public interface IPayment
{
    bool ProcessPayment(decimal amount);

}
```
**الكود الحالي: `Payments/Cash.cs` الأسطر 5–11**

```csharp
public class Cash :IPayment
{
    public bool ProcessPayment(decimal amount)
    {
        return amount > 0;
    }
}
```

الباقي معروض في 5.6.

*‏*Backend Concepts:** الـ **Strategy pattern** (تنفيذات متعددة لعقد واحد) والـ **Factory pattern** (اختيار التنفيذ). الفكرة صحيحة، والمحتوى ناقص.

**لماذا `throw` في الـ default؟** طريقة غير معروفة يجب أن تفشل بصوت عالٍ. والـ ‎`?.Trim().ToLower()`‎ تقبل ‎`" Visa "`‎ و ‎`"CASH"`‎.

**تفصيل:** الـ `order.PaymentMethod` تحفظ النص كما أرسله العميل. في التجربة وُجد `cash` و `Cash` في نفس الجدول. توحيد القيمة أو استخدام enum أفضل.

**Interview Questions:**

- **س: لماذا الـ static factory مشكلة؟** ج: لا أستطيع حقن مزود وهمي في الاختبار، ولا إعطاء `Visa` ما ستحتاجه من `HttpClient` وإعدادات.

## 6.21 ملفات الإعداد

### File: appsettings.json و appsettings.Development.json

**قبل (commit `239f254`): `appsettings.json` الأسطر 1–9**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;"
  },
  "Jwt": {
    "Key": "***REMOVED***",
    "Issuer": "ECommerceAPI",
    "Audience": "ECommerceClient"
  },
```
**الكود الحالي: `appsettings.json` الأسطر 1–13**

```json
{
  "Jwt": {
    "Issuer": "ECommerceAPI",
    "Audience": "ECommerceClient"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```
**الكود الحالي: `appsettings.Development.json` الأسطر 1–11**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ECommerceApiDb;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

*‏*Explanation:** الملف الأول يُحمّل في كل البيئات، ففيه ما هو عام وغير سري. الثاني في Development فقط. نص الاتصال هنا بلا كلمة مرور لأنه يستخدم Windows Authentication.

| الجزء | المعنى |
| --- | --- |
| `Server=.`‎ | الـ SQL Server الافتراضي على هذا الجهاز |
| `Database=ECommerceApiDb` | اسم القاعدة |
| `Trusted_Connection=True` | ادخل بحساب Windows الحالي |
| `TrustServerCertificate=True` | اقبل شهادة غير موثقة. للتطوير فقط |

*‏*What if:** لو بقي نص الاتصال في `appsettings.json` ونسينا ضبطه في الإنتاج، لحاول الخادم الاتصال بقاعدة محلية بصمت بدل فشل واضح.

### File: ECommerceAPI.csproj

**الكود الحالي: `ECommerceAPI.csproj` الأسطر 3–29**

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
  <Nullable>enable</Nullable>
  <ImplicitUsings>enable</ImplicitUsings>
  <UserSecretsId>ecommerce-api-7f0c2f0e-5b0e-4f4e-9f63-2f1f6a1f4c55</UserSecretsId>
  <!-- The tests live under this folder but are a separate project. -->
  <DefaultItemExcludes>$(DefaultItemExcludes);tests/**</DefaultItemExcludes>
</PropertyGroup>

<ItemGroup>
  <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="10.0.8" />
  <PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.0.16" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.16">
    <PrivateAssets>all</PrivateAssets>
    <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
  </PackageReference>
  <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.16" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="10.0.16">
    <PrivateAssets>all</PrivateAssets>
    <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
  </PackageReference>
  <PackageReference Include="Swashbuckle.AspNetCore" Version="10.3.1" />
</ItemGroup>

<ItemGroup>
  <InternalsVisibleTo Include="ECommerceAPI.Tests" />
</ItemGroup>
```

**Explanation:**

- الـ `UserSecretsId` معرف الملف السري. المعرف نفسه ليس سرًا.
- الـ `DefaultItemExcludes` يستثني `tests/**`‎. بدونه سيحاول المشروع الرئيسي بناء ملفات الاختبارات لأنها داخل مجلده.
- الـ `InternalsVisibleTo` يسمح للاختبارات باستخدام constructor من نوع `internal`.
- الـ `PrivateAssets>all` للأدوات التي لا تُشحن مع التطبيق.
- الـ `JwtBearer` بقيت `10.0.8` عمدًا، لأن إصدارات أحدث فُحصت وقتها كانت تجلب حزمة فيها تحذير أمني.

### File: Properties/launchSettings.json و ECommerceAPI.http و .gitignore

- **الـ `launchSettings.json`:** يُستخدم مع `dotnet run` محليًا فقط. يحدد `https://localhost:7062` و `http://localhost:5073` ويضبط البيئة على Development.
- **الـ `ECommerceAPI.http`:** ملف من القالب لتجربة طلبات داخل Visual Studio. ما زال يشير إلى `weatherforecast` فقط.
- **الـ ‎`.gitignore`:** خمس قواعد. في يونيو أُنشئ أولًا خطأً باسم ‎`.gitignore.txt`، فلم يعمل، ثم صُحح بعد 5 دقائق في `c73e502`. درس حقيقي من إخفاء Windows لامتدادات الملفات.

## 6.22 ملفات القالب وغير المستخدمة

- **الـ `WeatherForecast.cs` و `WeatherForecastController.cs`:** من قالب Visual Studio. الـ endpoint مفتوح للجميع ولا علاقة له بالمتجر. مرشح للحذف.
- **الـ `Interfaces/INotificationObserver.cs`:** بداية فكرة Observer pattern بلا منفذ أو مستخدم.

قول «هذا كود غير مستخدم وأعرف ذلك» في المقابلة أفضل بكثير من اختراع دور له.

## 6.23 ملفات الاختبارات والتوثيق

ملفات `tests/`‎ مشروحة في Module 7. أما التوثيق:

- **الـ `README.md`:** خطوات التشغيل والتحذير من النشر. في `8b6a523` أضيفت حماية من استخدام `ECommerceDB2` بعد ملاحظتك.
- **الـ `docs/decisions/001` و `002`:** سجلات قرارات (ADR): المشكلة، والقرار، والبدائل، وحالات الفشل.

**لماذا ADR؟** الكود يقول «ماذا»، والـ commit يقول «متى»، والـ ADR يقول «لماذا». بعد ستة أشهر ستنسى السبب.

# Module 7: الاختبارات والـ Debugging

## 7.1 أنواع الاختبارات

| النوع | يختبر | السرعة | في المشروع |
| --- | --- | --- | --- |
| Unit Test | قطعة واحدة معزولة | أجزاء من الثانية | `PublishedJwtKeyTests` و `A_new_user_is_a_customer_by_default` |
| Integration Test | عدة أجزاء معًا | أبطأ | `JwtConfigurationTests` و `SwaggerTests`: الـ pipeline الحقيقي بلا قاعدة بيانات |
| Database Test | الكود مع SQL Server حقيقي | الأبطأ | `DatabaseTests` |

**لماذا SQL Server حقيقي وليس in-memory provider؟** الـ provider الموجود في الذاكرة لا يطبق check constraints ولا unique indexes ولا السباقات كما يفعل SQL Server. سينجح الاختبار ويفشل الإنتاج.

**فجوة واضحة:** لا يوجد unit test واحد لقواعد `OrderService`. المشاكل المفتوحة في الطلبات ليس لها اختبار آلي حتى الآن.

## 7.2 النتيجة الفعلية

شُغلت الاختبارات يوم 2 يناير 2027 على الـ commit `cde5c0a`، بـ .NET SDK 10.0.116:

| الوضع | Passed | Skipped | Failed |
| --- | --- | --- | --- |
| بدون خادم اختبار | 19 | 8 | 0 |
| مع SQL Server 2022 مؤقت | 27 | 0 | 0 |

**كلمة skipped ليست passed.** عندما تشغلها بدون الإعداد، لم تُختبر قاعدة البيانات أصلًا.

**على جهازك:** أكدت أنت أن 16 اختبارًا نجحت بعد PR #1. لا توجد نتيجة مسجلة من جهازك لاختبارات PR #2.

## 7.3 الأدوات

- **الـ xUnit:** الـ ‎`[Fact]`‎ اختبار واحد، و ‎`[Theory]`‎ مع ‎`[InlineData]`‎ نفس الاختبار بقيم مختلفة. لذلك عدد الـ methods أقل من 27.
- **الـ `WebApplicationFactory<Program>`‎:** يشغل الـ API كاملًا في الذاكرة بدون منفذ شبكة، ويعطيك `HttpClient`.
- **الـ Arrange / Act / Assert:** جهّز، نفّذ، تحقق.

## 7.4 عزل الاختبارات والـ Fixtures

**الكود الحالي: `tests/ECommerceAPI.Tests/DatabaseTests.cs` الأسطر 20–27**

```csharp
public sealed class SqlServerFactAttribute : FactAttribute
{
    public SqlServerFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(TestDatabase.Server))
            Skip = $"Set {TestDatabase.Variable} to a SQL Server connection string to run this test.";
    }
}
```
**الكود الحالي: `tests/ECommerceAPI.Tests/DatabaseTests.cs` الأسطر 30–56**

```csharp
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
```

**Explanation:**

1. الـ `SqlServerFactAttribute` يرث من `FactAttribute` ويضع `Skip` إن غاب متغير البيئة.
2. الـ `TestDatabase` هو **fixture**: إعداد مشترك لكل اختبارات الـ class. الـ `IClassFixture` ينشئه مرة واحدة.
3. الاسم العشوائي `ECommerceApi_Test_<guid>`‎ يمنع الاصطدام.
4. الـ `InitialCatalog = name` يستبدل أي اسم قاعدة كتبته في المتغير. حتى لو أخطأت وكتبت `ECommerceDB2`، لن يلمسها.
5. الـ `MigrateAsync()`‎ يستخدم الـ migrations الحقيقية، فالاختبار يثبت أنها تعمل.
6. الـ `DisposeAsync` يحذف القاعدة التي أنشأها فقط.

**العزل بين الاختبارات:** كلها تشارك نفس القاعدة، لذلك يستخدم كل اختبار email واسم منتج عشوائيين ولا يعتمد على الترتيب.

## 7.5 شرح الاختبارات بالمجموعات

### مجموعة JwtConfigurationTests (11 حالة)

**الكود الحالي: `tests/ECommerceAPI.Tests/JwtConfigurationTests.cs` الأسطر 52–64**

```csharp
[Theory]
[InlineData(null, "missing")]
[InlineData("   ", "missing")]
[InlineData("only-31-bytes-long-key-12345678", "too short")]
public void App_does_not_start_with_a_missing_or_weak_key(string? key, string expected)
{
    using var app = App(key);

    var error = Assert.Throws<OptionsValidationException>(() => app.CreateClient());

    Assert.Contains(expected, error.Message);
    if (!string.IsNullOrWhiteSpace(key)) Assert.DoesNotContain(key, error.Message);
}
```

| الاختبار | ماذا يثبت |
| --- | --- |
| `App_does_not_start_with_a_missing_or_weak_key` (3 حالات) | مفتاح غائب أو فراغات أو 31 بايت يوقف البرنامج، والرسالة لا تكشف المفتاح |
| `App_does_not_start_without_an_issuer` و ‎`..._an_audience` | الإعدادات الإلزامية |
| `App_does_not_start_without_a_connection_string` | الفشل المبكر |
| `Token_signed_with_the_configured_key_is_accepted` | الـ token الصحيح يمر |
| `Token_signed_with_another_key_is_rejected` | `401` |
| `Token_signed_with_another_algorithm_is_rejected` | HS512 مرفوض رغم المفتاح الصحيح |
| `Request_without_a_token_is_rejected` | `401` |
| `Customer_cannot_call_an_admin_endpoint` | `403` |

الجدول 8 صفوف والحالات 11، لأن ‎`[Theory]`‎ تعطي ثلاث حالات، والصف الثاني فيه اختباران.

**حيلة ذكية:** كيف يختبر token المقبول بلا قاعدة بيانات؟ ينادي `DELETE /api/product/0`. الـ token الصحيح يصل إلى الـ controller فيرد `400 ID غلط` قبل أي استعلام. فـ `400` هنا دليل نجاح المرور من الـ authorization!

### مجموعة PublishedJwtKeyTests (3)

تثبت أن أي مفتاح بصمته في القائمة مرفوض، وأن البصمة لم تتغير، وأن دالة الـ hash هي SHA-256 القياسية. ولا تحتوي المفتاح الحقيقي.

### مجموعة SwaggerTests (2)

`200` في Development و `404` في Production.

### مجموعة MigrationTests (2)

**الكود الحالي: `tests/ECommerceAPI.Tests/DatabaseTests.cs` الأسطر 63–80**

```csharp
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
```

الأول يمنع تكرار مشكلة نوفمبر: تغيير model ونسيان الـ migration. والثاني يضمن أن `InitialCreate` تنشئ فقط ولا تعيد تسمية شيء. كلاهما لا يتصل بأي خادم.

### مجموعة DatabaseTests (9)

| الاختبار | ماذا يثبت |
| --- | --- |
| `An_empty_server_gets_every_table` | الجداول الأربعة مع جدول التاريخ |
| `Admin_adds_a_product_and_a_customer_orders_it` | المسار الكامل: `403` للـ Customer، والسعر الدقيق، ونقص المخزون |
| `Simultaneous_registrations_create_one_account` | 8 متزامنة، حساب واحد |
| `The_database_itself_rejects_a_repeated_email` | الخطأ 2601 |
| `The_database_rejects_impossible_values` | القيود السبعة |
| `Invalid_products_get_400` | الـ validation |
| `A_product_in_an_order_cannot_be_deleted` | `409` وبقاء الطلب |
| `A_user_with_orders_cannot_be_deleted` | الخطأ 547 |
| `A_new_user_is_a_customer_by_default` | الـ default الآمن، ولا يحتاج خادمًا |

**حد مهم:** نجاح 27 اختبارًا لا يعني أن المشروع بلا مشاكل. يعني أن **ما اختُبر** يعمل. البيع الزائد موجود والاختبارات كلها خضراء.

## 7.6 HTTP Status Codes في المشروع

| الكود | المعنى | مثال هنا |
| --- | --- | --- |
| 200 | نجاح | معظم العمليات |
| 400 | الطلب خاطئ | سعر `10.005` أو كمية 0 |
| 401 | هوية غير معروفة | بلا token |
| 403 | لا صلاحية | Customer يضيف منتجًا |
| 404 | غير موجود | تعديل منتج غير موجود |
| 409 | تعارض مع الحالة | حذف منتج في طلب |
| 500 | خطأ في الخادم | عنصر null في الطلب |

## 7.7 تجربة الـ API بـ Swagger

1. شغّل `dotnet run` وافتح `https://localhost:7062/swagger`.
2. جرب `POST /api/auth/register` ثم `login` وانسخ الـ token.
3. **قيد حالي:** لا يوجد زر Authorize، لأن `AddSwaggerGen()`‎ بلا security definition. فلا يمكنك تجربة الـ endpoints المحمية من صفحة Swagger مباشرة.

للـ endpoints المحمية استخدم PowerShell:

```powershell
$base = "https://localhost:7062/api"
$login = @{ email = "sara@example.test"; password = "Passw0rd!x" } | ConvertTo-Json
$token = (Invoke-RestMethod "$base/auth/login" -Method Post -ContentType "application/json" -Body $login).token
Invoke-RestMethod "$base/product" -Headers @{ Authorization = "Bearer $token" }
```

هذه الأوامر **تتصل بقاعدة البيانات التي يشير إليها إعدادك**. تسجيل الدخول والقراءة لا يعدلان شيئًا.

## 7.8 كيف تقرأ exception؟

هذا خطأ حقيقي من التجربة:

```text
System.NullReferenceException: Object reference not set to an instance of an object.
   at ECommerceAPI.Services.OrderService.CreateOrder(Int32 userId, CreateOrderDto dto) in .../Services/OrderService.cs:line 52
   at ECommerceAPI.Controllers.OrderController.CreateOrder(CreateOrderDto OrderDTO) in .../Controllers/OrderController.cs:line 42
```

1. **النوع والرسالة:** شيء قيمته null.
2. **أول سطر من كودك:** `OrderService.cs:line 52`. ابدأ هنا وتجاهل أسطر الـ framework.
3. **من ناداه:** السطر التالي، `OrderController` 42.
4. **اقرأ السطر 52:** `item.ProductId`. إذن `item` هو الـ null.
5. **الـ `InnerException`:** أخطاء EF Core تخفي السبب الحقيقي داخلها. الـ `DbUpdateException` عامة، والـ `SqlException` بداخلها فيها الرقم.

| رقم خطأ SQL | المعنى |
| --- | --- |
| 2601 | تكرار في unique index |
| 2627 | تكرار في unique constraint أو primary key |
| 547 | كسر foreign key أو check |
| 4060 | لا يمكن فتح القاعدة المطلوبة |
| 18456 | فشل تسجيل الدخول إلى SQL Server |
| 208 | اسم جدول غير موجود |

## 7.9 تشخيص مشاكل الاتصال بقاعدة البيانات

اسأل بهذا الترتيب، وكلها خطوات قراءة فقط:

| السؤال | الأمر | إذا فشل |
| --- | --- | --- |
| هل الخادم يعمل؟ | `sqlcmd -S . -E -C -Q "SELECT @@VERSION"`‎ | شغّل خدمة SQL Server، أو صحح اسم الـ instance |
| أي قاعدة سيستخدم الـ API؟ | `dotnet ef dbcontext info` | راجع User Secrets ومتغيرات البيئة |
| هل يوجد متغير بيئة يغلب؟ | `Test-Path Env:ConnectionStrings__DefaultConnection` | احذفه وافتح terminal جديدًا |
| هل القاعدة موجودة؟ | `sqlcmd -S . -E -C -Q "SELECT name FROM sys.databases"`‎ | نفذ خطوات الـ README |
| هل طُبقت الـ migration؟ | `dotnet ef migrations list` | تظهر ‎`(Pending)`‎ بجانب غير المطبقة |

**لرؤية الـ SQL:** اضبط مستوى الـ log للفئة `Microsoft.EntityFrameworkCore.Database.Command` على `Information`. هكذا جُمعت أمثلة هذا الدليل. القيم تظهر ‎`?`‎ لأن EF Core يخفيها حماية للبيانات.

## 7.10 تقنيات Debugging

- **الـ Breakpoint:** ضعه عند `OrderService.cs` السطر 63، وراقب `product.Stock` و `item.Quantity`.
- **الـ Step Into (F11) و Step Over (F10):** ادخل إلى الـ method أو تجاوزها.
- **قسّم المسار نصفين:** هل وصل الطلب إلى الـ controller؟ إن لم يصل، فالمشكلة في الـ routing أو الـ authorization أو الـ validation.
- **الـ breakpoint لا يكشف السباقات،** لأنه يغير التوقيت. استخدم طلبات متزامنة كما في اختبار التسجيل.

## 7.11 أسئلة مقابلة

**س: ما الفرق بين unit و integration test؟**
ج: الأول يعزل قطعة ويستبدل ما حولها. الثاني يشغل الأجزاء الحقيقية معًا. عندي اختبار يشغل الـ API كاملًا مع SQL Server.

**س: لماذا لا تستخدم قاعدة التطوير في الاختبارات؟**
ج: سأفسد بياناتي، وستتأثر النتائج بما فيها. كل تشغيل ينشئ قاعدة باسم عشوائي ويحذفها.

**س: اختباراتك خضراء، هل المشروع جاهز؟**
ج: لا. الاختبار يثبت ما يغطيه فقط. أعرف ثلاث مشاكل بلا اختبارات: الملكية، والبيع الزائد، والدفع.

# Module 8: القرارات والمقايضات والمشاكل الباقية

## 8.1 سجل القرارات

| القرار | لماذا؟ | البدائل | الثمن |
| --- | --- | --- | --- |
| Layered monolith في مشروع واحد | الحجم صغير | Clean Architecture بعدة مشاريع، microservices | لا شيء يمنع طبقة من تجاوز أخرى إلا الانضباط |
| الـ Repository فوق EF Core | تسمية الاستعلامات وعزلها | `DbContext` مباشرة | كود إضافي، وأخفى `GetAll` ثم التصفية |
| JWT وليس cookies/session | stateless، ويناسب SPA منفصلة | session في الخادم | لا إلغاء فوري |
| HS256 | API واحد يوقّع ويتحقق | RS256 | من يتحقق يستطيع التوقيع |
| عمر الـ token ساعة | اخترته أنت لتقليل أثر السرقة | 24 ساعة، أو refresh tokens | تسجيل دخول متكرر |
| User Secrets ومتغيرات البيئة | بلا حزم أو cloud | Azure Key Vault | غير مشفرة محليًا |
| قاعدة منفصلة `ECommerceApiDb` | `ECommerceDB2` بيانات تدريب وبنموذج مختلف | تكييف الـ API معها | تبدأ فارغة |
| استبدال الـ migration بـ `InitialCreate` | لا قاعدة مهمة تعتمد على القديمة | إضافة migration ثانية | لا يصلح بعد وجود بيانات حقيقية |
| عدم تشغيل migration عند البدء | خطوة مقصودة ومراجعة | `Database.Migrate()`‎ في `Program.cs` | خطوة يدوية عند النشر |
| `decimal(18,2)`‎ | دقة المال | `double`، أو قروش كـ `int` | رقمان عشريان فقط |
| القيود في قاعدة البيانات أيضًا | تغطي السباقات والـ bugs | الكود فقط | أي تغيير يحتاج migration |
| رفض حذف منتج له طلبات | حفظ التاريخ | soft delete | لا يمكن إخفاء منتج قديم حاليًا |
| `Category` نص | لا قواعد خاصة بالفئات بعد | جدول `Categories` | أخطاء إملائية تنشئ فئات جديدة |
| اختبارات على SQL Server حقيقي | السباقات والقيود حقيقية | In-memory، Testcontainers | 8 اختبارات تُتخطى بلا إعداد |

## 8.2 لوحة الحالة

| الموضوع | الحالة | التفصيل |
| --- | --- | --- |
| إخفاء المفتاح والتحقق منه | ✅ | 14 اختبارًا من حالات الـ JWT والبصمة |
| التحقق من الـ token والأدوار | ✅ | `401` و `403` مختبران |
| تخزين كلمات المرور | ✅ | `PasswordHasher` |
| مخطط قاعدة البيانات وقيودها | ✅ | اختبارات على SQL Server |
| email فريد تحت التزامن | ✅ | 8 طلبات متزامنة |
| حفظ الطلب دفعة واحدة | ✅ | `SaveChanges` واحدة في كل عملية |
| الـ validation | ⚠️ | المنتجات جيدة، والتسجيل والطلبات ناقصة |
| معالجة الأخطاء | ⚠️ | `400` لقواعد العمل، و `500` لحالات مثل عنصر null |
| حالات الطلب | ⚠️ | قيمة صالحة فقط، بلا قواعد انتقال |
| ملكية الطلب | ❌ | **يمنع النشر** |
| البيع الزائد | ❌ | 40 طلبًا لـ 10 قطع |
| إرجاع المخزون عند الإلغاء | ❌ | لا يوجد كود له |
| حالة الدفع | ❌ | `IsPaid` دائمًا true |
| Idempotency | ❌ | التكرار ينشئ طلبين |
| Rate limiting | ❌ | محاولات login بلا حد |
| CI | ❌ | لا توجد GitHub Actions، فلا شيء يشغل الاختبارات تلقائيًا |

## 8.3 تفصيل المشاكل المفتوحة

### 1. ملكية الطلب ❌ (الأولوية الأولى)

- **الدليل:** Omar بلا طلبات، رأى طلبات Sara وعنوانها، وقرأ إجمالي طلبها، وأضاف إليه منتجين.
- **المكان:** `OrderController.cs` الأسطر 28 و 51 و 59.
- **السبب:** الـ `userId` لا يصل إلى الـ service.
- **الاتجاه المقترح:** شرط `UserId` داخل الاستعلام، و `404` لطلب الآخرين، و ‎`[Authorize(Roles = "Admin")]`‎ على قائمة الكل.

### 2. البيع الزائد ❌

- **الدليل:** 10 قطع و 40 طلبًا متزامنًا، نجحت كلها، وبقي المخزون 5.
- **المكان:** `OrderService.cs` السطر 68، والسطر 120.
- **الاتجاه المقترح:** `ExecuteUpdate` بشرط `Stock >= quantity` داخل transaction، وترتيب ثابت للمنتجات لتجنب deadlock.

### 3. إرجاع المخزون ❌

- **الدليل:** المخزون 5 و 3 قبل الإلغاء وبعده.
- **الخطر عند الإصلاح:** الإلغاء مرتين يجب أن يُرجع المخزون **مرة واحدة**. يحتاج انتقال حالة شرطيًا: `WHERE Status <> Cancelled`.

### 4. حالة الدفع ❌

- **الدليل:** 43 طلبًا، كلها `IsPaid = 1`.
- **الاتجاه:** سجل دفع له حالة مثل `Pending` و `Confirmed` و `Failed`. النقد يُدفع عند الاستلام، والبطاقة بتأكيد المزود.

### 5. حدود الـ Transaction ⚠️

- **ما يعمل:** كل عملية لها `SaveChanges` واحدة، أي transaction واحدة ضمنية.
- **ما سيحتاج انتباهًا:** عند استخدام `ExecuteUpdate` مع `SaveChanges`، تحتاج transaction صريحة داخل `CreateExecutionStrategy()`‎، لأن `EnableRetryOnFailure` مفعل. ولا تنادِ مزود دفع خارجي داخل transaction مفتوحة، فستبقى الأقفال طوال انتظار الشبكة.

### 6. اتساق البيانات ⚠️

- القيود تمنع القيم المستحيلة، لكنها لا تمنع القيم **الخاطئة منطقيًا**: مخزون 5 بعد بيع 40 من 10.
- لا يضمن شيء في قاعدة البيانات أن `TotalPrice` يساوي مجموع العناصر. الكود يحافظ عليه.
- تعديل اسم المنتج يكتب `Stock` القديم.

### 7. معالجة الأخطاء ⚠️

- لا `UseExceptionHandler`، فأخطاء الإنتاج `500` بلا نص موحد.
- الردود خليط: نص عربي عادي، و JSON من الـ validation. الأفضل شكل موحد مثل Problem Details (RFC 9457).
- طلب غير موجود في `GET /api/order/999/total` يرجع `200` مع `0`.

### 8. جاهزية الإنتاج ❌

المشروع **غير جاهز للنشر**، والـ README يقول ذلك. الناقص غير ما سبق: CI، و health checks، و CORS للواجهة، و rate limiting، و pagination، و monitoring، وإجراء نشر للـ migrations.

## 8.4 الخطوات المعتمدة التالية

| # | الخطوة | الحالة |
| --- | --- | --- |
| 1 | الأمان والإعدادات | ✅ PR #1 |
| 2 | الـ schema والـ migration | ✅ PR #2 |
| 3 | ملكية الطلبات | متوقفة مؤقتًا بسبب مرحلة التعلم |
| 4 | المخزون الذري | لاحقًا |
| 5 | دورة حياة الطلب | لاحقًا |
| 6 | الدفع | لاحقًا |
| 7 | الـ validation والأخطاء والـ async | لاحقًا |
| 8 | الـ catalogue والتحصين | لاحقًا |

## 8.5 أسئلة مقابلة

**س: ما أضعف نقطة في مشروعك؟**
ج: ملكية الطلبات. الـ API يتحقق من الهوية والدور، لا من أن الطلب يخص المستخدم. أعرف الأسطر والحل، ولذلك لم يُنشر.

**س: لو عندك يوم واحد فقط، ماذا تصلح؟**
ج: الملكية أولًا لأنها تسرب بيانات شخصية واستغلالها سهل. ثم البيع الزائد لأنه خسارة مباشرة.

**س: لماذا لم تصلح كل شيء في PR واحد؟**
ج: PRs صغيرة أسهل في المراجعة والاختبار والتراجع. ولا أبني إصلاح المخزون على schema غير صحيح.

**س: optimistic أم pessimistic أم conditional update؟**
ج: لمنتج عليه طلب كبير، التحديث الشرطي أبسط: جملة واحدة قصيرة والقرار في قاعدة البيانات. الـ optimistic ممتاز عندما يكون التعارض نادرًا، مثل تعديل Admin لمنتج. الـ pessimistic عندما أحتاج عدة خطوات على نفس الصف.

# Module 9: Git و GitHub و PowerShell

## 9.1 الفكرة في دقيقة

**الـ Git** برنامج على جهازك يحفظ لقطات من مشروعك. **الـ GitHub** موقع يستضيف نسخة من هذا التاريخ ويضيف المراجعة. Git يعمل بدون GitHub.

```text
Working directory  --git add-->  Staging area  --git commit-->  Local repository  --git push-->  GitHub (remote)
       ↑                                                              ↑                              │
       └──────────────── git switch / git restore ────────────────────┴────────── git pull ──────────┘
```

## 9.2 المصطلحات

| المصطلح | المعنى | في مشروعنا |
| --- | --- | --- |
| Repository | المشروع مع كل تاريخه | المجلد ‎`.git` هو التاريخ |
| Working directory | الملفات التي تراها وتعدلها | |
| Staging area | ما سيدخل الـ commit القادم | |
| Commit | لقطة لها رقم فريد ورسالة | `cde5c0a` |
| Branch | مؤشر متحرك إلى commit | `claude/project-thread-zophta` |
| main | الفرع الرسمي | |
| Remote / origin | العنوان على GitHub | `github.com/ahmed123255/ECommerceAPI` |
| Clone | تنزيل الـ repository كاملًا أول مرة | |
| Pull | جلب الجديد ودمجه في فرعك | |
| Pull Request | طلب مراجعة ودمج فرع | #1 و #2 |
| Merge | جمع تاريخ فرعين | `05eefc6` و `cde5c0a` |
| Git history | سلسلة الـ commits | `git log` |

*‏*Pull مقابل Pull Request:** الأول أمر على جهازك. الثاني صفحة مراجعة على GitHub. الاسم متشابه والمعنى مختلف تمامًا.

## 9.3 تاريخ مشروعنا الفعلي

```text
*   cde5c0a  Merge PR #2
|\
| * 8b6a523  Make the setup steps safe when User Secrets name another database
| * 4c9804e  Create the schema in its own database with one initial migration
|/
*   05eefc6  Merge PR #1
|\
| * fcfad22  Shorten access tokens from 24 hours to 1 hour
| * fa7b481  Limit Swagger to development, test key revocation and drop unneeded packages
| * aaf9ebc  Record the Git history clean-up in the JWT decision note
| * 2c0b898  Load the JWT key from outside the repository and validate it at startup
| * e714682  Stop tracking build output and Visual Studio user settings
|/
* 239f254  Fix bugs
* c73e502  Fix gitignore file
* 3788b7c  Add gitignore and remove build files
* fc2078c  Initial commit
```

**كيف تقرؤه؟** من الأسفل إلى الأعلى. كل ‎`*`‎ هو commit. الخط الذي يتفرع ثم يعود هو branch دُمج بـ merge commit له أبوان.

**قارن الرسائل:** الرسالة `Fix bugs` وصفت إعادة تصميم كاملة بـ 47 ملفًا. بعد شهر لن تعرف ماذا تعني. الرسالة `Shorten access tokens from 24 hours to 1 hour` تقول كل شيء.

## 9.4 الـ workflow الذي استخدمناه

1. فرع جديد من `main`.
2. ‏commits صغيرة لكل منها موضوع.
3. رفع الفرع وفتح Pull Request يشرح: ماذا، ولماذا، وكيف اختُبر.
4. مراجعتك، ثم طلب تعديلات، ثم commits جديدة على نفس الفرع. أمثلة: `fa7b481` بعد مراجعة PR #1، و `8b6a523` بعد ملاحظتك عن `ECommerceDB2`.
5. الدمج في `main`.
6. على جهازك: `git switch main` ثم `git pull`.

**إعادة كتابة التاريخ:** يوم 1 يناير 2027 أُعيدت كتابة الـ commits لاستبدال المفتاح المسرب بـ ‎`***REMOVED***`‎. رقم كل commit يُحسب من محتواه وأبيه، فتغيرت كل الأرقام. لذلك نُشر التاريخ النظيف في repository جديد، والقديم خاص باسم `ECommerceAPI-old`. هذا إجراء استثنائي، وليس عملًا يوميًا.

## 9.5 أوامر Git

| الأمر | ماذا يفعل | يغير ملفاتك؟ |
| --- | --- | --- |
| `git status` | ماذا تغير؟ وعلى أي فرع أنا؟ | لا |
| `git diff` | الفرق سطرًا سطرًا | لا |
| `git log` | تاريخ الـ commits | لا |
| `git branch` | قائمة الفروع | لا |
| `git switch` | الانتقال بين الفروع | **نعم**، تصبح الملفات كما في الفرع |
| `git pull` | جلب الجديد ودمجه | **نعم** |
| `git restore` | إلغاء تعديلات غير محفوظة | **نعم، ولا يمكن التراجع** |

### git status

```powershell
git status
```

ابدأ به دائمًا. الكلمة `modified` ملف تغير، و `Untracked` ملف لا يعرفه Git، و `working tree clean` لا شيء معلق.

### git diff

```powershell
git diff                                          # ما لم يدخل staging
git diff --staged                                 # ما سيدخل الـ commit
git diff 239f254 cde5c0a -- Services/AuthService.cs   # ملف واحد بين نسختين
```

الأمر الثالث يعرض أثر الـ PRs على `AuthService`. السطر الأحمر ‎`-`‎ حُذف، والأخضر ‎`+`‎ أضيف. اضغط `q` للخروج.

### git log

```powershell
git log --oneline --graph
git log --oneline -- Services/OrderService.cs     # تاريخ ملف واحد
git show 4c9804e --stat                           # ملفات commit واحد
```

### git branch و git switch

```powershell
git branch                    # النجمة * بجانب الفرع الحالي
git branch -a                 # مع فروع الـ remote
git switch main               # انتقل
git switch -c my-experiment   # أنشئ فرعًا وانتقل إليه
```

إن كان عندك تعديل يتعارض، يرفض Git الانتقال ويحمي عملك. احفظ في commit أولًا.

### git pull

```powershell
git switch main
git pull
```

هو `git fetch` ثم دمج. نفذه بعد دمج أي PR على GitHub. **تأكد أولًا** بـ `git status` أن مجلدك نظيف.

### git restore

```powershell
git restore Program.cs             # يرمي تعديلاتك غير المحفوظة في هذا الملف
git restore --staged Program.cs    # يخرجه من staging فقط، والتعديل يبقى
```

**⚠️ خطر:** الشكل الأول يمحو تعديلات لا توجد في أي مكان آخر. شغّل `git diff` قبله دائمًا. ولا تكتب `git restore .`‎ إلا إن كنت متأكدًا من كل الملفات.

## 9.6 أوامر .NET و SQL

| الأمر | يعدل الكود؟ | يعدل الإعدادات؟ | يعدل قاعدة البيانات؟ |
| --- | --- | --- | --- |
| `dotnet build` | لا، ينتج `bin` و `obj` | لا | لا |
| `dotnet run` | لا، يبني ثم يشغل | لا | لا بنفسه، لكن طلباتك إلى الـ API تعدلها |
| `dotnet ef dbcontext info` | لا | لا | لا |
| `dotnet ef migrations script` | لا | لا | لا، يطبع SQL فقط |
| `dotnet ef migrations add` | **نعم**، ينشئ ملفات migration | لا | لا |
| `dotnet ef database update` | لا | لا | **نعم** |
| `dotnet user-secrets set` | لا | **نعم**، خارج المشروع | لا |
| `dotnet test` | لا | لا | قاعدة مؤقتة فقط إن ضبطت المتغير |
| `sqlcmd` | لا | لا | حسب الـ SQL الذي تكتبه |

### dotnet build

يترجم C# إلى `ECommerceAPI.dll`. استخدمه لمعرفة أخطاء الـ compile. البناء الحالي فيه 21 تحذيرًا و 0 أخطاء. التحذير لا يمنع التشغيل، لكن اقرأه.

### dotnet run

يبني ثم يشغل الـ API بإعدادات `launchSettings.json`. يتوقف بـ `Ctrl+C`. إن غاب `Jwt:Key` فسيتوقف برسالة تخبرك بالأمر المطلوب.

### dotnet user-secrets set

```powershell
$bytes = New-Object byte[] 64
[Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($bytes))
```

1. مصفوفة 64 بايت فارغة.
2. ملؤها بأرقام عشوائية آمنة. لا تستخدم `Get-Random` للأسرار.
3. تحويلها إلى نص وحفظها باسم `Jwt:Key`.

**لا تشارك** مخرجات `dotnet user-secrets list`، لأنها تعرض المفتاح.

### dotnet ef dbcontext info

```powershell
dotnet ef dbcontext info
```

المخرجات من الخادم المؤقت:

```text
Type: ECommerceAPI.Data.AppDbContext
Provider name: Microsoft.EntityFrameworkCore.SqlServer
Database name: ECommerceApiDb
Data source: 127.0.0.1,14333
Options: EngineType=SqlServer
```

انظر إلى `Database name` قبل أي أمر يكتب. على جهازك سيكون `Data source` مختلفًا.

### dotnet ef database update

```powershell
dotnet ef database update --connection "Server=.;Database=ECommerceApiDb;Trusted_Connection=True;TrustServerCertificate=True"
```

**يعدل قاعدة البيانات.** ينشئها إن غابت ويطبق الـ migrations الناقصة. الـ ‎`--connection` تجعل الهدف مكتوبًا في الأمر نفسه. ما يحدث في الداخل مشروح في 3.10.

### sqlcmd

```powershell
sqlcmd -S . -E -C -d ECommerceApiDb -Q "SELECT name FROM sys.tables"
```

| الخيار | المعنى |
| --- | --- |
| ‎`-S .`‎ | الخادم المحلي الافتراضي |
| ‎`-E` | دخول بحساب Windows |
| ‎`-C` | اقبل شهادة الخادم |
| ‎`-d` | القاعدة |
| ‎`-Q` | نفذ هذا النص ثم اخرج |

أمر ترقية الـ Admin في الـ README **يكتب** في قاعدة البيانات:

```powershell
sqlcmd -S . -E -C -d ECommerceApiDb -Q "UPDATE Users SET Role = 0 WHERE Email = N'<your email>'"
```

الـ `N'...'`‎ نص Unicode. والـ `WHERE` هو أهم جزء: بدونه يصبح **كل** المستخدمين Admin. يجب أن يقول ‎`(1 rows affected)`‎. ثم سجل الدخول من جديد، لأن الدور داخل الـ token.

### أي هذه الأوامر نُفذ فعلًا؟

| الأمر | الدليل |
| --- | --- |
| إنشاء `Jwt:Key` و `dotnet run` و `dotnet test` على جهازك | أكدت أن البرنامج بدأ و Swagger فتح و 16 اختبارًا نجحت |
| `dotnet ef database update` لـ `ECommerceApiDb` على جهازك | أُرسلت لك الخطوات، ولا توجد نتيجة مسجلة |
| كل أوامر `dotnet ef` على خادم مؤقت | نُفذت، ومخرجاتها في هذا الدليل |

## 9.7 مواقف شائعة

| الموقف | ماذا تفعل |
| --- | --- |
| «لا أعرف أين أنا» | `git status` |
| «عدلت ملفًا وأريد رؤية الفرق» | `git diff` |
| «أريد التجربة دون خوف» | `git switch -c experiment` |
| «دُمج PR ولا أراه عندي» | `git switch main` ثم `git pull` |
| «أريد نسخة قديمة من ملف للقراءة» | `git show 239f254:Program.cs` |
| «ظهر conflict» | توقف، اقرأ العلامات ‎`<<<<<<<`‎، اختر النص الصحيح، ثم `git add` و commit |

## 9.8 أسئلة مقابلة

**س: ما الفرق بين `git fetch` و `git pull`؟**
ج: الـ fetch ينزل الجديد دون لمس ملفاتي. الـ pull يضيف الدمج.

**س: لماذا لا تعمل على main مباشرة؟**
ج: ليبقى main صالحًا دائمًا، ولأحصل على مراجعة واختبارات قبل الدمج.

**س: رفعت سرًا ثم حذفته في commit جديد، هل اختفى؟**
ج: لا، باقٍ في التاريخ. أغيّر السر أولًا، ثم أنظف التاريخ إن احتجت.

# ملحق أ: بنك أسئلة سريع

أجب بصوت عالٍ ثم قارن.

| # | السؤال | جوهر الإجابة |
| --- | --- | --- |
| 1 | ماذا يفعل ‎`[ApiController]`‎؟ | ردود `400` تلقائية، واستنتاج مصدر البيانات، وإلزام attribute routing |
| 2 | متى يُنشأ `OrderService` ومتى ينتهي؟ | Scoped: مع كل HTTP request |
| 3 | كيف حُفظ خصم المخزون دون استدعاء `Update`؟ | Change tracking |
| 4 | لماذا `UtcNow`؟ | توحيد التوقيت بين الخوادم والعملاء |
| 5 | ما وظيفة `Include`؟ | تحميل البيانات المرتبطة بـ JOIN |
| 6 | ماذا يحفظ `IsPaid` اليوم؟ | true دائمًا، وهذا خطأ معروف |
| 7 | من أين يأتي `userId`؟ | claim في الـ token الموقّع |
| 8 | لماذا `OrderItem.UnitPrice`؟ | السعر وقت الشراء |
| 9 | ما الخطأ 547؟ | كسر foreign key أو check |
| 10 | ما الخطأ 2601؟ | تكرار في unique index |
| 11 | كيف يعرف EF Core ما طُبق؟ | جدول ‎`__EFMigrationsHistory` |
| 12 | هل الـ JWT مشفر؟ | لا، موقّع فقط |
| 13 | ما الفرق بين hash و encryption؟ | الأول باتجاه واحد |
| 14 | أي مصدر إعدادات يغلب: User Secrets أم environment؟ | environment |
| 15 | لماذا فشل ‎`.gitignore` مع `bin`؟ | الملفات كانت متتبعة مسبقًا |
| 16 | لماذا 8 اختبارات skipped؟ | متغير خادم الاختبار غير مضبوط |
| 17 | هل `Stock >= 0` يمنع البيع الزائد؟ | لا، بسبب lost update |
| 18 | لماذا `Limits` بـ `const`؟ | الـ attributes تحتاج قيمة وقت الـ compile |
| 19 | ما الفرق بين `IQueryable` و `IEnumerable`؟ | التنفيذ في SQL أم في الذاكرة |
| 20 | ما الذي يمنع النشر الآن؟ | ملكية الطلبات، ثم المخزون والدفع |

# ملحق ب: تمارين دون تعديل الكود

1. ارسم من الذاكرة مسار `POST /api/order`، ثم قارن مع `Architecture_Diagrams.md`.
2. شغل `git diff 239f254 05eefc6 -- Program.cs` واشرح كل سطر أحمر وأخضر.
3. افتح `InitialCreate.cs` وتوقع جملة SQL لجدول `Orders`، ثم قارن مع `dotnet ef migrations script`.
4. اشرح لماذا يرجع حذف منتج غير موجود `200`، مع أرقام الأسطر.
5. اكتب على ورقة جدول زمني لطلبين متزامنين يبيعان آخر قطعة.
6. ابحث عن كل سطر يستخدم `GetUserId()`‎، ثم عن كل endpoint لا يستخدمه. ماذا تستنتج؟
7. ضع breakpoint في `AuthService.Login` وتابع طلبًا كاملًا.
8. اختر ملفًا عشوائيًا من Module 6 واشرحه لشخص آخر في دقيقتين.

# ملحق ج: هل وصلت إلى الهدف؟

- [ ] أشرح المعمارية كاملة وأرسمها.
- [ ] أعرف مسؤولية كل class مهمة.
- [ ] أتتبع request من HTTP إلى SQL والعودة.
- [ ] أشرح الجداول الأربعة وقيودها وسلوك الحذف.
- [ ] أشرح ماذا تفعل الـ migration داخل SQL Server.
- [ ] أشرح أجزاء الـ JWT وكيف يُتحقق منه.
- [ ] أشرح سبب كل تغيير مهم في PR #1 و PR #2.
- [ ] أذكر المقايضات والبدائل لثلاثة قرارات على الأقل.
- [ ] أذكر المشاكل المفتوحة بدليلها وحلها المقترح.
- [ ] أميز ما كتبته أنا عما كتبه Claude، وأشرح الاثنين.
