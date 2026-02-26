namespace QcMetric.Training.Shared.DTOs;

/// <summary>
/// DTO for classroom session
/// </summary>
public class ClassroomSessionDto
{
    public Guid Id { get; set; }
    public Guid ClassroomId { get; set; }
    public string SessionName { get; set; } = string.Empty;
    public int SessionNumber { get; set; }

    public string PlatformType { get; set; } = string.Empty; // Virtual/Physical
    public string PlatformTypeDisplay { get; set; } = string.Empty;
    public Guid? MeetingPlatformId { get; set; }
    public string? VirtualLink { get; set; }
    public Guid? RoomId { get; set; }
    public string? RoomName { get; set; }
    public int? RoomCapacity { get; set; }
    public string? Location { get; set; }
    public DateTime StartDateTime { get; set; }
    public int Duration { get; set; }
    public string DurationUnit { get; set; } = string.Empty; // Minutes/Hours/Days
    public string DurationDisplay { get; set; } = string.Empty;
    public DateTime EndDateTime { get; set; }
    public required string AssignedTrainerId { get; set; }
    public required string AssignedTrainerName { get; set; }
    
    /// <summary>
    /// Trainer change history fields
    /// </summary>
    public string? PreviousTrainerId { get; set; }
    public string? PreviousTrainerName { get; set; }
    public DateTime? TrainerChangedAt { get; set; }
    public string? TrainerChangedBy { get; set; }
    public string? TrainerChangeReason { get; set; }
    
    public int MaxParticipants { get; set; }
    public int CurrentParticipants { get; set; }
    public bool AttendanceFinalized { get; set; }
    public DateTime? AttendanceFinalizedAt { get; set; }
    public string? AttendanceFinalizedBy { get; set; }
    
    // Trainer history
    public List<SessionTrainerHistoryDto> TrainerHistory { get; set; } = new();
    
    // Participants
    public List<ClassroomParticipantDto> Participants { get; set; } = new();
}
