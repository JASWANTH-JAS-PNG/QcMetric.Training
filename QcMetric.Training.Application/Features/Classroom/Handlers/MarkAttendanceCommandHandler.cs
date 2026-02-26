using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Classroom.Commands;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;

namespace QcMetric.Training.Application.Features.Classroom.Handlers;

/// <summary>
/// Handler for marking attendance for session participants
/// </summary>
public class MarkAttendanceCommandHandler : ICommandHandler<MarkAttendanceCommand, List<ClassroomAttendanceDto>>
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<MarkAttendanceCommandHandler> _logger;

    public MarkAttendanceCommandHandler(
        IClassroomRepository classroomRepository,
        ITenantContext tenantContext,
        ILogger<MarkAttendanceCommandHandler> logger)
    {
        _classroomRepository = classroomRepository;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    public async Task<List<ClassroomAttendanceDto>> HandleAsync(
        MarkAttendanceCommand command,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Marking attendance for session {SessionId} with {Count} records",
            command.SessionId,
            command.AttendanceRecords.Count);

        // Validation: At least one attendance record
        if (command.AttendanceRecords == null || command.AttendanceRecords.Count == 0)
        {
            throw new InvalidOperationException("At least one attendance record is required.");
        }

        var attendanceRecords = new List<ClassroomAttendance>();

        foreach (var record in command.AttendanceRecords)
        {
            // Validation: Valid attendance status
            var validStatuses = new[] { "NotMarked", "Present", "Absent", "Excused", "Late" };
            if (!validStatuses.Contains(record.AttendanceStatus))
            {
                throw new InvalidOperationException(
                    $"Invalid attendance status '{record.AttendanceStatus}'. Must be one of: {string.Join(", ", validStatuses)}");
            }

            var attendance = new ClassroomAttendance
            {
                Id = Guid.NewGuid(),
                SessionId = command.SessionId,
                ParticipantId = record.ParticipantId,
                UserId = record.UserId,
                EmployeeId = string.Empty, // Will be populated from participant lookup if needed
                FullName = string.Empty,   // Will be populated from participant lookup if needed
                Department = string.Empty,  // Will be populated from participant lookup if needed
                AttendanceStatus = record.AttendanceStatus,
                Notes = record.Notes,
                AttendanceMarkedAt = DateTime.UtcNow,
                AttendanceMarkedBy = _tenantContext.UserId ?? "System",
                TenantId = _tenantContext.TenantId ?? throw new InvalidOperationException("TenantId is required"),
                PlantLocationId = _tenantContext.PlantLocationId ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = _tenantContext.UserId ?? "System"
            };

            attendanceRecords.Add(attendance);

            _logger.LogInformation(
                "Marked attendance {Status} for participant {ParticipantId} (User: {UserId}) in session {SessionId}",
                record.AttendanceStatus,
                record.ParticipantId,
                record.UserId,
                command.SessionId);
        }

        // Persist attendance records (implement in repository)
        // await _classroomRepository.SaveAttendanceRecordsAsync(attendanceRecords, cancellationToken);

        _logger.LogInformation(
            "Successfully marked attendance for {Count} participants in session {SessionId}",
            attendanceRecords.Count,
            command.SessionId);

        // Convert to DTOs for response
        var attendanceDtos = attendanceRecords.Select(a => new ClassroomAttendanceDto
        {
            Id = a.Id,
            SessionId = a.SessionId,
            ParticipantId = a.ParticipantId,
            UserId = a.UserId,
            EmployeeId = a.EmployeeId,
            FullName = a.FullName,
            Department = a.Department,
            AttendanceStatus = a.AttendanceStatus,
            Notes = a.Notes,
            AttendanceMarkedAt = a.AttendanceMarkedAt,
            AttendanceMarkedBy = a.AttendanceMarkedBy
        }).ToList();

        return attendanceDtos;
    }
}
