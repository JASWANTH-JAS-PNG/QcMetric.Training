using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Features.Products.Queries;
using QcMetric.Training.Application.Common.Interfaces;

namespace QcMetric.Training.Application.Features.Products.Handlers;

/// <summary>
/// Handler for getting paginated products
/// Uses Dapper for read operations (faster than EF Core)
/// </summary>
public class GetProductsPaginatedQueryHandler : IQueryHandler<GetProductsPaginatedQuery, PaginatedListResponse<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<GetProductsPaginatedQueryHandler> _logger;

    public GetProductsPaginatedQueryHandler(
        IProductRepository productRepository,
        ILogger<GetProductsPaginatedQueryHandler> logger)
    {
        _productRepository = productRepository;
        _logger = logger;
    }

    public async Task<PaginatedListResponse<ProductDto>> HandleAsync(GetProductsPaginatedQuery query, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving paginated products: Page {PageIndex}, Size {PageSize}", 
            query.PageIndex, query.PageSize);

        var (products, totalCount) = await _productRepository.GetPaginatedAsync(
            query.PageIndex, 
            query.PageSize, 
            query.SearchTerm,
            query.SortBy,
            query.SortDirection,
            cancellationToken);

        _logger.LogInformation("Retrieved {Count} products (Total: {TotalCount})", products.Count, totalCount);

        return PaginatedListResponse<ProductDto>.Success(
            products, 
            query.PageIndex, 
            query.PageSize, 
            totalCount);
    }
}
