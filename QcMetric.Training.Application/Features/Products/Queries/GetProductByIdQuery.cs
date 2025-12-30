using QcMetric.Platform.Abstractions.Handlers;

namespace QcMetric.Training.Application.Features.Products.Queries;

/// <summary>
/// Query to get a product by ID
/// </summary>
public class GetProductByIdQuery : IQuery<ProductDto?>
{
    public Guid Id { get; set; }

    // IQuery properties (from platform)
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
