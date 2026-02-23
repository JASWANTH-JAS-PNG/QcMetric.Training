using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingCatalogue.Queries;

public record GetAllTrainingCataloguesQuery(
    PaginationParameters Pagination,
    string? SearchTerm,
    string? Status,
    string? Category,
    string? TrainingType,
    string? DeliveryMode,
    bool? IsActive) : IQuery<PaginatedListResponse<TrainingCatalogueDto>>
{
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
