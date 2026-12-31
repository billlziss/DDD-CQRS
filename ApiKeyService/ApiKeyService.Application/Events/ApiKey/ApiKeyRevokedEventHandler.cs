using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Events;
using ZissCorp.Shared.Domain;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Events;

public class ApiKeyRevokedEventHandler : IDomainEventHandler<ApiKeyRevokedEvent>
{
    private readonly ILogger<ApiKeyRevokedEventHandler> _logger;
    private readonly IApiKeyValidationCache _validationCache;

    public ApiKeyRevokedEventHandler(
        ILogger<ApiKeyRevokedEventHandler> logger,
        IApiKeyValidationCache validationCache)
    {
        _logger = logger;
        _validationCache = validationCache;
    }

    public virtual Task HandleAsync(ApiKeyRevokedEvent domainEvent, CancellationToken ct)
    {
        _logger.LogInformation(
            "Domain Event: API Key Revoked - KeyId: {ApiKeyId}, UserId: {UserId}, RevokedBy: {RevokedBy}",
            domainEvent.ApiKeyId,
            domainEvent.UserId,
            domainEvent.RevokedBy);

        // Invalidate cache entries for the revoked key
        _validationCache.InvalidateByApiKeyId(domainEvent.ApiKeyId.Value);
        _logger.LogDebug("Invalidated validation cache for revoked API key {ApiKeyId}", domainEvent.ApiKeyId);

        return Task.CompletedTask;
    }
}
