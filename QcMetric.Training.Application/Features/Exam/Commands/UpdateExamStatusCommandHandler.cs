using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Enums;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Exam.Commands;

public class UpdateExamStatusCommandHandler : ICommandHandler<UpdateExamStatusCommand, ValueDataResponse<ExamDto>>
{
    private readonly IExamRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public UpdateExamStatusCommandHandler(
        IExamRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<ExamDto>> HandleAsync(UpdateExamStatusCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<ExamDto>.Failure("Invalid tenant information");
        }

        var existing = await _repository.GetByIdWithQuestionsAsync(request.Id, Guid.Parse(tenantId));
        if (existing == null)
        {
            return ValueDataResponse<ExamDto>.Failure("Exam not found");
        }

        // Validate status transition
        if (!Enum.TryParse<ExamStatus>(request.Request.Status, out var newStatus))
        {
            return ValueDataResponse<ExamDto>.Failure("Invalid status value");
        }

        // Business rule: Cannot activate an exam without questions
        if (newStatus == ExamStatus.Active && existing.QuestionCount == 0)
        {
            return ValueDataResponse<ExamDto>.Failure("Cannot activate an exam without questions");
        }

        existing.Status = newStatus;
        existing.UpdatedAt = DateTime.UtcNow;
        existing.UpdatedBy = userId;

        var updated = await _repository.UpdateAsync(existing);
        var dto = ExamMapper.ToDto(updated);

        return ValueDataResponse<ExamDto>.Success(dto, $"Exam status updated to {newStatus}");
    }
}
