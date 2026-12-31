using ZissCorp.Shared.Api;
using ZissCorp.Shared.Application;
using PropertyService.Application.Models;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Query to get featured property listings.
/// </summary>
public class GetFeaturedListingsQuery
{
    public int? UserId { get; set; }
    public int? ConfigurationId { get; set; }
}

