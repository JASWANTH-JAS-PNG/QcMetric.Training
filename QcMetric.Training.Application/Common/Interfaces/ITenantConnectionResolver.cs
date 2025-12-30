using System.Data;

namespace QcMetric.Training.Application.Common.Interfaces;

/// <summary>
/// Interface for resolving tenant-specific database connection strings.
/// Provides dynamic connection string resolution based on the current tenant context.
/// </summary>
public interface ITenantConnectionResolver
{
    /// <summary>
    /// Gets the connection string for the current tenant based on TenantContext.DisplayName.
    /// The database name is dynamically replaced with t_{DisplayName} pattern.
    /// </summary>
    /// <returns>Tenant-specific connection string</returns>
    /// <exception cref="InvalidOperationException">Thrown when tenant context is not available</exception>
    string GetTenantConnectionString();

    /// <summary>
    /// Gets the connection string for a specific tenant by display name.
    /// </summary>
    /// <param name="displayName">The tenant's display name (used for database naming)</param>
    /// <returns>Tenant-specific connection string</returns>
    string GetTenantConnectionString(string displayName);

    /// <summary>
    /// Creates a new SQL connection for the current tenant.
    /// </summary>
    /// <returns>An open IDbConnection to the tenant database</returns>
    Task<IDbConnection> CreateConnectionAsync();

    /// <summary>
    /// Creates a new SQL connection for a specific tenant.
    /// </summary>
    /// <param name="displayName">The tenant's display name</param>
    /// <returns>An open IDbConnection to the tenant database</returns>
    Task<IDbConnection> CreateConnectionAsync(string displayName);

    /// <summary>
    /// Gets the GlobalDB connection string (for reference data, cross-tenant operations).
    /// </summary>
    /// <returns>GlobalDB connection string</returns>
    string GetGlobalConnectionString();

    /// <summary>
    /// Creates a connection to the GlobalDB.
    /// </summary>
    /// <returns>An open IDbConnection to the GlobalDB</returns>
    Task<IDbConnection> CreateGlobalConnectionAsync();
}
