using Datum.Shared.Api;
using Datum.Shared.Application;
using MediatR;
using PropertyService.Application.Models;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Query to search properties with filtering and pagination.
/// Supports both basic and advanced filtering.
/// </summary>
public class SearchPropertiesQuery : PropertySearchCriteria, IRequest<Result<PagedResult<PropertyResponseModel>>>
{
    // Only properties that list this user as an agent
    public int? AgentId { get; set; }

    // User context for favorites
    public int? UserId { get; set; }

    // Pagination
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    
    // Sorting
    public string? SortColumn { get; set; }
    public string? SortOrder { get; set; } = "asc";
}

