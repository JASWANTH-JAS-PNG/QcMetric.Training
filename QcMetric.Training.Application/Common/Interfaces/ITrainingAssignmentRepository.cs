using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Common.Interfaces;

public interface ITrainingAssignmentRepository
{
    // ===== CRUD =====
    Task<TrainingAssignment> AddAsync(TrainingAssignment entity);
    Task AddRangeAsync(IEnumerable<TrainingAssignment> entities);
    Task<TrainingAssignment> UpdateAsync(TrainingAssignment entity);
    Task DeleteAsync(Guid id, Guid tenantId, string deletedBy);
    Task<TrainingAssignment?> GetByIdAsync(Guid id, Guid tenantId);

    // ===== Queries =====
    Task<(IEnumerable<TrainingAssignment> Items, int TotalCount)> GetAllAsync(
        Guid tenantId,
        PaginationParameters pagination,
        string? searchTerm = null,
        string? assignmentLevel = null,
        string? trainingType = null,
        string? priority = null,
        bool? isActive = null,
        Guid? typeId = null);

    Task<TrainingAssignmentStatsDto> GetStatsAsync(Guid tenantId);

    Task<List<TrainingAssignmentSummaryDto>> GetSummariesAsync(
        Guid tenantId,
        string? searchTerm = null,
        string? trainingType = null,
        string? assignmentLevel = null);

    // ===== Version History =====
    Task<TrainingAssignmentVersion> AddVersionAsync(TrainingAssignmentVersion version);
    Task AddChangeLogsAsync(IEnumerable<TrainingAssignmentChangeLog> changeLogs);

    // ===== User Training Records =====
    Task<UserTrainingRecord> AddUserTrainingRecordAsync(UserTrainingRecord record);
    Task AddUserTrainingRecordsRangeAsync(IEnumerable<UserTrainingRecord> records);
    Task<UserTrainingRecord?> GetActiveUserTrainingRecordAsync(string userId, Guid trainingCourseId, Guid tenantId);

    // ===== Assignment Maps =====
    Task AddAssignmentMapAsync(UserTrainingRecordAssignmentMap map);
    Task AddAssignmentMapsRangeAsync(IEnumerable<UserTrainingRecordAssignmentMap> maps);

    // ===== Curriculum Progress =====
    Task<UserCurriculumProgress> AddCurriculumProgressAsync(UserCurriculumProgress progress);

    // ===== Duplicate Check =====
    Task<bool> HasActiveAssignmentAsync(Guid typeId, string trainingType, string assignmentLevel, Guid tenantId, string? assignedToUserId = null, Guid? assignedToGroupId = null);

    // ===== Status Management =====
    Task<bool> ToggleActiveAsync(Guid id, Guid tenantId, bool isActive, string updatedBy, string? reason = null);

    // ===== Enrichment =====
    Task EnrichWithTrainingInfoAsync(IList<TrainingAssignmentDto> dtos);
}
