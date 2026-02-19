using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.CurriculumTraining.Queries;
using QcMetric.Training.Shared.DTOs.SharedMetadata;

namespace QcMetric.Training.Application.Features.CurriculumTraining.Handlers;

public class GetAllCurriculumTrainingsQueryHandler : IQueryHandler<GetAllCurriculumTrainingsQuery, List<CurriculumTrainingDto>>
{
    private readonly ICurriculumTrainingRepository _repository;
    private readonly ILogger<GetAllCurriculumTrainingsQueryHandler> _logger;

    public GetAllCurriculumTrainingsQueryHandler(
        ICurriculumTrainingRepository repository, 
        ILogger<GetAllCurriculumTrainingsQueryHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<List<CurriculumTrainingDto>> HandleAsync(GetAllCurriculumTrainingsQuery query, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Handling GetAllCurriculumTrainingsQuery (Id: {QueryId})", query.QueryId);
        var list = await _repository.GetAllAsync(cancellationToken).ConfigureAwait(false);
        return list is List<CurriculumTrainingDto> concrete ? concrete : new List<CurriculumTrainingDto>(list);
    }
}
