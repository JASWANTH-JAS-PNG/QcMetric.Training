namespace QcMetric.Training.Infrastructure.Helpers;

/// <summary>
/// Helper to build SQL WHERE clauses for Dapper queries
/// CRITICAL: Dapper does NOT have global query filters like EF Core!
/// You MUST manually apply TenantId, PlantLocationId, and IsDeleted filters
/// </summary>
public static class SqlFilterBuilder
{
    /// <summary>
    /// Build a complete WHERE clause with tenant, plant location, and soft delete filters
    /// </summary>
    /// <param name="tableAlias">Table alias (e.g., "p" for Products)</param>
    /// <param name="includeSoftDeleteFilter">Include IsDeleted = 0 filter</param>
    /// <param name="includeTenantFilter">Include TenantId filter</param>
    /// <param name="includePlantLocationFilter">Include PlantLocationId filter</param>
    /// <param name="tenantId">Tenant ID (required if includeTenantFilter is true)</param>
    /// <param name="PlantLocationId">plant location ID (optional)</param>
    /// <returns>WHERE clause (without the WHERE keyword)</returns>
    public static string BuildWhereClause(
        string tableAlias,
        bool includeSoftDeleteFilter = true,
        bool includeTenantFilter = true,
        bool includePlantLocationFilter = false,
        Guid? tenantId = null,
        Guid? PlantLocationId = null)
    {
        var conditions = new List<string>();

        // Soft Delete Filter
        if (includeSoftDeleteFilter)
        {
            conditions.Add($"{tableAlias}.IsDeleted = 0");
        }

        // Tenant Filter
        if (includeTenantFilter)
        {
            if (tenantId == null || tenantId == Guid.Empty)
            {
                throw new InvalidOperationException("TenantId is required when includeTenantFilter is true");
            }
            conditions.Add($"{tableAlias}.TenantId = @TenantId");
        }

        // plant location Filter
        if (includePlantLocationFilter && PlantLocationId.HasValue)
        {
            conditions.Add($"{tableAlias}.PlantLocationId = @PlantLocationId");
        }

        return string.Join(" AND ", conditions);
    }

    /// <summary>
    /// Build ORDER BY clause
    /// </summary>
    public static string BuildOrderByClause(
        string? sortBy,
        string sortDirection = "asc",
        string defaultSort = "CreatedAt DESC")
    {
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            return defaultSort;
        }

        var direction = sortDirection.ToLower() == "desc" ? "DESC" : "ASC";
        return $"{sortBy} {direction}";
    }

    /// <summary>
    /// Build pagination clause (OFFSET/FETCH)
    /// </summary>
    public static string BuildPaginationClause(int pageIndex, int pageSize)
    {
        var offset = (pageIndex - 1) * pageSize;
        return $"OFFSET {offset} ROWS FETCH NEXT {pageSize} ROWS ONLY";
    }
}
