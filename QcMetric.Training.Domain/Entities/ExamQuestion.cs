using QcMetric.Training.Domain.Common;
using QcMetric.Training.Domain.Enums;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Exam Question entity - Individual questions within an exam
/// </summary>
public class ExamQuestion : BaseEntity<Guid>
{
    /// <summary>
    /// Parent exam ID
    /// </summary>
    public Guid ExamId { get; set; }

    /// <summary>
    /// Question number/order within the exam
    /// </summary>
    public int QuestionNumber { get; set; }

    /// <summary>
    /// Question text
    /// </summary>
    public string QuestionText { get; set; } = string.Empty;

    /// <summary>
    /// Question type
    /// </summary>
    public QuestionType QuestionType { get; set; } = QuestionType.SingleChoice;

    /// <summary>
    /// Points for this question
    /// </summary>
    public decimal Points { get; set; } = 1;

    /// <summary>
    /// Whether partial credit is allowed (for multiple choice)
    /// </summary>
    public bool AllowPartialCredit { get; set; } = false;

    /// <summary>
    /// Explanation shown after answering (optional)
    /// </summary>
    public string? Explanation { get; set; }

    /// <summary>
    /// Image URL for the question (optional)
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Correct answer(s) for fill-in-blank questions
    /// For fill-in-blank: comma-separated acceptable answers
    /// </summary>
    public string? CorrectAnswer { get; set; }

    /// <summary>
    /// Display order for manual ordering
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Whether this question is required
    /// </summary>
    public bool IsRequired { get; set; } = true;

    /// <summary>
    /// Is the question active
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Navigation property - Parent Exam
    /// </summary>
    public virtual Exam? Exam { get; set; }

    /// <summary>
    /// Navigation property - Question Options (for MCQ, Multiple Select, True/False)
    /// </summary>
    public virtual ICollection<ExamQuestionOption> Options { get; set; } = new List<ExamQuestionOption>();

    /// <summary>
    /// Navigation property - Matching Items (for Matching type questions)
    /// </summary>
    public virtual ICollection<ExamQuestionMatchingItem> MatchingItems { get; set; } = new List<ExamQuestionMatchingItem>();

    /// <summary>
    /// Navigation property - Order Items (for ArrangeInOrder type questions)
    /// </summary>
    public virtual ICollection<ExamQuestionOrderItem> OrderItems { get; set; } = new List<ExamQuestionOrderItem>();
}
