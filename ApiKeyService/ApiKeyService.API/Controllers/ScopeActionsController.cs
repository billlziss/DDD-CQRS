using ApiKeyService.Application.Commands.ScopeAction;
using ApiKeyService.Application.Models.Scope;
using ApiKeyService.Application.Queries.ScopeAction;
using ZissCorp.Shared.Api;
using ApiKeyService.Application.Commands.Handlers;
using ApiKeyService.Application.Queries.Handlers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiKeyService.API.Controllers;

[Route("api/v1/scope-actions")]
[Authorize(Policy = "AdminOnly")]
public class ScopeActionsController : ZissCorpControllerBase
{
    private readonly CreateScopeActionCommandHandler _createScopeAction;
    private readonly GetScopeActionsQueryHandler _getScopeActions;
    private readonly GetScopeActionByIdQueryHandler _getScopeActionById;
    private readonly UpdateScopeActionCommandHandler _updateScopeAction;

    public ScopeActionsController(
        CreateScopeActionCommandHandler createScopeAction,
        GetScopeActionsQueryHandler getScopeActions,
        GetScopeActionByIdQueryHandler getScopeActionById,
        UpdateScopeActionCommandHandler updateScopeAction)
    {
        _createScopeAction = createScopeAction;
        _getScopeActions = getScopeActions;
        _getScopeActionById = getScopeActionById;
        _updateScopeAction = updateScopeAction;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateScopeActionRequestModel request, CancellationToken ct)
    {
        var command = new CreateScopeActionCommand(
            request.Code,
            request.Name,
            request.Description,
            request.DisplayOrder);
        var result = await _createScopeAction.HandleAsync(command, ct);
        return ToApiCreatedResponse(result, nameof(GetById), new { id = result.Value }, successMessage: "Scope action created successfully");
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ScopeActionResponseModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = false, CancellationToken ct = default)
    {
        var query = new GetScopeActionsQuery(activeOnly);
        return ToApiResponse(await _getScopeActions.HandleAsync(query, ct));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ScopeActionResponseModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var query = new GetScopeActionByIdQuery(id);
        return ToApiResponse(await _getScopeActionById.HandleAsync(query, ct));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateScopeActionRequestModel request, CancellationToken ct)
    {
        var command = new UpdateScopeActionCommand(
            id,
            request.Name,
            request.Description,
            request.DisplayOrder);
        var result = await _updateScopeAction.HandleAsync(command, ct);
        if (!result.IsSuccess)
        {
            return ToApiResponse(result);
        }
        return ApiOk("Scope action updated successfully");
    }
}
