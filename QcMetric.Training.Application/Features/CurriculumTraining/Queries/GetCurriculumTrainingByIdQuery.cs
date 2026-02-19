using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs.SharedMetadata;

namespace QcMetric.Training.Application.Features.CurriculumTraining.Queries;

public class GetCurriculumTrainingByIdQuery : IQuery<CurriculumTrainingDto?>
{
    public GetCurriculumTrainingByIdQuery(Guid curriculumId, Guid trainingId)
    {
        CurriculumId = curriculumId;
        TrainingId = trainingId;
    }

    public Guid CurriculumId { get; }
    public Guid TrainingId { get; }

    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
