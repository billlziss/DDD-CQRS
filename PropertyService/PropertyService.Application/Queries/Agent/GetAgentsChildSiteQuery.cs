using PropertyService.Application.Models;
using ZissCorp.Shared.Api;

namespace PropertyService.Application.Queries.Agent;

/// <summary>
/// Query to get agents for child site.
/// </summary>
public class GetAgentsChildSiteQuery
{
    public int ConfigurationId { get; set; }
    public int? UserTypeId { get; set; }
    public int? Limit { get; set; }
    public bool? RikiSuperAdmin { get; set; }
}

