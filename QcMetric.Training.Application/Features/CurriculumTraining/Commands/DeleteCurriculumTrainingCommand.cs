using QcMetric.Platform.Abstractions.Handlers;

namespace QcMetric.Training.Application.Features.CurriculumTraining.Commands;

public class DeleteCurriculumTrainingCommand : ICommand<bool>
{
    public DeleteCurriculumTrainingCommand(Guid curriculumId, Guid trainingId)
    {
        CurriculumId = curriculumId;
        TrainingId = trainingId;
    }

    public Guid CurriculumId { get; }
    public Guid TrainingId { get; }

    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
