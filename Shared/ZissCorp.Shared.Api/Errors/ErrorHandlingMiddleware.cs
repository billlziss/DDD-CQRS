using ZissCorp.Shared.Gateway.CorrelationId;
using ZissCorp.Shared.Api.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;

namespace ZissCorp.Shared.Api.Errors;

/// <summary>
/// Turns unhandled exceptions and empty 4xx/5xx responses into an <see cref="ApiResponse"/> body with a correlation ID.
/// Register it directly after the correlation ID middleware.
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;
    private readonly ErrorHandlingOptions _options;

    public ErrorHandlingMiddleware(
        RequestDelegate next,
        ILogger<ErrorHandlingMiddleware> logger,
        ErrorHandlingOptions options)
    {
        _next = next;
        _logger = logger;
        _options = options;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogDebug("Request was cancelled by the client");
            return;
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            var (statusCode, message) = Map(ex);

            if (statusCode >= StatusCodes.Status500InternalServerError)
                _logger.LogError(ex, "Request failed with {StatusCode}", statusCode);
            else
                _logger.LogWarning("Request rejected with {StatusCode}: {Message}", statusCode, message);

            await WriteAsync(context, statusCode, message);
            return;
        }

        if (HasEmptyErrorBody(context.Response))
        {
            var statusCode = context.Response.StatusCode;
            _logger.LogWarning("Request rejected with {StatusCode}", statusCode);
            await WriteAsync(context, statusCode, DefaultMessage(statusCode));
        }
    }

    private (int StatusCode, string Message) Map(Exception exception)
    {
        if (_options.BadRequestExceptions.Any(type => type.IsInstanceOfType(exception)))
            return (StatusCodes.Status400BadRequest, exception.Message);

        return exception switch
        {
            BadHttpRequestException bad => (bad.StatusCode, DefaultMessage(bad.StatusCode)),
            BadRequestException => (StatusCodes.Status400BadRequest, exception.Message),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, DefaultMessage(StatusCodes.Status401Unauthorized)),
            ForbiddenException => (StatusCodes.Status403Forbidden, exception.Message),
            NotFoundException => (StatusCodes.Status404NotFound, exception.Message),
            ConflictException => (StatusCodes.Status409Conflict, exception.Message),
            ExternalServiceException => (StatusCodes.Status502BadGateway, exception.Message),
            _ => (StatusCodes.Status500InternalServerError, DefaultMessage(StatusCodes.Status500InternalServerError))
        };
    }

    private static bool HasEmptyErrorBody(HttpResponse response) =>
        response.StatusCode >= StatusCodes.Status400BadRequest
        && !response.HasStarted
        && response.ContentLength is null or 0
        && string.IsNullOrEmpty(response.ContentType);

    private static string DefaultMessage(int statusCode) => statusCode switch
    {
        StatusCodes.Status401Unauthorized => "Authentication is required, or the credentials are not valid",
        StatusCodes.Status403Forbidden => "You do not have permission to do this",
        StatusCodes.Status413PayloadTooLarge => "Request body exceeds the maximum allowed size",
        StatusCodes.Status500InternalServerError => "An unexpected error occurred",
        _ => ReasonPhrases.GetReasonPhrase(statusCode) is { Length: > 0 } phrase ? phrase : "The request failed"
    };

    private static Task WriteAsync(HttpContext context, int statusCode, string message)
    {
        var response = ApiResponse.Error(message, new List<ApiError>
        {
            new(null, ErrorCodes.ForStatus(statusCode), message)
        });
        response.CorrelationId = context.GetCorrelationId();

        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsJsonAsync(response);
    }
}
