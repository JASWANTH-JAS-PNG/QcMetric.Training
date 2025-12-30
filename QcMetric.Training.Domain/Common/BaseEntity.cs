namespace QcMetric.Training.Domain.Common;

/// <summary>
/// Base class for all domain entities with audit and soft delete capabilities
/// </summary>
/// <typeparam name="TKey">Primary key type</typeparam>
public abstract class BaseEntity<TKey> : IAuditableEntity, ISoftDeletable where TKey : struct
{
    /// <summary>
    /// Primary key
    /// </summary>
    public TKey Id { get; set; }

    /// <summary>
    /// Tenant ID for multi-tenancy isolation
    /// </summary>
    public string TenantId { get; set; } = string.Empty;

    /// <summary>
    /// plant location ID for sub-tenant isolation
    /// </summary>
    public string PlantLocationId { get; set; } = string.Empty;

    /// <summary>
    /// When the entity was created (UTC)
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// User who created the entity
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// When the entity was last updated (UTC)
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// User who last updated the entity
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// Soft delete flag (logical delete)
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// When the entity was deleted (UTC)
    /// </summary>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// User who deleted the entity
    /// </summary>
    public string? DeletedBy { get; set; }
}
