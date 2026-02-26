using QcMetric.Platform.Abstractions.Handlers;

namespace QcMetric.Training.Application.Features.Classroom.Commands;

/// <summary>
/// Command to schedule a classroom (move from Draft to Scheduled)
/// </summary>
public class ScheduleClassroomCommand : ICommand<bool>
{
    public Guid ClassroomId { get; set; }
    public bool SendNotifications { get; set; } = true;

    // ICommand required properties
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
