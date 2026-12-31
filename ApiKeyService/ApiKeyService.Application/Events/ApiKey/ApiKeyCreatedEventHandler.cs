using ApiKeyService.Domain.Events;
using ZissCorp.Shared.Domain;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Events;

public class ApiKeyCreatedEventHandler : IDomainEventHandler<ApiKeyCreatedEvent>
{
    private readonly ILogger<ApiKeyCreatedEventHandler> _logger;

    public ApiKeyCreatedEventHandler(ILogger<ApiKeyCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public virtual Task HandleAsync(ApiKeyCreatedEvent domainEvent, CancellationToken ct)
    {
        _logger.LogInformation(
            "Domain Event: API Key Created - KeyId: {ApiKeyId}, UserId: {UserId}, Label: {Label}",
            domainEvent.ApiKeyId,
            domainEvent.UserId,
            domainEvent.Label);

        // Here you could:
        // - Send notification email
        // - Update audit log
        // - Publish to message bus

        return Task.CompletedTask;
    }
}
