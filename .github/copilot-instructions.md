# Copilot Instructions for QcMetric.Training

## 🎯 Project Overview

This is a **production-ready .NET 8 microservice template** implementing:
- **CQRS pattern WITHOUT MediatR** (custom dispatchers)
- **Clean Architecture** (Domain → Application → Infrastructure → API)
- **EF Core for writes**, **Dapper for reads**
- **QcMetric Platform integration** (Redis, Blob Storage, Auth, Observability)
- **Multi-tenancy** with tenant isolation
- **API Versioning** (URL path-based: `/api/v1/products`)

---

## 🏗️ Architecture Layers

### **1. Domain Layer** (QcMetric.Training.Domain)
- **Pure business logic** - NO dependencies on infrastructure
- Base entities: `BaseEntity<TKey>`, `IAuditableEntity`, `ISoftDeletable`, `ITenantEntity`
- Domain entities: `Product`, `Category`
- Enums: `ProductStatus`

### **2. Shared Layer** (QcMetric.Training.Shared)
- **DTOs** for API requests/responses
- **Response wrappers** (`QcMetric.Training.Shared.Response`):
  - `DataResponse` - Base class with `IsSuccess`, `AffectedRecords`, `EndUserMessage`, `Links`, `ValidationErrors`
  - `ValueDataResponse<T>` - Single object responses (`Result: T?`)
  - `ListDataResponse<T>` - Non-paginated list responses (`Result: List<T>?`)
  - `PaginatedListResponse<T>` - Paginated list responses (`Result: List<T>?`, uses `AffectedRecords` for total count)
  - `ValidationItem` - Validation error with `Name` and `Description`
- **Common models**: `PaginationParameters`

### **3. Application Layer** (QcMetric.Training.Application)
- **CQRS implementation** (NO MediatR!)
- **Commands**: Write operations (Create, Update, Delete)
- **Queries**: Read operations (GetAll, GetById, Paginated)
- **Handlers**: One handler per command/query
- **Dispatchers**: `ICommandDispatcher`, `IQueryDispatcher`
- **Validators**: FluentValidation

### **4. Infrastructure Layer** (QcMetric.Training.Infrastructure)
- **DbContext**: EF Core with global query filters
- **Repositories**: EF for writes, Dapper for reads
- **Middleware**: `GlobalExceptionMiddleware`
- **Helpers**: `SqlFilterBuilder` for Dapper queries
- **Services**: BlobStorage, ServiceBus, etc.

### **5. API Layer** (QcMetric.Training.API)
- **Thin controllers** - delegate to dispatchers
- **Versioned endpoints**: `/api/v1/products`
- **Standard responses**: All wrapped in response objects
- **Authorization**: Policy-based (`[Authorize(Policy = "Product.View")]`)

---

## ✅ CRITICAL RULES (MUST FOLLOW)

### **1. CQRS Pattern (NO MediatR)**

✅ **DO THIS:**
```csharp
// Controller
[HttpGet("{id}")]
public async Task<ActionResult<ValueDataResponse<ProductDto>>> GetById(Guid id, ...)
{
    var query = new GetProductByIdQuery { Id = id };
    var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
    return Ok(ValueDataResponse<ProductDto>.Success(result));
}

// Handler
public class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery, ProductDto?>
{
    public async Task<ProductDto?> HandleAsync(GetProductByIdQuery query, ...)
    {
        return await _productRepository.GetByIdDtoAsync(query.Id, cancellationToken);
    }
}
```

❌ **DON'T DO THIS:**
```csharp
// NO business logic in controllers!
[HttpGet("{id}")]
public async Task<IActionResult> GetById(Guid id)
{
    var product = await _context.Products.FindAsync(id); // ❌ WRONG
    return Ok(product); // ❌ NOT WRAPPED
}
```

### **2. Repository Pattern (EF Core vs Dapper)**

✅ **COMMANDS (Write) - Use EF Core:**
```csharp
public async Task<Product> CreateAsync(Product product, CancellationToken cancellationToken)
{
    _context.Products.Add(product);
    await _context.SaveChangesAsync(cancellationToken);
    return product;
}
```

✅ **QUERIES (Read) - Use Dapper:**
```csharp
public async Task<List<ProductDto>> GetAllAsync(CancellationToken cancellationToken)
{
    var sql = @"
        SELECT p.Id, p.Name, p.Sku, c.Name as CategoryName
        FROM Products p
        LEFT JOIN Categories c ON p.CategoryId = c.Id
        WHERE p.TenantId = @TenantId AND p.IsDeleted = 0"; // CRITICAL: Manual filters!

    using var connection = new SqlConnection(_connectionString);
    return (await connection.QueryAsync<ProductDto>(sql, new { TenantId = tenantId })).ToList();
}
```

⚠️ **CRITICAL:** Dapper has **NO global query filters**! Always filter by `TenantId`, `IsDeleted`, `PlantLocationId` manually.

### **3. Response Wrappers (MANDATORY)**

All API responses MUST use the standardized response wrappers from `QcMetric.Training.Shared.Response`. These provide consistent structure for success/failure states, validation errors, and metadata.

#### **Response Classes Hierarchy**

```
DataResponse (Base)
├── IsSuccess: bool
├── AffectedRecords: int
├── EndUserMessage: string?
├── Links: List<object>
├── ValidationErrors: List<ValidationItem>
└── Exception: Exception? (JsonIgnore - internal use only)

ValueDataResponse<T> : DataResponse
└── Result: T?

ListDataResponse<T> : DataResponse
└── Result: List<T>?

PaginatedListResponse<T> : DataResponse
└── Result: List<T>?
```

#### **ValidationItem**
```csharp
public class ValidationItem
{
    public string Name { get; set; }        // Field name or error identifier
    public string Description { get; set; } // Error message/description
}
```

#### **Usage Patterns**

✅ **ValueDataResponse<T>** - Single object responses:
```csharp
// Success - single object
return Ok(ValueDataResponse<ProductDto>.Success(product, "Product retrieved successfully"));

// Success - created resource (returns ID)
return CreatedAtAction(nameof(GetById), new { id = productId },
    ValueDataResponse<Guid>.Success(productId, "Product created successfully"));

// Failure - not found
return NotFound(ValueDataResponse<ProductDto>.Failure("Product not found"));

// Failure - with validation errors
var validationErrors = new List<ValidationItem>
{
    new ValidationItem("Name", "Name is required"),
    new ValidationItem("Price", "Price must be greater than zero")
};
return BadRequest(ValueDataResponse<Guid>.Failure("Invalid product data", validationErrors));
```

✅ **ListDataResponse<T>** - Non-paginated list responses:
```csharp
// Success - list of items
return Ok(ListDataResponse<ProductDto>.Success(products, "Products retrieved successfully"));

// Success - empty list is valid
return Ok(ListDataResponse<ProductDto>.Success(new List<ProductDto>(), "No products found"));

// Failure
return BadRequest(ListDataResponse<ProductDto>.Failure("Failed to retrieve products"));
```

✅ **PaginatedListResponse<T>** - Paginated list responses:
```csharp
// Success - paginated results
return Ok(PaginatedListResponse<ProductDto>.Success(
    items: products,        // List<ProductDto>
    pageIndex: pageIndex,   // Current page (1-based)
    pageSize: pageSize,     // Items per page
    totalCount: totalCount, // Total records in database
    endUserMessage: "Products retrieved successfully"));

// Failure
return BadRequest(PaginatedListResponse<ProductDto>.Failure("Failed to retrieve paginated products"));
```

#### **Response Structure Examples**

**Successful ValueDataResponse:**
```json
{
    "result": { "id": "...", "name": "Product 1", ... },
    "isSuccess": true,
    "affectedRecords": 1,
    "endUserMessage": "Product retrieved successfully",
    "links": [],
    "validationErrors": []
}
```

**Successful ListDataResponse:**
```json
{
    "result": [{ "id": "...", "name": "Product 1" }, { "id": "...", "name": "Product 2" }],
    "isSuccess": true,
    "affectedRecords": 2,
    "endUserMessage": "Products retrieved successfully",
    "links": [],
    "validationErrors": []
}
```

**Successful PaginatedListResponse:**
```json
{
    "result": [{ "id": "...", "name": "Product 1" }, ...],
    "isSuccess": true,
    "affectedRecords": 150,
    "endUserMessage": "Products retrieved successfully",
    "links": [],
    "validationErrors": []
}
```

**Failed Response with Validation Errors:**
```json
{
    "result": null,
    "isSuccess": false,
    "affectedRecords": 0,
    "endUserMessage": "Invalid product data. Please check the request body.",
    "links": [],
    "validationErrors": [
        { "name": "Name", "description": "Name is required" },
        { "name": "Price", "description": "Price must be greater than zero" }
    ]
}
```

#### **Controller Validation Pattern**

```csharp
[HttpPost]
public async Task<ActionResult<ValueDataResponse<Guid>>> Create(
    [FromBody] CreateProductRequest request,
    CancellationToken cancellationToken)
{
    // Validate ModelState and return validation errors
    if (!ModelState.IsValid)
    {
        var validationErrors = new List<ValidationItem>();
        foreach (var kvp in ModelState)
        {
            if (kvp.Value?.Errors != null)
            {
                foreach (var error in kvp.Value.Errors)
                {
                    var errorMessage = string.IsNullOrEmpty(error.ErrorMessage) 
                        ? error.Exception?.Message ?? "Invalid value"
                        : error.ErrorMessage;
                    validationErrors.Add(new ValidationItem(kvp.Key, errorMessage));
                }
            }
        }

        return BadRequest(ValueDataResponse<Guid>.Failure(
            "Invalid product data. Please check the request body.",
            validationErrors));
    }

    // Process request...
    var productId = await _commandDispatcher.DispatchAsync(command, cancellationToken);

    return CreatedAtAction(
        nameof(GetById),
        new { id = productId },
        ValueDataResponse<Guid>.Success(productId, "Product created successfully"));
}
```

❌ **NEVER return raw objects:**
```csharp
return Ok(product);           // ❌ WRONG - not wrapped
return Ok(products);          // ❌ WRONG - not wrapped
return Ok(new { id = productId }); // ❌ WRONG - use ValueDataResponse<Guid>
```

❌ **NEVER create custom response classes:**
```csharp
public class MyCustomResponse { ... } // ❌ WRONG - use existing wrappers
```

### **4. Multi-Tenancy (ALWAYS Filter)**

✅ **EF Core - Global Filters (Automatic):**
```csharp
var products = await _context.Products
    .Include(p => p.Category)
    .ToListAsync(); // ✅ Automatically filtered by TenantId, IsDeleted
```

✅ **Dapper - Manual Filters (REQUIRED):**
```csharp
var whereClause = SqlFilterBuilder.BuildWhereClause(
    tableAlias: "p",
    includeSoftDeleteFilter: true,
    includeTenantFilter: true,
    includePlantLocationFilter: true,
    tenantId: _tenantContext.TenantId,
    PlantLocationId: _tenantContext.PlantLocationId
);

var sql = $"SELECT * FROM Products p WHERE {whereClause}";
```

### **5. Soft Delete (NEVER Hard Delete)**

✅ **DO THIS:**
```csharp
product.IsDeleted = true;
product.DeletedAt = DateTime.UtcNow;
product.DeletedBy = _tenantContext.UserId;
await _context.SaveChangesAsync();
```

❌ **DON'T DO THIS:**
```csharp
_context.Products.Remove(product); // ❌ NEVER hard delete!
```

### **6. API Versioning**

✅ **Controller Versioning:**
```csharp
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsController : ControllerBase
{
    // Endpoints will be: /api/v1/products
}
```

### **7. Authorization Policies**

✅ **Use Policy-Based Authorization:**
```csharp
[Authorize(Policy = AppAuthPolicies.ProductView)]
public async Task<IActionResult> GetAll() { ... }

[Authorize(Policy = AppAuthPolicies.ProductCreate)]
public async Task<IActionResult> Create([FromBody] CreateProductRequest request) { ... }
```

❌ **Don't use role-based authorization:**
```csharp
[Authorize(Roles = "Admin")] // ❌ WRONG - use policies
```

### **8. QcMetric Platform Integration**

✅ **Program.cs Configuration Order (CRITICAL):**
```csharp
builder.Services.AddQcMetricPlatform(builder.Configuration, platform =>
{
    platform
        .WithBusinessSharedTenantFactory<SharedMetadataDbContext>()  // ⭐ FIRST!
        .WithCaching(cache => cache.UseRedis())
        .WithResilience(...)
        .WithAuthentication(...)  // Needs IRolePolicyLookupService from BusinessShared
        .WithObservability()
        .WithHealthChecks();
});

builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();
```

⚠️ **Order matters!** `WithBusinessSharedTenantFactory` MUST be first, otherwise authentication fails.

---

## 🔧 Infrastructure Services

### **User Name Enrichment (IUserNameEnricher)**

**✅ ALWAYS use `IUserNameEnricher` for enriching DTOs with user information from TenantUsers table.**

**Purpose:**
- Resolves user IDs to user information (FullName, Email, PhoneNumber, UserName, ProfilePictureUrl, UserId)
- Prevents N+1 query problems with efficient batch loading
- Provides 1-hour in-memory caching for performance
- Works with ANY DTO type using reflection
- Centralized, reusable service across all repositories

**Three Enrichment Approaches:**

**1. Fluent API (Simple & Readable):**
```csharp
// Repository method example
public async Task<ProductDto> GetProductDtoByIdAsync(Guid id, CancellationToken cancellationToken = default)
{
    var dto = await _context.Products
        .Where(p => p.Id == id)
        .Select(p => new ProductDto { /* ... */ })
        .FirstOrDefaultAsync(cancellationToken);

    if (dto != null)
    {
        // Enrich with user names
        await _userNameEnricher.EnrichAsync(dto, cfg => cfg
            .User("CreatedBy", "CreatedByName")
            .User("UpdatedBy", "UpdatedByName"));
    }

    return dto;
}

// Collection example
public async Task<List<ProductDto>> SearchProductsAsync(CancellationToken cancellationToken = default)
{
    var dtos = await _context.Products
        .Select(p => new ProductDto { /* ... */ })
        .ToListAsync(cancellationToken);

    // Enrich collection (single database query for all users)
    await _userNameEnricher.EnrichAsync(dtos, cfg => cfg
        .User("CreatedBy", "CreatedByName")
        .User("UpdatedBy", "UpdatedByName"));

    return dtos;
}
```

**2. Dynamic Mapping (Single Property, Multiple Target Fields):**
```csharp
// Enrich single user property with multiple user fields
public async Task<List<OrderDto>> GetOrdersAsync(CancellationToken cancellationToken = default)
{
    var dtos = await _context.Orders
        .Select(o => new OrderDto 
        { 
            Id = o.Id,
            CreatedBy = o.CreatedBy,
            CreatedByName = string.Empty,  // Will be enriched
            CreatedByEmail = null,         // Will be enriched
            CreatedByPhone = null          // Will be enriched
        })
        .ToListAsync(cancellationToken);

    // Enrich CreatedBy → multiple target properties
    await _userNameEnricher.EnrichWithDynamicMappingAsync(
        dtos,
        "CreatedBy",  // Source user ID property
        new Dictionary<string, string>
        {
            { "CreatedByName", "FullName" },
            { "CreatedByEmail", "Email" },
            { "CreatedByPhone", "PhoneNumber" }
        });

    return dtos;
}
```

**3. Multiple Properties (Most Comprehensive):**
```csharp
// Multiple properties with different field combinations
public async Task<List<ProductDto>> GetProductsAsync(CancellationToken cancellationToken = default)
{
    var dtos = await _context.Products
        .Select(p => new ProductDto 
        { 
            Id = p.Id,
            Name = p.Name,
            CreatedBy = p.CreatedBy,
            CreatedByName = string.Empty,
            UpdatedBy = p.UpdatedBy,
            UpdatedByName = string.Empty
        })
        .ToListAsync(cancellationToken);

    // Enrich ALL user properties in single call
    await _userNameEnricher.EnrichMultiplePropertiesAsync(
        dtos,
        new[]
        {
            ("CreatedBy", new Dictionary<string, string>
            {
                { "CreatedByName", "FullName" }
            }),
            ("UpdatedBy", new Dictionary<string, string>
            {
                { "UpdatedByName", "FullName" }
            })
        },
        cancellationToken);

    return dtos;
}
```

**Supported User Fields:**

| User Field | Description | Example Value |
|------------|-------------|---------------|
| `UserId` | User's unique identifier (Guid) | `"a1b2c3d4-e5f6-7890-abcd-ef1234567890"` |
| `FullName` | Concatenated FirstName + LastName | `"John Doe"` |
| `Email` | User's email address | `"john.doe@example.com"` |
| `PhoneNumber` | User's phone number | `"+1234567890"` |
| `UserName` | User's username | `"johndoe"` |
| `ProfilePictureUrl` | User's profile picture URL | `"https://storage.azure.com/..."` |

**Key Features:**
- **Performance**: 1-hour in-memory cache (ConcurrentDictionary) - subsequent calls use cache
- **Batch Loading**: Single database query per enrichment call (collects ALL distinct user IDs first)
- **Thread-Safe**: Cache management with proper locking
- **N+1 Prevention**: Loads all users in one query using `HashSet<string>` for distinct IDs
- **Null Handling**: Returns empty string for FullName, null for other fields when user not found
- **Type Conversion**: Automatic string-to-Guid conversion for TenantUsers.Id queries
- **Generic**: Works with any DTO type via reflection
- **Single & Collection**: Handles both single objects and collections

**DI Registration:**
```csharp
// ServiceCollectionExtensions.cs (already registered)
services.AddScoped<IUserNameEnricher, UserNameEnricher>();
```

**When to Use Each Approach:**

| Approach | Use When | Example |
|----------|----------|---------|
| **Fluent API** | Simple name enrichment only (CreatedByName, UpdatedByName) | Product list, Order list, basic audit fields |
| **Dynamic Mapping** | Single user property needs multiple fields (name, email, phone) | User profile card, contact information display |
| **Multiple Properties** | Multiple user properties (CreatedBy, UpdatedBy, AssignedTo, etc.) | Complex DTOs with several user references |

**Anti-Patterns to AVOID:**

❌ **DO NOT** create custom user name resolution methods for each DTO:
```csharp
// ❌ WRONG - Don't create custom enrichment methods
private async Task<string> GetUserNameAsync(string userId)
{
    var user = await _dbContext.TenantUsers.FindAsync(Guid.Parse(userId));
    return user != null ? $"{user.FirstName} {user.LastName}" : userId;
}

// ❌ WRONG - N+1 query problem (one query per item)
foreach (var dto in dtos)
{
    dto.CreatedByName = await GetUserNameAsync(dto.CreatedBy);
    dto.UpdatedByName = await GetUserNameAsync(dto.UpdatedBy);
}
```

✅ **ALWAYS use UserNameEnricher:**
```csharp
// ✅ CORRECT - Use enricher service
var dtos = await GetDtosFromDatabase();
await _userNameEnricher.EnrichAsync(dtos, cfg => cfg
    .User("CreatedBy", "CreatedByName")
    .User("UpdatedBy", "UpdatedByName"));
```

---

### **9. Logging Best Practices**

✅ **Structured Logging:**
```csharp
_logger.LogInformation("Created product {ProductId} with SKU {Sku}", productId, sku);
```

❌ **String Interpolation:**
```csharp
_logger.LogInformation($"Created product {productId}"); // ❌ WRONG
```

### **10. Async/Await (ALWAYS)**

✅ **All I/O operations MUST be async:**
```csharp
public async Task<Product> CreateAsync(Product product, CancellationToken cancellationToken)
{
    await _context.SaveChangesAsync(cancellationToken);
    return product;
}
```

### **11. Database Table Naming Convention (MANDATORY)**

⚠️ **CRITICAL:** Each microservice uses a **unique table prefix** to avoid conflicts in shared databases.

**Template Default Prefix:** `tpl_` (defined in `ApplicationDbContext.cs`)

#### **When Creating a New Microservice from This Template:**

1. **Choose a unique prefix** for your service (2-4 characters + underscore):
   - `doc_` - Document Service
   - `qms_` - Quality Management Service
   - `trn_` - Training Service
   - `dev_` - Deviation Service
   - `capa_` - CAPA Service

2. **Update the prefix in `ApplicationDbContext.cs`:**
```csharp
// In OnModelCreating method, find this section:
if (!tableName.StartsWith("tpl_"))  // ← Change "tpl_" to your prefix
{
    entityType.SetTableName($"tpl_{tableName}");  // ← Change "tpl_" to your prefix
}
```

3. **Use the prefix in ALL Dapper SQL queries:**
```csharp
// ✅ CORRECT - with your service prefix
var sql = "SELECT * FROM tpl_Products WHERE TenantId = @TenantId";
var sql = "SELECT * FROM tpl_Orders o INNER JOIN tpl_OrderItems oi ON o.Id = oi.OrderId";

// ❌ WRONG - missing prefix (will cause runtime SQL errors!)
var sql = "SELECT * FROM Products WHERE TenantId = @TenantId";
```

#### **Why Table Prefixes Matter:**
- **Shared Database:** Multiple microservices share the same database
- **Avoid Conflicts:** Each service has its own tables (e.g., `comm_Users` vs `pat_Users`)
- **Easy Identification:** Quickly identify which service owns a table
- **Migration Safety:** Prevents accidental table name collisions

#### **EF Core vs Dapper:**
- **EF Core:** Prefix is applied automatically via `ApplicationDbContext.OnModelCreating()`
- **Dapper:** You MUST manually include the prefix in all raw SQL queries

---

## 📦 ITenantInfo, Blob Storage & Attachment Integration (CRITICAL)

**CRITICAL: Microservices should NEVER pass raw connection strings to BusinessShared or QcMetric.Platform services. Use the `ITenantInfo` abstraction pattern.**

### The ITenantInfo Pattern

**Core Principle:**
- Microservices create `ITenantInfo` using `ITenantInfoFactory`
- Pass `ITenantInfo` to BusinessShared/Platform services
- The framework/BusinessShared internally resolves the connection string from `ITenantInfo.TenantConnectionString`
- Microservices should NOT manually resolve or pass connection strings

### ITenantInfo Interface (BusinessShared)

```csharp
// Located in: BusinessShared/Interfaces/ITenantInfo.cs
public interface ITenantInfo
{
    string? TenantId { get; set; }           // Current tenant identifier
    string? DisplayName { get; set; }        // Display name for tenant
    string? UserId { get; set; }             // Current user identifier
    string? PlantLocationId { get; set; } // plant location for multi-location tenants
    string TenantConnectionString { get; set; } // ⚠️ Resolved by framework - NOT set by microservice
}
```

### ITenantInfoFactory Usage Pattern

**✅ CORRECT Pattern - Microservice creates ITenantInfo, passes to service:**

```csharp
public class FilesController : ControllerBase
{
    private readonly ITenantInfoFactory _tenantInfoFactory;
    private readonly IAttachmentService _attachmentService;
    private readonly ICloudStorage _cloudStorage;

    public FilesController(
        ITenantInfoFactory tenantInfoFactory,
        IAttachmentService attachmentService,
        ICloudStorage cloudStorage)
    {
        _tenantInfoFactory = tenantInfoFactory;
        _attachmentService = attachmentService;
        _cloudStorage = cloudStorage;
    }

    [HttpGet("{attachmentId}")]
    public async Task<ActionResult> GetAttachment(Guid attachmentId, CancellationToken cancellationToken)
    {
        // Step 1: Create ITenantInfo from current request context
        var tenantInfo = _tenantInfoFactory.Create();
        
        // Step 2: Pass tenantInfo to BusinessShared service - framework resolves connection internally
        var attachment = await _attachmentService.GetAttachmentAsync(tenantInfo, attachmentId, cancellationToken);
        
        if (attachment == null)
            return NotFound();
        
        return Ok(attachment);
    }

    [HttpPost("upload")]
    public async Task<ActionResult> UploadFile(IFormFile file, CancellationToken cancellationToken)
    {
        // Create tenant info from current request
        var tenantInfo = _tenantInfoFactory.Create();
        
        // Upload using ICloudStorage with attachment tracking
        var result = await _cloudStorage.UploadAndSaveAttachmentAsync(
            tenantInfo,  // Pass tenantInfo - NOT connection string
            file,
            path: null,  // Auto-generated path
            options: new StorageOptions { Category = "Documents" },
            cancellationToken);
        
        return Ok(result);
    }
}
```

**❌ WRONG Pattern - Never pass connection strings directly:**

```csharp
// ❌ WRONG - Don't extract and pass connection strings manually
var connectionString = _configuration.GetConnectionString("TenantConnection");
var attachment = await _attachmentService.GetAttachmentAsync(connectionString, attachmentId); // ❌ WRONG

// ❌ WRONG - Don't create DbContext with manual connection strings
using var context = new TenantDbContext(connectionString); // ❌ WRONG
```

### IAttachmentService (BusinessShared)

**Purpose:** Manages attachment metadata in tenant databases (CRUD operations for Attachments and AttachmentGroups tables).

**Key Methods:**
```csharp
Task<AttachmentResult?> GetAttachmentAsync(ITenantInfo tenantInfo, Guid attachmentId, CancellationToken ct);
Task<AttachmentGroupResult?> GetAttachmentGroupAsync(ITenantInfo tenantInfo, Guid groupId, CancellationToken ct);
Task<AttachmentResult> SaveAttachmentAsync(ITenantInfo tenantInfo, SaveAttachmentRequest request, CancellationToken ct);
Task<AttachmentGroupResult> SaveAttachmentGroupAsync(ITenantInfo tenantInfo, SaveAttachmentGroupRequest request, CancellationToken ct);
Task<bool> DeleteAttachmentAsync(ITenantInfo tenantInfo, Guid attachmentId, CancellationToken ct);
```

### ICloudStorage / AzureBlobStorage (QcMetric.Platform.Cloud)

**Purpose:** Cloud blob storage abstraction for file upload/download operations.

**Key Methods:**
```csharp
// Basic blob operations
Task<StorageResult> UploadAsync(Stream data, string path, StorageOptions? options, CancellationToken ct);
Task<Stream> DownloadAsync(string path, CancellationToken ct);
Task<bool> DeleteAsync(string path, CancellationToken ct);
Task<bool> ExistsAsync(string path, CancellationToken ct);

// Form file upload
Task<StorageResult> UploadFormFileAsync(IFormFile file, string? path, StorageOptions? options, CancellationToken ct);

// Signed URL generation
Task<string> GetSignedUrlAsync(string path, TimeSpan expiry, StoragePermission permission);

// Combined upload + attachment tracking (RECOMMENDED for file management)
Task<AttachmentGroupResult> UploadAndSaveAttachmentAsync(ITenantInfo tenantInfo, IFormFile file, string? path, StorageOptions? options, CancellationToken ct);
Task<AttachmentResult> UploadAndAddToGroupAsync(ITenantInfo tenantInfo, IFormFile file, Guid groupId, string? path, StorageOptions? options, CancellationToken ct);
Task<AttachmentGroupResult> UploadAttachmentGroupAsync(ITenantInfo tenantInfo, List<IFormFile> files, string groupName, string? pathPrefix, StorageOptions? options, CancellationToken ct);
```

### StorageOptions Configuration

```csharp
public class StorageOptions
{
    public string? Container { get; set; }        // Override default container
    public string? ContentType { get; set; }      // MIME type
    public string? TenantId { get; set; }         // Fallback if not in tenantInfo
    public string? PlantLocationId { get; set; }
    public string? Category { get; set; }         // File category for organization
    public string? Description { get; set; }      // File description
    public string? OriginalFileName { get; set; } // Original file name
    public string? EntityReference { get; set; }  // Related entity ID
    public string? PathPrefix { get; set; }       // Custom path prefix
    public bool? PublicAccess { get; set; }       // Make file publicly accessible
}
```

### IDocumentHistoryService (BusinessShared) - CRITICAL

**Purpose:** Centralized service for tracking document access history across all microservices. Stores all document access records in AuthService TenantDB (NOT in microservice databases).

**⚠️ IMPORTANT:** Document history is stored centrally in AuthService's `DocumentHistories` table, NOT in individual microservice databases. This allows cross-service audit trails and analytics.

**Key Methods:**
```csharp
// Log individual attachment access (file download, view, etc.)
Task<DocumentHistory?> LogAttachmentAccessAsync(ITenantInfo tenantInfo, Guid attachmentId, string accessType, 
    string? metadata = null, string? customCol1 = null, string? customCol2 = null, string? customCol3 = null, 
    CancellationToken ct = default);

// Log attachment group access (folder/collection level)
Task<DocumentHistory?> LogAttachmentGroupAccessAsync(ITenantInfo tenantInfo, Guid attachmentGroupId, string accessType, 
    string? metadata = null, string? customCol1 = null, string? customCol2 = null, string? customCol3 = null, 
    CancellationToken ct = default);

// Log failed access attempts (permission denied, file not found, etc.)
Task<DocumentHistory?> LogFailedAccessAsync(ITenantInfo tenantInfo, string resourceType, string resourceId, 
    string accessType, string reason, string? metadata = null, CancellationToken ct = default);

// Update duration for an existing history record (e.g., video watch time)
Task<bool> RecordDurationAsync(ITenantInfo tenantInfo, Guid historyId, TimeSpan duration, CancellationToken ct = default);

// Retrieve access history with pagination
Task<(List<DocumentHistory> Items, int TotalCount)> GetByAttachmentIdAsync(ITenantInfo tenantInfo, Guid attachmentId, 
    int pageIndex = 1, int pageSize = 20, CancellationToken ct = default);

// Get access statistics (total views, unique users, etc.)
Task<AttachmentStatistics?> GetAttachmentStatisticsAsync(ITenantInfo tenantInfo, Guid attachmentId, CancellationToken ct = default);
```

**Access Types:** (Standardized across all microservices)
- `"View"` - Document opened/viewed (read-only)
- `"Download"` - File downloaded to user's device
- `"Upload"` - New document uploaded
- `"Update"` - Document content/metadata modified
- `"Delete"` - Document deleted
- `"Restore"` - Document restored from soft-delete
- `"GetUrl"` - Generated signed URL for external access

**Custom Columns Usage:** (Service-specific context data)
- `CustomCol1` - Primary entity ID (e.g., ProductId, OrderId, InvoiceId)
- `CustomCol2` - Secondary entity ID (e.g., DocumentId, CategoryId)
- `CustomCol3` - Descriptive field (e.g., FileName, Title, Description)

**Metadata JSON Examples:**
```json
// Product document access
{
  "ProductId": "123e4567-e89b-12d3-a456-426614174000",
  "ProductName": "Premium Widget",
  "DocumentType": "Specification",
  "AccessedFrom": "ProductDetailsPage"
}

// Order attachment access
{
  "OrderId": 12345,
  "OrderNumber": "ORD-2025-001",
  "AttachmentType": "Invoice",
  "FileSize": 512000,
  "MimeType": "application/pdf"
}
```

**✅ CORRECT Usage Pattern:**

```csharp
public class FilesController : ControllerBase
{
    private readonly IDocumentHistoryService _documentHistoryService;
    private readonly ITenantInfoFactory _tenantInfoFactory;
    private readonly ITenantContextAccessor _tenantContextAccessor;

    [HttpGet("documents/{id}/download")]
    public async Task<IActionResult> DownloadDocument(Guid id, CancellationToken ct)
    {
        // 1. Get attachment
        var attachment = await _attachmentService.GetAttachmentAsync(_tenantInfoFactory.Create(), id, ct);
        if (attachment == null) return NotFound();

        // 2. Download file from blob storage
        var stream = await _cloudStorage.DownloadAsync(attachment.BlobPath, ct);

        // 3. Log the access (AFTER successful download)
        await LogAttachmentAccessAsync(id, attachment.FileName, attachment.FileSizeBytes, ct);

        return File(stream, attachment.ContentType, attachment.FileName);
    }

    // Helper method for logging (reusable across controller actions)
    private async Task LogAttachmentAccessAsync(Guid attachmentId, string fileName, long fileSize, CancellationToken ct)
    {
        try
        {
            var tenantInfo = _tenantInfoFactory.Create();
            var userId = _tenantContextAccessor.TenantContext?.UserId;

            // Build metadata JSON
            var metadata = JsonSerializer.Serialize(new
            {
                FileName = fileName,
                FileSize = fileSize,
                UserId = userId,
                AccessedAt = DateTime.UtcNow,
                UserAgent = HttpContext.Request.Headers["User-Agent"].ToString()
            });

            // Log to centralized DocumentHistories table
            await _documentHistoryService.LogAttachmentAccessAsync(
                tenantInfo,
                attachmentId,
                "Download",
                metadata,
                customCol1: userId?.ToString(), // UserId for filtering
                customCol2: fileName,           // Quick reference
                customCol3: fileSize.ToString(), // File size
                ct
            );
        }
        catch (Exception ex)
        {
            // Log error but don't fail the main operation
            _logger.LogWarning(ex, "Failed to log document access for attachment {AttachmentId}", attachmentId);
        }
    }
}
```

**❌ ANTI-PATTERNS to AVOID:**

```csharp
// ❌ WRONG - Passing connection string instead of ITenantInfo
var connStr = _config.GetConnectionString("Tenant");
await _documentHistoryService.LogAttachmentAccessAsync(connStr, attachmentId, "View"); // ❌

// ❌ WRONG - Not using try-catch (history logging should never break main flow)
await _documentHistoryService.LogAttachmentAccessAsync(tenantInfo, attachmentId, "Download"); // ❌ No error handling

// ❌ WRONG - Logging before operation succeeds
await _documentHistoryService.LogAttachmentAccessAsync(tenantInfo, attachmentId, "Download");
var stream = await _cloudStorage.DownloadAsync(path, ct); // ❌ What if this fails?

// ❌ WRONG - Not passing metadata/custom columns (loses valuable context)
await _documentHistoryService.LogAttachmentAccessAsync(tenantInfo, attachmentId, "View"); // ❌ No context
```

**Best Practices:**
1. **Always use ITenantInfo** - Never pass connection strings
2. **Log AFTER success** - Only log if the main operation succeeds
3. **Use try-catch** - History logging should never break main flow
4. **Add metadata** - Include relevant context (userId, fileName, etc.)
5. **Use custom columns** - Enable efficient filtering and reporting
6. **Structured metadata** - Use JSON for complex data
7. **Consistent access types** - Use standard values (View, Download, Upload, etc.)

### Anti-Patterns to AVOID

❌ **NEVER pass connection strings to BusinessShared/Platform services:**
```csharp
// ❌ WRONG
var connStr = _config.GetConnectionString("Tenant");
await _attachmentService.GetAttachmentAsync(connStr, attachmentId);  // ❌
```

❌ **NEVER manually create DbContext with connection strings:**
```csharp
// ❌ WRONG
using var ctx = new TenantDbContext(connectionString);  // ❌
```

❌ **NEVER bypass ITenantInfoFactory:**
```csharp
// ❌ WRONG - Manual ITenantInfo creation
var tenantInfo = new TenantInfo { TenantId = "123", TenantConnectionString = connStr };  // ❌
```

✅ **ALWAYS use ITenantInfoFactory.Create():**
```csharp
// ✅ CORRECT
var tenantInfo = _tenantInfoFactory.Create();  // Framework resolves connection string
await _attachmentService.GetAttachmentAsync(tenantInfo, attachmentId, ct);  // ✅
```

---

## 📦 ITenantConnectionResolver Pattern (MANDATORY for Repositories)

**CRITICAL: Repositories should NEVER use `IConfiguration` to get connection strings directly. Use `ITenantConnectionResolver` for dynamic tenant-based connection resolution.**

### The ITenantConnectionResolver Pattern

**Core Principle:**
- Repositories inject `ITenantConnectionResolver` instead of `IConfiguration`
- Connection strings are dynamically resolved based on `TenantContext.DisplayName`
- Database name follows the pattern: `t_{DisplayName}` (e.g., `t_acmepharma`, `t_qualityfirst`)
- Centralized logic ensures consistency, reusability, and maintainability

### ITenantConnectionResolver Interface

```csharp
// Located in: Application/Common/Interfaces/ITenantConnectionResolver.cs
public interface ITenantConnectionResolver
{
    /// <summary>
    /// Gets connection string for current tenant using t_{DisplayName} pattern.
    /// </summary>
    string GetTenantConnectionString();

    /// <summary>
    /// Gets connection string for a specific tenant by display name.
    /// </summary>
    string GetTenantConnectionString(string displayName);

    /// <summary>
    /// Creates and opens SQL connection for current tenant.
    /// </summary>
    Task<IDbConnection> CreateConnectionAsync();

    /// <summary>
    /// Creates and opens SQL connection for specific tenant.
    /// </summary>
    Task<IDbConnection> CreateConnectionAsync(string displayName);

    /// <summary>
    /// Gets GlobalConnection connection string.
    /// </summary>
    string GetGlobalConnectionString();

    /// <summary>
    /// Creates connection to GlobalConnection.
    /// </summary>
    Task<IDbConnection> CreateGlobalConnectionAsync();
}
```

### ✅ CORRECT Pattern - Use ITenantConnectionResolver in Repositories

```csharp
public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ITenantConnectionResolver _connectionResolver;  // ✅ Inject resolver
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<ProductRepository> _logger;

    public ProductRepository(
        ApplicationDbContext context,
        ITenantConnectionResolver connectionResolver,  // ✅ NOT IConfiguration
        ITenantContext tenantContext,
        ILogger<ProductRepository> logger)
    {
        _context = context;
        _connectionResolver = connectionResolver;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    // Dapper queries use the resolver
    public async Task<ProductDto?> GetByIdDtoAsync(Guid id, CancellationToken cancellationToken)
    {
        var sql = "SELECT * FROM tpl_Products WHERE Id = @Id AND IsDeleted = 0";
        
        // ✅ CORRECT - Use resolver to create connection
        using var connection = await _connectionResolver.CreateConnectionAsync();
        return await connection.QueryFirstOrDefaultAsync<ProductDto>(sql, new { Id = id });
    }
}
```

### ❌ WRONG Pattern - Never use IConfiguration directly

```csharp
public class ProductRepository : IProductRepository
{
    private readonly string _connectionString;  // ❌ WRONG - Static connection string

    public ProductRepository(IConfiguration configuration)  // ❌ WRONG
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");  // ❌ WRONG
    }

    public async Task<ProductDto?> GetByIdDtoAsync(Guid id, ...)
    {
        using var connection = new SqlConnection(_connectionString);  // ❌ WRONG - No tenant isolation
        // ...
    }
}
```

### TenantConnectionResolver Implementation

```csharp
// Located in: Infrastructure/Services/TenantConnectionResolver.cs
public class TenantConnectionResolver : ITenantConnectionResolver
{
    private readonly IConfiguration _configuration;
    private readonly ITenantContextAccessor _tenantContextAccessor;
    private readonly ILogger<TenantConnectionResolver> _logger;
    private readonly string _tenantConnectionTemplate;
    private readonly string _globalConnectionString;

    private const string TenantDatabasePrefix = "t_";

    public TenantConnectionResolver(
        IConfiguration configuration,
        ITenantContextAccessor tenantContextAccessor,
        ILogger<TenantConnectionResolver> logger)
    {
        _configuration = configuration;
        _tenantContextAccessor = tenantContextAccessor;
        _logger = logger;
        _tenantConnectionTemplate = _configuration.GetConnectionString("TenantConnection")
            ?? throw new InvalidOperationException("TenantConnection not configured");
        _globalConnectionString = _configuration.GetConnectionString("GlobalConnection")
            ?? throw new InvalidOperationException("GlobalConnection not configured");
    }

    public string GetTenantConnectionString()
    {
        var displayName = _tenantContextAccessor.TenantContext?.DisplayName
            ?? throw new InvalidOperationException("Tenant context not available");
        return GetTenantConnectionString(displayName);
    }

    public string GetTenantConnectionString(string displayName)
    {
        var tenantDbName = $"{TenantDatabasePrefix}{SanitizeDisplayName(displayName)}";
        var builder = new SqlConnectionStringBuilder(_tenantConnectionTemplate)
        {
            InitialCatalog = tenantDbName
        };
        return builder.ConnectionString;
    }

    public async Task<IDbConnection> CreateConnectionAsync()
    {
        var connection = new SqlConnection(GetTenantConnectionString());
        await connection.OpenAsync();
        return connection;
    }

    // ... other methods
}
```

### Registration in DI

```csharp
// In Infrastructure/Configuration/ServiceCollectionExtensions.cs
services.AddScoped<ITenantConnectionResolver, TenantConnectionResolver>();
```

### Why ITenantConnectionResolver?

| Aspect | Old Pattern (IConfiguration) | New Pattern (ITenantConnectionResolver) |
|--------|------------------------------|------------------------------------------|
| **Tenant Isolation** | ❌ Static connection, no isolation | ✅ Dynamic per-tenant database |
| **Database Naming** | ❌ Single database | ✅ `t_{DisplayName}` pattern |
| **Reusability** | ❌ Duplicated in every repository | ✅ Centralized logic |
| **Maintainability** | ❌ Hard to change | ✅ Single point of change |
| **Testability** | ❌ Hard to mock | ✅ Easy to mock interface |

---

## 📋 Adding New Features (Step-by-Step)

### **Example: Add "Order" Feature**

1. **Domain Entity** (`Order.cs` in Domain/Entities):
```csharp
public class Order : BaseEntity<Guid>
{
    public string OrderNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    // ... other properties
}
```

2. **DTOs** (`OrderDto.cs`, `CreateOrderRequest.cs` in Shared/DTOs):
```csharp
public class OrderDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; }
    // ...
}
```

3. **Commands** (`CreateOrderCommand.cs` in Application/Features/Orders/Commands):
```csharp
public class CreateOrderCommand : ICommand<Guid>
{
    public string OrderNumber { get; set; }
    // ICommand properties (CommandId, Timestamp, etc.)
}
```

4. **Queries** (`GetOrderByIdQuery.cs` in Application/Features/Orders/Queries):
```csharp
public class GetOrderByIdQuery : IQuery<OrderDto?>
{
    public Guid Id { get; set; }
    // IQuery properties
}
```

5. **Handlers** (in Application/Features/Orders/Handlers):
```csharp
public class CreateOrderCommandHandler : ICommandHandler<CreateOrderCommand, Guid>
{
    public async Task<Guid> HandleAsync(CreateOrderCommand command, ...)
    {
        var order = new Order { OrderNumber = command.OrderNumber };
        return await _orderRepository.CreateAsync(order, cancellationToken);
    }
}
```

6. **Repository Interface** (`IOrderRepository.cs` in Application/Common/Interfaces):
```csharp
public interface IOrderRepository
{
    Task<Order> CreateAsync(Order order, CancellationToken cancellationToken);
    Task<OrderDto?> GetByIdDtoAsync(Guid id, CancellationToken cancellationToken);
}
```

7. **Repository Implementation** (`OrderRepository.cs` in Infrastructure/Repositories):
```csharp
public class OrderRepository : IOrderRepository
{
    // EF Core for writes, Dapper for reads
}
```

8. **Controller** (`OrdersController.cs` in API/Controllers/V1):
```csharp
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class OrdersController : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = AppAuthPolicies.OrderCreate)]
    public async Task<ActionResult<ValueDataResponse<Guid>>> Create(...)
    {
        var command = new CreateOrderCommand { ... };
        var orderId = await _commandDispatcher.DispatchAsync(command, ...);
        return CreatedAtAction(...);
    }
}
```

9. **Register Services** (in Application/Configuration/ServiceCollectionExtensions.cs):
```csharp
services.AddScoped<ICommandHandler<CreateOrderCommand, Guid>, CreateOrderCommandHandler>();
services.AddScoped<IQueryHandler<GetOrderByIdQuery, OrderDto?>, GetOrderByIdQueryHandler>();
```

10. **Register Repository** (in Infrastructure/Configuration/ServiceCollectionExtensions.cs):
```csharp
services.AddScoped<IOrderRepository, OrderRepository>();
```

---

## 🚫 Anti-Patterns to AVOID

❌ **DON'T:**
- Return entities directly from controllers (`return Ok(entity);`)
- Use EF Core for GET operations (use Dapper for performance)
- Hard delete records (`_context.Remove(entity);`)
- Bypass global filters in EF Core (they're automatic)
- Forget to manually filter in Dapper (NO automatic filters!)
- Put business logic in controllers
- Use `[Authorize(Roles = "Admin")]` (use policies)
- Skip response wrappers
- Use string interpolation in logging
- Block on async calls (`.Result`, `.Wait()`)

---

## 📚 Quick Reference

### **Common Commands:**

```powershell
# Build solution
dotnet build

# Run API
cd QcMetric.Training.API
dotnet run

# Create migration
cd QcMetric.Training.Infrastructure
dotnet ef migrations add MigrationName --startup-project ../QcMetric.Training.API

# Apply migration
dotnet ef database update --startup-project ../QcMetric.Training.API

# Run tests
dotnet test
```

### **Swagger UI:**
- Development: `https://localhost:7001` (redirects to Swagger)
- Explicit: `https://localhost:7001/swagger`

---

## 🎓 This Template is Your Blueprint

Use this template as the **foundation for all new microservices**. It implements enterprise best practices with:
- ✅ CQRS without complexity of MediatR
- ✅ EF Core for writes (change tracking), Dapper for reads (performance)
- ✅ Complete multi-tenancy with tenant isolation
- ✅ Policy-based authorization
- ✅ QcMetric Platform integration
- ✅ Production-ready logging, monitoring, health checks
- ✅ Clean Architecture with clear separation of concerns

**Follow these patterns religiously for maintainability, scalability, and consistency!**
