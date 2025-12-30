namespace QcMetric.Training.Domain.Common;

/// <summary>
/// Interface for entities that track creation and modification audit information
/// </summary>
public interface IAuditableEntity
{
    /// <summary>
    /// When the entity was created (UTC)
    /// </summary>
    DateTime CreatedAt { get; set; }

    /// <summary>
    /// User who created the entity
    /// </summary>
    string CreatedBy { get; set; }

    /// <summary>
    /// When the entity was last updated (UTC)
    /// </summary>
    DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// User who last updated the entity
    /// </summary>
    string? UpdatedBy { get; set; }
}
