using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.Common;

namespace QcMetric.Training.Application.Common.Interfaces;

public interface ITrainingGroupRepository
{
    Task<TrainingGroup> AddAsync(TrainingGroup entity);
    Task<TrainingGroup> UpdateAsync(TrainingGroup entity);
    Task DeleteAsync(Guid id, Guid tenantId, string deletedBy);
    Task<TrainingGroup?> GetByIdAsync(Guid id, Guid tenantId);
    Task<TrainingGroup?> GetByIdWithUsersAsync(Guid id, Guid tenantId);
    Task<TrainingGroup?> GetByGroupCodeAsync(string groupCode, Guid tenantId);
    Task<string> GenerateNextGroupCodeAsync(Guid tenantId);
    Task<(IEnumerable<TrainingGroup> Items, int TotalCount)> GetAllAsync(
        Guid tenantId, 
        PaginationParameters pagination, 
        string? searchTerm = null, 
        string? groupType = null,
        string? status = null,
        bool? isActive = null);
    Task<(IEnumerable<TrainingGroup> Items, int TotalCount)> GetAllWithUsersAsync(
        Guid tenantId, 
        PaginationParameters pagination, 
        string? searchTerm = null, 
        string? groupType = null,
        string? status = null,
        bool? isActive = null);
    Task<int> GetTotalGroupsCountAsync(Guid tenantId);
    Task<int> GetActiveGroupsCountAsync(Guid tenantId);
    Task<int> GetTotalMembersCountAsync(Guid tenantId);
    Task<int> GetTotalTrainingsAssignedAsync(Guid tenantId);
    Task<bool> UpdateMemberCountAsync(Guid id, int count);
    Task<bool> SyncGroupMembersAsync(Guid id, Guid tenantId, List<string> userIds);
    Task ReplaceGroupUsersAsync(Guid trainingGroupId, List<TrainingGroupUser> newUsers);
    Task ReplaceGroupConditionsAsync(Guid trainingGroupId, List<TrainingGroupCondition> newConditions);
    Task<TrainingGroup?> GetByIdWithUsersAndConditionsAsync(Guid id, Guid tenantId);
}
