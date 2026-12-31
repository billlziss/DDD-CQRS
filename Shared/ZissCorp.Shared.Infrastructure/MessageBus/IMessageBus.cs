using ZissCorp.Shared.Domain;

namespace ZissCorp.Shared.Infrastructure.MessageBus;

/// <summary>
/// Interface for publishing integration events to a message bus.
/// </summary>
public interface IMessageBus
{
    /// <summary>
    /// Publishes an integration event to the message bus.
    /// </summary>
    /// <param name="integrationEvent">The integration event to publish</param>
    /// <param name="ct">Cancellation token</param>
    Task PublishAsync(IIntegrationEvent integrationEvent, CancellationToken ct = default);

    /// <summary>
    /// Publishes multiple integration events to the message bus.
    /// </summary>
    /// <param name="integrationEvents">The integration events to publish</param>
    /// <param name="ct">Cancellation token</param>
    Task PublishBatchAsync(IEnumerable<IIntegrationEvent> integrationEvents, CancellationToken ct = default);
}

