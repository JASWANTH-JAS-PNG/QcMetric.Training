using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;

using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Classroom.Commands;

namespace QcMetric.Training.Application.Features.Classroom.Handlers;

/// <summary>
/// Handler for scheduling a classroom (Draft → Scheduled)
/// </summary>
public class ScheduleClassroomCommandHandler : ICommandHandler<ScheduleClassroomCommand, bool>
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<ScheduleClassroomCommandHandler> _logger;

    public ScheduleClassroomCommandHandler(
        IClassroomRepository classroomRepository,
        ITenantContext tenantContext,
        ILogger<ScheduleClassroomCommandHandler> logger)
    {
        _classroomRepository = classroomRepository;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(ScheduleClassroomCommand command, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Scheduling classroom {ClassroomId}", command.ClassroomId);

        var classroom = await _classroomRepository.GetByIdAsync(command.ClassroomId, cancellationToken);
        if (classroom == null)
        {
            _logger.LogWarning("Classroom {ClassroomId} not found", command.ClassroomId);
            return false;
        }

        // Validate classroom can be scheduled
        if (classroom.Status != "Draft")
        {
            _logger.LogWarning("Classroom {ClassroomId} cannot be scheduled. Current status: {Status}", 
                command.ClassroomId, classroom.Status);
            throw new InvalidOperationException($"Classroom cannot be scheduled from status '{classroom.Status}'");
        }

        if (!classroom.Sessions.Any())
        {
            _logger.LogWarning("Classroom {ClassroomId} has no sessions", command.ClassroomId);
            throw new InvalidOperationException("Classroom must have at least one session to be scheduled");
        }

        if (!classroom.ClassroomTrainers.Any(t => t.IsActive))
        {
            _logger.LogWarning("Classroom {ClassroomId} has no active trainers", command.ClassroomId);
            throw new InvalidOperationException("Classroom must have at least one active trainer to be scheduled");
        }

        // Update status
        classroom.Status = "Scheduled";
        classroom.StatusChangedAt = DateTime.UtcNow;
        classroom.StatusChangedBy = _tenantContext.UserId ?? "System";
        classroom.UpdatedAt = DateTime.UtcNow;
        classroom.UpdatedBy = _tenantContext.UserId ?? "System";

        await _classroomRepository.UpdateAsync(classroom, cancellationToken);

        _logger.LogInformation("Successfully scheduled classroom {ClassroomId}", command.ClassroomId);

        // TODO: Send notifications if command.SendNotifications is true
        if (command.SendNotifications)
        {
            _logger.LogInformation("Notification sending requested for classroom {ClassroomId}", command.ClassroomId);
            // Implement notification logic here
        }

        return true;
    }
}
