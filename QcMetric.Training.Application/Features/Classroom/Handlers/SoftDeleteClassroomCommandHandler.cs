using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Classroom.Commands;

namespace QcMetric.Training.Application.Features.Classroom.Handlers;

/// <summary>
/// Handler for soft deleting a classroom
/// </summary>
public class SoftDeleteClassroomCommandHandler : ICommandHandler<SoftDeleteClassroomCommand, bool>
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ILogger<SoftDeleteClassroomCommandHandler> _logger;

    public SoftDeleteClassroomCommandHandler(
        IClassroomRepository classroomRepository,
        ILogger<SoftDeleteClassroomCommandHandler> logger)
    {
        _classroomRepository = classroomRepository;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(SoftDeleteClassroomCommand command, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Soft deleting classroom {ClassroomId}", command.Id);

        var result = await _classroomRepository.SoftDeleteAsync(command.Id, cancellationToken);

        if (result)
        {
            _logger.LogInformation("Successfully soft deleted classroom {ClassroomId}", command.Id);
        }
        else
        {
            _logger.LogWarning("Classroom {ClassroomId} not found for deletion", command.Id);
        }

        return result;
    }
}
