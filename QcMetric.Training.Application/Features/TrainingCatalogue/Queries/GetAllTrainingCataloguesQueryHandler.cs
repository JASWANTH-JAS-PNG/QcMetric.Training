using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingCatalogue.Queries;

public class GetAllTrainingCataloguesQueryHandler : IQueryHandler<GetAllTrainingCataloguesQuery, PaginatedListResponse<TrainingCatalogueDto>>
{
    private readonly ITrainingCatalogueRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetAllTrainingCataloguesQueryHandler(
        ITrainingCatalogueRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<PaginatedListResponse<TrainingCatalogueDto>> HandleAsync(
        GetAllTrainingCataloguesQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
            return PaginatedListResponse<TrainingCatalogueDto>.Failure("Invalid tenant information");

        var (items, totalCount) = await _repository.GetAllAsync(
            Guid.Parse(tenantId),
            request.Pagination,
            request.SearchTerm,
            request.Status,
            request.Category,
            request.TrainingType,
            request.DeliveryMode,
            request.IsActive);

        // Batch-load all trainer/verifier users for the fetched catalogue items
        var catalogueIds = items.Select(i => i.Id).ToList();
        var allEntityUsers = await _repository.GetEntityUsersForMultipleEntitiesAsync(catalogueIds, "TrainingCatalogue");
        var usersByEntity = allEntityUsers.GroupBy(u => u.EntityId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var dtos = items.Select(e =>
        {
            var dto = MapToDto(e);
            if (usersByEntity.TryGetValue(e.Id, out var entityUsers))
            {
                dto.TrainerUsers = entityUsers
                    .Where(u => u.EntityType == "Trainer")
                    .Select(MapUserToDto).ToList();
                dto.VerifierUsers = entityUsers
                    .Where(u => u.EntityType == "TrainingVerifier")
                    .Select(MapUserToDto).ToList();
            }
            return dto;
        }).ToList();

        return PaginatedListResponse<TrainingCatalogueDto>.Success(
            dtos,
            request.Pagination.PageIndex,
            request.Pagination.PageSize,
            totalCount,
            "Training catalogues retrieved successfully");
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
            UpdatedBy = e.UpdatedBy
        };
    }
}
