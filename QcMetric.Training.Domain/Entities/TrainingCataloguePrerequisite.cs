using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Training prerequisite - links a training to its prerequisite trainings
/// </summary>
public class TrainingCataloguePrerequisite : BaseEntity<Guid>
{
    /// <summary>FK to the parent training</summary>
    public Guid TrainingCatalogueId { get; set; }

    /// <summary>FK to the prerequisite training</summary>
    public Guid PrerequisiteTrainingId { get; set; }

    /// <summary>Denormalized prerequisite training title</summary>
    public string? PrerequisiteTitle { get; set; }

    /// <summary>Denormalized prerequisite training code</summary>
    public string? PrerequisiteCode { get; set; }

    /// <summary>Whether this prerequisite is required or optional</summary>
    public bool IsRequired { get; set; } = true;

    /// <summary>Display order</summary>
    public int DisplayOrder { get; set; }

    // Navigation
    public virtual TrainingCatalogue? TrainingCatalogue { get; set; }
}
