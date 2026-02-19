using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs.SharedMetadata;

namespace QcMetric.Training.Application.Features.CurriculumTraining.Queries;

public class GetAllCurriculumTrainingsQuery : IQuery<List<CurriculumTrainingDto>>
{
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
