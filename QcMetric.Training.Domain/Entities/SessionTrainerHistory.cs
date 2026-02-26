using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Tracks historical trainer assignments per session for audit trail
/// Maintains complete history of who conducted/taught each session
/// </summary>
public class SessionTrainerHistory : BaseEntity<Guid>
{
    /// <summary>
    /// Session ID this history record belongs to
    /// </summary>
    public Guid SessionId { get; set; }

    /// <summary>
    /// Trainer user ID (from TenantUsers)
    /// </summary>
    public string TrainerId { get; set; } = string.Empty;

    /// <summary>
    /// Trainer full name (cached for display)
    /// </summary>
    public string TrainerName { get; set; } = string.Empty;

    /// <summary>
    /// Trainer email (cached for notifications)
    /// </summary>
    public string? TrainerEmail { get; set; }

    /// <summary>
    /// When this trainer was assigned to the session
    /// </summary>
    public DateTime AssignedAt { get; set; }

    /// <summary>
    /// Who assigned this trainer
    /// </summary>
    public string AssignedBy { get; set; } = string.Empty;

    /// <summary>
    /// When trainer assignment was ended (reassignment/removal)
    /// </summary>
    public DateTime? UnassignedAt { get; set; }

    /// <summary>
    /// Who unassigned/changed the trainer
    /// </summary>
    public string? UnassignedBy { get; set; }

    /// <summary>
    /// Reason for removal/replacement
    /// </summary>
    public string? UnassignReason { get; set; }

    /// <summary>
    /// Whether this is the current/active trainer assignment
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Number of sessions this trainer actually conducted under this assignment
    /// </summary>
    public int SessionsConducted { get; set; } = 0;

    // Navigation Properties

    /// <summary>
    /// Parent session
    /// </summary>
    public virtual ClassroomSession Session { get; set; } = null!;
}
