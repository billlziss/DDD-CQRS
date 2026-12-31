using ZissCorp.Shared.Api;
using ZissCorp.Shared.Application;
using PropertyService.Application.Models;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.Models;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Handler for searching properties with filtering and pagination.
/// Uses AdvancedSearchAsync for full filtering support including location, financials, etc.
/// </summary>
public class SearchPropertiesQueryHandler
{
    private readonly IValidator<SearchPropertiesQuery> _validator;
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<SearchPropertiesQueryHandler> _logger;

    public SearchPropertiesQueryHandler(
        IValidator<SearchPropertiesQuery> validator,
        IPropertyRepository propertyRepository,
        ILogger<SearchPropertiesQueryHandler> logger)
    {
        _validator = validator;
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public virtual async Task<Result<PagedResult<PropertyResponseModel>>> HandleAsync(SearchPropertiesQuery request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var filter = request.ToFilter();
        filter.AgentId = request.AgentId;
        filter.UserId = request.UserId;
        filter.PageNumber = request.PageNumber;
        filter.PageSize = request.PageSize;
        filter.SortColumn = request.SortColumn;
        filter.SortOrder = request.SortOrder;

        var (results, totalCount) = await _propertyRepository.AdvancedSearchAsync(filter, ct);

        var items = results.Select(r => MapToResponseModel(r)).ToList();

        var pagedResult = new PagedResult<PropertyResponseModel>(
            items,
            totalCount,
            request.PageNumber,
            request.PageSize
        );

        return Result<PagedResult<PropertyResponseModel>>.Success(pagedResult);
    }

    private static PropertyResponseModel MapToResponseModel(PropertySearchResult result)
    {
        var p = result.Property;
        var response = new PropertyResponseModel
        {
            Id = p.Id.Value,
            Name = p.Name,
            Title = p.Title,
            MetaDescription = p.MetaDescription,
            PropertyContent = p.PropertyContent,
            CDDescription = p.CDDescription,
            FeaturedImage = p.FeaturedImage,
            BannerImage = p.BannerImage,
            URLSlug = p.URLSlug,
            HashId = p.HashId,
            PropertyStatusId = p.PropertyStatusId,
            StatusDate = p.StatusDate,
            ConfigurationId = p.ConfigurationId,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt,
            IsFavorite = result.IsFavorite,
            DaysOnMarket = result.DaysOnMarket,
            FeaturedHome = p.FeaturedHome,
            PrivateList = p.PrivateList,
            DisplayOrder = p.DisplayOrder,
            Occupancy = p.Occupancy,
            MainVideo = p.MainVideo,
            EntityStatusId = p.EntityStatusId
        };

        // Map address if available (flattened)
        if (result.Address != null)
        {
            response.Address1 = result.Address.Address1;
            response.Address2 = result.Address.Address2;
            response.City = result.Address.City;
            response.State = result.Address.State;
            response.ZipCode = result.Address.ZipCode;
            response.Latitude = result.Address.Latitude;
            response.Longitude = result.Address.Longitude;
        }

        // Map financial details if available (flattened)
        if (result.FinancialDetails != null)
        {
            response.AskingPrice = result.FinancialDetails.AskingPrice;
            response.PricePSF = result.FinancialDetails.PricePSF;
            response.Year1CapRate = result.FinancialDetails.Year1CapRate;
            response.Year1NOI = result.FinancialDetails.Year1NOI;
            response.Walt = result.FinancialDetails.Walt;
        }

        return response;
    }
}

