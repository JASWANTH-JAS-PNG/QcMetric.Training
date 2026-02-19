using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.CurriculumTraining.Commands;
using QcMetric.Training.Domain.Entities;

namespace QcMetric.Training.Application.Features.CurriculumTraining.Handlers;

public class CreateCurriculumTrainingCommandHandler : ICommandHandler<CreateCurriculumTrainingCommand, bool>
{
    private readonly ICurriculumTrainingRepository _repository;
    private readonly ILogger<CreateCurriculumTrainingCommandHandler> _logger;

    public CreateCurriculumTrainingCommandHandler(
        ICurriculumTrainingRepository repository, 
        ILogger<CreateCurriculumTrainingCommandHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(CreateCurriculumTrainingCommand command, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Handling CreateCurriculumTrainingCommand (Id: {CommandId})", command.CommandId);

        var dto = command.Dto ?? throw new ArgumentNullException(nameof(command.Dto));

        var entity = new Domain.Entities.CurriculumTraining
        {
            CurriculumId = dto.CurriculumId,
            TrainingId = dto.TrainingId,
            SequenceNumber = dto.SequenceNumber,
            waitingPeriod = dto.waitingPeriod ?? string.Empty,
            TrainingType = dto.TrainingType ?? string.Empty,
            waitingPeriodTime = dto.waitingPeriodTime
        };

        await _repository.AddAsync(entity, cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("Created CurriculumTraining: CurriculumId {CurriculumId}, TrainingId {TrainingId}", 
            entity.CurriculumId, entity.TrainingId);

        return true;
    }
}
