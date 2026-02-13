using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.TrainingGroup.Queries;

public class GetTrainingGroupByIdQueryHandler : IQueryHandler<GetTrainingGroupByIdQuery, ValueDataResponse<TrainingGroupDto>>
{
    private readonly ITrainingGroupRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetTrainingGroupByIdQueryHandler(
        ITrainingGroupRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<TrainingGroupDto>> HandleAsync(GetTrainingGroupByIdQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<TrainingGroupDto>.Failure("Invalid tenant information");
        }

        var entity = await _repository.GetByIdWithUsersAsync(request.Id, Guid.Parse(tenantId));
        if (entity == null)
        {
            return ValueDataResponse<TrainingGroupDto>.Failure("Training group not found");
        }

        var dto = TrainingGroupMapper.ToDto(entity);

        return ValueDataResponse<TrainingGroupDto>.Success(dto, "Training group retrieved successfully");
    }
}
