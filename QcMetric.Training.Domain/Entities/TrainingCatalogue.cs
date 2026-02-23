using QcMetric.Training.Domain.Common;
using QcMetric.Training.Domain.Enums;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Training Catalogue entity - Core training definition for the catalogue
/// Maps to the frontend "Create New Training" form and training listings
/// </summary>
public class TrainingCatalogue : BaseEntity<Guid>
{
    // ===== Basic Training Information =====

    /// <summary>Training title (max 100 chars)</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Auto-generated or manual training code (e.g., TRN-001)</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Training specification: General (internal) or ClientSpecific</summary>
    public TrainingSpecification TrainingSpecification { get; set; } = TrainingSpecification.General;

    /// <summary>FK to ExternalClientMaster when TrainingSpecification is ClientSpecific</summary>
    public Guid? ExternalClientId { get; set; }

    /// <summary>Denormalized client name for display</summary>
    public string? ExternalClientName { get; set; }

    /// <summary>Comprehensive description of training content and objectives</summary>
    public string? Description { get; set; }

    /// <summary>Specific instructions or notes for trainees</summary>
    public string? Instructions { get; set; }

    /// <summary>Version string (e.g., "1.0", "2.1")</summary>
    public string Version { get; set; } = "1.0";

    // ===== Classification =====

    /// <summary>FK to Category</summary>
    public Guid? CategoryId { get; set; }

    /// <summary>Denormalized category name for display</summary>
    public string? CategoryName { get; set; }

    /// <summary>Comma-separated sub-category names</summary>
    public string? SubCategories { get; set; }

    /// <summary>Training type: Mandatory, Optional, Role-based</summary>
    public string TrainingType { get; set; } = "Mandatory";

    /// <summary>Delivery mode: Instructor-led, Self-Learning, On Job Training, Virtual, Blended</summary>
    public string DeliveryMode { get; set; } = "Instructor-led";

    // ===== Scheduling & Duration =====

    /// <summary>Duration value (numeric part)</summary>
    public int? DurationValue { get; set; }

    /// <summary>Duration unit: hours, minutes, days</summary>
    public string? DurationUnit { get; set; } = "hours";

    /// <summary>Minimum time required value</summary>
    public int? MinimumTimeValue { get; set; }

    /// <summary>Minimum time unit: hours, minutes, days</summary>
    public string? MinimumTimeUnit { get; set; }

    /// <summary>Due days for completion after assignment</summary>
    public int? DueDays { get; set; }

    /// <summary>Retraining interval in days</summary>
    public int? RetrainingDays { get; set; }

    // ===== Virtual Training Settings =====

    /// <summary>FK to MeetingPlatform when DeliveryMode is Virtual</summary>
    public Guid? MeetingPlatformId { get; set; }

    /// <summary>Denormalized platform name</summary>
    public string? MeetingPlatformName { get; set; }

    /// <summary>Direct meeting link URL</summary>
    public string? MeetingLink { get; set; }

    /// <summary>Max number of participants for virtual sessions</summary>
    public int? MaxPeople { get; set; }

    // ===== Location & Department =====

    /// <summary>JSON array of department IDs ["dept1","dept2"]</summary>
    public string? DepartmentIds { get; set; }

    /// <summary>JSON array of department names for display</summary>
    public string? DepartmentNames { get; set; }

    /// <summary>JSON array of location IDs ["loc1","loc2"]</summary>
    public string? LocationIds { get; set; }

    /// <summary>JSON array of location names for display</summary>
    public string? LocationNames { get; set; }

    // ===== Assigned Users & Trainers =====

    /// <summary>JSON array of assigned user IDs ["userId1","userId2"]</summary>
    public string? AssignedUserIds { get; set; }

    /// <summary>JSON array of assigned user names for display</summary>
    public string? AssignedUserNames { get; set; }

    /// <summary>JSON array of trainer IDs ["trainerId1","trainerId2"]</summary>
    public string? TrainerIds { get; set; }

    /// <summary>JSON array of trainer names for display</summary>
    public string? TrainerNames { get; set; }

    // ===== Assessment & Certification =====

    /// <summary>Whether an assessment/exam is required after training</summary>
    public bool AssessmentRequired { get; set; }

    /// <summary>FK to Exam entity when AssessmentRequired</summary>
    public Guid? ExamId { get; set; }

    /// <summary>Denormalized exam name</summary>
    public string? ExamName { get; set; }

    /// <summary>Certification validity period (e.g., "1 year", "6 months")</summary>
    public string? CertificationValidity { get; set; }

    // ===== Training Settings =====

    /// <summary>Whether verification is required after completion</summary>
    public bool VerificationRequired { get; set; } = true;

    /// <summary>Allow users to voluntarily enroll</summary>
    public bool AllowVoluntaryEnrollment { get; set; }

    /// <summary>Whether supervisor approval is required for enrollment</summary>
    public bool SupervisorApprovalRequired { get; set; }

    /// <summary>Whether file upload is required from trainees</summary>
    public bool FileUploadRequired { get; set; }

    /// <summary>Show material changes to already-assigned users</summary>
    public bool ShowMaterialChanges { get; set; }

    // ===== Reviewer =====

    /// <summary>User ID of the training reviewer</summary>
    public string? TrainingReviewerId { get; set; }

    /// <summary>Denormalized reviewer name</summary>
    public string? TrainingReviewerName { get; set; }

    // ===== Tags =====

    /// <summary>JSON array of tag strings ["Safety","Annual"]</summary>
    public string? Tags { get; set; }

    // ===== Status & Counts =====

    /// <summary>Current workflow status: Draft, Training created, Pending hod, Pending QA, Under Training, Active, Completed, Inactive</summary>
    public TrainingCatalogueStatus Status { get; set; } = TrainingCatalogueStatus.Draft;

    /// <summary>Number of users currently enrolled</summary>
    public int EnrolledCount { get; set; }

    /// <summary>Number of users who completed the training</summary>
    public int CompletedCount { get; set; }

    /// <summary>Number of prerequisite trainings (required)</summary>
    public int PrerequisitesRequiredCount { get; set; }

    /// <summary>Number of prerequisite trainings (optional)</summary>
    public int PrerequisitesOptionalCount { get; set; }

    /// <summary>Number of training materials attached</summary>
    public int MaterialsCount { get; set; }

    /// <summary>Display order for listing</summary>
    public int DisplayOrder { get; set; }

    /// <summary>Whether the training is currently active</summary>
    public bool IsActive { get; set; } = true;

    // ===== Archive / E-Signature =====

    /// <summary>Blob storage path of the e-signature image uploaded when archiving</summary>
    public string? ArchiveSignatureUrl { get; set; }

    /// <summary>Optional remarks entered when archiving</summary>
    public string? ArchiveRemarks { get; set; }

    /// <summary>User ID who performed the archive action</summary>
    public string? ArchivedBy { get; set; }

    /// <summary>Timestamp when the training was archived</summary>
    public DateTime? ArchivedAt { get; set; }

    // ===== Navigation Properties =====
    // Note: CategoryId, ExamId, ExternalClientId, MeetingPlatformId are stored as plain Guid? columns (no FK constraints)

    public virtual ICollection<TrainingCataloguePrerequisite> Prerequisites { get; set; } = new List<TrainingCataloguePrerequisite>();
    public virtual ICollection<TrainingCatalogueMaterial> Materials { get; set; } = new List<TrainingCatalogueMaterial>();
    public virtual ICollection<CurriculumTraining> CurriculumTrainings { get; set; } = new List<CurriculumTraining>();
}
