using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request to finalize attendance for a session
/// </summary>
public class FinalizeAttendanceRequest
{
    [Required(ErrorMessage = "Session ID is required")]
    public Guid SessionId { get; set; }
}
