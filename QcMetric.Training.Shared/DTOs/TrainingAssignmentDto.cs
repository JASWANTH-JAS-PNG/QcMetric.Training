namespace QcMetric.Training.Shared.DTOs;

/// <summary>
/// DTO for TrainingAssignment entity - matches the SQL schema design
/// </summary>
public class TrainingAssignmentDto
{
    public Guid Id { get; set; }

    // Assignment Level
    public string AssignmentLevel { get; set; } = "Individual";

    // Training reference
    public string TrainingType { get; set; } = "Training";
    public Guid? TypeId { get; set; }

    // Denormalized training info (resolved at read time)
    public string? TrainingTitle { get; set; }
    public string? TrainingCode { get; set; }

    // Target entity FKs (only one populated based on AssignmentLevel)
    public string? AssignedToUserId { get; set; }
    public Guid? AssignedToGroupId { get; set; }
    public string? AssignedToDepartmentId { get; set; }
    public string? AssignedToRoleId { get; set; }
    public string? AssignedToPlantId { get; set; }
    public string? AssignedToOrganizationId { get; set; }

    // Denormalized target info (resolved at read time)
    public string? AssignedToName { get; set; }

    // Validity
    public int? ValidityDays { get; set; }
    public DateTime? ValidityFromDate { get; set; }
    public DateTime? DueDate { get; set; }

    // Priority & status
    public string Priority { get; set; } = "Normal";
    public int VersionNumber { get; set; } = 1;
    public bool IsActive { get; set; } = true;

    // Audit
    public string AssignedByUserId { get; set; } = string.Empty;
    public DateTime AssignedDate { get; set; }
    public string? Remarks { get; set; }

    // Base audit
    public string TenantId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    // Resolved user training records count (for summary)
    public int? ResolvedUserCount { get; set; }
}

/// <summary>
/// Summary DTO: groups assignments by training, showing per-training stats
/// </summary>
public class TrainingAssignmentSummaryDto
{
    public Guid? TypeId { get; set; }
    public string? TrainingTitle { get; set; }
    public string? TrainingCode { get; set; }
    public string TrainingType { get; set; } = "Training";

    public int TotalAssignments { get; set; }
    public int TotalResolvedUsers { get; set; }
    public int Assigned { get; set; }
    public int InProgress { get; set; }
    public int Completed { get; set; }
    public int Overdue { get; set; }
    public int Expired { get; set; }

    public DateTime? EarliestAssignedDate { get; set; }
    public DateTime? LatestDueDate { get; set; }

    public List<TrainingAssignmentDto> Assignments { get; set; } = new();
}

/// <summary>
/// Stats DTO for the assignment tracker dashboard
/// </summary>
public class TrainingAssignmentStatsDto
{
    public int TotalAssignments { get; set; }
    public int ActiveAssignments { get; set; }
    public int InactiveAssignments { get; set; }
    public int CompletedAssignments { get; set; }
    public int OverdueAssignments { get; set; }

    // Breakdown by assignment level
    public int IndividualAssignments { get; set; }
    public int GroupAssignments { get; set; }
    public int DepartmentAssignments { get; set; }
    public int RoleAssignments { get; set; }
    public int PlantAssignments { get; set; }
    public int OrganizationAssignments { get; set; }

    // Breakdown by training type
    public int CourseAssignments { get; set; }
    public int CurriculumAssignments { get; set; }
    public int ExamAssignments { get; set; }

    // Priority breakdown
    public int LowPriority { get; set; }
    public int NormalPriority { get; set; }
    public int HighPriority { get; set; }
    public int CriticalPriority { get; set; }
}
