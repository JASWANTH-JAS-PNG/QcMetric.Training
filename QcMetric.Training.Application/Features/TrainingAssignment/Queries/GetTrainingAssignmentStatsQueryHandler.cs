using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingAssignment.Queries;

public class GetTrainingAssignmentStatsQueryHandler
    : IQueryHandler<GetTrainingAssignmentStatsQuery, ValueDataResponse<TrainingAssignmentStatsDto>>
{
    private readonly ITrainingAssignmentRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetTrainingAssignmentStatsQueryHandler(
        ITrainingAssignmentRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<TrainingAssignmentStatsDto>> HandleAsync(
        GetTrainingAssignmentStatsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
            return ValueDataResponse<TrainingAssignmentStatsDto>.Failure("Invalid tenant information");

        var stats = await _repository.GetStatsAsync(Guid.Parse(tenantId));

        return ValueDataResponse<TrainingAssignmentStatsDto>.Success(stats, "Assignment statistics retrieved successfully");
    }
}
