using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.TrainingGroup.Commands;

public class DeleteTrainingGroupCommandHandler : ICommandHandler<DeleteTrainingGroupCommand, ValueDataResponse<bool>>
{
    private readonly ITrainingGroupRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public DeleteTrainingGroupCommandHandler(
        ITrainingGroupRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<bool>> HandleAsync(DeleteTrainingGroupCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<bool>.Failure("Invalid tenant information");
        }

        var existing = await _repository.GetByIdAsync(request.Id, Guid.Parse(tenantId));
        if (existing == null)
        {
            return ValueDataResponse<bool>.Failure("Training group not found");
        }

        await _repository.DeleteAsync(request.Id, Guid.Parse(tenantId), userId);

        return ValueDataResponse<bool>.Success(true, "Training group deleted successfully");
    }
}
