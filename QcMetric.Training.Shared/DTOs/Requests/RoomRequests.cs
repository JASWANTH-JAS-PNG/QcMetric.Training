using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request to create a new room
/// </summary>
public class CreateRoomRequest
{
    [Required]
    [StringLength(50)]
    public string RoomCode { get; set; } = string.Empty;
    
    [Required]
    [StringLength(200)]
    public string RoomName { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string RoomType { get; set; } = string.Empty; // Conference Room, Classroom, Training Hall, Lab
    
    [StringLength(100)]
    public string? Building { get; set; }
    
    [StringLength(50)]
    public string? Floor { get; set; }
    
    [Required]
    [Range(1, 10000)]
    public int MaxCapacity { get; set; }
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    [StringLength(500)]
    public string? Facilities { get; set; }
    
    [StringLength(500)]
    public string? Location { get; set; }
    
    [Required]
    public Guid MeetingPlatformId { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public int DisplayOrder { get; set; }
}

/// <summary>
/// Request to update an existing room
/// </summary>
public class UpdateRoomRequest
{
    [Required]
    public Guid Id { get; set; }
    
    [Required]
    [StringLength(50)]
    public string RoomCode { get; set; } = string.Empty;
    
    [Required]
    [StringLength(200)]
    public string RoomName { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string RoomType { get; set; } = string.Empty;
    
    [StringLength(100)]
    public string? Building { get; set; }
    
    [StringLength(50)]
    public string? Floor { get; set; }
    
    [Required]
    [Range(1, 10000)]
    public int MaxCapacity { get; set; }
    
    [StringLength(500)]
    public string? Description { get; set; }
    
    [StringLength(500)]
    public string? Facilities { get; set; }
    
    [StringLength(500)]
    public string? Location { get; set; }
    
    [Required]
    public Guid MeetingPlatformId { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public int DisplayOrder { get; set; }
}
