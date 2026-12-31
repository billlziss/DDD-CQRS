using ApiKeyService.Domain.ValueObjects;
using ZissCorp.Shared.Domain;

namespace ApiKeyService.Domain.Events;

public record ApiKeyCreatedEvent(ApiKeyId ApiKeyId, UserId UserId, string Label) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

