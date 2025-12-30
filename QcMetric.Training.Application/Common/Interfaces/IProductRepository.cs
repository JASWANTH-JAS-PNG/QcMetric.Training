namespace QcMetric.Training.Application.Common.Interfaces;

/// <summary>
/// Repository interface for Product entity
/// Commands use EF Core (GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync)
/// Queries use Dapper (GetByIdDtoAsync, GetAllAsync, GetPaginatedAsync)
/// </summary>
public interface IProductRepository
{
    // ========================================
    // COMMANDS (EF Core - Write Operations)
    // ========================================
    
    /// <summary>
    /// Get product entity by ID (for updates/deletes) - EF Core
    /// </summary>
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a new product - EF Core
    /// </summary>
    Task<Product> CreateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update an existing product - EF Core
    /// </summary>
    Task<Product> UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete a product (soft delete) - EF Core
    /// </summary>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    // ========================================
    // QUERIES (Dapper - Read Operations)
    // ========================================
    
    /// <summary>
    /// Get product DTO by ID (for queries) - Dapper
    /// </summary>
    Task<ProductDto?> GetByIdDtoAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all products - Dapper
    /// </summary>
    Task<List<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Get paginated products with search and sorting - Dapper
    /// </summary>
    Task<(List<ProductDto> Products, int TotalCount)> GetPaginatedAsync(
        int pageIndex, 
        int pageSize, 
        string? searchTerm = null,
        string? sortBy = null,
        string sortDirection = "asc",
        CancellationToken cancellationToken = default);
}
