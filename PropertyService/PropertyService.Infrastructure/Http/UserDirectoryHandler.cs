namespace PropertyService.Infrastructure.Http;

/// <summary>
/// Sends agent directory calls to UserDirectoryService with PropertyService's API key.
/// Other calls on the same client, and the key itself, are left alone.
/// </summary>
public sealed class UserDirectoryHandler : DelegatingHandler
{
    private const string AgentsPath = "/api/v1/agents";

    private readonly Uri? _baseUrl;
    private readonly string? _apiKey;

    public UserDirectoryHandler(string? baseUrl, string? apiKey)
    {
        _baseUrl = string.IsNullOrWhiteSpace(baseUrl) ? null : new Uri(baseUrl);
        _apiKey = apiKey;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (_baseUrl != null && request.RequestUri!.AbsolutePath.StartsWith(AgentsPath, StringComparison.OrdinalIgnoreCase))
        {
            request.RequestUri = new Uri(_baseUrl, request.RequestUri.PathAndQuery);
            if (!string.IsNullOrWhiteSpace(_apiKey))
            {
                request.Headers.Remove("X-API-Key");
                request.Headers.Add("X-API-Key", _apiKey);
            }
        }

        return base.SendAsync(request, cancellationToken);
    }
}
