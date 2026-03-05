using QcMetric.Training.Domain.Entities;
using QcMetric.Training.Domain.Enums;
using QcMetric.Training.Shared.DTOs;
using System.Text.Json;

namespace QcMetric.Training.Application.Features.Exam;

/// <summary>
/// Mapper for Exam entities to DTOs
/// </summary>
public static class ExamMapper
{
    public static ExamDto ToDto(Domain.Entities.Exam entity)
    {
        return new ExamDto
        {
            Id = entity.Id,
            ExamCode = entity.ExamCode,
            Name = entity.Name,
            Description = entity.Description,
            CategoryId = entity.CategoryId,
            CategoryName = entity.CategoryName,
            Functionality = entity.Functionality,
            TimerDuration = entity.TimerDuration,
            MaxAttempts = entity.MaxAttempts,
            PassingPercentage = entity.PassingPercentage,
            QuestionRandomization = entity.QuestionRandomization,
            NumberOfQuestionsInExam = entity.NumberOfQuestionsInExam,
            AllowBackNavigation = entity.AllowBackNavigation,
            ShowCorrectAnswers = entity.ShowCorrectAnswers,
            ShowScoreImmediately = entity.ShowScoreImmediately,
            // Anti-Cheating Controls
            TabSwitchLock = entity.TabSwitchLock,
            DisableCopyPaste = entity.DisableCopyPaste,
            RandomOptionOrdering = entity.RandomOptionOrdering,
            FullScreenMode = entity.FullScreenMode,
            Status = entity.Status.ToString(),
            QuestionCount = entity.QuestionCount,
            TotalPoints = entity.TotalPoints,
            LinkedTrainingsCount = entity.LinkedTrainingsCount,
            Version = entity.Version,
            DisplayOrder = entity.DisplayOrder,
            IsActive = entity.IsActive,
            IsArchived = entity.IsArchived,
            ArchivedAt = entity.ArchivedAt,
            ArchivedBy = entity.ArchivedBy,
            ArchiveNotes = entity.ArchiveNotes,
            TenantId = Guid.TryParse(entity.TenantId, out var tid) ? tid : Guid.Empty,
            PlantLocationId = Guid.TryParse(entity.PlantLocationId, out var plid) ? plid : null,
            CreatedAt = entity.CreatedAt,
            CreatedBy = entity.CreatedBy,
            UpdatedAt = entity.UpdatedAt,
            UpdatedBy = entity.UpdatedBy,
            Questions = entity.Questions?.Where(q => !q.IsDeleted).Select(ToQuestionDto).ToList(),
            ExamCategories = entity.ExamCategories?.Where(ec => !ec.IsDeleted).Select(ToExamCategoryDto).ToList()
        };
    }

    public static ExamCategoryDto ToExamCategoryDto(Domain.Entities.ExamCategory entity)
    {
        return new ExamCategoryDto
        {
            Id = entity.Id,
            ExamId = entity.ExamId,
            CategoryId = entity.CategoryId,
            CategoryName = entity.CategoryName,
            SubCategoryId = entity.SubCategoryId,
            SubCategoryName = entity.SubCategoryName
        };
    }

    public static ExamQuestionDto ToQuestionDto(ExamQuestion entity)
    {
        // Map Options from navigation property
        var options = entity.Options?
            .Where(o => o.IsActive && !o.IsDeleted)
            .OrderBy(o => o.DisplayOrder)
            .Select(o => new QuestionOptionDto
            {
                Id = o.Id.ToString(),
                Text = o.Text,
                IsCorrect = o.IsCorrect,
                ImageUrl = o.ImageUrl
            })
            .ToList() ?? new List<QuestionOptionDto>();

        // Map Matching Items from navigation property
        List<MatchingItemDto>? matchingLeftItems = null;
        List<MatchingItemDto>? matchingRightItems = null;
        
        if (entity.QuestionType == QuestionType.Matching && entity.MatchingItems?.Any() == true)
        {
            var activeItems = entity.MatchingItems
                .Where(m => m.IsActive && !m.IsDeleted)
                .OrderBy(m => m.DisplayOrder)
                .ToList();
            
            matchingLeftItems = activeItems.Select((m, idx) => new MatchingItemDto
            {
                Id = m.Id.ToString(),
                Text = m.LeftText,
                MatchId = m.Id.ToString()
            }).ToList();
            
            matchingRightItems = activeItems.Select((m, idx) => new MatchingItemDto
            {
                Id = m.Id.ToString(),
                Text = m.RightText,
                MatchId = m.Id.ToString()
            }).ToList();
        }

        // Map Order Items from navigation property
        List<OrderItemDto>? orderItems = null;
        
        if (entity.QuestionType == QuestionType.ArrangeInOrder && entity.OrderItems?.Any() == true)
        {
            orderItems = entity.OrderItems
                .Where(o => o.IsActive && !o.IsDeleted)
                .OrderBy(o => o.CorrectPosition)
                .Select(o => new OrderItemDto
                {
                    Id = o.Id.ToString(),
                    Text = o.Text,
                    CorrectPosition = o.CorrectPosition
                })
                .ToList();
        }

        // Parse alternative answers for FillInBlank
        List<string>? alternativeAnswers = null;
        if (entity.QuestionType == QuestionType.FillInBlank && !string.IsNullOrEmpty(entity.CorrectAnswer))
        {
            try
            {
                var fillData = JsonSerializer.Deserialize<FillInBlankData>(entity.CorrectAnswer);
                alternativeAnswers = fillData?.AlternativeAnswers;
            }
            catch
            {
                // Ignore deserialization errors
            }
        }

        return new ExamQuestionDto
        {
            Id = entity.Id,
            ExamId = entity.ExamId,
            QuestionNumber = entity.QuestionNumber,
            QuestionText = entity.QuestionText,
            QuestionType = entity.QuestionType.ToString(),
            Points = entity.Points,
            AllowPartialCredit = entity.AllowPartialCredit,
            Explanation = entity.Explanation,
            ImageUrl = entity.ImageUrl,
            Options = options,
            CorrectAnswer = entity.QuestionType == QuestionType.FillInBlank 
                ? (TryGetFillInBlankAnswer(entity.CorrectAnswer) ?? entity.CorrectAnswer)
                : entity.CorrectAnswer,
            MatchingLeftItems = matchingLeftItems,
            MatchingRightItems = matchingRightItems,
            OrderItems = orderItems,
            AlternativeAnswers = alternativeAnswers,
            DisplayOrder = entity.DisplayOrder,
            IsRequired = entity.IsRequired,
            IsActive = entity.IsActive,
            CreatedAt = entity.CreatedAt,
            CreatedBy = entity.CreatedBy,
            UpdatedAt = entity.UpdatedAt,
            UpdatedBy = entity.UpdatedBy
        };
    }

    private static string? TryGetFillInBlankAnswer(string? correctAnswer)
    {
        if (string.IsNullOrEmpty(correctAnswer))
            return null;
            
        try
        {
            var fillData = JsonSerializer.Deserialize<FillInBlankData>(correctAnswer);
            return fillData?.Answer;
        }
        catch
        {
            return null;
        }
    }
}

/// <summary>
/// Internal class for deserializing fill in blank data
/// </summary>
internal class FillInBlankData
{
    public string? Answer { get; set; }
    public List<string>? AlternativeAnswers { get; set; }
}
