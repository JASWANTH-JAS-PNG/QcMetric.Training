using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request to create a new meeting platform
/// </summary>
public class CreateMeetingPlatformRequest
{
    [Required]
    [StringLength(10)]
    public string PlatformCode { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(50)]
    public string PlatformType { get; set; } = "MeetingLink"; // MeetingLink, Location
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [StringLength(500)]
    public string? MeetingLink { get; set; }
    
    [StringLength(50)]
    public string Status { get; set; } = "Pending"; // Pending, Active, Inactive
    
    public int? ExternalCategoryId { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public int DisplayOrder { get; set; }
}

/// <summary>
/// Request to update an existing meeting platform
/// </summary>
public class UpdateMeetingPlatformRequest
{
    [Required]
    public Guid Id { get; set; }
    
    [Required]
    [StringLength(10)]
    public string PlatformCode { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(50)]
    public string PlatformType { get; set; } = "MeetingLink";
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [StringLength(500)]
    public string? MeetingLink { get; set; }
    
    [StringLength(50)]
    public string Status { get; set; } = "Pending";
    
    public int? ExternalCategoryId { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public int DisplayOrder { get; set; }
}
