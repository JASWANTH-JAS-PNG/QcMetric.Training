using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Classroom.Queries;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Classroom.Handlers;

/// <summary>
/// Handler for getting paginated classrooms
/// </summary>
public class GetPaginatedClassroomsQueryHandler : IQueryHandler<GetPaginatedClassroomsQuery, (List<ClassroomListDto> Items, int TotalCount)>
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ILogger<GetPaginatedClassroomsQueryHandler> _logger;

    public GetPaginatedClassroomsQueryHandler(
        IClassroomRepository classroomRepository,
        ILogger<GetPaginatedClassroomsQueryHandler> logger)
    {
        _classroomRepository = classroomRepository;
        _logger = logger;
    }

    public async Task<(List<ClassroomListDto> Items, int TotalCount)> HandleAsync(
        GetPaginatedClassroomsQuery query,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting paginated classrooms - Page: {PageIndex}, Size: {PageSize}, Search: {SearchTerm}, SortBy: {SortBy}, SortDirection: {SortDirection}",
            query.PageIndex, query.PageSize, query.SearchTerm, query.SortBy, query.SortDirection);

        var result = await _classroomRepository.GetPaginatedAsync(
            query.PageIndex,
            query.PageSize,
            query.SearchTerm,
            query.Status,
            query.Category,
            query.Department,
            query.SortBy,
            query.SortDirection,
            cancellationToken);

        _logger.LogInformation("Retrieved {Count} classrooms (Total: {TotalCount})", result.Items.Count, result.TotalCount);

        return result;
    }
}
