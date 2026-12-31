namespace ApiKeyService.Application.Models.ApiKey;

public record ApiKeyCreateRequestModel(
    string Label,
    List<string> Scopes,
    DateTime? ExpiresAt = null
);
