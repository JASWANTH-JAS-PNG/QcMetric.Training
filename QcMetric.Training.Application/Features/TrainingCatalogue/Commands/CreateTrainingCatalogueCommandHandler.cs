using System.Text.Json;
using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Domain.Enums;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingCatalogue.Commands;

public class CreateTrainingCatalogueCommandHandler : ICommandHandler<CreateTrainingCatalogueCommand, ValueDataResponse<TrainingCatalogueDto>>
{
    private readonly ITrainingCatalogueRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public CreateTrainingCatalogueCommandHandler(
        ITrainingCatalogueRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<TrainingCatalogueDto>> HandleAsync(
        CreateTrainingCatalogueCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;
        var plantLocationId = _tenantAccessor.TenantContext?.PlantLocationId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
            return ValueDataResponse<TrainingCatalogueDto>.Failure("Invalid tenant information");

        var req = request.Request;

        // Generate code if not provided
        var code = req.Code;
        if (string.IsNullOrEmpty(code))
        {
            code = await _repository.GenerateNextCodeAsync(Guid.Parse(tenantId));
        }
        else
        {
            // Check for duplicate code
            var existing = await _repository.GetByCodeAsync(code, Guid.Parse(tenantId));
            if (existing != null)
                return ValueDataResponse<TrainingCatalogueDto>.Failure($"Training code '{code}' already exists");
        }

        // Check for duplicate title
        if (!string.IsNullOrWhiteSpace(req.Title))
        {
            var existingByTitle = await _repository.GetByTitleAsync(req.Title, Guid.Parse(tenantId));
            if (existingByTitle != null)
                return ValueDataResponse<TrainingCatalogueDto>.Failure($"Training title '{req.Title}' already exists");
        }

        // Parse status
        var status = TrainingCatalogueStatus.Draft;
        if (!string.IsNullOrEmpty(req.Status) && Enum.TryParse<TrainingCatalogueStatus>(req.Status.Replace(" ", ""), true, out var parsedStatus))
        {
            status = parsedStatus;
        }

        // Parse specification
        var spec = TrainingSpecification.General;
        if (!string.IsNullOrEmpty(req.TrainingSpecification) && Enum.TryParse<TrainingSpecification>(req.TrainingSpecification.Replace("-", ""), true, out var parsedSpec))
        {
            spec = parsedSpec;
        }

        var entity = new Domain.Entities.TrainingCatalogue
        {
            Id = Guid.NewGuid(),
            Title = req.Title,
            Code = code,
            TrainingSpecification = spec,
            ExternalClientId = req.ExternalClientId,
            ExternalClientName = req.ExternalClientName,
            Description = req.Description,
            Instructions = req.Instructions,
            Version = "1.0",
            CategoryId = req.CategoryId,
            CategoryName = req.CategoryName,
            SubCategories = req.SubCategories,
            TrainingType = req.TrainingType,
            DeliveryMode = req.DeliveryMode,
            DurationValue = req.DurationValue,
            DurationUnit = req.DurationUnit,
            MinimumTimeValue = req.MinimumTimeValue,
            MinimumTimeUnit = req.MinimumTimeUnit,
            DueDays = req.DueDays,
            RetrainingDays = req.RetrainingDays,
            MeetingPlatformId = req.MeetingPlatformId,
            MeetingPlatformName = req.MeetingPlatformName,
            MeetingLink = req.MeetingLink,
            MaxPeople = req.MaxPeople,
            DepartmentIds = req.DepartmentIds != null ? JsonSerializer.Serialize(req.DepartmentIds) : null,
            DepartmentNames = req.DepartmentNames != null ? JsonSerializer.Serialize(req.DepartmentNames) : null,
            LocationIds = req.LocationIds != null ? JsonSerializer.Serialize(req.LocationIds) : null,
            LocationNames = req.LocationNames != null ? JsonSerializer.Serialize(req.LocationNames) : null,
            AssignedUserIds = req.AssignedUserIds != null ? JsonSerializer.Serialize(req.AssignedUserIds) : null,
            AssignedUserNames = req.AssignedUserNames != null ? JsonSerializer.Serialize(req.AssignedUserNames) : null,
            TrainerIds = req.TrainerIds != null ? JsonSerializer.Serialize(req.TrainerIds) : null,
            TrainerNames = req.TrainerNames != null ? JsonSerializer.Serialize(req.TrainerNames) : null,
            AssessmentRequired = req.AssessmentRequired,
            ExamId = req.ExamId,
            ExamName = req.ExamName,
            CertificationValidity = req.CertificationValidity,
            VerificationRequired = req.VerificationRequired,
            AllowVoluntaryEnrollment = req.AllowVoluntaryEnrollment,
            SupervisorApprovalRequired = req.SupervisorApprovalRequired,
            FileUploadRequired = req.FileUploadRequired,
            ShowMaterialChanges = req.ShowMaterialChanges,
            TrainingReviewerId = req.TrainingReviewerId,
            TrainingReviewerName = req.TrainingReviewerName,
            Tags = req.Tags != null ? JsonSerializer.Serialize(req.Tags) : null,
            Status = status,
            TenantId = tenantId,
            PlantLocationId = plantLocationId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            IsDeleted = false
        };

        // Map prerequisites
        if (req.Prerequisites != null)
        {
            int order = 0;
            foreach (var p in req.Prerequisites)
            {
                entity.Prerequisites.Add(new TrainingCataloguePrerequisite
                {
                    Id = Guid.NewGuid(),
                    TrainingCatalogueId = entity.Id,
                    PrerequisiteTrainingId = p.PrerequisiteTrainingId ?? Guid.Empty,
                    PrerequisiteTitle = p.PrerequisiteTitle,
                    PrerequisiteCode = p.PrerequisiteCode,
                    IsRequired = p.IsRequired,
                    DisplayOrder = p.DisplayOrder > 0 ? p.DisplayOrder : order++,
                    TenantId = tenantId,
                    PlantLocationId = plantLocationId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                });
            }
            entity.PrerequisitesRequiredCount = req.Prerequisites.Count(p => p.IsRequired);
            entity.PrerequisitesOptionalCount = req.Prerequisites.Count(p => !p.IsRequired);
        }

        // Map materials
        if (req.Materials != null)
        {
            int order = 0;
            foreach (var m in req.Materials)
            {
                entity.Materials.Add(new TrainingCatalogueMaterial
                {
                    Id = Guid.NewGuid(),
                    TrainingCatalogueId = entity.Id,
                    FileName = m.FileName,
                    FileSize = m.FileSize,
                    FileType = m.FileType,
                    MaterialCategory = m.MaterialCategory,
                    StorageUrl = m.StorageUrl,
                    MandatoryOption = m.MandatoryOption,
                    DisplayOrder = m.DisplayOrder > 0 ? m.DisplayOrder : order++,
                    TenantId = tenantId,
                    PlantLocationId = plantLocationId,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                });
            }
            entity.MaterialsCount = req.Materials.Count;
        }

        var created = await _repository.AddAsync(entity);

        // Save trainer users to TrainingGroupUsers table
        if (req.TrainerUsers != null && req.TrainerUsers.Any())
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
                PlantLocationId = plantLocationId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            }).ToList();
            await _repository.ReplaceEntityUsersAsync(entity.Id, "TrainingCatalogue", "Trainer", trainerUsers);
        }

        // Save verifier users to TrainingGroupUsers table
        if (req.VerifierUsers != null && req.VerifierUsers.Any())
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
                PlantLocationId = plantLocationId,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            }).ToList();
            await _repository.ReplaceEntityUsersAsync(entity.Id, "TrainingCatalogue", "TrainingVerifier", verifierUsers);
        }

        var dto = MapToDto(created);

        // Load and map trainer/verifier users for response
        var trainerUserEntities = await _repository.GetEntityUsersAsync(entity.Id, "TrainingCatalogue", "Trainer");
        var verifierUserEntities = await _repository.GetEntityUsersAsync(entity.Id, "TrainingCatalogue", "TrainingVerifier");
        dto.TrainerUsers = trainerUserEntities.Select(MapUserToDto).ToList();
        dto.VerifierUsers = verifierUserEntities.Select(MapUserToDto).ToList();

        return ValueDataResponse<TrainingCatalogueDto>.Success(dto, "Training catalogue created successfully");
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
