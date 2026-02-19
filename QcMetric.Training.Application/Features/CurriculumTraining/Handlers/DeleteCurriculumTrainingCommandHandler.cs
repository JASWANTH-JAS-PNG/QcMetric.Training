using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.CurriculumTraining.Commands;

namespace QcMetric.Training.Application.Features.CurriculumTraining.Handlers;

public class DeleteCurriculumTrainingCommandHandler : ICommandHandler<DeleteCurriculumTrainingCommand, bool>
{
    private readonly ICurriculumTrainingRepository _repository;
    private readonly ILogger<DeleteCurriculumTrainingCommandHandler> _logger;

    public DeleteCurriculumTrainingCommandHandler(
        ICurriculumTrainingRepository repository, 
        ILogger<DeleteCurriculumTrainingCommandHandler> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(DeleteCurriculumTrainingCommand command, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Handling DeleteCurriculumTrainingCommand (Id: {CommandId}) for CurriculumId {CurriculumId}, TrainingId {TrainingId}", 
            command.CommandId, command.CurriculumId, command.TrainingId);

        await _repository.DeleteAsync(command.CurriculumId, command.TrainingId, cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("Deleted CurriculumTraining: CurriculumId {CurriculumId}, TrainingId {TrainingId}", 
            command.CurriculumId, command.TrainingId);

        return true;
    }
}
