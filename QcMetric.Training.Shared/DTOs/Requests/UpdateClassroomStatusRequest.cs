using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request to update the status of a classroom
/// </summary>
public class UpdateClassroomStatusRequest
{
    [Required(ErrorMessage = "Classroom ID is required")]
    public Guid ClassroomId { get; set; }

    [Required(ErrorMessage = "Status is required")]
    public string Status { get; set; } = string.Empty;
}
