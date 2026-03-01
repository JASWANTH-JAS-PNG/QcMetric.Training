using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Classroom.Commands;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.DTOs.Requests;

namespace QcMetric.Training.Application.Features.Classroom.Handlers;

/// <summary>
/// Handler for updating an existing classroom.
/// Implements insert/update/inactivate pattern for nested collections:
///   - Trainers:     Has Id → update, No Id → insert, Missing from request → inactivate (IsActive=false)
///   - Sessions:     Has Id → update, No Id → insert, Missing from request → soft-delete (IsDeleted=true)
///   - Participants: Has Id → update, No Id → insert, Missing from request → soft-delete (IsDeleted=true)
/// </summary>
public class UpdateClassroomCommandHandler : ICommandHandler<UpdateClassroomCommand, bool>
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ITenantContextAccessor _tenantAccessor;
    private readonly ILogger<UpdateClassroomCommandHandler> _logger;

    public UpdateClassroomCommandHandler(
        IClassroomRepository classroomRepository,
        ITenantContextAccessor tenantAccessor,
        ILogger<UpdateClassroomCommandHandler> logger)
    {
        _classroomRepository = classroomRepository;
        _tenantAccessor = tenantAccessor;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(UpdateClassroomCommand command, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating classroom {ClassroomId}", command.Id);

        var classroom = await _classroomRepository.GetByIdAsync(command.Id, cancellationToken);
        if (classroom == null)
        {
            _logger.LogWarning("Classroom {ClassroomId} not found", command.Id);
            return false;
        }

        var currentUserId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var now = DateTime.UtcNow;

        // ── Validations ──────────────────────────────────────────────

        // Validation 1: At least 1 session must remain
        if (command.Sessions != null && command.Sessions.Count == 0)
        {
            throw new InvalidOperationException("At least one session is required to maintain the classroom.");
        }

        // Validation 2: Every session must have a trainer assigned
        if (command.Sessions != null && command.Sessions.Any())
        {
            var sessionsWithoutTrainer = command.Sessions
                .Where(s => !s.AssignedTrainerId.HasValue || s.AssignedTrainerId == Guid.Empty)
                .ToList();

            if (sessionsWithoutTrainer.Any())
            {
                var sessionNumbers = string.Join(", ", sessionsWithoutTrainer.Select(s => s.SessionNumber));
                throw new InvalidOperationException(
                    $"All sessions must have a trainer assigned. Missing trainer in session(s): {sessionNumbers}");
            }
        }

        // Validation 3: Check for duplicate participants across sessions
        if (command.Sessions != null && command.Sessions.Any())
        {
            var allParticipants = new Dictionary<string, List<int>>();

            foreach (var session in command.Sessions)
            {
                if (session.Participants != null)
                {
                    foreach (var participant in session.Participants)
                    {
                        var key = participant.UserId.ToString();
                        if (!allParticipants.ContainsKey(key))
                            allParticipants[key] = new List<int>();
                        allParticipants[key].Add(session.SessionNumber);
                    }
                }
            }

            var duplicates = allParticipants
                .Where(kvp => kvp.Value.Count > 1)
                .Select(kvp => $"User '{kvp.Key}' is assigned to multiple sessions: {string.Join(", ", kvp.Value)}")
                .ToList();

            if (duplicates.Any())
            {
                throw new InvalidOperationException(
                    $"Participants cannot be assigned to multiple sessions in the same classroom. Violations: {string.Join("; ", duplicates)}");
            }
        }

        // ── Update classroom-level fields ────────────────────────────

        if (command.Notes != null)
            classroom.Notes = command.Notes;

        if (!string.IsNullOrWhiteSpace(command.TrainingTitle))
            classroom.TrainingTitle = command.TrainingTitle;

        if (!string.IsNullOrWhiteSpace(command.TrainingCode))
            classroom.TrainingCode = command.TrainingCode;

        if (command.Description != null)
            classroom.Description = command.Description;

        if (!string.IsNullOrWhiteSpace(command.Category))
            classroom.Category = command.Category;

        if (!string.IsNullOrWhiteSpace(command.Department))
            classroom.Department = command.Department;

        if (!string.IsNullOrWhiteSpace(command.DeliveryMode))
            classroom.DeliveryMode = command.DeliveryMode;

        // ── Trainers: Insert / Update / Inactivate ───────────────────

        if (command.Trainers != null)
        {
            ProcessTrainers(classroom, command.Trainers, currentUserId, now);
        }

        // ── Sessions: Insert / Update / Soft-Delete ──────────────────

        if (command.Sessions != null)
        {
            ProcessSessions(classroom, command.Sessions, command.Trainers, currentUserId, now);
        }

        // ── Audit fields ─────────────────────────────────────────────

        classroom.UpdatedAt = now;
        classroom.UpdatedBy = currentUserId;

        await _classroomRepository.UpdateAsync(classroom, cancellationToken);

        _logger.LogInformation("Updated classroom {ClassroomId}", command.Id);
        return true;
    }

    // ═══════════════════════════════════════════════════════════════════
    //  TRAINERS — Insert / Update / Inactivate
    // ═══════════════════════════════════════════════════════════════════

    private void ProcessTrainers(
        Domain.Entities.Classroom classroom,
        List<TrainerRequest> incomingTrainers,
        string currentUserId,
        DateTime now)
    {
        // Build a set of incoming trainer record IDs (only those with existing Ids)
        var incomingTrainerIds = incomingTrainers
            .Where(t => t.Id.HasValue && t.Id != Guid.Empty)
            .Select(t => t.Id!.Value)
            .ToHashSet();

        // 1) INACTIVATE trainers not present in the incoming list
        foreach (var existingTrainer in classroom.ClassroomTrainers)
        {
            if (existingTrainer.IsActive && !incomingTrainerIds.Contains(existingTrainer.Id))
            {
                existingTrainer.IsActive = false;
                existingTrainer.RemovedAt = now;
                existingTrainer.RemovedBy = Guid.TryParse(currentUserId, out var removedBy) ? removedBy : null;
                existingTrainer.UpdatedAt = now;
                existingTrainer.UpdatedBy = currentUserId;
                _logger.LogInformation("Inactivated trainer {TrainerId} for classroom {ClassroomId}",
                    existingTrainer.Id, classroom.Id);
            }
        }

        // 2) UPDATE existing or INSERT new trainers
        foreach (var trainerReq in incomingTrainers)
        {
            if (trainerReq.Id.HasValue && trainerReq.Id != Guid.Empty)
            {
                // Existing record → update
                var existing = classroom.ClassroomTrainers.FirstOrDefault(t => t.Id == trainerReq.Id.Value);
                if (existing != null)
                {
                    existing.TrainerId = trainerReq.TrainerId;
                    existing.TrainerName = trainerReq.TrainerName;
                    existing.TrainerEmail = trainerReq.TrainerEmail;
                    existing.Department = trainerReq.Department;
                    existing.PhoneNumber = trainerReq.PhoneNumber;
                    existing.UpdatedAt = now;
                    existing.UpdatedBy = currentUserId;

                    // Reactivate if it was previously inactive
                    if (!existing.IsActive)
                    {
                        existing.IsActive = true;
                        existing.RemovedAt = null;
                        existing.RemovedBy = null;
                        existing.RemovalReason = null;
                        _logger.LogInformation("Reactivated trainer {TrainerId} for classroom {ClassroomId}",
                            existing.Id, classroom.Id);
                    }

                    _logger.LogInformation("Updated trainer {TrainerId} for classroom {ClassroomId}",
                        existing.Id, classroom.Id);
                }
                else
                {
                    // Id provided but not found — treat as new insert
                    var newTrainer = CreateNewTrainer(classroom, trainerReq, currentUserId, now);
                    classroom.ClassroomTrainers.Add(newTrainer);
                    _logger.LogInformation("Inserted trainer (unmatched Id) {TrainerName} for classroom {ClassroomId}",
                        trainerReq.TrainerName, classroom.Id);
                }
            }
            else
            {
                // No Id → new insert
                var newTrainer = CreateNewTrainer(classroom, trainerReq, currentUserId, now);
                classroom.ClassroomTrainers.Add(newTrainer);
                _logger.LogInformation("Inserted new trainer {TrainerName} for classroom {ClassroomId}",
                    trainerReq.TrainerName, classroom.Id);
            }
        }

        // 3) Rebuild denormalized trainer fields from ACTIVE trainers
        var activeTrainers = classroom.ClassroomTrainers.Where(t => t.IsActive).ToList();
        classroom.TrainerIds = string.Join(",", activeTrainers
            .Where(t => t.TrainerId.HasValue)
            .Select(t => t.TrainerId!.Value));
        classroom.TrainerNames = string.Join(",", activeTrainers.Select(t => t.TrainerName));

        _logger.LogInformation("Processed {Count} trainers for classroom {ClassroomId}",
            incomingTrainers.Count, classroom.Id);
    }

    private ClassroomTrainer CreateNewTrainer(
        Domain.Entities.Classroom classroom,
        TrainerRequest req,
        string currentUserId,
        DateTime now)
    {
        return new ClassroomTrainer
        {
            Id = Guid.NewGuid(),
            ClassroomId = classroom.Id,
            TrainerId = req.TrainerId,
            TrainerName = req.TrainerName,
            TrainerEmail = req.TrainerEmail,
            Department = req.Department,
            PhoneNumber = req.PhoneNumber,
            IsActive = true,
            AssignedAt = now,
            AssignedBy = currentUserId,
            SessionsConducted = 0,
            TenantId = classroom.TenantId,
            PlantLocationId = classroom.PlantLocationId,
            CreatedAt = now,
            CreatedBy = currentUserId
        };
    }

    // ═══════════════════════════════════════════════════════════════════
    //  SESSIONS — Insert / Update / Soft-Delete
    // ═══════════════════════════════════════════════════════════════════

    private void ProcessSessions(
        Domain.Entities.Classroom classroom,
        List<UpdateSessionRequest> incomingSessions,
        List<TrainerRequest>? trainers,
        string currentUserId,
        DateTime now)
    {
        // Build a set of incoming session IDs (only those with existing Ids)
        var incomingSessionIds = incomingSessions
            .Where(s => s.Id.HasValue && s.Id != Guid.Empty)
            .Select(s => s.Id!.Value)
            .ToHashSet();

        // 1) SOFT-DELETE sessions not present in the incoming list
        foreach (var existingSession in classroom.Sessions)
        {
            if (!existingSession.IsDeleted && !incomingSessionIds.Contains(existingSession.Id))
            {
                existingSession.IsDeleted = true;
                existingSession.DeletedAt = now;
                existingSession.DeletedBy = currentUserId;
                existingSession.UpdatedAt = now;
                existingSession.UpdatedBy = currentUserId;

                // Also soft-delete all participants of this session
                foreach (var participant in existingSession.Participants)
                {
                    if (!participant.IsDeleted)
                    {
                        participant.IsDeleted = true;
                        participant.DeletedAt = now;
                        participant.DeletedBy = currentUserId;
                    }
                }

                _logger.LogInformation("Soft-deleted session {SessionId} for classroom {ClassroomId}",
                    existingSession.Id, classroom.Id);
            }
        }

        // 2) UPDATE existing or INSERT new sessions
        var totalCapacity = 0;
        var totalAttendees = 0;
        DateTime? earliestStart = null;
        DateTime? latestEnd = null;

        foreach (var sessionReq in incomingSessions)
        {
            var endDateTime = CalculateEndDateTime(sessionReq.StartDateTime, sessionReq.Duration, sessionReq.DurationUnit);
            ClassroomSession session;

            if (sessionReq.Id.HasValue && sessionReq.Id != Guid.Empty)
            {
                // Existing record → update
                var existing = classroom.Sessions.FirstOrDefault(s => s.Id == sessionReq.Id.Value);
                if (existing != null)
                {
                    // Reactivate if it was soft-deleted (came back in the request)
                    if (existing.IsDeleted)
                    {
                        existing.IsDeleted = false;
                        existing.DeletedAt = null;
                        existing.DeletedBy = null;
                        _logger.LogInformation("Reactivated session {SessionId} for classroom {ClassroomId}",
                            existing.Id, classroom.Id);
                    }

                    // Track trainer change
                    if (sessionReq.AssignedTrainerId.HasValue &&
                        existing.AssignedTrainerId != Guid.Empty &&
                        existing.AssignedTrainerId != sessionReq.AssignedTrainerId.Value)
                    {
                        existing.PreviousTrainerId = existing.AssignedTrainerId;
                        existing.PreviousTrainerName = existing.AssignedTrainerName;
                        existing.TrainerChangedAt = now;
                        existing.TrainerChangedBy = Guid.TryParse(currentUserId, out var changedBy) ? changedBy : null;
                    }

                    UpdateSessionFields(existing, sessionReq, trainers, currentUserId, now, endDateTime);

                    // Process participants for this session
                    ProcessParticipants(existing, sessionReq.Participants, classroom, currentUserId, now);

                    session = existing;
                    _logger.LogInformation("Updated session {SessionId}", session.Id);
                }
                else
                {
                    // Id provided but not found → create new
                    session = CreateNewSession(classroom, sessionReq, trainers, currentUserId, now, endDateTime);
                    classroom.Sessions.Add(session);
                    _logger.LogInformation("Inserted session (unmatched Id) {SessionName} for classroom {ClassroomId}",
                        sessionReq.SessionName, classroom.Id);
                }
            }
            else
            {
                // No Id → create new session
                session = CreateNewSession(classroom, sessionReq, trainers, currentUserId, now, endDateTime);
                classroom.Sessions.Add(session);
                _logger.LogInformation("Inserted new session {SessionName} for classroom {ClassroomId}",
                    sessionReq.SessionName, classroom.Id);
            }

            // Track aggregate values
            totalCapacity += session.MaxParticipants;
            totalAttendees += session.CurrentParticipants;

            if (earliestStart == null || sessionReq.StartDateTime < earliestStart)
                earliestStart = sessionReq.StartDateTime;
            if (latestEnd == null || endDateTime > latestEnd)
                latestEnd = endDateTime;
        }

        classroom.TotalCapacity = totalCapacity;
        classroom.TotalAttendees = totalAttendees;
        classroom.StartDate = earliestStart;
        classroom.EndDate = latestEnd;

        _logger.LogInformation("Processed {Count} sessions for classroom {ClassroomId}",
            incomingSessions.Count, classroom.Id);
    }

    private void UpdateSessionFields(
        ClassroomSession session,
        UpdateSessionRequest req,
        List<TrainerRequest>? trainers,
        string currentUserId,
        DateTime now,
        DateTime endDateTime)
    {
        session.SessionName = req.SessionName;
        session.SessionNumber = req.SessionNumber;
        session.PlatformType = req.PlatformType;
        session.VirtualLink = req.VirtualLink;
        session.MeetingPlatformId = req.MeetingPlatformId;
        session.MeetingPlatformName = req.MeetingPlatformName;
        session.RoomId = req.RoomId;
        session.RoomName = req.RoomName;
        session.RoomCapacity = req.RoomCapacity;
        session.Location = req.Location;
        session.StartDateTime = req.StartDateTime;
        session.Duration = req.Duration;
        session.DurationUnit = req.DurationUnit;
        session.EndDateTime = endDateTime;
        session.AssignedTrainerId = req.AssignedTrainerId ?? Guid.Empty;
        session.AssignedTrainerName = !string.IsNullOrWhiteSpace(req.AssignedTrainerName)
            ? req.AssignedTrainerName
            : trainers?.FirstOrDefault(t => t.TrainerId == req.AssignedTrainerId)?.TrainerName ?? string.Empty;
        session.MaxParticipants = req.MaxParticipants ?? 0;
        session.UpdatedAt = now;
        session.UpdatedBy = currentUserId;
    }

    private ClassroomSession CreateNewSession(
        Domain.Entities.Classroom classroom,
        UpdateSessionRequest req,
        List<TrainerRequest>? trainers,
        string currentUserId,
        DateTime now,
        DateTime endDateTime)
    {
        var session = new ClassroomSession
        {
            Id = Guid.NewGuid(),
            ClassroomId = classroom.Id,
            SessionName = req.SessionName,
            SessionNumber = req.SessionNumber,
            PlatformType = req.PlatformType,
            VirtualLink = req.VirtualLink,
            MeetingPlatformId = req.MeetingPlatformId,
            MeetingPlatformName = req.MeetingPlatformName,
            RoomId = req.RoomId,
            RoomName = req.RoomName,
            RoomCapacity = req.RoomCapacity,
            Location = req.Location,
            StartDateTime = req.StartDateTime,
            Duration = req.Duration,
            DurationUnit = req.DurationUnit,
            EndDateTime = endDateTime,
            AssignedTrainerId = req.AssignedTrainerId ?? Guid.Empty,
            AssignedTrainerName = !string.IsNullOrWhiteSpace(req.AssignedTrainerName)
                ? req.AssignedTrainerName
                : trainers?.FirstOrDefault(t => t.TrainerId == req.AssignedTrainerId)?.TrainerName ?? string.Empty,
            MaxParticipants = req.MaxParticipants ?? 0,
            CurrentParticipants = 0,
            TenantId = classroom.TenantId,
            PlantLocationId = classroom.PlantLocationId,
            CreatedAt = now,
            CreatedBy = currentUserId
        };

        // Add participants if provided
        if (req.Participants != null && req.Participants.Any())
        {
            foreach (var participantReq in req.Participants)
            {
                var participant = CreateNewParticipant(session.Id, participantReq, classroom, currentUserId, now);
                session.Participants.Add(participant);
            }
            session.CurrentParticipants = req.Participants.Count;
        }

        return session;
    }

    // ═══════════════════════════════════════════════════════════════════
    //  PARTICIPANTS — Insert / Update / Soft-Delete
    // ═══════════════════════════════════════════════════════════════════

    private void ProcessParticipants(
        ClassroomSession session,
        List<ParticipantRequest>? incomingParticipants,
        Domain.Entities.Classroom classroom,
        string currentUserId,
        DateTime now)
    {
        // If participants list is null, don't touch existing participants (partial update)
        if (incomingParticipants == null)
            return;

        // Build a set of incoming participant record IDs (only those with existing Ids)
        var incomingParticipantIds = incomingParticipants
            .Where(p => p.Id.HasValue && p.Id != Guid.Empty)
            .Select(p => p.Id!.Value)
            .ToHashSet();

        // 1) SOFT-DELETE participants not present in the incoming list
        foreach (var existingParticipant in session.Participants)
        {
            if (!existingParticipant.IsDeleted && !incomingParticipantIds.Contains(existingParticipant.Id))
            {
                existingParticipant.IsDeleted = true;
                existingParticipant.DeletedAt = now;
                existingParticipant.DeletedBy = currentUserId;
                existingParticipant.UpdatedAt = now;
                existingParticipant.UpdatedBy = currentUserId;

                _logger.LogInformation("Soft-deleted participant {ParticipantId} from session {SessionId}",
                    existingParticipant.Id, session.Id);
            }
        }

        // 2) UPDATE existing or INSERT new participants
        foreach (var participantReq in incomingParticipants)
        {
            if (participantReq.Id.HasValue && participantReq.Id != Guid.Empty)
            {
                // Existing record → update
                var existing = session.Participants.FirstOrDefault(p => p.Id == participantReq.Id.Value);
                if (existing != null)
                {
                    // Reactivate if it was soft-deleted (came back in the request)
                    if (existing.IsDeleted)
                    {
                        existing.IsDeleted = false;
                        existing.DeletedAt = null;
                        existing.DeletedBy = null;
                        _logger.LogInformation("Reactivated participant {ParticipantId} in session {SessionId}",
                            existing.Id, session.Id);
                    }

                    existing.UserId = participantReq.UserId;
                    existing.EmployeeId = participantReq.EmployeeId;
                    existing.FullName = participantReq.FullName;
                    existing.Department = participantReq.Department;
                    existing.Email = participantReq.Email;
                    existing.PhoneNumber = participantReq.PhoneNumber;
                    existing.JobTitle = participantReq.JobTitle;
                    existing.UpdatedAt = now;
                    existing.UpdatedBy = currentUserId;

                    _logger.LogInformation("Updated participant {ParticipantId} in session {SessionId}",
                        existing.Id, session.Id);
                }
                else
                {
                    // Id provided but not found → create new
                    var newParticipant = CreateNewParticipant(session.Id, participantReq, classroom, currentUserId, now);
                    session.Participants.Add(newParticipant);
                    _logger.LogInformation("Inserted participant (unmatched Id) {FullName} in session {SessionId}",
                        participantReq.FullName, session.Id);
                }
            }
            else
            {
                // No Id → new insert
                var newParticipant = CreateNewParticipant(session.Id, participantReq, classroom, currentUserId, now);
                session.Participants.Add(newParticipant);
                _logger.LogInformation("Inserted new participant {FullName} in session {SessionId}",
                    participantReq.FullName, session.Id);
            }
        }

        // 3) Recalculate current participant count (only non-deleted)
        session.CurrentParticipants = session.Participants.Count(p => !p.IsDeleted);
    }

    private ClassroomSessionParticipant CreateNewParticipant(
        Guid sessionId,
        ParticipantRequest req,
        Domain.Entities.Classroom classroom,
        string currentUserId,
        DateTime now)
    {
        return new ClassroomSessionParticipant
        {
            Id = Guid.NewGuid(),
            SessionId = sessionId,
            UserId = req.UserId,
            EmployeeId = req.EmployeeId,
            FullName = req.FullName,
            Department = req.Department,
            Email = req.Email,
            PhoneNumber = req.PhoneNumber,
            JobTitle = req.JobTitle,
            AttendanceStatus = "NotMarked",
            AssignedAt = now,
            AssignedBy = Guid.TryParse(currentUserId, out var assignedBy) ? assignedBy : null,
            NotificationSent = false,
            TenantId = classroom.TenantId,
            PlantLocationId = classroom.PlantLocationId,
            CreatedAt = now,
            CreatedBy = currentUserId
        };
    }

    // ═══════════════════════════════════════════════════════════════════
    //  HELPERS
    // ═══════════════════════════════════════════════════════════════════

    private static DateTime CalculateEndDateTime(DateTime startDateTime, int duration, string durationUnit)
    {
        return durationUnit.ToLower() switch
        {
            "minutes" => startDateTime.AddMinutes(duration),
            "hours" => startDateTime.AddHours(duration),
            "days" => startDateTime.AddDays(duration),
            _ => startDateTime.AddHours(duration)
        };
    }
}
