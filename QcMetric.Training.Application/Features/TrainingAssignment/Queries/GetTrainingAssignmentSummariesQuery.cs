using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingAssignment.Queries;

public record GetTrainingAssignmentSummariesQuery(
    string? SearchTerm,
    string? TrainingType,
    string? AssignmentLevel) : IQuery<ValueDataResponse<List<TrainingAssignmentSummaryDto>>>
{
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
