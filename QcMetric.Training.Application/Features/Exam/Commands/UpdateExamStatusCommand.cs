using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;

namespace QcMetric.Training.Application.Features.Exam.Commands;

public record UpdateExamStatusCommand(Guid Id, UpdateExamStatusRequest Request) : ICommand<ValueDataResponse<ExamDto>>
{
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
