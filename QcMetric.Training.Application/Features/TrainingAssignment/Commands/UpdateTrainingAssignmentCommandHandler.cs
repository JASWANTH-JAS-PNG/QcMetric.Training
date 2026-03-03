using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.Response;
using System.Text.Json;

namespace QcMetric.Training.Application.Features.TrainingAssignment.Commands;

public class UpdateTrainingAssignmentCommandHandler
    : ICommandHandler<UpdateTrainingAssignmentCommand, ValueDataResponse<TrainingAssignmentDto>>
{
    private readonly ITrainingAssignmentRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public UpdateTrainingAssignmentCommandHandler(
        ITrainingAssignmentRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<TrainingAssignmentDto>> HandleAsync(
        UpdateTrainingAssignmentCommand command, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;
        var plantLocationId = _tenantAccessor.TenantContext?.PlantLocationId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
            return ValueDataResponse<TrainingAssignmentDto>.Failure("Invalid tenant information");

        var tenantGuid = Guid.Parse(tenantId);
        var entity = await _repository.GetByIdAsync(command.Id, tenantGuid);
        if (entity == null)
            return ValueDataResponse<TrainingAssignmentDto>.Failure("Assignment not found");

        var req = command.Request;

        // Track field-level changes (collect diffs first, assign VersionId later)
        var diffs = new List<(string FieldName, string? OldValue, string? NewValue)>();

        if (req.DueDate.HasValue && req.DueDate != entity.DueDate)
        {
            diffs.Add(("DueDate", entity.DueDate?.ToString("O"), req.DueDate.Value.ToString("O")));
            entity.DueDate = req.DueDate.Value;
        }

        if (req.ValidityDays.HasValue && req.ValidityDays != entity.ValidityDays)
        {
            diffs.Add(("ValidityDays", entity.ValidityDays?.ToString(), req.ValidityDays.Value.ToString()));
            entity.ValidityDays = req.ValidityDays.Value;
        }

        if (req.ValidityFromDate.HasValue && req.ValidityFromDate != entity.ValidityFromDate)
        {
            diffs.Add(("ValidityFromDate", entity.ValidityFromDate?.ToString("O"), req.ValidityFromDate.Value.ToString("O")));
            entity.ValidityFromDate = req.ValidityFromDate.Value;
        }

        if (!string.IsNullOrWhiteSpace(req.Priority) && req.Priority != entity.Priority)
        {
            diffs.Add(("Priority", entity.Priority, req.Priority));
            entity.Priority = req.Priority;
        }

        if (req.Remarks != null && req.Remarks != entity.Remarks)
        {
            diffs.Add(("Remarks", entity.Remarks, req.Remarks));
            entity.Remarks = req.Remarks;
        }

        if (req.IsActive.HasValue && req.IsActive != entity.IsActive)
        {
            diffs.Add(("IsActive", entity.IsActive.ToString(), req.IsActive.Value.ToString()));
            entity.IsActive = req.IsActive.Value;
        }

        if (diffs.Count == 0)
            return ValueDataResponse<TrainingAssignmentDto>.Success(MapToDto(entity), "No changes detected");

        // Increment version
        entity.VersionNumber++;
        entity.UpdatedBy = userId;
        entity.UpdatedAt = DateTime.UtcNow;

        // Create version snapshot
        var versionId = Guid.NewGuid();
        var version = new TrainingAssignmentVersion
        {
            Id = versionId,
            AssignmentId = entity.Id,
            VersionNumber = entity.VersionNumber,
            ChangeType = "Modified",
            ChangeReason = req.ChangeReason,
            SnapshotData = JsonSerializer.Serialize(entity),
            ChangedByUserId = userId,
            ChangedAt = DateTime.UtcNow,
            TenantId = tenantId,
            PlantLocationId = plantLocationId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        };

        // Build change logs with the version ID
        var changeLogs = diffs.Select(d => new TrainingAssignmentChangeLog
        {
            Id = Guid.NewGuid(),
            VersionId = versionId,
            FieldName = d.FieldName,
            OldValue = d.OldValue,
            NewValue = d.NewValue,
            TenantId = tenantId,
            PlantLocationId = plantLocationId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId
        }).ToList();

        await _repository.UpdateAsync(entity);
        await _repository.AddVersionAsync(version);
        await _repository.AddChangeLogsAsync(changeLogs);

        return ValueDataResponse<TrainingAssignmentDto>.Success(
            MapToDto(entity),
            $"Assignment updated successfully (v{entity.VersionNumber}, {changeLogs.Count} field(s) changed)");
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
