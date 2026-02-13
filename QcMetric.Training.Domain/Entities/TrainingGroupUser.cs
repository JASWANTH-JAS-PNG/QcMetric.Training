using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Junction table linking TrainingGroup to its members with their associated metadata.
/// Tracks which users belong to a group, along with their location, department, and role context.
/// </summary>
public class TrainingGroupUser : BaseEntity<Guid>
{
    /// <summary>
    /// Foreign key to TrainingGroup
    /// </summary>
    public Guid TrainingGroupId { get; set; }

    /// <summary>
    /// The user ID (from Auth service)
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// The user's full name (denormalized for display)
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// The user's email (denormalized for display)
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// The location ID this user is associated with in the group context
    /// </summary>
    public string? LocationId { get; set; }

    /// <summary>
    /// The location name (denormalized for display)
    /// </summary>
    public string? LocationName { get; set; }

    /// <summary>
    /// The department ID this user is associated with in the group context
    /// </summary>
    public string? DepartmentId { get; set; }

    /// <summary>
    /// The department name (denormalized for display)
    /// </summary>
    public string? DepartmentName { get; set; }

    /// <summary>
    /// The role ID this user is associated with in the group context
    /// </summary>
    public string? RoleId { get; set; }

    /// <summary>
    /// The role name (denormalized for display)
    /// </summary>
    public string? RoleName { get; set; }

    /// <summary>
    /// Navigation property to the parent TrainingGroup
    /// </summary>
    public TrainingGroup TrainingGroup { get; set; } = null!;
}
