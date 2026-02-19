using QcMetric.Training.Domain.Entities;

namespace QcMetric.Training.Application.Common.Interfaces;

public interface ICurriculumRepository
{
    Task<List<Curriculum>> GetAllAsync();
    Task<Curriculum?> GetByIdAsync(Guid id);
    Task AddAsync(Curriculum curriculum);
    void Update(Curriculum curriculum);
    void Delete(Curriculum curriculum);
    Task<bool> TrainingIdsExistAsync(List<Guid> trainingIds);
    Task<string> GenerateNextCurriculumCodeAsync(CancellationToken cancellationToken = default);
    Task SaveChangesAsync();
}
