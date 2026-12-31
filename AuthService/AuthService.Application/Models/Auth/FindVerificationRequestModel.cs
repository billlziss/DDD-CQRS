namespace AuthService.Application.Models.Auth;

/// <summary>
/// Request model for find verification endpoint (datum_child_api compatibility).
/// </summary>
public class FindVerificationRequestModel
{
    public string Token { get; set; } = string.Empty;
}
