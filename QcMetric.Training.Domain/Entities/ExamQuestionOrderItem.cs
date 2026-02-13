using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Exam Question Order Item - Items for ArrangeInOrder type questions
/// </summary>
public class ExamQuestionOrderItem : BaseEntity<Guid>
{
    /// <summary>
    /// Parent question ID
    /// </summary>
    public Guid ExamQuestionId { get; set; }

    /// <summary>
    /// Item text
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// Correct position in the sequence (1-based)
    /// </summary>
    public int CorrectPosition { get; set; } = 0;

    /// <summary>
    /// Display order (for random/scrambled display)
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
