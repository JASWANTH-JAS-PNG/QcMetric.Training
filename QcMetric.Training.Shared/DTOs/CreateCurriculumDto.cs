public class CreateCurriculumDto
{
    public  required string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CurriculumCode { get; set; } = string.Empty;
    public string VersionNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;

    public List<CreateCurriculumTrainingDto> Trainings { get; set; } = new List<CreateCurriculumTrainingDto>();
}

public class CreateCurriculumTrainingDto
{
    public Guid TrainingId { get; set; }
    public int SequenceNumber { get; set; }
    /// <summary>Numeric waiting period value (e.g. 2)</summary>
    public int? WaitingPeriodValue { get; set; }
    /// <summary>Unit: Hours, Days, Month, Year</summary>
    public string? WaitingPeriodUnit { get; set; }
    public string TrainingType { get; set; } = string.Empty;
}