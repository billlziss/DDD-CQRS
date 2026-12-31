namespace AuthService.Application.Models.Password;

public record ForgotPasswordRequestModel(string email);

public record VerifyOneTimePasswordRequestModel(
    int user_id,
    string onetime_password);

public record ResendOneTimePasswordRequestModel(int user_id);

public record ResetPasswordRequestModel(
    int user_id,
    string password,
    string reenter_password,
    string reset_token,
    string? user_ip = null,
    string? user_agent = null);

public record ChangePasswordRequestModel(
    string current_password,
    string new_password,
    string reenter_password);



