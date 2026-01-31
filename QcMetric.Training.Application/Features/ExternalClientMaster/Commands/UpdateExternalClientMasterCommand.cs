using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;

namespace QcMetric.Training.Application.Features.ExternalClientMaster.Commands;

public record UpdateExternalClientMasterCommand(Guid Id, UpdateExternalClientMasterRequest Request) : ICommand<ValueDataResponse<ExternalClientMasterDto>>
{
    // ICommand properties
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
