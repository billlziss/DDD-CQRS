using PropertyService.Application.Commands.Property;
using PropertyService.Application.Queries.Property;
using ZissCorp.Shared.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PropertyService.API.Controllers;

/// <summary>
/// Controller for property favorite operations.
/// </summary>
[ApiController]
[Route("api/v1/properties")]
public class PropertyFavoriteController : ZissCorpControllerBase
{
    private readonly AddFavoriteCommandHandler _addFavorite;
    private readonly RemoveFavoriteCommandHandler _removeFavorite;
    private readonly GetFavoritePropertiesQueryHandler _getFavoriteProperties;
    private readonly ILogger<PropertyFavoriteController> _logger;

    public PropertyFavoriteController(
        AddFavoriteCommandHandler addFavorite,
        RemoveFavoriteCommandHandler removeFavorite,
        GetFavoritePropertiesQueryHandler getFavoriteProperties,
        ILogger<PropertyFavoriteController> logger)
    {
        _addFavorite = addFavorite;
        _removeFavorite = removeFavorite;
        _getFavoriteProperties = getFavoriteProperties;
        _logger = logger;
    }

    /// <summary>
    /// Add/remove a property to/from user favorites (datum_child_api: POST /v1/favorite).
    /// Always applies to the signed-in user.
    /// </summary>
    [HttpPost("favorite")] // Matches POST /v1/favorite
    [HttpPost("{id:int}/favorite")] // Alternative route
    [Authorize]
    public async Task<IActionResult> Favorite([FromBody] FavoriteRequestModel request, CancellationToken ct)
    {
        if (!TryGetUserId(request.UserId, out var userId, out var error))
        {
            return error!;
        }

        if (request.Action == "add" || request.Action == null)
        {
            var command = new AddFavoriteCommand
            {
                PropertyId = request.PropertyId,
                UserId = userId
            };
            var result = await _addFavorite.HandleAsync(command, ct);
            return ToApiResponse(result);
        }
        else
        {
            var command = new RemoveFavoriteCommand
            {
                PropertyId = request.PropertyId,
                UserId = userId
            };
            var result = await _removeFavorite.HandleAsync(command, ct);
            return ToApiResponse(result);
        }
    }

    /// <summary>
    /// Get user's favorite properties (datum_child_api: POST /v1/get-favorite-property).
    /// Always returns the signed-in user's favorites.
    /// </summary>
    [HttpPost("get-favorite-property")] // Matches POST /v1/get-favorite-property
    [Authorize]
    public async Task<IActionResult> GetFavorites([FromBody] GetFavoritePropertyRequestModel? request, CancellationToken ct = default)
    {
        if (!TryGetUserId(request?.UserId, out var userId, out var error))
        {
            return error!;
        }

        var query = new GetFavoritePropertiesQuery
        {
            UserId = userId,
            PageNumber = request?.PageNumber ?? 1,
            PageSize = request?.PageSize ?? 20
        };

        var result = await _getFavoriteProperties.HandleAsync(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// The request may still name a user, as older clients do, but only the signed-in one.
    /// </summary>
    private bool TryGetUserId(int? requestedUserId, out int userId, out IActionResult? error)
    {
        error = null;
        if (!int.TryParse(User.FindFirst("id")?.Value, out userId))
        {
            error = ApiError("User ID not found in token", ResultErrorType.Unauthorized);
        }
        else if (requestedUserId.HasValue && requestedUserId != userId)
        {
            error = ApiError("You can only use your own favorites", ResultErrorType.Forbidden);
        }

        return error == null;
    }
}

/// <summary>
/// Request model for favorite operations (datum_child_api pattern).
/// </summary>
public class FavoriteRequestModel
{
    public int PropertyId { get; set; }
    public int? UserId { get; set; } // Optional; must be the signed-in user
    public string? Action { get; set; } // "add" or "remove"
}

/// <summary>
/// Request model for getting favorite properties (datum_child_api pattern).
/// </summary>
public class GetFavoritePropertyRequestModel
{
    public int? UserId { get; set; } // Optional; must be the signed-in user
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

