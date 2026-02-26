using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request to mark attendance for a session
/// </summary>
public class MarkAttendanceRequest
{
    [Required(ErrorMessage = "Session ID is required")]
    public Guid SessionId { get; set; }

    [Required(ErrorMessage = "At least one attendance record is required")]
    [MinLength(1, ErrorMessage = "At least one attendance record is required")]
    public List<AttendanceRecordRequest> AttendanceRecords { get; set; } = new();
}

/// <summary>
/// Individual attendance record
/// </summary>
public class AttendanceRecordRequest
{
    [Required(ErrorMessage = "Participant ID is required")]
    public Guid ParticipantId { get; set; }

    [Required(ErrorMessage = "User ID is required")]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Attendance status is required")]
    [RegularExpression("^(NotMarked|Present|Absent|Excused|Late)$", ErrorMessage = "Attendance status must be one of: NotMarked, Present, Absent, Excused, Late")]
    public string AttendanceStatus { get; set; } = "NotMarked";

    [MaxLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
    public string? Notes { get; set; }
}
