using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Classroom.Commands;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.DTOs.Requests;

namespace QcMetric.Training.Application.Features.Classroom.Handlers;

/// <summary>
/// Handler for updating an existing classroom
/// </summary>
public class UpdateClassroomCommandHandler : ICommandHandler<UpdateClassroomCommand, bool>
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<UpdateClassroomCommandHandler> _logger;

    public UpdateClassroomCommandHandler(
        IClassroomRepository classroomRepository,
        ITenantContext tenantContext,
        ILogger<UpdateClassroomCommandHandler> logger)
    {
        _classroomRepository = classroomRepository;
        _tenantContext = tenantContext;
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

        // Validation 1: At least 1 session must remain
        if (command.Sessions != null && command.Sessions.Count == 0)
        {
            throw new InvalidOperationException("At least one session is required to maintain the classroom.");
        }

        // Validation 2: Every session must have a trainer assigned
        if (command.Sessions != null && command.Sessions.Any())
        {
            var sessionsWithoutTrainer = command.Sessions
                .Where(s => string.IsNullOrWhiteSpace(s.AssignedTrainerId))
                .ToList();

            if (sessionsWithoutTrainer.Any())
            {
                var sessionNumbers = string.Join(", ", sessionsWithoutTrainer.Select(s => s.SessionNumber));
                throw new InvalidOperationException($"All sessions must have a trainer assigned. Missing trainer in session(s): {sessionNumbers}");
            }
        }

        // Validation 3: Check for duplicate participants across sessions
        if (command.Sessions != null && command.Sessions.Any())
        {
            var allParticipants = new Dictionary<string, List<int>>(); // UserId -> List of SessionNumbers

            foreach (var session in command.Sessions)
            {
                if (session.Participants != null)
                {
                    foreach (var participant in session.Participants)
                    {
                        if (!allParticipants.ContainsKey(participant.UserId))
                        {
                            allParticipants[participant.UserId] = new List<int>();
                        }
                        allParticipants[participant.UserId].Add(session.SessionNumber);
                    }
                }
            }

            var duplicateParticipants = allParticipants
                .Where(kvp => kvp.Value.Count > 1)
                .Select(kvp => new { UserId = kvp.Key, SessionNumbers = string.Join(", ", kvp.Value) })
                .ToList();

            if (duplicateParticipants.Any())
            {
                var errorMessages = duplicateParticipants
                    .Select(dp => $"User '{dp.UserId}' is assigned to multiple sessions: {dp.SessionNumbers}")
                    .ToList();
                throw new InvalidOperationException($"Participants cannot be assigned to multiple sessions in the same classroom. Violations: {string.Join("; ", errorMessages)}");
            }
        }

        // Update notes
        if (command.Notes != null)
        {
            classroom.Notes = command.Notes;
        }

        // Update trainers if provided
        if (command.Trainers != null && command.Trainers.Any())
        {
            classroom.TrainerIds = string.Join(",", command.Trainers.Select(t => t.TrainerId));
            classroom.TrainerNames = string.Join(",", command.Trainers.Select(t => t.TrainerName));
            _logger.LogInformation("Updated trainers for classroom {ClassroomId}", command.Id);
        }

        // Update sessions if provided
        if (command.Sessions != null && command.Sessions.Any())
        {
            var totalCapacity = 0;
            var totalAttendees = 0;
            DateTime? earliestStart = null;
            DateTime? latestEnd = null;

            foreach (var sessionRequest in command.Sessions)
            {
                var endDateTime = CalculateEndDateTime(sessionRequest.StartDateTime, sessionRequest.Duration, sessionRequest.DurationUnit);

                ClassroomSession session;

                // Check if this is an existing session (has Id) or new session
                if (sessionRequest.Id.HasValue && sessionRequest.Id != Guid.Empty)
                {
                    session = classroom.Sessions.FirstOrDefault(s => s.Id == sessionRequest.Id);
                    if (session != null)
                    {
                        // Update existing session
                        session.SessionName = sessionRequest.SessionName;
                        session.SessionNumber = sessionRequest.SessionNumber;
                        session.PlatformType = sessionRequest.PlatformType;
                        session.VirtualLink = sessionRequest.VirtualLink;
                        session.MeetingPlatformId = sessionRequest.MeetingPlatformId;
                        session.RoomId = sessionRequest.RoomId;
                        session.StartDateTime = sessionRequest.StartDateTime;
                        session.Duration = sessionRequest.Duration;
                        session.DurationUnit = sessionRequest.DurationUnit;
                        session.EndDateTime = endDateTime;
                        session.AssignedTrainerId = sessionRequest.AssignedTrainerId;
                        session.AssignedTrainerName = command.Trainers?.FirstOrDefault(t => t.TrainerId == sessionRequest.AssignedTrainerId)?.TrainerName ?? string.Empty;
                        session.MaxParticipants = sessionRequest.MaxParticipants ?? 0;
                        session.UpdatedAt = DateTime.UtcNow;
                        session.UpdatedBy = _tenantContext.UserId ?? "System";

                        _logger.LogInformation("Updated existing session {SessionId}", session.Id);
                    }
                    else
                    {
                        // Session ID provided but not found, create new one
                        session = CreateNewSession(classroom.Id, sessionRequest, command.Trainers, classroom);
                        classroom.Sessions.Add(session);
                        _logger.LogInformation("Created new session {SessionName} for classroom {ClassroomId}", sessionRequest.SessionName, classroom.Id);
                    }
                }
                else
                {
                    // No Session ID, create new session
                    session = CreateNewSession(classroom.Id, sessionRequest, command.Trainers, classroom);
                    classroom.Sessions.Add(session);
                    _logger.LogInformation("Created new session {SessionName} for classroom {ClassroomId}", sessionRequest.SessionName, classroom.Id);
                }

                // Track participants and capacities
                totalCapacity += session.MaxParticipants;
                totalAttendees += session.CurrentParticipants;

                if (earliestStart == null || sessionRequest.StartDateTime < earliestStart)
                    earliestStart = sessionRequest.StartDateTime;
                if (latestEnd == null || endDateTime > latestEnd)
                    latestEnd = endDateTime;
            }

            classroom.TotalCapacity = totalCapacity;
            classroom.TotalAttendees = totalAttendees;
            classroom.StartDate = earliestStart;
            classroom.EndDate = latestEnd;

            _logger.LogInformation("Updated {SessionCount} sessions for classroom {ClassroomId}", command.Sessions.Count, command.Id);
        }

        // Update audit fields
        classroom.UpdatedAt = DateTime.UtcNow;
        classroom.UpdatedBy = _tenantContext.UserId ?? "System";

        await _classroomRepository.UpdateAsync(classroom, cancellationToken);

        _logger.LogInformation("Updated classroom {ClassroomId}", command.Id);
        return true;
    }

    private ClassroomSession CreateNewSession(Guid classroomId, UpdateSessionRequest sessionRequest, List<TrainerRequest>? trainers, Domain.Entities.Classroom classroom)
    {
        var endDateTime = CalculateEndDateTime(sessionRequest.StartDateTime, sessionRequest.Duration, sessionRequest.DurationUnit);

        var session = new ClassroomSession
        {
            Id = Guid.NewGuid(),
            ClassroomId = classroomId,
            SessionName = sessionRequest.SessionName,
            SessionNumber = sessionRequest.SessionNumber,
            PlatformType = sessionRequest.PlatformType,
            VirtualLink = sessionRequest.VirtualLink,
            MeetingPlatformId = sessionRequest.MeetingPlatformId,
            RoomId = sessionRequest.RoomId,
            StartDateTime = sessionRequest.StartDateTime,
            Duration = sessionRequest.Duration,
            DurationUnit = sessionRequest.DurationUnit,
            EndDateTime = endDateTime,
            AssignedTrainerId = sessionRequest.AssignedTrainerId,
            AssignedTrainerName = trainers?.FirstOrDefault(t => t.TrainerId == sessionRequest.AssignedTrainerId)?.TrainerName ?? string.Empty,
            MaxParticipants = sessionRequest.MaxParticipants ?? 0,
            CurrentParticipants = 0,
            TenantId = classroom.TenantId,
            PlantLocationId = classroom.PlantLocationId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _tenantContext.UserId ?? "System"
        };

        // Add participants if provided
        if (sessionRequest.Participants != null && sessionRequest.Participants.Any())
        {
            foreach (var participantRequest in sessionRequest.Participants)
            {
                var participant = new ClassroomSessionParticipant
                {
                    Id = Guid.NewGuid(),
                    SessionId = session.Id,
                    UserId = participantRequest.UserId,
                    EmployeeId = participantRequest.EmployeeId,
                    FullName = participantRequest.FullName,
                    Department = participantRequest.Department,
                    Email = participantRequest.Email,
                    AttendanceStatus = "NotMarked",
                    AssignedAt = DateTime.UtcNow,
                    AssignedBy = _tenantContext.UserId ?? "System",
                    NotificationSent = false,
                    TenantId = classroom.TenantId,
                    PlantLocationId = classroom.PlantLocationId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = _tenantContext.UserId ?? "System"
                };
                session.Participants.Add(participant);
            }
            session.CurrentParticipants = sessionRequest.Participants.Count;
        }

        return session;
    }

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
