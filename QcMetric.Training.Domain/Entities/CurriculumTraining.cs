using QcMetric.Training.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Domain.Entities;

public class CurriculumTraining
{
    public Guid CurriculumId { get; set; }
    public Curriculum Curriculum { get; set; } = null!;

    public Guid TrainingId { get; set; }
    public Training1 Training { get; set; } = null!;

    public int SequenceNumber { get; set; }

    
    public string waitingPeriod { get; set; } = string.Empty;

    [MaxLength(200)]
    public string TrainingType { get; set; } = string.Empty;

    public DateTime? waitingPeriodTime { get; set; }
}