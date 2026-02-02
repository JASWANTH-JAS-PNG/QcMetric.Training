namespace QcMetric.Training.Shared.DTOs;

/// <summary>
/// Meeting Platform DTO
/// </summary>
public class MeetingPlatformDto
{
    public Guid Id { get; set; }
    public string PlatformCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string PlatformType { get; set; } = "MeetingLink";
    public string? Description { get; set; }
    public string? MeetingLink { get; set; }
    public string Status { get; set; } = "Pending";
    public int? ExternalCategoryId { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
    public Guid TenantId { get; set; }
    public Guid? PlantLocationId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    
    // Related rooms
    public List<RoomDto> Rooms { get; set; } = new();
}

/// <summary>
/// Room DTO
/// </summary>
public class RoomDto
{
    public Guid Id { get; set; }
    public string RoomCode { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public string RoomType { get; set; } = string.Empty;
    public string? Building { get; set; }
    public string? Floor { get; set; }
    public int MaxCapacity { get; set; }
    public string? Description { get; set; }
    public string? Facilities { get; set; }
    public string? Location { get; set; }
    public Guid MeetingPlatformId { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
    public Guid TenantId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
