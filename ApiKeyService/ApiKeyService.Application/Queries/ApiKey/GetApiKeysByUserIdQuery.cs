using ApiKeyService.Application.Models;

namespace ApiKeyService.Application.Queries;

public record GetApiKeysByUserIdQuery(
    int UserId
);

