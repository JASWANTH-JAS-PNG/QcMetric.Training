using QcMetric.Training.Domain.Common;
using QcMetric.Training.Domain.Enums;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Represents a training classroom with sessions and participants
/// </summary>
public class Classroom : BaseEntity<Guid>
{
    /// <summary>
    /// Reference to the training (ILT type only)
    /// </summary>
    public Guid TrainingId { get; set; }

    /// <summary>
    /// Auto-generated classroom code (e.g., CLS-2026-A1B2C3)
    /// </summary>
    public string ClassroomCode { get; set; } = string.Empty;

    /// <summary>
    /// Training title (auto-populated from Training, overridable)
    /// </summary>
    public string TrainingTitle { get; set; } = string.Empty;

    /// <summary>
    /// Training code (auto-populated from Training, read-only)
    /// </summary>
    public string TrainingCode { get; set; } = string.Empty;

    /// <summary>
    /// Description (auto-populated from Training, read-only)
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Category (e.g., Safety, IT, Quality, etc.)
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Department (e.g., Quality Assurance, Quality Control, Production)
    /// </summary>
    public string Department { get; set; } = string.Empty;

    /// <summary>
    /// Current status of the classroom: Draft, Scheduled, InProgress, Completed, Cancelled
    /// </summary>
    public ClassroomStatus Status { get; set; } = ClassroomStatus.Draft;

    /// <summary>
    /// Cached delivery mode (from TrainingCatalogue: Instructor-led, Self-Learning, OJT, Virtual, Blended)
    /// Used for filtering ILT trainings only in UI
    /// </summary>
    public string DeliveryMode { get; set; } = string.Empty;

    /// <summary>
    /// Comma-separated trainer IDs (denormalized for quick filtering)
    /// </summary>
    public string TrainerIds { get; set; } = string.Empty;

    /// <summary>
    /// Comma-separated trainer names (denormalized for display on dashboard)
    /// </summary>
    public string TrainerNames { get; set; } = string.Empty;

    /// <summary>
    /// When status was last changed
    /// </summary>
    public DateTime? StatusChangedAt { get; set; }

    /// <summary>
    /// Who changed the status
    /// </summary>
    public string? StatusChangedBy { get; set; }

    /// <summary>
    /// Total capacity across all sessions
    /// </summary>
    public int TotalCapacity { get; set; }

    /// <summary>
    /// Total assigned attendees
    /// </summary>
    public int TotalAttendees { get; set; }

    /// <summary>
    /// Start date of the first session
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// End date of the last session
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Notes or additional information
    /// </summary>
    public string? Notes { get; set; }

    // Navigation Properties

    /// <summary>
    /// Assigned trainers for this classroom
    /// </summary>
    public virtual ICollection<ClassroomTrainer> ClassroomTrainers { get; set; } = new List<ClassroomTrainer>();

    /// <summary>
    /// Sessions for this classroom
    /// </summary>
    public virtual ICollection<ClassroomSession> Sessions { get; set; } = new List<ClassroomSession>();

    /// <summary>
    /// Attached materials/documents
    /// </summary>
   // public virtual ICollection<ClassroomAttachment> Attachments { get; set; } = new List<ClassroomAttachment>();

  
}
