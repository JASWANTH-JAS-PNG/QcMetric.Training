using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.TrainingCatalogue.Queries;

public record GetTrainingCatalogueStatsQuery() : IQuery<ValueDataResponse<TrainingCatalogueStatsDto>>
{
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
