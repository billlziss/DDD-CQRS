namespace ZissCorp.Shared.Api.Errors;

public class ErrorHandlingOptions
{
    /// <summary>
    /// Exceptions a service throws when a business rule rejects the request. Their message is returned with a 400.
    /// </summary>
    public IReadOnlyCollection<Type> BadRequestExceptions { get; init; } = Array.Empty<Type>();
}
