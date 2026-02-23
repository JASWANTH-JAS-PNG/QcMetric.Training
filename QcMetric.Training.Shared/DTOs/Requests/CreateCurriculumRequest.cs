using System.Collections.Generic;

namespace QcMetric.Training.Shared.DTOs.Requests;

public class CreateCurriculumRequest
{
    public required string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CurriculumCode { get; set; } = string.Empty;
    public string VersionNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;

    public List<CreateCurriculumTrainingDto> Trainings { get; set; } = new();
}
