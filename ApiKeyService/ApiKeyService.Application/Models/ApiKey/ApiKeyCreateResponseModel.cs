namespace ApiKeyService.Application.Models.ApiKey;

public record ApiKeyCreateResponseModel(
    int Id,
    string Label,
    string PlaintextKey,
    List<string> Scopes,
    DateTime CreatedAt,
    DateTime? ExpiresAt
);
