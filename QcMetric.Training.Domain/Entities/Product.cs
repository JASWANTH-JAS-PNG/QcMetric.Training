using QcMetric.Training.Domain.Common;
using QcMetric.Training.Domain.Enums;

namespace QcMetric.Training.Domain.Entities;

/// <summary>
/// Product entity - Example domain entity for the template
/// </summary>
public class Product : BaseEntity<Guid>
{
    /// <summary>
    /// Product name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Product description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Product SKU (Stock Keeping Unit)
    /// </summary>
    public string Sku { get; set; } = string.Empty;

    /// <summary>
    /// Category ID (foreign key)
    /// </summary>
    public Guid? CategoryId { get; set; }

    /// <summary>
    /// Category name (enriched metadata)
    /// </summary>
    public string? CategoryName { get; set; }

    /// <summary>
    /// Unit price
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Cost price (for profit calculations)
    /// </summary>
    public decimal? CostPrice { get; set; }

    /// <summary>
    /// Current stock quantity
    /// </summary>
    public int StockQuantity { get; set; }

    /// <summary>
    /// Minimum stock threshold for reorder alerts
    /// </summary>
    public int? ReorderLevel { get; set; }

    /// <summary>
    /// Product status
    /// </summary>
    public ProductStatus Status { get; set; } = ProductStatus.Active;

    /// <summary>
    /// Whether the product is taxable
    /// </summary>
    public bool IsTaxable { get; set; } = true;

    /// <summary>
    /// Tax rate percentage (e.g., 10.5 for 10.5%)
    /// </summary>
    public decimal? TaxRate { get; set; }

    /// <summary>
    /// Image URL (Azure Blob Storage)
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Additional metadata (JSON)
    /// </summary>
    public string? Metadata { get; set; }

    // Navigation property
    public virtual Category? Category { get; set; }
}
