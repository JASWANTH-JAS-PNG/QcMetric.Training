namespace QcMetric.Training.Shared.DTOs;

/// <summary>
/// DTO for classroom participant
/// </summary>
public class ClassroomParticipantDto
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string AttendanceStatus { get; set; } = string.Empty; // NotMarked/Present/Absent/Excused
    public string AttendanceStatusDisplay { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; }
    public string AssignedBy { get; set; } = string.Empty;
    public string AssignedByName { get; set; } = string.Empty;
    public Guid? PreviousSessionId { get; set; }
    public string? ReassignmentReason { get; set; }
    public DateTime? ReassignedAt { get; set; }
    public string? ReassignedBy { get; set; }
    public string? ReassignedByName { get; set; }
    public bool NotificationSent { get; set; }
    public DateTime? NotificationSentAt { get; set; }
}
