using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Exam.Queries;

public class GetExamStatsQueryHandler : IQueryHandler<GetExamStatsQuery, ValueDataResponse<ExamStatsDto>>
{
    private readonly IExamRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetExamStatsQueryHandler(
        IExamRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<ExamStatsDto>> HandleAsync(GetExamStatsQuery query, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<ExamStatsDto>.Failure("Invalid tenant information");
        }

        var stats = await _repository.GetExamStatsAsync(Guid.Parse(tenantId));

        return ValueDataResponse<ExamStatsDto>.Success(stats, "Exam statistics retrieved successfully");
    }
}
