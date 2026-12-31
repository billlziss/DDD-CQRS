using Datum.Shared.Api;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Commands.Property;

/// <summary>
/// Handler for removing a property from user favorites.
/// </summary>
public class RemoveFavoriteCommandHandler : IRequestHandler<RemoveFavoriteCommand, Result<bool>>
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IFavoritePropertyRepository _favoriteRepository;
    private readonly ILogger<RemoveFavoriteCommandHandler> _logger;

    public RemoveFavoriteCommandHandler(
        IPropertyRepository propertyRepository,
        IFavoritePropertyRepository favoriteRepository,
        ILogger<RemoveFavoriteCommandHandler> logger)
    {
        _propertyRepository = propertyRepository;
        _favoriteRepository = favoriteRepository;
        _logger = logger;
    }

    public async Task<Result<bool>> Handle(RemoveFavoriteCommand request, CancellationToken ct)
    {
        var propertyId = PropertyId.From(request.PropertyId);
        var property = await _propertyRepository.GetByIdAsync(propertyId, ct);

        if (property == null)
        {
            _logger.LogWarning("Property not found for favorite removal: PropertyId={PropertyId}", request.PropertyId);
            return Result<bool>.NotFound("Property not found");
        }

        var favorite = await _favoriteRepository.GetByUserAndPropertyAsync(request.UserId, request.PropertyId, ct);
        if (favorite is { Favorite: true })
        {
            favorite.SetFavorite(false);
            await _favoriteRepository.UpdateAsync(favorite, ct);
        }

        _logger.LogInformation("Property removed from favorites: PropertyId={PropertyId}, UserId={UserId}", 
            request.PropertyId, request.UserId);

        return Result<bool>.Success(true);
    }
}

