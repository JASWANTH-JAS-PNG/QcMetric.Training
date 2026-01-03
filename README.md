# QcMetric.Training - Enterprise Microservice Template

## 🎯 Overview

This is a **production-ready .NET 8 microservice template** designed for enterprise multi-tenant applications. It implements **CQRS pattern without MediatR**, uses **QcMetric Platform** for infrastructure services, and follows **best practices** for scalability, maintainability, and performance.

## 🏗️ Architecture

### **Layered Architecture (Clean Architecture)**

```
QcMetric.Training/
├── QcMetric.Training.API/          # API Layer (Controllers, Program.cs, Middleware)
├── QcMetric.Training.Application/  # Application Layer (CQRS, Handlers, Validators)
├── QcMetric.Training.Domain/       # Domain Layer (Entities, Enums, Business Logic)
├── QcMetric.Training.Infrastructure/ # Infrastructure Layer (DbContext, Repositories, Services)
└── QcMetric.Training.Shared/       # Shared Layer (DTOs, Response Wrappers, Common Models)
```

### **Key Design Patterns**

1. **CQRS without MediatR** - Custom dispatchers for commands and queries
2. **Repository Pattern** - EF Core for writes, Dapper for reads
3. **Unit of Work** - Transaction management
4. **Dependency Injection** - Service collection extensions
5. **Global Query Filters** - Multi-tenancy and soft delete
6. **API Versioning** - URL path-based versioning (v1, v2)

---

## 🚀 Features

### ✅ **CQRS Implementation (No MediatR)**
- **Commands**: Use EF Core for write operations (Create, Update, Delete)
- **Queries**: Use Dapper for read operations (Get, List, Paginated)
- **Custom Dispatchers**: `ICommandDispatcher`, `IQueryDispatcher`
- **Handlers**: Separate handlers for each command/query

### ✅ **QcMetric Platform Integration**
- **Redis Caching**: `IDistributedCache` from platform
- **Azure Blob Storage**: `IBlobStorageService` for file uploads
- **Authentication/Authorization**: JWT with dynamic policy loading from GlobalDB
- **Resilience**: Polly retry, circuit breaker, timeout policies
- **Observability**: Serilog, Application Insights, OpenTelemetry
- **Health Checks**: Database, Redis, external services

### ✅ **Multi-Tenancy**
- **Tenant Isolation**: Global query filters on `TenantId`
- **plant location Filtering**: Sub-tenant isolation via `PlantLocationId`
- **Tenant Context**: Automatic tenant resolution from JWT claims

### ✅ **API Versioning**
- **URL Path Versioning**: `/api/v1/products`, `/api/v2/products`
- **Swagger per Version**: Separate documentation for each version
- **Backward Compatibility**: Maintain v1 while introducing v2

### ✅ **Database Strategy**
- **SQL Server**: Primary database
- **EF Core**: Write operations (INSERT, UPDATE, DELETE)
- **Dapper**: Read operations (SELECT) - 2-3x faster
- **Migrations**: Automatic on startup (configurable)
- **Global Query Filters**: Soft delete, multi-tenancy

### ✅ **Soft Delete**
- All entities implement `ISoftDeletable`
- `IsDeleted`, `DeletedAt`, `DeletedBy` fields
- Automatic filtering via global query filters

### ✅ **Audit Trail**
- All entities implement `IAuditableEntity`
- `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy` fields
- Automatic population via `SaveChangesAsync` override

### ✅ **Validation**
- **FluentValidation**: Request validation
- **Command Validators**: Validate before execution
- **Response Validation Errors**: Return structured validation errors

### ✅ **Logging & Monitoring**
- **Serilog**: Structured logging
- **Application Insights**: Telemetry, performance monitoring
- **Request/Response Logging**: Audit all API calls
- **Correlation IDs**: Distributed tracing

### ✅ **Service Bus Integration**
- **Azure Service Bus**: Message publishing/subscribing
- **Background Workers**: Process messages in background
- **Dead Letter Queue**: Handle failed messages

---

## ⚙️ Configuration Guide

### **Required Configuration Settings**

All configuration settings are defined in `appsettings.json`, `appsettings.Development.json`, `appsettings.QA.json`, and `appsettings.Production.json`. Below are all available configurations with dummy/example values.

#### **1. Application Insights**
```json
{
  "ApplicationInsights": {
    "ConnectionString": "InstrumentationKey=your-instrumentation-key;IngestionEndpoint=https://your-region.in.applicationinsights.azure.com/;LiveEndpoint=https://your-region.livediagnostics.monitor.azure.com/;ApplicationId=your-app-id"
  }
}
```

#### **2. Connection Strings**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-server;Database=your-database;User Id=your-user;Password=your-password;TrustServerCertificate=True;",
    "TenantConnection": "Server=your-server;Database=your-tenant-db;User Id=your-user;Password=your-password;TrustServerCertificate=True;",
    "PlatformConnection": "Server=your-server;Database=QcMetricPlatform;User Id=your-user;Password=your-password;TrustServerCertificate=True;",
    "GlobalConnection": "Server=your-server;Database=your-global-db;User Id=your-user;Password=your-password;TrustServerCertificate=True;",
    "Redis": "your-redis-host:6380,password=your-redis-password,ssl=True,abortConnect=False"
  }
}
```

#### **3. JWT Authentication**
```json
{
  "Jwt": {
    "Authority": "https://your-auth-service.com",
    "Issuer": "https://your-auth-service.com",
    "Audience": "Business.MultiTenant.Api",
    "MetadataAddress": "https://your-auth-service.com/.well-known/jwks",
    "RequireHttpsMetadata": true,
    "ValidateIssuer": true,
    "ValidateAudience": true,
    "ValidateLifetime": true,
    "ValidateIssuerSigningKey": true,
    "ClockSkew": "00:05:00",
    "SecretKey": "your-base64-encoded-secret-key",
    "BaseUrl": "https://your-auth-service.com",
    "AccessTokenLifetimeMinutes": 60,
    "RefreshTokenLifetimeDays": 30,
    "UseManualKey": false
  }
}
```

#### **4. Security Settings**
```json
{
  "Security": {
    "ValidateIpBinding": false,
    "ValidateOrigin": false,
    "ValidateDeviceBinding": false,
    "RequireSecureTokens": true,
    "MaxTokenAge": "01:00:00",
    "EnableTokenSecurity": true,
    "ValidateSecurityHeaders": true,
    "RequireHttps": true,
    "StrictCorsValidation": true,
    "RequireSecurityHeaders": true,
    "AllowedOrigins": [
      "http://localhost:3000",
      "https://your-app.com",
      "https://app.your-domain.com"
    ],
    "ContentSecurityPolicy": {
      "DefaultSrc": ["'self'"],
      "ScriptSrc": ["'self'", "'unsafe-inline'", "https://cdnjs.cloudflare.com"],
      "StyleSrc": ["'self'", "'unsafe-inline'", "https://fonts.googleapis.com"],
      "FontSrc": ["'self'", "https://fonts.gstatic.com"],
      "ImgSrc": ["'self'", "data:", "https:"],
      "ConnectSrc": ["'self'", "wss:"],
      "FrameAncestors": ["'none'"],
      "BaseUri": ["'self'"],
      "FormAction": ["'self'"]
    },
    "StrictTransportSecurity": {
      "MaxAge": 31536000,
      "IncludeSubDomains": true,
      "Preload": true
    }
  }
}
```

#### **5. Multi-Tenant Configuration**
```json
{
  "TenantConnection": {
    "ResolverFactory": {
      "PrimaryResolverType": "environmentaware",
      "FallbackResolverType": "databaseproxy",
      "EnableFailover": true,
      "FailoverTimeoutSeconds": 5,
      "MaxRetryAttempts": 3,
      "RetryDelay": "00:00:01"
    },
    "EnableRetryOnFailure": true,
    "MaxRetryCount": 5,
    "MaxRetryDelay": "00:00:30",
    "CommandTimeout": 120,
    "UseTenantSpecificDatabases": false,
    "DatabaseNamePattern": "qcmetric_tenant_{tenantId}",
    "TemplateDatabaseName": "dev_qcm_tenant_template",
    "EnableFailover": true,
    "FallbackResolverType": "databaseproxy",
    "FailoverTimeoutSeconds": 5,
    "CacheExpiryMinutes": 30,
    "MaxConcurrentConnections": 100,
    "PreloadConnections": true,
    "ConnectionPooling": {
      "MaxPoolSize": 200,
      "MinPoolSize": 20,
      "ConnectionLifetimeMinutes": 30,
      "ConnectionTimeoutSeconds": 30,
      "CommandTimeoutSeconds": 300
    },
    "Security": {
      "EnableConnectionStringValidation": true,
      "MaxConnectionStringLength": 2048,
      "EncryptCachedConnections": true,
      "EnableTenantIdValidation": true,
      "EnableCacheKeyValidation": true,
      "LogSecurityViolations": true,
      "MaxCacheEntries": 1000,
      "SecurityAuditingEnabled": true
    }
  }
}
```

#### **6. Auth Service Configuration**
```json
{
  "ServiceEndpoints": {
    "Auth": "https://your-auth-service.com"
  },
  "AuthServer": {
    "BaseUrl": "https://your-auth-service.com",
    "TenantEndpoint": "/api/tenants/{tenantId}/connection",
    "TenantValidationEndpoint": "/api/tenants/{tenantId}/validate",
    "TimeoutSeconds": 30
  },
  "AuthService": {
    "BaseUrl": "https://your-auth-service.com",
    "ApiKey": "your-auth-service-api-key",
    "ServiceName": "MsTemplateService"
  }
}
```

#### **7. Azure Blob Storage**
```json
{
  "BlobStorage": {
    "ConnectionString": "DefaultEndpointsProtocol=https;AccountName=your-storage-account;AccountKey=your-account-key;EndpointSuffix=core.windows.net",
    "AccessKey": "your-account-key",
    "AccountName": "your-storage-account",
    "DefaultContainer": "uploads",
    "MaxFileSizeBytes": 10485760,
    "AllowedExtensions": [".jpg", ".jpeg", ".png", ".pdf", ".doc", ".docx"],
    "AllowedMimeTypes": ["image/jpeg", "image/png", "application/pdf"],
    "GenerateUniqueFileNames": true,
    "SasTokenExpiryHours": 1,
    "EnablePublicAccess": false
  }
}
```

#### **8. Rate Limiting**
```json
{
  "RateLimiting": {
    "DefaultRule": {
      "Limit": 100,
      "WindowSizeMinutes": 1
    },
    "EndpointRules": [
      {
        "Key": "auth",
        "PathPattern": "/api/v*/auth",
        "HttpMethods": ["POST"],
        "Limit": 5,
        "WindowSizeMinutes": 15
      },
      {
        "Key": "registration",
        "PathPattern": "/api/v*/register",
        "HttpMethods": ["POST"],
        "Limit": 3,
        "WindowSizeMinutes": 60
      }
    ],
    "ExcludedPaths": ["/health", "/metrics", "/.well-known/", "/swagger"]
  }
}
```

#### **9. CORS Configuration**
```json
{
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:3000",
      "https://your-app.com",
      "https://app.your-domain.com"
    ]
  }
}
```

#### **10. Encryption**
```json
{
  "Encryption": {
    "Key": "your-base64-encoded-encryption-key"
  }
}
```

#### **11. Service Authentication (Inter-Service)**
```json
{
  "ServiceAuthentication": {
    "ApiKeys": {
      "OrderService": "ord_sk_dev_your-api-key",
      "QualityService": "qlt_sk_dev_your-api-key",
      "MsTemplateService": "mst_sk_prod_your-api-key"
    },
    "RequiredScopes": {
      "OrderService": ["orders.read", "orders.write"],
      "MsTemplateService": ["service.access", "api.read", "api.write"]
    }
  }
}
```

#### **12. External Services**
```json
{
  "ExternalServices": {
    "ProductsService": {
      "BaseUrl": "http://localhost:5001",
      "HealthEndpoint": "/health",
      "ApiVersion": "v1"
    }
  }
}
```

#### **13. Notification Services**
```json
{
  "Notification": {
    "EmailEnabled": true,
    "SmsEnabled": true,
    "PushEnabled": true,
    "Email": {
      "Provider": "SendGrid",
      "SendGridApiKey": "SG.your-sendgrid-api-key",
      "FromEmail": "noreply@your-domain.com"
    },
    "Templates": {
      "EmailConfirmation": "d-your-template-id",
      "PasswordReset": "d-your-template-id",
      "MfaCode": "d-your-template-id"
    }
  },
  "Sms": {
    "Provider": "Twilio",
    "TwilioAccountSid": "your-twilio-account-sid",
    "TwilioAuthToken": "your-twilio-auth-token",
    "FromNumber": "+1234567890"
  },
  "Push": {
    "FirebaseServerKey": "your-firebase-server-key",
    "ApnsCertificate": "path-to-apns-certificate.p12",
    "UseSandbox": false
  }
}
```

#### **14. Feature Flags**
```json
{
  "Features": {
    "EnableAdvancedSecurity": true,
    "EnableAuditLogging": true,
    "EnableRateLimiting": true,
    "EnableCorrelationId": true,
    "EnableMfaEnforcement": false,
    "EnableApiVersioning": true,
    "EnableSecurityHeaders": true,
    "EnableCsrfProtection": true
  }
}
```

#### **15. Token Management**
```json
{
  "RefreshToken": {
    "LifetimeDays": 30,
    "RetentionDays": 90,
    "MaxTokensPerUser": 5,
    "AccessTokenLifetimeMinutes": 15
  },
  "TokenRevocation": {
    "ServiceBusConnectionString": "Endpoint=sb://your-servicebus.servicebus.windows.net/;SharedAccessKeyName=your-key-name;SharedAccessKey=your-key",
    "TopicName": "tokens.revoked",
    "SubscriptionName": "mstemplate-service",
    "Enabled": false
  }
}
```

#### **16. Multi-Factor Authentication (MFA)**
```json
{
  "MFA": {
    "MaxFailedAttempts": 5,
    "LockoutDurationMinutes": 15,
    "TimeWindowSize": 1,
    "RecoveryCodesCount": 8,
    "DefaultRequireMfa": false
  }
}
```

#### **17. Azure Key Vault**
```json
{
  "AzureKeyVault": {
    "VaultUri": "https://your-keyvault.vault.azure.net/",
    "TenantConnectionSecretPrefix": "tenant-",
    "TenantConnectionSecretSuffix": "-db-connection",
    "UseSharedTokenCache": true,
    "RetryPolicy": {
      "MaxRetries": 3,
      "DelaySeconds": 1,
      "MaxDelaySeconds": 16
    }
  }
}
```

#### **18. Migration Settings**
```json
{
  "Migration": {
    "EnableAutoMigration": false,
    "EnableSeeding": false,
    "SyncGlobalDbSeed": false,
    "FailOnError": false
  }
}
```

#### **19. Serilog Configuration**
```json
{
  "Serilog": {
    "Using": ["Serilog.Sinks.Console", "Serilog.Sinks.File", "Serilog.Sinks.ApplicationInsights"],
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "Microsoft.EntityFrameworkCore": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "Console",
        "Args": {
          "restrictedToMinimumLevel": "Debug",
          "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
        }
      },
      {
        "Name": "File",
        "Args": {
          "path": "logs/mstemplate-.log",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 30
        }
      },
      {
        "Name": "ApplicationInsights",
        "Args": {
          "connectionString": "your-app-insights-connection-string",
          "restrictedToMinimumLevel": "Information"
        }
      }
    ],
    "Enrich": ["FromLogContext", "WithMachineName", "WithThreadId"],
    "Properties": {
      "Application": "QcMetric.Training.API",
      "Environment": "Development"
    }
  }
}
```

#### **20. Security Headers**
```json
{
  "SecurityHeaders": {
    "UseHSTS": true,
    "HSTSMaxAge": 31536000,
    "HSTSIncludeSubDomains": true,
    "HSTSPreload": true,
    "UseCOOP": true,
    "UseCORP": true,
    "CSPUpgradeInsecureRequests": true,
    "CSPBlockAllMixedContent": true,
    "CSPScriptSources": ["https://cdnjs.cloudflare.com", "https://unpkg.com"],
    "CSPStyleSources": ["https://fonts.googleapis.com", "https://cdnjs.cloudflare.com"],
    "CSPFontSources": ["https://fonts.gstatic.com"],
    "CSPConnectSources": ["wss:", "https:"],
    "CSPImageSources": ["https:"]
  }
}
```

#### **21. Security Monitoring**
```json
{
  "SecurityMonitoring": {
    "HighFailureThreshold": 5,
    "CriticalFailureThreshold": 10,
    "SuspiciousActivityThreshold": 20,
    "AnomalyDetectionThreshold": 50,
    "DefaultLockDuration": "00:30:00",
    "DefaultIpBlockDuration": "01:00:00"
  }
}
```

### **Environment-Specific Configuration**

- **Development** (`appsettings.Development.json`): Local database, relaxed security, verbose logging
- **QA** (`appsettings.QA.json`): QA environment with moderate security, enhanced logging
- **Production** (`appsettings.Production.json`): Production-ready with maximum security, environment variables for secrets

### **Using Environment Variables in Production**

For sensitive data, use environment variables in `appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=${DB_SERVER};Database=${DB_NAME};User Id=${DB_USER};Password=${DB_PASSWORD};"
  },
  "Jwt": {
    "SecretKey": "${JWT_SECRET_KEY}"
  },
  "Encryption": {
    "Key": "${ENCRYPTION_KEY}"
  }
}
```

Set environment variables in Azure App Service, Docker, or your deployment platform.

---

## 📁 Project Structure

### **1. Domain Layer** (`QcMetric.Training.Domain`)

**Entities:**
- `Product`: Example entity with all audit/soft delete/tenant fields
- `Category`: Hierarchical category support
- `BaseEntity<TKey>`: Base class with all common fields

**Interfaces:**
- `IAuditableEntity`: Audit trail fields
- `ISoftDeletable`: Soft delete fields
- `ITenantEntity`: Multi-tenancy fields

**Enums:**
- `ProductStatus`: Active, Inactive, Discontinued, OutOfStock

---

### **2. Shared Layer** (`QcMetric.Training.Shared`)

**Response Wrappers:**
- `ValueDataResponse<T>`: Single object responses
- `ListDataResponse<T>`: Non-paginated list responses
- `PaginatedListResponse<T>`: Paginated list responses

**DTOs:**
- `ProductDto`: Product data transfer object
- `CategoryDto`: Category data transfer object
- `CreateProductRequest`: Create product request
- `UpdateProductRequest`: Update product request

**Common:**
- `PaginationParameters`: Pagination, search, sorting

---

### **3. Application Layer** (`QcMetric.Training.Application`)

**CQRS Pattern (NO MediatR):**

```
Application/
├── Common/
│   ├── Dispatchers/
│   │   ├── CommandDispatcher.cs       # Routes commands to handlers
│   │   └── QueryDispatcher.cs         # Routes queries to handlers
│   └── Interfaces/
│       └── IProductRepository.cs      # Repository interface
├── Features/
│   └── Products/
│       ├── Commands/
│       │   ├── CreateProductCommand.cs
│       │   ├── UpdateProductCommand.cs
│       │   └── DeleteProductCommand.cs
│       ├── Queries/
│       │   ├── GetAllProductsQuery.cs
│       │   ├── GetProductByIdQuery.cs
│       │   └── GetProductsPaginatedQuery.cs
│       ├── Handlers/
│       │   ├── CreateProductCommandHandler.cs
│       │   ├── UpdateProductCommandHandler.cs
│       │   ├── DeleteProductCommandHandler.cs
│       │   ├── GetAllProductsQueryHandler.cs
│       │   ├── GetProductByIdQueryHandler.cs
│       │   └── GetProductsPaginatedQueryHandler.cs
│       └── Validators/
│           ├── CreateProductCommandValidator.cs
│           └── UpdateProductCommandValidator.cs
└── Configuration/
    └── ServiceCollectionExtensions.cs  # DI registration
```

**How It Works:**

1. **Controller** receives request → Creates Command/Query
2. **Dispatcher** routes to appropriate Handler
3. **Handler** executes business logic → Calls Repository
4. **Repository** performs database operation (EF/Dapper)
5. **Response** wrapped in standard format → Returned to client

---

### **4. Infrastructure Layer** (`QcMetric.Training.Infrastructure`)

**Database:**
- `ApplicationDbContext`: EF Core DbContext with global filters
- `ProductConfiguration`, `CategoryConfiguration`: Entity configurations

**Repositories:**
- `ProductRepository`: 
  - **Commands** (EF Core): `CreateAsync`, `UpdateAsync`, `DeleteAsync`
  - **Queries** (Dapper): `GetAllAsync`, `GetByIdDtoAsync`, `GetPaginatedAsync`

**Helpers:**
- `SqlFilterBuilder`: Build WHERE clauses for Dapper (no global filters!)
- `UniversalMetadataEnricher`: Enrich DTOs with metadata (cached lookups)

**Middleware:**
- `GlobalExceptionMiddleware`: Catch all exceptions → Return `ValueDataResponse`
- `TenantContextMiddleware`: Resolve tenant from JWT

**Services:**
- `BlobStorageService`: Azure Blob Storage (via QcMetric Platform)
- `ServiceBusPublisher`: Publish messages to Azure Service Bus

---

### **5. API Layer** (`QcMetric.Training.API`)

**Controllers:**
```csharp
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize] // Require authentication
public class ProductsController : ControllerBase
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;

    // GET /api/v1/products
    [HttpGet]
    [Authorize(Policy = "Product.View")]
    public async Task<ActionResult<ListDataResponse<ProductDto>>> GetAll(...)
    {
        var query = new GetAllProductsQuery();
        var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);
        return Ok(ListDataResponse<ProductDto>.Success(result));
    }

    // POST /api/v1/products
    [HttpPost]
    [Authorize(Policy = "Product.Create")]
    public async Task<ActionResult<ValueDataResponse<Guid>>> Create(
        [FromBody] CreateProductRequest request, ...)
    {
        var command = new CreateProductCommand { ... };
        var productId = await _commandDispatcher.DispatchAsync(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = productId }, 
            ValueDataResponse<Guid>.Success(productId, "Product created successfully"));
    }
}
```

**Program.cs:**
```csharp
var builder = WebApplication.CreateBuilder(args);

// ⭐ STEP 1: Add QcMetric Platform (BEFORE other services)
builder.Services.AddQcMetricPlatform(builder.Configuration, platform =>
{
    platform
        .WithBusinessSharedTenantFactory<SharedMetadataDbContext>()  // FIRST!
        .WithCaching(cache => cache.UseRedis().WithDefaultExpiry(TimeSpan.FromMinutes(30)))
        .WithResilience(resilience => resilience.WithRetryPolicy(3, TimeSpan.FromSeconds(1)))
        .WithAuthentication(auth => auth
            .WithConnectionStrings(tenantConn, globalConn)
            .WithHttpsEnforcement(!builder.Environment.IsDevelopment()))
        .WithObservability()
        .WithHealthChecks();
});

// ⭐ STEP 2: Add Infrastructure Services
builder.Services.AddInfrastructureServices(builder.Configuration);

// ⭐ STEP 3: Add Application Services
builder.Services.AddApplicationServices();

var app = builder.Build();

// ⭐ STEP 4: Use Authentication Middleware
app.UseQcMetricAuthenticationMiddleware();

app.MapControllers();
app.Run();
```

---

## ⚙️ Configuration

### **appsettings.Development.json**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MsTemplate_Dev;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true",
    "TenantConnection": "Server=localhost;Database=TenantDB_Dev;Trusted_Connection=True;TrustServerCertificate=True",
    "GlobalConnection": "Server=localhost;Database=GlobalDB;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "QcMetricPlatform": {
    "Redis": {
      "Configuration": "localhost:6379",
      "InstanceName": "MsTemplate_Dev:"
    },
    "BlobStorage": {
      "ConnectionString": "UseDevelopmentStorage=true",
      "ContainerName": "mstemplate-dev"
    }
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Debug",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      { "Name": "Console" },
      {
        "Name": "File",
        "Args": {
          "path": "logs/mstemplate-.txt",
          "rollingInterval": "Day"
        }
      }
    ]
  },
  "Security": {
    "AllowedOrigins": [
      "http://localhost:3000",
      "http://localhost:4200"
    ],
    "RequireHttps": false
  },
  "AuthService": {
    "BaseUrl": "https://localhost:7001",
    "ApiKey": "${AuthServiceApiKey}"
  },
  "ServiceBus": {
    "ConnectionString": "${ServiceBusConnectionString}",
    "QueueName": "mstemplate-queue"
  }
}
```

### **appsettings.Production.json**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "${DatabaseConnectionString}",
    "TenantConnection": "${TenantDbConnectionString}",
    "GlobalConnection": "${GlobalDbConnectionString}"
  },
  "QcMetricPlatform": {
    "Redis": {
      "Configuration": "${RedisConnectionString}",
      "InstanceName": "MsTemplate_Prod:"
    },
    "BlobStorage": {
      "ConnectionString": "${BlobStorageConnectionString}",
      "ContainerName": "mstemplate-prod"
    }
  },
  "ApplicationInsights": {
    "ConnectionString": "${ApplicationInsightsConnectionString}"
  },
  "Security": {
    "AllowedOrigins": [
      "https://app.qcmetric.com",
      "https://qcmetric.com"
    ],
    "RequireHttps": true
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      {
        "Name": "ApplicationInsights",
        "Args": {
          "connectionString": "${ApplicationInsightsConnectionString}",
          "telemetryConverter": "Serilog.Sinks.ApplicationInsights.TelemetryConverters.TraceTelemetryConverter, Serilog.Sinks.ApplicationInsights"
        }
      }
    ]
  }
}
```

---

## 🔧 How to Use This Template

### **Step 1: Clone/Copy the Template**

```powershell
# Copy the template to a new location
Copy-Item -Path "C:\Users\venup\source\repos\QcMetric.Training" -Destination "c:\YourNewProject" -Recurse

# Or use as dotnet template (see .template.config section)
dotnet new install .
dotnet new businessms -n YourService -o c:\YourNewProject
```

### **Step 2: Rename Everything**

**Find and Replace:**
- `QcMetric.Training` → `YourCompany.YourService`
- `MsTemplate` → `YourService`
- `Product` → `YourEntity` (if needed)

**Files to Update:**
- Solution file (`.sln`)
- All `.csproj` files
- All namespace declarations
- `appsettings.json` (database names, Redis instance names)

### **Step 3: Update Database**

```powershell
# Update connection string in appsettings.Development.json
# Run migrations
cd Business.YourService.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../Business.YourService.API
dotnet ef database update --startup-project ../Business.YourService.API
```

### **Step 4: Configure QcMetric Platform**

1. **Redis**: Update `appsettings.json` with Redis connection string
2. **Azure Blob Storage**: Update with Azure Storage account connection string
3. **Service Bus**: Update with Azure Service Bus connection string
4. **GlobalDB/TenantDB**: Update connection strings

### **Step 5: Add Your Features**

**Example: Add a new "Customer" feature:**

1. **Domain Entity** (`Customer.cs` in Domain/Entities)
2. **DTOs** (`CustomerDto.cs`, `CreateCustomerRequest.cs` in Shared/DTOs)
3. **Commands** (`CreateCustomerCommand.cs` in Application/Features/Customers/Commands)
4. **Queries** (`GetCustomerByIdQuery.cs` in Application/Features/Customers/Queries)
5. **Handlers** (Command/Query handlers in Application/Features/Customers/Handlers)
6. **Repository** (`ICustomerRepository.cs`, `CustomerRepository.cs`)
7. **Controller** (`CustomersController.cs` in API/Controllers/V1)
8. **Register Handlers** (in `ServiceCollectionExtensions.cs`)

### **Step 6: Run the Application**

```powershell
cd Business.YourService.API
dotnet run
```

**Swagger UI:** `https://localhost:7001/swagger`

---

## 📊 Database Migrations

### **Create Migration**

```powershell
cd QcMetric.Training.Infrastructure
dotnet ef migrations add AddProductTable --startup-project ../QcMetric.Training.API
```

### **Apply Migration**

```powershell
dotnet ef database update --startup-project ../QcMetric.Training.API
```

### **Automatic Migrations on Startup**

Configure in `appsettings.json`:

```json
{
  "Migration": {
    "AutoMigrate": true,
    "FailOnError": false
  }
}
```

---

## 🔐 Authentication & Authorization

### **Policy-Based Authorization**

The template uses **QcMetric Platform's policy-based authorization** with `[PolicyDefinition]` attributes. Policies inherit from `AuthPolicies` base class.

**Define Policies** (in `Shared/Common/AppAuthPolicies.cs`):

```csharp
using QcMetric.Platform.Security.Constants;
using QcMetric.Platform.Security.Models;

public class AppAuthPolicies : AuthPolicies  // Inherits platform policies
{
    /// <summary>
    /// Requires product view permission - allows either "Product.View" OR "Product.Read"
    /// </summary>
    [PolicyDefinition(PermissionCombineMode.RequireAny, "Product.View", "Product.Read")]
    public const string ProductView = "Require:Product.View";

    /// <summary>
    /// Requires product creation permission
    /// </summary>
    [PolicyDefinition(PermissionCombineMode.RequireAll, "Product.Create")]
    public const string ProductCreate = "Require:Product.Create";
}
```

**Key Features:**
- Inherits platform policies: `DocumentView`, `DocumentCreate`, `DeviationView`, etc.
- `RequireAny`: User needs ANY of the specified permissions (OR logic)
- `RequireAll`: User needs ALL specified permissions (AND logic)
- Format: `"Require:Resource.Action"` for policy names

**Seed Policies in GlobalDB:**

```sql
INSERT INTO RolePolicies (PolicyName, Description, PermissionCombineMode, RequiredPermissions, CreatedAt)
VALUES 
    ('Require:Product.View', 'View products', 'RequireAny', 'Product.View,Product.Read', GETUTCDATE()),
    ('Require:Product.Create', 'Create products', 'RequireAll', 'Product.Create', GETUTCDATE()),
    ('Require:Product.Update', 'Update products', 'RequireAll', 'Product.Update', GETUTCDATE()),
    ('Require:Product.Delete', 'Delete products', 'RequireAll', 'Product.Delete', GETUTCDATE());
```

**Use in Controllers:**

```csharp
using QcMetric.Training.Shared.Common;

[Authorize(Policy = AppAuthPolicies.ProductCreate)]
public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
{
    // Only users with Product.Create permission can access
}

[Authorize(Policy = AppAuthPolicies.ProductView)]
public async Task<IActionResult> GetAll()
{
    // Users with either Product.View OR Product.Read can access
}
```

---

## 🧪 Testing

### **Unit Tests**

```csharp
[Test]
public async Task CreateProductCommandHandler_ShouldCreateProduct()
{
    // Arrange
    var handler = new CreateProductCommandHandler(_mockRepository.Object, _mockLogger.Object);
    var command = new CreateProductCommand { Name = "Test Product", Sku = "TST-001" };

    // Act
    var result = await handler.HandleAsync(command, CancellationToken.None);

    // Assert
    Assert.IsNotNull(result);
    Assert.IsInstanceOf<Guid>(result);
}
```

### **Integration Tests**

```csharp
[Test]
public async Task CreateProduct_ShouldReturn201Created()
{
    // Arrange
    var request = new CreateProductRequest { Name = "Test", Sku = "TST-001" };

    // Act
    var response = await _client.PostAsJsonAsync("/api/v1/products", request);

    // Assert
    Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
}
```

---

## 📝 Best Practices Implemented

### ✅ **CQRS Best Practices**
- **Separate models**: Commands vs Queries
- **Single Responsibility**: One handler per operation
- **No shared state**: Handlers are stateless
- **Validation**: Validate commands before execution

### ✅ **Repository Pattern Best Practices**
- **EF Core for writes**: Change tracking, transactions
- **Dapper for reads**: No overhead, raw SQL performance
- **Interface segregation**: Separate read/write methods

### ✅ **Multi-Tenancy Best Practices**
- **Global query filters**: Automatic tenant isolation
- **Tenant context**: Resolve from JWT claims
- **plant location filtering**: Sub-tenant isolation

### ✅ **Performance Best Practices**
- **Redis caching**: Metadata, policies, lookups
- **Dapper for queries**: 2-3x faster than EF Core
- **Async/await**: Non-blocking I/O
- **Pagination**: Never return unbounded lists

### ✅ **Security Best Practices**
- **JWT authentication**: Stateless, scalable
- **Dynamic policies**: Loaded from database
- **HTTPS enforced**: Production only
- **CORS configured**: Environment-specific

### ✅ **Logging Best Practices**
- **Structured logging**: Serilog with context
- **Correlation IDs**: Distributed tracing
- **Log levels**: Debug → Info → Warning → Error
- **PII masking**: Don't log sensitive data

---

## 🚀 Production Deployment

### **Azure App Service**

```powershell
# Publish
dotnet publish -c Release -o ./publish

# Deploy to Azure
az webapp deployment source config-zip --resource-group YourRG --name YourAppService --src ./publish.zip
```

### **Docker**

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["QcMetric.Training.API/QcMetric.Training.API.csproj", "QcMetric.Training.API/"]
RUN dotnet restore "QcMetric.Training.API/QcMetric.Training.API.csproj"
COPY . .
WORKDIR "/src/QcMetric.Training.API"
RUN dotnet build "QcMetric.Training.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "QcMetric.Training.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "QcMetric.Training.API.dll"]
```

---

## 📚 Additional Documentation

- **IMPLEMENTATION_GUIDE.md**: Step-by-step implementation guide
- **CQRS_PATTERN_GUIDE.md**: CQRS pattern explained
- **REPOSITORY_PATTERN_GUIDE.md**: Repository pattern best practices
- **QCMETRIC_PLATFORM_INTEGRATION.md**: Platform services usage
- **AUTHENTICATION_GUIDE.md**: JWT authentication flow
- **MULTI_TENANCY_GUIDE.md**: Multi-tenancy architecture

---

## 🤝 Contributing

This template is maintained by the QcMetric Platform team. Contributions are welcome!

---

## 📄 License

MIT License - Use freely for your projects!

---

## 🎓 Learning Resources

- **Clean Architecture**: https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html
- **CQRS Pattern**: https://martinfowler.com/bliki/CQRS.html
- **Repository Pattern**: https://docs.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design
- **EF Core vs Dapper**: https://www.infoworld.com/article/3562185/entity-framework-core-vs-dapper.html

---

## 🔍 Troubleshooting

### **Issue: IRolePolicyLookupService not registered**

**Solution**: Ensure `.WithBusinessSharedTenantFactory<T>()` is called BEFORE `.WithAuthentication()`

### **Issue: Global query filters not working**

**Solution**: Ensure `ITenantContext` is injected into `ApplicationDbContext`

### **Issue: Dapper not filtering by tenant**

**Solution**: Dapper has NO global filters! Use `SqlFilterBuilder.BuildWhereClause()`

---

**Happy Coding! 🚀**
