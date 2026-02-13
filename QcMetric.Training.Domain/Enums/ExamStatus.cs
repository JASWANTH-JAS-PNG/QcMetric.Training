namespace QcMetric.Training.Domain.Enums;

/// <summary>
/// Exam status enumeration
/// </summary>
public enum ExamStatus
{
    /// <summary>
    /// Exam is in draft mode - not yet ready for use
    /// </summary>
    Draft = 1,

    /// <summary>
    /// Exam has been submitted for review
    /// </summary>
    Submitted = 2,

    /// <summary>
    /// Exam is active and available for assignments
    /// </summary>
    Active = 3,

    /// <summary>
    /// Exam is inactive (archived)
    /// </summary>
    Inactive = 4
}
