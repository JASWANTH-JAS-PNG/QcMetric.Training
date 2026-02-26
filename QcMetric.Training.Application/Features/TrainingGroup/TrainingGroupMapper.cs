using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.DTOs;
using System.Text.Json;

namespace QcMetric.Training.Application.Features.TrainingGroup;

/// <summary>
/// Shared mapping helper for TrainingGroup entity to DTO conversions
/// </summary>
public static class TrainingGroupMapper
{
    /// <summary>
    /// Maps a TrainingGroup entity to TrainingGroupDto, including GroupUsers if loaded
    /// </summary>
    public static TrainingGroupDto ToDto(Domain.Entities.TrainingGroup entity)
    {
        var dto = new TrainingGroupDto
        {
            Id = entity.Id,
            GroupCode = entity.GroupCode,
            GroupName = entity.GroupName,
            GroupType = entity.GroupType,
            Description = entity.Description,
            NumberOfMembers = entity.NumberOfMembers,
            Status = entity.Status,
            Version = entity.Version,
            TrainingsAssigned = entity.TrainingsAssigned,
            AutoCreated = entity.AutoCreated,
            LinkedEntity = entity.LinkedEntity,
            LinkedEntityId = entity.LinkedEntityId,
            // Keep JSON-based fields for backward compatibility
            SelectedLocationIds = !string.IsNullOrEmpty(entity.SelectedLocationIds)
                ? JsonSerializer.Deserialize<List<string>>(entity.SelectedLocationIds)
                : null,
            MemberUserIds = !string.IsNullOrEmpty(entity.MemberUserIds)
                ? JsonSerializer.Deserialize<List<string>>(entity.MemberUserIds)
                : null,
            DepartmentIds = !string.IsNullOrEmpty(entity.DepartmentIds)
                ? JsonSerializer.Deserialize<List<string>>(entity.DepartmentIds)
                : null,
            RoleIds = !string.IsNullOrEmpty(entity.RoleIds)
                ? JsonSerializer.Deserialize<List<string>>(entity.RoleIds)
                : null,
            DisplayOrder = entity.DisplayOrder,
            IsActive = entity.IsActive,
            CompletedCount = entity.CompletedCount,
            InProgressCount = entity.InProgressCount,
            PendingCount = entity.PendingCount,
            TenantId = Guid.TryParse(entity.TenantId, out var tid) ? tid : Guid.Empty,
            PlantLocationId = Guid.TryParse(entity.PlantLocationId, out var plid) ? plid : null,
            CreatedAt = entity.CreatedAt,
            CreatedBy = entity.CreatedBy,
            UpdatedAt = entity.UpdatedAt,
            UpdatedBy = entity.UpdatedBy,
            CompletionStats = new CompletionStatsDto
            {
                Completed = entity.CompletedCount,
                InProgress = entity.InProgressCount,
                Pending = entity.PendingCount
            }
        };

        // Map GroupUsers from junction table if loaded
        if (entity.GroupUsers?.Any() == true)
        {
            dto.GroupUsers = entity.GroupUsers
                .Where(gu => !gu.IsDeleted)
                .Select(gu => new TrainingGroupUserDto
                {
                    Id = gu.Id,
                    TrainingGroupId = gu.TrainingGroupId,
                    EntityId = gu.EntityId,
                    EntityCode = gu.EntityCode,
                    EntityType = gu.EntityType,
                    UserId = gu.UserId,
                    UserName = gu.UserName,
                    Email = gu.Email,
                    LocationId = gu.LocationId,
                    LocationName = gu.LocationName,
                    DepartmentId = gu.DepartmentId,
                    DepartmentName = gu.DepartmentName,
                    RoleId = gu.RoleId,
                    RoleName = gu.RoleName
                }).ToList();

            // Also populate Members for backward compatibility
            dto.Members = entity.GroupUsers
                .Where(gu => !gu.IsDeleted)
                .Select(gu => new GroupMemberDto
                {
                    Id = gu.UserId,
                    Name = gu.UserName ?? string.Empty,
                    Email = gu.Email ?? string.Empty,
                    Department = gu.DepartmentName ?? string.Empty,
                    Role = gu.RoleName ?? string.Empty
                }).ToList();

            // Derive IDs from junction table if JSON fields are empty
            if (dto.MemberUserIds == null || dto.MemberUserIds.Count == 0)
            {
                dto.MemberUserIds = dto.GroupUsers.Select(gu => gu.UserId).Distinct().ToList();
            }
            if (dto.DepartmentIds == null || dto.DepartmentIds.Count == 0)
            {
                var deptIds = dto.GroupUsers
                    .Where(gu => !string.IsNullOrEmpty(gu.DepartmentId))
                    .Select(gu => gu.DepartmentId!)
                    .Distinct().ToList();
                dto.DepartmentIds = deptIds.Count > 0 ? deptIds : null;
            }
            if (dto.RoleIds == null || dto.RoleIds.Count == 0)
            {
                var roleIds = dto.GroupUsers
                    .Where(gu => !string.IsNullOrEmpty(gu.RoleId))
                    .Select(gu => gu.RoleId!)
                    .Distinct().ToList();
                dto.RoleIds = roleIds.Count > 0 ? roleIds : null;
            }
            if (dto.SelectedLocationIds == null || dto.SelectedLocationIds.Count == 0)
            {
                var locIds = dto.GroupUsers
                    .Where(gu => !string.IsNullOrEmpty(gu.LocationId))
                    .Select(gu => gu.LocationId!)
                    .Distinct().ToList();
                dto.SelectedLocationIds = locIds.Count > 0 ? locIds : null;
            }
        }

        // Map GroupConditions from junction table if loaded
        if (entity.GroupConditions?.Any() == true)
        {
            dto.Conditions = entity.GroupConditions
                .Where(c => !c.IsDeleted)
                .OrderBy(c => c.DisplayOrder)
                .Select(c => new GroupConditionDto
                {
                    Field = c.Field,
                    Operator = c.Operator,
                    Value = c.Value,
                    ValueId = c.ValueId,
                    Logic = c.Logic
                }).ToList();
        }

        return dto;
    }
}
