using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingAssignment.Queries;

public record GetAllTrainingAssignmentsQuery(
    PaginationParameters Pagination,
    string? SearchTerm,
    string? AssignmentLevel,
    string? TrainingType,
    string? Priority,
    bool? IsActive,
    Guid? TypeId) : IQuery<PaginatedListResponse<TrainingAssignmentDto>>
{
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
