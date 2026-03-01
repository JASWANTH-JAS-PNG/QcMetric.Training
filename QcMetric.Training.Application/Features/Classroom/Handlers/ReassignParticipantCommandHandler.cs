using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Classroom.Commands;

namespace QcMetric.Training.Application.Features.Classroom.Handlers;

/// <summary>
/// Handler for reassigning a participant from one session to another
/// </summary>
public class ReassignParticipantCommandHandler : ICommandHandler<ReassignParticipantCommand, bool>
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ITenantContextAccessor _tenantAccessor;
    private readonly ILogger<ReassignParticipantCommandHandler> _logger;

    public ReassignParticipantCommandHandler(
        IClassroomRepository classroomRepository,
        ITenantContextAccessor tenantAccessor,
        ILogger<ReassignParticipantCommandHandler> logger)
    {
        _classroomRepository = classroomRepository;
        _tenantAccessor = tenantAccessor;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(
        ReassignParticipantCommand command,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Reassigning participant {ParticipantId} from session {CurrentSessionId} to {NewSessionId}",
            command.ParticipantId,
            command.CurrentSessionId,
            command.NewSessionId);

        // Validation 1: Get the participant
        var participant = await _classroomRepository.GetParticipantByIdAsync(command.ParticipantId, cancellationToken);
        if (participant == null)
        {
            throw new InvalidOperationException($"Participant with ID '{command.ParticipantId}' not found.");
        }

        // Validation 2: Verify participant belongs to current session
        if (participant.SessionId != command.CurrentSessionId)
        {
            throw new InvalidOperationException(
                $"Participant does not belong to the specified current session. " +
                $"Participant session: {participant.SessionId}, Specified session: {command.CurrentSessionId}");
        }

        // Validation 3: Get current and new sessions
        var currentSession = await _classroomRepository.GetSessionByIdAsync(command.CurrentSessionId, cancellationToken);
        if (currentSession == null)
        {
            throw new InvalidOperationException($"Current session with ID '{command.CurrentSessionId}' not found.");
        }

        var newSession = await _classroomRepository.GetSessionByIdAsync(command.NewSessionId, cancellationToken);
        if (newSession == null)
        {
            throw new InvalidOperationException($"New session with ID '{command.NewSessionId}' not found.");
        }

        // Validation 4: Verify both sessions belong to the same classroom
        if (currentSession.ClassroomId != newSession.ClassroomId)
        {
            throw new InvalidOperationException(
                "Cannot reassign participant to a session in a different classroom. " +
                $"Current session classroom: {currentSession.ClassroomId}, " +
                $"New session classroom: {newSession.ClassroomId}");
        }

        // Validation 5: Verify classroom matches the command
        if (currentSession.ClassroomId != command.ClassroomId)
        {
            throw new InvalidOperationException(
                $"Sessions do not belong to the specified classroom {command.ClassroomId}.");
        }

        // Validation 6: Check new session start time - can only reassign before session starts
        if (newSession.StartDateTime <= DateTime.UtcNow)
        {
            throw new InvalidOperationException(
                $"Cannot reassign to session '{newSession.SessionName}' because it has already started or passed. " +
                $"Session start time: {newSession.StartDateTime:yyyy-MM-dd HH:mm:ss}, Current time: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}");
        }

         if (participant.AttendanceStatus.Equals("Present", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Cannot reassign participant '{participant.FullName}' because attendance is marked as 'Present'. " +
                $"Only participants with status 'NotMarked', 'Absent', 'Excused', or 'Late' can be reassigned.");
        }

        // Validation 8: Check if new session has capacity
        var currentParticipantCount = newSession.Participants?.Count ?? 0;
        if (newSession.MaxParticipants > 0 && currentParticipantCount >= newSession.MaxParticipants)
        {
            throw new InvalidOperationException(
                $"Cannot reassign to session '{newSession.SessionName}' because it has reached maximum capacity. " +
                $"Current: {currentParticipantCount}, Max: {newSession.MaxParticipants}");
        }

        // Validation 9: Check if participant is already in the new session
        var alreadyInNewSession = newSession.Participants?.Any(p => p.UserId == participant.UserId) ?? false;
        if (alreadyInNewSession)
        {
            throw new InvalidOperationException(
                $"Participant '{participant.FullName}' is already assigned to session '{newSession.SessionName}'.");
        }

        // Perform the reassignment
        participant.PreviousSessionId = command.CurrentSessionId;
        participant.SessionId = command.NewSessionId;
        participant.ReassignmentReason = command.Reason;
        participant.ReassignedAt = DateTime.UtcNow;
        participant.ReassignedBy = Guid.TryParse(_tenantAccessor.TenantContext?.UserId, out var reassignedByGuid) ? reassignedByGuid : (Guid?)null;
        participant.AttendanceStatus = "NotMarked"; // Reset attendance status
        participant.UpdatedAt = DateTime.UtcNow;
        participant.UpdatedBy = _tenantAccessor.TenantContext?.UserId ?? "System";

        // Update session participant counts
        if (currentSession.CurrentParticipants > 0)
        {
            currentSession.CurrentParticipants--;
        }
        newSession.CurrentParticipants++;

        // Get the classroom to update
        var classroom = await _classroomRepository.GetByIdAsync(command.ClassroomId, cancellationToken);
        if (classroom != null)
        {
            classroom.UpdatedAt = DateTime.UtcNow;
            classroom.UpdatedBy = _tenantAccessor.TenantContext?.UserId ?? "System";
            await _classroomRepository.UpdateAsync(classroom, cancellationToken);
        }

        _logger.LogInformation(
            "Successfully reassigned participant {ParticipantId} ({FullName}) from session {CurrentSession} to {NewSession}. Reason: {Reason}",
            command.ParticipantId,
            participant.FullName,
            currentSession.SessionName,
            newSession.SessionName,
            command.Reason);

        return true;
    }
}
