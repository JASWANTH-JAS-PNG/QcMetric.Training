using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingAssignment.Commands;

public record DeleteTrainingAssignmentCommand(Guid Id) : ICommand<DataResponse>
{
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
