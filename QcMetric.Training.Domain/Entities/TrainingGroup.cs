using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Training Group entity - For managing training user groups
/// </summary>
public class TrainingGroup : BaseEntity<Guid>
{
    /// <summary>
    /// Group code (e.g., GRP-001, GRP-002) - Auto-generated
    /// </summary>
    public string GroupCode { get; set; } = string.Empty;

    /// <summary>
    /// Group name
    /// </summary>
    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Group type: Department, Role, Project, Location, Custom
    /// </summary>
    public string GroupType { get; set; } = "Custom";

    /// <summary>
    /// Group description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Number of members in the group
    /// </summary>
    public int NumberOfMembers { get; set; } = 0;

    /// <summary>
    /// Status: Active, Inactive
    /// </summary>
    public string Status { get; set; } = "Active";

    /// <summary>
    /// Version of the group
    /// </summary>
    public string Version { get; set; } = "1.0";

    /// <summary>
    /// Number of trainings assigned to this group
    /// </summary>
    public int TrainingsAssigned { get; set; } = 0;

    /// <summary>
    /// Whether the group was auto-created by the system
    /// </summary>
    public bool AutoCreated { get; set; } = false;

    /// <summary>
    /// Linked entity (Department name, Role name, etc.)
    /// </summary>
    public string? LinkedEntity { get; set; }

    /// <summary>
    /// Linked entity ID (Department ID, Role ID, etc.)
    /// </summary>
    public string? LinkedEntityId { get; set; }

    /// <summary>
    /// Selected location IDs for location-based groups (JSON array)
    /// </summary>
    public string? SelectedLocationIds { get; set; }

    /// <summary>
    /// User IDs in this group (JSON array)
    /// </summary>
    public string? MemberUserIds { get; set; }

    /// <summary>
    /// Department IDs for department-based groups (JSON array)
    /// </summary>
    public string? DepartmentIds { get; set; }

    /// <summary>
    /// Role IDs for role-based groups (JSON array)
    /// </summary>
    public string? RoleIds { get; set; }

    /// <summary>
    /// Display order for sorting
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Is the group active
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Number of completed trainings
    /// </summary>
    public int CompletedCount { get; set; } = 0;

    /// <summary>
    /// Number of in-progress trainings
    /// </summary>
    public int InProgressCount { get; set; } = 0;

    /// <summary>
    /// Number of pending trainings
    /// </summary>
    public int PendingCount { get; set; } = 0;

    /// <summary>
    /// Navigation property: users belonging to this group
    /// </summary>
    public ICollection<TrainingGroupUser> GroupUsers { get; set; } = new List<TrainingGroupUser>();

    /// <summary>
    /// Navigation property: condition rows for condition-based groups
    /// </summary>
    public ICollection<TrainingGroupCondition> GroupConditions { get; set; } = new List<TrainingGroupCondition>();
}
