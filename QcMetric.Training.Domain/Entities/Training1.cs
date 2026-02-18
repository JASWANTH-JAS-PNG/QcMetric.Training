using QcMetric.Training.Domain.Common;
using QcMetric.Training.Domain.Entities;
public class Training1: BaseEntity<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TrainingCode { get; set; } = string.Empty;
    public string VersionNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;

    public List<CurriculumTraining> CurriculumTrainings { get; set; } = new List<CurriculumTraining>();
}