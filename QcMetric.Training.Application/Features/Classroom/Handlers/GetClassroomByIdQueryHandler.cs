using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Classroom.Queries;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Classroom.Handlers;

/// <summary>
/// Handler for getting a classroom by ID
/// </summary>
public class GetClassroomByIdQueryHandler : IQueryHandler<GetClassroomByIdQuery, ClassroomDto?>
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ILogger<GetClassroomByIdQueryHandler> _logger;

    public GetClassroomByIdQueryHandler(
        IClassroomRepository classroomRepository,
        ILogger<GetClassroomByIdQueryHandler> logger)
    {
        _classroomRepository = classroomRepository;
        _logger = logger;
    }

    public async Task<ClassroomDto?> HandleAsync(GetClassroomByIdQuery query, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting classroom {ClassroomId}", query.Id);

        var classroom = await _classroomRepository.GetByIdDtoAsync(query.Id, cancellationToken);

        if (classroom == null)
        {
            _logger.LogWarning("Classroom {ClassroomId} not found", query.Id);
        }
        else
        {
            _logger.LogInformation("Classroom retrieved successfully: {ClassroomId}", query.Id);
        }

        return classroom;
    }
}
