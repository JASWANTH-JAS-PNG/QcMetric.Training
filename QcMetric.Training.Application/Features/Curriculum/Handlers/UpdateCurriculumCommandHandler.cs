using Microsoft.Extensions.Logging;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Application.Features.Curriculums.Commands;
using QcMetric.Training.Domain.Entities;

namespace QcMetric.Training.Application.Features.Curriculums.Handlers;

public class UpdateCurriculumCommandHandler : ICommandHandler<UpdateCurriculumCommand, bool>
{
    private readonly ICurriculumRepository _repo;
    private readonly ITenantContextAccessor _tenantAccessor;
    private readonly ILogger<UpdateCurriculumCommandHandler> _logger;

    public UpdateCurriculumCommandHandler(
        ICurriculumRepository repo,
        ITenantContextAccessor tenantAccessor,
        ILogger<UpdateCurriculumCommandHandler> logger)
    {
        _repo = repo;
        _tenantAccessor = tenantAccessor;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(UpdateCurriculumCommand request, CancellationToken cancellationToken = default)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";

        // Tenant isolation and soft-delete are handled by ApplicationDbContext global query filter
        var curriculum = await _repo.GetByIdAsync(request.Id);

        if (curriculum == null)
            return false;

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

        // Update curriculum scalar properties
        curriculum.Name = request.Name;
        curriculum.Description = request.Description;
        curriculum.CurriculumCode = request.CurriculumCode;
        curriculum.versionNumber = request.VersionNumber;
        curriculum.status = request.Status;

        // Smart upsert of CurriculumTraining child rows
        if (request.Trainings != null)
        {
            var incomingIds = request.Trainings
                .Where(t => t.CurriculumTrainingId.HasValue && t.CurriculumTrainingId != Guid.Empty)
                .Select(t => t.CurriculumTrainingId!.Value)
                .ToHashSet();

            // Soft-delete rows that are no longer in the incoming list
            foreach (var existing in curriculum.CurriculumTrainings)
            {
                if (!incomingIds.Contains(existing.Id))
                {
                    existing.IsDeleted = true;
                    existing.DeletedAt = DateTime.UtcNow;
                    existing.DeletedBy = userId;
                    _logger.LogInformation(
                        "Soft-deleting CurriculumTraining {Id} from Curriculum {CurriculumId}",
                        existing.Id, curriculum.Id);
                }
            }

            foreach (var item in request.Trainings)
            {
                if (item.CurriculumTrainingId.HasValue && item.CurriculumTrainingId != Guid.Empty)
                {
                    // Update existing row
                    var existing = curriculum.CurriculumTrainings
                        .FirstOrDefault(ct => ct.Id == item.CurriculumTrainingId.Value);

                    if (existing != null)
                    {
                        existing.SequenceNumber = item.SequenceNumber;
                        existing.TrainingType = item.TrainingType;
                        existing.WaitingPeriodValue = item.WaitingPeriodValue;
                        existing.WaitingPeriodUnit = item.WaitingPeriodUnit;
                        existing.UpdatedAt = DateTime.UtcNow;
                        existing.UpdatedBy = userId;
                        _logger.LogInformation(
                            "Updated CurriculumTraining {Id} in Curriculum {CurriculumId}",
                            existing.Id, curriculum.Id);
                    }
                }
                else
                {
                    // Insert new row
                    curriculum.CurriculumTrainings.Add(new CurriculumTraining
                    {
                        CurriculumId = curriculum.Id,
                        TrainingId = item.TrainingId,
                        SequenceNumber = item.SequenceNumber,
                        TrainingType = item.TrainingType,
                        WaitingPeriodValue = item.WaitingPeriodValue,
                        WaitingPeriodUnit = item.WaitingPeriodUnit,
                    });
                    _logger.LogInformation(
                        "Adding new CurriculumTraining for Training {TrainingId} to Curriculum {CurriculumId}",
                        item.TrainingId, curriculum.Id);
                }
            }
        }

        _repo.Update(curriculum);
        await _repo.SaveChangesAsync();

        return true;
    }
}
