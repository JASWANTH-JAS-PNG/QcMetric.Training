using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Records attendance for a participant in a session
/// </summary>
public class ClassroomAttendance : BaseEntity<Guid>
{
    /// <summary>
    /// Session ID
    /// </summary>
    public Guid SessionId { get; set; }

    /// <summary>
    /// Participant ID
    /// </summary>
    public Guid ParticipantId { get; set; }

    /// <summary>
    /// User ID
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Employee ID
    /// </summary>
    public string EmployeeId { get; set; } = string.Empty;

    /// <summary>
    /// Full name (cached)
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Department
    /// </summary>
    public string Department { get; set; } = string.Empty;

    /// <summary>
    /// Attendance status: NotMarked, Present, Absent, Excused, Late
    /// </summary>
    public string AttendanceStatus { get; set; } = "NotMarked";

    /// <summary>
    /// Attendance notes
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// When attendance was marked
    /// </summary>
    public DateTime AttendanceMarkedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Who marked the attendance
    /// </summary>
    public string AttendanceMarkedBy { get; set; } = string.Empty;

    /// <summary>
    /// Last modification timestamp (if attendance was updated)
    /// </summary>
    public DateTime? LastModifiedAt { get; set; }

    /// <summary>
    /// Who last modified the attendance
    /// </summary>
    public string? LastModifiedBy { get; set; }

    // Navigation Properties

    /// <summary>
    /// Parent session
    /// </summary>
    public virtual ClassroomSession Session { get; set; } = null!;

    /// <summary>
    /// Participant record
    /// </summary>
    public virtual ClassroomSessionParticipant Participant { get; set; } = null!;
}
