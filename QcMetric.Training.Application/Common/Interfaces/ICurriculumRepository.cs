using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Common.Interfaces;

public interface ICurriculumRepository
{
    Task<List<Curriculum>> GetAllAsync();
    Task<Curriculum?> GetByIdAsync(Guid id);
    Task AddAsync(Curriculum curriculum);
    void Update(Curriculum curriculum);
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
