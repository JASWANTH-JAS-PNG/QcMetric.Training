
using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;
public class Curriculum: BaseEntity<Guid>
    {
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } =string.Empty;
    public string CurriculumCode { get; set; } =string.Empty ;

    public string versionNumber { get; set; }= string.Empty ;

    public string status { get; set; } =string.Empty ;

    public List<CurriculumTraining> CurriculumTrainings { get; set; } = new List<CurriculumTraining>();
    

        
    }