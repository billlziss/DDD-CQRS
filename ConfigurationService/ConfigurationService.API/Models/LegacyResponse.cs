using System.Text.Json.Serialization;
using ConfigurationService.Application.Models;

namespace ConfigurationService.API.Models;

/// <summary>
/// Response format that the existing site plugins expect (datum_child_api).
/// </summary>
public class LegacyResponse
{
    public string Status { get; init; } = "success";
    public object Message { get; init; } = Array.Empty<string>();
    public string[] Errors { get; init; } = Array.Empty<string>();
    public object? Data { get; init; }

    public static LegacyResponse Failed(string message) => new() { Status = "failed", Message = message };
}

/// <summary>
/// Legacy response for endpoints that identify a tenant. These always include userData, which is null.
/// </summary>
public class LegacyTenantResponse : LegacyResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public object? UserData => null;

    public static LegacyTenantResponse For(ConfigurationInfo configuration, object message) => new()
    {
        Message = message,
        Data = new ConfigurationSummary(configuration.ConfigurationId, configuration.SiteName, configuration.SiteUrl)
    };
}
