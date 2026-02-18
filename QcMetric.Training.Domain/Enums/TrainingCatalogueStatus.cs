namespace QcMetric.Training.Domain.Enums;

/// <summary>
/// Training catalogue workflow status
/// </summary>
public enum TrainingCatalogueStatus
{
    Draft = 1,
    TrainingCreated = 2,
    PendingHod = 3,
    PendingQA = 4,
    UnderTraining = 5,
    Active = 6,
    Completed = 7,
    Inactive = 8,
    Archived = 9
}
