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
}
