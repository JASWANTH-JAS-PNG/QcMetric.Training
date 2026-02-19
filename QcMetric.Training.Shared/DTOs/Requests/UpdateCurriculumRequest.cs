namespace QcMetric.Training.Shared.DTOs.Requests;

public class UpdateCurriculumRequest
{
    public required string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CurriculumCode { get; set; } = string.Empty;
    public string VersionNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public List<UpdateCurriculumTrainingDto> Trainings { get; set; } = new();
}

public class UpdateCurriculumTrainingDto
{
    public Guid TrainingId { get; set; }
    public int SequenceNumber { get; set; }
    public string WaitingPeriod { get; set; } = string.Empty;
    public string TrainingType { get; set; } = string.Empty;
    public DateTime? waitingPeriodTime { get; set; }
}
