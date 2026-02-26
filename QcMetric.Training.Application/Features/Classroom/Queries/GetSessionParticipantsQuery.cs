using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Classroom.Queries;

/// <summary>
/// Query to get all participants for a specific session
/// </summary>
public class GetSessionParticipantsQuery : IQuery<List<ClassroomParticipantDto>>
{
    public Guid ClassroomId { get; set; }
    public Guid SessionId { get; set; }

    // IQuery required properties
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
