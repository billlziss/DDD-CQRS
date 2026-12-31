using System.Security.Claims;
using AuthService.Application.Commands;
using AuthService.Application.Commands.Password;
using AuthService.Application.Constants;
using AuthService.Application.Models;
using AuthService.Application.Models.Auth;
using AuthService.Application.Models.Password;
using AuthService.Application.Queries;
using ZissCorp.Shared.Api;
using AuthService.Application.Commands.Handlers;
using AuthService.Application.Commands.Password.Handlers;
using AuthService.Application.Queries.Handlers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.API.Controllers;

[ApiController]
[Route("api/v1")]
public class AuthController : ZissCorpControllerBase
{
    private readonly RegisterCommandHandler _register;
    private readonly LoginCommandHandler _login;
    private readonly RefreshTokenCommandHandler _refreshToken;
    private readonly LogoutCommandHandler _logout;
    private readonly ValidateTokenQueryHandler _validateToken;
    private readonly GetCurrentUserQueryHandler _getCurrentUser;
    private readonly ResendMobileOtpCommandHandler _resendMobileOtp;
    private readonly VerifyMobileOtpCommandHandler _verifyMobileOtp;
    private readonly ResendEmailOtpCommandHandler _resendEmailOtp;
    private readonly VerifyEmailOtpCommandHandler _verifyEmailOtp;
    private readonly ForgotPasswordCommandHandler _forgotPassword;
    private readonly VerifyOneTimePasswordCommandHandler _verifyOneTimePassword;
    private readonly ResendOneTimePasswordCommandHandler _resendOneTimePassword;
    private readonly ResetPasswordCommandHandler _resetPassword;
    private readonly ChangePasswordCommandHandler _changePassword;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        RegisterCommandHandler register,
        LoginCommandHandler login,
        RefreshTokenCommandHandler refreshToken,
        LogoutCommandHandler logout,
        ValidateTokenQueryHandler validateToken,
        GetCurrentUserQueryHandler getCurrentUser,
        ResendMobileOtpCommandHandler resendMobileOtp,
        VerifyMobileOtpCommandHandler verifyMobileOtp,
        ResendEmailOtpCommandHandler resendEmailOtp,
        VerifyEmailOtpCommandHandler verifyEmailOtp,
        ForgotPasswordCommandHandler forgotPassword,
        VerifyOneTimePasswordCommandHandler verifyOneTimePassword,
        ResendOneTimePasswordCommandHandler resendOneTimePassword,
        ResetPasswordCommandHandler resetPassword,
        ChangePasswordCommandHandler changePassword,
        ILogger<AuthController> logger)
    {
        _register = register;
        _login = login;
        _refreshToken = refreshToken;
        _logout = logout;
        _validateToken = validateToken;
        _getCurrentUser = getCurrentUser;
        _resendMobileOtp = resendMobileOtp;
        _verifyMobileOtp = verifyMobileOtp;
        _resendEmailOtp = resendEmailOtp;
        _verifyEmailOtp = verifyEmailOtp;
        _forgotPassword = forgotPassword;
        _verifyOneTimePassword = verifyOneTimePassword;
        _resendOneTimePassword = resendOneTimePassword;
        _resetPassword = resetPassword;
        _changePassword = changePassword;
        _logger = logger;
    }

    /// <summary>
    /// Register a new user account
    /// Uses MD5 password hashing for backward compatibility
    /// </summary>
    [HttpPost("auth/register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequestModel request, CancellationToken ct)
    {
        // Map request model (DTO) to command (application layer)
        var command = new RegisterCommand
        {
            Email = request.Email,
            Password = request.Password,
            FirstName = request.FirstName,
            LastName = request.LastName,
            ConfigurationId = request.ConfigurationId,
            IsParentSiteUser = request.IsParentSiteUser
        };

        var result = await _register.HandleAsync(command, ct);
        
        // Convert AuthResult<T> to standard HTTP response
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { error = result.Error });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Authenticate user and return JWT tokens
    /// </summary>
    [HttpPost("auth/login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestModel request, CancellationToken ct)
    {
        // Map request model (DTO) to command (application layer)
        var command = new LoginCommand
        {
            Email = request.Email,
            Password = request.Password,
            Fingerprint = request.Fingerprint,
            ApiContext = request.ApiContext,
            ConfigurationId = request.ConfigurationId,
            IsSocialLogin = request.IsSocialLogin
        };

        var result = await _login.HandleAsync(command, ct);
        
        // Convert AuthResult<T> to standard HTTP response
        // Note: AuthResult<T> has Success, Data, Error, StatusCode properties
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { error = result.Error });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Refresh access token using refresh token
    /// </summary>
    [HttpPost("auth/refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestModel request, CancellationToken ct)
    {
        // Map request model (DTO) to command (application layer)
        var command = new RefreshTokenCommand
        {
            RefreshToken = request.RefreshToken,
            AccessToken = request.AccessToken,
            Fingerprint = request.Fingerprint
        };

        var result = await _refreshToken.HandleAsync(command, ct);

        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { error = result.Error });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Logout user and revoke refresh tokens
    /// User ID is extracted from JWT claims by the handler using IHttpContextAccessor
    /// </summary>
    [HttpPost("auth/logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromQuery] string? fingerprint, [FromQuery] string? apiContext, CancellationToken ct)
    {
        // Create command - handler will extract userId from HttpContext
        var command = new LogoutCommand
        {
            Fingerprint = fingerprint,
            ApiContext = apiContext
        };

        var result = await _logout.HandleAsync(command, ct);

        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { error = result.Error });
        }

        return Ok(new { message = "Logged out successfully" });
    }

    /// <summary>
    /// Validate access token (for other services to call)
    /// </summary>
    [HttpPost("auth/validate")]
    [AllowAnonymous]
    public async Task<IActionResult> Validate([FromBody] ValidateTokenRequestModel request, CancellationToken ct)
    {
        // Map request model (DTO) to query (application layer)
        var query = new ValidateTokenQuery
        {
            AccessToken = request.AccessToken
        };

        var result = await _validateToken.HandleAsync(query, ct);

        if (!result.IsValid)
        {
            return Unauthorized(new { error = result.Error });
        }

        return Ok(result);
    }

    /// <summary>
    /// Get current user info from token
    /// Token is extracted from Authorization header by the handler using IHttpContextAccessor
    /// </summary>
    [HttpGet("auth/user")]
    [Authorize]
    public async Task<IActionResult> GetCurrentUser(CancellationToken ct)
    {
        // Create empty query - handler will extract token from HttpContext
        var query = new GetCurrentUserQuery();
        var result = await _getCurrentUser.HandleAsync(query, ct);

        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { error = result.Error });
        }

        return Ok(result.Data);
    }

    /// <summary>
    /// Health check endpoint
    /// </summary>
    [HttpGet("auth/health")]
    [AllowAnonymous]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
    }

    private int? SignedInUserId()
    {
        var claim = User.FindFirst(AuthConstants.IdClaimName) ?? User.FindFirst(ClaimTypes.NameIdentifier);
        return int.TryParse(claim?.Value, out var id) ? id : null;
    }

    #region Password & OTP Management (datum_child_api compatibility)

    /// <summary>
    /// Resend mobile OTP for verification
    /// </summary>
    [HttpPost("resend-mobile-otp")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendMobileOtp([FromBody] ResendMobileOtpRequestModel request, CancellationToken ct)
    {
        var result = await _resendMobileOtp.HandleAsync(new ResendMobileOtpCommand(
            request.user_id,
            request.mobile_phone,
            request.user_ip,
            request.user_agent,
            SignedInUserId()), ct);

        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Verify mobile OTP code
    /// </summary>
    [HttpPost("verify-mobile-otp")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyMobileOtp([FromBody] VerifyMobileOtpRequestModel request, CancellationToken ct)
    {
        var result = await _verifyMobileOtp.HandleAsync(new VerifyMobileOtpCommand(
            request.user_id,
            request.otp,
            request.user_ip,
            request.user_agent,
            request.fingerprint), ct);

        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Resend email OTP for verification
    /// </summary>
    [HttpPost("resend-email-otp")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendEmailOtp([FromBody] ResendEmailOtpRequestModel request, CancellationToken ct)
    {
        var result = await _resendEmailOtp.HandleAsync(new ResendEmailOtpCommand(
            request.user_id,
            request.email,
            request.user_ip,
            request.user_agent), ct);

        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Verify email OTP code
    /// </summary>
    [HttpPost("verify-email-otp")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyEmailOtp([FromBody] VerifyEmailOtpRequestModel request, CancellationToken ct)
    {
        var result = await _verifyEmailOtp.HandleAsync(new VerifyEmailOtpCommand(
            request.user_id,
            request.email,
            request.otp,
            request.user_ip,
            request.user_agent), ct);

        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Request password reset (sends OTP via email)
    /// </summary>
    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestModel request, CancellationToken ct)
    {
        var result = await _forgotPassword.HandleAsync(new ForgotPasswordCommand(request.email), ct);
        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Verify one-time password for password reset
    /// </summary>
    [HttpPost("verify-onetime-password")]
    [AllowAnonymous]
    public async Task<IActionResult> VerifyOneTimePassword([FromBody] VerifyOneTimePasswordRequestModel request, CancellationToken ct)
    {
        var result = await _verifyOneTimePassword.HandleAsync(new VerifyOneTimePasswordCommand(request.user_id, request.onetime_password), ct);
        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Resend one-time password for password reset
    /// </summary>
    [HttpPost("resend-onetime-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResendOneTimePassword([FromBody] ResendOneTimePasswordRequestModel request, CancellationToken ct)
    {
        var result = await _resendOneTimePassword.HandleAsync(new ResendOneTimePasswordCommand(request.user_id), ct);
        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Reset password with new value
    /// </summary>
    [HttpPost("reset-password")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestModel request, CancellationToken ct)
    {
        var result = await _resetPassword.HandleAsync(new ResetPasswordCommand(
            request.user_id,
            request.password,
            request.reenter_password,
            request.reset_token,
            request.user_ip,
            request.user_agent), ct);

        return StatusCode(result.HttpStatusCode, result);
    }

    /// <summary>
    /// Change password for authenticated user
    /// </summary>
    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestModel request, CancellationToken ct)
    {
        var result = await _changePassword.HandleAsync(new ChangePasswordCommand(
            request.current_password,
            request.new_password,
            request.reenter_password), ct);

        return StatusCode(result.HttpStatusCode, result);
    }

    #endregion

    #region Additional Missing Endpoints (datum_child_api compatibility)

    /// <summary>
    /// Find user by password reset token (datum_child_api: GET /v1/find/{token}).
    /// </summary>
    [HttpGet("find/{token}")]
    [AllowAnonymous]
    public IActionResult FindByToken(string token) =>
        ApiNotImplemented("Finding a user by password reset token is not available yet.");

    /// <summary>
    /// Change email address (datum_child_api: POST /v1/change-email).
    /// </summary>
    [HttpPost("change-email")]
    [Authorize]
    public IActionResult ChangeEmail([FromBody] ChangeEmailRequestModel request) =>
        ApiNotImplemented("Changing the email address is not available yet.");

    /// <summary>
    /// Verify email token (datum_child_api: POST /v1/find-verification).
    /// </summary>
    [HttpPost("find-verification")]
    [AllowAnonymous]
    public IActionResult FindVerification([FromBody] FindVerificationRequestModel request) =>
        ApiNotImplemented("Email verification links are not available yet.  Use verify-email-otp.");

    /// <summary>
    /// Resend email verification link (datum_child_api: POST /v1/resend-email-verification).
    /// </summary>
    [HttpPost("resend-email-verification")]
    [AllowAnonymous]
    public IActionResult ResendEmailVerification([FromBody] ResendEmailVerificationRequestModel request) =>
        ApiNotImplemented("Email verification links are not available yet.  Use resend-email-otp.");

    /// <summary>
    /// Check email token validity (datum_child_api: POST /v1/check-email-token).
    /// </summary>
    [HttpPost("check-email-token")]
    [AllowAnonymous]
    public IActionResult CheckEmailToken([FromBody] CheckEmailTokenRequestModel request) =>
        ApiNotImplemented("Email verification links are not available yet.  Use verify-email-otp.");

    /// <summary>
    /// User agreement acceptance (datum_child_api: POST /v1/user-agreement).
    /// </summary>
    [HttpPost("user-agreement")]
    [Authorize]
    public IActionResult UserAgreement([FromBody] UserAgreementRequestModel request) =>
        ApiNotImplemented("The user agreement document is not available yet.");

    /// <summary>
    /// Update user profile (datum_child_api: POST /v1/profile).
    /// </summary>
    [HttpPost("profile")]
    [Authorize]
    public IActionResult UpdateProfile([FromBody] UpdateProfileRequestModel request) =>
        ApiNotImplemented("Updating the profile is not available yet.");

    /// <summary>
    /// Check mobile number validity (datum_child_api: POST /v1/check-mobile-valid).
    /// </summary>
    [HttpPost("check-mobile-valid")]
    [AllowAnonymous]
    public IActionResult CheckMobileValid([FromBody] CheckMobileValidRequestModel request) =>
        ApiNotImplemented("Checking a mobile number is not available yet.");

    /// <summary>
    /// Send inquiry email (datum_child_api: POST /v1/inquiry-email).
    /// Sends an inquiry email about advanced subscription.
    /// </summary>
    [HttpPost("inquiry-email")]
    [Authorize]
    public IActionResult InquiryEmail([FromBody] InquiryEmailRequestModel request) =>
        ApiNotImplemented("Sending an inquiry is not available yet.");

    #endregion
}

