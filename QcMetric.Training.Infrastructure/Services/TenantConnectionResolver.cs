using System.Data;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Platform.Security.Context;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace QcMetric.Training.Infrastructure.Services;

/// <summary>
/// Resolves tenant-specific database connection strings based on TenantContext.
/// Uses the pattern: TenantConnection with database name replaced by t_{DisplayName}
/// </summary>
public class TenantConnectionResolver : ITenantConnectionResolver
{
    private readonly IConfiguration _configuration;
    private readonly ITenantContextAccessor _tenantContextAccessor;
    private readonly ILogger<TenantConnectionResolver> _logger;
    private readonly string _tenantConnectionTemplate;
    private readonly string _globalConnectionString;

    private const string TenantDatabasePrefix = "t_";
    private const string TenantConnectionKey = "TenantConnection";
    private const string GlobalConnectionKey = "GlobalConnection";

    public TenantConnectionResolver(
        IConfiguration configuration,
        ITenantContextAccessor tenantContextAccessor,
        ILogger<TenantConnectionResolver> logger)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _tenantContextAccessor = tenantContextAccessor ?? throw new ArgumentNullException(nameof(tenantContextAccessor));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        _tenantConnectionTemplate = _configuration.GetConnectionString(TenantConnectionKey)
            ?? throw new InvalidOperationException($"Connection string '{TenantConnectionKey}' is not configured.");

        _globalConnectionString = _configuration.GetConnectionString(GlobalConnectionKey)
            ?? throw new InvalidOperationException($"Connection string '{GlobalConnectionKey}' is not configured.");
    }

    /// <inheritdoc />
    public string GetTenantConnectionString()
    {
        var tenantContext = _tenantContextAccessor.TenantContext;

        if (tenantContext == null)
        {
            _logger.LogWarning("Tenant context is not available. Cannot resolve tenant connection string.");
            throw new InvalidOperationException("Tenant context is not available. Ensure the request has valid tenant information.");
        }

        if (string.IsNullOrWhiteSpace(tenantContext.DisplayName))
        {
            _logger.LogWarning("Tenant DisplayName is null or empty for TenantId: {TenantId}", tenantContext.TenantId);
            throw new InvalidOperationException("Tenant DisplayName is required to resolve tenant connection string.");
        }

        return GetTenantConnectionString(tenantContext.DisplayName);
    }

    /// <inheritdoc />
    public string GetTenantConnectionString(string displayName)
    {
        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("Display name cannot be null or empty.", nameof(displayName));
        }

        var tenantDatabaseName = $"{TenantDatabasePrefix}{SanitizeDisplayName(displayName)}";
        var connectionString = ReplaceDatabaseName(_tenantConnectionTemplate, tenantDatabaseName);

        _logger.LogDebug("Resolved tenant connection for '{DisplayName}' to database '{DatabaseName}'", 
            displayName, tenantDatabaseName);

        return connectionString;
    }

    /// <inheritdoc />
    public async Task<IDbConnection> CreateConnectionAsync()
    {
        var connectionString = GetTenantConnectionString();
        return await CreateAndOpenConnectionAsync(connectionString);
    }

    /// <inheritdoc />
    public async Task<IDbConnection> CreateConnectionAsync(string displayName)
    {
        var connectionString = GetTenantConnectionString(displayName);
        return await CreateAndOpenConnectionAsync(connectionString);
    }

    /// <inheritdoc />
    public string GetGlobalConnectionString()
    {
        return _globalConnectionString;
    }

    /// <inheritdoc />
    public async Task<IDbConnection> CreateGlobalConnectionAsync()
    {
        return await CreateAndOpenConnectionAsync(_globalConnectionString);
    }

    /// <summary>
    /// Replaces the database name in a connection string with the specified database name.
    /// </summary>
    private static string ReplaceDatabaseName(string connectionString, string databaseName)
    {
        var builder = new SqlConnectionStringBuilder(connectionString)
        {
            InitialCatalog = databaseName
        };
        return builder.ConnectionString;
    }

    /// <summary>
    /// Sanitizes the display name to create a valid database name.
    /// Removes or replaces characters that are invalid in SQL Server database names.
    /// </summary>
    private static string SanitizeDisplayName(string displayName)
    {
        // Remove any characters that are invalid for SQL Server database names
        // Valid: alphanumeric, underscore, hyphen
        var sanitized = new string(displayName
            .Where(c => char.IsLetterOrDigit(c) || c == '_' || c == '-')
            .ToArray());

        // Ensure it doesn't start with a number (SQL Server restriction)
        if (sanitized.Length > 0 && char.IsDigit(sanitized[0]))
        {
            sanitized = "_" + sanitized;
        }

        return sanitized;
    }

    /// <summary>
    /// Creates and opens a SQL connection asynchronously.
    /// </summary>
    private async Task<IDbConnection> CreateAndOpenConnectionAsync(string connectionString)
    {
        var connection = new SqlConnection(connectionString);
        
        try
        {
            await connection.OpenAsync();
            _logger.LogDebug("Successfully opened connection to database: {Database}", connection.Database);
            return connection;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to open connection to database: {Database}", connection.Database);
            await connection.DisposeAsync();
            throw;
        }
    }
}
