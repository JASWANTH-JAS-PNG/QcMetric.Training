using QcMetric.Platform.Abstractions.Handlers;

namespace QcMetric.Training.Application.Features.Products.Commands;

/// <summary>
/// Command to update an existing product
/// </summary>
public class UpdateProductCommand : ICommand<bool>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Sku { get; set; } = string.Empty;
    public Guid? CategoryId { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal? CostPrice { get; set; }
    public int StockQuantity { get; set; }
    public int? ReorderLevel { get; set; }
    public ProductStatus Status { get; set; }
    public bool IsTaxable { get; set; }
    public decimal? TaxRate { get; set; }
    public string? ImageUrl { get; set; }
    public string? Metadata { get; set; }

    // ICommand properties (from platform)
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
