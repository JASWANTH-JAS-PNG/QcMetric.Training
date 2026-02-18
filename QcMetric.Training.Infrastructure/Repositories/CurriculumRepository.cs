using Microsoft.EntityFrameworkCore;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;

namespace QcMetric.Training.Infrastructure.Repositories;

public class CurriculumRepository : ICurriculumRepository
{
    private readonly ApplicationDbContext _context;

    public CurriculumRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Curriculum>> GetAllAsync()
    {
        return await _context.Curriculums
            .Include(c => c.CurriculumTrainings)
                .ThenInclude(ct => ct.Training)
            .ToListAsync();
    }

    public async Task<Curriculum?> GetByIdAsync(Guid id)
    {
        return await _context.Curriculums
            .Include(c => c.CurriculumTrainings)
                .ThenInclude(ct => ct.Training)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task AddAsync(Curriculum curriculum)
        => await _context.Curriculums.AddAsync(curriculum);

    public void Update(Curriculum curriculum)
        => _context.Curriculums.Update(curriculum);

    public void Delete(Curriculum curriculum)
        => _context.Curriculums.Remove(curriculum);

    public async Task<bool> TrainingIdsExistAsync(List<Guid> trainingIds)
    {
        var count = await _context.Trainings
            .CountAsync(t => trainingIds.Contains(t.Id));

        return count == trainingIds.Count;
    }

    public async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();
}
