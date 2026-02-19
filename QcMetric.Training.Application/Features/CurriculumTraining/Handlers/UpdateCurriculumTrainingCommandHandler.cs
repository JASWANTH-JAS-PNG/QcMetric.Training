using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.CurriculumTraining.Commands;

namespace QcMetric.Training.Application.Features.CurriculumTraining.Handlers;

public class UpdateCurriculumTrainingCommandHandler : ICommandHandler<UpdateCurriculumTrainingCommand, bool>
{
    private readonly ICurriculumTrainingRepository _repository;
    private readonly ILogger<UpdateCurriculumTrainingCommandHandler> _logger;

    public UpdateCurriculumTrainingCommandHandler(
        ICurriculumTrainingRepository repository, 
        ILogger<UpdateCurriculumTrainingCommandHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(UpdateCurriculumTrainingCommand command, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Handling UpdateCurriculumTrainingCommand (Id: {CommandId})", command.CommandId);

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

        await _repository.UpdateAsync(entity, cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("Updated CurriculumTraining: CurriculumId {CurriculumId}, TrainingId {TrainingId}", 
            entity.CurriculumId, entity.TrainingId);

        return true;
    }
}
