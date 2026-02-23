using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Curriculums.Queries;

public class GetAllCurriculumsQuery : IQuery<List<CurriculumDto>>
{
    // No parameters for now - placeholder for future filters
    // IQuery required properties (from platform)
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
