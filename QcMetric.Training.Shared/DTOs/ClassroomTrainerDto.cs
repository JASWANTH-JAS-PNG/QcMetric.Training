namespace QcMetric.Training.Shared.DTOs;

/// <summary>
/// DTO for classroom trainer
/// </summary>
public class ClassroomTrainerDto
{
    public Guid Id { get; set; }
    public Guid ClassroomId { get; set; }
    public string TrainerId { get; set; } = string.Empty;
    public string TrainerName { get; set; } = string.Empty;
    public string? TrainerEmail { get; set; }
    public bool IsActive { get; set; }
    public DateTime AssignedAt { get; set; }
    public string AssignedBy { get; set; } = string.Empty;
    public string AssignedByName { get; set; } = string.Empty;
    public DateTime? RemovedAt { get; set; }
    public string? RemovedBy { get; set; }
    public string? RemovedByName { get; set; }
    public string? RemovalReason { get; set; }
    public int SessionsConducted { get; set; }
}
