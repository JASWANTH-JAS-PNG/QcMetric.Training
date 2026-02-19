using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.DTOs.SharedMetadata;

namespace QcMetric.Training.Application.Common.Interfaces;

public interface ICurriculumTrainingRepository
{
    Task<IEnumerable<CurriculumTrainingDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<CurriculumTrainingDto?> GetByIdAsync(Guid curriculumId, Guid trainingId, CancellationToken cancellationToken = default);
    Task<IEnumerable<CurriculumTrainingDto>> GetByCurriculumIdAsync(Guid curriculumId, CancellationToken cancellationToken = default);
    Task AddAsync(CurriculumTraining entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(CurriculumTraining entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid curriculumId, Guid trainingId, CancellationToken cancellationToken = default);
}
