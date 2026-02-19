using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.CurriculumTraining.Queries;
using QcMetric.Training.Shared.DTOs.SharedMetadata;

namespace QcMetric.Training.Application.Features.CurriculumTraining.Handlers;

public class GetCurriculumTrainingsByCurriculumIdQueryHandler : IQueryHandler<GetCurriculumTrainingsByCurriculumIdQuery, List<CurriculumTrainingDto>>
{
    private readonly ICurriculumTrainingRepository _repository;
    private readonly ILogger<GetCurriculumTrainingsByCurriculumIdQueryHandler> _logger;

    public GetCurriculumTrainingsByCurriculumIdQueryHandler(
        ICurriculumTrainingRepository repository, 
        ILogger<GetCurriculumTrainingsByCurriculumIdQueryHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<List<CurriculumTrainingDto>> HandleAsync(GetCurriculumTrainingsByCurriculumIdQuery query, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Handling GetCurriculumTrainingsByCurriculumIdQuery (Id: {QueryId}) for CurriculumId {CurriculumId}", 
            query.QueryId, query.CurriculumId);
        var list = await _repository.GetByCurriculumIdAsync(query.CurriculumId, cancellationToken).ConfigureAwait(false);
        return list is List<CurriculumTrainingDto> concrete ? concrete : new List<CurriculumTrainingDto>(list);
    }
}
