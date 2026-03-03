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

        // Load curriculum + ALL trainings (including soft-deleted) to handle reactivation
        var (curriculum, allTrainings) = await _repo.GetByIdWithAllTrainingsAsync(request.Id, cancellationToken);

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
                throw new InvalidOperationException("One or more training IDs are invalid.");

            if (trainingIds.Count != request.Trainings.Count)
                throw new InvalidOperationException("Duplicate TrainingId detected.");

            if (request.Trainings
                .Select(t => t.SequenceNumber)
                .Distinct().Count() != request.Trainings.Count)
                throw new InvalidOperationException("Duplicate sequence number.");
        }

        // Update curriculum scalar properties
        curriculum.Name = request.Name;
        curriculum.Description = request.Description;
        curriculum.CurriculumCode = request.CurriculumCode;
        curriculum.versionNumber = request.VersionNumber;
        curriculum.status = request.Status;
        curriculum.UpdatedAt = DateTime.UtcNow;
        curriculum.UpdatedBy = userId;

        // Smart upsert of CurriculumTraining child rows
        if (request.Trainings != null)
        {
            // Build a set of incoming CurriculumTrainingIds (for existing rows being sent back)
            var incomingIds = request.Trainings
                .Where(t => t.CurriculumTrainingId.HasValue && t.CurriculumTrainingId != Guid.Empty)
                .Select(t => t.CurriculumTrainingId!.Value)
                .ToHashSet();

            // Build a set of incoming TrainingIds (for matching soft-deleted rows to reactivate)
            var incomingTrainingIds = request.Trainings
                .Where(t => !t.CurriculumTrainingId.HasValue || t.CurriculumTrainingId == Guid.Empty)
                .Select(t => t.TrainingId)
                .ToHashSet();

            // 1. Soft-delete active rows that are no longer in the incoming list
            foreach (var existing in allTrainings.Where(ct => !ct.IsDeleted))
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

            // 2. Process each incoming training item
            foreach (var item in request.Trainings)
            {
                if (item.CurriculumTrainingId.HasValue && item.CurriculumTrainingId != Guid.Empty)
                {
                    // Case A: Update an existing row (may also be soft-deleted — reactivate it)
                    var existing = allTrainings
                        .FirstOrDefault(ct => ct.Id == item.CurriculumTrainingId.Value);

                    if (existing != null)
                    {
                        // Reactivate if it was soft-deleted
                        if (existing.IsDeleted)
                        {
                            existing.IsDeleted = false;
                            existing.DeletedAt = null;
                            existing.DeletedBy = null;
                            _logger.LogInformation(
                                "Reactivating soft-deleted CurriculumTraining {Id} in Curriculum {CurriculumId}",
                                existing.Id, curriculum.Id);
                        }

                        existing.TrainingId = item.TrainingId;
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
                    // Case B: New entry — check if a soft-deleted record with same TrainingId exists
                    var softDeleted = allTrainings
                        .FirstOrDefault(ct => ct.IsDeleted && ct.TrainingId == item.TrainingId);

                    if (softDeleted != null)
                    {
                        // Reactivate the soft-deleted record and update its values
                        softDeleted.IsDeleted = false;
                        softDeleted.DeletedAt = null;
                        softDeleted.DeletedBy = null;
                        softDeleted.SequenceNumber = item.SequenceNumber;
                        softDeleted.TrainingType = item.TrainingType;
                        softDeleted.WaitingPeriodValue = item.WaitingPeriodValue;
                        softDeleted.WaitingPeriodUnit = item.WaitingPeriodUnit;
                        softDeleted.UpdatedAt = DateTime.UtcNow;
                        softDeleted.UpdatedBy = userId;
                        _logger.LogInformation(
                            "Reactivating soft-deleted CurriculumTraining {Id} (TrainingId: {TrainingId}) in Curriculum {CurriculumId}",
                            softDeleted.Id, item.TrainingId, curriculum.Id);
                    }
                    else
                    {
                        // Insert a brand new record via repository (avoids EF tracking conflicts)
                        await _repo.AddCurriculumTrainingAsync(new CurriculumTraining
                        {
                            CurriculumId = curriculum.Id,
                            TrainingId = item.TrainingId,
                            SequenceNumber = item.SequenceNumber,
                            TrainingType = item.TrainingType,
                            WaitingPeriodValue = item.WaitingPeriodValue,
                            WaitingPeriodUnit = item.WaitingPeriodUnit,
                            CreatedBy = userId,
                            CreatedAt = DateTime.UtcNow,
                            TenantId = curriculum.TenantId,
                            PlantLocationId = curriculum.PlantLocationId
                        }, cancellationToken);
                        _logger.LogInformation(
                            "Adding new CurriculumTraining for Training {TrainingId} to Curriculum {CurriculumId}",
                            item.TrainingId, curriculum.Id);
                    }
                }
            }
        }

        _repo.Update(curriculum);
        await _repo.SaveChangesAsync();

        return true;
    }
}
