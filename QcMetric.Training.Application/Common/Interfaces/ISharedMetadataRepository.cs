using QcMetric.Training.Shared.DTOs.SharedMetadata;

namespace QcMetric.Training.Application.Common.Interfaces;

public interface ISharedMetadataRepository
{
    // Document Types
    Task<List<DocumentTypeDto>> GetAllDocumentTypesAsync(bool? isActive = null, CancellationToken cancellationToken = default);
    Task<DocumentTypeDto?> GetDocumentTypeByIdAsync(Guid id, CancellationToken cancellationToken = default);
    
    // Document Categories
    Task<List<DocumentCategoryDto>> GetAllDocumentCategoriesAsync(bool? isActive = null, CancellationToken cancellationToken = default);
    
    // Training Types
    Task<List<TrainingTypeDto>> GetAllTrainingTypesAsync(bool? isActive = null, CancellationToken cancellationToken = default);
    
    // Priority Levels
    Task<List<PriorityLevelDto>> GetAllPriorityLevelsAsync(bool? isActive = null, CancellationToken cancellationToken = default);
}
