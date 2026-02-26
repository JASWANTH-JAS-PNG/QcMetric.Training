using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Classroom.Queries;

/// <summary>
/// Query to get classroom summary statistics for dashboard
/// </summary>
public class GetClassroomSummaryQuery : IQuery<ClassroomSummaryDto>
{
    // No parameters needed for summary

    // IQuery required properties
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
