using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.CurriculumTraining.Queries;
using QcMetric.Training.Shared.DTOs.SharedMetadata;

namespace QcMetric.Training.Application.Features.CurriculumTraining.Handlers;

public class GetCurriculumTrainingByIdQueryHandler : IQueryHandler<GetCurriculumTrainingByIdQuery, CurriculumTrainingDto?>
{
    private readonly ICurriculumTrainingRepository _repository;
    private readonly ILogger<GetCurriculumTrainingByIdQueryHandler> _logger;

    public GetCurriculumTrainingByIdQueryHandler(
        ICurriculumTrainingRepository repository, 
        ILogger<GetCurriculumTrainingByIdQueryHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<CurriculumTrainingDto?> HandleAsync(GetCurriculumTrainingByIdQuery query, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Handling GetCurriculumTrainingByIdQuery (Id: {QueryId}) for CurriculumId {CurriculumId}, TrainingId {TrainingId}", 
            query.QueryId, query.CurriculumId, query.TrainingId);
        return await _repository.GetByIdAsync(query.CurriculumId, query.TrainingId, cancellationToken).ConfigureAwait(false);
    }
}
