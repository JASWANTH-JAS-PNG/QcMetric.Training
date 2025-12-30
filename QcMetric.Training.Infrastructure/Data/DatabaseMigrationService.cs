using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using QcMetric.Platform.Security.Context;
using BusinessShared.Entities;

namespace QcMetric.Training.Infrastructure.Data;

/// <summary>
/// Database migration service for QcMetric.Training service.
/// Runs at application startup to ensure databases are up to date.
/// Supports both DefaultConnection (global) and TenantConnection (per-tenant) migrations.
/// </summary>
public class DatabaseMigrationService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<DatabaseMigrationService> _logger;

    public DatabaseMigrationService(
        IConfiguration configuration,
        ILogger<DatabaseMigrationService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Run migrations based on configuration settings
    /// </summary>
    public async Task MigrateAsync()
    {
        var enableAutoMigration = _configuration.GetValue<bool>("Migration:EnableAutoMigration", false);
        var enableSeeding = _configuration.GetValue<bool>("Migration:EnableSeeding", false);
        var failOnError = _configuration.GetValue<bool>("Migration:FailOnError", false);

        if (!enableAutoMigration && !enableSeeding)
        {
            _logger.LogInformation("Both automatic migration and seeding are disabled in configuration");
            return;
        }

        var seedGlobalDb = _configuration.GetValue<bool>("Migration:SeedGlobalDb", false);
        var syncGlobalDbSeed = _configuration.GetValue<bool>("Migration:SyncGlobalDbSeed", false);

        await ExecuteMigrationAndSeedingAsync(
            enableAutoMigration: enableAutoMigration,
            enableSeeding: enableSeeding,
            seedGlobalDb: seedGlobalDb,
            syncGlobalDbSeed: syncGlobalDbSeed,
            failOnError: failOnError);
    }

    /// <summary>
    /// Execute migration and seeding operations with explicit parameters
    /// 
    /// Parameters:
    /// - enableAutoMigration: Run database migrations
    /// - enableSeeding: Run data seeding
    /// - seedGlobalDb: When true, migrate + seed DefaultConnection (Global DB)
    /// - syncGlobalDbSeed: When true, migrate TenantConnection + sync data from DefaultConnection
    /// - failOnError: Stop on first error vs continue
    /// </summary>
    public async Task ExecuteMigrationAndSeedingAsync(
        bool enableAutoMigration,
        bool enableSeeding,
        bool seedGlobalDb,
        bool syncGlobalDbSeed,
        bool failOnError,
        string? tenantConnectionStringOverride = null)
    {
        _logger.LogInformation("Starting database operations...");

        try
        {
            // Run migrations
            if (enableAutoMigration)
            {
                _logger.LogInformation("🔄 Running database migrations...");
                await MigrateApplicationDbContextAsync(seedGlobalDb, syncGlobalDbSeed, failOnError, tenantConnectionStringOverride);
            }
            else
            {
                _logger.LogInformation("⏭️ Skipping migrations (EnableAutoMigration = false)");
            }

            // Run seeding
            if (enableSeeding)
            {
                _logger.LogInformation("🌱 Running database seeding...");
                await SeedDataAsync(seedGlobalDb, syncGlobalDbSeed, tenantConnectionStringOverride);
            }
            else
            {
                _logger.LogInformation("⏭️ Skipping seeding (EnableSeeding = false)");
            }

            _logger.LogInformation("✅ Database operations completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Database operations failed: {Error}", ex.Message);
            if (failOnError)
            {
                throw;
            }
        }
    }

    /// <summary>
    /// Migrate ApplicationDbContext based on SeedGlobalDb/SyncGlobalDbSeed flags
    /// </summary>
    private async Task MigrateApplicationDbContextAsync(
        bool seedGlobalDb, 
        bool syncGlobalDbSeed, 
        bool failOnError, 
        string? tenantConnectionStringOverride)
    {
        try
        {
            // Migrate GlobalDB (DefaultConnection)
            if (seedGlobalDb)
            {
                var defaultConnectionString = _configuration.GetConnectionString("DefaultConnection");

                if (string.IsNullOrEmpty(defaultConnectionString))
                {
                    _logger.LogWarning("⚠️ DefaultConnection not configured, skipping global DB migration");
                }
                else
                {
                    await MigrateDbAsync(defaultConnectionString, "DefaultConnection (Global)", failOnError);
                    // Also migrate SharedMetadataDbContext tables if enabled
                    var enableSharedMetadata = _configuration.GetValue<bool>("Migration:EnableSharedMetadata", false);
                    if (enableSharedMetadata)
                    {
                        await MigrateSharedMetadataDbAsync(defaultConnectionString, "DefaultConnection (SharedMetadata)", failOnError);
                    }
                }
            }

            // Migrate TenantDB (TenantConnection)
            if (syncGlobalDbSeed)
            {
                var tenantConnectionString = tenantConnectionStringOverride 
                    ?? _configuration.GetConnectionString("TenantConnection");

                if (string.IsNullOrEmpty(tenantConnectionString))
                {
                    _logger.LogWarning("⚠️ TenantConnection not configured, skipping tenant DB migration");
                }
                else
                {
                    await MigrateDbAsync(tenantConnectionString, "TenantConnection (Tenant)", failOnError);
                    // Also migrate SharedMetadataDbContext tables if enabled
                    var enableSharedMetadata = _configuration.GetValue<bool>("Migration:EnableSharedMetadata", false);
                    if (enableSharedMetadata)
                    {
                        await MigrateSharedMetadataDbAsync(tenantConnectionString, "TenantConnection (SharedMetadata)", failOnError);
                    }
                }
            }

            if (!seedGlobalDb && !syncGlobalDbSeed)
            {
                // Default behavior: migrate DefaultConnection
                var defaultConnectionString = _configuration.GetConnectionString("DefaultConnection");
                if (!string.IsNullOrEmpty(defaultConnectionString))
                {
                    await MigrateDbAsync(defaultConnectionString, "DefaultConnection", failOnError);
                    // Also migrate SharedMetadataDbContext tables if enabled
                    var enableSharedMetadata = _configuration.GetValue<bool>("Migration:EnableSharedMetadata", false);
                    if (enableSharedMetadata)
                    {
                        await MigrateSharedMetadataDbAsync(defaultConnectionString, "DefaultConnection (SharedMetadata)", failOnError);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Migration failed: {Error}", ex.Message);
            if (failOnError)
            {
                throw;
            }
        }
    }

    /// <summary>
    /// Migrate SharedMetadataDbContext (qcm_shared tables)
    /// </summary>
    private async Task MigrateSharedMetadataDbAsync(string connectionString, string connectionType, bool failOnError)
    {
        try
        {
            _logger.LogInformation("🔄 Migrating SharedMetadata tables for {ConnectionType}...", connectionType);

            var optionsBuilder = new DbContextOptionsBuilder<SharedMetadataDbContext>();
            optionsBuilder.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null);
                sqlOptions.CommandTimeout(120);
                sqlOptions.MigrationsAssembly(typeof(SharedMetadataDbContext).Assembly.FullName);
            });

            await using var dbContext = new SharedMetadataDbContext(optionsBuilder.Options);

            var appliedMigrations = await dbContext.Database.GetAppliedMigrationsAsync();
            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();

            _logger.LogInformation("📊 {ConnectionType} SharedMetadata Migration Status:", connectionType);
            _logger.LogInformation("   ✅ Applied: {AppliedCount} migrations", appliedMigrations.Count());
            _logger.LogInformation("   ⏳ Pending: {PendingCount} migrations", pendingMigrations.Count());

            if (pendingMigrations.Any())
            {
                _logger.LogInformation("🔄 Applying {Count} pending SharedMetadata migration(s)...", pendingMigrations.Count());
                foreach (var migration in pendingMigrations)
                {
                    _logger.LogInformation("   📝 {Migration}", migration);
                }

                await dbContext.Database.MigrateAsync();
                _logger.LogInformation("✅ {ConnectionType} SharedMetadata migrations applied successfully!", connectionType);
            }
            else
            {
                _logger.LogInformation("✅ {ConnectionType} SharedMetadata is up to date - no pending migrations", connectionType);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to migrate SharedMetadata for {ConnectionType}: {Error}", connectionType, ex.Message);
            if (failOnError)
            {
                throw;
            }
        }
    }

    /// <summary>
    /// Helper method to migrate a specific connection
    /// </summary>
    private async Task MigrateDbAsync(string connectionString, string connectionType, bool failOnError)
    {
        try
        {
            _logger.LogInformation("🔄 Migrating {ConnectionType}...", connectionType);
            _logger.LogDebug("Connection: {ConnectionString}", MaskConnectionString(connectionString));

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null);
                sqlOptions.CommandTimeout(120);
                sqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
            });

            var migrationTenantAccessor = new TenantContextAccessor 
            { 
                TenantContext = new TenantContext("MIGRATION", "migration-user", false) 
            };
            await using var dbContext = new ApplicationDbContext(optionsBuilder.Options, migrationTenantAccessor);

            var appliedMigrations = await dbContext.Database.GetAppliedMigrationsAsync();
            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();

            _logger.LogInformation("📊 {ConnectionType} Migration Status:", connectionType);
            _logger.LogInformation("   ✅ Applied: {AppliedCount} migrations", appliedMigrations.Count());
            _logger.LogInformation("   ⏳ Pending: {PendingCount} migrations", pendingMigrations.Count());

            if (pendingMigrations.Any())
            {
                _logger.LogInformation("🔄 Applying {Count} pending migration(s)...", pendingMigrations.Count());
                foreach (var migration in pendingMigrations)
                {
                    _logger.LogInformation("   📝 {Migration}", migration);
                }

                await dbContext.Database.MigrateAsync();
                _logger.LogInformation("✅ {ConnectionType} migrations applied successfully!", connectionType);
            }
            else
            {
                _logger.LogInformation("✅ {ConnectionType} is up to date - no pending migrations", connectionType);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to migrate {ConnectionType}: {Error}", connectionType, ex.Message);
            if (failOnError)
            {
                throw;
            }
        }
    }

    /// <summary>
    /// Seed data to databases
    /// </summary>
    private async Task SeedDataAsync(bool seedGlobalDb, bool syncGlobalDbSeed, string? tenantConnectionStringOverride)
    {
        try
        {
            if (seedGlobalDb)
            {
                await SeedDefaultDataAsync();
            }

            if (syncGlobalDbSeed)
            {
                await SyncDataFromGlobalAsync(tenantConnectionStringOverride);
            }

            if (!seedGlobalDb && !syncGlobalDbSeed)
            {
                // Default behavior: seed to DefaultConnection
                await SeedDefaultDataAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Seeding failed: {Error}", ex.Message);
        }
    }

    /// <summary>
    /// Seed default data to GlobalDB
    /// </summary>
    private async Task SeedDefaultDataAsync()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
        {
            _logger.LogWarning("⚠️ DefaultConnection not configured, skipping default data seeding");
            return;
        }

        _logger.LogInformation("🌱 Seeding default data to GlobalDB...");

        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseSqlServer(connectionString, sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
            sqlOptions.CommandTimeout(120);
            
        });

        var migrationTenantAccessor = new TenantContextAccessor 
        { 
            TenantContext = new TenantContext("MIGRATION", "migration-user", false) 
        };
        await using var dbContext = new ApplicationDbContext(optionsBuilder.Options, migrationTenantAccessor);

        // Note: Category and Product entities are currently excluded from the model (modelBuilder.Ignore)
        // Seeding will be enabled once these entities are included in migrations
        _logger.LogInformation("⏭️ Skipping entity seeding - Product and Category are excluded from model");

        // Seed SharedMetadata tables (QCmetric Quality Management reference data) if enabled
        var enableSharedMetadata = _configuration.GetValue<bool>("Migration:EnableSharedMetadata", false);
        if (enableSharedMetadata)
        {
            await SeedSharedMetadataAsync(connectionString);
        }
        else
        {
            _logger.LogInformation("⏭️ Skipping SharedMetadata seeding (EnableSharedMetadata = false)");
        }

        _logger.LogInformation("✅ Default data seeding completed");
    }

    /// <summary>
    /// Sync data from GlobalDB to TenantDB
    /// </summary>
    private async Task SyncDataFromGlobalAsync(string? tenantConnectionStringOverride)
    {
        var globalConnectionString = _configuration.GetConnectionString("DefaultConnection");
        var tenantConnectionString = tenantConnectionStringOverride 
            ?? _configuration.GetConnectionString("TenantConnection");

        if (string.IsNullOrEmpty(globalConnectionString))
        {
            _logger.LogWarning("⚠️ DefaultConnection not configured, cannot sync from global");
            return;
        }

        if (string.IsNullOrEmpty(tenantConnectionString))
        {
            _logger.LogWarning("⚠️ TenantConnection not configured, cannot sync to tenant");
            return;
        }

        _logger.LogInformation("🔄 Syncing data from GlobalDB to TenantDB...");

        // Create source context (GlobalDB)
        var sourceOptionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        sourceOptionsBuilder.UseSqlServer(globalConnectionString);
        var migrationTenantAccessor = new TenantContextAccessor 
        { 
            TenantContext = new TenantContext("MIGRATION", "migration-user", false) 
        };
        await using var sourceContext = new ApplicationDbContext(sourceOptionsBuilder.Options, migrationTenantAccessor);

        // Create target context (TenantDB)
        var targetOptionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        targetOptionsBuilder.UseSqlServer(tenantConnectionString);
        await using var targetContext = new ApplicationDbContext(targetOptionsBuilder.Options, migrationTenantAccessor);

        // Note: Category and Product entities are currently excluded from the model (modelBuilder.Ignore)
        // Data sync will be enabled once these entities are included in migrations
        _logger.LogInformation("⏭️ Skipping entity sync - Product and Category are excluded from model");

        // Seed SharedMetadata tables to TenantDB if enabled
        var enableSharedMetadata = _configuration.GetValue<bool>("Migration:EnableSharedMetadata", false);
        if (enableSharedMetadata)
        {
            await SeedSharedMetadataAsync(tenantConnectionString);
        }
        else
        {
            _logger.LogInformation("⏭️ Skipping SharedMetadata seeding (EnableSharedMetadata = false)");
        }

        _logger.LogInformation("✅ Data sync from GlobalDB to TenantDB completed");
    }

    /// <summary>
    /// Seed SharedMetadata tables (QCmetric Quality Management reference data)
    /// Uses BusinessShared.Entities.SharedMetadataSeeder to populate lookup tables
    /// </summary>
    private async Task SeedSharedMetadataAsync(string connectionString)
    {
        try
        {
            _logger.LogInformation("🌱 Seeding SharedMetadata tables (QCmetric Quality Management reference data)...");

            var optionsBuilder = new DbContextOptionsBuilder<SharedMetadataDbContext>();
            optionsBuilder.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
                sqlOptions.CommandTimeout(120);
            });

            await using var sharedMetadataContext = new SharedMetadataDbContext(optionsBuilder.Options);

            // Use the SharedMetadataSeeder from BusinessShared
            var seeder = new SharedMetadataSeeder(_logger);
            await seeder.SeedAsync(sharedMetadataContext);

            _logger.LogInformation("✅ SharedMetadata seeding completed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to seed SharedMetadata tables: {Error}", ex.Message);
            // Don't throw - SharedMetadata seeding failure shouldn't stop the application
        }
    }

    /// <summary>
    /// Get default Categories for seeding
    /// </summary>
    private List<Domain.Entities.Category> GetDefaultCategories()
    {
        var now = DateTime.UtcNow;
        return new List<Domain.Entities.Category>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Electronics",
                Description = "Electronic devices and accessories",
                IsActive = true,
                TenantId = "SYSTEM",
                PlantLocationId = string.Empty,
                CreatedAt = now,
                CreatedBy = "SYSTEM"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Clothing",
                Description = "Apparel and fashion items",
                IsActive = true,
                TenantId = "SYSTEM",
                PlantLocationId = string.Empty,
                CreatedAt = now,
                CreatedBy = "SYSTEM"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Home & Garden",
                Description = "Home improvement and garden supplies",
                IsActive = true,
                TenantId = "SYSTEM",
                PlantLocationId = string.Empty,
                CreatedAt = now,
                CreatedBy = "SYSTEM"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Health & Beauty",
                Description = "Health, wellness, and beauty products",
                IsActive = true,
                TenantId = "SYSTEM",
                PlantLocationId = string.Empty,
                CreatedAt = now,
                CreatedBy = "SYSTEM"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Sports & Outdoors",
                Description = "Sports equipment and outdoor gear",
                IsActive = true,
                TenantId = "SYSTEM",
                PlantLocationId = string.Empty,
                CreatedAt = now,
                CreatedBy = "SYSTEM"
            }
        };
    }

    /// <summary>
    /// Mask sensitive connection string information for logging
    /// </summary>
    private string MaskConnectionString(string connectionString)
    {
        if (string.IsNullOrEmpty(connectionString))
            return "[empty]";

        // Mask password
        var masked = System.Text.RegularExpressions.Regex.Replace(
            connectionString,
            @"(Password|Pwd)=([^;]*)",
            "$1=***",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        return masked;
    }
}
