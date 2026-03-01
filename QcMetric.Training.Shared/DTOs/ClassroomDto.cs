namespace QcMetric.Training.Shared.DTOs;

/// <summary>
/// DTO for classroom display
/// </summary>
public class ClassroomDto
{
    public Guid Id { get; set; }
    public string ClassroomCode { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public Guid TrainingId { get; set; }
    public string TrainingTitle { get; set; } = string.Empty;
    public string TrainingCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public Guid? CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string SubCategories { get; set; } = string.Empty; // Comma-separated
    public string TrainingType { get; set; } = string.Empty; // Technical, Soft Skills, Compliance, Leadership, etc.
    public string Version { get; set; } = string.Empty;
    public int DurationValue { get; set; }
    public string DurationUnit { get; set; } = string.Empty; // Hours, Days 
    public string Status { get; set; } = string.Empty;
    public string StatusDisplay { get; set; } = string.Empty;
    public DateTime? StatusChangedAt { get; set; }
    public string? StatusChangedBy { get; set; }
    public string? StatusChangedByName { get; set; }
    public string DeliveryMode { get; set; } = string.Empty; // Instructor-led, Self-Learning, OJT, Virtual, Blended
    public int TotalCapacity { get; set; }
    public int TotalAttendees { get; set; }
    public decimal CapacityUtilization { get; set; } // Percentage
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Notes { get; set; }
    
    // Trainer information
    public string TrainerIds { get; set; } = string.Empty; // Comma-separated
    public string TrainerNames { get; set; } = string.Empty; // Comma-separated
    public List<ClassroomTrainerDto> Trainers { get; set; } = new();
    
    // Session information
    public List<ClassroomSessionDto> Sessions { get; set; } = new();
    
    // Audit fields
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public string? UpdatedByName { get; set; }
}
