using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Classroom.Commands;
using QcMetric.Training.Domain.Enums;

namespace QcMetric.Training.Application.Features.Classroom.Handlers;

/// <summary>
/// Handler to update the status of a classroom
/// </summary>
public class UpdateClassroomStatusCommandHandler : ICommandHandler<UpdateClassroomStatusCommand, bool>
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ITenantContextAccessor _tenantAccessor;
    private readonly ILogger<UpdateClassroomStatusCommandHandler> _logger;

    private static readonly HashSet<string> ValidStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        nameof(ClassroomStatus.Draft),
        nameof(ClassroomStatus.Scheduled),
        nameof(ClassroomStatus.InProgress),
        nameof(ClassroomStatus.Completed),
        nameof(ClassroomStatus.Cancelled)
    };

    public UpdateClassroomStatusCommandHandler(
        IClassroomRepository classroomRepository,
        ITenantContextAccessor tenantAccessor,
        ILogger<UpdateClassroomStatusCommandHandler> logger)
    {
        _classroomRepository = classroomRepository;
        _tenantAccessor = tenantAccessor;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(UpdateClassroomStatusCommand command, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating status of classroom {ClassroomId} to {Status}",
            command.ClassroomId, command.Status);

        // Validate the status value
        if (!ValidStatuses.Contains(command.Status))
        {
            _logger.LogWarning("Invalid status value {Status} for classroom {ClassroomId}",
                command.Status, command.ClassroomId);
            throw new InvalidOperationException(
                $"Invalid status '{command.Status}'. Valid values are: {string.Join(", ", ValidStatuses)}");
        }

        var classroom = await _classroomRepository.GetByIdAsync(command.ClassroomId, cancellationToken);
        if (classroom == null)
        {
            _logger.LogWarning("Classroom {ClassroomId} not found", command.ClassroomId);
            return false;
        }

        // Parse the new status
        var newStatus = Enum.Parse<ClassroomStatus>(command.Status, ignoreCase: true);

        // Prevent updating if already in the same status
        if (classroom.Status == newStatus)
        {
            _logger.LogInformation("Classroom {ClassroomId} is already in status {Status}",
                command.ClassroomId, command.Status);
            return true;
        }

        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";

        classroom.Status = newStatus;
        classroom.StatusChangedAt = DateTime.UtcNow;
        classroom.StatusChangedBy = userId;
        classroom.UpdatedAt = DateTime.UtcNow;
        classroom.UpdatedBy = userId;

        await _classroomRepository.UpdateAsync(classroom, cancellationToken);

        _logger.LogInformation("Classroom {ClassroomId} status updated to {Status} by {UserId}",
            command.ClassroomId, command.Status, userId);

        return true;
    }
}
