using ApiKeyService.Application.Models;

namespace ApiKeyService.Application.Queries;

public record GetApiKeyByIdQuery(
    int ApiKeyId,
    int UserId
);

