using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Features.Products.Commands;
using QcMetric.Training.Application.Common.Interfaces;

namespace QcMetric.Training.Application.Features.Products.Handlers;

/// <summary>
/// Handler for deleting a product (soft delete)
/// Uses EF Core for write operations
/// </summary>
public class DeleteProductCommandHandler : ICommandHandler<DeleteProductCommand, bool>
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<DeleteProductCommandHandler> _logger;

    public DeleteProductCommandHandler(
        IProductRepository productRepository,
        ILogger<DeleteProductCommandHandler> logger)
    {
        _productRepository = productRepository;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(DeleteProductCommand command, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deleting product: {ProductId}", command.Id);

        var result = await _productRepository.DeleteAsync(command.Id, cancellationToken);

        if (result)
        {
            _logger.LogInformation("Product deleted successfully: {ProductId}", command.Id);
        }
        else
        {
            _logger.LogWarning("Product not found: {ProductId}", command.Id);
        }

        return result;
    }
}
