namespace QcMetric.Training.Shared.DTOs;

/// <summary>
/// DTO for session trainer history/assignment
/// </summary>
public class SessionTrainerHistoryDto
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public string TrainerId { get; set; } = string.Empty;
    public string TrainerName { get; set; } = string.Empty;
    public string? TrainerEmail { get; set; }
    public DateTime AssignedAt { get; set; }
    public string AssignedBy { get; set; } = string.Empty;
    public string? AssignedByName { get; set; }
    public DateTime? UnassignedAt { get; set; }
    public string? UnassignedBy { get; set; }
    public string? UnassignedByName { get; set; }
    public string? UnassignReason { get; set; }
    public bool IsActive { get; set; }
    public int SessionsConducted { get; set; }
}
