using ApiKeyService.Application.Models;
using MediatR;

namespace ApiKeyService.Application.Queries;

public record GetScopesQuery() : IRequest<Result<List<ScopeDefinitionResponseModel>>>;

