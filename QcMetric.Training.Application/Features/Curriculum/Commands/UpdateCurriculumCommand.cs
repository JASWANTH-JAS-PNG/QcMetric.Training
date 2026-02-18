using QcMetric.Platform.Abstractions.Handlers;

namespace QcMetric.Training.Application.Features.Curriculums.Commands;

public class UpdateCurriculumCommand : ICommand<bool>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // ICommand required properties
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
