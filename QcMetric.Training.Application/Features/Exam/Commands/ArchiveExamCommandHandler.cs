using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Enums;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Exam.Commands;

public class ArchiveExamCommandHandler : ICommandHandler<ArchiveExamCommand, ValueDataResponse<ExamDto>>
{
    private readonly IExamRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public ArchiveExamCommandHandler(
        IExamRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<ExamDto>> HandleAsync(ArchiveExamCommand request, CancellationToken cancellationToken)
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

        // Check if already archived
        if (existing.IsArchived)
        {
            return ValueDataResponse<ExamDto>.Failure("Exam is already archived");
        }

        // Archive the exam
        existing.IsArchived = true;
        existing.ArchivedAt = DateTime.UtcNow;
        existing.ArchivedBy = userId;
        existing.ArchiveNotes = request.Request?.Notes;
        existing.Status = ExamStatus.Inactive;
        existing.IsActive = false;
        existing.UpdatedAt = DateTime.UtcNow;
        existing.UpdatedBy = userId;

        var updated = await _repository.UpdateAsync(existing);
        var dto = ExamMapper.ToDto(updated);

        return ValueDataResponse<ExamDto>.Success(dto, "Exam archived successfully");
    }
}
