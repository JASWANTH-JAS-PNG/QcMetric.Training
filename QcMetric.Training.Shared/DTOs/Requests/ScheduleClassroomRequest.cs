using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request to schedule a classroom (move from Draft to Scheduled)
/// </summary>
public class ScheduleClassroomRequest
{
    [Required(ErrorMessage = "Classroom ID is required")]
    public Guid ClassroomId { get; set; }

    public bool SendNotifications { get; set; } = true;
}
