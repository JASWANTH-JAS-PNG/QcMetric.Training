using QcMetric.Training.Domain.Enums;

namespace QcMetric.Training.Shared.DTOs;

/// <summary>
/// DTO for Training Catalogue - used for list and detail views
/// </summary>
public class TrainingCatalogueDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string TrainingSpecification { get; set; } = "General";
    public Guid? ExternalClientId { get; set; }
    public string? ExternalClientName { get; set; }
    public string? Description { get; set; }
    public string? Instructions { get; set; }
    public string Version { get; set; } = "1.0";

    // Classification
    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? SubCategories { get; set; }
    public string TrainingType { get; set; } = "Mandatory";
    public string DeliveryMode { get; set; } = "Instructor-led";

    // Scheduling & Duration
    public int? DurationValue { get; set; }
    public string? DurationUnit { get; set; }
    public string? Duration { get; set; } // Computed display string e.g. "4 hours"
    public int? MinimumTimeValue { get; set; }
    public string? MinimumTimeUnit { get; set; }
    public int? DueDays { get; set; }
    public int? RetrainingDays { get; set; }

    // Virtual Training
    public Guid? MeetingPlatformId { get; set; }
    public string? MeetingPlatformName { get; set; }
    public string? MeetingLink { get; set; }
    public int? MaxPeople { get; set; }

    // Location & Department (JSON arrays)
    public string? DepartmentIds { get; set; }
    public string? DepartmentNames { get; set; }
    public string? LocationIds { get; set; }
    public string? LocationNames { get; set; }

    // Assigned Users & Trainers (JSON arrays)
    public string? AssignedUserIds { get; set; }
    public string? AssignedUserNames { get; set; }
    public string? TrainerIds { get; set; }
    public string? TrainerNames { get; set; }

    // Assessment & Certification
    public bool AssessmentRequired { get; set; }
    public Guid? ExamId { get; set; }
    public string? ExamName { get; set; }
    public string? CertificationValidity { get; set; }

    // Settings
    public bool VerificationRequired { get; set; }
    public bool AllowVoluntaryEnrollment { get; set; }
    public bool SupervisorApprovalRequired { get; set; }
    public bool FileUploadRequired { get; set; }
    public bool ShowMaterialChanges { get; set; }

    // Reviewer
    public string? TrainingReviewerId { get; set; }
    public string? TrainingReviewerName { get; set; }

    // Tags (JSON array)
    public string? Tags { get; set; }

    // Status & Counts
    public string Status { get; set; } = "Draft";
    public int EnrolledCount { get; set; }
    public int CompletedCount { get; set; }
    public int PrerequisitesRequiredCount { get; set; }
    public int PrerequisitesOptionalCount { get; set; }
    public int MaterialsCount { get; set; }
    public bool IsActive { get; set; }

    // Audit
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    // Trainer & Verifier Users (from TrainingGroupUsers table)
    public List<TrainingGroupUserDto>? TrainerUsers { get; set; }
    public List<TrainingGroupUserDto>? VerifierUsers { get; set; }

    // Child collections (loaded on detail view)
    public List<TrainingCataloguePrerequisiteDto>? Prerequisites { get; set; }
    public List<TrainingCatalogueMaterialDto>? Materials { get; set; }
}

/// <summary>
/// DTO for prerequisite entries
/// </summary>
public class TrainingCataloguePrerequisiteDto
{
    public Guid Id { get; set; }
    public Guid TrainingCatalogueId { get; set; }
    public Guid PrerequisiteTrainingId { get; set; }
    public string? PrerequisiteTitle { get; set; }
    public string? PrerequisiteCode { get; set; }
    public bool IsRequired { get; set; }
    public int DisplayOrder { get; set; }
}

/// <summary>
/// DTO for material entries
/// </summary>
public class TrainingCatalogueMaterialDto
{
    public Guid Id { get; set; }
    public Guid TrainingCatalogueId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string? FileType { get; set; }
    public string? MaterialCategory { get; set; }
    public string? StorageUrl { get; set; }
    public string Status { get; set; } = "Uploaded";
    public string? MandatoryOption { get; set; }
    public int DisplayOrder { get; set; }
}

/// <summary>
/// Stats DTO for dashboard cards
/// </summary>
public class TrainingCatalogueStatsDto
{
    public int Total { get; set; }
    public int Draft { get; set; }
    public int Active { get; set; }
    public int UnderTraining { get; set; }
    public int PendingReview { get; set; }
    public int Completed { get; set; }
    public int Inactive { get; set; }
    public int TotalEnrolled { get; set; }
    public int TotalCompleted { get; set; }
}
