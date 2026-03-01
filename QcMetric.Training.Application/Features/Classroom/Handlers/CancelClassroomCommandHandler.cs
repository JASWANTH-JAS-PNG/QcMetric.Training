using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Classroom.Commands;

namespace QcMetric.Training.Application.Features.Classroom.Handlers;

/// <summary>
/// Handler for cancelling a classroom
/// </summary>
public class CancelClassroomCommandHandler : ICommandHandler<CancelClassroomCommand, bool>
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ITenantContextAccessor _tenantAccessor;
    private readonly ILogger<CancelClassroomCommandHandler> _logger;

    public CancelClassroomCommandHandler(
        IClassroomRepository classroomRepository,
        ITenantContextAccessor tenantAccessor,
        ILogger<CancelClassroomCommandHandler> logger)
    {
        _classroomRepository = classroomRepository;
        _tenantAccessor = tenantAccessor;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(CancelClassroomCommand command, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Cancelling classroom {ClassroomId}. Reason: {Reason}", 
            command.ClassroomId, command.Reason);

        var classroom = await _classroomRepository.GetByIdAsync(command.ClassroomId, cancellationToken);
        if (classroom == null)
        {
            _logger.LogWarning("Classroom {ClassroomId} not found", command.ClassroomId);
            return false;
        }

        // Validate classroom can be cancelled
        if (classroom.Status == ClassroomStatus.Completed)
        {
            _logger.LogWarning("Classroom {ClassroomId} cannot be cancelled. Already completed", command.ClassroomId);
            throw new InvalidOperationException("Cannot cancel a completed classroom");
        }

        if (classroom.Status == ClassroomStatus.Cancelled)
        {
            _logger.LogWarning("Classroom {ClassroomId} is already cancelled", command.ClassroomId);
            return true; // Already cancelled, consider it success
        }

        // Update status
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";

        classroom.Status = ClassroomStatus.Cancelled;
        classroom.StatusChangedAt = DateTime.UtcNow;
        classroom.StatusChangedBy = userId;
        classroom.Notes = string.IsNullOrEmpty(classroom.Notes) 
            ? $"Cancelled: {command.Reason}" 
            : $"{classroom.Notes}\n\nCancelled: {command.Reason}";
        classroom.UpdatedAt = DateTime.UtcNow;
        classroom.UpdatedBy = userId;

        await _classroomRepository.UpdateAsync(classroom, cancellationToken);

        _logger.LogInformation("Successfully cancelled classroom {ClassroomId}", command.ClassroomId);

        // TODO: Send notifications if command.SendNotifications is true
        if (command.SendNotifications)
        {
            _logger.LogInformation("Notification sending requested for cancelled classroom {ClassroomId}", command.ClassroomId);
            // Implement notification logic here
        }

        return true;
    }
}
