using ApiKeyService.Application.Commands;
using ApiKeyService.Application.Models.Scope;
using ApiKeyService.Application.Queries;
using ZissCorp.Shared.Api;
using ApiKeyService.Application.Commands.Handlers;
using ApiKeyService.Application.Queries.Handlers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiKeyService.API.Controllers;

[Route("api/v1/scopes")]
[Authorize(Policy = "AdminOnly")]
public class ScopesController : ZissCorpControllerBase
{
    private readonly CreateScopeDefinitionCommandHandler _createScopeDefinition;
    private readonly GetScopesQueryHandler _getScopes;

    public ScopesController(
        CreateScopeDefinitionCommandHandler createScopeDefinition,
        GetScopesQueryHandler getScopes)
    {
        _createScopeDefinition = createScopeDefinition;
        _getScopes = getScopes;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateScopeDefinitionRequestModel request, CancellationToken ct)
    {
        var command = new CreateScopeDefinitionCommand(request.ActionId, request.ResourceId, request.Description);
        var result = await _createScopeDefinition.HandleAsync(command, ct);
        return ToApiCreatedResponse(result, nameof(GetAll), successMessage: "Scope created successfully");
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ScopeDefinitionResponseModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var query = new GetScopesQuery();
        return ToApiResponse(await _getScopes.HandleAsync(query, ct));
    }
}
