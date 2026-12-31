using ApiKeyService.Domain.ValueObjects;
using ZissCorp.Shared.Domain;

namespace ApiKeyService.Domain.Events;

public record ApiKeyRotatedEvent(ApiKeyId OldApiKeyId, ApiKeyId NewApiKeyId, UserId UserId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

