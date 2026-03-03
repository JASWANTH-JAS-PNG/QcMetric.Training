using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Every change to a TrainingAssignment creates a version snapshot.
/// Captures WHO changed WHAT and WHEN with full before/after state.
/// </summary>
public class TrainingAssignmentVersion : BaseEntity<Guid>
{
    /// <summary>FK to TrainingAssignment</summary>
    public Guid AssignmentId { get; set; }

    /// <summary>Version number (sequential per assignment)</summary>
    public int VersionNumber { get; set; }

    /// <summary>Type of change: Created, Modified, Deactivated, Reactivated, Reassigned</summary>
    public string ChangeType { get; set; } = "Created";

    /// <summary>Full snapshot of the assignment at this version (JSON)</summary>
    public string? SnapshotData { get; set; }

    /// <summary>User who made the change (from Auth service)</summary>
    public string ChangedByUserId { get; set; } = string.Empty;

    /// <summary>When the change was made</summary>
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Reason for the change</summary>
    public string? ChangeReason { get; set; }

    // ===== Navigation Properties =====

    /// <summary>The parent assignment</summary>
    public TrainingAssignment? Assignment { get; set; }

    /// <summary>Field-level change log entries</summary>
    public ICollection<TrainingAssignmentChangeLog>? ChangeLogs { get; set; }
}
