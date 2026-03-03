using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.Exam.Queries;

public class GetAllExamsQueryHandler : IQueryHandler<GetAllExamsQuery, PaginatedListResponse<ExamDto>>
{
    private readonly IExamRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetAllExamsQueryHandler(
        IExamRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<PaginatedListResponse<ExamDto>> HandleAsync(GetAllExamsQuery query, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return PaginatedListResponse<ExamDto>.Failure("Invalid tenant information");
        }

        var (items, totalCount) = await _repository.GetAllWithQuestionsAsync(
            Guid.Parse(tenantId),
            query.Pagination,
            query.SearchTerm,
            query.Status,
            query.CategoryId,
            query.IsActive,
            query.Functionality,
            query.Statuses,
            query.CategoryNames);

        var dtos = items.Select(ExamMapper.ToDto).ToList();

        return PaginatedListResponse<ExamDto>.Success(
            dtos,
            query.Pagination.PageIndex,
            query.Pagination.PageSize,
            totalCount,
            "Exams retrieved successfully");
    }
}
