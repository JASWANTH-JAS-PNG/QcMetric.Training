using QcMetric.Training.Domain.Enums;

namespace QcMetric.Training.Shared.DTOs.Requests;

/// <summary>
/// Request DTO for updating a product
/// </summary>
public class UpdateProductRequest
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
}
