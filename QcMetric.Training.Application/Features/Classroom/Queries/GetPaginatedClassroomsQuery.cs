using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Classroom.Queries;

/// <summary>
/// Query to get paginated classrooms
/// </summary>
public class GetPaginatedClassroomsQuery : IQuery<(List<ClassroomListDto> Items, int TotalCount)>
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SearchTerm { get; set; }
    public string? Status { get; set; }
    public string? Category { get; set; }
    public string? Department { get; set; }
    public string? SortBy { get; set; }
    public string? SortDirection { get; set; }

    // IQuery required properties
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
