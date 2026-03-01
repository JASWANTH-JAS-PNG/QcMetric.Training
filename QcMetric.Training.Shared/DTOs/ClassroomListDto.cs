namespace QcMetric.Training.Shared.DTOs;

/// <summary>
/// Lightweight DTO for classroom list/card view
/// </summary>
public class ClassroomListDto
{
    public Guid Id { get; set; }
    public string ClassroomCode { get; set; } = string.Empty;
    public string TrainingTitle { get; set; } = string.Empty;
    public string TrainingCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusDisplay { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string TrainerNames { get; set; } = string.Empty; // Comma-separated
    public int TotalAttendees { get; set; }
    public int TotalCapacity { get; set; }
    public decimal CapacityUtilization { get; set; }
    public int SessionCount { get; set; }
    public int AttachmentCount { get; set; }
}
