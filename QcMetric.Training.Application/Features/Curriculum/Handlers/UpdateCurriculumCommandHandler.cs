using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Curriculums.Commands;
using QcMetric.Training.Domain.Entities;

namespace QcMetric.Training.Application.Features.Curriculums.Handlers;

public class UpdateCurriculumCommandHandler : ICommandHandler<UpdateCurriculumCommand, bool>
{
    private readonly ICurriculumRepository _repo;

    public UpdateCurriculumCommandHandler(ICurriculumRepository repo)
    {
        _repo = repo;
    }

    public async Task<bool> HandleAsync(UpdateCurriculumCommand request, CancellationToken cancellationToken = default)
    {
        // Tenant isolation and soft-delete are handled by ApplicationDbContext global query filter
        var curriculum = await _repo.GetByIdAsync(request.Id);

        if (curriculum == null)
            throw new Exception($"Curriculum with ID {request.Id} not found.");

        // Validate trainings if provided
        if (request.Trainings != null && request.Trainings.Any())
        {
            var trainingIds = request.Trainings
                .Select(t => t.TrainingId)
                .Distinct()
                .ToList();

            if (!await _repo.TrainingIdsExistAsync(trainingIds))
                throw new Exception("Invalid training id.");

            if (trainingIds.Count != request.Trainings.Count)
                throw new Exception("Duplicate TrainingId detected.");

            if (request.Trainings
                .Select(t => t.SequenceNumber)
                .Distinct().Count() != request.Trainings.Count)
                throw new Exception("Duplicate sequence number.");
        }

        // Update curriculum properties
        curriculum.Name = request.Name;
        curriculum.Description = request.Description;
        curriculum.CurriculumCode = request.CurriculumCode;
        curriculum.versionNumber = request.VersionNumber;
        curriculum.status = request.Status;

        // Update trainings collection
        if (request.Trainings != null)
        {
            // Clear existing trainings
            curriculum.CurriculumTrainings.Clear();

            // Add updated trainings
            curriculum.CurriculumTrainings = request.Trainings
                .Select(t => new Domain.Entities.CurriculumTraining
                {
                    CurriculumId = curriculum.Id,
                    TrainingId = t.TrainingId,
                    SequenceNumber = t.SequenceNumber,
                    WaitingPeriodValue = t.WaitingPeriodValue,
                    WaitingPeriodUnit = t.WaitingPeriodUnit,
                    TrainingType = t.TrainingType,
                }).ToList();
        }

        _repo.Update(curriculum);
        await _repo.SaveChangesAsync();

        return true;
    }
}
