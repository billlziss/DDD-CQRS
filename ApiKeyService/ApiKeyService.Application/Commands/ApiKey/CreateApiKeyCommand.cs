using ApiKeyService.Application.Models.ApiKey;

namespace ApiKeyService.Application.Commands;

/// <summary>
/// Command to create a new API key.
/// Returns minimal result per CQRS - just ID and PlaintextKey.
/// Use GetApiKeyById query for full metadata.
/// </summary>
public record CreateApiKeyCommand(
    int UserId,
    string CreatedBy,
    ApiKeyCreateRequestModel Request
);

