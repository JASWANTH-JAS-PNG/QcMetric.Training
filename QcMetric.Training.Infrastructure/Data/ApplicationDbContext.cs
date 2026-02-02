using Microsoft.EntityFrameworkCore;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Domain.Common;
using QcMetric.Platform.Security.Context;
using System.Linq.Expressions;
using BusinessShared.Interfaces;

namespace QcMetric.Training.Infrastructure.Data;

/// <summary>
/// Application DbContext for QcMetric.Training
/// Includes dynamic global query filters for multi-tenancy, plant location, and soft delete
/// </summary>
public class ApplicationDbContext : DbContext
{
    private readonly ITenantContextAccessor _tenantAccessor;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ITenantContextAccessor tenantAccessor) : base(options)
    {
        _tenantAccessor = tenantAccessor;
    }

    // DbSets
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<ExternalClientMaster> ExternalClientMasters => Set<ExternalClientMaster>();
    public DbSet<MeetingPlatform> MeetingPlatforms => Set<MeetingPlatform>();
    public DbSet<Room> Rooms => Set<Room>();

    // === READ-ONLY ENTITIES FROM TENANTDB (Managed by AuthService) ===
    /// <summary>
    /// Read-only access to TenantUsers table for getting user profile information.
    /// This table is managed by AuthService - DO NOT modify records from this service.
    /// Excluded from migrations via ToTable with ExcludeFromMigrations option.
    /// </summary>
    public DbSet<TenantUser> TenantUsers { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ========================================
        // EXCLUDE FROM MIGRATIONS - Products and Categories
        // ========================================
        modelBuilder.Entity<Product>().ToTable("Products", t => t.ExcludeFromMigrations());
        modelBuilder.Entity<Category>().ToTable("Categories", t => t.ExcludeFromMigrations());

        // ========================================
        // BUSINESSSHARED ENTITIES - Configure without prefix (shared tables)
        // ========================================
        ConfigureTenantUser(modelBuilder);

        // Apply configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // ========================================
        // TABLE NAME PREFIX - Training Service entities get "tr_" prefix
        // ========================================
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var tableName = entityType.GetTableName();
            if (!string.IsNullOrEmpty(tableName))
            {
                // Business Template entities get "tr_" prefix
                if (entityType.ClrType.Namespace?.Contains("QcMetric.Training.Domain.Entities") == true)
                {
                    if (!tableName.StartsWith("tr_"))
                    {
                        entityType.SetTableName($"tr_{tableName}");
                    }
                }
            }
        }

        // ========================================
        // GLOBAL QUERY FILTERS - DYNAMIC PER-QUERY EVALUATION
        // ========================================
        // CRITICAL: Query filters must reference TenantContext dynamically (not capture a constant value)
        // so they are evaluated PER QUERY, not once at startup.
        //
        // This ensures:
        // 1. TenantId is evaluated from the CURRENT request's TenantContext
        // 2. PlantLocationId is evaluated from the CURRENT request's TenantContext
        // 3. Soft delete filter applies to all queries by default
        //
        // To bypass filters (e.g., Recycle Bin, admin views):
        // - Use .IgnoreQueryFilters() to bypass ALL filters
        // - Then manually re-apply tenant/location filters for security
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity<Guid>).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(ApplicationDbContext)
                    .GetMethod(nameof(GetEntityFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                    ?.MakeGenericMethod(entityType.ClrType);

                if (method != null)
                {
                    var filter = method.Invoke(null, new object[] { this });
                    entityType.SetQueryFilter((LambdaExpression)filter!);
                }
            }
        }
    }

    /// <summary>
    /// Creates a dynamic query filter that evaluates per-query (not per-DbContext creation).
    /// This ensures TenantId and PlantLocationId are read from the CURRENT request's TenantContext.
    /// 
    /// IMPORTANT: This applies soft delete, tenant, and location filters globally.
    /// When you need deleted records (Recycle Bin, admin views):
    /// - Use .IgnoreQueryFilters() to bypass ALL filters
    /// - Then manually re-apply tenant/location filters for security
    /// - This gives you control over IsDeleted while maintaining tenant isolation
    /// </summary>
    private static LambdaExpression GetEntityFilter<TEntity>(ApplicationDbContext context) where TEntity : BaseEntity<Guid>
    {
        Expression<Func<TEntity, bool>> filter = e =>
            // Soft delete filter - exclude deleted records by default
            !e.IsDeleted &&
            // Tenant filter - dynamically evaluated per query
            e.TenantId == context._tenantAccessor.TenantContext!.TenantId &&
            // Location filter - dynamically evaluated per query
            // If PlantLocationId is null/empty, this part evaluates to true (show all)
            // If PlantLocationId has a value, only show records for that location
            (string.IsNullOrEmpty(context._tenantAccessor.TenantContext!.PlantLocationId) ||
             e.PlantLocationId == context._tenantAccessor.TenantContext!.PlantLocationId);

        return filter;
    }

    /// <summary>
    /// Override SaveChangesAsync to automatically set audit fields and tenant information
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // Apply audit information to entities
            var tenantContext = _tenantAccessor.TenantContext 
                ?? throw new InvalidOperationException("Tenant context is required for save operations");

            var utcNow = DateTime.UtcNow;
            var userId = tenantContext.UserId ?? "system";

            foreach (var entry in ChangeTracker.Entries<BaseEntity<Guid>>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        // Set tenant information for new entities
                        entry.Entity.TenantId = tenantContext.TenantId ?? string.Empty;
                        entry.Entity.PlantLocationId = tenantContext.PlantLocationId ?? string.Empty;
                        entry.Entity.CreatedAt = utcNow;
                        entry.Entity.CreatedBy = userId;
                        break;

                    case EntityState.Modified:
                        // Update audit info for modified entities
                        entry.Entity.UpdatedAt = utcNow;
                        entry.Entity.UpdatedBy = userId;
                        break;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            // Log detailed information about the failed save operation
            var errorMessage = BuildDbUpdateExceptionMessage(ex);
            throw new InvalidOperationException(errorMessage, ex);
        }
        catch (Exception ex)
        {
            // Log general exceptions
            var errorMessage = $"Error saving changes to database. TenantId: {_tenantAccessor.TenantContext?.TenantId ?? "Unknown"}, " +
                             $"PlantLocationId: {_tenantAccessor.TenantContext?.PlantLocationId ?? "Unknown"}";
            throw new InvalidOperationException(errorMessage, ex);
        }
    }

    private string BuildDbUpdateExceptionMessage(DbUpdateException ex)
    {
        var errorMessages = new System.Text.StringBuilder();
        errorMessages.AppendLine($"Database Update Exception occurred.");
        errorMessages.AppendLine($"TenantId: {_tenantAccessor.TenantContext?.TenantId ?? "Unknown"}");
        errorMessages.AppendLine($"PlantLocationId: {_tenantAccessor.TenantContext?.PlantLocationId ?? "Unknown"}");
        errorMessages.AppendLine($"UserId: {_tenantAccessor.TenantContext?.UserId ?? "Unknown"}");
        errorMessages.AppendLine();

        // Get details about failed entities
        if (ex.Entries?.Any() == true)
        {
            errorMessages.AppendLine("Failed Entities:");
            foreach (var entry in ex.Entries)
            {
                errorMessages.AppendLine($"  - Entity: {entry.Entity.GetType().Name}");
                errorMessages.AppendLine($"    State: {entry.State}");
            }
        }

        // Add inner exception details
        if (ex.InnerException != null)
        {
            errorMessages.AppendLine();
            errorMessages.AppendLine("Inner Exception:");
            errorMessages.AppendLine($"  Message: {ex.InnerException.Message}");

            // SQL Server specific error details
            if (ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx)
            {
                errorMessages.AppendLine($"  SQL Error Number: {sqlEx.Number}");
                errorMessages.AppendLine($"  SQL State: {sqlEx.State}");

                // Common SQL Server error codes
                switch (sqlEx.Number)
                {
                    case 2601: // Duplicate key
                    case 2627:
                        errorMessages.AppendLine("  Error Type: DUPLICATE KEY - A record with this unique value already exists");
                        break;
                    case 547: // Foreign key violation
                        errorMessages.AppendLine("  Error Type: FOREIGN KEY VIOLATION - Referenced entity does not exist or is being deleted");
                        break;
                    case 515: // Cannot insert null
                        errorMessages.AppendLine("  Error Type: NULL VALUE - Cannot insert NULL into a required column");
                        break;
                    case 8152: // String truncation
                        errorMessages.AppendLine("  Error Type: STRING TRUNCATION - Value is too long for the column");
                        break;
                    case 245: // Type conversion
                        errorMessages.AppendLine("  Error Type: TYPE CONVERSION - Failed to convert data type");
                        break;
                    case -2: // Timeout
                        errorMessages.AppendLine("  Error Type: TIMEOUT - Operation timed out");
                        break;
                }
            }
        }

        return errorMessages.ToString();
    }

    /// <summary>
    /// Configures the TenantUser entity for read-only access.
    /// This table is managed by AuthService's TenantDbContext - we only read from it.
    /// ExcludeFromMigrations prevents EF from creating/modifying this table in QcMetric.Training migrations.
    /// </summary>
    private static void ConfigureTenantUser(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<TenantUser>();

        // ExcludeFromMigrations - table is managed by AuthService
        entity.ToTable("TenantUsers", t => t.ExcludeFromMigrations());
        entity.HasKey(u => u.Id);
        
        // Indexes for common queries
        entity.HasIndex(u => u.TenantId);
        entity.HasIndex(u => u.Email);
        entity.HasIndex(u => u.IsActive);
        entity.HasIndex(u => u.LastLoginAt);
        entity.HasIndex(u => u.PrimaryLocationId);
        entity.HasIndex(u => new { u.TenantId, u.Email }).IsUnique();
        entity.HasIndex(u => new { u.TenantId, u.IsActive });
        
        // Properties - Name fields
        entity.Property(u => u.FirstName).HasMaxLength(100);
        entity.Property(u => u.MiddleName).HasMaxLength(100);
        entity.Property(u => u.LastName).HasMaxLength(100);
        entity.Property(u => u.UserName).HasMaxLength(100);
        
        // Properties - Contact information
        entity.Property(u => u.Email).IsRequired().HasMaxLength(255);
        entity.Property(u => u.PhoneNumber).HasMaxLength(20);
        entity.Property(u => u.ProfilePictureUrl).HasMaxLength(500);
        
        // Properties - Preferences
        entity.Property(u => u.TimeZone).HasMaxLength(100);
        entity.Property(u => u.Locale).HasMaxLength(10);
        
        // Properties - Custom fields
        entity.Property(u => u.CustomCol1).HasMaxLength(500);
        entity.Property(u => u.CustomCol2).HasMaxLength(500);
        entity.Property(u => u.CustomCol3).HasMaxLength(500);
        
        // Properties - Metadata
        entity.Property(u => u.Metadata).HasMaxLength(4000);
        
        // Properties - Audit fields
        entity.Property(u => u.CreatedBy);
        entity.Property(u => u.UpdatedBy);
    }
}
