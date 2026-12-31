using System.Text.Json;
using System.Text.Json.Nodes;
using ZissCorp.Shared.Gateway.CorrelationId;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace ZissCorp.Shared.Api.Errors;

/// <summary>
/// Adds the correlation ID to every 4xx and 5xx body a controller returns, whatever its shape.
/// Bodies that are plain text become an <see cref="ApiResponse"/>.
/// </summary>
public class CorrelatedErrorResultFilter : IAlwaysRunResultFilter
{
    private const string PropertyName = "correlationId";
    private readonly JsonSerializerOptions _jsonOptions;

    public CorrelatedErrorResultFilter(IOptions<JsonOptions> jsonOptions)
    {
        _jsonOptions = jsonOptions.Value.JsonSerializerOptions;
    }

    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not ObjectResult { Value: not null } result)
            return;

        var statusCode = result.StatusCode ?? context.HttpContext.Response.StatusCode;
        if (statusCode < StatusCodes.Status400BadRequest)
            return;

        var value = result.Value is string message
            ? ApiResponse.Error(message, new List<ApiError> { new(null, ErrorCodes.ForStatus(statusCode), message) })
            : result.Value;

        if (JsonSerializer.SerializeToNode(value, value.GetType(), _jsonOptions) is not JsonObject body)
            return;

        body[PropertyName] = context.HttpContext.GetCorrelationId();
        result.Value = body;
        result.DeclaredType = typeof(JsonObject);
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
    }
}
