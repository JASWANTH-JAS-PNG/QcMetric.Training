using Microsoft.EntityFrameworkCore;
using QcMetric.Platform.Security.Context;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Training.Shared.DTOs.SharedMetadata;

namespace QcMetric.Training.Infrastructure.Repositories;

public class CurriculumTrainingRepository : ICurriculumTrainingRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ITenantConnectionResolver _connectionResolver;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<CurriculumTrainingRepository> _logger;

    public CurriculumTrainingRepository(
        ApplicationDbContext context,
        ITenantConnectionResolver connectionResolver,
        ITenantContext tenantContext,
        ILogger<CurriculumTrainingRepository> logger)
    {
        _context = context;
        _connectionResolver = connectionResolver;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    public async Task<IEnumerable<CurriculumTrainingDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Set<CurriculumTraining>()
            .AsNoTracking()
            .OrderBy(ct => ct.CurriculumId)
            .ThenBy(ct => ct.SequenceNumber)
            .Select(ct => new CurriculumTrainingDto
            {
                CurriculumId = ct.CurriculumId,
                TrainingId = ct.TrainingId,
                SequenceNumber = ct.SequenceNumber,
                waitingPeriod = ct.waitingPeriod,
                TrainingType = ct.TrainingType,
                waitingPeriodTime = ct.waitingPeriodTime
            })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false) ?? new List<CurriculumTrainingDto>();
    }

    public async Task<CurriculumTrainingDto?> GetByIdAsync(Guid curriculumId, Guid trainingId, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Set<CurriculumTraining>()
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.CurriculumId == curriculumId && e.TrainingId == trainingId, cancellationToken)
            .ConfigureAwait(false);

        if (entity == null) return null;

        return new CurriculumTrainingDto
        {
            CurriculumId = entity.CurriculumId,
            TrainingId = entity.TrainingId,
            SequenceNumber = entity.SequenceNumber,
            waitingPeriod = entity.waitingPeriod,
            TrainingType = entity.TrainingType,
            waitingPeriodTime = entity.waitingPeriodTime
        };
    }

    public async Task<IEnumerable<CurriculumTrainingDto>> GetByCurriculumIdAsync(Guid curriculumId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<CurriculumTraining>()
            .AsNoTracking()
            .Where(ct => ct.CurriculumId == curriculumId)
            .OrderBy(ct => ct.SequenceNumber)
            .Select(ct => new CurriculumTrainingDto
            {
                CurriculumId = ct.CurriculumId,
                TrainingId = ct.TrainingId,
                SequenceNumber = ct.SequenceNumber,
                waitingPeriod = ct.waitingPeriod,
                TrainingType = ct.TrainingType,
                waitingPeriodTime = ct.waitingPeriodTime
            })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false) ?? new List<CurriculumTrainingDto>();
    }

    public async Task AddAsync(CurriculumTraining entity, CancellationToken cancellationToken = default)
    {
        _context.Set<CurriculumTraining>().Add(entity);
        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("CurriculumTraining created: CurriculumId {CurriculumId}, TrainingId {TrainingId}", 
            entity.CurriculumId, entity.TrainingId);
    }

    public async Task UpdateAsync(CurriculumTraining entity, CancellationToken cancellationToken = default)
    {
        _context.Set<CurriculumTraining>().Update(entity);
        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("CurriculumTraining updated: CurriculumId {CurriculumId}, TrainingId {TrainingId}", 
            entity.CurriculumId, entity.TrainingId);
    }

    public async Task DeleteAsync(Guid curriculumId, Guid trainingId, CancellationToken cancellationToken = default)
    {
        var existing = await _context.Set<CurriculumTraining>()
            .FirstOrDefaultAsync(e => e.CurriculumId == curriculumId && e.TrainingId == trainingId, cancellationToken)
            .ConfigureAwait(false);
            
        if (existing != null)
        {
            _context.Set<CurriculumTraining>().Remove(existing);
            await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogInformation("CurriculumTraining deleted: CurriculumId {CurriculumId}, TrainingId {TrainingId}", 
                curriculumId, trainingId);
        }
    }
}
