using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Junction table storing condition rows for condition-based training groups.
/// Each record represents one condition rule (e.g., "department is equal to Engineering").
/// </summary>
public class TrainingGroupCondition : BaseEntity<Guid>
{
    /// <summary>
    /// Foreign key to TrainingGroup
    /// </summary>
    public Guid TrainingGroupId { get; set; }

    /// <summary>
    /// The field being evaluated (e.g., "department", "designation", "site", "location")
    /// </summary>
    public string Field { get; set; } = string.Empty;

    /// <summary>
    /// The comparison operator (e.g., "is equal to", "is not equal to")
    /// </summary>
    public string Operator { get; set; } = "is equal to";

    /// <summary>
    /// The display value (human-readable name, e.g., "Engineering")
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// The actual ID of the selected value (e.g., department GUID)
    /// </summary>
    public string ValueId { get; set; } = string.Empty;

    /// <summary>
    /// The logical connector to the next condition: "And" or "Or"
    /// </summary>
    public string Logic { get; set; } = "And";

    /// <summary>
    /// Display / evaluation order of this condition within the group
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Navigation property to the parent TrainingGroup
    /// </summary>
    public TrainingGroup TrainingGroup { get; set; } = null!;
}
