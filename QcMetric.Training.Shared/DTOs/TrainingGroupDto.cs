namespace QcMetric.Training.Shared.DTOs;

/// <summary>
/// Condition DTO for condition-based training groups
/// </summary>
public class GroupConditionDto
{
    public string Field { get; set; } = string.Empty;
    public string Operator { get; set; } = "is equal to";
    public string Value { get; set; } = string.Empty;
    public string ValueId { get; set; } = string.Empty;
    public string Logic { get; set; } = "And";
}

/// <summary>
/// Training Group DTO
/// </summary>
public class TrainingGroupDto
{
    public Guid Id { get; set; }
    public string GroupCode { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string GroupType { get; set; } = "Custom";
    public string? Description { get; set; }
    public int NumberOfMembers { get; set; } = 0;
    public string Status { get; set; } = "Active";
    public string Version { get; set; } = "1.0";
    public int TrainingsAssigned { get; set; } = 0;
    public bool AutoCreated { get; set; } = false;
    public string? LinkedEntity { get; set; }
    public string? LinkedEntityId { get; set; }
    public List<string>? SelectedLocationIds { get; set; }
    public List<string>? MemberUserIds { get; set; }
    public List<string>? DepartmentIds { get; set; }
    public List<string>? RoleIds { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public int CompletedCount { get; set; } = 0;
    public int InProgressCount { get; set; } = 0;
    public int PendingCount { get; set; } = 0;
    public Guid TenantId { get; set; }
    public Guid? PlantLocationId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    // Related data
    public List<GroupConditionDto>? Conditions { get; set; }
    public List<GroupMemberDto>? Members { get; set; }
    public List<TrainingGroupUserDto>? GroupUsers { get; set; }
    public CompletionStatsDto? CompletionStats { get; set; }
}

/// <summary>
/// Training Group User DTO - represents a user in the junction table
/// </summary>
public class TrainingGroupUserDto
{
    public Guid Id { get; set; }
    public Guid? TrainingGroupId { get; set; }
    public Guid EntityId { get; set; }
    public string EntityCode { get; set; } = "TrainingGroup";
    public string EntityType { get; set; } = "Member";
    public string UserId { get; set; } = string.Empty;
    public string? UserName { get; set; }
    public string? Email { get; set; }
    public string? LocationId { get; set; }
    public string? LocationName { get; set; }
    public string? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string? RoleId { get; set; }
    public string? RoleName { get; set; }
}

/// <summary>
/// Group Member DTO
/// </summary>
public class GroupMemberDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

/// <summary>
/// Completion Statistics DTO
/// </summary>
public class CompletionStatsDto
{
    public int Completed { get; set; }
    public int InProgress { get; set; }
    public int Pending { get; set; }
}

/// <summary>
/// Training Group Statistics DTO
/// </summary>
public class TrainingGroupStatsDto
{
    public int TotalGroups { get; set; }
    public int ActiveGroups { get; set; }
    public int InactiveGroups { get; set; }
    public int TotalMembers { get; set; }
    public int TrainingsAssigned { get; set; }
}
