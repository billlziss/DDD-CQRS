using ApiKeyService.Application.Models;
using ApiKeyService.Application.Models.Scope;

namespace ApiKeyService.Application.Queries.ScopeResource;

public record GetScopeResourceByIdQuery(
    int Id
);
