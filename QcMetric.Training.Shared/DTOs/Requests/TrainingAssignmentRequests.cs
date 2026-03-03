using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request to create a training assignment.
/// Assigns a Course or Curriculum to a target entity (Individual/Group/Department/Role/Plant/Organization).
/// </summary>
public class CreateTrainingAssignmentRequest
{
    /// <summary>Assignment level: Individual, Group, Department, Role, Plant, Organization</summary>
    [Required]
    public string AssignmentLevel { get; set; } = "Individual";

    /// <summary>Training type: Training, Curriculum, or Exam</summary>
    [Required]
    public string TrainingType { get; set; } = "Training";

    /// <summary>The ID of the training entity (Course/Curriculum/Exam) based on TrainingType</summary>
    [Required]
    public Guid TypeId { get; set; }

    // ===== Target Entity (only ONE set based on AssignmentLevel) =====

    /// <summary>User ID (when AssignmentLevel = "Individual")</summary>
    public string? AssignedToUserId { get; set; }

    /// <summary>Training group ID (when AssignmentLevel = "Group")</summary>
    public Guid? AssignedToGroupId { get; set; }

    /// <summary>Department ID (when AssignmentLevel = "Department")</summary>
    public string? AssignedToDepartmentId { get; set; }

    /// <summary>Role ID (when AssignmentLevel = "Role")</summary>
    public string? AssignedToRoleId { get; set; }

    /// <summary>Plant ID (when AssignmentLevel = "Plant")</summary>
    public string? AssignedToPlantId { get; set; }

    /// <summary>Organization ID (when AssignmentLevel = "Organization")</summary>
    public string? AssignedToOrganizationId { get; set; }

    // ===== Validity =====

    /// <summary>Validity period in days (NULL = Unlimited)</summary>
    public int? ValidityDays { get; set; }

    /// <summary>When the validity window starts (defaults to AssignedDate)</summary>
    public DateTime? ValidityFromDate { get; set; }

    /// <summary>Deadline for completion</summary>
    public DateTime? DueDate { get; set; }

    // ===== Priority & Notes =====

    /// <summary>Priority: Low, Normal, High, Critical</summary>
    public string Priority { get; set; } = "Normal";

    /// <summary>Additional remarks or notes</summary>
    public string? Remarks { get; set; }
}

/// <summary>
/// Batch create request: assign one training to multiple targets at once
/// </summary>
public class BatchCreateTrainingAssignmentRequest
{
    /// <summary>Training type: Training, Curriculum, or Exam</summary>
    [Required]
    public string TrainingType { get; set; } = "Training";

    /// <summary>The ID of the training entity (Course/Curriculum/Exam) based on TrainingType</summary>
    [Required]
    public Guid TypeId { get; set; }

    /// <summary>List of individual assignment targets</summary>
    [Required]
    [MinLength(1, ErrorMessage = "At least one assignment target is required")]
    public List<AssignmentTargetInput> Targets { get; set; } = new();

    // ===== Shared settings =====

    /// <summary>Validity period in days (NULL = Unlimited)</summary>
    public int? ValidityDays { get; set; }

    /// <summary>When the validity window starts</summary>
    public DateTime? ValidityFromDate { get; set; }

    /// <summary>Deadline for completion</summary>
    public DateTime? DueDate { get; set; }

    /// <summary>Priority: Low, Normal, High, Critical</summary>
    public string Priority { get; set; } = "Normal";

    /// <summary>Additional remarks</summary>
    public string? Remarks { get; set; }
}

/// <summary>
/// A single target within a batch assignment request
/// </summary>
public class AssignmentTargetInput
{
    /// <summary>Assignment level: Individual, Group, Department, Role, Plant, Organization</summary>
    [Required]
    public string AssignmentLevel { get; set; } = "Individual";

    /// <summary>User ID (when AssignmentLevel = "Individual")</summary>
    public string? AssignedToUserId { get; set; }

    /// <summary>Group ID (when AssignmentLevel = "Group")</summary>
    public Guid? AssignedToGroupId { get; set; }

    /// <summary>Department ID (when AssignmentLevel = "Department")</summary>
    public string? AssignedToDepartmentId { get; set; }

    /// <summary>Role ID (when AssignmentLevel = "Role")</summary>
    public string? AssignedToRoleId { get; set; }

    /// <summary>Plant ID (when AssignmentLevel = "Plant")</summary>
    public string? AssignedToPlantId { get; set; }

    /// <summary>Organization ID (when AssignmentLevel = "Organization")</summary>
    public string? AssignedToOrganizationId { get; set; }
}

/// <summary>
/// Update an existing training assignment
/// </summary>
public class UpdateTrainingAssignmentRequest
{
    /// <summary>Due date update</summary>
    public DateTime? DueDate { get; set; }

    /// <summary>Validity days update</summary>
    public int? ValidityDays { get; set; }

    /// <summary>Validity from date update</summary>
    public DateTime? ValidityFromDate { get; set; }

    /// <summary>Priority update: Low, Normal, High, Critical</summary>
    public string? Priority { get; set; }

    /// <summary>Remarks update</summary>
    public string? Remarks { get; set; }

    /// <summary>Whether the assignment is active</summary>
    public bool? IsActive { get; set; }

    /// <summary>Reason for the change (stored in version history)</summary>
    public string? ChangeReason { get; set; }
}

/// <summary>
/// Deactivate/Reactivate an assignment
/// </summary>
public class ToggleAssignmentActiveRequest
{
    /// <summary>Whether to activate (true) or deactivate (false)</summary>
    [Required]
    public bool IsActive { get; set; }

    /// <summary>Reason for the change</summary>
    [Required]
    [StringLength(500)]
    public string Reason { get; set; } = string.Empty;
}
