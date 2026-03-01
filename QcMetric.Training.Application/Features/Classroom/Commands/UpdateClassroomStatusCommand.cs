using QcMetric.Platform.Abstractions.Handlers;

namespace QcMetric.Training.Application.Features.Classroom.Commands;

/// <summary>
/// Command to update the status of a classroom
/// </summary>
public class UpdateClassroomStatusCommand : ICommand<bool>
{
    public Guid ClassroomId { get; set; }
    public string Status { get; set; } = string.Empty;

    // ICommand required properties
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
