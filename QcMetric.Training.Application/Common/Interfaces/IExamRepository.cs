using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;

namespace QcMetric.Training.Application.Common.Interfaces;

public interface IExamRepository
{
    Task<Exam> AddAsync(Exam entity);
    Task<Exam> UpdateAsync(Exam entity);
    Task DeleteAsync(Guid id, Guid tenantId, string deletedBy);
    Task<Exam?> GetByIdAsync(Guid id, Guid tenantId);
    Task<Exam?> GetByIdWithQuestionsAsync(Guid id, Guid tenantId);
    Task<Exam?> GetByExamCodeAsync(string examCode, Guid tenantId);
    Task<string> GenerateNextExamCodeAsync(Guid tenantId);
    Task<(IEnumerable<Exam> Items, int TotalCount)> GetAllAsync(
        Guid tenantId,
        PaginationParameters pagination,
        string? searchTerm = null,
        string? status = null,
        Guid? categoryId = null,
        bool? isActive = null,
        string? functionality = null,
        string? statuses = null,
        string? categoryNames = null);
    Task<(IEnumerable<Exam> Items, int TotalCount)> GetAllWithQuestionsAsync(
        Guid tenantId,
        PaginationParameters pagination,
        string? searchTerm = null,
        string? status = null,
        Guid? categoryId = null,
        bool? isActive = null,
        string? functionality = null,
        string? statuses = null,
        string? categoryNames = null);
    Task<ExamStatsDto> GetExamStatsAsync(Guid tenantId);
    Task ReplaceQuestionsAsync(Guid examId, List<ExamQuestion> newQuestions);
    Task ReplaceExamCategoriesAsync(Guid examId, List<ExamCategory> newCategories);
    Task<bool> UpdateQuestionCountAsync(Guid examId, int count, decimal totalPoints);
}
