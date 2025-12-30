using QcMetric.Platform.Security.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace QcMetric.Training.Infrastructure.Data;

/// <summary>
/// Design-time factory for ApplicationDbContext - used by EF Core migrations
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        // Build configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../QcMetric.Training.API"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        // Get connection string from configuration
        var connectionString = configuration.GetConnectionString("TenantConnection") 
            ?? configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No connection string found in configuration");

        // Configure DbContext options
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseSqlServer(connectionString, sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null);
            sqlOptions.CommandTimeout(120);
            sqlOptions.MigrationsAssembly("QcMetric.Training.Infrastructure");
            sqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "dbo");
        });

        // Create a mock tenant context accessor for design-time using platform's TenantContextAccessor
        var tenantAccessor = new TenantContextAccessor
        {
            TenantContext = new TenantContext("design-time-tenant", "design-time-user", true)
        };

        return new ApplicationDbContext(optionsBuilder.Options, tenantAccessor);
    }
}
