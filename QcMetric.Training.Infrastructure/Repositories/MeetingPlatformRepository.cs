using Microsoft.EntityFrameworkCore;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Training.Shared.Common;

namespace QcMetric.Training.Infrastructure.Repositories;

public class MeetingPlatformRepository : IMeetingPlatformRepository
{
    private readonly ApplicationDbContext _context;

    public MeetingPlatformRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MeetingPlatform> AddAsync(MeetingPlatform entity)
    {
        await _context.MeetingPlatforms.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<MeetingPlatform> UpdateAsync(MeetingPlatform entity)
    {
        _context.MeetingPlatforms.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Guid id, Guid tenantId, string deletedBy)
    {
        var tenantIdStr = tenantId.ToString();
        var entity = await _context.MeetingPlatforms
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);

        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.DeletedBy = deletedBy;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<MeetingPlatform?> GetByIdAsync(Guid id, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.MeetingPlatforms
            .Include(x => x.Rooms.Where(r => !r.IsDeleted))
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<MeetingPlatform?> GetByPlatformCodeAsync(string platformCode, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.MeetingPlatforms
            .FirstOrDefaultAsync(x => x.PlatformCode == platformCode && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<(IEnumerable<MeetingPlatform> Items, int TotalCount)> GetAllAsync(
        Guid tenantId,
        PaginationParameters pagination,
        string? searchTerm = null,
        string? platformType = null,
        bool? isActive = null)
    {
        var tenantIdStr = tenantId.ToString();
        var query = _context.MeetingPlatforms
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x =>
                x.PlatformCode.Contains(searchTerm) ||
                x.Name.Contains(searchTerm) ||
                (x.PlatformType != null && x.PlatformType.Contains(searchTerm)) ||
                (x.Description != null && x.Description.Contains(searchTerm)));
        }

        if (!string.IsNullOrWhiteSpace(platformType))
        {
            query = query.Where(x => x.PlatformType == platformType);
        }

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.DisplayOrder)
            .ThenByDescending(x => x.CreatedAt)
            .Skip((pagination.PageIndex - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<(IEnumerable<MeetingPlatform> Items, int TotalCount)> GetAllWithRoomsAsync(
        Guid tenantId,
        PaginationParameters pagination,
        string? searchTerm = null,
        bool? isActive = null)
    {
        var tenantIdStr = tenantId.ToString();
        var query = _context.MeetingPlatforms
            .Include(x => x.Rooms.Where(r => !r.IsDeleted))
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x =>
                x.PlatformCode.Contains(searchTerm) ||
                x.Name.Contains(searchTerm) ||
                (x.PlatformType != null && x.PlatformType.Contains(searchTerm)) ||
                (x.Description != null && x.Description.Contains(searchTerm)));
        }

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.DisplayOrder)
            .ThenByDescending(x => x.CreatedAt)
            .Skip((pagination.PageIndex - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}
