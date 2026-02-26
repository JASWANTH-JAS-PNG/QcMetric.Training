using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request to reassign a participant to another session
/// </summary>
public class ReassignParticipantRequest
{
    [Required(ErrorMessage = "Participant ID is required")]
    public Guid ParticipantId { get; set; }

    [Required(ErrorMessage = "Current session ID is required")]
    public Guid CurrentSessionId { get; set; }

    [Required(ErrorMessage = "New session ID is required")]
    public Guid NewSessionId { get; set; }

    [Required(ErrorMessage = "Reason is required")]
    [MaxLength(500, ErrorMessage = "Reason cannot exceed 500 characters")]
    public string Reason { get; set; } = string.Empty;
}
