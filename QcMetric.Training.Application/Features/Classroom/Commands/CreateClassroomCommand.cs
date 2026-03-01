using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs.Requests;

namespace QcMetric.Training.Application.Features.Classroom.Commands;

/// <summary>
/// Command to create a new classroom with sessions
/// </summary>
public class CreateClassroomCommand : ICommand<Guid>
{
    public Guid TrainingId { get; set; }
    /// <summary>Optional override for training title (falls back to catalogue if null)</summary>
    public string? TrainingTitle { get; set; }
    /// <summary>Optional override for training code (falls back to catalogue if null)</summary>
    public string? TrainingCode { get; set; }
    /// <summary>Optional override for description (falls back to catalogue if null)</summary>
    public string? Description { get; set; }
    public string? Notes { get; set; }
    public string? Category { get; set; }
    public string? DeliveryMode { get; set; }
    public List<TrainerRequest> Trainers { get; set; } = new();
    public List<CreateSessionRequest> Sessions { get; set; } = new();

    // ICommand required properties
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
