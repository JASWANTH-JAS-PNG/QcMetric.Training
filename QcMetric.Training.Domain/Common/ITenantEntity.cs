namespace QcMetric.Training.Domain.Common;

/// <summary>
/// Interface for multi-tenant entities
/// </summary>
public interface ITenantEntity
{
    /// <summary>
    /// The tenant ID this entity belongs to
    /// </summary>
    Guid TenantId { get; set; }

    /// <summary>
    /// The plant location ID (sub-tenant isolation)
    /// </summary>
    Guid? PlantLocationId { get; set; }
}
