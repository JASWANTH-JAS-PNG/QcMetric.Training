using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Features.Products.Queries;
using QcMetric.Training.Application.Common.Interfaces;

namespace QcMetric.Training.Application.Features.Products.Handlers;

/// <summary>
/// Handler for getting all products
/// Uses Dapper for read operations (faster than EF Core)
/// </summary>
public class GetAllProductsQueryHandler : IQueryHandler<GetAllProductsQuery, List<ProductDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<GetAllProductsQueryHandler> _logger;

    public GetAllProductsQueryHandler(
        IProductRepository productRepository,
        ILogger<GetAllProductsQueryHandler> logger)
    {
        _productRepository = productRepository;
        _logger = logger;
    }

    public async Task<List<ProductDto>> HandleAsync(GetAllProductsQuery query, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving all products");

        var products = await _productRepository.GetAllAsync(cancellationToken);

        _logger.LogInformation("Retrieved {Count} products", products.Count);

        return products;
    }
}
