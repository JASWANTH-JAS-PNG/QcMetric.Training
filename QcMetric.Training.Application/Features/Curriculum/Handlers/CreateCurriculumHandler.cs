using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Curriculums.Commands;
using QcMetric.Training.Domain.Entities;

namespace QcMetric.Training.Application.Features.Curriculums.Handlers;

public class CreateCurriculumHandler : ICommandHandler<CreateCurriculumCommand, Guid>
{
    private readonly ICurriculumRepository _repo;

    public CreateCurriculumHandler(ICurriculumRepository repo)
    {
        _repo = repo;
    }

    public async Task<Guid> HandleAsync(CreateCurriculumCommand request, CancellationToken cancellationToken = default)
    {
        if (request.Trainings == null || !request.Trainings.Any())
            throw new InvalidOperationException("At least one training is required.");

        var trainingIds = request.Trainings
            .Select(t => t.TrainingId)
            .Distinct()
            .ToList();

        if (!await _repo.TrainingIdsExistAsync(trainingIds))
            throw new InvalidOperationException("One or more training IDs are invalid.");

        if (trainingIds.Count != request.Trainings.Count)
            throw new InvalidOperationException("Duplicate TrainingId detected.");

        if (request.Trainings
            .Select(t => t.SequenceNumber)
            .Distinct().Count() != request.Trainings.Count)
            throw new InvalidOperationException("Duplicate sequence number.");

        // Auto-generate CurriculumCode if not provided or empty
        var curriculumCode = string.IsNullOrWhiteSpace(request.CurriculumCode)
            ? await _repo.GenerateNextCurriculumCodeAsync(cancellationToken)
            : request.CurriculumCode;

        var curriculum = new Curriculum
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            CurriculumCode = curriculumCode,
            versionNumber = request.VersionNumber,
            status = request.Status,
            CurriculumTrainings = request.Trainings
                .Select(t => new Domain.Entities.CurriculumTraining
                {
                    TrainingId = t.TrainingId,
                    SequenceNumber = t.SequenceNumber,
                    WaitingPeriodValue = t.WaitingPeriodValue,
                    WaitingPeriodUnit = t.WaitingPeriodUnit,
                    TrainingType = t.TrainingType,
                }).ToList()
        };

        await _repo.AddAsync(curriculum);
        await _repo.SaveChangesAsync();

        return curriculum.Id;
    }
}
