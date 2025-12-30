using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Application.Features.Products.Commands;
using QcMetric.Training.Application.Common.Interfaces;
using QcMetric.Platform.Security.Context;

namespace QcMetric.Training.Application.Features.Products.Handlers;

/// <summary>
/// Handler for creating a product
/// Uses EF Core for write operations
/// </summary>
public class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, Guid>
{
    private readonly IProductRepository _productRepository;
    private readonly ITenantContextAccessor _tenantAccessor;
    private readonly ILogger<CreateProductCommandHandler> _logger;

    public CreateProductCommandHandler(
        IProductRepository productRepository,
        ITenantContextAccessor tenantAccessor,
        ILogger<CreateProductCommandHandler> logger)
    {
        _productRepository = productRepository;
        _tenantAccessor = tenantAccessor;
        _logger = logger;
    }

    public async Task<Guid> HandleAsync(CreateProductCommand command, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating product: {ProductName} (SKU: {Sku})", command.Name, command.Sku);

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = command.Name,
            Description = command.Description,
            Sku = command.Sku,
            CategoryId = command.CategoryId,
            UnitPrice = command.UnitPrice,
            CostPrice = command.CostPrice,
            StockQuantity = command.StockQuantity,
            ReorderLevel = command.ReorderLevel,
            Status = command.Status,
            IsTaxable = command.IsTaxable,
            TaxRate = command.TaxRate,
            ImageUrl = command.ImageUrl,
            Metadata = command.Metadata,
            TenantId = _tenantAccessor.TenantContext?.TenantId ?? string.Empty,
            PlantLocationId = _tenantAccessor.TenantContext?.PlantLocationId ?? string.Empty,
            CreatedAt = DateTime.UtcNow
        };

        await _productRepository.CreateAsync(product, cancellationToken);

        _logger.LogInformation("Product created successfully: {ProductId}", product.Id);

        return product.Id;
    }
}
