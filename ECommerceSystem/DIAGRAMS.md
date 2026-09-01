# ECommerce System — Diagrams

---

## 1. ER Diagram

The system uses **two completely separate databases**.  
They never share tables. Communication between them happens over HTTP only.

---

### ECommerceDB — owned by MonolithAPI

```
┌─────────────────────────────────┐        ┌──────────────────────────────────────┐
│             Roles               │        │               Users                  │
├─────────────────────────────────┤        ├──────────────────────────────────────┤
│ PK  Id           int            │        │ PK  Id           int                 │
│     Name         nvarchar(50)   │        │     FirstName    nvarchar(100)       │
│                                 │        │     LastName     nvarchar(100)       │
│   UNIQUE INDEX on Name          │        │     Email        nvarchar(255) UNIQUE│
└─────────────────────────────────┘        │     PasswordHash nvarchar(max)       │
              │                            │     CreatedAt    datetime2           │
              │ 1                          │     IsActive     bit                 │
              │                            │ FK  RoleId       int                 │
              │ has many                   └──────────────────────────────────────┘
              ▼ *                                       │
        One Role → Many Users                           │ Many Users → One Role
        (FK: Users.RoleId → Roles.Id)                   │
        DELETE: RESTRICT                               ─┘


┌─────────────────────────────────┐        ┌──────────────────────────────────────┐
│           Categories            │        │              Products                │
├─────────────────────────────────┤        ├──────────────────────────────────────┤
│ PK  CategoryId  int             │        │ PK  ProductId    int                 │
│     Name        nvarchar(100)   │        │     Name         nvarchar(200)       │
│     Description nvarchar(500)?  │        │     SKU          nvarchar(50) UNIQUE │
│     IsActive    bit             │        │     Description  nvarchar(1000)?     │
└─────────────────────────────────┘        │     Brand        nvarchar(100)?      │
              │                            │     IsActive     bit                 │
              │ 1                          │ FK  CategoryId   int                 │
              │                            └──────────────────────────────────────┘
              │ has many                               │
              ▼ *                                      │ Many Products → One Category
        One Category → Many Products                   │
        (FK: Products.CategoryId → Categories.CategoryId)
        DELETE: RESTRICT
```

---

### WorkflowDB — owned by WorkflowService

```
┌──────────────────────────────────────────┐
│            ProductWorkflows              │
├──────────────────────────────────────────┤
│ PK  Id          int                      │
│     ProductId   int  ← NOT a FK          │
│                      (reference only,    │
│                       unique index)      │
│     Status      nvarchar(50)             │
│     CreatedBy   nvarchar(256)            │
│     CreatedAt   datetime2                │
│     UpdatedAt   datetime2                │
│                                          │
│   UNIQUE INDEX on ProductId              │
└──────────────────────────────────────────┘
          │                    │
          │ 1                  │ 1
          │                    │
          ▼ 1                  ▼ *
┌────────────────────────┐   ┌───────────────────────────────────────┐
│ ProductPricingInventory│   │           WorkflowAudits              │
├────────────────────────┤   ├───────────────────────────────────────┤
│ PK  Id              int│   │ PK  Id                int             │
│ FK  ProductWorkflowId  │   │ FK  ProductWorkflowId int             │
│     MRP    decimal(18,2│   │     Action            nvarchar(100)   │
│     SalePrice          │   │     FromStatus        nvarchar(50)?   │
│            decimal(18,2│   │     ToStatus          nvarchar(50)?   │
│     Currency nvarchar  │   │     Remark            nvarchar(500)?  │
│             (10)       │   │     PerformedBy       nvarchar(256)   │
│     StockQuantity  int │   │     PerformedAt       datetime2       │
│     StockStatus        │   │                                       │
│            nvarchar(20)│   │   APPEND-ONLY — never updated         │
│     CreatedAt datetime2│   └───────────────────────────────────────┘
│     UpdatedAt datetime2│
│                        │   One ProductWorkflow → Many WorkflowAudits
│   UNIQUE on            │   (FK: WorkflowAudits.ProductWorkflowId)
│   ProductWorkflowId    │   DELETE: CASCADE
└────────────────────────┘
One ProductWorkflow → One ProductPricingInventory
(FK: ProductPricingInventory.ProductWorkflowId)
DELETE: CASCADE
```

---

### Cross-Service Reference (NOT a database foreign key)

```
ECommerceDB                           WorkflowDB
────────────                          ──────────
Products.ProductId  ─── HTTP ──►  ProductWorkflows.ProductId
(int, PK)                            (int, unique index, NOT FK)

No SQL relationship exists.
WorkflowService calls MonolithAPI via HTTP if it needs product data.
```

---

### Relationship Summary

| Relationship | Type | Rule |
|---|---|---|
| Role → Users | One to Many | One role can have many users |
| Category → Products | One to Many | One category can have many products |
| ProductWorkflow → ProductPricingInventory | One to One | One workflow record has one pricing/inventory row |
| ProductWorkflow → WorkflowAudits | One to Many | One workflow record has many audit rows |
| Products.ProductId → ProductWorkflows.ProductId | Cross-service reference | HTTP only, no SQL FK |

---

## 2. Full System Flow Diagram

---

### Application Structure

```
┌─────────────────────────────────────────────────────────────────────┐
│                         CLIENT (Swagger / Frontend)                 │
└─────────────────────────────────────────────────────────────────────┘
                    │                              │
                    │ HTTP requests                │ HTTP requests
                    ▼                              ▼
┌──────────────────────────────┐    ┌──────────────────────────────────┐
│         MonolithAPI          │    │         WorkflowService          │
│    https://localhost:7118    │    │     https://localhost:7145       │
│                              │    │                                  │
│  Auth     /api/auth/*        │    │  Workflow /api/workflow/*        │
│  Catalog  /api/products/*    │◄──►│                                  │
│  Catalog  /api/categories/*  │    │  (calls MonolithAPI if needed)   │
│  Reports  /api/reports/*     │    │                                  │
└──────────────────────────────┘    └──────────────────────────────────┘
                    │                              │
                    ▼                              ▼
          ┌──────────────────┐          ┌──────────────────┐
          │   ECommerceDB    │          │   WorkflowDB     │
          │  (LocalDB/SQL)   │          │  (LocalDB/SQL)   │
          │                  │          │                  │
          │  Roles           │          │  ProductWorkflows│
          │  Users           │          │  PricingInventory│
          │  Categories      │          │  WorkflowAudits  │
          │  Products        │          │                  │
          └──────────────────┘          └──────────────────┘
```

---

### Request Flow — Every HTTP Request (MonolithAPI)

```
Client sends HTTP request
          │
          ▼
┌─────────────────────────────────────┐
│      Middleware Pipeline            │
│                                     │
│  1. UseHttpsRedirection             │  HTTP → redirect to HTTPS
│         │                           │
│         ▼                           │
│  2. ExceptionHandlingMiddleware     │  wraps everything in try-catch
│         │                           │
│         ▼                           │
│  3. UseAuthentication               │  reads Bearer token
│         │                           │  validates JWT signature
│         │                           │  populates HttpContext.User
│         ▼                           │
│  4. UseAuthorization                │  checks [Authorize] attributes
│         │                           │  checks role claims
│         ▼                           │
│  5. MapControllers                  │  routes to correct controller
└─────────────────────────────────────┘
          │
          ▼
     Controller
          │
          ▼
       Service          ← business logic lives here
          │
          ▼
     Repository         ← database queries live here
          │
          ▼
    DbContext (EF Core)
          │
          ▼
     ECommerceDB
```

---

### Flow 1 — User Registration

```
Client
  │  POST /api/auth/register
  │  { firstName, lastName, email, password, roleId }
  ▼
AuthController.Register()
  │
  ▼
FluentValidation runs automatically
  │  name required? ✓  email format? ✓  password min 6? ✓
  ▼
AuthService.RegisterAsync()
  │
  ├─► UserRepository.EmailExistsAsync(email)
  │         │
  │         ▼
  │     ECommerceDB → SELECT COUNT from Users WHERE Email = ?
  │         │
  │    If exists → return { success: false, "Email already exists" }
  │
  ├─► PasswordHasher.HashPassword(user, password)
  │         │
  │         ▼
  │     bcrypt hash generated — plain text never stored
  │
  ├─► UserRepository.AddAsync(user)
  ├─► UserRepository.SaveChangesAsync()
  │         │
  │         ▼
  │     ECommerceDB → INSERT INTO Users
  │
  └─► return { success: true, "Registration Successful" }
```

---

### Flow 2 — User Login

```
Client
  │  POST /api/auth/login
  │  { email, password }
  ▼
AuthController.Login()
  │
  ▼
AuthService.LoginAsync()
  │
  ├─► UserRepository.GetByEmailAsync(email)
  │         │
  │         ▼
  │     ECommerceDB → SELECT * FROM Users
  │                   INNER JOIN Roles ON Users.RoleId = Roles.Id
  │                   WHERE Email = ?
  │         │
  │    If null → return { success: false, "Invalid email or password" }
  │    If IsActive = false → return { success: false, "User account is inactive" }
  │
  ├─► PasswordHasher.VerifyPassword(storedHash, inputPassword)
  │         │
  │    If mismatch → return { success: false, "Invalid email or password" }
  │
  ├─► JwtService.GenerateToken(user)
  │         │
  │         ▼
  │     Creates JWT with claims:
  │       sub   = user.Id
  │       email = user.Email
  │       name  = "FirstName LastName"
  │       role  = "Admin" (or ProductManager, ContentExecutive)
  │     Signs with HMAC-SHA256 + SecretKey
  │     Sets expiry = Now + 60 minutes
  │
  └─► return { success: true, token: "eyJ...", expiration: "..." }
```

---

### Flow 3 — Create Product (triggers WorkflowService)

```
Client
  │  POST /api/products
  │  Authorization: Bearer <token>
  │  { name, sku, description, categoryId }
  ▼
JWT Middleware validates token → populates HttpContext.User
  │
  ▼
[Authorize(Roles = "Admin,ProductManager")] — role check passes
  │
  ▼
ProductController.Create()
  │
  ├─► GetCallerEmail()     → reads email from JWT claim
  ├─► GetBearerToken()     → extracts raw token string from header
  │
  ▼
ProductService.CreateAsync(dto, createdBy, bearerToken)
  │
  ├─► CategoryRepository.GetByIdAsync(categoryId)
  │         │
  │    If null → throw ArgumentException("Category not found.")
  │            → ExceptionHandlingMiddleware catches → 400 Bad Request
  │
  ├─► ProductRepository.GetBySkuAsync(sku)
  │         │
  │    If exists → throw InvalidOperationException("Duplicate SKU")
  │              → ExceptionHandlingMiddleware catches → 409 Conflict
  │
  ├─► ProductRepository.AddAsync(product)
  ├─► ProductRepository.SaveChangesAsync()
  │         │
  │         ▼
  │     ECommerceDB → INSERT INTO Products
  │
  ├─► WorkflowServiceClient.InitialiseWorkflowAsync(productId, email, token)
  │         │
  │         ▼
  │     HTTP POST → https://localhost:7145/api/workflow/products
  │     Authorization: Bearer <forwarded token>
  │     { productId: 3, createdBy: "alice@test.com" }
  │         │
  │         ▼
  │     WorkflowService validates token
  │     Creates ProductWorkflow row in WorkflowDB (Status = "Draft")
  │     Writes "WorkflowCreated" audit row
  │         │
  │    If WorkflowService unreachable → log warning, continue
  │    Product is saved regardless
  │
  └─► return 201 Created + ProductDto
```

---

### Flow 4 — Workflow Lifecycle (full product journey)

```
Product Created in MonolithAPI
          │
          ▼
  WorkflowDB: Status = "Draft"
          │
          │  ProductManager saves pricing
          ▼
  PUT /api/workflow/products/3/pricing
  { mrp: 9999, salePrice: 7999, currency: "INR" }
          │
          ▼
  Auto-advances: Draft → InEnrichment
  Audit: "PricingUpdated" written
          │
          │  ProductManager saves inventory
          ▼
  PUT /api/workflow/products/3/inventory
  { stockQuantity: 100 }
          │
          ▼
  Status stays: InEnrichment
  StockStatus = "InStock" (quantity > 10)
  Audit: "InventoryUpdated" written
          │
          │  ProductManager submits for review
          ▼
  POST /api/workflow/products/3/submit
          │
  Service checks readiness:
  ✓ Status = InEnrichment
  ✓ MRP > 0, SalePrice > 0
  ✓ StockQuantity > 0
          │
          ▼
  Status: InEnrichment → ReadyForReview
  Audit: "SubmittedForReview" written
          │
          │  Admin reviews and approves
          ▼
  PUT /api/workflow/products/3/status
  { newStatus: "Approved", remark: "Looks good" }
          │
          ▼
  Status: ReadyForReview → Approved
  Audit: "StatusChanged" written
          │
          │  Admin publishes
          ▼
  PUT /api/workflow/products/3/status
  { newStatus: "Published" }
          │
          ▼
  Status: Approved → Published
  Audit: "StatusChanged" written
          │
          │  OR if Admin rejects instead of approving
          ▼
  PUT /api/workflow/products/3/status
  { newStatus: "Rejected", remark: "Missing images" }
  (remark REQUIRED for rejection — validated by FluentValidation)
          │
          ▼
  Status: ReadyForReview → Rejected
  Audit: "StatusChanged" written
          │
          │  Product can be enriched again and resubmitted
          ▼
  Status: Rejected → (edit pricing/inventory) → InEnrichment → ...
```

---

### Flow 5 — Status Transition Rules

```
                    ┌─────────┐
                    │  Draft  │ ← created here automatically
                    └─────────┘
                         │
                         │ auto (first pricing/inventory save)
                         ▼
                  ┌──────────────┐
                  │ InEnrichment │ ← ProductManager edits here
                  └──────────────┘
                         │
                         │ ProductManager submits
                         │ (pricing ✓, stock > 0 ✓)
                         ▼
                 ┌────────────────┐
                 │ ReadyForReview │
                 └────────────────┘
                  │             │
           Admin  │             │ Admin
          approves│             │rejects
                  ▼             ▼
             ┌──────────┐  ┌──────────┐
             │ Approved │  │ Rejected │
             └──────────┘  └──────────┘
                  │              │
           Admin  │              │ Admin
         publishes│              │archives
                  ▼              ▼
            ┌───────────┐  ┌──────────┐
            │ Published │  │ Archived │
            └───────────┘  └──────────┘
                  │
                  │ Admin archives
                  ▼
             ┌──────────┐
             │ Archived │
             └──────────┘

Who can change what:
  Draft → InEnrichment      : AUTO (service layer)
  InEnrichment → Review     : ProductManager, Admin
  Review → Approved/Rejected: Admin ONLY
  Approved → Published      : Admin ONLY
  Any → Archived            : Admin ONLY
```

---

### Flow 6 — Admin Reporting

```
Client
  │  GET /api/reports/summary
  │  Authorization: Bearer <Admin token>
  ▼
[Authorize(Roles = "Admin")] — non-Admin gets 403 Forbidden
  │
  ▼
ReportingController.GetCatalogSummary()
  │
  ▼
ReportingService.GetCatalogSummaryAsync()
  │
  ├─► COUNT(*) FROM Products
  ├─► COUNT(*) FROM Products WHERE IsActive = 1
  ├─► COUNT(*) FROM Products WHERE Description IS NULL
  ├─► COUNT(*) FROM Products WHERE Brand IS NULL
  ├─► COUNT(*) FROM Categories
  ├─► COUNT(*) FROM Categories WHERE IsActive = 1
  ├─► SELECT Category.Name, COUNT(*) FROM Products GROUP BY Category.Name
  ├─► COUNT(*) FROM Users
  └─► SELECT Role.Name, COUNT(*) FROM Users GROUP BY Role.Name
          │
          ▼
  Assembled into CatalogSummaryDto
          │
          ▼
  return 200 OK + {
    totalProducts: 5,
    activeProducts: 4,
    inactiveProducts: 1,
    productsMissingBrand: 2,
    productsPerCategory: [ { "Electronics": 3 }, { "Clothing": 2 } ],
    usersByRole: [ { "Admin": 1 }, { "ProductManager": 2 } ]
  }
```

---

### Exception Flow — What Happens When Something Goes Wrong

```
Any controller or service throws an exception
          │
          ▼
Exception bubbles up through the call stack
          │
          ▼
ExceptionHandlingMiddleware.InvokeAsync catches it
          │
          ├─► ArgumentException
          │         │
          │         ▼
          │     StatusCode = 400 Bad Request
          │     { success: false, message: "Category not found." }
          │
          ├─► InvalidOperationException
          │         │
          │         ▼
          │     StatusCode = 409 Conflict
          │     { success: false, message: "SKU already exists." }
          │
          └─► Any other Exception
                    │
                    ▼
                StatusCode = 500 Internal Server Error
                { success: false, message: "..." }
```

---

### JWT Flow — How Authentication Works Across Both Services

```
Step 1: Login (MonolithAPI only)
─────────────────────────────────
Client → POST /api/auth/login
MonolithAPI validates credentials
JwtService signs token with SecretKey
Client receives JWT

Step 2: Call MonolithAPI endpoint
──────────────────────────────────
Client → GET /api/products
         Authorization: Bearer eyJhbGci...
MonolithAPI JWT middleware:
  - decodes token
  - verifies signature using SecretKey
  - checks expiry
  - reads role claim
  - populates HttpContext.User
[Authorize] attribute checks role → allow or 403

Step 3: Call WorkflowService endpoint
──────────────────────────────────────
Client → GET /api/workflow/products/1
         Authorization: Bearer eyJhbGci...  ← SAME token
WorkflowService JWT middleware:
  - decodes token
  - verifies signature using SAME SecretKey
  - reads role claim from token
  - populates HttpContext.User
[Authorize] attribute checks role → allow or 403

Key point: WorkflowService does NOT issue tokens.
It only validates. The same token works on both services
because both use the same SecretKey, Issuer, and Audience.
```

---

### Project File Structure

```
ECommerceSystem/
│
├── MonolithAPI/                   ← Main API
│   ├── Authentication/            JWT service, password hasher
│   ├── Controllers/               Auth, Category, Product, Reporting
│   ├── Data/                      ApplicationDbContext, SeedData
│   ├── Helpers/                   ApiResponse, PagedResponse, UserRoles
│   ├── Middleware/                ExceptionHandlingMiddleware
│   ├── Migrations/                EF Core migrations → ECommerceDB
│   ├── Models/Entities/Auth/      User, Role
│   ├── Models/Entities/Catalog/   Product, Category
│   ├── Models/DTOs/               Request/Response shapes
│   ├── Repositories/              Data access layer
│   ├── Services/                  Business logic layer
│   └── Program.cs                 App startup + DI registration
│
├── WorkflowService/               ← Workflow Microservice
│   ├── Authentication/            JwtSettings (validate only)
│   ├── Controllers/               WorkflowController
│   ├── Data/                      WorkflowDbContext
│   ├── Helpers/                   ApiResponse, UserRoles
│   ├── Middleware/                ExceptionHandlingMiddleware
│   ├── Migrations/                EF Core migrations → WorkflowDB
│   ├── Models/Entities/Workflow/  ProductWorkflow, PricingInventory, Audit
│   ├── Models/DTOs/               Request/Response shapes
│   ├── Repositories/              Data access layer
│   ├── Services/                  Business logic + status rules
│   └── Program.cs                 App startup + DI registration
│
├── MonolithAPI.Tests/             ← NUnit tests for MonolithAPI
│   ├── Auth/                      AuthServiceTests
│   └── Catalog/                   CategoryServiceTests, ProductServiceTests
│
└── WorkflowService.Tests/         ← NUnit tests for WorkflowService
    └── Workflow/                  ProductWorkflowServiceTests
```
