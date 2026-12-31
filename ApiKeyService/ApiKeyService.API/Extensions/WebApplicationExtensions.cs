using ApiKeyService.API.Middleware;
using ZissCorp.Shared.Gateway.CorrelationId;
using ZissCorp.Shared.Api.Errors;

namespace ApiKeyService.API.Extensions;

/// <summary>
/// Extension methods for configuring the web application pipeline.
/// </summary>
public static class WebApplicationExtensions
{
    /// <summary>
    /// Configures the HTTP request pipeline.
    /// </summary>
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        // Correlation ID middleware should be early in pipeline (before exception handling, logging, etc.)
        app.UseCorrelationId();
        app.UseZissCorpErrorHandling();
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.MapHealthChecks("/health");

        return app;
    }
}

