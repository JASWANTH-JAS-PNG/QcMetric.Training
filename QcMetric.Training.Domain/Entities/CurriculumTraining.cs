using QcMetric.Training.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Domain.Entities;

public class CurriculumTraining: BaseEntity<Guid>
{
    public Guid CurriculumId { get; set; }
    public Curriculum Curriculum { get; set; } = null!;

    public Guid TrainingId { get; set; }
    public TrainingCatalogue Training { get; set; } = null!;

    public int SequenceNumber { get; set; }
    
    [MaxLength(200)]
    public string TrainingType { get; set; } = string.Empty; // Mandatory, Optional, Elective

    /// <summary>Numeric waiting period before the next training can start (e.g. 2)</summary>
    public int? WaitingPeriodValue { get; set; }

    /// <summary>Unit for the waiting period: Hours, Days, Month, Year</summary>
    [MaxLength(20)]
    public string? WaitingPeriodUnit { get; set; }
}