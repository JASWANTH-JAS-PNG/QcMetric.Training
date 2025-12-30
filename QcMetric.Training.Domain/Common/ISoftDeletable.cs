namespace QcMetric.Training.Domain.Common;

/// <summary>
/// Interface for entities that support soft delete (logical delete)
/// </summary>
public interface ISoftDeletable
{
    /// <summary>
    /// Indicates if the entity is deleted (logical delete)
    /// </summary>
    bool IsDeleted { get; set; }

    /// <summary>
    /// When the entity was deleted (UTC)
    /// </summary>
    DateTime? DeletedAt { get; set; }

    /// <summary>
    /// User who deleted the entity
    /// </summary>
    string? DeletedBy { get; set; }
}
