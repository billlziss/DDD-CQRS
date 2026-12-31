using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;

namespace ZissCorp.Shared.Api.Filters;

/// <summary>
/// Logs when an API action starts and completes. Request contents are not logged, because they can hold keys and personal data.
/// </summary>
public class RequestLoggingFilter : IAsyncActionFilter
{
    private readonly ILogger<RequestLoggingFilter> _logger;

    public RequestLoggingFilter(ILogger<RequestLoggingFilter> logger)
    {
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var action = context.ActionDescriptor.DisplayName;
        _logger.LogInformation("Handling {Action}", action);

        var stopwatch = Stopwatch.StartNew();
        var executed = await next();

        if (executed.Exception == null || executed.ExceptionHandled)
        {
            _logger.LogInformation("Handled {Action} in {ElapsedMs}ms", action, stopwatch.ElapsedMilliseconds);
        }
    }
}
