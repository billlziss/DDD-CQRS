using Microsoft.AspNetCore.Http;

namespace ContentService.Infrastructure.Http;

/// <summary>
/// Forwards the current request's tenant headers to AuthService, which needs them to return a configuration by ID.
/// Use it only on clients that call AuthService, because the activation key is a secret.
/// </summary>
public class TenantCredentialsDelegatingHandler : DelegatingHandler
{
    private static readonly string[] TenantHeaders = { "X-Activation-Key", "X-Site-URL" };

    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantCredentialsDelegatingHandler(IHttpContextAccessor httpContextAccessor)
        => _httpContextAccessor = httpContextAccessor;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var incoming = _httpContextAccessor.HttpContext?.Request.Headers;

        foreach (var header in TenantHeaders)
        {
            var value = incoming?[header].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(value))
                request.Headers.TryAddWithoutValidation(header, value);
        }

        return base.SendAsync(request, ct);
    }
}
