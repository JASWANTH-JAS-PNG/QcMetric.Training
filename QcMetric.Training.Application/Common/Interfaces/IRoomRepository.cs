using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.Common;

namespace QcMetric.Training.Application.Common.Interfaces;

public interface IRoomRepository
{
    Task<Room> AddAsync(Room entity);
    Task<Room> UpdateAsync(Room entity);
    Task DeleteAsync(Guid id, Guid tenantId, string deletedBy);
    Task<Room?> GetByIdAsync(Guid id, Guid tenantId);
    Task<Room?> GetByRoomCodeAsync(string roomCode, Guid tenantId);
    Task<(IEnumerable<Room> Items, int TotalCount)> GetAllAsync(
        Guid tenantId, 
        PaginationParameters pagination, 
        string? searchTerm = null, 
        Guid? meetingPlatformId = null,
        bool? isActive = null);
    Task<IEnumerable<Room>> GetByMeetingPlatformIdAsync(Guid meetingPlatformId, Guid tenantId, bool? isActive = null);
}
