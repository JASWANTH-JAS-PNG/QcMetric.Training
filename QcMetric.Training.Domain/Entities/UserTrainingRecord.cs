using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Auto-resolved record for EACH user for EACH course.
/// When a Curriculum is assigned, one record per course in that curriculum is created.
/// This is the SOURCE OF TRUTH for individual training progress.
/// 
/// KEY DESIGN: If CourseA exists in CurriculumX AND CurriculumY, and both
/// are assigned to the same user, only ONE active record for CourseA is created.
/// The second assignment links to the same record via UserTrainingRecordAssignmentMap.
/// </summary>
public class UserTrainingRecord : BaseEntity<Guid>
{
    // ===== User Reference =====

    /// <summary>User ID (from Auth service)</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>FK to TrainingCatalogue</summary>
    public Guid TrainingCourseId { get; set; }

    // ===== Denormalized user info (from Auth service, for display) =====

    /// <summary>User's full name</summary>
    public string? UserName { get; set; }

    /// <summary>User's email</summary>
    public string? Email { get; set; }

    /// <summary>User's department</summary>
    public string? Department { get; set; }

    /// <summary>User's role/designation</summary>
    public string? Role { get; set; }

    // ===== Status Tracking =====

    /// <summary>Status: Assigned, InProgress, Completed, Expired, Overdue, Waived, Cancelled</summary>
    public string Status { get; set; } = "Assigned";

    // ===== Dates =====

    /// <summary>Date when assigned</summary>
    public DateTime AssignedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Deadline for completion</summary>
    public DateTime? DueDate { get; set; }

    /// <summary>Date when user started</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Date when user completed</summary>
    public DateTime? CompletedAt { get; set; }

    // ===== Validity Window =====

    /// <summary>When the validity starts</summary>
    public DateTime? ValidFrom { get; set; }

    /// <summary>When the validity expires (NULL = unlimited)</summary>
    public DateTime? ValidUntil { get; set; }

    // ===== Score / Result =====

    /// <summary>Score achieved (e.g., exam score)</summary>
    public decimal? Score { get; set; }

    /// <summary>Result status: Pass, Fail, Incomplete</summary>
    public string? ResultStatus { get; set; }

    /// <summary>Progress percentage (0-100)</summary>
    public int Progress { get; set; }

    // ===== Attempt Tracking =====

    /// <summary>Attempt number for this training</summary>
    public int AttemptNumber { get; set; } = 1;

    /// <summary>Whether this is the latest attempt</summary>
    public bool IsLatestAttempt { get; set; } = true;

    // ===== Retraining Chain =====

    /// <summary>Whether this is a retraining record</summary>
    public bool IsRetraining { get; set; }

    /// <summary>FK to the previous attempt/cycle record</summary>
    public Guid? PreviousRecordId { get; set; }

    // ===== Flags =====

    /// <summary>Whether this record is active</summary>
    public bool IsActive { get; set; } = true;

    // ===== Action fields (for stop/abort) =====

    /// <summary>Comments for stop/abort action</summary>
    public string? ActionComments { get; set; }

    /// <summary>E-Signature for stop/abort action</summary>
    public string? ActionSignature { get; set; }

    // ===== Navigation Properties =====

    /// <summary>Previous training record (retraining chain)</summary>
    public UserTrainingRecord? PreviousRecord { get; set; }

    /// <summary>Assignment mappings (many-to-many with TrainingAssignment)</summary>
    public ICollection<UserTrainingRecordAssignmentMap>? AssignmentMaps { get; set; }

    /// <summary>Evidence records (certificates, attachments, etc.)</summary>
    public ICollection<TrainingEvidence>? Evidence { get; set; }
}
