using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Meeting Platform entity - For managing virtual and physical training platforms
/// </summary>
public class MeetingPlatform : BaseEntity<Guid>
{
    /// <summary>
    /// Platform code (e.g., MP-001, MP-002)
    /// </summary>
    public string PlatformCode { get; set; } = string.Empty;

    /// <summary>
    /// Platform name (e.g., Microsoft Teams, Zoom, In-person)
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Platform type: MeetingLink, Location
    /// </summary>
    public string PlatformType { get; set; } = "MeetingLink";

    /// <summary>
    /// Platform description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Meeting link URL (for MeetingLink type)
    /// </summary>
    public string? MeetingLink { get; set; }

    /// <summary>
    /// Status: Pending, Active, Inactive
    /// </summary>
    public string Status { get; set; } = "Pending";

    /// <summary>
    /// External Category ID from ContentManagement (if linked)
    /// </summary>
    public int? ExternalCategoryId { get; set; }

    /// <summary>
    /// Whether the platform is active
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Display order
    /// </summary>
    public int DisplayOrder { get; set; }

    // Navigation properties
    public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();
}
