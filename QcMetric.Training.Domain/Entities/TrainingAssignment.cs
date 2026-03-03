using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Records EVERY act of assigning a Training Course or Curriculum
/// to any level (Individual / Group / Department / Role / Plant / Organization).
/// Auto-resolves to individual user records (UserTrainingRecord) upon insert.
/// </summary>
public class TrainingAssignment : BaseEntity<Guid>
{
    // ===== Assignment Level =====

    /// <summary>What type of entity is this assigned to: Individual, Group, Department, Role, Plant, Organization</summary>
    public string AssignmentLevel { get; set; } = "Individual";

    // ===== Training Reference =====

    /// <summary>What is being assigned: Training, Curriculum, or Exam</summary>
    public string TrainingType { get; set; } = "Training";

    /// <summary>The ID of the training entity (Course/Curriculum/Exam) based on TrainingType</summary>
    public Guid? TypeId { get; set; }

    // ===== Target Entity FKs (only ONE populated based on AssignmentLevel) =====

    /// <summary>FK to User (when AssignmentLevel = "Individual") - string from Auth service</summary>
    public string? AssignedToUserId { get; set; }

    /// <summary>FK to TrainingGroup (when AssignmentLevel = "Group")</summary>
    public Guid? AssignedToGroupId { get; set; }

    /// <summary>FK to Department (when AssignmentLevel = "Department")</summary>
    public string? AssignedToDepartmentId { get; set; }

    /// <summary>FK to Role (when AssignmentLevel = "Role")</summary>
    public string? AssignedToRoleId { get; set; }

    /// <summary>FK to Plant (when AssignmentLevel = "Plant")</summary>
    public string? AssignedToPlantId { get; set; }

    /// <summary>FK to Organization (when AssignmentLevel = "Organization")</summary>
    public string? AssignedToOrganizationId { get; set; }

    // ===== Validity =====

    /// <summary>Validity period in days (NULL = Unlimited)</summary>
    public int? ValidityDays { get; set; }

    /// <summary>When the validity window starts (default: AssignedDate)</summary>
    public DateTime? ValidityFromDate { get; set; }

    /// <summary>Deadline to complete the training</summary>
    public DateTime? DueDate { get; set; }

    // ===== Priority =====

    /// <summary>Priority: Low, Normal, High, Critical</summary>
    public string Priority { get; set; } = "Normal";

    // ===== Versioning =====

    /// <summary>Version number (increments on each change)</summary>
    public int VersionNumber { get; set; } = 1;

    /// <summary>Whether this assignment is currently active</summary>
    public bool IsActive { get; set; } = true;

    // ===== Audit =====

    /// <summary>User who created the assignment (from Auth service)</summary>
    public string AssignedByUserId { get; set; } = string.Empty;

    /// <summary>Date when training was assigned</summary>
    public DateTime AssignedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Additional remarks/notes</summary>
    public string? Remarks { get; set; }

    // ===== Navigation Properties =====

    /// <summary>Version history for audit trail</summary>
    public ICollection<TrainingAssignmentVersion>? Versions { get; set; }

    /// <summary>Assignment map entries linking to user training records</summary>
    public ICollection<UserTrainingRecordAssignmentMap>? RecordMaps { get; set; }

    /// <summary>Curriculum progress entries (when TrainingType = Curriculum)</summary>
    public ICollection<UserCurriculumProgress>? CurriculumProgressEntries { get; set; }

    /// <summary>Notifications sent for this assignment</summary>
    public ICollection<TrainingNotification>? Notifications { get; set; }
}
