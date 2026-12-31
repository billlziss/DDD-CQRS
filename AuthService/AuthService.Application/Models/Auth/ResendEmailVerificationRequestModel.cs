namespace AuthService.Application.Models.Auth;

/// <summary>
/// Request model for resend email verification endpoint (datum_child_api compatibility).
/// </summary>
public class ResendEmailVerificationRequestModel
{
    public int UserId { get; set; }
}
