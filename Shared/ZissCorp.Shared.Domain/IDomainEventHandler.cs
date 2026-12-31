namespace ZissCorp.Shared.Domain;

/// <summary>
/// Handles a domain event after the change that raised it has been saved.
/// Register each handler with the DI container; <see cref="IDomainEventDispatcher"/> finds it by event type.
/// A handler of <see cref="IDomainEvent"/> itself receives every event.
/// </summary>
public interface IDomainEventHandler<TDomainEvent>
    where TDomainEvent : IDomainEvent
{
    Task HandleAsync(TDomainEvent domainEvent, CancellationToken ct);
}
