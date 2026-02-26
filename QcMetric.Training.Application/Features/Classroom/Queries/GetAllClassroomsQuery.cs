using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Classroom.Queries;

/// <summary>
/// Query to get all classrooms with optional filtering
/// </summary>
public class GetAllClassroomsQuery : IQuery<List<ClassroomListDto>>
{
    public string? SearchTerm { get; set; }
    public string? Status { get; set; }
    public string? Category { get; set; }
    public string? Department { get; set; }

    // IQuery required properties
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
