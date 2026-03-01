using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs.Requests;

namespace QcMetric.Training.Application.Features.Classroom.Commands;

/// <summary>
/// Command to update an existing classroom
/// </summary>
public class UpdateClassroomCommand : ICommand<bool>
{
    public Guid Id { get; set; }
    public string? TrainingTitle { get; set; }
    public string? TrainingCode { get; set; }
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public string? Department { get; set; }
    public string? Category { get; set; }
    public string? DeliveryMode { get; set; }
    public List<TrainerRequest>? Trainers { get; set; }
    public List<UpdateSessionRequest>? Sessions { get; set; }

    // ICommand required properties
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
