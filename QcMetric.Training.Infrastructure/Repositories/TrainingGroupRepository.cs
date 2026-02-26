using Microsoft.EntityFrameworkCore;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Training.Shared.Common;
using System.Text.Json;

namespace QcMetric.Training.Infrastructure.Repositories;

public class TrainingGroupRepository : ITrainingGroupRepository
{
    private readonly ApplicationDbContext _context;

    public TrainingGroupRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TrainingGroup> AddAsync(TrainingGroup entity)
    {
        // Auto-generate group code if not set
        if (string.IsNullOrEmpty(entity.GroupCode))
        {
            entity.GroupCode = await GenerateNextGroupCodeAsync(Guid.Parse(entity.TenantId));
        }

        await _context.TrainingGroups.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<TrainingGroup> UpdateAsync(TrainingGroup entity)
    {
        _context.TrainingGroups.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Guid id, Guid tenantId, string deletedBy)
    {
        var tenantIdStr = tenantId.ToString();
        var entity = await _context.TrainingGroups
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);

        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.DeletedBy = deletedBy;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<TrainingGroup?> GetByIdAsync(Guid id, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.TrainingGroups
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<TrainingGroup?> GetByIdWithUsersAsync(Guid id, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.TrainingGroups
            .Include(x => x.GroupUsers.Where(u => !u.IsDeleted))
            .Include(x => x.GroupConditions.Where(c => !c.IsDeleted))
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<TrainingGroup?> GetByGroupCodeAsync(string groupCode, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.TrainingGroups
            .FirstOrDefaultAsync(x => x.GroupCode == groupCode && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<string> GenerateNextGroupCodeAsync(Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        var lastGroup = await _context.TrainingGroups
            .Where(x => x.TenantId == tenantIdStr && x.GroupCode.StartsWith("GRP-"))
            .OrderByDescending(x => x.GroupCode)
            .FirstOrDefaultAsync();

        if (lastGroup == null)
        {
            return "GRP-001";
        }

        // Extract number from code (e.g., "GRP-001" -> 1)
        var lastCodeParts = lastGroup.GroupCode.Split('-');
        if (lastCodeParts.Length == 2 && int.TryParse(lastCodeParts[1], out var lastNumber))
        {
            var nextNumber = lastNumber + 1;
            return $"GRP-{nextNumber:D3}";
        }

        return "GRP-001";
    }

    public async Task<(IEnumerable<TrainingGroup> Items, int TotalCount)> GetAllAsync(
        Guid tenantId,
        PaginationParameters pagination,
        string? searchTerm = null,
        string? groupType = null,
        string? status = null,
        bool? isActive = null)
    {
        var tenantIdStr = tenantId.ToString();
        var query = _context.TrainingGroups
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted);

        query = ApplyFilters(query, searchTerm, groupType, status, isActive);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.DisplayOrder)
            .ThenByDescending(x => x.CreatedAt)
            .Skip((pagination.PageIndex - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<(IEnumerable<TrainingGroup> Items, int TotalCount)> GetAllWithUsersAsync(
        Guid tenantId,
        PaginationParameters pagination,
        string? searchTerm = null,
        string? groupType = null,
        string? status = null,
        bool? isActive = null)
    {
        var tenantIdStr = tenantId.ToString();
        var query = _context.TrainingGroups
            .Include(x => x.GroupUsers.Where(u => !u.IsDeleted))
            .Include(x => x.GroupConditions.Where(c => !c.IsDeleted))
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted);

        query = ApplyFilters(query, searchTerm, groupType, status, isActive);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.DisplayOrder)
            .ThenByDescending(x => x.CreatedAt)
            .Skip((pagination.PageIndex - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    private static IQueryable<TrainingGroup> ApplyFilters(
        IQueryable<TrainingGroup> query,
        string? searchTerm,
        string? groupType,
        string? status,
        bool? isActive)
    {
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x =>
                x.GroupCode.Contains(searchTerm) ||
                x.GroupName.Contains(searchTerm) ||
                (x.GroupType != null && x.GroupType.Contains(searchTerm)) ||
                (x.LinkedEntity != null && x.LinkedEntity.Contains(searchTerm)) ||
                (x.Description != null && x.Description.Contains(searchTerm)));
        }

        if (!string.IsNullOrWhiteSpace(groupType))
        {
            query = query.Where(x => x.GroupType == groupType);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        return query;
    }

    public async Task<int> GetTotalGroupsCountAsync(Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.TrainingGroups
            .CountAsync(x => x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<int> GetActiveGroupsCountAsync(Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.TrainingGroups
            .CountAsync(x => x.TenantId == tenantIdStr && !x.IsDeleted && x.IsActive && x.Status == "Active");
    }

    public async Task<int> GetTotalMembersCountAsync(Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.TrainingGroups
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted)
            .SumAsync(x => x.NumberOfMembers);
    }

    public async Task<int> GetTotalTrainingsAssignedAsync(Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.TrainingGroups
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted)
            .SumAsync(x => x.TrainingsAssigned);
    }

    public async Task<bool> UpdateMemberCountAsync(Guid id, int count)
    {
        var entity = await _context.TrainingGroups.FindAsync(id);
        if (entity == null) return false;

        entity.NumberOfMembers = count;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SyncGroupMembersAsync(Guid id, Guid tenantId, List<string> userIds)
    {
        var tenantIdStr = tenantId.ToString();
        var entity = await _context.TrainingGroups
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);

        if (entity == null) return false;

        entity.MemberUserIds = JsonSerializer.Serialize(userIds);
        entity.NumberOfMembers = userIds.Count;
        entity.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task ReplaceGroupUsersAsync(Guid trainingGroupId, List<TrainingGroupUser> newUsers)
    {
        // Remove existing group users for this TrainingGroup entity
        var existing = await _context.TrainingGroupUsers
            .Where(x => x.EntityId == trainingGroupId && x.EntityCode == "TrainingGroup")
            .ToListAsync();

        // Fallback: also remove by legacy TrainingGroupId if EntityId not yet populated
        if (!existing.Any())
        {
            existing = await _context.TrainingGroupUsers
                .Where(x => x.TrainingGroupId == trainingGroupId)
                .ToListAsync();
        }

        if (existing.Any())
        {
            _context.TrainingGroupUsers.RemoveRange(existing);
        }

        // Add new group users
        if (newUsers.Any())
        {
            await _context.TrainingGroupUsers.AddRangeAsync(newUsers);
        }

        await _context.SaveChangesAsync();
    }

    public async Task ReplaceGroupConditionsAsync(Guid trainingGroupId, List<TrainingGroupCondition> newConditions)
    {
        // Remove existing conditions
        var existing = await _context.TrainingGroupConditions
            .Where(x => x.TrainingGroupId == trainingGroupId)
            .ToListAsync();

        if (existing.Any())
        {
            _context.TrainingGroupConditions.RemoveRange(existing);
        }

        // Add new conditions
        if (newConditions.Any())
        {
            await _context.TrainingGroupConditions.AddRangeAsync(newConditions);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<TrainingGroup?> GetByIdWithUsersAndConditionsAsync(Guid id, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.TrainingGroups
            .Include(x => x.GroupUsers.Where(u => !u.IsDeleted))
            .Include(x => x.GroupConditions.Where(c => !c.IsDeleted))
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);
    }
}
