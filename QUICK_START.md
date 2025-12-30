# QcMetric.Training - Quick Start Guide

## 🚀 Installation as .NET Template

### Install the template

```powershell
# From the template directory
cd C:\Users\venup\source\repos\QcMetric.Training
dotnet new install .

# Verify installation
dotnet new list | findstr businessms
```

### Create a new service from template

```powershell
# Basic usage
dotnet new businessms -n MyService -o c:\MyProjects\MyService

# Advanced usage with all options
dotnet new businessms `
  -n OrderService `
  -o c:\MyProjects\OrderService `
  --CompanyName "Contoso" `
  --HttpsPort 7002 `
  --HttpPort 5002 `
  --EnableServiceBus true `
  --EnableBlobStorage true
```

This will create:
- `Contoso.OrderService.API`
- `Contoso.OrderService.Application`
- `Contoso.OrderService.Domain`
- `Contoso.OrderService.Infrastructure`
- `Contoso.OrderService.Shared`

---

## 📋 Post-Installation Steps

### 1. Update Configuration

Edit `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=OrderService_Dev;..."
  }
}
```

### 2. Create Initial Migration

```powershell
cd Contoso.OrderService.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../Contoso.OrderService.API
```

### 3. Apply Migration

```powershell
dotnet ef database update --startup-project ../Contoso.OrderService.API
```

### 4. Seed Authorization Policies

Run this SQL against your GlobalDB:

```sql
-- Seed policies from AppAuthPolicies.cs
INSERT INTO RolePolicies (PolicyName, Description, CreatedAt)
VALUES
    ('Product.View', 'View products', GETUTCDATE()),
    ('Product.Create', 'Create products', GETUTCDATE()),
    ('Product.Update', 'Update products', GETUTCDATE()),
    ('Product.Delete', 'Delete products', GETUTCDATE());
```

### 5. Run the Service

```powershell
cd Contoso.OrderService.API
dotnet run
```

Navigate to: `https://localhost:7002/swagger`

---

## 🔧 Manual Setup (Without Template)

### 1. Copy the Template

```powershell
Copy-Item -Path "C:\Users\venup\source\repos\QcMetric.Training" `
          -Destination "c:\MyProjects\MyNewService" `
          -Recurse
```

### 2. Find and Replace

Replace these throughout the solution:

| Find | Replace |
|------|---------|
| `QcMetric.Training` | `YourCompany.YourService` |
| `MsTemplate` | `YourService` |
| `Business` (namespace) | `YourCompany` |

**Files to update:**
- Solution file (.sln)
- All `.csproj` files
- All namespace declarations
- `appsettings.json` files
- README.md

### 3. Rename Files and Folders

```powershell
# Rename solution file
Rename-Item QcMetric.Training.sln YourCompany.YourService.sln

# Rename project folders
Rename-Item QcMetric.Training.API YourCompany.YourService.API
Rename-Item QcMetric.Training.Application YourCompany.YourService.Application
# ... etc
```

---

## 📊 What's Included

### ✅ Fully Implemented Features

- **CQRS Pattern** - Commands, Queries, Handlers, Dispatchers
- **Repository Pattern** - EF Core for writes, Dapper for reads
- **Multi-Tenancy** - Tenant isolation, global query filters
- **Soft Delete** - Logical delete with audit trail
- **API Versioning** - URL path-based (v1, v2)
- **Authorization** - Policy-based with dynamic loading
- **Response Wrappers** - Standardized API responses
- **Logging** - Serilog with structured logging
- **Health Checks** - Database, Redis, custom checks
- **Exception Handling** - Global middleware
- **Validation** - FluentValidation
- **Configuration** - Environment-specific settings

### 📦 Example Implementation

**Product Feature** - Complete CRUD with:
- `ProductsController` - Versioned API endpoints
- Commands: `CreateProductCommand`, `UpdateProductCommand`, `DeleteProductCommand`
- Queries: `GetAllProductsQuery`, `GetProductByIdQuery`, `GetProductsPaginatedQuery`
- Handlers for all commands and queries
- `ProductRepository` - EF Core + Dapper implementation
- Validators for create/update operations

---

## 🎯 Adding Your Features

### Example: Add "Customer" Feature

1. **Domain Entity:**
```powershell
# Create: Domain/Entities/Customer.cs
```

2. **DTOs:**
```powershell
# Create: Shared/DTOs/CustomerDto.cs
# Create: Shared/DTOs/Requests/CreateCustomerRequest.cs
```

3. **Commands & Queries:**
```powershell
# Create: Application/Features/Customers/Commands/CreateCustomerCommand.cs
# Create: Application/Features/Customers/Queries/GetCustomerByIdQuery.cs
```

4. **Handlers:**
```powershell
# Create: Application/Features/Customers/Handlers/CreateCustomerCommandHandler.cs
# Create: Application/Features/Customers/Handlers/GetCustomerByIdQueryHandler.cs
```

5. **Repository:**
```powershell
# Create: Application/Common/Interfaces/ICustomerRepository.cs
# Create: Infrastructure/Repositories/CustomerRepository.cs
```

6. **Controller:**
```powershell
# Create: API/Controllers/V1/CustomersController.cs
```

7. **Register Services:**

In `Application/Configuration/ServiceCollectionExtensions.cs`:
```csharp
services.AddScoped<ICommandHandler<CreateCustomerCommand, Guid>, CreateCustomerCommandHandler>();
services.AddScoped<IQueryHandler<GetCustomerByIdQuery, CustomerDto?>, GetCustomerByIdQueryHandler>();
```

In `Infrastructure/Configuration/ServiceCollectionExtensions.cs`:
```csharp
services.AddScoped<ICustomerRepository, CustomerRepository>();
```

---

## 🔐 Security Configuration

### JWT Authentication

The template uses QcMetric Platform for authentication. Configure in `appsettings.json`:

```json
{
  "AuthService": {
    "BaseUrl": "https://your-auth-service.com",
    "ApiKey": "${AuthServiceApiKey}"
  }
}
```

### Authorization Policies

Policies are defined in `AppAuthPolicies.cs` and loaded from GlobalDB `RolePolicies` table.

---

## 📚 Documentation

- **README.md** - Complete architecture and usage guide
- **IMPLEMENTATION_STATUS.md** - File checklist and completion status
- **.github/copilot-instructions.md** - AI agent rules and best practices

---

## 🐛 Troubleshooting

### Issue: Build errors after renaming

**Solution:** Ensure you've updated all namespaces, project references, and using statements.

### Issue: IRolePolicyLookupService not registered

**Solution:** Ensure `.WithBusinessSharedTenantFactory()` is called BEFORE `.WithAuthentication()` in `Program.cs`.

### Issue: Tenant filter not working in Dapper

**Solution:** Dapper has NO global filters. Use `SqlFilterBuilder.BuildWhereClause()` to manually add filters.

---

## 🤝 Support

For issues, questions, or contributions, contact the QcMetric Platform team.

---

**Happy Coding! 🚀**
