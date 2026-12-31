using ApiKeyService.Domain.ValueObjects;
using Datum.Shared.Domain;

namespace ApiKeyService.Domain.Events;

public record ApiKeyRevokedEvent(ApiKeyId ApiKeyId, UserId UserId, string RevokedBy) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

