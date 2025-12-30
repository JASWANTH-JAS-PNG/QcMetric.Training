using System.Data;
using Dapper;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Training.Infrastructure.Data;
using QcMetric.Platform.Security.Context;

namespace QcMetric.Training.Infrastructure.Repositories;

/// <summary>
/// Product repository implementation
/// Commands use EF Core (write operations) - benefits from change tracking
/// Queries use Dapper (read operations) - raw SQL performance, 2-3x faster
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ITenantConnectionResolver _connectionResolver;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<ProductRepository> _logger;

    public ProductRepository(
        ApplicationDbContext context,
        ITenantConnectionResolver connectionResolver,
        ITenantContext tenantContext,
        ILogger<ProductRepository> logger)
    {
        _context = context;
        _connectionResolver = connectionResolver;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    // ========================================
    // COMMANDS (EF Core - Write Operations)
    // ========================================

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        // Set tenant context
        product.TenantId = _tenantContext.TenantId ?? string.Empty;
        product.PlantLocationId = _tenantContext.PlantLocationId ?? string.Empty;
        product.CreatedBy = _tenantContext.UserId ?? "system";
        product.CreatedAt = DateTime.UtcNow;
        product.IsDeleted = false;

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product created: {ProductId}, SKU: {Sku}", product.Id, product.Sku);

        return product;
    }

    public async Task<Product> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        product.UpdatedBy = _tenantContext.UserId ?? "system";
        product.UpdatedAt = DateTime.UtcNow;

        _context.Products.Update(product);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product updated: {ProductId}", product.Id);

        return product;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await GetByIdAsync(id, cancellationToken);
        if (product == null)
        {
            _logger.LogWarning("Product not found for deletion: {ProductId}", id);
            return false;
        }

        // Soft delete
        product.IsDeleted = true;
        product.DeletedAt = DateTime.UtcNow;
        product.DeletedBy = _tenantContext.UserId ?? "system";

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product deleted (soft): {ProductId}", id);

        return true;
    }

    // ========================================
    // QUERIES (Dapper - Read Operations)
    // ========================================

    public async Task<ProductDto?> GetByIdDtoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId ?? string.Empty;
        var PlantLocationId = _tenantContext.PlantLocationId;

        var sql = @"
            SELECT 
                p.Id, p.Name, p.Description, p.Sku, 
                p.CategoryId, c.Name as CategoryName,
                p.UnitPrice, p.CostPrice, p.StockQuantity, p.ReorderLevel,
                p.Status, p.IsTaxable, p.TaxRate, p.ImageUrl, p.Metadata,
                p.CreatedAt, p.CreatedBy, p.UpdatedAt, p.UpdatedBy
            FROM Products p
            LEFT JOIN Categories c ON p.CategoryId = c.Id AND c.IsDeleted = 0
            WHERE p.Id = @Id 
                AND p.TenantId = @TenantId
                AND p.IsDeleted = 0";

        // Add plant location filter if provided
        if (!string.IsNullOrEmpty(PlantLocationId))
        {
            sql += " AND p.PlantLocationId = @PlantLocationId";
        }

        using var connection = await _connectionResolver.CreateConnectionAsync();
        var result = await connection.QueryFirstOrDefaultAsync<ProductDto>(
            sql, 
            new { Id = id, TenantId = tenantId, PlantLocationId = PlantLocationId });

        return result;
    }

    public async Task<List<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId ?? string.Empty;
        var PlantLocationId = _tenantContext.PlantLocationId;

        var sql = @"
            SELECT 
                p.Id, p.Name, p.Description, p.Sku, 
                p.CategoryId, c.Name as CategoryName,
                p.UnitPrice, p.CostPrice, p.StockQuantity, p.ReorderLevel,
                p.Status, p.IsTaxable, p.TaxRate, p.ImageUrl, p.Metadata,
                p.CreatedAt, p.CreatedBy, p.UpdatedAt, p.UpdatedBy
            FROM Products p
            LEFT JOIN Categories c ON p.CategoryId = c.Id AND c.IsDeleted = 0
            WHERE p.TenantId = @TenantId
                AND p.IsDeleted = 0";

        // Add plant location filter if provided
        if (!string.IsNullOrEmpty(PlantLocationId))
        {
            sql += " AND p.PlantLocationId = @PlantLocationId";
        }

        sql += " ORDER BY p.CreatedAt DESC";

        using var connection = await _connectionResolver.CreateConnectionAsync();
        var results = await connection.QueryAsync<ProductDto>(
            sql, 
            new { TenantId = tenantId, PlantLocationId = PlantLocationId });

        return results.ToList();
    }

    public async Task<(List<ProductDto> Products, int TotalCount)> GetPaginatedAsync(
        int pageIndex, 
        int pageSize, 
        string? searchTerm = null,
        string? sortBy = null,
        string sortDirection = "asc",
        CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId ?? string.Empty;
        var PlantLocationId = _tenantContext.PlantLocationId;

        // Base WHERE clause
        var whereClause = "p.TenantId = @TenantId AND p.IsDeleted = 0";
        
        if (!string.IsNullOrEmpty(PlantLocationId))
        {
            whereClause += " AND p.PlantLocationId = @PlantLocationId";
        }

        // Search filter
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            whereClause += " AND (p.Name LIKE @SearchTerm OR p.Sku LIKE @SearchTerm OR p.Description LIKE @SearchTerm)";
        }

        // Sorting
        var orderByClause = sortBy?.ToLower() switch
        {
            "name" => $"p.Name {sortDirection}",
            "sku" => $"p.Sku {sortDirection}",
            "price" => $"p.UnitPrice {sortDirection}",
            "stock" => $"p.StockQuantity {sortDirection}",
            "createdat" => $"p.CreatedAt {sortDirection}",
            _ => "p.CreatedAt DESC"
        };

        // Count query
        var countSql = $@"
            SELECT COUNT(*)
            FROM Products p
            WHERE {whereClause}";

        // Data query
        var dataSql = $@"
            SELECT 
                p.Id, p.Name, p.Description, p.Sku, 
                p.CategoryId, c.Name as CategoryName,
                p.UnitPrice, p.CostPrice, p.StockQuantity, p.ReorderLevel,
                p.Status, p.IsTaxable, p.TaxRate, p.ImageUrl, p.Metadata,
                p.CreatedAt, p.CreatedBy, p.UpdatedAt, p.UpdatedBy
            FROM Products p
            LEFT JOIN Categories c ON p.CategoryId = c.Id AND c.IsDeleted = 0
            WHERE {whereClause}
            ORDER BY {orderByClause}
            OFFSET @Offset ROWS
            FETCH NEXT @PageSize ROWS ONLY";

        var parameters = new
        {
            TenantId = tenantId,
            PlantLocationId = PlantLocationId,
            SearchTerm = $"%{searchTerm}%",
            Offset = (pageIndex - 1) * pageSize,
            PageSize = pageSize
        };

        using var connection = await _connectionResolver.CreateConnectionAsync();
        
        // Execute both queries
        var totalCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);
        var products = await connection.QueryAsync<ProductDto>(dataSql, parameters);

        _logger.LogDebug("Retrieved {Count} products (Page {PageIndex}, Total {TotalCount})", 
            products.Count(), pageIndex, totalCount);

        return (products.ToList(), totalCount);
    }
}

