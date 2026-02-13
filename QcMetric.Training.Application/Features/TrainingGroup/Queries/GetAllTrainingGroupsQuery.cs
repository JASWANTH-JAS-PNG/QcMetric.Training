using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingGroup.Queries;

public record GetAllTrainingGroupsQuery(
    PaginationParameters Pagination,
    string? SearchTerm = null,
    string? GroupType = null,
    string? Status = null,
    bool? IsActive = null) : IQuery<PaginatedListResponse<TrainingGroupDto>>
{
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
