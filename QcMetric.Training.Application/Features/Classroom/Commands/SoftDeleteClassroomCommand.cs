using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Abstractions.Handlers;

namespace QcMetric.Training.Application.Features.Classroom.Commands;

/// <summary>
/// Command to soft delete a classroom
/// </summary>
public class SoftDeleteClassroomCommand : ICommand<bool>
{
    public Guid Id { get; set; }

    // ICommand required properties
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
