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
    /// <summary>
    /// Set to the existing CurriculumTrainingId to update that row.
    /// Leave null or Guid.Empty to insert a new training entry.
    /// </summary>
    public Guid? CurriculumTrainingId { get; set; }
    public Guid TrainingId { get; set; }
    public int SequenceNumber { get; set; }
    /// <summary>Numeric waiting period value (e.g. 2)</summary>
    public int? WaitingPeriodValue { get; set; }
    /// <summary>Unit: Hours, Days, Month, Year</summary>
    public string? WaitingPeriodUnit { get; set; }
    public string TrainingType { get; set; } = string.Empty;
}
