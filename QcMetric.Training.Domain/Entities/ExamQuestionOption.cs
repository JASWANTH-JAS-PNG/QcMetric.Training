using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Exam Question Option - Answer options for choice-based questions (MCQ, Multiple Select, True/False)
/// </summary>
public class ExamQuestionOption : BaseEntity<Guid>
{
    /// <summary>
    /// Parent question ID
    /// </summary>
    public Guid ExamQuestionId { get; set; }

    /// <summary>
    /// Option text
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Whether this option is correct
    /// </summary>
    public bool IsCorrect { get; set; } = false;

    /// <summary>
    /// Optional image URL for this option
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Display order of this option
    /// </summary>
    public int DisplayOrder { get; set; } = 0;

    /// <summary>
    /// Is the option active
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Navigation property - Parent Question
    /// </summary>
    public virtual ExamQuestion? ExamQuestion { get; set; }
}
