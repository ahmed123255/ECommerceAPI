# رسومات المعمارية والمسارات

كل رسم هنا يصف الكود عند الـ commit `cde5c0a`. الرسومات مكتوبة بـ Mermaid، ويعرضها GitHub مباشرة. في VS Code ستحتاج إضافة تدعم Mermaid.

المسارات المرسومة هي **الموجودة فعلًا**، ومنها المعيبة. الأماكن المعيبة عليها علامة ❌.

## 1. المعمارية العامة

```mermaid
flowchart TD
    Client["Client: Swagger / PowerShell / React later"] -->|"HTTP + JSON"| MW["Middleware pipeline<br/>Program.cs"]
    MW --> C1[AuthController]
    MW --> C2[ProductController]
    MW --> C3[OrderController]
    C1 --> S1[AuthService]
    C2 -->|IProductService| S2[ProductService]
    C3 -->|IOrderService| S3[OrderService]
    S2 -->|IProductRepository| R2[ProductRepository]
    S3 -->|IOrderRepository| R3[OrderRepository]
    S3 --> PF["PaymentFactory (static)"]
    PF --> Cash
    PF --> Visa
    S1 -->|"no repository"| DB[AppDbContext]
    R2 --> DB
    R3 --> DB
    DB -->|"EF Core: LINQ to SQL"| SQL[("SQL Server<br/>ECommerceApiDb")]
    JO["JwtOptions<br/>validated at startup"] -. signing key .-> S1
    JO -. validation key .-> MW
```

لاحظ سهمين مختلفين: `AuthService` يصل إلى `AppDbContext` مباشرة، و `JwtOptions` يغذي التوقيع والتحقق من مصدر واحد.

## 2. خريطة المجلدات والاعتماد

```mermaid
flowchart LR
    Controllers --> Interfaces
    Controllers --> DTOs
    Services --> Interfaces
    Services --> DTOs
    Services --> Models
    Services --> Payments
    Repositories --> Interfaces
    Repositories --> Models
    Repositories --> Data
    Data --> Models
    DTOs -->|Limits| Data
    Configuration --> ProgramCs["Program.cs"]
    Migrations -. generated from .-> Data
```

السهم من `DTOs` إلى `Data` بسبب `Limits` فقط. هذه مقايضة صغيرة: طبقة الـ request تعرف ثابتًا من طبقة البيانات حتى لا يتكرر الرقم.

## 3. بدء التشغيل

```mermaid
flowchart TD
    A["CreateBuilder(args)"] --> B["Read configuration<br/>appsettings → User Secrets → env"]
    B --> C{"DefaultConnection<br/>present?"}
    C -- No --> X1["InvalidOperationException<br/>app stops"]
    C -- Yes --> D["Register DbContext, repositories, services"]
    D --> E["AddJwtAuthentication"]
    E --> F["builder.Build()"]
    F --> G["Order the middleware"]
    G --> H["app.Run()"]
    H --> I{"JwtOptionsValidator"}
    I -- Fail --> X2["OptionsValidationException<br/>app stops"]
    I -- Success --> J["Now listening"]
    F -. "dotnet ef stops here" .-> K["Design-time AppDbContext"]
```

يوضح الرسم لماذا لا تحتاج أوامر `dotnet ef` إلى `Jwt:Key`، بينما تحتاج نص الاتصال.

## 4. رحلة الـ request في الـ middleware

```mermaid
flowchart LR
    R[Request] --> SW{"Development<br/>and /swagger?"}
    SW -- Yes --> SWR[Swagger page]
    SW -- No --> H[HttpsRedirection]
    H --> AN["Authentication<br/>who are you?"]
    AN --> AZ{"Authorization<br/>allowed?"}
    AZ -- "no valid token" --> E401[401]
    AZ -- "wrong role" --> E403[403]
    AZ -- OK --> V{"Model valid?"}
    V -- No --> E400[400]
    V -- Yes --> ACT[Controller action]
```

## 5. مخطط قاعدة البيانات (ER)

```mermaid
erDiagram
    Users ||--o{ Orders : "FK UserId, RESTRICT"
    Orders ||--o{ OrderItems : "FK OrderId, CASCADE"
    Products ||--o{ OrderItems : "FK ProductId, RESTRICT"
    Users {
        int Id PK "IDENTITY"
        nvarchar_100 Username "NOT NULL"
        nvarchar_256 Email UK "IX_Users_Email"
        nvarchar_256 PasswordHash "NOT NULL"
        int Role "0 Admin, 1 Customer"
    }
    Products {
        int Id PK "IDENTITY"
        nvarchar_200 ProductName "NOT NULL"
        decimal_18_2 Price "CK >= 0"
        nvarchar_100 Category "NOT NULL"
        int Stock "CK >= 0"
        nvarchar_2048 ImageUrl "NULL"
    }
    Orders {
        int ID PK "IDENTITY"
        decimal_18_2 TotalPrice "CK >= 0"
        int Status "CK 0 to 4"
        datetime2 CreatedAt "UTC"
        nvarchar_500 ShippingAddress "NULL"
        nvarchar_50 PaymentMethod "NOT NULL"
        bit IsPaid "NOT NULL"
        int UserId FK "IX_Orders_UserId"
    }
    OrderItems {
        int Id PK "IDENTITY"
        int OrderId FK "IX_OrderItems_OrderId"
        int ProductId FK "IX_OrderItems_ProductId"
        int Quantity "CK > 0"
        decimal_18_2 UnitPrice "CK >= 0"
    }
```

## 6. تطور التصميم

التصميم في يونيو 2026 (`fc2078c`):

```mermaid
erDiagram
    Users ||--o{ Orders : places
    Orders ||--o{ Products : "owns (wrong)"
```

التصميم منذ نوفمبر 2026 (`239f254`)، وأصبحت قاعدة البيانات تطابقه في PR #2:

```mermaid
erDiagram
    Users ||--o{ Orders : places
    Orders ||--o{ OrderItems : contains
    Products ||--o{ OrderItems : "sold as"
```

في الأول كان المنتج ملكًا لطلب واحد. في الثاني يشير سطر الطلب إلى المنتج، فيباع لأي عدد من العملاء.

## 7. التسجيل

```mermaid
sequenceDiagram
    actor U as Client
    participant C as AuthController
    participant S as AuthService
    participant H as PasswordHasher
    participant D as SQL Server
    U->>C: POST /api/auth/register
    Note over C: ApiController validates RegisterDto
    C->>S: Register(dto)
    S->>D: SELECT ... WHERE EXISTS (Email)
    alt Email exists
        S-->>C: false
        C-->>U: 400
    else Email is free
        S->>H: HashPassword
        H-->>S: salted hash, 84 characters
        S->>D: INSERT INTO Users (Role = 1)
        alt Another request won the race
            D-->>S: error 2601
            S-->>C: false
            C-->>U: 400
        else Saved
            S-->>C: true
            C-->>U: 200
        end
    end
```

## 8. تسجيل الدخول ثم نداء endpoint محمي

```mermaid
sequenceDiagram
    actor U as Client
    participant C as AuthController
    participant S as AuthService
    participant D as SQL Server
    participant M as JwtBearer middleware
    participant P as ProductController
    U->>C: POST /api/auth/login
    C->>S: Login(dto)
    S->>D: SELECT TOP(1) ... WHERE Email
    S->>S: VerifyHashedPassword
    alt Unknown email or wrong password
        C-->>U: 401
    else Correct
        S->>S: GenerateToken (HS256, 1 hour)
        C-->>U: 200 with token
    end
    U->>M: DELETE /api/product/5 with Bearer token
    M->>M: signature, algorithm, issuer, audience, lifetime
    alt Invalid token
        M-->>U: 401
    else Role is not Admin
        M-->>U: 403
    else Admin
        M->>P: Delete(5)
    end
```

## 9. بنية الـ JWT

```mermaid
flowchart LR
    H["Header<br/>alg HS256"] --> B1[Base64Url]
    P["Payload<br/>id, name, email, role, exp, iss, aud"] --> B2[Base64Url]
    B1 --> SI["HMAC-SHA256"]
    B2 --> SI
    K["Jwt:Key<br/>secret"] --> SI
    SI --> SG[Signature]
    B1 --> T["header.payload.signature"]
    B2 --> T
    SG --> T
```

## 10. ترتيب مصادر الإعدادات

```mermaid
flowchart BT
    A["appsettings.json"] --> B["appsettings.Development.json"]
    B --> C["User Secrets (Development only)"]
    C --> D["Environment variables"]
    D --> E["Command line"]
    E --> F["Final value"]
```

كل طبقة أعلى تغلب ما تحتها. هذا سبب أن secret قديمًا يشير إلى `ECommerceDB2` كان سيغلب `appsettings.Development.json`.

## 11. إنشاء طلب

```mermaid
sequenceDiagram
    actor U as Customer
    participant C as OrderController
    participant S as OrderService
    participant R as OrderRepository
    participant D as SQL Server
    U->>C: POST /api/order with items
    C->>C: GetUserId() from the token
    C->>S: CreateOrder(userId, dto)
    loop Each item
        S->>R: GetProductById
        R->>D: SELECT TOP(1) Products
        S->>S: check quantity and stock
        S->>S: Stock -= quantity, in memory
        S->>S: add OrderItem with current price
    end
    S->>S: PaymentFactory, ProcessPayment ❌ no real payment
    S->>R: AddOrder(order)
    rect rgb(225, 240, 235)
        Note over R,D: one transaction
        R->>D: INSERT Orders
        R->>D: UPDATE Products SET Stock = value ❌ lost update
        R->>D: INSERT OrderItems
    end
    S-->>C: OrderDto
    C-->>U: 200
```

## 12. حذف منتج

```mermaid
sequenceDiagram
    actor A as Admin
    participant C as ProductController
    participant S as ProductService
    participant R as ProductRepository
    participant D as SQL Server
    A->>C: DELETE /api/product/5
    C->>S: DeleteProduct(5)
    S->>R: Delete(5)
    R->>D: SELECT TOP(1) ... WHERE Id = 5
    R->>D: DELETE FROM Products WHERE Id = 5
    alt Used in an order
        D-->>R: error 547
        R-->>C: false
        C-->>A: 409 Conflict
    else Not used
        D-->>R: 1 row
        R-->>C: true
        C-->>A: 200
    end
```

إذا لم يوجد المنتج أصلًا، فلن تُرسل `DELETE` وسترجع `true`، أي `200`. هذا عيب صغير معروف.

## 13. البيع الزائد خطوة بخطوة ❌

```mermaid
sequenceDiagram
    participant A as Request A
    participant D as Products row
    participant B as Request B
    Note over D: Stock = 10
    A->>D: SELECT Stock
    D-->>A: 10
    B->>D: SELECT Stock
    D-->>B: 10
    A->>D: UPDATE SET Stock = 9
    Note over D: Stock = 9
    B->>D: UPDATE SET Stock = 9
    Note over D: Stock = 9, but 2 units were sold
```

## 14. حالات الطلب

الوضع **الحالي**: أي حالة إلى أي حالة، بقرار Admin. الرسم التالي هو **المقترح** ولم يُنفذ:

```mermaid
stateDiagram-v2
    [*] --> Pending
    Pending --> Confirmed
    Confirmed --> Shipped
    Shipped --> Delivered
    Pending --> Cancelled : return stock once
    Confirmed --> Cancelled : return stock once
    Delivered --> [*]
    Cancelled --> [*]
```

## 15. ماذا يفعل dotnet ef database update

```mermaid
flowchart TD
    A["dotnet ef database update"] --> B["Build the project, run Program.cs up to Build()"]
    B --> C["Get AppDbContext from DI"]
    C --> D{"Database exists?"}
    D -- No --> E["CREATE DATABASE"]
    D -- Yes --> F["Take the migration lock"]
    E --> F
    F --> G["Ensure __EFMigrationsHistory"]
    G --> H{"InitialCreate recorded?"}
    H -- Yes --> Z["Nothing to do"]
    H -- No --> T["BEGIN TRANSACTION"]
    T --> I["CREATE TABLE Products, Users, Orders, OrderItems"]
    I --> J["CREATE 4 indexes"]
    J --> K["INSERT history row"]
    K --> L["COMMIT"]
```

## 16. تاريخ الـ Git

```mermaid
gitGraph
    commit id: "fc2078c Initial"
    commit id: "3788b7c gitignore.txt"
    commit id: "c73e502 .gitignore"
    commit id: "239f254 Fix bugs"
    branch security
    commit id: "e714682 untrack bin/obj"
    commit id: "2c0b898 JWT key out"
    commit id: "aaf9ebc history note"
    commit id: "fa7b481 Swagger, tests"
    commit id: "fcfad22 1 hour tokens"
    checkout main
    merge security id: "05eefc6 PR 1"
    branch schema
    commit id: "4c9804e InitialCreate"
    commit id: "8b6a523 safe setup"
    checkout main
    merge schema id: "cde5c0a PR 2"
```

اسما الفرعين `security` و `schema` للتوضيح فقط. الفرع الحقيقي في المرتين كان `claude/project-thread-zophta`.
