namespace QcMetric.Training.Domain.Enums;

/// <summary>
/// Represents the lifecycle status of a Classroom
/// </summary>
public enum ClassroomStatus
{
    /// <summary>
    /// Classroom is created but not yet published/scheduled
    /// </summary>
    Draft = 0,

    /// <summary>
    /// Classroom is scheduled and participants have been notified
    /// </summary>
    Scheduled = 1,

    /// <summary>
    /// Classroom is currently in progress (sessions are ongoing)
    /// </summary>
    InProgress = 2,

    /// <summary>
    /// Classroom has been completed
    /// </summary>
    Completed = 3,

    /// <summary>
    /// Classroom was cancelled
    /// </summary>
    Cancelled = 4
}
