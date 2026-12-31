using ApiKeyService.Application.Commands;
using ApiKeyService.Application.Models.EndpointMapping;
using ApiKeyService.Application.Queries;
using ZissCorp.Shared.Api;
using ApiKeyService.Application.Commands.Handlers;
using ApiKeyService.Application.Queries.Handlers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiKeyService.API.Controllers;

[Route("api/v1/endpoint-mappings")]
[Authorize(Policy = "AdminOnly")]
public class EndpointMappingsController : ZissCorpControllerBase
{
    private readonly CreateEndpointMappingCommandHandler _createEndpointMapping;
    private readonly UpdateEndpointMappingCommandHandler _updateEndpointMapping;
    private readonly DeleteEndpointMappingCommandHandler _deleteEndpointMapping;
    private readonly GetEndpointMappingsQueryHandler _getEndpointMappings;

    public EndpointMappingsController(
        CreateEndpointMappingCommandHandler createEndpointMapping,
        UpdateEndpointMappingCommandHandler updateEndpointMapping,
        DeleteEndpointMappingCommandHandler deleteEndpointMapping,
        GetEndpointMappingsQueryHandler getEndpointMappings)
    {
        _createEndpointMapping = createEndpointMapping;
        _updateEndpointMapping = updateEndpointMapping;
        _deleteEndpointMapping = deleteEndpointMapping;
        _getEndpointMappings = getEndpointMappings;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateEndpointMappingRequestModel request, CancellationToken ct)
    {
        var command = new CreateEndpointMappingCommand(request.HttpMethod, request.Route, request.RequiredScopes);
        var result = await _createEndpointMapping.HandleAsync(command, ct);
        return ToApiCreatedResponse(result, nameof(GetAll), successMessage: "Endpoint mapping created successfully");
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEndpointMappingRequestModel request, CancellationToken ct)
    {
        var command = new UpdateEndpointMappingCommand(id, request.RequiredScopes);
        var result = await _updateEndpointMapping.HandleAsync(command, ct);
        if (!result.IsSuccess)
        {
            return ToApiResponse(result);
        }
        return ApiOk("Endpoint mapping updated successfully");
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var command = new DeleteEndpointMappingCommand(id);
        var result = await _deleteEndpointMapping.HandleAsync(command, ct);
        return ToApiResponse(result, "Endpoint mapping deleted successfully");
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<EndpointMappingResponseModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var query = new GetEndpointMappingsQuery();
        return ToApiResponse(await _getEndpointMappings.HandleAsync(query, ct));
    }
}
