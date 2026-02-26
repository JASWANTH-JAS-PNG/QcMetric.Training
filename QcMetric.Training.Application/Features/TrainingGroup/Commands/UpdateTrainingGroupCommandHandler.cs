using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using System.Text.Json;

namespace QcMetric.Training.Application.Features.TrainingGroup.Commands;

public class UpdateTrainingGroupCommandHandler : ICommandHandler<UpdateTrainingGroupCommand, ValueDataResponse<TrainingGroupDto>>
{
    private readonly ITrainingGroupRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public UpdateTrainingGroupCommandHandler(
        ITrainingGroupRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<TrainingGroupDto>> HandleAsync(UpdateTrainingGroupCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;
        var plantLocationId = _tenantAccessor.TenantContext?.PlantLocationId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<TrainingGroupDto>.Failure("Invalid tenant information");
        }

        var existing = await _repository.GetByIdAsync(request.Request.Id, Guid.Parse(tenantId));
        if (existing == null)
        {
            return ValueDataResponse<TrainingGroupDto>.Failure("Training group not found");
        }

        existing.GroupName = request.Request.GroupName;
        existing.GroupType = request.Request.GroupType;
        existing.Description = request.Request.Description;
        existing.Version = request.Request.Version;
        existing.LinkedEntity = request.Request.LinkedEntity;
        existing.LinkedEntityId = request.Request.LinkedEntityId;
        existing.SelectedLocationIds = request.Request.SelectedLocationIds != null ? JsonSerializer.Serialize(request.Request.SelectedLocationIds) : null;
        existing.MemberUserIds = request.Request.MemberUserIds != null ? JsonSerializer.Serialize(request.Request.MemberUserIds) : null;
        existing.DepartmentIds = request.Request.DepartmentIds != null ? JsonSerializer.Serialize(request.Request.DepartmentIds) : null;
        existing.RoleIds = request.Request.RoleIds != null ? JsonSerializer.Serialize(request.Request.RoleIds) : null;
        existing.NumberOfMembers = request.Request.MemberUserIds?.Count ?? existing.NumberOfMembers;
        existing.DisplayOrder = request.Request.DisplayOrder;
        existing.IsActive = request.Request.IsActive;
        existing.Status = request.Request.Status;
        existing.UpdatedAt = DateTime.UtcNow;
        existing.UpdatedBy = userId;

        var updated = await _repository.UpdateAsync(existing);

        // Build and replace TrainingGroupUser junction records
        var groupUsers = BuildGroupUsers(request.Request, updated.Id, tenantId, plantLocationId, userId);
        if (groupUsers.Any())
        {
            await _repository.ReplaceGroupUsersAsync(updated.Id, groupUsers);
            updated.NumberOfMembers = groupUsers.Select(gu => gu.UserId).Distinct().Count();
            await _repository.UpdateAsync(updated);
        }
        else if (request.Request.MemberUserIds == null || request.Request.MemberUserIds.Count == 0)
        {
            // Clear group users if no members sent
            await _repository.ReplaceGroupUsersAsync(updated.Id, new List<Domain.Entities.TrainingGroupUser>());
            updated.NumberOfMembers = 0;
            await _repository.UpdateAsync(updated);
        }

        // Build and replace TrainingGroupCondition records
        var groupConditions = BuildGroupConditions(request.Request.Conditions, updated.Id, tenantId, plantLocationId, userId);
        await _repository.ReplaceGroupConditionsAsync(updated.Id, groupConditions);

        // Re-fetch with users and conditions for the response
        var withUsers = await _repository.GetByIdWithUsersAndConditionsAsync(updated.Id, Guid.Parse(tenantId));
        var dto = TrainingGroupMapper.ToDto(withUsers ?? updated);

        return ValueDataResponse<TrainingGroupDto>.Success(dto, "Training group updated successfully");
    }

    private static List<Domain.Entities.TrainingGroupUser> BuildGroupUsers(
        UpdateTrainingGroupRequest request, Guid groupId, string tenantId, string plantLocationId, string userId)
    {
        var groupUsers = new List<Domain.Entities.TrainingGroupUser>();
        var now = DateTime.UtcNow;

        if (request.GroupUsers != null && request.GroupUsers.Any())
        {
            foreach (var gu in request.GroupUsers)
            {
                groupUsers.Add(new Domain.Entities.TrainingGroupUser
                {
                    Id = Guid.NewGuid(),
                    EntityId = groupId,
                    EntityCode = "TrainingGroup",
                    EntityType = "Member",
                    TrainingGroupId = groupId,
                    UserId = gu.UserId,
                    UserName = gu.UserName,
                    Email = gu.Email,
                    LocationId = gu.LocationId,
                    LocationName = gu.LocationName,
                    DepartmentId = gu.DepartmentId,
                    DepartmentName = gu.DepartmentName,
                    RoleId = gu.RoleId,
                    RoleName = gu.RoleName,
                    TenantId = tenantId,
                    PlantLocationId = plantLocationId,
                    CreatedAt = now,
                    CreatedBy = userId
                });
            }
        }
        else if (request.MemberUserIds != null && request.MemberUserIds.Any())
        {
            foreach (var uid in request.MemberUserIds.Distinct())
            {
                groupUsers.Add(new Domain.Entities.TrainingGroupUser
                {
                    Id = Guid.NewGuid(),
                    EntityId = groupId,
                    EntityCode = "TrainingGroup",
                    EntityType = "Member",
                    TrainingGroupId = groupId,
                    UserId = uid,
                    TenantId = tenantId,
                    PlantLocationId = plantLocationId,
                    CreatedAt = now,
                    CreatedBy = userId
                });
            }
        }

        return groupUsers;
    }

    private static List<Domain.Entities.TrainingGroupCondition> BuildGroupConditions(
        List<GroupConditionInput>? conditions, Guid groupId, string tenantId, string plantLocationId, string userId)
    {
        var result = new List<Domain.Entities.TrainingGroupCondition>();
        if (conditions == null || !conditions.Any()) return result;

        var now = DateTime.UtcNow;
        var order = 0;
        foreach (var c in conditions)
        {
            result.Add(new Domain.Entities.TrainingGroupCondition
            {
                Id = Guid.NewGuid(),
                TrainingGroupId = groupId,
                Field = c.Field,
                Operator = c.Operator,
                Value = c.Value,
                ValueId = c.ValueId,
                Logic = c.Logic,
                DisplayOrder = order++,
                TenantId = tenantId,
                PlantLocationId = plantLocationId,
                CreatedAt = now,
                CreatedBy = userId
            });
        }
        return result;
    }
}
