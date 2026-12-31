using ApiKeyService.Application.Models.ApiKey;
using MediatR;

namespace ApiKeyService.Application.Commands;

/// <summary>
/// Command to rotate (regenerate) an API key.
/// Returns minimal result per CQRS - just new ID and PlaintextKey.
/// Use GetApiKeyById query for full metadata.
/// </summary>
public record RotateApiKeyCommand(
    int ApiKeyId,
    int UserId,
    string RotatedBy,
    bool ImmediateRevoke
) : IRequest<Result<ApiKeyCreatedResult>>;

