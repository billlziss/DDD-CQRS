using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ZissCorp.Shared.Gateway.Cors;

public static class CorsExtensions
{
    /// <summary>
    /// Set to false when Azure API Management answers CORS, so that browsers don't get the headers twice.
    /// </summary>
    public const string EnabledKey = "Cors:Enabled";

    public const string AllowedOriginsKey = "Cors:AllowedOrigins";

    private const string PolicyName = "GatewayCors";

    /// <summary>
    /// Allows browser calls from the origins in "Cors:AllowedOrigins". No origins means no browser calls from other sites.
    /// </summary>
    public static IServiceCollection AddGatewayCors(this IServiceCollection services, IConfiguration configuration) =>
        services.AddCors(options => options.AddPolicy(PolicyName, policy =>
        {
            var allowedOrigins = configuration.GetSection(AllowedOriginsKey).Get<string[]>();
            if (allowedOrigins is { Length: > 0 })
            {
                policy.WithOrigins(allowedOrigins)
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
            }
        }));

    /// <summary>
    /// Call it before UseAuthentication, because browsers send preflight requests without credentials.
    /// </summary>
    public static IApplicationBuilder UseGatewayCors(this IApplicationBuilder app)
    {
        var configuration = app.ApplicationServices.GetRequiredService<IConfiguration>();
        return configuration.GetValue(EnabledKey, true) ? app.UseCors(PolicyName) : app;
    }
}
