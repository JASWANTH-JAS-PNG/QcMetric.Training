using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Granular field-level change tracking for each version.
/// Linked to TrainingAssignmentVersion.
/// </summary>
public class TrainingAssignmentChangeLog : BaseEntity<Guid>
{
    /// <summary>FK to TrainingAssignmentVersion</summary>
    public Guid VersionId { get; set; }

    /// <summary>Name of the changed field</summary>
    public string FieldName { get; set; } = string.Empty;

    /// <summary>Previous value (before change)</summary>
    public string? OldValue { get; set; }

    /// <summary>New value (after change)</summary>
    public string? NewValue { get; set; }

    // ===== Navigation Properties =====

    /// <summary>The parent version</summary>
    public TrainingAssignmentVersion? Version { get; set; }
}
