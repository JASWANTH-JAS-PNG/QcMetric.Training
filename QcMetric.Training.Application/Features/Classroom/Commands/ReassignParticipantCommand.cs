using QcMetric.Platform.Abstractions.Handlers;

namespace QcMetric.Training.Application.Features.Classroom.Commands;

/// <summary>
/// Command to reassign a participant from one session to another
/// </summary>
public class ReassignParticipantCommand : ICommand<bool>
{
    public Guid ClassroomId { get; set; }
    public Guid ParticipantId { get; set; }
    public Guid CurrentSessionId { get; set; }
    public Guid NewSessionId { get; set; }
    public string Reason { get; set; } = string.Empty;

    // ICommand required properties
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
