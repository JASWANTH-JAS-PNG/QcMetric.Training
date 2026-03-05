namespace QcMetric.Training.Shared.DTOs;

/// <summary>
/// Exam DTO
/// </summary>
public class ExamDto
{
    public Guid Id { get; set; }
    public string ExamCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? Functionality { get; set; }
    public int TimerDuration { get; set; } = 30;
    public int MaxAttempts { get; set; } = 3;
    public decimal PassingPercentage { get; set; } = 75;
    public bool QuestionRandomization { get; set; } = false;
    public int? NumberOfQuestionsInExam { get; set; }
    public bool AllowBackNavigation { get; set; } = true;
    public bool ShowCorrectAnswers { get; set; } = false;
    public bool ShowScoreImmediately { get; set; } = true;
    
    // Anti-Cheating Controls
    public bool TabSwitchLock { get; set; } = false;
    public bool DisableCopyPaste { get; set; } = false;
    public bool RandomOptionOrdering { get; set; } = false;
    public bool FullScreenMode { get; set; } = false;
    
    public string Status { get; set; } = "Draft";
    public int QuestionCount { get; set; } = 0;
    public decimal TotalPoints { get; set; } = 0;
    public int LinkedTrainingsCount { get; set; } = 0;
    public string Version { get; set; } = "1.0";
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsArchived { get; set; } = false;
    public DateTime? ArchivedAt { get; set; }
    public string? ArchivedBy { get; set; }
    public string? ArchiveNotes { get; set; }
    public Guid TenantId { get; set; }
    public Guid? PlantLocationId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    // Related data
    public List<ExamQuestionDto>? Questions { get; set; }
    public List<ExamCategoryDto>? ExamCategories { get; set; }
}

/// <summary>
/// Exam Category DTO - links exam to category/subcategory
/// </summary>
public class ExamCategoryDto
{
    public Guid Id { get; set; }
    public Guid ExamId { get; set; }
    public Guid CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public Guid? SubCategoryId { get; set; }
    public string? SubCategoryName { get; set; }
}

/// <summary>
/// Exam Question DTO
/// </summary>
public class ExamQuestionDto
{
    public Guid Id { get; set; }
    public Guid ExamId { get; set; }
    public int QuestionNumber { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = "SingleChoice";
    public decimal Points { get; set; } = 1;
    public bool AllowPartialCredit { get; set; } = false;
    public string? Explanation { get; set; }
    public string? ImageUrl { get; set; }
    public List<QuestionOptionDto>? Options { get; set; }
    public string? CorrectAnswer { get; set; }
    
    /// <summary>
    /// For Matching questions - Left column items
    /// </summary>
    public List<MatchingItemDto>? MatchingLeftItems { get; set; }
    
    /// <summary>
    /// For Matching questions - Right column items
    /// </summary>
    public List<MatchingItemDto>? MatchingRightItems { get; set; }
    
    /// <summary>
    /// For ArrangeInOrder questions - Items to arrange in correct order
    /// </summary>
    public List<OrderItemDto>? OrderItems { get; set; }
    
    /// <summary>
    /// For FillInBlank - Alternative acceptable answers
    /// </summary>
    public List<string>? AlternativeAnswers { get; set; }
    
    public int DisplayOrder { get; set; }
    public bool IsRequired { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

/// <summary>
/// Question Option DTO - for choice questions
/// </summary>
public class QuestionOptionDto
{
    public string Id { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public bool IsCorrect { get; set; } = false;
    public string? ImageUrl { get; set; }
}

/// <summary>
/// Matching item DTO - for matching questions
/// </summary>
public class MatchingItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string? MatchId { get; set; }
}

/// <summary>
/// Order item DTO - for arrange in order questions
/// </summary>
public class OrderItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public int CorrectPosition { get; set; }
}

/// <summary>
/// Exam statistics DTO
/// </summary>
public class ExamStatsDto
{
    public int Total { get; set; }
    public int Draft { get; set; }
    public int Submitted { get; set; }
    public int Active { get; set; }
    public int Inactive { get; set; }
}
