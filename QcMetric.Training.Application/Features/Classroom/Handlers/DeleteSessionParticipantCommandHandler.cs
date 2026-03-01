using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Classroom.Commands;

namespace QcMetric.Training.Application.Features.Classroom.Handlers;

/// <summary>
/// Handler for soft deleting (removing) a participant from a session
/// </summary>
public class DeleteSessionParticipantCommandHandler : ICommandHandler<DeleteSessionParticipantCommand, bool>
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ITenantContextAccessor _tenantAccessor;
    private readonly ILogger<DeleteSessionParticipantCommandHandler> _logger;

    public DeleteSessionParticipantCommandHandler(
        IClassroomRepository classroomRepository,
        ITenantContextAccessor tenantAccessor,
        ILogger<DeleteSessionParticipantCommandHandler> logger)
    {
        _classroomRepository = classroomRepository;
        _tenantAccessor = tenantAccessor;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(
        DeleteSessionParticipantCommand command,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Deleting participant {ParticipantId} from session {SessionId} in classroom {ClassroomId}",
            command.ParticipantId,
            command.SessionId,
            command.ClassroomId);

        // Validation 1: Get the participant
        var participant = await _classroomRepository.GetParticipantByIdAsync(command.ParticipantId, cancellationToken);
        if (participant == null)
        {
            throw new InvalidOperationException($"Participant with ID '{command.ParticipantId}' not found.");
        }

        // Validation 2: Verify participant belongs to the specified session
        if (participant.SessionId != command.SessionId)
        {
            throw new InvalidOperationException(
                $"Participant does not belong to the specified session. " +
                $"Participant session: {participant.SessionId}, Specified session: {command.SessionId}");
        }

        // Validation 3: Verify participant is not already deleted
        if (participant.IsDeleted)
        {
            throw new InvalidOperationException(
                $"Participant '{participant.FullName}' has already been deleted from the session.");
        }

        // Validation 4: Get the session to verify it exists and belongs to the classroom
        var session = await _classroomRepository.GetSessionByIdAsync(command.SessionId, cancellationToken);
        if (session == null)
        {
            throw new InvalidOperationException($"Session with ID '{command.SessionId}' not found.");
        }

        // Validation 5: Verify classroom matches
        if (session.ClassroomId != command.ClassroomId)
        {
            throw new InvalidOperationException(
                $"Session does not belong to the specified classroom {command.ClassroomId}.");
        }

        // Validation 6: Check if attendance has been marked (warn but allow deletion)
        if (!string.IsNullOrEmpty(participant.AttendanceStatus) && 
            !participant.AttendanceStatus.Equals("NotMarked", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning(
                "Deleting participant {ParticipantId} with attendance status '{AttendanceStatus}' from session {SessionId}",
                command.ParticipantId,
                participant.AttendanceStatus,
                command.SessionId);
        }

        // Perform soft delete
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";

        participant.IsDeleted = true;
        participant.DeletedAt = DateTime.UtcNow;
        participant.DeletedBy = userId;
        participant.UpdatedAt = DateTime.UtcNow;
        participant.UpdatedBy = userId;

        // Update session participant count
        if (session.CurrentParticipants > 0)
        {
            session.CurrentParticipants--;
        }

        // Get the classroom to update
        var classroom = await _classroomRepository.GetByIdAsync(command.ClassroomId, cancellationToken);
        if (classroom != null)
        {
            classroom.UpdatedAt = DateTime.UtcNow;
            classroom.UpdatedBy = userId;
            await _classroomRepository.UpdateAsync(classroom, cancellationToken);
        }

        _logger.LogInformation(
            "Successfully soft deleted participant {ParticipantId} ({FullName}) from session {SessionName}. Reason: {Reason}",
            command.ParticipantId,
            participant.FullName,
            session.SessionName,
            command.Reason ?? "Not provided");

        return true;
    }
}
