using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Question option input for create/update requests
/// </summary>
public class QuestionOptionInput
{
    public string Id { get; set; } = string.Empty;
    
    [Required]
    [StringLength(2000)]
    public string Text { get; set; } = string.Empty;
    
    public bool IsCorrect { get; set; } = false;
    
    public string? ImageUrl { get; set; }
}

/// <summary>
/// Matching item input for matching questions
/// </summary>
public class MatchingItemInput
{
    public string Id { get; set; } = string.Empty;
    
    [Required]
    [StringLength(2000)]
    public string Text { get; set; } = string.Empty;
    
    /// <summary>
    /// The ID of the item this matches to (for left column items)
    /// </summary>
    public string? MatchId { get; set; }
}

/// <summary>
/// Order item input for arrange in order questions
/// </summary>
public class OrderItemInput
{
    public string Id { get; set; } = string.Empty;
    
    [Required]
    [StringLength(2000)]
    public string Text { get; set; } = string.Empty;
    
    /// <summary>
    /// The correct position of this item (1-based)
    /// </summary>
    public int CorrectPosition { get; set; }
}

/// <summary>
/// Question input for create/update requests
/// </summary>
public class ExamQuestionInput
{
    public Guid? Id { get; set; }
    
    public int QuestionNumber { get; set; }
    
    [Required]
    [StringLength(5000)]
    public string QuestionText { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string QuestionType { get; set; } = "SingleChoice";
    
    [Range(0, 1000)]
    public decimal Points { get; set; } = 1;
    
    public bool AllowPartialCredit { get; set; } = false;
    
    [StringLength(2000)]
    public string? Explanation { get; set; }
    
    public string? ImageUrl { get; set; }
    
    public List<QuestionOptionInput>? Options { get; set; }
    
    [StringLength(1000)]
    public string? CorrectAnswer { get; set; }
    
    /// <summary>
    /// For FillInBlank - Alternative acceptable answers
    /// </summary>
    public List<string>? AlternativeAnswers { get; set; }
    
    /// <summary>
    /// For Matching questions - Left column items
    /// </summary>
    public List<MatchingItemInput>? MatchingLeftItems { get; set; }
    
    /// <summary>
    /// For Matching questions - Right column items  
    /// </summary>
    public List<MatchingItemInput>? MatchingRightItems { get; set; }
    
    /// <summary>
    /// For ArrangeInOrder questions - Items to arrange
    /// </summary>
    public List<OrderItemInput>? OrderItems { get; set; }
    
    public int DisplayOrder { get; set; }
    
    public bool IsRequired { get; set; } = true;
    
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Request to create a new exam
/// </summary>
public class CreateExamRequest
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(2000)]
    public string? Description { get; set; }
    
    public Guid? CategoryId { get; set; }
    
    [StringLength(200)]
    public string? CategoryName { get; set; }
    
    /// <summary>
    /// Functionality/purpose of the exam
    /// </summary>
    [StringLength(200)]
    public string? Functionality { get; set; }
    
    [Range(0, 600)]
    public int TimerDuration { get; set; } = 30;
    
    [Range(1, 100)]
    public int MaxAttempts { get; set; } = 3;
    
    [Range(0, 100)]
    public decimal PassingPercentage { get; set; } = 75;
    
    public bool QuestionRandomization { get; set; } = false;
    
    /// <summary>
    /// Number of questions to randomly select (required when QuestionRandomization is true)
    /// </summary>
    [Range(1, 1000)]
    public int? NumberOfQuestionsInExam { get; set; }
    
    public bool AllowBackNavigation { get; set; } = true;
    
    public bool ShowCorrectAnswers { get; set; } = false;
    
    public bool ShowScoreImmediately { get; set; } = true;
    
    #region Anti-Cheating Controls
    
    /// <summary>
    /// Prevents trainees from switching browser tabs or windows
    /// </summary>
    public bool TabSwitchLock { get; set; } = false;
    
    /// <summary>
    /// Prevents copying exam content or pasting external content
    /// </summary>
    public bool DisableCopyPaste { get; set; } = false;
    
    /// <summary>
    /// Randomizes the order of answer options for objective questions
    /// </summary>
    public bool RandomOptionOrdering { get; set; } = false;
    
    /// <summary>
    /// Forces the exam to run in full-screen mode
    /// </summary>
    public bool FullScreenMode { get; set; } = false;
    
    #endregion
    
    [StringLength(20)]
    public string Version { get; set; } = "1.0";
    
    public int DisplayOrder { get; set; }
    
    /// <summary>
    /// Questions to add with the exam
    /// </summary>
    public List<ExamQuestionInput>? Questions { get; set; }

    /// <summary>
    /// Exam categories/subcategories to associate
    /// </summary>
    public List<ExamCategoryInput>? ExamCategories { get; set; }
}

/// <summary>
/// Input for associating category/subcategory with an exam
/// </summary>
public class ExamCategoryInput
{
    public Guid CategoryId { get; set; }
    
    [StringLength(200)]
    public string? CategoryName { get; set; }
    
    public Guid? SubCategoryId { get; set; }
    
    [StringLength(200)]
    public string? SubCategoryName { get; set; }
}

/// <summary>
/// Request to update an existing exam
/// </summary>
public class UpdateExamRequest
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(2000)]
    public string? Description { get; set; }
    
    public Guid? CategoryId { get; set; }
    
    [StringLength(200)]
    public string? CategoryName { get; set; }
    
    /// <summary>
    /// Functionality/purpose of the exam
    /// </summary>
    [StringLength(200)]
    public string? Functionality { get; set; }
    
    [Range(0, 600)]
    public int TimerDuration { get; set; } = 30;
    
    [Range(1, 100)]
    public int MaxAttempts { get; set; } = 3;
    
    [Range(0, 100)]
    public decimal PassingPercentage { get; set; } = 75;
    
    public bool QuestionRandomization { get; set; } = false;
    
    /// <summary>
    /// Number of questions to randomly select (required when QuestionRandomization is true)
    /// </summary>
    [Range(1, 1000)]
    public int? NumberOfQuestionsInExam { get; set; }
    
    public bool AllowBackNavigation { get; set; } = true;
    
    public bool ShowCorrectAnswers { get; set; } = false;
    
    public bool ShowScoreImmediately { get; set; } = true;
    
    #region Anti-Cheating Controls
    
    /// <summary>
    /// Prevents trainees from switching browser tabs or windows
    /// </summary>
    public bool TabSwitchLock { get; set; } = false;
    
    /// <summary>
    /// Prevents copying exam content or pasting external content
    /// </summary>
    public bool DisableCopyPaste { get; set; } = false;
    
    /// <summary>
    /// Randomizes the order of answer options for objective questions
    /// </summary>
    public bool RandomOptionOrdering { get; set; } = false;
    
    /// <summary>
    /// Forces the exam to run in full-screen mode
    /// </summary>
    public bool FullScreenMode { get; set; } = false;
    
    #endregion
    
    [StringLength(20)]
    public string Version { get; set; } = "1.0";
    
    public int DisplayOrder { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    /// <summary>
    /// Questions (full replacement)
    /// </summary>
    public List<ExamQuestionInput>? Questions { get; set; }

    /// <summary>
    /// Exam categories/subcategories (full replacement)
    /// </summary>
    public List<ExamCategoryInput>? ExamCategories { get; set; }
}

/// <summary>
/// Request to update exam status
/// </summary>
public class UpdateExamStatusRequest
{
    [Required]
    [StringLength(20)]
    public string Status { get; set; } = string.Empty;
}

/// <summary>
/// Request to archive an exam
/// </summary>
public class ArchiveExamRequest
{
    [StringLength(1000)]
    public string? Notes { get; set; }
}
