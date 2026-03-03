using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Tracks overall curriculum completion for a user.
/// Individual course progress lives in UserTrainingRecord.
/// This table aggregates to show curriculum-level percentage and status.
/// </summary>
public class UserCurriculumProgress : BaseEntity<Guid>
{
    /// <summary>User ID (from Auth service)</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>FK to TrainingAssignment that created this progress</summary>
    public Guid AssignmentId { get; set; }

    /// <summary>FK to Curriculum</summary>
    public Guid CurriculumId { get; set; }

    // ===== Aggregated Stats =====

    /// <summary>Total number of courses in the curriculum</summary>
    public int TotalCourses { get; set; }

    /// <summary>Number of completed courses</summary>
    public int CompletedCourses { get; set; }

    /// <summary>Number of in-progress courses</summary>
    public int InProgressCourses { get; set; }

    /// <summary>Overall completion percentage (0.00 to 100.00)</summary>
    public decimal OverallPercentage { get; set; }

    // ===== Status =====

    /// <summary>Status: Assigned, InProgress, Completed, Expired, PartiallyCompleted</summary>
    public string Status { get; set; } = "Assigned";

    // ===== Dates =====

    /// <summary>Deadline for completion</summary>
    public DateTime? DueDate { get; set; }

    /// <summary>Date when user started the curriculum</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Date when user completed all courses</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Validity window start</summary>
    public DateTime? ValidFrom { get; set; }

    /// <summary>Validity window end (NULL = unlimited)</summary>
    public DateTime? ValidUntil { get; set; }

    // ===== Navigation Properties =====

    /// <summary>The originating assignment</summary>
    public TrainingAssignment? Assignment { get; set; }
}
