using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingAssignment.Queries;

public class GetTrainingAssignmentSummariesQueryHandler
    : IQueryHandler<GetTrainingAssignmentSummariesQuery, ValueDataResponse<List<TrainingAssignmentSummaryDto>>>
{
    private readonly ITrainingAssignmentRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetTrainingAssignmentSummariesQueryHandler(
        ITrainingAssignmentRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<List<TrainingAssignmentSummaryDto>>> HandleAsync(
        GetTrainingAssignmentSummariesQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
            return ValueDataResponse<List<TrainingAssignmentSummaryDto>>.Failure("Invalid tenant information");

        var summaries = await _repository.GetSummariesAsync(
            Guid.Parse(tenantId),
            request.SearchTerm,
            request.TrainingType,
            request.AssignmentLevel);

        return ValueDataResponse<List<TrainingAssignmentSummaryDto>>.Success(
            summaries, "Assignment summaries retrieved successfully");
    }
}
