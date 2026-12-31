namespace ApiKeyService.Application.Models.Scope;

public record ScopeResourceResponseModel(
    int Id,
    string Code,
    string Name,
    string? Description,
    int DisplayOrder,
    bool IsActive
);

public record CreateScopeResourceRequestModel(
    string Code,
    string Name,
    string? Description = null,
    int DisplayOrder = 0
);

public record UpdateScopeResourceRequestModel(
    string Name,
    string? Description,
    int DisplayOrder
);
