namespace ApiKeyService.Application.Models.Scope;

public record ScopeDefinitionResponseModel(
    int Id,
    int ActionId,
    int ResourceId,
    string ScopeString,
    string? Description,
    bool IsWildcard,
    bool IsActive,
    ScopeActionResponseModel? Action = null,
    ScopeResourceResponseModel? Resource = null
);

public record CreateScopeDefinitionRequestModel(
    int ActionId,
    int ResourceId,
    string? Description = null
);

/// <summary>
/// Legacy request model for backwards compatibility.
/// Accepts a scope string directly (e.g., "read:properties").
/// </summary>
public record CreateScopeDefinitionFromStringRequestModel(
    string ScopeString,
    string? Description = null
);
