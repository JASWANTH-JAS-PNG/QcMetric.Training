using QcMetric.Platform.Abstractions.Handlers;

namespace QcMetric.Training.Application.Features.Products.Commands;

/// <summary>
/// Command to delete a product (soft delete)
/// </summary>
public class DeleteProductCommand : ICommand<bool>
{
    public Guid Id { get; set; }

    // ICommand properties (from platform)
    public Guid CommandId { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public string? CorrelationId { get; set; }
    public Guid? TenantId { get; set; }
}
