using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingCatalogue.Commands;

public class UpdateTrainingCatalogueStatusCommandHandler : ICommandHandler<UpdateTrainingCatalogueStatusCommand, ValueDataResponse<TrainingCatalogueDto>>
{
    private readonly ITrainingCatalogueRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public UpdateTrainingCatalogueStatusCommandHandler(
        ITrainingCatalogueRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<TrainingCatalogueDto>> HandleAsync(
        UpdateTrainingCatalogueStatusCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
            return ValueDataResponse<TrainingCatalogueDto>.Failure("Invalid tenant information");

        // When archiving, require an e-signature blob path
        if (string.Equals(request.Request.Status, "Archived", StringComparison.OrdinalIgnoreCase)
            && string.IsNullOrWhiteSpace(request.Request.SignatureStorageUrl))
        {
            return ValueDataResponse<TrainingCatalogueDto>.Failure(
                "An e-signature is required before archiving a training catalogue");
        }

        var success = await _repository.UpdateStatusAsync(
            request.Id, Guid.Parse(tenantId), request.Request.Status, userId,
            request.Request.SignatureStorageUrl, request.Request.Remarks);
        if (!success)
            return ValueDataResponse<TrainingCatalogueDto>.Failure("Training catalogue not found or invalid status");

        var entity = await _repository.GetByIdWithDetailsAsync(request.Id, Guid.Parse(tenantId));
        if (entity == null)
            return ValueDataResponse<TrainingCatalogueDto>.Failure("Training catalogue not found after update");

        var dto = new TrainingCatalogueDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Code = entity.Code,
            Status = entity.Status.ToString(),
            IsActive = entity.IsActive,
            UpdatedAt = entity.UpdatedAt,
            UpdatedBy = entity.UpdatedBy
        };

        return ValueDataResponse<TrainingCatalogueDto>.Success(dto, "Status updated successfully");
    }
}
