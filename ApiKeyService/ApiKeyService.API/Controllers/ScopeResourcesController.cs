using ApiKeyService.Application.Commands.ScopeResource;
using ApiKeyService.Application.Models.Scope;
using ApiKeyService.Application.Queries.ScopeResource;
using ZissCorp.Shared.Api;
using ApiKeyService.Application.Commands.Handlers;
using ApiKeyService.Application.Queries.Handlers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiKeyService.API.Controllers;

[Route("api/v1/scope-resources")]
[Authorize(Policy = "AdminOnly")]
public class ScopeResourcesController : ZissCorpControllerBase
{
    private readonly CreateScopeResourceCommandHandler _createScopeResource;
    private readonly GetScopeResourcesQueryHandler _getScopeResources;
    private readonly GetScopeResourceByIdQueryHandler _getScopeResourceById;
    private readonly UpdateScopeResourceCommandHandler _updateScopeResource;

    public ScopeResourcesController(
        CreateScopeResourceCommandHandler createScopeResource,
        GetScopeResourcesQueryHandler getScopeResources,
        GetScopeResourceByIdQueryHandler getScopeResourceById,
        UpdateScopeResourceCommandHandler updateScopeResource)
    {
        _createScopeResource = createScopeResource;
        _getScopeResources = getScopeResources;
        _getScopeResourceById = getScopeResourceById;
        _updateScopeResource = updateScopeResource;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateScopeResourceRequestModel request, CancellationToken ct)
    {
        var command = new CreateScopeResourceCommand(
            request.Code,
            request.Name,
            request.Description,
            request.DisplayOrder);
        var result = await _createScopeResource.HandleAsync(command, ct);
        return ToApiCreatedResponse(result, nameof(GetById), new { id = result.Value }, successMessage: "Scope resource created successfully");
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ScopeResourceResponseModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = false, CancellationToken ct = default)
    {
        var query = new GetScopeResourcesQuery(activeOnly);
        return ToApiResponse(await _getScopeResources.HandleAsync(query, ct));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ScopeResourceResponseModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var query = new GetScopeResourceByIdQuery(id);
        return ToApiResponse(await _getScopeResourceById.HandleAsync(query, ct));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateScopeResourceRequestModel request, CancellationToken ct)
    {
        var command = new UpdateScopeResourceCommand(
            id,
            request.Name,
            request.Description,
            request.DisplayOrder);
        var result = await _updateScopeResource.HandleAsync(command, ct);
        if (!result.IsSuccess)
        {
            return ToApiResponse(result);
        }
        return ApiOk("Scope resource updated successfully");
    }
}
