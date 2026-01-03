using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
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

            // Migrate TenantDB (TenantConnection) - SYNC from Global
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
                    // Use safe sync methods instead of direct migration
                    await SyncMigrationsFromGlobalToTenantAsync(tenantConnectionString);
                    
                    // Also sync SharedMetadataDbContext tables if enabled
                    var enableSharedMetadata = _configuration.GetValue<bool>("Migration:EnableSharedMetadata", false);
                    if (enableSharedMetadata)
                    {
                        await SyncSharedMetadataMigrationsFromGlobalToTenantAsync(tenantConnectionString);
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

    /// <summary>
    /// Sync migrations from global database to tenant database safely.
    /// Only applies migrations that have already been tested in the global database.
    /// </summary>
    public async Task SyncMigrationsFromGlobalToTenantAsync(string tenantConnectionString)
    {
        _logger.LogInformation("🔄 Starting migration sync from global to tenant database...");

        try
        {
            // Get global connection string
            var globalConnectionString = _configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(globalConnectionString))
            {
                throw new InvalidOperationException("DefaultConnection (global) is not configured");
            }

            // Get applied migrations from global database
            var globalAppliedMigrations = await GetAppliedMigrationsAsync(globalConnectionString, "Global");
            _logger.LogInformation("📊 Global database has {Count} applied migrations", globalAppliedMigrations.Count);

            // Get applied migrations from tenant database
            var tenantAppliedMigrations = await GetAppliedMigrationsAsync(tenantConnectionString, "Tenant");
            _logger.LogInformation("📊 Tenant database has {Count} applied migrations", tenantAppliedMigrations.Count);

            // Find migrations that are applied in global but not in tenant
            var migrationsToApply = globalAppliedMigrations.Except(tenantAppliedMigrations).ToList();
            _logger.LogInformation("🎯 Found {Count} migration(s) to sync to tenant", migrationsToApply.Count);

            if (migrationsToApply.Any())
            {
                // Apply migrations to tenant database
                await ApplySpecificMigrationsAsync(tenantConnectionString, migrationsToApply, "Tenant");
                _logger.LogInformation("✅ Successfully synced {Count} migration(s) to tenant database", migrationsToApply.Count);
            }
            else
            {
                _logger.LogInformation("✅ Tenant database is already in sync with global database");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to sync migrations from global to tenant: {Error}", ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Sync SharedMetadata migrations from global database to tenant database safely.
    /// Only applies migrations that have already been tested in the global database.
    /// </summary>
    public async Task SyncSharedMetadataMigrationsFromGlobalToTenantAsync(string tenantConnectionString)
    {
        _logger.LogInformation("🔄 Starting SharedMetadata migration sync from global to tenant database...");

        try
        {
            // Get global connection string
            var globalConnectionString = _configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrEmpty(globalConnectionString))
            {
                throw new InvalidOperationException("DefaultConnection (global) is not configured");
            }

            // Get applied migrations from global SharedMetadata database
            var globalAppliedMigrations = await GetAppliedSharedMetadataMigrationsAsync(globalConnectionString, "Global");
            _logger.LogInformation("📊 Global SharedMetadata database has {Count} applied migrations", globalAppliedMigrations.Count);

            // Get applied migrations from tenant SharedMetadata database
            var tenantAppliedMigrations = await GetAppliedSharedMetadataMigrationsAsync(tenantConnectionString, "Tenant");
            _logger.LogInformation("📊 Tenant SharedMetadata database has {Count} applied migrations", tenantAppliedMigrations.Count);

            // Find migrations that are applied in global but not in tenant
            var migrationsToApply = globalAppliedMigrations.Except(tenantAppliedMigrations).ToList();
            _logger.LogInformation("🎯 Found {Count} SharedMetadata migration(s) to sync to tenant", migrationsToApply.Count);

            if (migrationsToApply.Any())
            {
                // Apply migrations to tenant SharedMetadata database
                await ApplySpecificSharedMetadataMigrationsAsync(tenantConnectionString, migrationsToApply, "Tenant");
                _logger.LogInformation("✅ Successfully synced {Count} SharedMetadata migration(s) to tenant database", migrationsToApply.Count);
            }
            else
            {
                _logger.LogInformation("✅ Tenant SharedMetadata database is already in sync with global database");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Failed to sync SharedMetadata migrations from global to tenant: {Error}", ex.Message);
            throw;
        }
    }

    /// <summary>
    /// Get applied migrations from ApplicationDbContext
    /// </summary>
    private async Task<List<string>> GetAppliedMigrationsAsync(string connectionString, string contextType)
    {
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
        return appliedMigrations.ToList();
    }

    /// <summary>
    /// Get applied migrations from SharedMetadataDbContext
    /// </summary>
    private async Task<List<string>> GetAppliedSharedMetadataMigrationsAsync(string connectionString, string contextType)
    {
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
        return appliedMigrations.ToList();
    }

    /// <summary>
    /// Apply specific migrations to ApplicationDbContext
    /// </summary>
    private async Task ApplySpecificMigrationsAsync(string connectionString, List<string> migrationNames, string contextType)
    {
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

        // Get the migrator service
        var migrator = dbContext.GetInfrastructure().GetRequiredService<IMigrator>();

        foreach (var migrationName in migrationNames)
        {
            _logger.LogInformation("📝 Applying migration {Migration} to {ContextType} database", migrationName, contextType);
            await migrator.MigrateAsync(migrationName);
        }
    }

    /// <summary>
    /// Apply specific migrations to SharedMetadataDbContext
    /// </summary>
    private async Task ApplySpecificSharedMetadataMigrationsAsync(string connectionString, List<string> migrationNames, string contextType)
    {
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

        // Get the migrator service
        var migrator = dbContext.GetInfrastructure().GetRequiredService<IMigrator>();

        foreach (var migrationName in migrationNames)
        {
            _logger.LogInformation("📝 Applying SharedMetadata migration {Migration} to {ContextType} database", migrationName, contextType);
            await migrator.MigrateAsync(migrationName);
        }
    }
}
