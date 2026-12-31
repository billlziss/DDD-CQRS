using ZissCorp.Shared.Domain;
using Microsoft.Extensions.Logging;

namespace ZissCorp.Shared.Infrastructure.MessageBus;

/// <summary>
/// Listens to all domain events and publishes the integration events among them to the message bus.
/// </summary>
public class IntegrationEventPublisher : IDomainEventHandler<IDomainEvent>
{
    private readonly IMessageBus _messageBus;
    private readonly ILogger<IntegrationEventPublisher> _logger;

    public IntegrationEventPublisher(
        IMessageBus messageBus,
        ILogger<IntegrationEventPublisher> logger)
    {
        _messageBus = messageBus;
        _logger = logger;
    }

    public virtual async Task HandleAsync(IDomainEvent domainEvent, CancellationToken ct)
    {
        // Only publish integration events (events that implement IIntegrationEvent)
        if (domainEvent is IIntegrationEvent integrationEvent)
        {
            try
            {
                await _messageBus.PublishAsync(integrationEvent, ct);
                _logger.LogDebug(
                    "Published integration event to message bus: {EventType} (EventId: {EventId})",
                    integrationEvent.GetType().Name,
                    integrationEvent.EventId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to publish integration event to message bus: {EventType} (EventId: {EventId})",
                    integrationEvent.GetType().Name,
                    integrationEvent.EventId);
                // Don't throw - allow in-process handlers to continue even if message bus fails
            }
        }
    }
}

