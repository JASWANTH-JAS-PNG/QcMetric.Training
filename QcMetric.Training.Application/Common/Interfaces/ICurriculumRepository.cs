using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Common.Interfaces;

public interface ICurriculumRepository
{
    Task<List<Curriculum>> GetAllAsync();
    Task<List<CurriculumDto>> GetAllDtosAsync(CancellationToken cancellationToken = default);
    Task<Curriculum?> GetByIdAsync(Guid id);
    Task<CurriculumDto?> GetByIdDtoAsync(Guid id, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get curriculum with ALL trainings including soft-deleted ones (uses IgnoreQueryFilters).
    /// Used by Update handler to detect and reactivate previously soft-deleted training entries.
    /// </summary>
    Task<(Curriculum? Curriculum, List<CurriculumTraining> AllTrainings)> GetByIdWithAllTrainingsAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Curriculum curriculum);
    void Update(Curriculum curriculum);
    /// <summary>
    /// Add a new CurriculumTraining record directly (outside the navigation collection).
    /// Avoids EF change tracking conflicts during update operations.
    /// </summary>
    Task AddCurriculumTrainingAsync(CurriculumTraining training, CancellationToken cancellationToken = default);
    Task SoftDeleteAsync(Guid id, string deletedBy);
    Task<bool> TrainingIdsExistAsync(List<Guid> trainingIds);
    Task<string> GenerateNextCurriculumCodeAsync(CancellationToken cancellationToken = default);
    Task SaveChangesAsync();
    Task<bool> SoftDeleteCurriculumTrainingAsync(Guid curriculumId, Guid curriculumTrainingId, string deletedBy, CancellationToken cancellationToken = default);
    Task<(List<CurriculumDto> Items, int TotalCount)> GetPaginatedAsync(
        int pageIndex,
        int pageSize,
        string? searchTerm,
        CancellationToken cancellationToken = default);
}
