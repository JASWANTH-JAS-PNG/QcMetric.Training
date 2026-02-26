using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request to remove a participant from a session
/// </summary>
public class RemoveParticipantRequest
{
    [Required(ErrorMessage = "Participant ID is required")]
    public Guid ParticipantId { get; set; }

    [Required(ErrorMessage = "Session ID is required")]
    public Guid SessionId { get; set; }

    [Required(ErrorMessage = "Reason is required")]
    [MaxLength(500, ErrorMessage = "Reason cannot exceed 500 characters")]
    public string Reason { get; set; } = string.Empty;
}
