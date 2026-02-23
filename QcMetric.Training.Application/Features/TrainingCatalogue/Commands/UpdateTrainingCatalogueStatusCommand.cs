using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingCatalogue.Commands;

public record UpdateTrainingCatalogueStatusCommand(Guid Id, UpdateTrainingCatalogueStatusRequest Request) : ICommand<ValueDataResponse<TrainingCatalogueDto>>
{
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
