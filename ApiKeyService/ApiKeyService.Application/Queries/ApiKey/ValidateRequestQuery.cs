using ApiKeyService.Application.Models;

namespace ApiKeyService.Application.Queries;

public record ValidateRequestQuery(
    string ApiKey,
    string HttpMethod,
    string Route
);

