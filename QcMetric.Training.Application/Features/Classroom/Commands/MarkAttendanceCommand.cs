using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using Microsoft.Extensions.Logging;
using QcMetric.Platform.Security.Context;

namespace QcMetric.Training.Application.Features.Classroom.Commands;

/// <summary>
/// Command to mark attendance for session participants
/// </summary>
public class MarkAttendanceCommand : ICommand<List<ClassroomAttendanceDto>>
{
    public Guid ClassroomId { get; set; }
    public Guid SessionId { get; set; }
    public List<AttendanceRecordRequest> AttendanceRecords { get; set; } = new();

    // ICommand required properties
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
