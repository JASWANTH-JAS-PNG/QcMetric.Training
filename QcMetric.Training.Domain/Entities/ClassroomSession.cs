using QcMetric.Training.Domain.Common;
using QcMetric.Training.Domain.Enums;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Represents a single session within a classroom
/// </summary>
public class ClassroomSession : BaseEntity<Guid>
{
    /// <summary>
    /// Parent classroom ID
    /// </summary>
    public Guid ClassroomId { get; set; }

    /// <summary>
    /// Session name/number (e.g., "Session 1", "Session 2")
    /// </summary>
    public string SessionName { get; set; } = string.Empty;

    /// <summary>
    /// Session sequence number
    /// </summary>
    public int SessionNumber { get; set; }

    /// <summary>
    /// Meeting platform type (Virtual/Physical)
    /// </summary>
    public string PlatformType { get; set; } = string.Empty;

    /// <summary>
    /// Foreign key to MeetingPlatform (for Virtual or Physical platform reference)
    /// </summary>
    public Guid? MeetingPlatformId { get; set; }

    /// <summary>
    /// Denormalized meeting platform name for display
    /// </summary>
    public string? MeetingPlatformName { get; set; }

    /// <summary>
    /// Virtual meeting link (mandatory if PlatformType is Virtual)
    /// </summary>
    public string? VirtualLink { get; set; }

    /// <summary>
    /// Foreign key to Room (mandatory if PlatformType is Physical)
    /// </summary>
    public Guid? RoomId { get; set; }

    /// <summary>
    /// Physical room name (cached, denormalized from Room entity)
    /// </summary>
    public string? RoomName { get; set; }

    /// <summary>
    /// Room capacity (cached, denormalized from Room entity)
    /// </summary>
    public int? RoomCapacity { get; set; }

    /// <summary>
    /// Physical location/address (cached, denormalized from Room entity)
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Session start date and time (mandatory)
    /// </summary>
    public DateTime StartDateTime { get; set; }

    /// <summary>
    /// Session duration value
    /// </summary>
    public int Duration { get; set; }

    /// <summary>
    /// Duration unit (Minutes/Hours/Days)
    /// </summary>
    public string DurationUnit { get; set; } = string.Empty;

    /// <summary>
    /// Calculated end date/time based on duration
    /// </summary>
    public DateTime EndDateTime { get; set; }

    /// <summary>
    /// Assigned trainer ID for this specific session
    /// </summary>
    public required Guid AssignedTrainerId { get; set; }

    /// <summary>
    /// Assigned trainer name (for display purposes)
    /// </summary>
    public required string AssignedTrainerName { get; set; }

    /// <summary>
    /// Previous trainer ID (if trainer was changed)
    /// </summary>
    public Guid? PreviousTrainerId { get; set; }

    /// <summary>
    /// Previous trainer name (if trainer was changed)
    /// </summary>
    public string? PreviousTrainerName { get; set; }

    /// <summary>
    /// When trainer was last changed
    /// </summary>
    public DateTime? TrainerChangedAt { get; set; }

    /// <summary>
    /// Who changed the trainer
    /// </summary>
    public Guid? TrainerChangedBy { get; set; }

    /// <summary>
    /// Reason for trainer change
    /// </summary>
    public string? TrainerChangeReason { get; set; }

    /// <summary>
    /// Maximum participants for this session
    /// </summary>
    public int MaxParticipants { get; set; }

    /// <summary>
    /// Current number of participants
    /// </summary>
    public int CurrentParticipants { get; set; }

    /// <summary>
    /// Whether attendance has been finalized
    /// </summary>
    public bool AttendanceFinalized { get; set; } = false;

    /// <summary>
    /// When attendance was finalized
    /// </summary>
    public DateTime? AttendanceFinalizedAt { get; set; }

    /// <summary>
    /// Who finalized the attendance
    /// </summary>
    public Guid? AttendanceFinalizedBy { get; set; }

    // Navigation Properties

    /// <summary>
    /// Parent classroom
    /// </summary>
    public virtual Classroom Classroom { get; set; } = null!;

    /// <summary>
    /// Meeting platform (for Virtual or Physical platform reference)
    /// </summary>
    public virtual MeetingPlatform? MeetingPlatform { get; set; }

    /// <summary>
    /// Physical room (when PlatformType is Physical)
    /// </summary>
    public virtual Room? Room { get; set; }

    /// <summary>
    /// Participants assigned to this session
    /// </summary>
    public virtual ICollection<ClassroomSessionParticipant> Participants { get; set; } = new List<ClassroomSessionParticipant>();

    /// <summary>
    /// Attendance records for this session
    /// </summary>
    public virtual ICollection<ClassroomAttendance> AttendanceRecords { get; set; } = new List<ClassroomAttendance>();

    /// <summary>
    /// Historical trainer assignments for this session
    /// </summary>
    public virtual ICollection<SessionTrainerHistory> TrainerHistory { get; set; } = new List<SessionTrainerHistory>();
}
