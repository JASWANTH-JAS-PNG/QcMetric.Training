using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.ExternalClientMaster.Queries;

public record GetExternalClientMasterByIdQuery(Guid Id) : IQuery<ValueDataResponse<ExternalClientMasterDto>>
{
    // IQuery properties
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
