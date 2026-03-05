using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// ExamCategory entity - Links exams to categories and subcategories (many-to-many)
/// </summary>
public class ExamCategory : BaseEntity<Guid>
{
    /// <summary>
    /// Foreign key to Exam
    /// </summary>
    public Guid ExamId { get; set; }

    /// <summary>
    /// Category ID (parent category)
    /// </summary>
    public Guid CategoryId { get; set; }

    /// <summary>
    /// Category name (denormalized for display)
    /// </summary>
    public string? CategoryName { get; set; }

    /// <summary>
    /// Sub-category ID (optional, child of CategoryId)
    /// </summary>
    public Guid? SubCategoryId { get; set; }

    /// <summary>
    /// Sub-category name (denormalized for display)
    /// </summary>
    public string? SubCategoryName { get; set; }

    // Navigation properties
    public virtual Exam Exam { get; set; } = null!;
}
