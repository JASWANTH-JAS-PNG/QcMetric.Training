using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;

namespace QcMetric.Training.Application.Features.TrainingAssignment.Queries;

public class GetTrainingAssignmentByIdQueryHandler
    : IQueryHandler<GetTrainingAssignmentByIdQuery, ValueDataResponse<TrainingAssignmentDto>>
{
    private readonly ITrainingAssignmentRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public GetTrainingAssignmentByIdQueryHandler(
        ITrainingAssignmentRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<TrainingAssignmentDto>> HandleAsync(
        GetTrainingAssignmentByIdQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
            return ValueDataResponse<TrainingAssignmentDto>.Failure("Invalid tenant information");

        var entity = await _repository.GetByIdAsync(request.Id, Guid.Parse(tenantId));
        if (entity == null)
            return ValueDataResponse<TrainingAssignmentDto>.Failure("Assignment not found");

        var dto = MapToDto(entity);
        await _repository.EnrichWithTrainingInfoAsync(new List<TrainingAssignmentDto> { dto });

        return ValueDataResponse<TrainingAssignmentDto>.Success(dto, "Assignment retrieved successfully");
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
