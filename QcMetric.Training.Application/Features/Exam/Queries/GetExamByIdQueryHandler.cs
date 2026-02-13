using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Exam.Queries;

public class GetExamByIdQueryHandler : IQueryHandler<GetExamByIdQuery, ValueDataResponse<ExamDto>>
{
    private readonly IExamRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetExamByIdQueryHandler(
        IExamRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<ExamDto>> HandleAsync(GetExamByIdQuery query, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<ExamDto>.Failure("Invalid tenant information");
        }

        var exam = await _repository.GetByIdWithQuestionsAsync(query.Id, Guid.Parse(tenantId));

        if (exam == null)
        {
            return ValueDataResponse<ExamDto>.Failure("Exam not found");
        }

        var dto = ExamMapper.ToDto(exam);

        return ValueDataResponse<ExamDto>.Success(dto, "Exam retrieved successfully");
    }
}
