using ContentService.Application.Models;
using Datum.Shared.Api;

namespace ContentService.Application.Queries.Configuration;

/// <summary>
/// Query to get site configuration.
/// </summary>
public class GetConfigurationQuery
{
    public int ConfigurationId { get; set; }
}
