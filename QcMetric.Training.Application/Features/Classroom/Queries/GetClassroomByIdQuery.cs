using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Classroom.Queries;

/// <summary>
/// Query to get a classroom by ID
/// </summary>
public class GetClassroomByIdQuery : IQuery<ClassroomDto?>
{
    public Guid Id { get; set; }

    // IQuery required properties
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
