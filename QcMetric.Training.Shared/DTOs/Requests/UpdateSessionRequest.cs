using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request to update a session
/// </summary>
public class UpdateSessionRequest
{
    public Guid? Id { get; set; } // Null for new sessions

    [Required(ErrorMessage = "Session name is required")]
    [MaxLength(100, ErrorMessage = "Session name cannot exceed 100 characters")]
    public string SessionName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Session number is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Session number must be greater than 0")]
    public int SessionNumber { get; set; }

    [Required(ErrorMessage = "Platform type is required")]
    [RegularExpression("^(Virtual|Physical)$", ErrorMessage = "Platform type must be 'Virtual' or 'Physical'")]
    public string PlatformType { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "Virtual link cannot exceed 500 characters")]
    public string? VirtualLink { get; set; }

    /// <summary>
    /// Meeting Platform ID (required if PlatformType is Physical)
    /// </summary>
    public Guid? MeetingPlatformId { get; set; }

    /// <summary>
    /// Room ID (required if PlatformType is Physical)
    /// </summary>
    public Guid? RoomId { get; set; }

    [MaxLength(500, ErrorMessage = "Location cannot exceed 500 characters")]
    public string? Location { get; set; }

    [Required(ErrorMessage = "Start date and time is required")]
    public DateTime StartDateTime { get; set; }

    [Required(ErrorMessage = "Duration is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Duration must be greater than 0")]
    public int Duration { get; set; }

    [Required(ErrorMessage = "Duration unit is required")]
    [RegularExpression("^(Minutes|Hours|Days)$", ErrorMessage = "Duration unit must be 'Minutes', 'Hours', or 'Days'")]
    public string DurationUnit { get; set; } = string.Empty;

    [Required(ErrorMessage = "Max participants is required")]
    [Range(1, 10000, ErrorMessage = "Max participants must be between 1 and 10000")]
    public int? MaxParticipants { get; set; }

    [Required(ErrorMessage = "Assigned trainer is required")]
    public Guid? AssignedTrainerId { get; set; }

    /// <summary>Assigned trainer display name (optional - resolved from trainers list if omitted)</summary>
    [MaxLength(200, ErrorMessage = "Trainer name cannot exceed 200 characters")]
    public string? AssignedTrainerName { get; set; }

    /// <summary>Physical room name for denormalized display (optional)</summary>
    [MaxLength(200, ErrorMessage = "Room name cannot exceed 200 characters")]
    public string? RoomName { get; set; }

    /// <summary>Physical room capacity for denormalized display (optional)</summary>
    public int? RoomCapacity { get; set; }

    /// <summary>Meeting platform name for denormalized display (optional)</summary>
    [MaxLength(200, ErrorMessage = "Meeting platform name cannot exceed 200 characters")]
    public string? MeetingPlatformName { get; set; }

    /// <summary>
    /// Optional: Update participants for this session
    /// </summary>
    public List<ParticipantRequest>? Participants { get; set; }
}
