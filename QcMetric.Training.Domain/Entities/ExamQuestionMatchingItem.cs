using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Exam Question Matching Item - Items for Matching type questions
/// </summary>
public class ExamQuestionMatchingItem : BaseEntity<Guid>
{
    /// <summary>
    /// Parent question ID
    /// </summary>
    public Guid ExamQuestionId { get; set; }

    /// <summary>
    /// Left side text (the item to match from)
    /// </summary>
    public string LeftText { get; set; } = string.Empty;

    /// <summary>
    /// Right side text (the matching answer)
    /// </summary>
    public string RightText { get; set; } = string.Empty;

    /// <summary>
    /// Display order of this matching pair
    /// </summary>
    public int DisplayOrder { get; set; } = 0;

    /// <summary>
    /// Is the item active
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Navigation property - Parent Question
    /// </summary>
    public virtual ExamQuestion? ExamQuestion { get; set; }
}
