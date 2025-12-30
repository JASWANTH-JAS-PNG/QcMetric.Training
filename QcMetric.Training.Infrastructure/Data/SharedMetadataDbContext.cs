using Microsoft.EntityFrameworkCore;
using BusinessShared.Entities;

namespace QcMetric.Training.Infrastructure.Data;

/// <summary>
/// DbContext for shared metadata tables (qcm_shared schema) and tenant authorization tables.
/// Inherits from BusinessSharedMetadataDbContext to use shared metadata entities.
/// This allows dynamic per-tenant database connections via ITenantDbContextFactory.
/// </summary>
public class SharedMetadataDbContext : BusinessSharedMetadataDbContext
{
    public SharedMetadataDbContext(DbContextOptions<SharedMetadataDbContext> options) 
        : base(CreateBaseOptions(options))
    {
    }

    /// <summary>
    /// Convert SharedMetadataDbContext options to BusinessSharedMetadataDbContext options
    /// </summary>
    private static DbContextOptions<BusinessSharedMetadataDbContext> CreateBaseOptions(DbContextOptions<SharedMetadataDbContext> options)
    {
        var builder = new DbContextOptionsBuilder<BusinessSharedMetadataDbContext>();
        
        // Copy the SQL Server configuration from the derived options
        var sqlServerExtension = options.Extensions.OfType<Microsoft.EntityFrameworkCore.SqlServer.Infrastructure.Internal.SqlServerOptionsExtension>().FirstOrDefault();
        if (sqlServerExtension?.ConnectionString != null)
        {
            builder.UseSqlServer(sqlServerExtension.ConnectionString);
        }
        
        return builder.Options;
    }
}
