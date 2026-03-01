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
    public string? MeetingPlatformName { get; set; }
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
    public Guid AssignedTrainerId { get; set; }
    public string AssignedTrainerName { get; set; } = string.Empty;
    
    /// <summary>
    /// Trainer change history fields
    /// </summary>
    public Guid? PreviousTrainerId { get; set; }
    public string? PreviousTrainerName { get; set; }
    public DateTime? TrainerChangedAt { get; set; }
    public Guid? TrainerChangedBy { get; set; }
    public string? TrainerChangedByName { get; set; }
    public string? TrainerChangeReason { get; set; }
    
    public int MaxParticipants { get; set; }
    public int CurrentParticipants { get; set; }
    public bool AttendanceFinalized { get; set; }
    public DateTime? AttendanceFinalizedAt { get; set; }
    public Guid? AttendanceFinalizedBy { get; set; }
    public string? AttendanceFinalizedByName { get; set; }

    // Audit fields
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public string? UpdatedByName { get; set; }

    // Trainer history
    public List<SessionTrainerHistoryDto> TrainerHistory { get; set; } = new();
    
    // Participants
    public List<ClassroomParticipantDto> Participants { get; set; } = new();

    // Attendance records
    public List<ClassroomAttendanceDto> Attendance { get; set; } = new();
}
