using Microsoft.EntityFrameworkCore;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;

namespace QcMetric.Training.Infrastructure.Repositories;

public class CurriculumRepository : ICurriculumRepository
{
    private readonly ApplicationDbContext _context;
    private const string CurriculumCodePrefix = "CURR-";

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

    /// <summary>
    /// Generates the next curriculum code in the format CURR-001, CURR-002, etc.
    /// This method queries existing curriculum codes and increments the highest number.
    /// </summary>
    public async Task<string> GenerateNextCurriculumCodeAsync(CancellationToken cancellationToken = default)
    {
        // Get all curriculum codes that match the pattern CURR-###
        var existingCodes = await _context.Curriculums
            .Where(c => c.CurriculumCode.StartsWith(CurriculumCodePrefix))
            .Select(c => c.CurriculumCode)
            .ToListAsync(cancellationToken);

        // Extract numeric parts and find the maximum
        int maxNumber = 0;
        foreach (var code in existingCodes)
        {
            // Remove prefix and try to parse the number
            var numberPart = code.Replace(CurriculumCodePrefix, "");
            if (int.TryParse(numberPart, out int number))
            {
                if (number > maxNumber)
                    maxNumber = number;
            }
        }

        // Increment and format with leading zeros (3 digits)
        var nextNumber = maxNumber + 1;
        return $"{CurriculumCodePrefix}{nextNumber:D3}";
    }

    public async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();
}
