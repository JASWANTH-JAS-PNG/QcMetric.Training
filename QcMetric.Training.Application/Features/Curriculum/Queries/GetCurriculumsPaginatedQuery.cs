using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.Curriculums.Queries;

/// <summary>
/// Query to get paginated curriculums with optional search
/// </summary>
public class GetCurriculumsPaginatedQuery : IQuery<PaginatedListResponse<CurriculumDto>>
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? SearchTerm { get; set; }

    // IQuery required properties (from platform)
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
