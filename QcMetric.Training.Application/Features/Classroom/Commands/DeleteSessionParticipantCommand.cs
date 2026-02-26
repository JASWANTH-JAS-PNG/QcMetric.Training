using QcMetric.Platform.Abstractions.Handlers;

namespace QcMetric.Training.Application.Features.Classroom.Commands;

/// <summary>
/// Command to soft delete (remove) a participant from a session
/// </summary>
public class DeleteSessionParticipantCommand : ICommand<bool>
{
    public Guid ClassroomId { get; set; }
    public Guid SessionId { get; set; }
    public Guid ParticipantId { get; set; }
    public string? Reason { get; set; }

    // ICommand required properties
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
