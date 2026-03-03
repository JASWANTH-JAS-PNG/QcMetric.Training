using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Manages automatic retraining when validity expires.
/// A background job picks up 'Scheduled' records and creates
/// new UserTrainingRecord entries.
/// </summary>
public class TrainingRetrainingSchedule : BaseEntity<Guid>
{
    // ===== Source =====

    /// <summary>FK to the expiring UserTrainingRecord</summary>
    public Guid OriginalRecordId { get; set; }

    /// <summary>FK to original TrainingAssignment</summary>
    public Guid OriginalAssignmentId { get; set; }

    // ===== Target =====

    /// <summary>User ID</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>FK to TrainingCatalogue</summary>
    public Guid TrainingCourseId { get; set; }

    /// <summary>FK to Curriculum (if part of a curriculum)</summary>
    public Guid? CurriculumId { get; set; }

    // ===== Schedule =====

    /// <summary>When the original training expires</summary>
    public DateTime ExpiryDate { get; set; }

    /// <summary>When to auto-reassign</summary>
    public DateTime ScheduledRetrainingDate { get; set; }

    /// <summary>Buffer days before/after expiry</summary>
    public int? GracePeriodDays { get; set; }

    // ===== Status =====

    /// <summary>Status: Scheduled, Processing, Completed, Cancelled, Failed</summary>
    public string Status { get; set; } = "Scheduled";

    // ===== Result =====

    /// <summary>FK to newly created UserTrainingRecord</summary>
    public Guid? NewRecordId { get; set; }

    /// <summary>FK to new TrainingAssignment (if created)</summary>
    public Guid? NewAssignmentId { get; set; }

    /// <summary>When the schedule was processed</summary>
    public DateTime? ProcessedAt { get; set; }

    /// <summary>Error message if processing failed</summary>
    public string? ErrorMessage { get; set; }

    // ===== Navigation Properties =====

    /// <summary>The original expiring record</summary>
    public UserTrainingRecord? OriginalRecord { get; set; }

    /// <summary>The original assignment</summary>
    public TrainingAssignment? OriginalAssignment { get; set; }
}
