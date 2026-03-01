using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Junction table for Classroom-Trainer many-to-many relationship with historical tracking
/// </summary>
public class ClassroomTrainer : BaseEntity<Guid>
{
    /// <summary>
    /// Classroom ID
    /// </summary>
    public Guid ClassroomId { get; set; }

    /// <summary>
    /// Trainer user ID (from TenantUsers)
    /// </summary>
    public Guid? TrainerId { get; set; }

    /// <summary>
    /// Trainer full name (cached for performance)
    /// </summary>
    public string TrainerName { get; set; } = string.Empty;

    /// <summary>
    /// Trainer email (cached for notifications)
    /// </summary>
    public string? TrainerEmail { get; set; }

    /// <summary>
    /// Trainer department
    /// </summary>
    public string? Department { get; set; }

    /// <summary>
    /// Trainer phone number
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Whether this trainer is currently active for this classroom
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// When the trainer was assigned
    /// </summary>
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Who assigned the trainer
    /// </summary>
    public string AssignedBy { get; set; }

    /// <summary>
    /// When the trainer was removed/replaced (if applicable)
    /// </summary>
    public DateTime? RemovedAt { get; set; }

    /// <summary>
    /// Who removed/replaced the trainer
    /// </summary>
    public Guid? RemovedBy { get; set; }

    /// <summary>
    /// Reason for removal/replacement
    /// </summary>
    public string? RemovalReason { get; set; }

    /// <summary>
    /// Number of sessions conducted by this trainer
    /// </summary>
    public int SessionsConducted { get; set; }

    // Navigation Properties

    /// <summary>
    /// Parent classroom
    /// </summary>
    public virtual Classroom Classroom { get; set; } = null!;
}
