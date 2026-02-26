using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Classroom.Queries;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.Classroom.Handlers;

/// <summary>
/// Handler to get all participants for a specific session
/// </summary>
public class GetSessionParticipantsQueryHandler : IQueryHandler<GetSessionParticipantsQuery, List<ClassroomParticipantDto>>
{
    private readonly IClassroomRepository _classroomRepository;
    private readonly ILogger<GetSessionParticipantsQueryHandler> _logger;

    public GetSessionParticipantsQueryHandler(
        IClassroomRepository classroomRepository,
        ILogger<GetSessionParticipantsQueryHandler> logger)
    {
        _classroomRepository = classroomRepository;
        _logger = logger;
    }

    public async Task<List<ClassroomParticipantDto>> HandleAsync(
        GetSessionParticipantsQuery query,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Getting participants for ClassroomId: {ClassroomId}, SessionId: {SessionId}",
                query.ClassroomId,
                query.SessionId);

            var participants = await _classroomRepository.GetSessionParticipantsAsync(
                query.ClassroomId,
                query.SessionId,
                cancellationToken);

            _logger.LogInformation(
                "Retrieved {Count} participants for session {SessionId}",
                participants.Count,
                query.SessionId);

            return participants;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error getting participants for ClassroomId: {ClassroomId}, SessionId: {SessionId}",
                query.ClassroomId,
                query.SessionId);
            throw;
        }
    }
}
