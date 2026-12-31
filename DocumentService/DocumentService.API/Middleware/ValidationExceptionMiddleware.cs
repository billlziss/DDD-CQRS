using ZissCorp.Shared.Api;
using ZissCorp.Shared.Gateway.CorrelationId;
using ZissCorp.Shared.Api.Errors;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using System.Net;

namespace DocumentService.API.Middleware;

/// <summary>
/// Middleware to handle validation exceptions and return proper API responses.
/// </summary>
public class ValidationExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ValidationExceptionMiddleware> _logger;

    public ValidationExceptionMiddleware(RequestDelegate next, ILogger<ValidationExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning("Validation error: {Errors}", string.Join(", ", ex.Errors.Select(e => e.ErrorMessage)));
            
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

            var response = ApiResponse.Error(
                "Validation failed",
                ex.Errors.Select(e => new ApiError(e.PropertyName, ErrorCodes.Validation, e.ErrorMessage)).ToList()
            );

            response.CorrelationId = context.GetCorrelationId();

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}

/// <summary>
/// Extension method to register ValidationExceptionMiddleware.
/// </summary>
public static class ValidationExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseValidationExceptionHandler(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ValidationExceptionMiddleware>();
    }
}

