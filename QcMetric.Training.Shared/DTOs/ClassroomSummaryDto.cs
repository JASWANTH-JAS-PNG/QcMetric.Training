namespace QcMetric.Training.Shared.DTOs;

/// <summary>
/// Summary statistics for classroom dashboard
/// </summary>
public class ClassroomSummaryDto
{
    public int TotalClassrooms { get; set; }
    public int ScheduledClassrooms { get; set; }
    public int CompletedClassrooms { get; set; }
    public int InProgressClassrooms { get; set; }
    public int DraftClassrooms { get; set; }
    public int CancelledClassrooms { get; set; }
}
