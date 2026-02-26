using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Classroom.Queries;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Classroom.Handlers;

/// <summary>
/// Handler for getting all classrooms with optional filtering
/// </summary>
public class GetAllClassroomsQueryHandler : IQueryHandler<GetAllClassroomsQuery, List<ClassroomListDto>>
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ILogger<GetAllClassroomsQueryHandler> _logger;

    public GetAllClassroomsQueryHandler(
        IClassroomRepository classroomRepository,
        ILogger<GetAllClassroomsQueryHandler> logger)
    {
        _classroomRepository = classroomRepository;
        _logger = logger;
    }

    public async Task<List<ClassroomListDto>> HandleAsync(GetAllClassroomsQuery query, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting all classrooms with filters - SearchTerm: {SearchTerm}, Status: {Status}, Category: {Category}, Department: {Department}",
            query.SearchTerm, query.Status, query.Category, query.Department);

        var classrooms = await _classroomRepository.SearchAsync(
            query.SearchTerm,
            query.Status,
            query.Category,
            query.Department,
            cancellationToken);

        _logger.LogInformation("Retrieved {Count} classrooms", classrooms.Count);

        return classrooms;
    }
}
