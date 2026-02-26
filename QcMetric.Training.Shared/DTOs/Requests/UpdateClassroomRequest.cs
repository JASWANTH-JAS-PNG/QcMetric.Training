using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request to update a classroom
/// </summary>
public class UpdateClassroomRequest
{
    [Required(ErrorMessage = "Classroom ID is required")]
    public Guid Id { get; set; }

    [MaxLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters")]
    public string? Notes { get; set; }

    public List<string>? TrainerIds { get; set; }

    public List<UpdateSessionRequest>? Sessions { get; set; }
}
