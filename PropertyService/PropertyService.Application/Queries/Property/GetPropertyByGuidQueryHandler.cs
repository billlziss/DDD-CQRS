using ZissCorp.Shared.Api;
using ZissCorp.Shared.Application;
using PropertyService.Application.Models;
using PropertyService.Domain.Interfaces;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Handler for getting a property by GUID.
/// </summary>
public class GetPropertyByGuidQueryHandler
{
    private readonly IValidator<GetPropertyByGuidQuery> _validator;
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<GetPropertyByGuidQueryHandler> _logger;

    public GetPropertyByGuidQueryHandler(
        IValidator<GetPropertyByGuidQuery> validator,
        IPropertyRepository propertyRepository,
        ILogger<GetPropertyByGuidQueryHandler> logger)
    {
        _validator = validator;
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public virtual async Task<Result<PropertyResponseModel>> HandleAsync(GetPropertyByGuidQuery request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        try
        {
            var property = await _propertyRepository.GetByGuidAsync(request.Guid, ct);
            
            if (property == null)
            {
                return Result<PropertyResponseModel>.NotFound("Property not found");
            }

            var model = new PropertyResponseModel
            {
                Id = property.Id.Value,
                Name = property.Name,
                Title = property.Title,
                MetaDescription = property.MetaDescription,
                PropertyContent = property.PropertyContent,
                CDDescription = property.CDDescription,
                FeaturedImage = property.FeaturedImage,
                BannerImage = property.BannerImage,
                URLSlug = property.URLSlug,
                HashId = property.HashId,
                PropertyStatusId = property.PropertyStatusId,
                StatusDate = property.StatusDate,
                ConfigurationId = property.ConfigurationId,
                CreatedAt = property.CreatedAt,
                UpdatedAt = property.UpdatedAt
            };

            return Result<PropertyResponseModel>.Success(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting property by GUID: {Guid}", request.Guid);
            return Result<PropertyResponseModel>.Failure("Failed to get property");
        }
    }
}

