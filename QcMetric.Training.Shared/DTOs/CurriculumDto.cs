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

     public List<TrainingWithSequenceDto> Trainings { get; set; } = new List<TrainingWithSequenceDto>();
}

public class TrainingWithSequenceDto
{
    public Guid TrainingId { get; set; }
    public  required string Name { get; set; } = string.Empty;
    public int SequenceNumber { get; set; }
}