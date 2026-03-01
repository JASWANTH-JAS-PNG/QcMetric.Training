namespace QcMetric.Training.Shared.DTOs;

/// <summary>
/// DTO for classroom trainer
/// </summary>
public class ClassroomTrainerDto
{
    public Guid Id { get; set; }
    public Guid ClassroomId { get; set; }
    public Guid? TrainerId { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public string? TrainerEmail { get; set; }
    public string? Department { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; }
    public DateTime AssignedAt { get; set; }
    public string AssignedBy { get; set; } = string.Empty;
    public string AssignedByName { get; set; } = string.Empty;
    public DateTime? RemovedAt { get; set; }
    public Guid? RemovedBy { get; set; }
    public string? RemovedByName { get; set; }
    public string? RemovalReason { get; set; }
    public int SessionsConducted { get; set; }

    // Audit fields
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public string? UpdatedByName { get; set; }
}
