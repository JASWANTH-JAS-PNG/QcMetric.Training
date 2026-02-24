using QcMetric.Platform.Abstractions.Handlers;

namespace QcMetric.Training.Application.Features.Curriculums.Commands;

public class DeleteCurriculumTrainingCommand : ICommand<bool>
{
    public Guid CurriculumId { get; set; }
    public Guid CurriculumTrainingId { get; set; }

    // ICommand required properties
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
