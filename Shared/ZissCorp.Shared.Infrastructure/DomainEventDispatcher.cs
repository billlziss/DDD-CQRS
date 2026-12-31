using System.Reflection;
using ZissCorp.Shared.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ZissCorp.Shared.Infrastructure;

/// <summary>
/// Passes each domain event to the <see cref="IDomainEventHandler{TDomainEvent}"/> classes registered for its type.
/// </summary>
public class DomainEventDispatcher : IDomainEventDispatcher
{
    private static readonly MethodInfo DispatchMethod = typeof(DomainEventDispatcher)
        .GetMethod(nameof(DispatchToHandlersAsync), BindingFlags.Instance | BindingFlags.NonPublic)!;

    private readonly IServiceProvider _services;
    private readonly ILogger<DomainEventDispatcher> _logger;

    public DomainEventDispatcher(IServiceProvider services, ILogger<DomainEventDispatcher> logger)
    {
        _services = services;
        _logger = logger;
    }

    public async Task DispatchAsync(IEnumerable<IDomainEvent> events, CancellationToken ct = default)
    {
        foreach (var domainEvent in events)
        {
            try
            {
                await (Task)DispatchMethod
                    .MakeGenericMethod(domainEvent.GetType())
                    .Invoke(this, new object[] { domainEvent, ct })!;
                await DispatchToHandlersAsync(domainEvent, ct);
                _logger.LogDebug("Dispatched domain event: {EventType}", domainEvent.GetType().Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error dispatching domain event: {EventType}", domainEvent.GetType().Name);
                // Continue with other events even if one fails
            }
        }
    }

    private async Task DispatchToHandlersAsync<TDomainEvent>(TDomainEvent domainEvent, CancellationToken ct)
        where TDomainEvent : IDomainEvent
    {
        foreach (var handler in _services.GetServices<IDomainEventHandler<TDomainEvent>>())
        {
            await handler.HandleAsync(domainEvent, ct);
        }
    }
}
