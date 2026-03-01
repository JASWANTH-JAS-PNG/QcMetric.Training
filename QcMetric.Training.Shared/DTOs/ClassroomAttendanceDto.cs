namespace QcMetric.Training.Shared.DTOs;

/// <summary>
/// DTO for attendance record
/// </summary>
public class ClassroomAttendanceDto
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public Guid ParticipantId { get; set; }
    public Guid? UserId { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string AttendanceStatus { get; set; } = "NotMarked"; // NotMarked, Present, Absent, Excused, Late
    public string AttendanceStatusDisplay { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime AttendanceMarkedAt { get; set; }
    public Guid? AttendanceMarkedBy { get; set; }
    public string AttendanceMarkedByName { get; set; } = string.Empty;
    public DateTime? LastModifiedAt { get; set; }
    public Guid? LastModifiedBy { get; set; }
    public string? LastModifiedByName { get; set; }
}
