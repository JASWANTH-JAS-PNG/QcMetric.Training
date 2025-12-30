namespace QcMetric.Training.Application.Common.Interfaces;

/// <summary>
/// Interface for dynamic database migration operations triggered via API
/// Supports migrating and seeding tenant databases dynamically
/// </summary>
public interface IDynamicDatabaseMigrationService
{
    /// <summary>
    /// Get the connection string for a specific tenant
    /// </summary>
    Task<string> GetTenantConnectionStringAsync(string tenantId, string? databaseNameOverride = null);

    /// <summary>
    /// Migrate a tenant's database (apply pending migrations)
    /// </summary>
    Task<DynamicMigrationResult> MigrateTenantDatabaseAsync(
        string tenantId,
        string? databaseNameOverride = null,
        bool failOnError = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Seed a tenant's database (sync data from global database)
    /// </summary>
    Task<DynamicSeedingResult> SeedTenantDatabaseAsync(
        string tenantId,
        string? databaseNameOverride = null,
        bool syncFromGlobal = true,
        bool failOnError = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Migrate and seed a tenant's database in one operation
    /// </summary>
    Task<DynamicOperationResult> MigrateAndSeedTenantAsync(
        string tenantId,
        string? databaseNameOverride = null,
        bool syncFromGlobal = true,
        bool failOnError = false,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Execute migration and seeding with config-style parameters
    /// Matches the startup configuration pattern
    /// </summary>
    Task<DynamicOperationResult> ExecuteMigrationAndSeedingAsync(
        string tenantId,
        string databaseName,
        bool enableAutoMigration,
        bool enableSeeding,
        bool seedGlobalDb,
        bool syncGlobalDbSeed,
        bool failOnError,
        CancellationToken cancellationToken = default);
}

#region Result Classes

/// <summary>
/// Result of a dynamic migration operation
/// </summary>
public class DynamicMigrationResult
{
    public string TenantId { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? Error { get; set; }
    public int MigrationsApplied { get; set; }
    public List<string> AppliedMigrations { get; set; } = new();
    public DateTime StartedAt { get; set; }
    public DateTime CompletedAt { get; set; }
    public TimeSpan Duration => CompletedAt - StartedAt;
}

/// <summary>
/// Result of a dynamic seeding operation
/// </summary>
public class DynamicSeedingResult
{
    public string TenantId { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? Error { get; set; }
    public int RecordsSeeded { get; set; }
    public List<string> SeededTables { get; set; } = new();
    public DateTime StartedAt { get; set; }
    public DateTime CompletedAt { get; set; }
    public TimeSpan Duration => CompletedAt - StartedAt;
}

/// <summary>
/// Result of a combined migration and seeding operation
/// </summary>
public class DynamicOperationResult
{
    public string TenantId { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? Error { get; set; }
    public DynamicMigrationResult? MigrationResult { get; set; }
    public DynamicSeedingResult? SeedingResult { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime CompletedAt { get; set; }
    public TimeSpan Duration => CompletedAt - StartedAt;
}

#endregion
