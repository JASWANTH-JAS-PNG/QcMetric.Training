using QcMetric.Training.Domain.Entities;

namespace QcMetric.Training.Domain.Entities;
public class CurriculumTraining
{
    public Guid CurriculumId { get; set; }
    public Curriculum Curriculum { get; set; } = null!;

    public Guid TrainingId { get; set; }
    public Training1 Training { get; set; } = null!;

    public int SequenceNumber { get; set; }   // 👈 sequence per curriculum
    public string waitingPeriod { get; set; } =string.Empty;
}