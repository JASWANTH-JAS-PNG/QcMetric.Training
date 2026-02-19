using System;
using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.SharedMetadata;

public class CurriculumTrainingDto
{
    public Guid CurriculumId { get; set; }
    public Guid TrainingId { get; set; }
    public int SequenceNumber { get; set; }
    
    [MaxLength(500)]
    public string? waitingPeriod { get; set; }
    
    [MaxLength(200)]
    public string? TrainingType { get; set; }
    
    public DateTime? waitingPeriodTime { get; set; }
}
