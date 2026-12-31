namespace AuthService.Application.Models.Password;

public record ResendMobileOtpRequestModel(
    int user_id,
    string mobile_phone,
    string? user_ip = null,
    string? user_agent = null);

public record VerifyMobileOtpRequestModel(
    int user_id,
    string otp,
    string? user_ip = null,
    string? user_agent = null,
    bool? remember_me = null,
    string? fingerprint = null);

public record ResendEmailOtpRequestModel(
    int user_id,
    string email,
    string? user_ip = null,
    string? user_agent = null);

public record VerifyEmailOtpRequestModel(
    int user_id,
    string email,
    string otp,
    string? user_ip = null,
    string? user_agent = null);



