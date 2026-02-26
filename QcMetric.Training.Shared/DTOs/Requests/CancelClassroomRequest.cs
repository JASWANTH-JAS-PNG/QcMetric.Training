using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request to cancel a classroom
/// </summary>
public class CancelClassroomRequest
{
    [Required(ErrorMessage = "Classroom ID is required")]
    public Guid ClassroomId { get; set; }

    [Required(ErrorMessage = "Cancellation reason is required")]
    [MaxLength(500, ErrorMessage = "Reason cannot exceed 500 characters")]
    public string Reason { get; set; } = string.Empty;

    public bool SendNotifications { get; set; } = true;
}
