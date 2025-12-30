namespace QcMetric.Training.Domain.Enums;

/// <summary>
/// Product status enumeration
/// </summary>
public enum ProductStatus
{
    /// <summary>
    /// Product is active and available
    /// </summary>
    Active = 1,

    /// <summary>
    /// Product is inactive (not available for sale)
    /// </summary>
    Inactive = 2,

    /// <summary>
    /// Product is discontinued
    /// </summary>
    Discontinued = 3,

    /// <summary>
    /// Product is out of stock
    /// </summary>
    OutOfStock = 4
}
