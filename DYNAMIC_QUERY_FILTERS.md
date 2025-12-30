# Dynamic Query Filters - Implementation Guide

## Overview

This document explains the **dynamic per-query filter pattern** implemented in `ApplicationDbContext`, matching the `documents_api` pattern.

## ❌ The Problem with Static Filters

**BEFORE (Incorrect Implementation):**

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // ❌ WRONG: Captures TenantId at DbContext creation time
    var currentTenantId = _tenantContext?.TenantId ?? Guid.Empty;
    
    var filter = Expression.Lambda(
        Expression.Equal(tenantIdProperty, Expression.Constant(currentTenantId)),
        parameter);
}
```

**Issues:**
- `currentTenantId` is captured at **DbContext registration** (startup time)
- All requests would use the **same TenantId** (usually empty/null)
- **CRITICAL SECURITY FLAW**: Tenant isolation would fail
- PlantLocationId filtering impossible

---

## ✅ The Solution: Dynamic Per-Query Filters

**AFTER (Correct Implementation):**

```csharp
private static LambdaExpression GetEntityFilter<TEntity>(ApplicationDbContext context) 
    where TEntity : BaseEntity<Guid>
{
    Expression<Func<TEntity, bool>> filter = e =>
        // ✅ Evaluated per-query from CURRENT request's TenantContext
        !e.IsDeleted &&
        e.TenantId == context._tenantAccessor.TenantContext!.TenantId &&
        (string.IsNullOrEmpty(context._tenantAccessor.TenantContext!.PlantLocationId) ||
         e.PlantLocationId == context._tenantAccessor.TenantContext!.PlantLocationId);

    return filter;
}
```

**Benefits:**
- Filter reads from `_tenantAccessor.TenantContext` **per-query**
- Each HTTP request has its own TenantContext
- PlantLocationId filtering works dynamically
- Soft delete applies globally

---

## How It Works

### 1. Filter Registration (Startup)

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    foreach (var entityType in modelBuilder.Model.GetEntityTypes())
    {
        if (typeof(BaseEntity<Guid>).IsAssignableFrom(entityType.ClrType))
        {
            var method = typeof(ApplicationDbContext)
                .GetMethod(nameof(GetEntityFilter), BindingFlags.NonPublic | BindingFlags.Static)
                ?.MakeGenericMethod(entityType.ClrType);

            if (method != null)
            {
                var filter = method.Invoke(null, new object[] { this });
                entityType.SetQueryFilter((LambdaExpression)filter!);
            }
        }
    }
}
```

**What happens:**
- Registers a filter **expression** (not a value)
- Expression captures `context._tenantAccessor` reference
- Filter is **compiled per-query** by EF Core

### 2. Filter Evaluation (Per Query)

```csharp
// Request 1 - Tenant A, Location 1
var products1 = await _dbContext.Products.ToListAsync();
// SQL: WHERE TenantId = 'A' AND PlantLocationId = '1' AND IsDeleted = 0

// Request 2 - Tenant B, Location 2
var products2 = await _dbContext.Products.ToListAsync();
// SQL: WHERE TenantId = 'B' AND PlantLocationId = '2' AND IsDeleted = 0
```

---

## Key Features

### 1. **Soft Delete Filter**
```csharp
!e.IsDeleted
```
- Excludes deleted records by default
- Applied to ALL queries automatically

### 2. **Tenant Isolation**
```csharp
e.TenantId == context._tenantAccessor.TenantContext!.TenantId
```
- Each tenant sees only their data
- Evaluated from CURRENT request's context

### 3. **plant location Filter**
```csharp
(string.IsNullOrEmpty(context._tenantAccessor.TenantContext!.PlantLocationId) ||
 e.PlantLocationId == context._tenantAccessor.TenantContext!.PlantLocationId)
```
- If `PlantLocationId` is **null/empty**: Show ALL locations
- If `PlantLocationId` has value: Show ONLY that location
- Enables location-based access control

---

## Bypassing Filters

### When to Bypass
- **Recycle Bin**: View deleted records
- **Admin Views**: Cross-location reports
- **System Operations**: Maintenance tasks

### How to Bypass

```csharp
// ❌ WRONG: Bypasses ALL filters (including tenant isolation!)
var allProducts = await _dbContext.Products
    .IgnoreQueryFilters()
    .ToListAsync();

// ✅ CORRECT: Bypass soft delete, keep tenant/location filters
var deletedProducts = await _dbContext.Products
    .IgnoreQueryFilters()
    .Where(p => p.TenantId == tenantId &&  // Manual tenant filter
                p.IsDeleted == true)        // Show deleted only
    .ToListAsync();
```

**CRITICAL**: When using `.IgnoreQueryFilters()`, **ALWAYS** manually re-apply tenant/location filters for security.

---

## Data Type Changes

### PlantLocationId Type

**Changed from `Guid?` to `string`:**

```csharp
// BEFORE
public Guid? PlantLocationId { get; set; }

// AFTER
public string PlantLocationId { get; set; } = string.Empty;
```

**Reason:**
- Matches `ITenantContext.PlantLocationId` type (string)
- Enables `string.IsNullOrEmpty()` checks in filters
- Consistent with `documents_api` pattern

---

## SaveChangesAsync Enhancements

```csharp
public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    var tenantContext = _tenantAccessor.TenantContext 
        ?? throw new InvalidOperationException("Tenant context is required");

    foreach (var entry in ChangeTracker.Entries<BaseEntity<Guid>>())
    {
        switch (entry.State)
        {
            case EntityState.Added:
                // Auto-set tenant info from context
                entry.Entity.TenantId = tenantContext.TenantId ?? Guid.Empty;
                entry.Entity.PlantLocationId = tenantContext.PlantLocationId ?? string.Empty;
                entry.Entity.CreatedAt = DateTime.UtcNow;
                entry.Entity.CreatedBy = tenantContext.UserId ?? "system";
                break;

            case EntityState.Modified:
                entry.Entity.UpdatedAt = DateTime.UtcNow;
                entry.Entity.UpdatedBy = tenantContext.UserId ?? "system";
                break;
        }
    }

    return await base.SaveChangesAsync(cancellationToken);
}
```

**Features:**
- Automatically sets `TenantId`, `PlantLocationId` on new entities
- Prevents manual tenant assignment bugs
- Updates audit fields automatically

---

## Migration Notes

### Required Migration Steps

1. **Update BaseEntity:**
   ```csharp
   // Change PlantLocationId type
   public string PlantLocationId { get; set; } = string.Empty;
   ```

2. **Update Entity Configurations:**
   ```csharp
   builder.Property(p => p.PlantLocationId)
       .HasMaxLength(100);
   ```

3. **Create EF Migration:**
   ```powershell
   dotnet ef migrations add UpdatePlantLocationIdToString `
       --startup-project ../QcMetric.Training.API
   ```

4. **Review Generated Migration:**
   ```csharp
   // Should see:
   AlterColumn<string>(
       name: "PlantLocationId",
       nullable: false,
       maxLength: 100,
       oldClrType: typeof(Guid),
       oldNullable: true);
   ```

5. **Apply Migration:**
   ```powershell
   dotnet ef database update --startup-project ../QcMetric.Training.API
   ```

---

## Testing

### Test Dynamic Filter Behavior

```csharp
[Test]
public async Task QueryFilters_ShouldFilterByCurrentTenantContext()
{
    // Arrange
    var tenant1Id = Guid.NewGuid();
    var tenant2Id = Guid.NewGuid();
    
    // Set context to Tenant 1
    _tenantContextAccessor.TenantContext = new TenantContext 
    { 
        TenantId = tenant1Id,
        PlantLocationId = "LOC1" 
    };
    
    var product1 = new Product { Name = "Product 1" };
    await _dbContext.Products.AddAsync(product1);
    await _dbContext.SaveChangesAsync();
    
    // Set context to Tenant 2
    _tenantContextAccessor.TenantContext = new TenantContext 
    { 
        TenantId = tenant2Id,
        PlantLocationId = "LOC2" 
    };
    
    // Act - Query from Tenant 2 context
    var products = await _dbContext.Products.ToListAsync();
    
    // Assert - Should NOT see Tenant 1's product
    Assert.That(products, Does.Not.Contain(product1));
    Assert.That(products, Is.Empty);
}
```

---

## Performance Considerations

### Filter Performance
- ✅ **Efficient**: Filters compile to SQL WHERE clauses
- ✅ **Indexed**: TenantId and PlantLocationId have indexes
- ✅ **No N+1**: Single query with combined filters

### Generated SQL Example
```sql
SELECT [p].[Id], [p].[Name], [p].[TenantId], [p].[PlantLocationId]
FROM [Products] AS [p]
WHERE [p].[IsDeleted] = CAST(0 AS bit)
  AND [p].[TenantId] = @__TenantId_0
  AND ([p].[PlantLocationId] = @__PlantLocationId_1 
       OR @__PlantLocationId_1 IS NULL OR @__PlantLocationId_1 = N'')
```

---

## Comparison with documents_api

| Feature | documents_api | QcMetric.Training |
|---------|--------------|---------------------|
| **Filter Method** | `GetEntityFilter<TEntity>()` | ✅ Same |
| **TenantId Type** | `string` | `Guid` (different DB design) |
| **PlantLocationId Type** | `string` | ✅ `string` (now matches) |
| **Filter Logic** | Soft delete + Location | ✅ Same |
| **Dynamic Evaluation** | Per-query via `_tenantAccessor` | ✅ Same |
| **SaveChanges Auto-Set** | `InitializeTenantInfo()` | ✅ Same pattern |

---

## Common Pitfalls

### ❌ Don't capture values at startup
```csharp
// ❌ WRONG
var tenantId = _tenantContext.TenantId; // Captured at startup!
filter = e => e.TenantId == tenantId;   // All requests use same value
```

### ✅ Reference context property
```csharp
// ✅ CORRECT
filter = e => e.TenantId == context._tenantAccessor.TenantContext!.TenantId;
```

### ❌ Don't use IgnoreQueryFilters without manual filters
```csharp
// ❌ DANGEROUS: Exposes all tenants' data
var allData = await _dbContext.Products.IgnoreQueryFilters().ToListAsync();
```

### ✅ Always re-apply tenant filters manually
```csharp
// ✅ SECURE
var data = await _dbContext.Products
    .IgnoreQueryFilters()
    .Where(p => p.TenantId == currentTenantId)
    .ToListAsync();
```

---

## Summary

✅ **Dynamic per-query evaluation** ensures correct tenant isolation  
✅ **PlantLocationId filtering** enables location-based access control  
✅ **Automatic tenant/location assignment** prevents bugs  
✅ **Detailed error handling** with SQL error code detection  
✅ **Matches documents_api pattern** for consistency  

The implementation is now **production-ready** with proper multi-tenancy and location-based filtering! 🎉
