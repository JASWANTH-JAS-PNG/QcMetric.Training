using Microsoft.EntityFrameworkCore;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Domain.Enums;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Infrastructure.Repositories;

public class ExamRepository : IExamRepository
{
    private readonly ApplicationDbContext _context;

    public ExamRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Exam> AddAsync(Exam entity)
    {
        // Auto-generate exam code if not set
        if (string.IsNullOrEmpty(entity.ExamCode))
        {
            entity.ExamCode = await GenerateNextExamCodeAsync(Guid.Parse(entity.TenantId));
        }

        // Add questions if provided
        if (entity.Questions != null && entity.Questions.Any())
        {
            foreach (var question in entity.Questions)
            {
                await _context.ExamQuestions.AddAsync(question);
            }
        }

        // Add exam categories if provided
        if (entity.ExamCategories != null && entity.ExamCategories.Any())
        {
            foreach (var ec in entity.ExamCategories)
            {
                await _context.ExamCategories.AddAsync(ec);
            }
        }

        await _context.Exams.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<Exam> UpdateAsync(Exam entity)
    {
        _context.Exams.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(Guid id, Guid tenantId, string deletedBy)
    {
        var tenantIdStr = tenantId.ToString();
        var entity = await _context.Exams
            .Include(e => e.Questions)
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);

        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.DeletedBy = deletedBy;

            // Soft delete all questions
            foreach (var question in entity.Questions)
            {
                question.IsDeleted = true;
                question.DeletedAt = DateTime.UtcNow;
                question.DeletedBy = deletedBy;
            }

            await _context.SaveChangesAsync();
        }
    }

    public async Task<Exam?> GetByIdAsync(Guid id, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.Exams
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<Exam?> GetByIdWithQuestionsAsync(Guid id, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.Exams
            .Include(x => x.Questions.Where(q => !q.IsDeleted).OrderBy(q => q.QuestionNumber))
                .ThenInclude(q => q.Options.Where(o => !o.IsDeleted).OrderBy(o => o.DisplayOrder))
            .Include(x => x.Questions.Where(q => !q.IsDeleted).OrderBy(q => q.QuestionNumber))
                .ThenInclude(q => q.MatchingItems.Where(m => !m.IsDeleted).OrderBy(m => m.DisplayOrder))
            .Include(x => x.Questions.Where(q => !q.IsDeleted).OrderBy(q => q.QuestionNumber))
                .ThenInclude(q => q.OrderItems.Where(o => !o.IsDeleted).OrderBy(o => o.DisplayOrder))
            .Include(x => x.ExamCategories.Where(ec => !ec.IsDeleted))
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<Exam?> GetByExamCodeAsync(string examCode, Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        return await _context.Exams
            .FirstOrDefaultAsync(x => x.ExamCode == examCode && x.TenantId == tenantIdStr && !x.IsDeleted);
    }

    public async Task<string> GenerateNextExamCodeAsync(Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        var lastExam = await _context.Exams
            .Where(x => x.TenantId == tenantIdStr && x.ExamCode.StartsWith("EXAM-"))
            .OrderByDescending(x => x.ExamCode)
            .FirstOrDefaultAsync();

        if (lastExam == null)
        {
            return "EXAM-001";
        }

        // Extract number from code (e.g., "EXAM-001" -> 1)
        var lastCodeParts = lastExam.ExamCode.Split('-');
        if (lastCodeParts.Length == 2 && int.TryParse(lastCodeParts[1], out var lastNumber))
        {
            var nextNumber = lastNumber + 1;
            return $"EXAM-{nextNumber:D3}";
        }

        return "EXAM-001";
    }

    public async Task<(IEnumerable<Exam> Items, int TotalCount)> GetAllAsync(
        Guid tenantId,
        PaginationParameters pagination,
        string? searchTerm = null,
        string? status = null,
        Guid? categoryId = null,
        bool? isActive = null,
        string? functionality = null,
        string? statuses = null,
        string? categoryNames = null)
    {
        var tenantIdStr = tenantId.ToString();
        var query = _context.Exams
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted);

        query = ApplyFilters(query, searchTerm, status, categoryId, isActive, functionality, statuses, categoryNames);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.DisplayOrder)
            .ThenByDescending(x => x.CreatedAt)
            .Skip((pagination.PageIndex - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<(IEnumerable<Exam> Items, int TotalCount)> GetAllWithQuestionsAsync(
        Guid tenantId,
        PaginationParameters pagination,
        string? searchTerm = null,
        string? status = null,
        Guid? categoryId = null,
        bool? isActive = null,
        string? functionality = null,
        string? statuses = null,
        string? categoryNames = null)
    {
        var tenantIdStr = tenantId.ToString();
        var query = _context.Exams
            .Include(x => x.Questions.Where(q => !q.IsDeleted).OrderBy(q => q.QuestionNumber))
                .ThenInclude(q => q.Options.Where(o => !o.IsDeleted).OrderBy(o => o.DisplayOrder))
            .Include(x => x.Questions.Where(q => !q.IsDeleted).OrderBy(q => q.QuestionNumber))
                .ThenInclude(q => q.MatchingItems.Where(m => !m.IsDeleted).OrderBy(m => m.DisplayOrder))
            .Include(x => x.Questions.Where(q => !q.IsDeleted).OrderBy(q => q.QuestionNumber))
                .ThenInclude(q => q.OrderItems.Where(o => !o.IsDeleted).OrderBy(o => o.DisplayOrder))
            .AsSplitQuery()
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted);

        query = ApplyFilters(query, searchTerm, status, categoryId, isActive, functionality, statuses, categoryNames);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.DisplayOrder)
            .ThenByDescending(x => x.CreatedAt)
            .Skip((pagination.PageIndex - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    private static IQueryable<Exam> ApplyFilters(
        IQueryable<Exam> query,
        string? searchTerm,
        string? status,
        Guid? categoryId,
        bool? isActive,
        string? functionality = null,
        string? statuses = null,
        string? categoryNames = null)
    {
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(x =>
                x.ExamCode.Contains(searchTerm) ||
                x.Name.Contains(searchTerm) ||
                (x.Description != null && x.Description.Contains(searchTerm)) ||
                (x.CategoryName != null && x.CategoryName.Contains(searchTerm)));
        }

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<ExamStatus>(status, out var examStatus))
        {
            query = query.Where(x => x.Status == examStatus);
        }

        if (categoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(functionality))
        {
            query = query.Where(x => x.Functionality != null && x.Functionality == functionality);
        }

        // Multi-value status filter (comma-separated)
        if (!string.IsNullOrWhiteSpace(statuses))
        {
            var statusList = statuses.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => Enum.TryParse<ExamStatus>(s, out var es) ? (ExamStatus?)es : null)
                .Where(s => s.HasValue)
                .Select(s => s!.Value)
                .ToList();
            if (statusList.Count > 0)
            {
                query = query.Where(x => statusList.Contains(x.Status));
            }
        }

        // Multi-value category name filter (comma-separated)
        if (!string.IsNullOrWhiteSpace(categoryNames))
        {
            var catList = categoryNames.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            if (catList.Count > 0)
            {
                query = query.Where(x => x.CategoryName != null && catList.Contains(x.CategoryName));
            }
        }

        return query;
    }

    public async Task<ExamStatsDto> GetExamStatsAsync(Guid tenantId)
    {
        var tenantIdStr = tenantId.ToString();
        var exams = await _context.Exams
            .Where(x => x.TenantId == tenantIdStr && !x.IsDeleted)
            .ToListAsync();

        return new ExamStatsDto
        {
            Total = exams.Count,
            Draft = exams.Count(x => x.Status == ExamStatus.Draft),
            Submitted = exams.Count(x => x.Status == ExamStatus.Submitted),
            Active = exams.Count(x => x.Status == ExamStatus.Active),
            Inactive = exams.Count(x => x.Status == ExamStatus.Inactive)
        };
    }

    public async Task ReplaceQuestionsAsync(Guid examId, List<ExamQuestion> newQuestions)
    {
        // First, soft delete all existing questions and their child entities
        var existingQuestions = await _context.ExamQuestions
            .Include(q => q.Options)
            .Include(q => q.MatchingItems)
            .Include(q => q.OrderItems)
            .Where(q => q.ExamId == examId && !q.IsDeleted)
            .ToListAsync();

        foreach (var q in existingQuestions)
        {
            q.IsDeleted = true;
            q.DeletedAt = DateTime.UtcNow;
            
            // Soft delete Options
            foreach (var opt in q.Options.Where(o => !o.IsDeleted))
            {
                opt.IsDeleted = true;
                opt.DeletedAt = DateTime.UtcNow;
            }
            
            // Soft delete MatchingItems
            foreach (var mi in q.MatchingItems.Where(m => !m.IsDeleted))
            {
                mi.IsDeleted = true;
                mi.DeletedAt = DateTime.UtcNow;
            }
            
            // Soft delete OrderItems
            foreach (var oi in q.OrderItems.Where(o => !o.IsDeleted))
            {
                oi.IsDeleted = true;
                oi.DeletedAt = DateTime.UtcNow;
            }
        }

        // Add new questions with their child entities
        foreach (var question in newQuestions)
        {
            question.ExamId = examId;
            await _context.ExamQuestions.AddAsync(question);
            
            // EF Core will automatically add child entities via navigation properties
        }

        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateQuestionCountAsync(Guid examId, int count, decimal totalPoints)
    {
        var exam = await _context.Exams.FindAsync(examId);
        if (exam == null) return false;

        exam.QuestionCount = count;
        exam.TotalPoints = totalPoints;
        exam.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task ReplaceExamCategoriesAsync(Guid examId, List<ExamCategory> newCategories)
    {
        // Soft delete existing exam categories
        var existing = await _context.ExamCategories
            .Where(ec => ec.ExamId == examId && !ec.IsDeleted)
            .ToListAsync();

        foreach (var ec in existing)
        {
            ec.IsDeleted = true;
            ec.DeletedAt = DateTime.UtcNow;
        }

        // Add new exam categories
        foreach (var ec in newCategories)
        {
            ec.ExamId = examId;
            await _context.ExamCategories.AddAsync(ec);
        }

        await _context.SaveChangesAsync();
    }
}
