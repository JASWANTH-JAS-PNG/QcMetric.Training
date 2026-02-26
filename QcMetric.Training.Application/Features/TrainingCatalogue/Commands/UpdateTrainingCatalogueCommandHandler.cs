using System.Text.Json;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Domain.Enums;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingCatalogue.Commands;

public class UpdateTrainingCatalogueCommandHandler : ICommandHandler<UpdateTrainingCatalogueCommand, ValueDataResponse<TrainingCatalogueDto>>
{
    private readonly ITrainingCatalogueRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public UpdateTrainingCatalogueCommandHandler(
        ITrainingCatalogueRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<TrainingCatalogueDto>> HandleAsync(
        UpdateTrainingCatalogueCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
            return ValueDataResponse<TrainingCatalogueDto>.Failure("Invalid tenant information");

        var entity = await _repository.GetByIdWithDetailsAsync(request.Id, Guid.Parse(tenantId));
        if (entity == null)
            return ValueDataResponse<TrainingCatalogueDto>.Failure("Training catalogue not found");

        var req = request.Request;

        // Check for duplicate code if changed
        if (!string.IsNullOrEmpty(req.Code) && req.Code != entity.Code)
        {
            var existingByCode = await _repository.GetByCodeAsync(req.Code, Guid.Parse(tenantId));
            if (existingByCode != null && existingByCode.Id != request.Id)
                return ValueDataResponse<TrainingCatalogueDto>.Failure($"Training code '{req.Code}' already exists");
            entity.Code = req.Code;
        }

        // Check for duplicate title if changed
        if (!string.IsNullOrWhiteSpace(req.Title) && req.Title != entity.Title)
        {
            var existingByTitle = await _repository.GetByTitleAsync(req.Title, Guid.Parse(tenantId));
            if (existingByTitle != null && existingByTitle.Id != request.Id)
                return ValueDataResponse<TrainingCatalogueDto>.Failure($"Training title '{req.Title}' already exists");
        }

        // Update fields
        entity.Title = req.Title;
        if (!string.IsNullOrEmpty(req.TrainingSpecification) && Enum.TryParse<TrainingSpecification>(req.TrainingSpecification.Replace("-", ""), true, out var parsedSpec))
            entity.TrainingSpecification = parsedSpec;
        entity.ExternalClientId = req.ExternalClientId;
        entity.ExternalClientName = req.ExternalClientName;
        entity.Description = req.Description;
        entity.Instructions = req.Instructions;
        if (!string.IsNullOrEmpty(req.Version)) entity.Version = req.Version;
        entity.CategoryId = req.CategoryId;
        entity.CategoryName = req.CategoryName;
        entity.SubCategories = req.SubCategories;
        entity.TrainingType = req.TrainingType;
        entity.DeliveryMode = req.DeliveryMode;
        entity.DurationValue = req.DurationValue;
        entity.DurationUnit = req.DurationUnit;
        entity.MinimumTimeValue = req.MinimumTimeValue;
        entity.MinimumTimeUnit = req.MinimumTimeUnit;
        entity.DueDays = req.DueDays;
        entity.RetrainingDays = req.RetrainingDays;
        entity.MeetingPlatformId = req.MeetingPlatformId;
        entity.MeetingPlatformName = req.MeetingPlatformName;
        entity.MeetingLink = req.MeetingLink;
        entity.MaxPeople = req.MaxPeople;
        entity.DepartmentIds = req.DepartmentIds != null ? JsonSerializer.Serialize(req.DepartmentIds) : null;
        entity.DepartmentNames = req.DepartmentNames != null ? JsonSerializer.Serialize(req.DepartmentNames) : null;
        entity.LocationIds = req.LocationIds != null ? JsonSerializer.Serialize(req.LocationIds) : null;
        entity.LocationNames = req.LocationNames != null ? JsonSerializer.Serialize(req.LocationNames) : null;
        entity.AssignedUserIds = req.AssignedUserIds != null ? JsonSerializer.Serialize(req.AssignedUserIds) : null;
        entity.AssignedUserNames = req.AssignedUserNames != null ? JsonSerializer.Serialize(req.AssignedUserNames) : null;
        entity.TrainerIds = req.TrainerIds != null ? JsonSerializer.Serialize(req.TrainerIds) : null;
        entity.TrainerNames = req.TrainerNames != null ? JsonSerializer.Serialize(req.TrainerNames) : null;
        entity.AssessmentRequired = req.AssessmentRequired;
        entity.ExamId = req.ExamId;
        entity.ExamName = req.ExamName;
        entity.CertificationValidity = req.CertificationValidity;
        entity.VerificationRequired = req.VerificationRequired;
        entity.AllowVoluntaryEnrollment = req.AllowVoluntaryEnrollment;
        entity.SupervisorApprovalRequired = req.SupervisorApprovalRequired;
        entity.FileUploadRequired = req.FileUploadRequired;
        entity.ShowMaterialChanges = req.ShowMaterialChanges;
        entity.TrainingReviewerId = req.TrainingReviewerId;
        entity.TrainingReviewerName = req.TrainingReviewerName;
        entity.Tags = req.Tags != null ? JsonSerializer.Serialize(req.Tags) : null;
        entity.IsActive = req.IsActive;

        if (!string.IsNullOrEmpty(req.Status) && Enum.TryParse<TrainingCatalogueStatus>(req.Status.Replace(" ", ""), true, out var parsedStatus))
            entity.Status = parsedStatus;

        entity.UpdatedAt = DateTime.UtcNow;
        entity.UpdatedBy = userId;

        // Replace prerequisites if provided
        if (req.Prerequisites != null)
        {
            var newPrereqs = req.Prerequisites.Select((p, i) => new TrainingCataloguePrerequisite
            {
                Id = Guid.NewGuid(),
                PrerequisiteTrainingId = p.PrerequisiteTrainingId ?? Guid.Empty,
                PrerequisiteTitle = p.PrerequisiteTitle,
                PrerequisiteCode = p.PrerequisiteCode,
                IsRequired = p.IsRequired,
                DisplayOrder = p.DisplayOrder > 0 ? p.DisplayOrder : i,
                TenantId = tenantId,
                PlantLocationId = entity.PlantLocationId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            }).ToList();

            await _repository.ReplacePrerequisitesAsync(entity.Id, newPrereqs);
            entity.PrerequisitesRequiredCount = req.Prerequisites.Count(p => p.IsRequired);
            entity.PrerequisitesOptionalCount = req.Prerequisites.Count(p => !p.IsRequired);
        }

        // Replace materials if provided
        if (req.Materials != null)
        {
            var newMaterials = req.Materials.Select((m, i) => new TrainingCatalogueMaterial
            {
                Id = Guid.NewGuid(),
                FileName = m.FileName,
                FileSize = m.FileSize,
                FileType = m.FileType,
                MaterialCategory = m.MaterialCategory,
                StorageUrl = m.StorageUrl,
                MandatoryOption = m.MandatoryOption,
                DisplayOrder = m.DisplayOrder > 0 ? m.DisplayOrder : i,
                TenantId = tenantId,
                PlantLocationId = entity.PlantLocationId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            }).ToList();

            await _repository.ReplaceMaterialsAsync(entity.Id, newMaterials);
            entity.MaterialsCount = req.Materials.Count;
        }

        var updated = await _repository.UpdateAsync(entity);

        // Replace trainer users
        if (req.TrainerUsers != null)
        {
            var trainerUsers = req.TrainerUsers.Select(u => new TrainingGroupUser
            {
                Id = Guid.NewGuid(),
                EntityId = entity.Id,
                EntityCode = "TrainingCatalogue",
                EntityType = "Trainer",
                UserId = u.UserId,
                UserName = u.UserName,
                Email = u.Email,
                LocationId = u.LocationId,
                LocationName = u.LocationName,
                DepartmentId = u.DepartmentId,
                DepartmentName = u.DepartmentName,
                RoleId = u.RoleId,
                RoleName = u.RoleName,
                TenantId = tenantId,
                PlantLocationId = entity.PlantLocationId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            }).ToList();
            await _repository.ReplaceEntityUsersAsync(entity.Id, "TrainingCatalogue", "Trainer", trainerUsers);
        }

        // Replace verifier users
        if (req.VerifierUsers != null)
        {
            var verifierUsers = req.VerifierUsers.Select(u => new TrainingGroupUser
            {
                Id = Guid.NewGuid(),
                EntityId = entity.Id,
                EntityCode = "TrainingCatalogue",
                EntityType = "TrainingVerifier",
                UserId = u.UserId,
                UserName = u.UserName,
                Email = u.Email,
                LocationId = u.LocationId,
                LocationName = u.LocationName,
                DepartmentId = u.DepartmentId,
                DepartmentName = u.DepartmentName,
                RoleId = u.RoleId,
                RoleName = u.RoleName,
                TenantId = tenantId,
                PlantLocationId = entity.PlantLocationId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            }).ToList();
            await _repository.ReplaceEntityUsersAsync(entity.Id, "TrainingCatalogue", "TrainingVerifier", verifierUsers);
        }

        // Re-fetch with details for response
        var refreshed = await _repository.GetByIdWithDetailsAsync(updated.Id, Guid.Parse(tenantId));
        var dto = MapToDto(refreshed ?? updated);

        // Load and map trainer/verifier users for response
        var trainerUserEntities = await _repository.GetEntityUsersAsync(entity.Id, "TrainingCatalogue", "Trainer");
        var verifierUserEntities = await _repository.GetEntityUsersAsync(entity.Id, "TrainingCatalogue", "TrainingVerifier");
        dto.TrainerUsers = trainerUserEntities.Select(MapUserToDto).ToList();
        dto.VerifierUsers = verifierUserEntities.Select(MapUserToDto).ToList();

        return ValueDataResponse<TrainingCatalogueDto>.Success(dto, "Training catalogue updated successfully");
    }

    private static TrainingCatalogueDto MapToDto(Domain.Entities.TrainingCatalogue e)
    {
        return new TrainingCatalogueDto
        {
            Id = e.Id,
            Title = e.Title,
            Code = e.Code,
            TrainingSpecification = e.TrainingSpecification.ToString(),
            ExternalClientId = e.ExternalClientId,
            ExternalClientName = e.ExternalClientName,
            Description = e.Description,
            Instructions = e.Instructions,
            Version = e.Version,
            CategoryId = e.CategoryId,
            CategoryName = e.CategoryName,
            SubCategories = e.SubCategories,
            TrainingType = e.TrainingType,
            DeliveryMode = e.DeliveryMode,
            DurationValue = e.DurationValue,
            DurationUnit = e.DurationUnit,
            Duration = e.DurationValue.HasValue ? $"{e.DurationValue} {e.DurationUnit}" : null,
            MinimumTimeValue = e.MinimumTimeValue,
            MinimumTimeUnit = e.MinimumTimeUnit,
            DueDays = e.DueDays,
            RetrainingDays = e.RetrainingDays,
            MeetingPlatformId = e.MeetingPlatformId,
            MeetingPlatformName = e.MeetingPlatformName,
            MeetingLink = e.MeetingLink,
            MaxPeople = e.MaxPeople,
            DepartmentIds = e.DepartmentIds,
            DepartmentNames = e.DepartmentNames,
            LocationIds = e.LocationIds,
            LocationNames = e.LocationNames,
            AssignedUserIds = e.AssignedUserIds,
            AssignedUserNames = e.AssignedUserNames,
            TrainerIds = e.TrainerIds,
            TrainerNames = e.TrainerNames,
            AssessmentRequired = e.AssessmentRequired,
            ExamId = e.ExamId,
            ExamName = e.ExamName,
            CertificationValidity = e.CertificationValidity,
            VerificationRequired = e.VerificationRequired,
            AllowVoluntaryEnrollment = e.AllowVoluntaryEnrollment,
            SupervisorApprovalRequired = e.SupervisorApprovalRequired,
            FileUploadRequired = e.FileUploadRequired,
            ShowMaterialChanges = e.ShowMaterialChanges,
            TrainingReviewerId = e.TrainingReviewerId,
            TrainingReviewerName = e.TrainingReviewerName,
            Tags = e.Tags,
            Status = e.Status.ToString(),
            EnrolledCount = e.EnrolledCount,
            CompletedCount = e.CompletedCount,
            PrerequisitesRequiredCount = e.PrerequisitesRequiredCount,
            PrerequisitesOptionalCount = e.PrerequisitesOptionalCount,
            MaterialsCount = e.MaterialsCount,
            IsActive = e.IsActive,
            CreatedAt = e.CreatedAt,
            CreatedBy = e.CreatedBy,
            UpdatedAt = e.UpdatedAt,
            UpdatedBy = e.UpdatedBy,
            Prerequisites = e.Prerequisites?.Where(p => !p.IsDeleted).Select(p => new TrainingCataloguePrerequisiteDto
            {
                Id = p.Id,
                TrainingCatalogueId = p.TrainingCatalogueId,
                PrerequisiteTrainingId = p.PrerequisiteTrainingId,
                PrerequisiteTitle = p.PrerequisiteTitle,
                PrerequisiteCode = p.PrerequisiteCode,
                IsRequired = p.IsRequired,
                DisplayOrder = p.DisplayOrder
            }).ToList(),
            Materials = e.Materials?.Where(m => !m.IsDeleted).Select(m => new TrainingCatalogueMaterialDto
            {
                Id = m.Id,
                TrainingCatalogueId = m.TrainingCatalogueId,
                FileName = m.FileName,
                FileSize = m.FileSize,
                FileType = m.FileType,
                MaterialCategory = m.MaterialCategory,
                StorageUrl = m.StorageUrl,
                Status = m.Status,
                MandatoryOption = m.MandatoryOption,
                DisplayOrder = m.DisplayOrder
            }).ToList()
        };
    }

    private static TrainingGroupUserDto MapUserToDto(TrainingGroupUser u)
    {
        return new TrainingGroupUserDto
        {
            Id = u.Id,
            TrainingGroupId = u.TrainingGroupId,
            EntityId = u.EntityId,
            EntityCode = u.EntityCode,
            EntityType = u.EntityType,
            UserId = u.UserId,
            UserName = u.UserName,
            Email = u.Email,
            LocationId = u.LocationId,
            LocationName = u.LocationName,
            DepartmentId = u.DepartmentId,
            DepartmentName = u.DepartmentName,
            RoleId = u.RoleId,
            RoleName = u.RoleName
        };
    }
}
