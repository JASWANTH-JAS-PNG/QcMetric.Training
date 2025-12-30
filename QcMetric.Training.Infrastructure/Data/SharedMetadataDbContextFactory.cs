using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace QcMetric.Training.Infrastructure.Data;

/// <summary>
/// Design-time factory for SharedMetadataDbContext - used by EF Core migrations
/// </summary>
public class SharedMetadataDbContextFactory : IDesignTimeDbContextFactory<SharedMetadataDbContext>
{
    public SharedMetadataDbContext CreateDbContext(string[] args)
    {
        // Build configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../QcMetric.Training.API"))
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .Build();

        // Get connection string from configuration
        // SharedMetadataDbContext uses the shared database, not the tenant database
        var connectionString = configuration.GetConnectionString("SharedMetadataConnection") 
            ?? configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No connection string found in configuration");

        // Configure DbContext options
        var optionsBuilder = new DbContextOptionsBuilder<SharedMetadataDbContext>();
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

        return new SharedMetadataDbContext(optionsBuilder.Options);
    }
}
