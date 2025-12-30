using Microsoft.Extensions.DependencyInjection;

namespace QcMetric.Training.Application.Common.Dispatchers;

/// <summary>
/// Command dispatcher - Routes commands to their handlers
/// NO MEDIATOR - Direct service resolution for maximum performance and simplicity
/// </summary>
public interface ICommandDispatcher
{
    /// <summary>
    /// Dispatch a command to its handler
    /// </summary>
    Task<TResult> DispatchAsync<TResult>(QcMetric.Platform.Abstractions.Handlers.ICommand<TResult> command, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementation of command dispatcher
/// </summary>
public class CommandDispatcher : ICommandDispatcher
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<CommandDispatcher> _logger;

    public CommandDispatcher(IServiceProvider serviceProvider, ILogger<CommandDispatcher> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task<TResult> DispatchAsync<TResult>(QcMetric.Platform.Abstractions.Handlers.ICommand<TResult> command, CancellationToken cancellationToken = default)
    {
        var commandType = command.GetType();
        var handlerType = typeof(QcMetric.Platform.Abstractions.Handlers.ICommandHandler<,>).MakeGenericType(commandType, typeof(TResult));

        _logger.LogDebug("Dispatching command {CommandType} with ID {CommandId}", commandType.Name, command.CommandId);

        var handler = _serviceProvider.GetRequiredService(handlerType);
        var method = handlerType.GetMethod(nameof(QcMetric.Platform.Abstractions.Handlers.ICommandHandler<QcMetric.Platform.Abstractions.Handlers.ICommand<TResult>, TResult>.HandleAsync));

        if (method == null)
        {
            throw new InvalidOperationException($"Handler method not found for command {commandType.Name}");
        }

        var result = await (Task<TResult>)method.Invoke(handler, new object[] { command, cancellationToken })!;

        _logger.LogDebug("Command {CommandType} executed successfully", commandType.Name);

        return result;
    }
}
