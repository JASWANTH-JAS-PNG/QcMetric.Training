using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingCatalogue.Commands;

public class DeleteTrainingCatalogueCommandHandler : ICommandHandler<DeleteTrainingCatalogueCommand, DataResponse>
{
    private readonly ITrainingCatalogueRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public DeleteTrainingCatalogueCommandHandler(
        ITrainingCatalogueRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<DataResponse> HandleAsync(DeleteTrainingCatalogueCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
            return new DataResponse { IsSuccess = false, EndUserMessage = "Invalid tenant information" };

        var entity = await _repository.GetByIdAsync(request.Id, Guid.Parse(tenantId));
        if (entity == null)
            return new DataResponse { IsSuccess = false, EndUserMessage = "Training catalogue not found" };

        await _repository.DeleteAsync(request.Id, Guid.Parse(tenantId), userId);

        return new DataResponse
        {
            IsSuccess = true,
            EndUserMessage = "Training catalogue deleted successfully",
            AffectedRecords = 1
        };
    }
}
