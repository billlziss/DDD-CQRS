namespace ApiKeyService.Application.Models.Auth;

public record ValidateRequestModel(
    string ApiKey,
    string HttpMethod,
    string Route
);
