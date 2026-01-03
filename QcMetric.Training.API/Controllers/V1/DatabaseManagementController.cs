using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Infrastructure.Data;

namespace QcMetric.Training.API.Controllers.V1;

/// <summary>
/// Controller for database management operations (migrations, seeding, sync)
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize] // Requires authentication
public class DatabaseManagementController : ControllerBase
{
    private readonly IDynamicDatabaseMigrationService _dynamicMigrationService;
    private readonly DatabaseMigrationService _migrationService;
    private readonly ILogger<DatabaseManagementController> _logger;
    private readonly IConfiguration _configuration;

    public DatabaseManagementController(
        IDynamicDatabaseMigrationService dynamicMigrationService,
        DatabaseMigrationService migrationService,
        ILogger<DatabaseManagementController> logger,
        IConfiguration configuration)
    {
        _dynamicMigrationService = dynamicMigrationService;
        _migrationService = migrationService;
        _logger = logger;
        _configuration = configuration;
    }

    /// <summary>
    /// Get the current migration configuration
    /// </summary>
    [HttpGet("config")]
    public ActionResult<MigrationConfigResponse> GetMigrationConfig()
    {
        var config = new MigrationConfigResponse
        {
            EnableAutoMigration = _configuration.GetValue<bool>("Migration:EnableAutoMigration", false),
            EnableSeeding = _configuration.GetValue<bool>("Migration:EnableSeeding", false),
            SeedGlobalDb = _configuration.GetValue<bool>("Migration:SeedGlobalDb", false),
            SyncGlobalDbSeed = _configuration.GetValue<bool>("Migration:SyncGlobalDbSeed", false),
            FailOnError = _configuration.GetValue<bool>("Migration:FailOnError", false),
            HasDefaultConnection = !string.IsNullOrEmpty(_configuration.GetConnectionString("DefaultConnection")),
            HasTenantConnection = !string.IsNullOrEmpty(_configuration.GetConnectionString("TenantConnection")),
            HasGlobalConnection = !string.IsNullOrEmpty(_configuration.GetConnectionString("GlobalConnection"))
        };

        return Ok(config);
    }

    /// <summary>
    /// Run migrations on the DefaultConnection (Global DB)
    /// Uses the startup migration service
    /// </summary>
    [HttpPost("migrate/global")]
    public async Task<ActionResult<MigrationResultResponse>> MigrateGlobalDatabase(
        [FromQuery] bool failOnError = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🔄 API: Starting global database migration");

            await _migrationService.ExecuteMigrationAndSeedingAsync(
                enableAutoMigration: true,
                enableSeeding: false,
                seedGlobalDb: true,
                syncGlobalDbSeed: false,
                failOnError: failOnError);

            return Ok(new MigrationResultResponse
            {
                Success = true,
                Message = "Global database migration completed successfully",
                Timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ API: Global database migration failed");
            return StatusCode(500, new MigrationResultResponse
            {
                Success = false,
                Message = "Global database migration failed",
                Error = ex.Message,
                Timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// Seed default data to the GlobalDB
    /// </summary>
    [HttpPost("seed/global")]
    public async Task<ActionResult<MigrationResultResponse>> SeedGlobalDatabase(
        [FromQuery] bool failOnError = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🌱 API: Starting global database seeding");

            await _migrationService.ExecuteMigrationAndSeedingAsync(
                enableAutoMigration: false,
                enableSeeding: true,
                seedGlobalDb: true,
                syncGlobalDbSeed: false,
                failOnError: failOnError);

            return Ok(new MigrationResultResponse
            {
                Success = true,
                Message = "Global database seeding completed successfully",
                Timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ API: Global database seeding failed");
            return StatusCode(500, new MigrationResultResponse
            {
                Success = false,
                Message = "Global database seeding failed",
                Error = ex.Message,
                Timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// Migrate a tenant-specific database
    /// </summary>
    [HttpPost("migrate/tenant/{tenantId}")]
    public async Task<ActionResult<DynamicMigrationResult>> MigrateTenantDatabase(
        string tenantId,
        [FromQuery] string? databaseName = null,
        [FromQuery] bool failOnError = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🔄 API: Starting tenant database migration for {TenantId}", tenantId);

            var result = await _dynamicMigrationService.MigrateTenantDatabaseAsync(
                tenantId, databaseName, failOnError, cancellationToken);

            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return StatusCode(500, result);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ API: Tenant database migration failed for {TenantId}", tenantId);
            return StatusCode(500, new DynamicMigrationResult
            {
                TenantId = tenantId,
                Success = false,
                Error = ex.Message,
                StartedAt = DateTime.UtcNow,
                CompletedAt = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// Seed a tenant-specific database (sync from GlobalDB)
    /// </summary>
    [HttpPost("seed/tenant/{tenantId}")]
    public async Task<ActionResult<DynamicSeedingResult>> SeedTenantDatabase(
        string tenantId,
        [FromQuery] string? databaseName = null,
        [FromQuery] bool syncFromGlobal = true,
        [FromQuery] bool failOnError = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🌱 API: Starting tenant database seeding for {TenantId}", tenantId);

            var result = await _dynamicMigrationService.SeedTenantDatabaseAsync(
                tenantId, databaseName, syncFromGlobal, failOnError, cancellationToken);

            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return StatusCode(500, result);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ API: Tenant database seeding failed for {TenantId}", tenantId);
            return StatusCode(500, new DynamicSeedingResult
            {
                TenantId = tenantId,
                Success = false,
                Error = ex.Message,
                StartedAt = DateTime.UtcNow,
                CompletedAt = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// Migrate AND seed a tenant-specific database in one operation
    /// </summary>
    [HttpPost("setup/tenant/{tenantId}")]
    public async Task<ActionResult<DynamicOperationResult>> SetupTenantDatabase(
        string tenantId,
        [FromQuery] string? databaseName = null,
        [FromQuery] bool syncFromGlobal = true,
        [FromQuery] bool failOnError = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🔄 API: Starting tenant database setup for {TenantId}", tenantId);

            var result = await _dynamicMigrationService.MigrateAndSeedTenantAsync(
                tenantId, databaseName, syncFromGlobal, failOnError, cancellationToken);

            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return StatusCode(500, result);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ API: Tenant database setup failed for {TenantId}", tenantId);
            return StatusCode(500, new DynamicOperationResult
            {
                TenantId = tenantId,
                Success = false,
                Error = ex.Message,
                StartedAt = DateTime.UtcNow,
                CompletedAt = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// Execute migration and seeding with config-style parameters
    /// Matches the startup configuration pattern
    /// </summary>
    [HttpPost("execute")]
    public async Task<ActionResult<DynamicOperationResult>> ExecuteMigrationAndSeeding(
        [FromBody] ExecuteMigrationRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrEmpty(request.TenantId))
            {
                return BadRequest("TenantId is required");
            }

            _logger.LogInformation("🔄 API: Executing migration and seeding for {TenantId}", request.TenantId);

            var result = await _dynamicMigrationService.ExecuteMigrationAndSeedingAsync(
                request.TenantId,
                request.DatabaseName ?? string.Empty,
                request.EnableAutoMigration,
                request.EnableSeeding,
                request.SeedGlobalDb,
                request.SyncGlobalDbSeed,
                request.FailOnError,
                cancellationToken);

            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return StatusCode(500, result);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ API: ExecuteMigrationAndSeeding failed for {TenantId}", request.TenantId);
            return StatusCode(500, new DynamicOperationResult
            {
                TenantId = request.TenantId,
                Success = false,
                Error = ex.Message,
                StartedAt = DateTime.UtcNow,
                CompletedAt = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// Sync data from GlobalDB to TenantDB
    /// </summary>
    [HttpPost("sync/{tenantId}")]
    public async Task<ActionResult<MigrationResultResponse>> SyncFromGlobal(
        string tenantId,
        [FromQuery] string? databaseName = null,
        [FromQuery] bool failOnError = false,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("🔄 API: Starting sync from GlobalDB to TenantDB for {TenantId}", tenantId);

            var result = await _dynamicMigrationService.SeedTenantDatabaseAsync(
                tenantId, databaseName, syncFromGlobal: true, failOnError, cancellationToken);

            return Ok(new MigrationResultResponse
            {
                Success = result.Success,
                Message = result.Success 
                    ? $"Sync completed. Seeded {result.RecordsSeeded} records to tables: {string.Join(", ", result.SeededTables)}"
                    : "Sync failed",
                Error = result.Error,
                Timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ API: Sync failed for {TenantId}", tenantId);
            return StatusCode(500, new MigrationResultResponse
            {
                Success = false,
                Message = "Sync failed",
                Error = ex.Message,
                Timestamp = DateTime.UtcNow
            });
        }
    }

    /// <summary>
    /// Migrate AND seed a tenant database (body-driven request, value response)
    /// Mirrors the Communication service implementation and accepts the full migration payload.
    /// </summary>
    [HttpPost("migrate-and-seed")]
    [AllowAnonymous] // Allow Auth Service to call during tenant creation
    public async Task<ActionResult<MigrationResultResponse>> MigrateAndSeedTenant(
        [FromBody] MigrateAndSeedTenantRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "API: Migrate-and-seed requested: TenantId={TenantId}, Database={DatabaseName}, EnableAutoMigration={EnableAutoMigration}, EnableSeeding={EnableSeeding}, SeedGlobalDb={SeedGlobalDb}, SyncGlobalDbSeed={SyncGlobalDbSeed}, FailOnError={FailOnError}",
                request.TenantId, request.DatabaseName ?? "(auto-derived)", request.EnableAutoMigration, request.EnableSeeding, request.SeedGlobalDb, request.SyncGlobalDbSeed, request.FailOnError);

            if (string.IsNullOrWhiteSpace(request.TenantId))
            {
                return BadRequest(new MigrationResultResponse
                {
                    Success = false,
                    Message = "TenantId is required",
                    Timestamp = DateTime.UtcNow
                });
            }

            var result = await _dynamicMigrationService.ExecuteMigrationAndSeedingAsync(
                request.TenantId,
                request.DatabaseName ?? $"t_{request.TenantId}",
                request.EnableAutoMigration,
                request.EnableSeeding,
                request.SeedGlobalDb,
                request.SyncGlobalDbSeed,
                request.FailOnError,
                cancellationToken);

            if (result.Success)
            {
                return Ok(new MigrationResultResponse
                {
                    Success = true,
                    Message = "Migration and seeding completed",
                    Timestamp = DateTime.UtcNow
                });
            }
            else
            {
                return StatusCode(500, new MigrationResultResponse
                {
                    Success = false,
                    Message = result.Error ?? "Operation failed",
                    Error = result.Error,
                    Timestamp = DateTime.UtcNow
                });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "API: Migrate-and-seed failed for tenant {TenantId}", request.TenantId);

            return StatusCode(500, new MigrationResultResponse
            {
                Success = false,
                Message = $"Operation failed: {ex.Message}",
                Error = ex.Message,
                Timestamp = DateTime.UtcNow
            });
        }
    }
}

#region Request/Response Models

public class MigrationConfigResponse
{
    public string? DatabaseName { get; set; }
    public bool EnableAutoMigration { get; set; } = true;
    public bool EnableSeeding { get; set; } = true;
    public bool SeedGlobalDb { get; set; } = false;
    public bool SyncGlobalDbSeed { get; set; } = true;
    public bool FailOnError { get; set; } = false;
    public bool HasDefaultConnection { get; set; }
    public bool HasTenantConnection { get; set; }
    public bool HasGlobalConnection { get; set; }
}

public class MigrateAndSeedTenantRequest
{
    public string TenantId { get; set; } = string.Empty;
    public string? DatabaseName { get; set; }
    public bool EnableAutoMigration { get; set; } = true;
    public bool EnableSeeding { get; set; } = false;
    public bool SeedGlobalDb { get; set; } = true;
    public bool SyncGlobalDbSeed { get; set; } = false;
    public bool FailOnError { get; set; } = true;
}

public class MigrationResultResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Error { get; set; }
    public DateTime Timestamp { get; set; }
}

public class ExecuteMigrationRequest
{
    public string TenantId { get; set; } = string.Empty;
    public string? DatabaseName { get; set; }
    public bool EnableAutoMigration { get; set; } = true;
    public bool EnableSeeding { get; set; } = true;
    public bool SeedGlobalDb { get; set; } = false;
    public bool SyncGlobalDbSeed { get; set; } = true;
    public bool FailOnError { get; set; } = false;
}

#endregion
