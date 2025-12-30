using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Features.Products.Queries;
using QcMetric.Training.Application.Common.Interfaces;

namespace QcMetric.Training.Application.Features.Products.Handlers;

/// <summary>
/// Handler for getting a product by ID
/// Uses Dapper for read operations (faster than EF Core)
/// </summary>
public class GetProductByIdQueryHandler : IQueryHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<GetProductByIdQueryHandler> _logger;

    public GetProductByIdQueryHandler(
        IProductRepository productRepository,
        ILogger<GetProductByIdQueryHandler> logger)
    {
        _productRepository = productRepository;
        _logger = logger;
    }

    public async Task<ProductDto?> HandleAsync(GetProductByIdQuery query, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Retrieving product: {ProductId}", query.Id);

        var product = await _productRepository.GetByIdDtoAsync(query.Id, cancellationToken);

        if (product == null)
        {
            _logger.LogWarning("Product not found: {ProductId}", query.Id);
        }
        else
        {
            _logger.LogInformation("Product retrieved successfully: {ProductId}", query.Id);
        }

        return product;
    }
}
