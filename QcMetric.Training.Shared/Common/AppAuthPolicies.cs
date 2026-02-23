using QcMetric.Platform.Security.Constants;
using QcMetric.Platform.Security.Models;

namespace QcMetric.Training.Shared.Common;

/// <summary>
/// Application-specific authorization policies that extend platform policies.
/// Inherits all policies from QcMetric.Platform.Security.Constants.AuthPolicies
/// and adds service-specific policies with PolicyDefinition attributes.
/// 
/// Usage in controllers:
/// - Use AppAuthPolicies for all policies (platform + app-specific)
/// - Example: [Authorize(Policy = AppAuthPolicies.ProductView)]
/// - Example: [Authorize(Policy = AppAuthPolicies.CategoryView)]
/// </summary>
public class AppAuthPolicies : AuthPolicies
{
    // ============================================================================
    // INHERITED PLATFORM POLICIES (from QcMetric.Platform.Security.Constants.AuthPolicies)
    // ============================================================================
    // Available: DocumentView, DocumentCreate, DocumentUpdate, DocumentDelete, DocumentAdmin
    // Available: DeviationView, DeviationCreate, DeviationUpdate, DeviationDelete
    // ============================================================================

    // ============================================================================
    // PRODUCT POLICIES
    // ============================================================================

    /// <summary>
    /// Requires product view permission
    /// </summary>
    [PolicyDefinition(PermissionCombineMode.RequireAny, "Product.View", "Product.Read")]
    public const string ProductView = "Require:Product.View";

    /// <summary>
    /// Requires product creation permission
    /// </summary>
    [PolicyDefinition(PermissionCombineMode.RequireAll, "Product.Create")]
    public const string ProductCreate = "Require:Product.Create";

    /// <summary>
    /// Requires product update permission
    /// </summary>
    [PolicyDefinition(PermissionCombineMode.RequireAll, "Product.Update")]
    public const string ProductUpdate = "Require:Product.Update";

    /// <summary>
    /// Requires product deletion permission
    /// </summary>
    [PolicyDefinition(PermissionCombineMode.RequireAll, "Product.Delete")]
    public const string ProductDelete = "Require:Product.Delete";

    /// <summary>
    /// Requires full product management permission
    /// </summary>
    [PolicyDefinition(PermissionCombineMode.RequireAll, "Product.Manage")]
    public const string ProductManage = "Require:Product.Manage";

    // ============================================================================
    // CATEGORY POLICIES
    // ============================================================================

    /// <summary>
    /// Requires category view permission
    /// </summary>
    [PolicyDefinition(PermissionCombineMode.RequireAny, "Category.View", "Category.Read")]
    public const string CategoryView = "Require:Category.View";

    /// <summary>
    /// Requires category creation permission
    /// </summary>
    [PolicyDefinition(PermissionCombineMode.RequireAll, "Category.Create")]
    public const string CategoryCreate = "Require:Category.Create";

    /// <summary>
    /// Requires category update permission
    /// </summary>
    [PolicyDefinition(PermissionCombineMode.RequireAll, "Category.Update")]
    public const string CategoryUpdate = "Require:Category.Update";

    /// <summary>
    /// Requires category deletion permission
    /// </summary>
    [PolicyDefinition(PermissionCombineMode.RequireAll, "Category.Delete")]
    public const string CategoryDelete = "Require:Category.Delete";

    /// <summary>
    /// Requires full category management permission
    /// </summary>
    [PolicyDefinition(PermissionCombineMode.RequireAll, "Category.Manage")]
    public const string CategoryManage = "Require:Category.Manage";

    // ============================================================================
    // CURRICULUM POLICIES
    // ============================================================================

    /// <summary>Requires curriculum view permission</summary>
    [PolicyDefinition(PermissionCombineMode.RequireAny, "Curriculum.View", "Curriculum.Read")]
    public const string CurriculumView = "Require:Curriculum.View";

    /// <summary>Requires curriculum creation permission</summary>
    [PolicyDefinition(PermissionCombineMode.RequireAll, "Curriculum.Create")]
    public const string CurriculumCreate = "Require:Curriculum.Create";

    /// <summary>Requires curriculum update permission</summary>
    [PolicyDefinition(PermissionCombineMode.RequireAll, "Curriculum.Update")]
    public const string CurriculumUpdate = "Require:Curriculum.Update";

    /// <summary>Requires curriculum deletion permission</summary>
    [PolicyDefinition(PermissionCombineMode.RequireAll, "Curriculum.Delete")]
    public const string CurriculumDelete = "Require:Curriculum.Delete";

    // ============================================================================
    // ADMIN POLICIES
    // ============================================================================

    /// <summary>
    /// Requires admin access permission
    /// </summary>
    [PolicyDefinition(PermissionCombineMode.RequireAll, "Admin.Access")]
    public const string AdminAccess = "Require:Admin.Access";

    /// <summary>
    /// Requires system administrator permission
    /// </summary>
    [PolicyDefinition(PermissionCombineMode.RequireAll, "System.Admin")]
    public const string SystemAdmin = "Require:System.Admin";
}
