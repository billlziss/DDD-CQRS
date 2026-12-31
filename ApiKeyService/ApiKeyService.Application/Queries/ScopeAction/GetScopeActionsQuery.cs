using ApiKeyService.Application.Models;
using ApiKeyService.Application.Models.Scope;

namespace ApiKeyService.Application.Queries.ScopeAction;

public record GetScopeActionsQuery(
    bool ActiveOnly = false
);
