using QcMetric.Training.Domain.Common;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Polymorphic user-mapping table for TrainingGroup members, TrainingCatalogue trainers, verifiers, etc.
/// Uses EntityId/EntityCode/EntityType to support multiple parent entity types.
/// </summary>
public class TrainingGroupUser : BaseEntity<Guid>
{
    // ===== Polymorphic Entity Reference =====

    /// <summary>
    /// The ID of the parent entity (TrainingGroup.Id, TrainingCatalogue.Id, etc.)
    /// </summary>
    public Guid EntityId { get; set; }

    /// <summary>
    /// The type of parent entity: "TrainingGroup", "TrainingCatalogue"
    /// </summary>
    public string EntityCode { get; set; } = "TrainingGroup";

    /// <summary>
    /// The role of this user mapping: "Member", "Trainer", "TrainingVerifier"
    /// </summary>
    public string EntityType { get; set; } = "Member";

    // ===== Legacy FK (kept for backward compatibility with TrainingGroup navigation) =====

    /// <summary>
    /// Foreign key to TrainingGroup (nullable – only set when EntityCode == "TrainingGroup")
    /// </summary>
    public Guid? TrainingGroupId { get; set; }

    // ===== User Information =====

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

    // ===== Location / Department / Role Context =====

    /// <summary>
    /// The location ID this user is associated with in context
    /// </summary>
    public string? LocationId { get; set; }

    /// <summary>
    /// The location name (denormalized for display)
    /// </summary>
    public string? LocationName { get; set; }

    /// <summary>
    /// The department ID this user is associated with in context
    /// </summary>
    public string? DepartmentId { get; set; }

    /// <summary>
    /// The department name (denormalized for display)
    /// </summary>
    public string? DepartmentName { get; set; }

    /// <summary>
    /// The role ID this user is associated with in context
    /// </summary>
    public string? RoleId { get; set; }

    /// <summary>
    /// The role name (denormalized for display)
    /// </summary>
    public string? RoleName { get; set; }

    // ===== Navigation Properties =====

    /// <summary>
    /// Navigation property to the parent TrainingGroup (only when EntityCode == "TrainingGroup")
    /// </summary>
    public TrainingGroup? TrainingGroup { get; set; }
}
