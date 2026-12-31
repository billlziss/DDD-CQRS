using PropertyService.Application.Models;
using ZissCorp.Shared.Api;

namespace PropertyService.Application.Queries.Agent;

/// <summary>
/// Query to get all agents for a configuration.
/// </summary>
public class GetAgentsQuery
{
    public int ConfigurationId { get; set; }
    public bool? Order { get; set; }
    public bool? OrderAZRetail { get; set; }
}

