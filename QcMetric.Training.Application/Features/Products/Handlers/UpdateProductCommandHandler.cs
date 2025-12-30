using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Features.Products.Commands;
using QcMetric.Training.Application.Common.Interfaces;

namespace QcMetric.Training.Application.Features.Products.Handlers;

/// <summary>
/// Handler for updating a product
/// Uses EF Core for write operations
/// </summary>
public class UpdateProductCommandHandler : ICommandHandler<UpdateProductCommand, bool>
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<UpdateProductCommandHandler> _logger;

    public UpdateProductCommandHandler(
        IProductRepository productRepository,
        ILogger<UpdateProductCommandHandler> logger)
    {
        _productRepository = productRepository;
        _logger = logger;
    }

    public async Task<bool> HandleAsync(UpdateProductCommand command, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating product: {ProductId}", command.Id);

        var product = await _productRepository.GetByIdAsync(command.Id, cancellationToken);
        if (product == null)
        {
            _logger.LogWarning("Product not found: {ProductId}", command.Id);
            return false;
        }

        // Update properties
        product.Name = command.Name;
        product.Description = command.Description;
        product.Sku = command.Sku;
        product.CategoryId = command.CategoryId;
        product.UnitPrice = command.UnitPrice;
        product.CostPrice = command.CostPrice;
        product.StockQuantity = command.StockQuantity;
        product.ReorderLevel = command.ReorderLevel;
        product.Status = command.Status;
        product.IsTaxable = command.IsTaxable;
        product.TaxRate = command.TaxRate;
        product.ImageUrl = command.ImageUrl;
        product.Metadata = command.Metadata;
        product.UpdatedAt = DateTime.UtcNow;

        await _productRepository.UpdateAsync(product, cancellationToken);

        _logger.LogInformation("Product updated successfully: {ProductId}", product.Id);

        return true;
    }
}
