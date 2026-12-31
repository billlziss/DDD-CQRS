using Microsoft.AspNetCore.Http;

namespace ZissCorp.Shared.Api.Errors;

public static class ErrorCodes
{
    public const string Validation = "VALIDATION_ERROR";

    /// <summary>
    /// Uses the same codes as <see cref="ResultErrorType"/> where one exists.
    /// </summary>
    public static string ForStatus(int statusCode) => statusCode switch
    {
        StatusCodes.Status400BadRequest => nameof(ResultErrorType.Validation),
        StatusCodes.Status401Unauthorized => nameof(ResultErrorType.Unauthorized),
        StatusCodes.Status403Forbidden => nameof(ResultErrorType.Forbidden),
        StatusCodes.Status404NotFound => nameof(ResultErrorType.NotFound),
        StatusCodes.Status409Conflict => nameof(ResultErrorType.Conflict),
        StatusCodes.Status502BadGateway => nameof(ResultErrorType.ExternalService),
        _ => $"HTTP_{statusCode}"
    };
}
