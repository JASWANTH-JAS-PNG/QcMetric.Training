using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs.Requests;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingAssignment.Commands;

/// <summary>
/// Activate or deactivate an assignment (replaces Stop/Abort concept).
/// </summary>
public record ToggleAssignmentActiveCommand(Guid Id, ToggleAssignmentActiveRequest Request) : ICommand<DataResponse>
{
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
