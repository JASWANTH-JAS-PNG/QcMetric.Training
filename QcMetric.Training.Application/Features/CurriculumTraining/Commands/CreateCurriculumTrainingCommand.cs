using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs.SharedMetadata;

namespace QcMetric.Training.Application.Features.CurriculumTraining.Commands;

public class CreateCurriculumTrainingCommand : ICommand<bool>
{
    public CreateCurriculumTrainingCommand(CurriculumTrainingDto dto) => Dto = dto;

    public CurriculumTrainingDto Dto { get; }

    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
