using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Curriculums.Commands;

public class CreateCurriculumCommand : ICommand<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CurriculumCode { get; set; } = string.Empty;
    public string VersionNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;

    public List<CreateCurriculumTrainingDto> Trainings { get; set; } = new();

    // ICommand required properties
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
