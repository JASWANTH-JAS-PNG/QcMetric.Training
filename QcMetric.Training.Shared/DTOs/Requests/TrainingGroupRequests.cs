using System.ComponentModel.DataAnnotations;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// A single condition row for condition-based groups
/// </summary>
public class GroupConditionInput
{
    public string Field { get; set; } = string.Empty;
    public string Operator { get; set; } = "is equal to";
    public string Value { get; set; } = string.Empty;
    public string ValueId { get; set; } = string.Empty;
    public string Logic { get; set; } = "And";
}

/// <summary>
/// Group user input for create/update requests
/// </summary>
public class GroupUserInput
{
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
/// Request to create a new training group
/// </summary>
public class CreateTrainingGroupRequest
{
    [Required]
    [StringLength(100)]
    public string GroupName { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string GroupType { get; set; } = "Custom";
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [StringLength(20)]
    public string Version { get; set; } = "1.0";
    
    public bool AutoCreated { get; set; } = false;
    
    [StringLength(100)]
    public string? LinkedEntity { get; set; }
    
    [StringLength(100)]
    public string? LinkedEntityId { get; set; }
    
    public List<string>? SelectedLocationIds { get; set; }
    
    public List<string>? MemberUserIds { get; set; }
    
    public List<string>? DepartmentIds { get; set; }
    
    public List<string>? RoleIds { get; set; }

    /// <summary>
    /// Structured group users with location/department/role metadata
    /// </summary>
    public List<GroupUserInput>? GroupUsers { get; set; }

    /// <summary>
    /// Conditions for condition-based groups
    /// </summary>
    public List<GroupConditionInput>? Conditions { get; set; }
    
    public int DisplayOrder { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    [StringLength(20)]
    public string Status { get; set; } = "Active";
}

/// <summary>
/// Request to update an existing training group
/// </summary>
public class UpdateTrainingGroupRequest
{
    [Required]
    public Guid Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string GroupName { get; set; } = string.Empty;
    
    [Required]
    [StringLength(50)]
    public string GroupType { get; set; } = "Custom";
    
    [StringLength(1000)]
    public string? Description { get; set; }
    
    [StringLength(20)]
    public string Version { get; set; } = "1.0";
    
    [StringLength(100)]
    public string? LinkedEntity { get; set; }
    
    [StringLength(100)]
    public string? LinkedEntityId { get; set; }
    
    public List<string>? SelectedLocationIds { get; set; }
    
    public List<string>? MemberUserIds { get; set; }
    
    public List<string>? DepartmentIds { get; set; }
    
    public List<string>? RoleIds { get; set; }

    /// <summary>
    /// Structured group users with location/department/role metadata
    /// </summary>
    public List<GroupUserInput>? GroupUsers { get; set; }

    /// <summary>
    /// Conditions for condition-based groups
    /// </summary>
    public List<GroupConditionInput>? Conditions { get; set; }
    
    public int DisplayOrder { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    [StringLength(20)]
    public string Status { get; set; } = "Active";
}

/// <summary>
/// Request to assign users to a training group
/// </summary>
public class AssignUsersToGroupRequest
{
    [Required]
    public Guid GroupId { get; set; }
    
    [Required]
    public List<string> UserIds { get; set; } = new();
}

/// <summary>
/// Request to remove users from a training group
/// </summary>
public class RemoveUsersFromGroupRequest
{
    [Required]
    public Guid GroupId { get; set; }
    
    [Required]
    public List<string> UserIds { get; set; } = new();
}

/// <summary>
/// Request to sync group members from Users API
/// </summary>
public class SyncGroupMembersRequest
{
    [Required]
    public Guid GroupId { get; set; }
    
    public bool ForceSync { get; set; } = false;
}
