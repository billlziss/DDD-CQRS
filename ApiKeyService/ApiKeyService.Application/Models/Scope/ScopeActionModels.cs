namespace ApiKeyService.Application.Models.Scope;

public record ScopeActionResponseModel(
    int Id,
    string Code,
    string Name,
    string? Description,
    int DisplayOrder,
    bool IsActive
);

public record CreateScopeActionRequestModel(
    string Code,
    string Name,
    string? Description = null,
    int DisplayOrder = 0
);

public record UpdateScopeActionRequestModel(
    string Name,
    string? Description,
    int DisplayOrder
);
