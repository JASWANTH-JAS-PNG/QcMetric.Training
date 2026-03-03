using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingAssignment.Queries;

public class GetAllTrainingAssignmentsQueryHandler
    : IQueryHandler<GetAllTrainingAssignmentsQuery, PaginatedListResponse<TrainingAssignmentDto>>
{
    private readonly ITrainingAssignmentRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetAllTrainingAssignmentsQueryHandler(
        ITrainingAssignmentRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<PaginatedListResponse<TrainingAssignmentDto>> HandleAsync(
        GetAllTrainingAssignmentsQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
            return PaginatedListResponse<TrainingAssignmentDto>.Failure("Invalid tenant information");

        var (items, totalCount) = await _repository.GetAllAsync(
            Guid.Parse(tenantId),
            request.Pagination,
            request.SearchTerm,
            request.AssignmentLevel,
            request.TrainingType,
            request.Priority,
            request.IsActive,
            request.TypeId);

        var dtos = items.Select(MapToDto).ToList();

        // Enrich DTOs with training title/code
        await _repository.EnrichWithTrainingInfoAsync(dtos);

        return PaginatedListResponse<TrainingAssignmentDto>.Success(
            dtos,
            request.Pagination.PageIndex,
            request.Pagination.PageSize,
            totalCount,
            "Assignments retrieved successfully");
    }

    private static TrainingAssignmentDto MapToDto(Domain.Entities.TrainingAssignment e)
    {
        return new TrainingAssignmentDto
        {
            Id = e.Id,
            AssignmentLevel = e.AssignmentLevel,
            TrainingType = e.TrainingType,
            TypeId = e.TypeId,
            AssignedToUserId = e.AssignedToUserId,
            AssignedToGroupId = e.AssignedToGroupId,
            AssignedToDepartmentId = e.AssignedToDepartmentId,
            AssignedToRoleId = e.AssignedToRoleId,
            AssignedToPlantId = e.AssignedToPlantId,
            AssignedToOrganizationId = e.AssignedToOrganizationId,
            ValidityDays = e.ValidityDays,
            ValidityFromDate = e.ValidityFromDate,
            DueDate = e.DueDate,
            Priority = e.Priority,
            VersionNumber = e.VersionNumber,
            IsActive = e.IsActive,
            AssignedByUserId = e.AssignedByUserId,
            AssignedDate = e.AssignedDate,
            Remarks = e.Remarks,
            TenantId = e.TenantId,
            CreatedAt = e.CreatedAt,
            CreatedBy = e.CreatedBy,
            UpdatedAt = e.UpdatedAt,
            UpdatedBy = e.UpdatedBy
        };
    }
}
