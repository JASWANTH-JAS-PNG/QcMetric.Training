using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Common.Interfaces;

public interface ITrainingCatalogueRepository
{
    Task<TrainingCatalogue> AddAsync(TrainingCatalogue entity);
    Task<TrainingCatalogue> UpdateAsync(TrainingCatalogue entity);
    Task DeleteAsync(Guid id, Guid tenantId, string deletedBy);
    Task<TrainingCatalogue?> GetByIdAsync(Guid id, Guid tenantId);
    Task<TrainingCatalogue?> GetByIdWithDetailsAsync(Guid id, Guid tenantId);
    Task<TrainingCatalogue?> GetByCodeAsync(string code, Guid tenantId);
    Task<TrainingCatalogue?> GetByTitleAsync(string title, Guid tenantId);
    Task<string> GenerateNextCodeAsync(Guid tenantId);
    Task<(IEnumerable<TrainingCatalogue> Items, int TotalCount)> GetAllAsync(
        Guid tenantId,
        PaginationParameters pagination,
        string? searchTerm = null,
        string? status = null,
        string? category = null,
        string? trainingType = null,
        string? deliveryMode = null,
        bool? isActive = null);
    Task<TrainingCatalogueStatsDto> GetStatsAsync(Guid tenantId);
    Task ReplacePrerequisitesAsync(Guid trainingCatalogueId, List<TrainingCataloguePrerequisite> newPrerequisites);
    Task ReplaceMaterialsAsync(Guid trainingCatalogueId, List<TrainingCatalogueMaterial> newMaterials);
    Task<bool> UpdateStatusAsync(Guid id, Guid tenantId, string status, string updatedBy,
        string? signatureStorageUrl = null, string? remarks = null);
    Task<bool> UpdateCountsAsync(Guid id, int? enrolledCount = null, int? completedCount = null, int? materialsCount = null);

    /// <summary>
    /// Replace all TrainingGroupUser records for a given entity (e.g., TrainingCatalogue) + entity type
    /// </summary>
    Task ReplaceEntityUsersAsync(Guid entityId, string entityCode, string entityType, List<TrainingGroupUser> newUsers);

    /// <summary>
    /// Get all TrainingGroupUser records for a given entity + entity type
    /// </summary>
    Task<List<TrainingGroupUser>> GetEntityUsersAsync(Guid entityId, string entityCode, string? entityType = null);

    /// <summary>
    /// Get all TrainingGroupUser records for multiple entities in a single query (batch)
    /// Filters by entityIds + entityCode + optional entityType
    /// </summary>
    Task<List<TrainingGroupUser>> GetEntityUsersForMultipleEntitiesAsync(IEnumerable<Guid> entityIds, string entityCode, string? entityType = null);
}
