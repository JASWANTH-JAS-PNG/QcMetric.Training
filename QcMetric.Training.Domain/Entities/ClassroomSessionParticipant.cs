using QcMetric.Training.Domain.Common;
using QcMetric.Training.Domain.Enums;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Represents a participant assigned to a specific classroom session
/// </summary>
public class ClassroomSessionParticipant : BaseEntity<Guid>
{
    /// <summary>
    /// Session ID
    /// </summary>
    public Guid SessionId { get; set; }

    /// <summary>
    /// Participant user ID (from TenantUsers)
    /// </summary>
    public Guid? UserId { get; set; }

    /// <summary>
    /// Employee ID
    /// </summary>
    public string EmployeeId { get; set; } = string.Empty;

    /// <summary>
    /// Participant full name (cached)
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Department
    /// </summary>
    public string Department { get; set; } = string.Empty;

    /// <summary>
    /// Email (for notifications)
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Phone number
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Job title
    /// </summary>
    public string? JobTitle { get; set; }

    /// <summary>
    /// Attendance status  NotMarked Present, absent, excused,
    /// </summary>
    public string AttendanceStatus { get; set; } = string.Empty;


    /// <summary>
    /// When the participant was assigned to this session
    /// </summary>
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Who assigned the participant
    /// </summary>
    public Guid? AssignedBy { get; set; }

    /// <summary>
    /// Previous session ID (if reassigned)
    /// </summary>
    public Guid? PreviousSessionId { get; set; }

    /// <summary>
    /// Reassignment reason
    /// </summary>
    public string? ReassignmentReason { get; set; }

    /// <summary>
    /// When reassigned
    /// </summary>
    public DateTime? ReassignedAt { get; set; }

    /// <summary>
    /// Who performed the reassignment
    /// </summary>
    public Guid? ReassignedBy { get; set; }

    /// <summary>
    /// Whether notification was sent
    /// </summary>
    public bool NotificationSent { get; set; }

    /// <summary>
    /// When notification was sent
    /// </summary>
    public DateTime? NotificationSentAt { get; set; }

    // Navigation Properties

    /// <summary>
    /// Parent session
    /// </summary>
    public virtual ClassroomSession Session { get; set; } = null!;
}
