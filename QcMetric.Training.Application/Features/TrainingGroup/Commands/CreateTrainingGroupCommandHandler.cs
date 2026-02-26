using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using System.Text.Json;

namespace QcMetric.Training.Application.Features.TrainingGroup.Commands;

public class CreateTrainingGroupCommandHandler : ICommandHandler<CreateTrainingGroupCommand, ValueDataResponse<TrainingGroupDto>>
{
    private readonly ITrainingGroupRepository _repository;
    private readonly ITenantContextAccessor _tenantAccessor;

    public CreateTrainingGroupCommandHandler(
        ITrainingGroupRepository repository,
        ITenantContextAccessor tenantAccessor)
    {
        _repository = repository;
        _tenantAccessor = tenantAccessor;
    }

    public async Task<ValueDataResponse<TrainingGroupDto>> HandleAsync(CreateTrainingGroupCommand request, CancellationToken cancellationToken)
    {
        var userId = _tenantAccessor.TenantContext?.UserId ?? "System";
        var tenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty;
        var plantLocationId = _tenantAccessor.TenantContext?.PlantLocationId ?? string.Empty;

        if (string.IsNullOrEmpty(tenantId))
        {
            return ValueDataResponse<TrainingGroupDto>.Failure("Invalid tenant information");
        }

        var entity = new Domain.Entities.TrainingGroup
        {
            Id = Guid.NewGuid(),
            GroupName = request.Request.GroupName,
            GroupType = request.Request.GroupType,
            Description = request.Request.Description,
            Version = request.Request.Version,
            AutoCreated = request.Request.AutoCreated,
            LinkedEntity = request.Request.LinkedEntity,
            LinkedEntityId = request.Request.LinkedEntityId,
            SelectedLocationIds = request.Request.SelectedLocationIds != null ? JsonSerializer.Serialize(request.Request.SelectedLocationIds) : null,
            MemberUserIds = request.Request.MemberUserIds != null ? JsonSerializer.Serialize(request.Request.MemberUserIds) : null,
            DepartmentIds = request.Request.DepartmentIds != null ? JsonSerializer.Serialize(request.Request.DepartmentIds) : null,
            RoleIds = request.Request.RoleIds != null ? JsonSerializer.Serialize(request.Request.RoleIds) : null,
            NumberOfMembers = request.Request.MemberUserIds?.Count ?? 0,
            DisplayOrder = request.Request.DisplayOrder,
            IsActive = request.Request.IsActive,
            Status = request.Request.Status,
            TrainingsAssigned = 0,
            CompletedCount = 0,
            InProgressCount = 0,
            PendingCount = 0,
            TenantId = tenantId,
            PlantLocationId = plantLocationId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = userId,
            IsDeleted = false
        };

        var created = await _repository.AddAsync(entity);

        // Build and save TrainingGroupUser junction records
        var groupUsers = BuildGroupUsers(request.Request, created.Id, tenantId, plantLocationId, userId);
        if (groupUsers.Any())
        {
            await _repository.ReplaceGroupUsersAsync(created.Id, groupUsers);
            // Update numberOfMembers from actual distinct users
            created.NumberOfMembers = groupUsers.Select(gu => gu.UserId).Distinct().Count();
            await _repository.UpdateAsync(created);
        }

        // Build and save TrainingGroupCondition records
        var groupConditions = BuildGroupConditions(request.Request.Conditions, created.Id, tenantId, plantLocationId, userId);
        if (groupConditions.Any())
        {
            await _repository.ReplaceGroupConditionsAsync(created.Id, groupConditions);
        }

        // Re-fetch with users and conditions for the response
        var withUsers = await _repository.GetByIdWithUsersAndConditionsAsync(created.Id, Guid.Parse(tenantId));
        var dto = TrainingGroupMapper.ToDto(withUsers ?? created);

        return ValueDataResponse<TrainingGroupDto>.Success(dto, "Training group created successfully");
    }

    private static List<Domain.Entities.TrainingGroupUser> BuildGroupUsers(
        CreateTrainingGroupRequest request, Guid groupId, string tenantId, string plantLocationId, string userId)
    {
        var groupUsers = new List<Domain.Entities.TrainingGroupUser>();
        var now = DateTime.UtcNow;

        if (request.GroupUsers != null && request.GroupUsers.Any())
        {
            // Use explicit GroupUsers from request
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
            // Fall back to MemberUserIds for backward compatibility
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
