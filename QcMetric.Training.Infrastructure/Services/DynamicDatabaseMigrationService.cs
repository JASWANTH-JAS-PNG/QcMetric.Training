using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Platform.Security.Context;
using System.Text.RegularExpressions;

namespace QcMetric.Training.Infrastructure.Services;

/// <summary>
/// Dynamic database migration service for tenant-specific database operations via API.
/// Supports creating, migrating, and seeding tenant databases dynamically.
/// </summary>
public class DynamicDatabaseMigrationService : IDynamicDatabaseMigrationService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<DynamicDatabaseMigrationService> _logger;
    private readonly ITenantContextAccessor _tenantAccessor;
    private readonly DatabaseMigrationService _databaseMigrationService;

    public DynamicDatabaseMigrationService(
        IConfiguration configuration,
        ILogger<DynamicDatabaseMigrationService> logger,
        ITenantContextAccessor tenantAccessor,
        DatabaseMigrationService databaseMigrationService)
    {
        _configuration = configuration;
        _logger = logger;
        _tenantAccessor = tenantAccessor;
        _databaseMigrationService = databaseMigrationService;
    }

    /// <inheritdoc/>
    public async Task<string> GetTenantConnectionStringAsync(string tenantId, string? databaseNameOverride = null)
    {
        var baseConnectionString = _configuration.GetConnectionString("TenantConnection");
        if (string.IsNullOrEmpty(baseConnectionString))
        {
            throw new InvalidOperationException("TenantConnection not found in configuration");
        }

        // Determine the database name
        string databaseName;
        if (!string.IsNullOrEmpty(databaseNameOverride))
        {
            databaseName = databaseNameOverride;
        }
        else
        {
            // Try to get displayname from tenant context
            var tenantContext = _tenantAccessor.TenantContext;
            if (tenantContext?.AdditionalClaims != null && 
                tenantContext.AdditionalClaims.TryGetValue("displayname", out var displayName) && 
                !string.IsNullOrWhiteSpace(displayName))
            {
                // Normalize displayName to a safe database identifier
                var safeName = string.Concat(displayName.Where(c => !char.IsWhiteSpace(c)))
                    .Replace("/", "_")
                    .Replace("\\", "_");
                databaseName = $"t_{safeName}";
                _logger.LogInformation("Using display name from tenant context: {DisplayName} -> {DatabaseName}", 
                    displayName, databaseName);
            }
            else
            {
                // Fallback to tenantId-based naming
                databaseName = $"t_{tenantId}";
                _logger.LogWarning("Display name not found, using tenantId as fallback: {DatabaseName}", databaseName);
            }
        }

        // Replace database name in connection string
        var connectionString = ReplaceDatabaseName(baseConnectionString, databaseName);

        _logger.LogInformation("Generated connection string for tenant {TenantId} with database {DatabaseName}",
            tenantId, databaseName);

        return connectionString;
    }

    /// <inheritdoc/>
    public async Task<DynamicMigrationResult> MigrateTenantDatabaseAsync(
        string tenantId,
        string? databaseNameOverride = null,
        bool failOnError = false,
        CancellationToken cancellationToken = default)
    {
        var result = new DynamicMigrationResult
        {
            TenantId = tenantId,
            StartedAt = DateTime.UtcNow
        };

        try
        {
            var connectionString = await GetTenantConnectionStringAsync(tenantId, databaseNameOverride);
            result.DatabaseName = ExtractDatabaseName(connectionString);

            _logger.LogInformation("🔄 Starting migration for tenant {TenantId}, database {DatabaseName}",
                tenantId, result.DatabaseName);

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
                sqlOptions.CommandTimeout(120);
                sqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
            });

            var migrationTenantAccessor = new TenantContextAccessor
            {
                TenantContext = new TenantContext(tenantId, "migration-api", true)
            };
            await using var dbContext = new ApplicationDbContext(optionsBuilder.Options, migrationTenantAccessor);

            // Ensure database exists
            await dbContext.Database.EnsureCreatedAsync(cancellationToken);

            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync(cancellationToken);
            var pendingList = pendingMigrations.ToList();

            if (pendingList.Any())
            {
                _logger.LogInformation("🔄 Applying {Count} pending migrations...", pendingList.Count);
                
                await dbContext.Database.MigrateAsync(cancellationToken);
                
                result.MigrationsApplied = pendingList.Count;
                result.AppliedMigrations = pendingList;
                
                _logger.LogInformation("✅ Applied {Count} migrations successfully", pendingList.Count);
            }
            else
            {
                _logger.LogInformation("✅ Database is up to date - no pending migrations");
            }

            result.Success = true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Migration failed for tenant {TenantId}: {Error}", tenantId, ex.Message);
            result.Success = false;
            result.Error = ex.Message;

            if (failOnError)
            {
                throw;
            }
        }
        finally
        {
            result.CompletedAt = DateTime.UtcNow;
        }

        return result;
    }

    /// <inheritdoc/>
    public async Task<DynamicSeedingResult> SeedTenantDatabaseAsync(
        string tenantId,
        string? databaseNameOverride = null,
        bool syncFromGlobal = true,
        bool failOnError = false,
        CancellationToken cancellationToken = default)
    {
        var result = new DynamicSeedingResult
        {
            TenantId = tenantId,
            StartedAt = DateTime.UtcNow
        };

        try
        {
            var connectionString = await GetTenantConnectionStringAsync(tenantId, databaseNameOverride);
            result.DatabaseName = ExtractDatabaseName(connectionString);

            _logger.LogInformation("🌱 Starting seeding for tenant {TenantId}, database {DatabaseName}",
                tenantId, result.DatabaseName);

            if (syncFromGlobal)
            {
                var syncResult = await SyncFromGlobalAsync(connectionString, tenantId, cancellationToken);
                result.RecordsSeeded = syncResult.RecordsSeeded;
                result.SeededTables = syncResult.Tables;
            }

            result.Success = true;
            _logger.LogInformation("✅ Seeding completed for tenant {TenantId}", tenantId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Seeding failed for tenant {TenantId}: {Error}", tenantId, ex.Message);
            result.Success = false;
            result.Error = ex.Message;

            if (failOnError)
            {
                throw;
            }
        }
        finally
        {
            result.CompletedAt = DateTime.UtcNow;
        }

        return result;
    }

    /// <inheritdoc/>
    public async Task<DynamicOperationResult> MigrateAndSeedTenantAsync(
        string tenantId,
        string? databaseNameOverride = null,
        bool syncFromGlobal = true,
        bool failOnError = false,
        CancellationToken cancellationToken = default)
    {
        var result = new DynamicOperationResult
        {
            TenantId = tenantId,
            StartedAt = DateTime.UtcNow
        };

        try
        {
            // Step 1: Migrate
            var migrationResult = await MigrateTenantDatabaseAsync(
                tenantId, databaseNameOverride, failOnError, cancellationToken);
            result.MigrationResult = migrationResult;
            result.DatabaseName = migrationResult.DatabaseName;

            if (!migrationResult.Success && failOnError)
            {
                result.Success = false;
                result.Error = migrationResult.Error;
                return result;
            }

            // Step 2: Seed
            var seedingResult = await SeedTenantDatabaseAsync(
                tenantId, databaseNameOverride, syncFromGlobal, failOnError, cancellationToken);
            result.SeedingResult = seedingResult;

            result.Success = migrationResult.Success && seedingResult.Success;
            if (!result.Success)
            {
                result.Error = migrationResult.Error ?? seedingResult.Error;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ MigrateAndSeed failed for tenant {TenantId}: {Error}", tenantId, ex.Message);
            result.Success = false;
            result.Error = ex.Message;

            if (failOnError)
            {
                throw;
            }
        }
        finally
        {
            result.CompletedAt = DateTime.UtcNow;
        }

        return result;
    }

    /// <inheritdoc/>
    public async Task<DynamicOperationResult> ExecuteMigrationAndSeedingAsync(
        string tenantId,
        string databaseName,
        bool enableAutoMigration,
        bool enableSeeding,
        bool seedGlobalDb,
        bool syncGlobalDbSeed,
        bool failOnError,
        CancellationToken cancellationToken = default)
    {
        var result = new DynamicOperationResult
        {
            TenantId = tenantId,
            DatabaseName = databaseName,
            StartedAt = DateTime.UtcNow
        };

        try
        {
            _logger.LogInformation("🔄 Executing migration and seeding for tenant {TenantId}, database {DatabaseName}",
                tenantId, databaseName);

            var connectionString = await GetTenantConnectionStringAsync(tenantId, databaseName);

            // Delegate to DatabaseMigrationService with the tenant connection string
            await _databaseMigrationService.ExecuteMigrationAndSeedingAsync(
                enableAutoMigration: enableAutoMigration,
                enableSeeding: enableSeeding,
                seedGlobalDb: seedGlobalDb,
                syncGlobalDbSeed: syncGlobalDbSeed,
                failOnError: failOnError,
                tenantConnectionStringOverride: connectionString);

            result.Success = true;
            _logger.LogInformation("✅ Migration and seeding completed for tenant {TenantId}", tenantId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ ExecuteMigrationAndSeeding failed for tenant {TenantId}: {Error}", 
                tenantId, ex.Message);
            result.Success = false;
            result.Error = ex.Message;

            if (failOnError)
            {
                throw;
            }
        }
        finally
        {
            result.CompletedAt = DateTime.UtcNow;
        }

        return result;
    }

    #region Private Helper Methods

    private async Task<SeedOperationResult> SyncFromGlobalAsync(
        string targetConnectionString,
        string tenantId,
        CancellationToken cancellationToken)
    {
        var result = new SeedOperationResult();

        var globalConnectionString = _configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrEmpty(globalConnectionString))
        {
            _logger.LogWarning("⚠️ DefaultConnection not configured, cannot sync from global");
            result.Success = false;
            result.Error = "DefaultConnection not configured";
            return result;
        }

        // Create source context (GlobalDB)
        var sourceOptionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        sourceOptionsBuilder.UseSqlServer(globalConnectionString);
        var migrationAccessor = new TenantContextAccessor
        {
            TenantContext = new TenantContext(tenantId, "migration-api", true)
        };
        await using var sourceContext = new ApplicationDbContext(sourceOptionsBuilder.Options, migrationAccessor);

        // Create target context (TenantDB)
        var targetOptionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        targetOptionsBuilder.UseSqlServer(targetConnectionString);
        await using var targetContext = new ApplicationDbContext(targetOptionsBuilder.Options, migrationAccessor);

        var recordsSeeded = 0;
        var tables = new List<string>();

        // Sync Categories
        var sourceCategories = await sourceContext.Categories.IgnoreQueryFilters().ToListAsync(cancellationToken);
        if (sourceCategories.Any())
        {
            var existingNames = await targetContext.Categories
                .IgnoreQueryFilters()
                .Select(t => t.Name)
                .ToListAsync(cancellationToken);

            var newCategories = sourceCategories
                .Where(s => !existingNames.Contains(s.Name))
                .Select(s => new Domain.Entities.Category
                {
                    Id = Guid.NewGuid(),
                    Name = s.Name,
                    Description = s.Description,
                    IsActive = s.IsActive,
                    TenantId = tenantId,
                    PlantLocationId = string.Empty,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "SYNC"
                })
                .ToList();

            if (newCategories.Any())
            {
                await targetContext.Categories.AddRangeAsync(newCategories, cancellationToken);
                recordsSeeded += newCategories.Count;
                tables.Add($"Categories ({newCategories.Count})");
                _logger.LogInformation("📝 Synced {Count} Categories", newCategories.Count);
            }
        }

        if (recordsSeeded > 0)
        {
            await targetContext.SaveChangesAsync(cancellationToken);
        }

        result.Success = true;
        result.RecordsSeeded = recordsSeeded;
        result.Tables = tables;

        return result;
    }

    private string ReplaceDatabaseName(string connectionString, string newDatabaseName)
    {
        return Regex.Replace(
            connectionString,
            @"(Database|Initial Catalog)=([^;]*)",
            $"$1={newDatabaseName}",
            RegexOptions.IgnoreCase);
    }

    private string ExtractDatabaseName(string connectionString)
    {
        var match = Regex.Match(connectionString, @"(Database|Initial Catalog)=([^;]*)", RegexOptions.IgnoreCase);
        return match.Success ? match.Groups[2].Value : "Unknown";
    }

    private string MaskConnectionString(string connectionString)
    {
        if (string.IsNullOrEmpty(connectionString))
            return "[empty]";

        return Regex.Replace(
            connectionString,
            @"(Password|Pwd)=([^;]*)",
            "$1=***",
            RegexOptions.IgnoreCase);
    }

    #endregion
}

#region Internal Helper Classes

internal class SeedOperationResult
{
    public bool Success { get; set; }
    public string Error { get; set; } = string.Empty;
    public int RecordsSeeded { get; set; }
    public List<string> Tables { get; set; } = new();
}

#endregion
