using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Classroom.Queries;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Classroom.Handlers;

/// <summary>
/// Handler for getting classroom summary statistics
/// </summary>
public class GetClassroomSummaryQueryHandler : IQueryHandler<GetClassroomSummaryQuery, ClassroomSummaryDto>
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ILogger<GetClassroomSummaryQueryHandler> _logger;

    public GetClassroomSummaryQueryHandler(
        IClassroomRepository classroomRepository,
        ILogger<GetClassroomSummaryQueryHandler> logger)
    {
        _classroomRepository = classroomRepository;
        _logger = logger;
    }

    public async Task<ClassroomSummaryDto> HandleAsync(GetClassroomSummaryQuery query, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting classroom summary statistics");

        var summary = await _classroomRepository.GetSummaryAsync(cancellationToken);

        _logger.LogInformation("Retrieved summary - Total: {Total}, Scheduled: {Scheduled}, Completed: {Completed}",
            summary.TotalClassrooms, summary.ScheduledClassrooms, summary.CompletedClassrooms);

        return summary;
    }
}
