using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingGroup.Queries;

public class GetTrainingGroupStatsQueryHandler : IQueryHandler<GetTrainingGroupStatsQuery, ValueDataResponse<TrainingGroupStatsDto>>
{
    private readonly ITrainingGroupRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetTrainingGroupStatsQueryHandler(
        ITrainingGroupRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<TrainingGroupStatsDto>> HandleAsync(GetTrainingGroupStatsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<TrainingGroupStatsDto>.Failure("Invalid tenant information");
        }

        var tenantGuid = Guid.Parse(tenantId);

        var totalGroups = await _repository.GetTotalGroupsCountAsync(tenantGuid);
        var activeGroups = await _repository.GetActiveGroupsCountAsync(tenantGuid);
        var totalMembers = await _repository.GetTotalMembersCountAsync(tenantGuid);
        var trainingsAssigned = await _repository.GetTotalTrainingsAssignedAsync(tenantGuid);

        var stats = new TrainingGroupStatsDto
        {
            TotalGroups = totalGroups,
            ActiveGroups = activeGroups,
            InactiveGroups = totalGroups - activeGroups,
            TotalMembers = totalMembers,
            TrainingsAssigned = trainingsAssigned
        };

        return ValueDataResponse<TrainingGroupStatsDto>.Success(stats, "Training group statistics retrieved successfully");
    }
}
