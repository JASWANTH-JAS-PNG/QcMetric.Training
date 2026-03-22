using Microsoft.EntityFrameworkCore;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Training.Infrastructure.Services;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Infrastructure.Repositories;

public class TrainingAssignmentRepository : ITrainingAssignmentRepository
{
    private readonly ApplicationDbContext _context;
    private readonly IUserNameEnricher _userNameEnricher;

    public TrainingAssignmentRepository(ApplicationDbContext context, IUserNameEnricher userNameEnricher)
    {
        _context = context;
        _userNameEnricher = userNameEnricher;
    }

    // ===== CRUD =====

    public async Task<TrainingAssignment> AddAsync(TrainingAssignment entity)
    {
        await _context.TrainingAssignments.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task AddRangeAsync(IEnumerable<TrainingAssignment> entities)
    {
        await _context.TrainingAssignments.AddRangeAsync(entities);
        await _context.SaveChangesAsync();
    }

    public async Task<TrainingAssignment> UpdateAsync(TrainingAssignment entity)
    {
        _context.TrainingAssignments.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Guid id, Guid tenantId, string deletedBy)
    {
        var tenantIdStr = tenantId.ToString();
        var entity = await _context.TrainingAssignments
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);

        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.DeletedBy = deletedBy;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<TrainingAssignment?> GetByIdAsync(Guid id, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.TrainingAssignments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    // ===== Queries =====

    public async Task<(IEnumerable<TrainingAssignment> Items, int TotalCount)> GetAllAsync(
        Guid tenantId,
        PaginationParameters pagination,
        string? searchTerm = null,
        string? assignmentLevel = null,
        string? trainingType = null,
        string? priority = null,
        bool? isActive = null,
        Guid? typeId = null)
    {
        var tenantIdStr = tenantId.ToString();
        var query = _context.TrainingAssignments
            .AsNoTracking()
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted);

        // Search by remarks
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            query = query.Where(x =>
                (x.Remarks != null && x.Remarks.ToLower().Contains(term)) ||
                (x.AssignedToUserId != null && x.AssignedToUserId.ToLower().Contains(term)) ||
                (x.AssignedToDepartmentId != null && x.AssignedToDepartmentId.ToLower().Contains(term)));
        }

        // Filters
        if (!string.IsNullOrWhiteSpace(assignmentLevel))
            query = query.Where(x => x.AssignmentLevel == assignmentLevel);

        if (!string.IsNullOrWhiteSpace(trainingType))
            query = query.Where(x => x.TrainingType == trainingType);

        if (!string.IsNullOrWhiteSpace(priority))
            query = query.Where(x => x.Priority == priority);

        if (isActive.HasValue)
            query = query.Where(x => x.IsActive == isActive.Value);

        if (typeId.HasValue)
            query = query.Where(x => x.TypeId == typeId.Value);

        var totalCount = await query.CountAsync();

        // Sort
        query = (pagination.SortBy?.ToLower()) switch
        {
            "assignmentlevel" => pagination.SortDirection == "desc"
                ? query.OrderByDescending(x => x.AssignmentLevel)
                : query.OrderBy(x => x.AssignmentLevel),
            "trainingtype" => pagination.SortDirection == "desc"
                ? query.OrderByDescending(x => x.TrainingType)
                : query.OrderBy(x => x.TrainingType),
            "priority" => pagination.SortDirection == "desc"
                ? query.OrderByDescending(x => x.Priority)
                : query.OrderBy(x => x.Priority),
            "duedate" => pagination.SortDirection == "desc"
                ? query.OrderByDescending(x => x.DueDate)
                : query.OrderBy(x => x.DueDate),
            "assigneddate" => pagination.SortDirection == "desc"
                ? query.OrderByDescending(x => x.AssignedDate)
                : query.OrderBy(x => x.AssignedDate),
            _ => query.OrderByDescending(x => x.CreatedAt)
        };

        var items = await query
            .Skip((pagination.PageIndex - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<TrainingAssignmentStatsDto> GetStatsAsync(Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        var stats = await _context.TrainingAssignments
            .AsNoTracking()
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted)
            .GroupBy(x => 1)
            .Select(g => new TrainingAssignmentStatsDto
            {
                TotalAssignments = g.Count(),
                ActiveAssignments = g.Count(x => x.IsActive),
                InactiveAssignments = g.Count(x => !x.IsActive),
                CompletedAssignments = g.Count(x => !x.IsActive && x.DueDate != null && x.DueDate >= x.AssignedDate),
                OverdueAssignments = g.Count(x => x.IsActive && x.DueDate != null && x.DueDate < DateTime.UtcNow),

                // By assignment level
                IndividualAssignments = g.Count(x => x.AssignmentLevel == "Individual"),
                GroupAssignments = g.Count(x => x.AssignmentLevel == "Group"),
                DepartmentAssignments = g.Count(x => x.AssignmentLevel == "Department"),
                RoleAssignments = g.Count(x => x.AssignmentLevel == "Role"),
                PlantAssignments = g.Count(x => x.AssignmentLevel == "Plant"),
                OrganizationAssignments = g.Count(x => x.AssignmentLevel == "Organization"),

                // By training type
                CourseAssignments = g.Count(x => x.TrainingType == "Course" || x.TrainingType == "Training"),
                CurriculumAssignments = g.Count(x => x.TrainingType == "Curriculum"),
                ExamAssignments = g.Count(x => x.TrainingType == "Exam"),

                // By priority
                LowPriority = g.Count(x => x.Priority == "Low"),
                NormalPriority = g.Count(x => x.Priority == "Normal"),
                HighPriority = g.Count(x => x.Priority == "High"),
                CriticalPriority = g.Count(x => x.Priority == "Critical")
            })
            .FirstOrDefaultAsync();

        return stats ?? new TrainingAssignmentStatsDto();
    }

    public async Task<List<TrainingAssignmentSummaryDto>> GetSummariesAsync(
        Guid tenantId,
        string? searchTerm = null,
        string? trainingType = null,
        string? assignmentLevel = null)
    {
        var tenantIdStr = tenantId.ToString();
        var query = _context.TrainingAssignments
            .AsNoTracking()
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(trainingType))
            query = query.Where(x => x.TrainingType == trainingType);

        if (!string.IsNullOrWhiteSpace(assignmentLevel))
            query = query.Where(x => x.AssignmentLevel == assignmentLevel);

        // Group by training (TypeId + TrainingType)
        var grouped = await query
            .GroupBy(x => new
            {
                x.TypeId,
                x.TrainingType
            })
            .Select(g => new TrainingAssignmentSummaryDto
            {
                TypeId = g.Key.TypeId,
                TrainingType = g.Key.TrainingType,
                TotalAssignments = g.Count(),
                TotalResolvedUsers = g.Count(x => x.AssignedToUserId != null),
                Assigned = g.Count(x => x.IsActive),
                InProgress = 0,
                Completed = 0,
                Overdue = g.Count(x => x.DueDate != null && x.DueDate < DateTime.UtcNow && x.IsActive),
                Expired = g.Count(x => !x.IsActive),
                EarliestAssignedDate = g.Min(x => x.AssignedDate),
                LatestDueDate = g.Max(x => x.DueDate)
            })
            .OrderByDescending(g => g.EarliestAssignedDate)
            .ToListAsync();

        // Enrich with training title/code based on TrainingType
        var courseIds = grouped
            .Where(g => g.TypeId.HasValue && (g.TrainingType == "Training" || g.TrainingType == "Course"))
            .Select(g => g.TypeId!.Value)
            .Distinct()
            .ToList();

        var curriculumIds = grouped
            .Where(g => g.TypeId.HasValue && g.TrainingType == "Curriculum")
            .Select(g => g.TypeId!.Value)
            .Distinct()
            .ToList();

        var examIds = grouped
            .Where(g => g.TypeId.HasValue && g.TrainingType == "Exam")
            .Select(g => g.TypeId!.Value)
            .Distinct()
            .ToList();

        if (courseIds.Count > 0)
        {
            var courseLookup = await _context.TrainingCatalogues
                .AsNoTracking()
                .Where(c => courseIds.Contains(c.Id))
                .Select(c => new { c.Id, c.Title, c.Code })
                .ToDictionaryAsync(c => c.Id);

            foreach (var g in grouped.Where(g => g.TypeId.HasValue && (g.TrainingType == "Training" || g.TrainingType == "Course") && courseLookup.ContainsKey(g.TypeId!.Value)))
            {
                var course = courseLookup[g.TypeId!.Value];
                g.TrainingTitle = course.Title;
                g.TrainingCode = course.Code;
            }
        }

        if (curriculumIds.Count > 0)
        {
            var currLookup = await _context.Curriculums
                .AsNoTracking()
                .Where(c => curriculumIds.Contains(c.Id))
                .Select(c => new { c.Id, c.Name, c.CurriculumCode })
                .ToDictionaryAsync(c => c.Id);

            foreach (var g in grouped.Where(g => g.TypeId.HasValue && g.TrainingType == "Curriculum" && currLookup.ContainsKey(g.TypeId!.Value)))
            {
                var curr = currLookup[g.TypeId!.Value];
                g.TrainingTitle = curr.Name;
                g.TrainingCode = curr.CurriculumCode;
            }
        }

        if (examIds.Count > 0)
        {
            var examLookup = await _context.Exams
                .AsNoTracking()
                .Where(e => examIds.Contains(e.Id))
                .Select(e => new { e.Id, e.Name, e.ExamCode })
                .ToDictionaryAsync(e => e.Id);

            foreach (var g in grouped.Where(g => g.TypeId.HasValue && g.TrainingType == "Exam" && examLookup.ContainsKey(g.TypeId!.Value)))
            {
                var exam = examLookup[g.TypeId!.Value];
                g.TrainingTitle = exam.Name;
                g.TrainingCode = exam.ExamCode;
            }
        }

        // Apply search term filter after enrichment (so we can search by title/code)
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            grouped = grouped.Where(g =>
                (g.TrainingTitle != null && g.TrainingTitle.ToLower().Contains(term)) ||
                (g.TrainingCode != null && g.TrainingCode.ToLower().Contains(term))
            ).ToList();
        }

        return grouped;
    }

    // ===== Version History =====

    public async Task<TrainingAssignmentVersion> AddVersionAsync(TrainingAssignmentVersion version)
    {
        await _context.TrainingAssignmentVersions.AddAsync(version);
        await _context.SaveChangesAsync();
        return version;
    }

    public async Task AddChangeLogsAsync(IEnumerable<TrainingAssignmentChangeLog> changeLogs)
    {
        await _context.TrainingAssignmentChangeLogs.AddRangeAsync(changeLogs);
        await _context.SaveChangesAsync();
    }

    // ===== User Training Records =====

    public async Task<UserTrainingRecord> AddUserTrainingRecordAsync(UserTrainingRecord record)
    {
        await _context.UserTrainingRecords.AddAsync(record);
        await _context.SaveChangesAsync();
        return record;
    }

    public async Task AddUserTrainingRecordsRangeAsync(IEnumerable<UserTrainingRecord> records)
    {
        await _context.UserTrainingRecords.AddRangeAsync(records);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HasActiveAssignmentAsync(Guid typeId, string trainingType, string assignmentLevel, Guid tenantId, string? assignedToUserId = null, Guid? assignedToGroupId = null)
    {
        var tenantIdStr = tenantId.ToString();
        var query = _context.TrainingAssignments
            .AsNoTracking()
            .Where(x =>
                x.TypeId == typeId &&
                x.TrainingType == trainingType &&
                x.AssignmentLevel == assignmentLevel &&
                x.TenantId == tenantIdStr &&
                x.IsActive &&
                !x.IsDeleted);

        if (!string.IsNullOrEmpty(assignedToUserId))
            query = query.Where(x => x.AssignedToUserId == assignedToUserId);

        if (assignedToGroupId.HasValue)
            query = query.Where(x => x.AssignedToGroupId == assignedToGroupId.Value);

        return await query.AnyAsync();
    }

    public async Task<UserTrainingRecord?> GetActiveUserTrainingRecordAsync(string userId, Guid trainingCourseId, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.UserTrainingRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                x.TrainingCourseId == trainingCourseId &&
                x.TenantId == tenantIdStr &&
                x.IsActive &&
                !x.IsDeleted);
    }

    // ===== Assignment Maps =====

    public async Task AddAssignmentMapAsync(UserTrainingRecordAssignmentMap map)
    {
        await _context.UserTrainingRecordAssignmentMaps.AddAsync(map);
        await _context.SaveChangesAsync();
    }

    public async Task AddAssignmentMapsRangeAsync(IEnumerable<UserTrainingRecordAssignmentMap> maps)
    {
        await _context.UserTrainingRecordAssignmentMaps.AddRangeAsync(maps);
        await _context.SaveChangesAsync();
    }

    // ===== Curriculum Progress =====

    public async Task<UserCurriculumProgress> AddCurriculumProgressAsync(UserCurriculumProgress progress)
    {
        await _context.UserCurriculumProgressEntries.AddAsync(progress);
        await _context.SaveChangesAsync();
        return progress;
    }

    // ===== Status Management =====

    public async Task<bool> ToggleActiveAsync(Guid id, Guid tenantId, bool isActive, string updatedBy, string? reason = null)
    {
        var tenantIdStr = tenantId.ToString();
        var entity = await _context.TrainingAssignments
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);

        if (entity == null) return false;

        entity.IsActive = isActive;
        entity.UpdatedBy = updatedBy;
        entity.UpdatedAt = DateTime.UtcNow;

        // Create version entry
        entity.VersionNumber++;
        var version = new TrainingAssignmentVersion
        {
            Id = Guid.NewGuid(),
            AssignmentId = entity.Id,
            VersionNumber = entity.VersionNumber,
            ChangeType = isActive ? "Reactivated" : "Deactivated",
            ChangedByUserId = updatedBy,
            ChangedAt = DateTime.UtcNow,
            ChangeReason = reason,
            TenantId = tenantIdStr,
            PlantLocationId = entity.PlantLocationId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = updatedBy
        };

        await _context.TrainingAssignmentVersions.AddAsync(version);
        await _context.SaveChangesAsync();
        return true;
    }

    // ===== Enrichment =====

    public async Task EnrichWithTrainingInfoAsync(IList<TrainingAssignmentDto> dtos)
    {
        if (dtos.Count == 0) return;

        // Collect distinct IDs by TrainingType
        var courseIds = dtos
            .Where(d => d.TypeId.HasValue && (d.TrainingType == "Training" || d.TrainingType == "Course"))
            .Select(d => d.TypeId!.Value)
            .Distinct()
            .ToList();

        var curriculumIds = dtos
            .Where(d => d.TypeId.HasValue && d.TrainingType == "Curriculum")
            .Select(d => d.TypeId!.Value)
            .Distinct()
            .ToList();

        var examIds = dtos
            .Where(d => d.TypeId.HasValue && d.TrainingType == "Exam")
            .Select(d => d.TypeId!.Value)
            .Distinct()
            .ToList();

        // Lookup course titles/codes
        Dictionary<Guid, (string? Title, string? Code)> courseLookup = new();
        if (courseIds.Count > 0)
        {
            courseLookup = await _context.TrainingCatalogues
                .AsNoTracking()
                .Where(c => courseIds.Contains(c.Id))
                .Select(c => new { c.Id, c.Title, c.Code })
                .ToDictionaryAsync(c => c.Id, c => (c.Title, c.Code));
        }

        // Lookup curriculum names/codes
        Dictionary<Guid, (string? Name, string? Code)> currLookup = new();
        if (curriculumIds.Count > 0)
        {
            currLookup = await _context.Curriculums
                .AsNoTracking()
                .Where(c => curriculumIds.Contains(c.Id))
                .Select(c => new { c.Id, c.Name, c.CurriculumCode })
                .ToDictionaryAsync(c => c.Id, c => (c.Name, c.CurriculumCode));
        }

        // Lookup exam names/codes
        Dictionary<Guid, (string? Name, string? Code)> examLookup = new();
        if (examIds.Count > 0)
        {
            examLookup = await _context.Exams
                .AsNoTracking()
                .Where(e => examIds.Contains(e.Id))
                .Select(e => new { e.Id, e.Name, e.ExamCode })
                .ToDictionaryAsync(e => e.Id, e => (e.Name, e.ExamCode));
        }

        // Enrich each DTO with training title/code based on TrainingType
        foreach (var dto in dtos)
        {
            if (!dto.TypeId.HasValue) continue;

            if ((dto.TrainingType == "Training" || dto.TrainingType == "Course") && courseLookup.TryGetValue(dto.TypeId.Value, out var course))
            {
                dto.TrainingTitle = course.Title;
                dto.TrainingCode = course.Code;
            }
            else if (dto.TrainingType == "Curriculum" && currLookup.TryGetValue(dto.TypeId.Value, out var curr))
            {
                dto.TrainingTitle = curr.Name;
                dto.TrainingCode = curr.Code;
            }
            else if (dto.TrainingType == "Exam" && examLookup.TryGetValue(dto.TypeId.Value, out var exam))
            {
                dto.TrainingTitle = exam.Name;
                dto.TrainingCode = exam.Code;
            }
        }

        // Resolve AssignedToUserId → actual user name from TenantUsers table
        await _userNameEnricher.EnrichWithDynamicMappingAsync(
            dtos,
            "AssignedToUserId",
            new Dictionary<string, string> { { "AssignedToName", "FullName" } });
    }
}
