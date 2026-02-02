using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Room entity - For managing physical rooms/locations within meeting platforms
/// </summary>
public class Room : BaseEntity<Guid>
{
    /// <summary>
    /// Room code (e.g., RM-001, RM-002)
    /// </summary>
    public string RoomCode { get; set; } = string.Empty;

    /// <summary>
    /// Room name (e.g., Conference Room A, Training Hall 1)
    /// </summary>
    public string RoomName { get; set; } = string.Empty;

    /// <summary>
    /// Room type (e.g., Conference Room, Classroom, Training Hall, Lab)
    /// </summary>
    public string RoomType { get; set; } = string.Empty;

    /// <summary>
    /// Building name/number
    /// </summary>
    public string? Building { get; set; }

    /// <summary>
    /// Floor number
    /// </summary>
    public string? Floor { get; set; }

    /// <summary>
    /// Maximum capacity of the room
    /// </summary>
    public int MaxCapacity { get; set; }

    /// <summary>
    /// Room description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Room facilities/amenities (comma-separated or JSON)
    /// </summary>
    public string? Facilities { get; set; }

    /// <summary>
    /// Location/Address
    /// </summary>
    public string? Location { get; set; }

    /// <summary>
    /// Meeting Platform ID this room belongs to
    /// </summary>
    public Guid MeetingPlatformId { get; set; }

    /// <summary>
    /// Whether the room is active
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Display order
    /// </summary>
    public int DisplayOrder { get; set; }

    // Navigation properties
    public virtual MeetingPlatform MeetingPlatform { get; set; } = null!;
}
