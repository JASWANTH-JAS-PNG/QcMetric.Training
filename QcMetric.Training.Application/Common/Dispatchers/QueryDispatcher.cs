using Microsoft.Extensions.DependencyInjection;

namespace QcMetric.Training.Application.Common.Dispatchers;

/// <summary>
/// Query dispatcher - Routes queries to their handlers
/// NO MEDIATOR - Direct service resolution for maximum performance and simplicity
/// </summary>
public interface IQueryDispatcher
{
    /// <summary>
    /// Dispatch a query to its handler
    /// </summary>
    Task<TResult> DispatchAsync<TResult>(QcMetric.Platform.Abstractions.Handlers.IQuery<TResult> query, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementation of query dispatcher
/// </summary>
public class QueryDispatcher : IQueryDispatcher
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<QueryDispatcher> _logger;

    public QueryDispatcher(IServiceProvider serviceProvider, ILogger<QueryDispatcher> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task<TResult> DispatchAsync<TResult>(QcMetric.Platform.Abstractions.Handlers.IQuery<TResult> query, CancellationToken cancellationToken = default)
    {
        var queryType = query.GetType();
        var handlerType = typeof(QcMetric.Platform.Abstractions.Handlers.IQueryHandler<,>).MakeGenericType(queryType, typeof(TResult));

        _logger.LogDebug("Dispatching query {QueryType} with ID {QueryId}", queryType.Name, query.QueryId);

        var handler = _serviceProvider.GetRequiredService(handlerType);
        var method = handlerType.GetMethod(nameof(QcMetric.Platform.Abstractions.Handlers.IQueryHandler<QcMetric.Platform.Abstractions.Handlers.IQuery<TResult>, TResult>.HandleAsync));

        if (method == null)
        {
            throw new InvalidOperationException($"Handler method not found for query {queryType.Name}");
        }

        var result = await (Task<TResult>)method.Invoke(handler, new object[] { query, cancellationToken })!;

        _logger.LogDebug("Query {QueryType} executed successfully", queryType.Name);

        return result;
    }
}
