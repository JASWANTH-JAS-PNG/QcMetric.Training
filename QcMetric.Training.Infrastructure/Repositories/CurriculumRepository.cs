using Microsoft.EntityFrameworkCore;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Training.Infrastructure.Services;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Infrastructure.Repositories;

public class CurriculumRepository : ICurriculumRepository
{
    private readonly ApplicationDbContext _context;
    private readonly IUserNameEnricher _userNameEnricher;
    private const string CurriculumCodePrefix = "CURR-";

    public CurriculumRepository(ApplicationDbContext context, IUserNameEnricher userNameEnricher)
    {
        _context = context;
        _userNameEnricher = userNameEnricher;
    }

    public async Task<List<Curriculum>> GetAllAsync()
    {
        return await _context.Curriculums
            .Include(c => c.CurriculumTrainings)
                .ThenInclude(ct => ct.Training)
            .ToListAsync();
    }

    public async Task<List<CurriculumDto>> GetAllDtosAsync(CancellationToken cancellationToken = default)
    {
        var data = await _context.Curriculums
            .Include(c => c.CurriculumTrainings)
                .ThenInclude(ct => ct.Training)
            .ToListAsync(cancellationToken);

        var dtos = data.Select(c => MapToDto(c)).ToList();

        await _userNameEnricher.EnrichAsync(dtos, cfg => cfg
            .User("CreatedBy", "CreatedByName")
            .User("UpdatedBy", "UpdatedByName"));

        return dtos;
    }

    public async Task<Curriculum?> GetByIdAsync(Guid id)
    {
        return await _context.Curriculums
            .Include(c => c.CurriculumTrainings)
                .ThenInclude(ct => ct.Training)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<CurriculumDto?> GetByIdDtoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var curriculum = await _context.Curriculums
            .Include(c => c.CurriculumTrainings)
                .ThenInclude(ct => ct.Training)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (curriculum == null)
            return null;

        var dto = MapToDto(curriculum);

        await _userNameEnricher.EnrichAsync(dto, cfg => cfg
            .User("CreatedBy", "CreatedByName")
            .User("UpdatedBy", "UpdatedByName"));

        return dto;
    }

    public async Task<(Curriculum? Curriculum, List<CurriculumTraining> AllTrainings)> GetByIdWithAllTrainingsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var curriculum = await _context.Curriculums
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (curriculum == null)
            return (null, new List<CurriculumTraining>());

        // Load ALL trainings including soft-deleted ones (bypasses global query filter)
        var allTrainings = await _context.CurriculumTrainings
            .IgnoreQueryFilters()
            .Where(ct => ct.CurriculumId == id)
            .ToListAsync(cancellationToken);

        return (curriculum, allTrainings);
    }

    public async Task AddAsync(Curriculum curriculum)
        => await _context.Curriculums.AddAsync(curriculum);

    public void Update(Curriculum curriculum)
        => _context.Curriculums.Update(curriculum);

    public async Task AddCurriculumTrainingAsync(CurriculumTraining training, CancellationToken cancellationToken = default)
        => await _context.CurriculumTrainings.AddAsync(training, cancellationToken);

    public async Task SoftDeleteAsync(Guid id, string deletedBy)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return;

        entity.IsDeleted = true;
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = deletedBy;

        _context.Curriculums.Update(entity);
    }

    public async Task<bool> TrainingIdsExistAsync(List<Guid> trainingIds)
    {
        var count = await _context.TrainingCatalogues
            .CountAsync(t => trainingIds.Contains(t.Id));

        return count == trainingIds.Count;
    }

    /// <summary>
    /// Generates the next curriculum code in the format CURR-001, CURR-002, etc.
    /// This method queries existing curriculum codes and increments the highest number.
    /// </summary>
    public async Task<string> GenerateNextCurriculumCodeAsync(CancellationToken cancellationToken = default)
    {
        // Get all curriculum codes that match the pattern CURR-### (global filter excludes soft-deleted)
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

    public async Task<bool> SoftDeleteCurriculumTrainingAsync(
        Guid curriculumId,
        Guid curriculumTrainingId,
        string deletedBy,
        CancellationToken cancellationToken = default)
    {
        var entity = await _context.CurriculumTrainings
            .FirstOrDefaultAsync(ct => ct.Id == curriculumTrainingId && ct.CurriculumId == curriculumId, cancellationToken);

        if (entity == null)
            return false;

        entity.IsDeleted = true;
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = deletedBy;
        _context.CurriculumTrainings.Update(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<(List<CurriculumDto> Items, int TotalCount)> GetPaginatedAsync(
        int pageIndex,
        int pageSize,
        string? searchTerm,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Curriculums
            .Include(c => c.CurriculumTrainings)
                .ThenInclude(ct => ct.Training)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(c =>
                c.Name.ToLower().Contains(term) ||
                c.CurriculumCode.ToLower().Contains(term) ||
                c.Description.ToLower().Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(c => c.Name)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var dtos = items.Select(c => MapToDto(c)).ToList();

        await _userNameEnricher.EnrichAsync(dtos, cfg => cfg
            .User("CreatedBy", "CreatedByName")
            .User("UpdatedBy", "UpdatedByName"));

        return (dtos, totalCount);
    }

    private static CurriculumDto MapToDto(Curriculum c)
    {
        return new CurriculumDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            CurriculumCode = c.CurriculumCode,
            VersionNumber = c.versionNumber,
            Status = c.status,
            TrainingCount = c.CurriculumTrainings?.Count ?? 0,
            CreatedAt = c.CreatedAt,
            CreatedBy = c.CreatedBy,
            UpdatedAt = c.UpdatedAt,
            UpdatedBy = c.UpdatedBy,
            Trainings = c.CurriculumTrainings?
                .OrderBy(ct => ct.SequenceNumber)
                .Select(ct => new TrainingWithSequenceDto
                {
                    CurriculumTrainingId = ct.Id,
                    TrainingId = ct.TrainingId,
                    Name = ct.Training?.Title ?? string.Empty,
                    Code = ct.Training?.Code ?? string.Empty,
                    SequenceNumber = ct.SequenceNumber,
                    TrainingType = ct.TrainingType ?? string.Empty,
                    DeliveryMode = ct.Training?.DeliveryMode ?? string.Empty,
                    WaitingPeriodValue = ct.WaitingPeriodValue,
                    WaitingPeriodUnit = ct.WaitingPeriodUnit,
                    TraingingDurationValue = ct.Training?.DurationValue,
                    TrainingDurationUnit = ct.Training?.DurationUnit
                }).ToList() ?? new List<TrainingWithSequenceDto>()
        };
    }
}
