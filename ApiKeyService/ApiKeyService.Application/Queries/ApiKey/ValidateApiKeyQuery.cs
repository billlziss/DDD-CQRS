using ApiKeyService.Application.Models;

namespace ApiKeyService.Application.Queries;

public record ValidateApiKeyQuery(
    string PlaintextKey
);

