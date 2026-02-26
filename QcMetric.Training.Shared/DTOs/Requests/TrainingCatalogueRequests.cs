using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

// ========================================
// Prerequisite Input
// ========================================
public class TrainingPrerequisiteInput
{
    public Guid? PrerequisiteTrainingId { get; set; }

    [StringLength(200)]
    public string? PrerequisiteTitle { get; set; }

    [StringLength(50)]
    public string? PrerequisiteCode { get; set; }

    public bool IsRequired { get; set; } = true;
    public int DisplayOrder { get; set; }
}

// ========================================
// Material Input
// ========================================
public class TrainingMaterialInput
{
    [Required]
    [StringLength(500)]
    public string FileName { get; set; } = string.Empty;

    public long FileSize { get; set; }

    [StringLength(100)]
    public string? FileType { get; set; }

    [StringLength(100)]
    public string? MaterialCategory { get; set; }

    [StringLength(1000)]
    public string? StorageUrl { get; set; }

    [StringLength(20)]
    public string? MandatoryOption { get; set; }

    public int DisplayOrder { get; set; }
}

// ========================================
// Create Training Catalogue Request
// ========================================
public class CreateTrainingCatalogueRequest
{
    // Basic Info
    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(15, MinimumLength = 3)]
    public string? Code { get; set; }

    [StringLength(20)]
    public string TrainingSpecification { get; set; } = "General";

    public Guid? ExternalClientId { get; set; }

    [StringLength(200)]
    public string? ExternalClientName { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(1000)]
    public string? Instructions { get; set; }

    // Classification
    public Guid? CategoryId { get; set; }

    [StringLength(200)]
    public string? CategoryName { get; set; }

    [StringLength(1000)]
    public string? SubCategories { get; set; }

    [Required]
    [StringLength(50)]
    public string TrainingType { get; set; } = "Mandatory";

    [Required]
    [StringLength(50)]
    public string DeliveryMode { get; set; } = "Instructor-led";

    // Duration
    public int? DurationValue { get; set; }

    [StringLength(20)]
    public string? DurationUnit { get; set; } = "hours";

    public int? MinimumTimeValue { get; set; }

    [StringLength(20)]
    public string? MinimumTimeUnit { get; set; }

    public int? DueDays { get; set; }
    public int? RetrainingDays { get; set; }

    // Virtual Training
    public Guid? MeetingPlatformId { get; set; }

    [StringLength(200)]
    public string? MeetingPlatformName { get; set; }

    [StringLength(500)]
    public string? MeetingLink { get; set; }

    public int? MaxPeople { get; set; }

    // Department & Location (JSON arrays)
    public List<string>? DepartmentIds { get; set; }
    public List<string>? DepartmentNames { get; set; }
    public List<string>? LocationIds { get; set; }
    public List<string>? LocationNames { get; set; }

    // Assigned Users & Trainers
    public List<string>? AssignedUserIds { get; set; }
    public List<string>? AssignedUserNames { get; set; }
    public List<string>? TrainerIds { get; set; }
    public List<string>? TrainerNames { get; set; }

    // Assessment
    public bool AssessmentRequired { get; set; }
    public Guid? ExamId { get; set; }

    [StringLength(200)]
    public string? ExamName { get; set; }

    [StringLength(50)]
    public string? CertificationValidity { get; set; }

    // Settings
    public bool VerificationRequired { get; set; } = true;
    public bool AllowVoluntaryEnrollment { get; set; }
    public bool SupervisorApprovalRequired { get; set; }
    public bool FileUploadRequired { get; set; }
    public bool ShowMaterialChanges { get; set; }

    // Reviewer
    [StringLength(100)]
    public string? TrainingReviewerId { get; set; }

    [StringLength(200)]
    public string? TrainingReviewerName { get; set; }

    // Tags (JSON array)
    public List<string>? Tags { get; set; }

    // Status (Draft or TrainingCreated)
    [StringLength(30)]
    public string Status { get; set; } = "Draft";

    // Trainer & Verifier Users (stored in TrainingGroupUsers table)
    public List<GroupUserInput>? TrainerUsers { get; set; }
    public List<GroupUserInput>? VerifierUsers { get; set; }

    // Child collections
    public List<TrainingPrerequisiteInput>? Prerequisites { get; set; }
    public List<TrainingMaterialInput>? Materials { get; set; }
}

// ========================================
// Update Training Catalogue Request
// ========================================
public class UpdateTrainingCatalogueRequest
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(15, MinimumLength = 3)]
    public string? Code { get; set; }

    [StringLength(20)]
    public string TrainingSpecification { get; set; } = "General";

    public Guid? ExternalClientId { get; set; }

    [StringLength(200)]
    public string? ExternalClientName { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(1000)]
    public string? Instructions { get; set; }

    [StringLength(20)]
    public string? Version { get; set; }

    // Classification
    public Guid? CategoryId { get; set; }

    [StringLength(200)]
    public string? CategoryName { get; set; }

    [StringLength(1000)]
    public string? SubCategories { get; set; }

    [Required]
    [StringLength(50)]
    public string TrainingType { get; set; } = "Mandatory";

    [Required]
    [StringLength(50)]
    public string DeliveryMode { get; set; } = "Instructor-led";

    // Duration
    public int? DurationValue { get; set; }

    [StringLength(20)]
    public string? DurationUnit { get; set; }

    public int? MinimumTimeValue { get; set; }

    [StringLength(20)]
    public string? MinimumTimeUnit { get; set; }

    public int? DueDays { get; set; }
    public int? RetrainingDays { get; set; }

    // Virtual Training
    public Guid? MeetingPlatformId { get; set; }

    [StringLength(200)]
    public string? MeetingPlatformName { get; set; }

    [StringLength(500)]
    public string? MeetingLink { get; set; }

    public int? MaxPeople { get; set; }

    // Department & Location
    public List<string>? DepartmentIds { get; set; }
    public List<string>? DepartmentNames { get; set; }
    public List<string>? LocationIds { get; set; }
    public List<string>? LocationNames { get; set; }

    // Assigned Users & Trainers
    public List<string>? AssignedUserIds { get; set; }
    public List<string>? AssignedUserNames { get; set; }
    public List<string>? TrainerIds { get; set; }
    public List<string>? TrainerNames { get; set; }

    // Assessment
    public bool AssessmentRequired { get; set; }
    public Guid? ExamId { get; set; }

    [StringLength(200)]
    public string? ExamName { get; set; }

    [StringLength(50)]
    public string? CertificationValidity { get; set; }

    // Settings
    public bool VerificationRequired { get; set; }
    public bool AllowVoluntaryEnrollment { get; set; }
    public bool SupervisorApprovalRequired { get; set; }
    public bool FileUploadRequired { get; set; }
    public bool ShowMaterialChanges { get; set; }

    // Reviewer
    [StringLength(100)]
    public string? TrainingReviewerId { get; set; }

    [StringLength(200)]
    public string? TrainingReviewerName { get; set; }

    // Tags
    public List<string>? Tags { get; set; }

    // Status
    [StringLength(30)]
    public string? Status { get; set; }

    public bool IsActive { get; set; } = true;

    // Trainer & Verifier Users (stored in TrainingGroupUsers table)
    public List<GroupUserInput>? TrainerUsers { get; set; }
    public List<GroupUserInput>? VerifierUsers { get; set; }

    // Child collections (full replace)
    public List<TrainingPrerequisiteInput>? Prerequisites { get; set; }
    public List<TrainingMaterialInput>? Materials { get; set; }
}

// ========================================
// Update Status Request
// ========================================
public class UpdateTrainingCatalogueStatusRequest
{
    [Required]
    [StringLength(30)]
    public string Status { get; set; } = string.Empty;

    /// <summary>Blob storage path of the e-signature (required when archiving)</summary>
    [StringLength(500)]
    public string? SignatureStorageUrl { get; set; }

    /// <summary>Optional remarks when archiving</summary>
    [StringLength(500)]
    public string? Remarks { get; set; }
}
