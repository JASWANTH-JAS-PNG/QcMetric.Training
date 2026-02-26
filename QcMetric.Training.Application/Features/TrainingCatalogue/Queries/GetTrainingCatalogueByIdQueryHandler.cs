using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Features.TrainingCatalogue.Queries;

public class GetTrainingCatalogueByIdQueryHandler : IQueryHandler<GetTrainingCatalogueByIdQuery, ValueDataResponse<TrainingCatalogueDto>>
{
    private readonly ITrainingCatalogueRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetTrainingCatalogueByIdQueryHandler(
        ITrainingCatalogueRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<TrainingCatalogueDto>> HandleAsync(
        GetTrainingCatalogueByIdQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
            return ValueDataResponse<TrainingCatalogueDto>.Failure("Invalid tenant information");

        var entity = await _repository.GetByIdWithDetailsAsync(request.Id, Guid.Parse(tenantId));

        if (entity == null)
            return ValueDataResponse<TrainingCatalogueDto>.Failure("Training catalogue not found");

        var dto = new TrainingCatalogueDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Code = entity.Code,
            TrainingSpecification = entity.TrainingSpecification.ToString(),
            ExternalClientId = entity.ExternalClientId,
            ExternalClientName = entity.ExternalClientName,
            Description = entity.Description,
            Instructions = entity.Instructions,
            Version = entity.Version,
            CategoryId = entity.CategoryId,
            CategoryName = entity.CategoryName,
            SubCategories = entity.SubCategories,
            TrainingType = entity.TrainingType,
            DeliveryMode = entity.DeliveryMode,
            DurationValue = entity.DurationValue,
            DurationUnit = entity.DurationUnit,
            Duration = entity.DurationValue.HasValue ? $"{entity.DurationValue} {entity.DurationUnit}" : null,
            MinimumTimeValue = entity.MinimumTimeValue,
            MinimumTimeUnit = entity.MinimumTimeUnit,
            DueDays = entity.DueDays,
            RetrainingDays = entity.RetrainingDays,
            MeetingPlatformId = entity.MeetingPlatformId,
            MeetingPlatformName = entity.MeetingPlatformName,
            MeetingLink = entity.MeetingLink,
            MaxPeople = entity.MaxPeople,
            DepartmentIds = entity.DepartmentIds,
            DepartmentNames = entity.DepartmentNames,
            LocationIds = entity.LocationIds,
            LocationNames = entity.LocationNames,
            AssignedUserIds = entity.AssignedUserIds,
            AssignedUserNames = entity.AssignedUserNames,
            TrainerIds = entity.TrainerIds,
            TrainerNames = entity.TrainerNames,
            AssessmentRequired = entity.AssessmentRequired,
            ExamId = entity.ExamId,
            ExamName = entity.ExamName,
            CertificationValidity = entity.CertificationValidity,
            VerificationRequired = entity.VerificationRequired,
            AllowVoluntaryEnrollment = entity.AllowVoluntaryEnrollment,
            SupervisorApprovalRequired = entity.SupervisorApprovalRequired,
            FileUploadRequired = entity.FileUploadRequired,
            ShowMaterialChanges = entity.ShowMaterialChanges,
            TrainingReviewerId = entity.TrainingReviewerId,
            TrainingReviewerName = entity.TrainingReviewerName,
            Tags = entity.Tags,
            Status = entity.Status.ToString(),
            EnrolledCount = entity.EnrolledCount,
            CompletedCount = entity.CompletedCount,
            PrerequisitesRequiredCount = entity.PrerequisitesRequiredCount,
            PrerequisitesOptionalCount = entity.PrerequisitesOptionalCount,
            MaterialsCount = entity.MaterialsCount,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt,
            CreatedBy = entity.CreatedBy,
            UpdatedAt = entity.UpdatedAt,
            UpdatedBy = entity.UpdatedBy,
            Prerequisites = entity.Prerequisites?.Where(p => !p.IsDeleted).Select(p => new TrainingCataloguePrerequisiteDto
            {
                Id = p.Id,
                TrainingCatalogueId = p.TrainingCatalogueId,
                PrerequisiteTrainingId = p.PrerequisiteTrainingId,
                PrerequisiteTitle = p.PrerequisiteTitle,
                PrerequisiteCode = p.PrerequisiteCode,
                IsRequired = p.IsRequired,
                DisplayOrder = p.DisplayOrder
            }).ToList(),
            Materials = entity.Materials?.Where(m => !m.IsDeleted).Select(m => new TrainingCatalogueMaterialDto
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

        // Load trainer and verifier users from TrainingGroupUsers table
        var trainerUsers = await _repository.GetEntityUsersAsync(entity.Id, "TrainingCatalogue", "Trainer");
        var verifierUsers = await _repository.GetEntityUsersAsync(entity.Id, "TrainingCatalogue", "TrainingVerifier");
        dto.TrainerUsers = trainerUsers.Select(MapUserToDto).ToList();
        dto.VerifierUsers = verifierUsers.Select(MapUserToDto).ToList();

        return ValueDataResponse<TrainingCatalogueDto>.Success(dto, "Training catalogue retrieved successfully");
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
