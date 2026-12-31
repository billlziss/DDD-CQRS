using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;

namespace ZissCorp.Shared.Api.Errors;

public static class ErrorHandlingExtensions
{
    /// <summary>
    /// Returns malformed requests as an <see cref="ApiResponse"/> and adds the correlation ID to controller errors.
    /// </summary>
    public static IServiceCollection AddZissCorpErrorHandling(this IServiceCollection services)
    {
        services.Configure<MvcOptions>(options => options.Filters.Add<CorrelatedErrorResultFilter>());

        // PostConfigure so that it wins over the default that AddControllers registers
        services.PostConfigure<ApiBehaviorOptions>(options =>
            options.InvalidModelStateResponseFactory = context =>
                new BadRequestObjectResult(ApiResponse.Error("Validation failed", ToErrors(context.ModelState))));

        return services;
    }

    /// <summary>
    /// Adds <see cref="ErrorHandlingMiddleware"/>. Call it directly after UseCorrelationId.
    /// </summary>
    /// <param name="app">The application pipeline</param>
    /// <param name="badRequestExceptions">Domain exceptions to return as a 400 with their message</param>
    public static IApplicationBuilder UseZissCorpErrorHandling(
        this IApplicationBuilder app,
        params Type[] badRequestExceptions)
    {
        return app.UseMiddleware<ErrorHandlingMiddleware>(
            new ErrorHandlingOptions { BadRequestExceptions = badRequestExceptions });
    }

    private static List<ApiError> ToErrors(ModelStateDictionary modelState)
    {
        // When the JSON cannot be read, MVC also reports the action's parameter as missing. That only confuses callers.
        var unreadable = modelState.Keys.Any(key => key.StartsWith('$'));

        return modelState
            .Where(entry => !unreadable || entry.Key.StartsWith('$'))
            .SelectMany(entry => entry.Value!.Errors.Select(error =>
                new ApiError(ToFieldName(entry.Key), ErrorCodes.Validation, ToDescription(entry.Key, error))))
            .ToList();
    }

    private static string ToFieldName(string key) => key.StartsWith("$.") ? key[2..] : key;

    // A "$" key means the JSON could not be read. The original message names internal .NET types.
    private static string ToDescription(string key, ModelError error)
    {
        if (key.StartsWith('$'))
            return "The value is missing or has the wrong format";

        return string.IsNullOrEmpty(error.ErrorMessage) ? "The value is not valid" : error.ErrorMessage;
    }
}
