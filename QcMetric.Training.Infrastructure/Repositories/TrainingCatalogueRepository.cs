using Microsoft.EntityFrameworkCore;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Domain.Enums;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Infrastructure.Repositories;

public class TrainingCatalogueRepository : ITrainingCatalogueRepository
{
    private readonly ApplicationDbContext _context;

    public TrainingCatalogueRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TrainingCatalogue> AddAsync(TrainingCatalogue entity)
    {
        if (string.IsNullOrEmpty(entity.Code))
        {
            entity.Code = await GenerateNextCodeAsync(Guid.Parse(entity.TenantId));
        }

        // Add prerequisites
        if (entity.Prerequisites != null && entity.Prerequisites.Any())
        {
            foreach (var prereq in entity.Prerequisites)
            {
                await _context.TrainingCataloguePrerequisites.AddAsync(prereq);
            }
        }

        // Add materials
        if (entity.Materials != null && entity.Materials.Any())
        {
            foreach (var material in entity.Materials)
            {
                await _context.TrainingCatalogueMaterials.AddAsync(material);
            }
        }

        await _context.TrainingCatalogues.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<TrainingCatalogue> UpdateAsync(TrainingCatalogue entity)
    {
        _context.TrainingCatalogues.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Guid id, Guid tenantId, string deletedBy)
    {
        var tenantIdStr = tenantId.ToString();
        var entity = await _context.TrainingCatalogues
            .Include(t => t.Prerequisites)
            .Include(t => t.Materials)
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);

        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.DeletedBy = deletedBy;

            // Soft-delete children
            foreach (var prereq in entity.Prerequisites)
            {
                prereq.IsDeleted = true;
                prereq.DeletedAt = DateTime.UtcNow;
                prereq.DeletedBy = deletedBy;
            }
            foreach (var material in entity.Materials)
            {
                material.IsDeleted = true;
                material.DeletedAt = DateTime.UtcNow;
                material.DeletedBy = deletedBy;
            }

            await _context.SaveChangesAsync();
        }
    }

    public async Task<TrainingCatalogue?> GetByIdAsync(Guid id, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.TrainingCatalogues
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<TrainingCatalogue?> GetByIdWithDetailsAsync(Guid id, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.TrainingCatalogues
            .Include(x => x.Prerequisites.Where(p => !p.IsDeleted).OrderBy(p => p.DisplayOrder))
            .Include(x => x.Materials.Where(m => !m.IsDeleted).OrderBy(m => m.DisplayOrder))
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<TrainingCatalogue?> GetByCodeAsync(string code, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.TrainingCatalogues
            .FirstOrDefaultAsync(x => x.Code == code && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<TrainingCatalogue?> GetByTitleAsync(string title, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.TrainingCatalogues
            .FirstOrDefaultAsync(x => x.Title.ToLower() == title.ToLower() && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<string> GenerateNextCodeAsync(Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        var lastTraining = await _context.TrainingCatalogues
            .Where(x => x.TenantId == tenantIdStr && x.Code.StartsWith("TRN-"))
            .OrderByDescending(x => x.Code)
            .FirstOrDefaultAsync();

        if (lastTraining == null) return "TRN-001";

        var parts = lastTraining.Code.Split('-');
        if (parts.Length == 2 && int.TryParse(parts[1], out var lastNumber))
        {
            return $"TRN-{lastNumber + 1:D3}";
        }

        return "TRN-001";
    }

    public async Task<(IEnumerable<TrainingCatalogue> Items, int TotalCount)> GetAllAsync(
        Guid tenantId,
        PaginationParameters pagination,
        string? searchTerm = null,
        string? status = null,
        string? category = null,
        string? trainingType = null,
        string? deliveryMode = null,
        bool? isActive = null)
    {
        var tenantIdStr = tenantId.ToString();
        var query = _context.TrainingCatalogues
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted);

        query = ApplyFilters(query, searchTerm, status, category, trainingType, deliveryMode, isActive);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.DisplayOrder)
            .ThenByDescending(x => x.CreatedAt)
            .Skip((pagination.PageIndex - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<TrainingCatalogueStatsDto> GetStatsAsync(Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        var trainings = await _context.TrainingCatalogues
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted)
            .ToListAsync();

        return new TrainingCatalogueStatsDto
        {
            Total = trainings.Count,
            Draft = trainings.Count(x => x.Status == TrainingCatalogueStatus.Draft || x.Status == TrainingCatalogueStatus.TrainingCreated),
            Active = trainings.Count(x => x.Status == TrainingCatalogueStatus.Active),
            UnderTraining = trainings.Count(x => x.Status == TrainingCatalogueStatus.UnderTraining),
            PendingReview = trainings.Count(x => x.Status == TrainingCatalogueStatus.PendingHod || x.Status == TrainingCatalogueStatus.PendingQA),
            Completed = trainings.Count(x => x.Status == TrainingCatalogueStatus.Completed),
            Inactive = trainings.Count(x => x.Status == TrainingCatalogueStatus.Inactive),
            TotalEnrolled = trainings.Sum(x => x.EnrolledCount),
            TotalCompleted = trainings.Sum(x => x.CompletedCount)
        };
    }

    public async Task ReplacePrerequisitesAsync(Guid trainingCatalogueId, List<TrainingCataloguePrerequisite> newPrerequisites)
    {
        var existing = await _context.TrainingCataloguePrerequisites
            .Where(p => p.TrainingCatalogueId == trainingCatalogueId && !p.IsDeleted)
            .ToListAsync();

        foreach (var p in existing)
        {
            p.IsDeleted = true;
            p.DeletedAt = DateTime.UtcNow;
        }

        foreach (var prereq in newPrerequisites)
        {
            prereq.TrainingCatalogueId = trainingCatalogueId;
            await _context.TrainingCataloguePrerequisites.AddAsync(prereq);
        }

        await _context.SaveChangesAsync();
    }

    public async Task ReplaceMaterialsAsync(Guid trainingCatalogueId, List<TrainingCatalogueMaterial> newMaterials)
    {
        var existing = await _context.TrainingCatalogueMaterials
            .Where(m => m.TrainingCatalogueId == trainingCatalogueId && !m.IsDeleted)
            .ToListAsync();

        foreach (var m in existing)
        {
            m.IsDeleted = true;
            m.DeletedAt = DateTime.UtcNow;
        }

        foreach (var material in newMaterials)
        {
            material.TrainingCatalogueId = trainingCatalogueId;
            await _context.TrainingCatalogueMaterials.AddAsync(material);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateStatusAsync(Guid id, Guid tenantId, string status, string updatedBy,
        string? signatureStorageUrl = null, string? remarks = null)
    {
        var tenantIdStr = tenantId.ToString();
        var entity = await _context.TrainingCatalogues
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);

        if (entity == null) return false;

        if (Enum.TryParse<TrainingCatalogueStatus>(status, true, out var parsedStatus))
        {
            entity.Status = parsedStatus;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = updatedBy;

            // Archive-specific metadata
            if (parsedStatus == TrainingCatalogueStatus.Archived)
            {
                entity.IsActive = false;
                entity.ArchiveSignatureUrl = signatureStorageUrl;
                entity.ArchiveRemarks = remarks;
                entity.ArchivedBy = updatedBy;
                entity.ArchivedAt = DateTime.UtcNow;
            }
            else if (parsedStatus == TrainingCatalogueStatus.Inactive)
            {
                entity.IsActive = false;
            }
            else if (parsedStatus == TrainingCatalogueStatus.Active)
            {
                entity.IsActive = true;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        return false;
    }

    public async Task<bool> UpdateCountsAsync(Guid id, int? enrolledCount = null, int? completedCount = null, int? materialsCount = null)
    {
        var entity = await _context.TrainingCatalogues.FindAsync(id);
        if (entity == null) return false;

        if (enrolledCount.HasValue) entity.EnrolledCount = enrolledCount.Value;
        if (completedCount.HasValue) entity.CompletedCount = completedCount.Value;
        if (materialsCount.HasValue) entity.MaterialsCount = materialsCount.Value;
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    private static IQueryable<TrainingCatalogue> ApplyFilters(
        IQueryable<TrainingCatalogue> query,
        string? searchTerm,
        string? status,
        string? category,
        string? trainingType,
        string? deliveryMode,
        bool? isActive)
    {
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x =>
                x.Code.Contains(searchTerm) ||
                x.Title.Contains(searchTerm) ||
                (x.Description != null && x.Description.Contains(searchTerm)) ||
                (x.CategoryName != null && x.CategoryName.Contains(searchTerm)) ||
                (x.Tags != null && x.Tags.Contains(searchTerm)));
        }

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<TrainingCatalogueStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(x => x.Status == parsedStatus);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(x => x.CategoryName == category);
        }

        if (!string.IsNullOrWhiteSpace(trainingType))
        {
            query = query.Where(x => x.TrainingType == trainingType);
        }

        if (!string.IsNullOrWhiteSpace(deliveryMode))
        {
            query = query.Where(x => x.DeliveryMode == deliveryMode);
        }

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        return query;
    }

    public async Task ReplaceEntityUsersAsync(Guid entityId, string entityCode, string entityType, List<TrainingGroupUser> newUsers)
    {
        // Remove existing users for this entity + entityType
        var existing = await _context.TrainingGroupUsers
            .Where(x => x.EntityId == entityId && x.EntityCode == entityCode && x.EntityType == entityType)
            .ToListAsync();

        if (existing.Any())
        {
            _context.TrainingGroupUsers.RemoveRange(existing);
        }

        // Add new users
        if (newUsers.Any())
        {
            await _context.TrainingGroupUsers.AddRangeAsync(newUsers);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<List<TrainingGroupUser>> GetEntityUsersAsync(Guid entityId, string entityCode, string? entityType = null)
    {
        var query = _context.TrainingGroupUsers
            .Where(x => x.EntityId == entityId && x.EntityCode == entityCode);

        if (!string.IsNullOrEmpty(entityType))
        {
            query = query.Where(x => x.EntityType == entityType);
        }

        return await query.ToListAsync();
    }

    public async Task<List<TrainingGroupUser>> GetEntityUsersForMultipleEntitiesAsync(IEnumerable<Guid> entityIds, string entityCode, string? entityType = null)
    {
        var idList = entityIds.ToList();
        if (!idList.Any()) return new List<TrainingGroupUser>();

        var query = _context.TrainingGroupUsers
            .Where(x => idList.Contains(x.EntityId) && x.EntityCode == entityCode);

        if (!string.IsNullOrEmpty(entityType))
        {
            query = query.Where(x => x.EntityType == entityType);
        }

        return await query.ToListAsync();
    }
}
