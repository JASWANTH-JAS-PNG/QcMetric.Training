using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;

using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Classroom.Commands;
using QcMetric.Training.Domain.Entities;

namespace QcMetric.Training.Application.Features.Classroom.Handlers;

/// <summary>
/// Handler for creating a new classroom with sessions
/// </summary>
public class CreateClassroomCommandHandler : ICommandHandler<CreateClassroomCommand, Guid>
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ITrainingCatalogueRepository _trainingCatalogueRepository;
    private readonly ITenantContextAccessor _tenantAccessor;
    private readonly ILogger<CreateClassroomCommandHandler> _logger;

    public CreateClassroomCommandHandler(
        IClassroomRepository classroomRepository,
        ITrainingCatalogueRepository trainingCatalogueRepository,
        ITenantContextAccessor tenantAccessor,
        ILogger<CreateClassroomCommandHandler> logger)
    {
        _classroomRepository = classroomRepository;
        _trainingCatalogueRepository = trainingCatalogueRepository;
        _tenantAccessor = tenantAccessor;
        _logger = logger;
    }

    public async Task<Guid> HandleAsync(CreateClassroomCommand command, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating classroom for training {TrainingId}", command.TrainingId);

        // Look up training catalogue to auto-populate training details
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = Guid.TryParse(_tenantAccessor.TenantContext?.TenantId, out var tid) ? tid : Guid.Empty;
        var trainingCatalogue = await _trainingCatalogueRepository.GetByIdAsync(command.TrainingId, tenantId);
        if (trainingCatalogue == null)
        {
            throw new InvalidOperationException($"Training catalogue with ID {command.TrainingId} not found.");
        }

        // Validation 1: At least 1 session is required
        if (command.Sessions == null || command.Sessions.Count == 0)
        {
            throw new InvalidOperationException("At least one session is required to create a classroom.");
        }

        // Validation 2: Every session must have a trainer assigned
        var sessionsWithoutTrainer = command.Sessions
            .Where(s => s.AssignedTrainerId == Guid.Empty)
            .ToList();

        if (sessionsWithoutTrainer.Any())
        {
            var sessionNumbers = string.Join(", ", sessionsWithoutTrainer.Select(s => s.SessionNumber));
            throw new InvalidOperationException($"All sessions must have a trainer assigned. Missing trainer in session(s): {sessionNumbers}");
        }

        // Validation 3: Check for duplicate participants across sessions
        var allParticipants = new Dictionary<string, List<int>>(); // UserId -> List of SessionNumbers

        foreach (var session in command.Sessions)
        {
            if (session.Participants != null)
            {
                foreach (var participant in session.Participants)
                {
                    var userIdKey = participant.UserId.ToString();
                    if (!allParticipants.ContainsKey(userIdKey))
                    {
                        allParticipants[userIdKey] = new List<int>();
                    }
                    allParticipants[userIdKey].Add(session.SessionNumber);
                }
            }
        }

        // Find participants assigned to multiple sessions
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

        // Create classroom entity
        var classroom = new Domain.Entities.Classroom
        {
            Id = Guid.NewGuid(),
            TrainingId = command.TrainingId,
            ClassroomCode = $"CLS-{DateTime.UtcNow.Year}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
            TrainingTitle = !string.IsNullOrWhiteSpace(command.TrainingTitle) ? command.TrainingTitle : trainingCatalogue.Title,
            TrainingCode = !string.IsNullOrWhiteSpace(command.TrainingCode) ? command.TrainingCode : trainingCatalogue.Code,
            Description = !string.IsNullOrWhiteSpace(command.Description) ? command.Description : trainingCatalogue.Description ?? string.Empty,
            Category = !string.IsNullOrWhiteSpace(command.Category) ? command.Category : trainingCatalogue.CategoryName ?? string.Empty,
            DeliveryMode = !string.IsNullOrWhiteSpace(command.DeliveryMode) ? command.DeliveryMode : trainingCatalogue.DeliveryMode,
            Status = ClassroomStatus.Draft, // Initial status
            StatusChangedAt = DateTime.UtcNow,
            StatusChangedBy = userId,
            Notes = command.Notes,
            // Trainer denormalization
            TrainerIds = string.Join(",", command.Trainers.Select(t => t.TrainerId)),
            TrainerNames = string.Join(",", command.Trainers.Select(t => t.TrainerName)),
            TenantId = _tenantAccessor.TenantContext?.TenantId ?? throw new InvalidOperationException("TenantId is required"),
            PlantLocationId = _tenantAccessor.TenantContext?.PlantLocationId ?? string.Empty,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        // Add trainers
        foreach (var trainerRequest in command.Trainers)
        {
            var trainer = new ClassroomTrainer
            {
                Id = Guid.NewGuid(),
                ClassroomId = classroom.Id,
                TrainerId = trainerRequest.TrainerId,
                TrainerName = trainerRequest.TrainerName,
                TrainerEmail = trainerRequest.TrainerEmail,
                Department = trainerRequest.Department,
                PhoneNumber = trainerRequest.PhoneNumber,
                IsActive = true,
                AssignedAt = DateTime.UtcNow,
                AssignedBy = userId,
                TenantId = classroom.TenantId,
                PlantLocationId = classroom.PlantLocationId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = classroom.CreatedBy
            };
            classroom.ClassroomTrainers.Add(trainer);
        }

        // Add sessions with participants
        var totalCapacity = 0;
        var totalAttendees = 0;
        DateTime? earliestStart = null;
        DateTime? latestEnd = null;

        foreach (var sessionRequest in command.Sessions)
        {
            // Calculate end date/time
            var endDateTime = CalculateEndDateTime(sessionRequest.StartDateTime, sessionRequest.Duration, sessionRequest.DurationUnit);

            var session = new ClassroomSession
            {
                Id = Guid.NewGuid(),
                ClassroomId = classroom.Id,
                SessionName = sessionRequest.SessionName,
                SessionNumber = sessionRequest.SessionNumber,
                PlatformType = sessionRequest.PlatformType,
                VirtualLink = sessionRequest.VirtualLink,
                MeetingPlatformId = sessionRequest.MeetingPlatformId,
                MeetingPlatformName = sessionRequest.MeetingPlatformName,
                RoomId = sessionRequest.RoomId,
                RoomName = sessionRequest.RoomName,
                RoomCapacity = sessionRequest.RoomCapacity,
                StartDateTime = sessionRequest.StartDateTime,
                Duration = sessionRequest.Duration,
                DurationUnit = sessionRequest.DurationUnit,
                EndDateTime = endDateTime,
                AssignedTrainerId = sessionRequest.AssignedTrainerId,
                AssignedTrainerName = !string.IsNullOrWhiteSpace(sessionRequest.AssignedTrainerName)
                    ? sessionRequest.AssignedTrainerName
                    : command.Trainers.FirstOrDefault(t => t.TrainerId == sessionRequest.AssignedTrainerId)?.TrainerName ?? string.Empty,
                MaxParticipants = sessionRequest.MaxParticipants ?? 0,
                CurrentParticipants = 0,
                TenantId = classroom.TenantId,
                PlantLocationId = classroom.PlantLocationId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = classroom.CreatedBy
            };

            // Add participants to session if provided
            if (sessionRequest.Participants != null && sessionRequest.Participants.Any())
            {
                int participantCount = 0;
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
                        PhoneNumber = participantRequest.PhoneNumber,
                        JobTitle = participantRequest.JobTitle,
                        AttendanceStatus = "NotMarked",
                        AssignedAt = DateTime.UtcNow,
                        AssignedBy = Guid.TryParse(_tenantAccessor.TenantContext?.UserId, out var createParticipantAssignedBy) ? createParticipantAssignedBy : (Guid?)null,
                        NotificationSent = false,
                        TenantId = classroom.TenantId,
                        PlantLocationId = classroom.PlantLocationId,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = classroom.CreatedBy
                    };
                    session.Participants.Add(participant);
                    participantCount++;
                }
                session.CurrentParticipants = participantCount;
                totalAttendees += participantCount;
                _logger.LogInformation("Added {ParticipantCount} participants to session {SessionName}",
                    participantCount, sessionRequest.SessionName);
            }

            // Track earliest/latest dates
            if (earliestStart == null || sessionRequest.StartDateTime < earliestStart)
                earliestStart = sessionRequest.StartDateTime;
            if (latestEnd == null || endDateTime > latestEnd)
                latestEnd = endDateTime;

            totalCapacity += session.MaxParticipants;

            classroom.Sessions.Add(session);
        }

        // Update classroom totals and dates
        classroom.TotalCapacity = totalCapacity;
        classroom.TotalAttendees = totalAttendees;
        classroom.StartDate = earliestStart;
        classroom.EndDate = latestEnd;

        // Save to database
        await _classroomRepository.CreateAsync(classroom, cancellationToken);

        _logger.LogInformation("Created classroom {ClassroomId} with {SessionCount} sessions",
            classroom.Id, classroom.Sessions.Count);

        return classroom.Id;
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
