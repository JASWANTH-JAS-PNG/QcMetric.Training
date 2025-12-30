using QcMetric.Platform.Abstractions.Handlers;

namespace QcMetric.Training.Application.Features.Products.Queries;

/// <summary>
/// Query to get all products (non-paginated)
/// </summary>
public class GetAllProductsQuery : IQuery<List<ProductDto>>
{
    // IQuery properties (from platform)
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
