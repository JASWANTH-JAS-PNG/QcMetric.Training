namespace QcMetric.Training.Shared.DTOs;
public class CurriculumDto
{
    public Guid Id { get; set; }
    public  required string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public  required string CurriculumCode { get; set; } = string.Empty;
    public string VersionNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int TrainingCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public string UpdatedByName { get; set; } = string.Empty;

     public List<TrainingWithSequenceDto> Trainings { get; set; } = new List<TrainingWithSequenceDto>();
}

public class TrainingWithSequenceDto
{
    public Guid CurriculumTrainingId { get; set; }
    public Guid TrainingId { get; set; }
    public  required string Name { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }
    public string TrainingType { get; set; } = string.Empty;
    /// <summary>Numeric waiting period value (e.g. 2)</summary>
    public int? WaitingPeriodValue { get; set; }
    /// <summary>Unit: Hours, Days, Month, Year</summary>
    public string? WaitingPeriodUnit { get; set; }
    public string Code { get; set; }
    public string DeliveryMode { get; set; }
    public int? TraingingDurationValue { get; set; }
    public string? TrainingDurationUnit { get; set; }
}