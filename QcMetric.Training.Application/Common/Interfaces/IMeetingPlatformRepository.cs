using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.Common;

namespace QcMetric.Training.Application.Common.Interfaces;

public interface IMeetingPlatformRepository
{
    Task<MeetingPlatform> AddAsync(MeetingPlatform entity);
    Task<MeetingPlatform> UpdateAsync(MeetingPlatform entity);
    Task DeleteAsync(Guid id, Guid tenantId, string deletedBy);
    Task<MeetingPlatform?> GetByIdAsync(Guid id, Guid tenantId);
    Task<MeetingPlatform?> GetByPlatformCodeAsync(string platformCode, Guid tenantId);
    Task<(IEnumerable<MeetingPlatform> Items, int TotalCount)> GetAllAsync(
        Guid tenantId, 
        PaginationParameters pagination, 
        string? searchTerm = null, 
        string? platformType = null,
        bool? isActive = null);
    Task<(IEnumerable<MeetingPlatform> Items, int TotalCount)> GetAllWithRoomsAsync(
        Guid tenantId, 
        PaginationParameters pagination,
        string? searchTerm = null,
        bool? isActive = null);
}
