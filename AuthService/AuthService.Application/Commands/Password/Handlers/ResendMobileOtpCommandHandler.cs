using AuthService.Application.Models.Password;
using AuthService.Application.Services;
using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using MediatR;
using Microsoft.Extensions.Logging;

namespace AuthService.Application.Commands.Password.Handlers;

public class ResendMobileOtpCommandHandler : IRequestHandler<ResendMobileOtpCommand, PasswordResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IOtpRepository _otpRepository;
    private readonly IUserAddressDetailsRepository _userAddressDetailsRepository;
    private readonly ITenantResolutionService _tenantResolutionService;
    private readonly INotificationSender _notificationSender;
    private readonly ILogger<ResendMobileOtpCommandHandler> _logger;

    public ResendMobileOtpCommandHandler(
        IUserRepository userRepository,
        IOtpRepository otpRepository,
        IUserAddressDetailsRepository userAddressDetailsRepository,
        ITenantResolutionService tenantResolutionService,
        INotificationSender notificationSender,
        ILogger<ResendMobileOtpCommandHandler> logger)
    {
        _userRepository = userRepository;
        _otpRepository = otpRepository;
        _userAddressDetailsRepository = userAddressDetailsRepository;
        _tenantResolutionService = tenantResolutionService;
        _notificationSender = notificationSender;
        _logger = logger;
    }

    public async Task<PasswordResponse> Handle(ResendMobileOtpCommand request, CancellationToken ct)
    {
        if (request.UserId <= 0 || string.IsNullOrWhiteSpace(request.MobilePhone))
        {
            return PasswordResponse.Fail("Validation error", 422, new { mobile_phone = "mobile_phone is required" });
        }

        var user = await _userRepository.GetByIdWithContactMappingAsync(UserId.From(request.UserId), ct);
        if (user == null)
        {
            return new PasswordResponse
            {
                Status = "failed",
                Message = "User not found please register first",
                Errors = Array.Empty<string>(),
                Data = Array.Empty<string>(),
                Account = 0
            };
        }

        var address = await _userAddressDetailsRepository.GetByUserIdAsync(request.UserId, ct);

        // The code signs the user in, so only that user may choose a new number to send it to.
        if (request.SignedInUserId != request.UserId && !IsSameNumber(address?.MobilePhone, request.MobilePhone))
        {
            _logger.LogWarning("Mobile OTP refused for user {UserId}: number not on file and caller not signed in as that user", request.UserId);
            return PasswordResponse.Fail("Sign in to use a new mobile number.", 403);
        }

        var now = DateTime.UtcNow;
        var existingOtp = await _otpRepository.GetUserMobileOtpAsync(request.UserId, ct);
        var otpTries = 1;

        if (existingOtp != null)
        {
            var validUntil = (existingOtp.OtpLastSent ?? now).AddHours(1);
            if (MobileOtpRules.IsLocked(existingOtp, now) || (existingOtp.OtpTries >= 3 && now < validUntil))
            {
                return new PasswordResponse
                {
                    Status = "failed",
                    Message = "Your account is temporarily locked.",
                    Errors = Array.Empty<string>(),
                    Data = Array.Empty<string>(),
                    Account = 1,
                    IsDesabled = true
                };
            }

            otpTries = existingOtp.OtpTries >= 3 ? 1 : existingOtp.OtpTries + 1;
        }

        var otp = MobileOtpRules.NewCode();

        var siteName = "Datum";
        if (user.ConfigurationId.HasValue)
        {
            var cfg = await _tenantResolutionService.ResolveByIdAsync(ConfigurationId.From(user.ConfigurationId.Value), ct);
            if (cfg != null && !string.IsNullOrWhiteSpace(cfg.SiteName))
                siteName = cfg.SiteName!;
        }

        await _notificationSender.SendSmsAsync(
            request.MobilePhone,
            $"{siteName} one time verification code: {otp}",
            ct);

        var record = new UserOtpCheck
        {
            UserId = request.UserId,
            Ip = request.UserIp,
            Otp = otp,
            OtpTime = now,
            OtpLastSent = now,
            OtpTries = otpTries,
            Status = 1,
            VerificationAttempts = 0,
            UpdatedDate = now
        };

        await _otpRepository.UpsertUserMobileOtpAsync(record, ct);

        var history = new UserOtpCheckHistory
        {
            UserId = request.UserId,
            Ip = request.UserIp,
            Otp = otp,
            Status = 1,
            CreatedDate = now,
            UpdatedDate = now
        };
        await _otpRepository.AddUserMobileOtpHistoryAsync(history, ct);

        // Update user mobile phone in UserAddressDetails (legacy behavior)
        address ??= new UserAddressDetails { UserId = request.UserId };
        address.MobilePhone = request.MobilePhone;
        await _userAddressDetailsRepository.UpsertAsync(address, ct);

        return new PasswordResponse
        {
            Status = "success",
            Message = "OTP has been send successfully!",
            Errors = Array.Empty<string>(),
            Data = Array.Empty<string>(),
            Account = 0
        };
    }

    private static bool IsSameNumber(string? onFile, string requested)
    {
        var expected = Digits(onFile);
        return expected.Length > 0 && expected == Digits(requested);
    }

    private static string Digits(string? number) => new((number ?? string.Empty).Where(char.IsAsciiDigit).ToArray());
}



