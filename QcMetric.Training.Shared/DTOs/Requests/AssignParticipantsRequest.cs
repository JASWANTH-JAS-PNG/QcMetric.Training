using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request to assign participants to a session
/// </summary>
public class AssignParticipantsRequest
{
    [Required(ErrorMessage = "Session ID is required")]
    public Guid SessionId { get; set; }

    [Required(ErrorMessage = "At least one participant must be selected")]
    [MinLength(1, ErrorMessage = "At least one participant must be selected")]
    public List<ParticipantRequest> Participants { get; set; } = new();
}

/// <summary>
/// Participant information for session assignment
/// </summary>
public class ParticipantRequest
{
    /// <summary>ClassroomSessionParticipant record ID. Null for new, existing ID for update.</summary>
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "User ID is required")]
    public Guid UserId { get; set; }

    [Required(ErrorMessage = "Employee ID is required")]
    [MaxLength(50, ErrorMessage = "Employee ID cannot exceed 50 characters")]
    public string EmployeeId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Full name is required")]
    [MaxLength(200, ErrorMessage = "Full name cannot exceed 200 characters")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Department is required")]
    [MaxLength(100, ErrorMessage = "Department cannot exceed 100 characters")]
    public string Department { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Invalid email format")]
    [MaxLength(200, ErrorMessage = "Email cannot exceed 200 characters")]
    public string? Email { get; set; }

    [MaxLength(50, ErrorMessage = "Phone number cannot exceed 50 characters")]
    public string? PhoneNumber { get; set; }

    [MaxLength(100, ErrorMessage = "Job title cannot exceed 100 characters")]
    public string? JobTitle { get; set; }
}
