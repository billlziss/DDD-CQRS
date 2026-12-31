namespace UserDirectoryService.Application.Models;

/// <summary>
/// Standard error response model for API endpoints.
/// </summary>
public class ErrorResponse
{
    public string Error { get; set; } = string.Empty;

    public ErrorResponse() { }

    public ErrorResponse(string error)
    {
        Error = error;
    }
}
