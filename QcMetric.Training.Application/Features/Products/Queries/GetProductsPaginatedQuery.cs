using QcMetric.Platform.Abstractions.Handlers;
using QcMetric.Training.Shared.Common;

namespace QcMetric.Training.Application.Features.Products.Queries;

/// <summary>
/// Query to get paginated products
/// </summary>
public class GetProductsPaginatedQuery : IQuery<QcMetric.Training.Shared.Response.PaginatedListResponse<ProductDto>>
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? SearchTerm { get; set; }
    public string? SortBy { get; set; }
    public string SortDirection { get; set; } = "asc";

    // IQuery properties (from platform)
    public Guid QueryId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
