using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.ExternalClientMaster.Queries;

public record GetAllExternalClientMastersQuery(PaginationParameters Pagination, string? SearchTerm, string? Status) : IQuery<PaginatedListResponse<ExternalClientMasterDto>>
{
    // IQuery properties
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
