using Microsoft.EntityFrameworkCore;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Training.Shared.Common;

namespace QcMetric.Training.Infrastructure.Repositories;

public class RoomRepository : IRoomRepository
{
    private readonly ApplicationDbContext _context;

    public RoomRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Room> AddAsync(Room entity)
    {
        await _context.Rooms.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<Room> UpdateAsync(Room entity)
    {
        _context.Rooms.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Guid id, Guid tenantId, string deletedBy)
    {
        var tenantIdStr = tenantId.ToString();
        var entity = await _context.Rooms
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);

        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.DeletedBy = deletedBy;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<Room?> GetByIdAsync(Guid id, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.Rooms
            .Include(x => x.MeetingPlatform)
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<Room?> GetByRoomCodeAsync(string roomCode, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.Rooms
            .FirstOrDefaultAsync(x => x.RoomCode == roomCode && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<(IEnumerable<Room> Items, int TotalCount)> GetAllAsync(
        Guid tenantId,
        PaginationParameters pagination,
        string? searchTerm = null,
        Guid? meetingPlatformId = null,
        bool? isActive = null)
    {
        var tenantIdStr = tenantId.ToString();
        var query = _context.Rooms
            .Include(x => x.MeetingPlatform)
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x =>
                x.RoomCode.Contains(searchTerm) ||
                x.RoomName.Contains(searchTerm) ||
                (x.RoomType != null && x.RoomType.Contains(searchTerm)) ||
                (x.Building != null && x.Building.Contains(searchTerm)) ||
                (x.Location != null && x.Location.Contains(searchTerm)));
        }

        if (meetingPlatformId.HasValue)
        {
            query = query.Where(x => x.MeetingPlatformId == meetingPlatformId.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.RoomName)
            .ThenByDescending(x => x.CreatedAt)
            .Skip((pagination.PageIndex - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<IEnumerable<Room>> GetByMeetingPlatformIdAsync(Guid meetingPlatformId, Guid tenantId, bool? isActive = null)
    {
        var tenantIdStr = tenantId.ToString();
        var query = _context.Rooms
            .Where(x => x.MeetingPlatformId == meetingPlatformId && x.TenantId == tenantIdStr && !x.IsDeleted);

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        return await query.OrderBy(x => x.RoomName).ToListAsync();
    }
}
