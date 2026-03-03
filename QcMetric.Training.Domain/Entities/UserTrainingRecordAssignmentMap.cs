using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Maps each UserTrainingRecord to ALL assignments that contributed to it.
/// Handles DEDUPLICATION: if CourseA exists in CurriculumX AND CurriculumY,
/// and both are assigned to the same user, CourseA gets ONE record but TWO map entries.
/// </summary>
public class UserTrainingRecordAssignmentMap : BaseEntity<Guid>
{
    /// <summary>FK to UserTrainingRecord</summary>
    public Guid RecordId { get; set; }

    /// <summary>FK to TrainingAssignment</summary>
    public Guid AssignmentId { get; set; }

    /// <summary>Source curriculum ID (NULL if direct Course assignment)</summary>
    public Guid? SourceCurriculumId { get; set; }

    // ===== Navigation Properties =====

    /// <summary>The user training record</summary>
    public UserTrainingRecord? Record { get; set; }

    /// <summary>The originating assignment</summary>
    public TrainingAssignment? Assignment { get; set; }
}
