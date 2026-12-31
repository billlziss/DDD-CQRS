using Microsoft.AspNetCore.Http;

namespace ZissCorp.Shared.Gateway.CorrelationId;

public static class CorrelationIdHttpContextExtensions
{
    /// <summary>
    /// Gets the correlation ID of the request, or the trace identifier when the correlation ID middleware has not run.
    /// </summary>
    public static string GetCorrelationId(this HttpContext context) =>
        context.Items.TryGetValue(CorrelationIdConstants.CorrelationIdKey, out var value) && value is string id
            ? id
            : context.TraceIdentifier;
}
