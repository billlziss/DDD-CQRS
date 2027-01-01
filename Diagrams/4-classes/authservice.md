# Class diagrams:  AuthService

Made from the C# code on main.

## Sign-in and tokens

CQRS.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class AuthController {
        <<Controller>>
    }
    class RegisterCommandHandler {
        <<Command handler>>
        -IValidator~RegisterCommand~ validator
        +HandleAsync(RegisterCommand) UserRegistrationResult
    }
    class LoginCommandHandler {
        <<Command handler>>
        -IValidator~LoginCommand~ validator
        +HandleAsync(LoginCommand) LoginResponseModel
    }
    class RefreshTokenCommandHandler {
        <<Command handler>>
        -IValidator~RefreshTokenCommand~ validator
        +HandleAsync(RefreshTokenCommand) TokenCreatedResult
    }
    class LogoutCommandHandler {
        <<Command handler>>
        -IValidator~LogoutCommand~ validator
        +HandleAsync(LogoutCommand) Unit
    }
    class ValidateTokenQueryHandler {
        <<Query handler>>
        -IValidator~ValidateTokenQuery~ validator
        +HandleAsync(ValidateTokenQuery) ValidateTokenResponse
    }
    class GetCurrentUserQueryHandler {
        <<Query handler>>
        -IValidator~GetCurrentUserQuery~ validator
        +HandleAsync(GetCurrentUserQuery) UserInfo
    }
    class IUserRepository {
        <<interface>>
        +GetByIdAsync(UserId) User
        +GetByIdWithContactMappingAsync(UserId) User
        +GetByEmailAsync(string) User
        +GetByEmailWithContactMappingAsync(string) User
        +GetByUserNameAsync(string) User
        +GetRolesAsync(User) string[]
        +CheckPasswordAsync(User, string) bool
        +InsertAsync(User) User
        +UpdateAsync(User) void
        +DeleteAsync(User) void
    }
    class IPasswordService {
        <<interface>>
        +VerifyPasswordAsync(User, string) PasswordVerificationResult
        +HashPassword(User, string) string
        +HashMd5Password(string) string
        +MigratePasswordAsync(User, string) void
    }
    class UserManager {
        <<ASP.NET Core Identity>>
    }
    class ITokenService {
        <<interface>>
        +GenerateTokensAsync(User, string[], string, ApiContext, AuthToken) TokenCreatedResult
        +RefreshTokensAsync(string, string, string) TokenCreatedResult
        +RevokeRefreshTokenAsync(UserId, string, ApiContext) void
        +ValidateTokenAsync(string) ValidateTokenResponse
        +GetUserIdFromToken(string) int
    }
    class ITenantResolutionService {
        <<interface>>
        +ResolveByActivationKeyAndSiteUrlAsync(string, string) ConfigurationInfo
        +ResolveByActivationKeyAsync(string) ConfigurationInfo
        +ResolveByIdAsync(ConfigurationId) ConfigurationInfo
        +ResolveByIdAsync(int) ConfigurationInfo
        +ValidateConfigurationAsync(int) bool
        +ValidateCredentialsAsync(string, string) bool
    }
    class UserRepository {
        <<Repository>>
    }
    class PasswordService {
        <<Service>>
    }
    class TokenService {
        <<Service>>
    }
    class TenantResolutionService {
        <<Service>>
    }
    class AuthDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    class IAuthTokenRepository {
        <<interface>>
        +GetByIdAsync(AuthTokenId) AuthToken
        +GetByRefreshTokenAsync(string) AuthToken
        +GetByUserAndFingerprintAsync(UserId, string, ApiContext) AuthToken
        +GetActiveByUserIdAsync(UserId, ApiContext) AuthToken[]
        +InsertAsync(AuthToken) AuthToken
        +UpdateAsync(AuthToken) void
        +RevokeAllForUserAsync(UserId, ApiContext) void
        +RevokeAsync(AuthTokenId) void
    }
    class ITokenBlacklistService {
        <<interface>>
        +BlacklistTokenAsync(string, DateTime) void
        +IsBlacklistedAsync(string) bool
        +BlacklistUserTokensAsync(int, DateTime) void
        +IsUserBlacklistedAsync(int, DateTime) bool
    }
    class IConfigurationRepository {
        <<interface>>
        +GetByIdAsync(ConfigurationId) Configuration
        +GetByActivationKeyAsync(string) Configuration
        +GetByActivationKeyAndSiteUrlAsync(string, string) Configuration
        +GetBySiteUrlAsync(string) Configuration
        +GetByAssociatedUserIdAsync(int) Configuration
        +GetAllActiveAsync() Configuration[]
        +ActivationKeyExistsAsync(string) bool
        +SiteUrlExistsAsync(string) bool
        +InsertAsync(Configuration) Configuration
        +UpdateAsync(Configuration) void
        +DeactivateAsync(ConfigurationId) void
    }
    class AuthTokenRepository {
        <<Repository>>
    }
    class TokenBlacklistService {
        <<Service>>
    }
    class ConfigurationRepository {
        <<Repository>>
    }
    class IMemoryCache {
        <<cache>>
    }
    AuthController --> RegisterCommandHandler
    AuthController --> LoginCommandHandler
    AuthController --> RefreshTokenCommandHandler
    AuthController --> LogoutCommandHandler
    AuthController --> ValidateTokenQueryHandler
    AuthController --> GetCurrentUserQueryHandler
    RegisterCommandHandler --> IUserRepository
    RegisterCommandHandler --> IPasswordService
    RegisterCommandHandler --> UserManager
    LoginCommandHandler --> IUserRepository
    LoginCommandHandler --> ITokenService
    LoginCommandHandler --> IPasswordService
    LoginCommandHandler --> ITenantResolutionService
    RefreshTokenCommandHandler --> ITokenService
    LogoutCommandHandler --> ITokenService
    ValidateTokenQueryHandler --> ITokenService
    ValidateTokenQueryHandler --> IUserRepository
    GetCurrentUserQueryHandler --> ITokenService
    GetCurrentUserQueryHandler --> IUserRepository
    IUserRepository <|.. UserRepository
    IPasswordService <|.. PasswordService
    ITokenService <|.. TokenService
    ITenantResolutionService <|.. TenantResolutionService
    UserRepository --> AuthDbContext
    UserRepository --> UserManager
    PasswordService --> IUserRepository
    PasswordService --> UserManager
    TokenService --> IAuthTokenRepository
    TokenService --> IUserRepository
    TokenService --> ITokenBlacklistService
    TenantResolutionService --> IConfigurationRepository
    IAuthTokenRepository <|.. AuthTokenRepository
    ITokenBlacklistService <|.. TokenBlacklistService
    IConfigurationRepository <|.. ConfigurationRepository
    AuthTokenRepository --> AuthDbContext
    TokenBlacklistService --> IMemoryCache
    ConfigurationRepository --> AuthDbContext
    style AuthController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style RegisterCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style LoginCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RefreshTokenCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style LogoutCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ValidateTokenQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetCurrentUserQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style IUserRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IPasswordService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style UserManager fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ITokenService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ITenantResolutionService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style UserRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style PasswordService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style TokenService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style TenantResolutionService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AuthDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
    style IAuthTokenRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ITokenBlacklistService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IConfigurationRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style AuthTokenRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style TokenBlacklistService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ConfigurationRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style IMemoryCache fill:#ffffff,stroke:#8a8a99,color:#1f1f28
```

## Passwords

CQRS, command side only.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class AuthController {
        <<Controller>>
    }
    class ForgotPasswordCommandHandler {
        <<Command handler>>
        +HandleAsync(ForgotPasswordCommand) PasswordResponse
    }
    class VerifyOneTimePasswordCommandHandler {
        <<Command handler>>
        +HandleAsync(VerifyOneTimePasswordCommand) PasswordResponse
    }
    class ResendOneTimePasswordCommandHandler {
        <<Command handler>>
        +HandleAsync(ResendOneTimePasswordCommand) PasswordResponse
    }
    class ResetPasswordCommandHandler {
        <<Command handler>>
        +HandleAsync(ResetPasswordCommand) PasswordResponse
    }
    class ChangePasswordCommandHandler {
        <<Command handler>>
        +HandleAsync(ChangePasswordCommand) PasswordResponse
    }
    class IUserRepository {
        <<interface>>
        +GetByIdAsync(UserId) User
        +GetByIdWithContactMappingAsync(UserId) User
        +GetByEmailAsync(string) User
        +GetByEmailWithContactMappingAsync(string) User
        +GetByUserNameAsync(string) User
        +GetRolesAsync(User) string[]
        +CheckPasswordAsync(User, string) bool
        +InsertAsync(User) User
        +UpdateAsync(User) void
        +DeleteAsync(User) void
    }
    class IPasswordResetRepository {
        <<interface>>
        +GetByUserIdAsync(int) PasswordReset
        +UpsertAsync(PasswordReset) void
        +DeleteAsync(PasswordReset) void
    }
    class ITenantResolutionService {
        <<interface>>
        +ResolveByActivationKeyAndSiteUrlAsync(string, string) ConfigurationInfo
        +ResolveByActivationKeyAsync(string) ConfigurationInfo
        +ResolveByIdAsync(ConfigurationId) ConfigurationInfo
        +ResolveByIdAsync(int) ConfigurationInfo
        +ValidateConfigurationAsync(int) bool
        +ValidateCredentialsAsync(string, string) bool
    }
    class INotificationSender {
        <<interface>>
        +SendEmailAsync(string, string, string, string) void
        +SendSmsAsync(string, string) void
    }
    class IUserVerificationRepository {
        <<interface>>
        +GetByUserIdAsync(int) UserVerification
        +GetOrCreateAsync(int, int) UserVerification
        +UpdateAsync(UserVerification) void
    }
    class IUserContactMappingRepository {
        <<interface>>
        +GetLatestByUserIdAsync(int) UserContactMapping
        +UpdateAsync(UserContactMapping) void
    }
    class IPasswordService {
        <<interface>>
        +VerifyPasswordAsync(User, string) PasswordVerificationResult
        +HashPassword(User, string) string
        +HashMd5Password(string) string
        +MigratePasswordAsync(User, string) void
    }
    class ITokenService {
        <<interface>>
        +GenerateTokensAsync(User, string[], string, ApiContext, AuthToken) TokenCreatedResult
        +RefreshTokensAsync(string, string, string) TokenCreatedResult
        +RevokeRefreshTokenAsync(UserId, string, ApiContext) void
        +ValidateTokenAsync(string) ValidateTokenResponse
        +GetUserIdFromToken(string) int
    }
    class UserRepository {
        <<Repository>>
    }
    class PasswordResetRepository {
        <<Repository>>
    }
    class TenantResolutionService {
        <<Service>>
    }
    class NotificationSender {
        <<Service>>
    }
    class UserVerificationRepository {
        <<Repository>>
    }
    class UserContactMappingRepository {
        <<Repository>>
    }
    class PasswordService {
        <<Service>>
    }
    class TokenService {
        <<Service>>
    }
    class AuthDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    class UserManager {
        <<ASP.NET Core Identity>>
    }
    class IConfigurationRepository {
        <<interface>>
        +GetByIdAsync(ConfigurationId) Configuration
        +GetByActivationKeyAsync(string) Configuration
        +GetByActivationKeyAndSiteUrlAsync(string, string) Configuration
        +GetBySiteUrlAsync(string) Configuration
        +GetByAssociatedUserIdAsync(int) Configuration
        +GetAllActiveAsync() Configuration[]
        +ActivationKeyExistsAsync(string) bool
        +SiteUrlExistsAsync(string) bool
        +InsertAsync(Configuration) Configuration
        +UpdateAsync(Configuration) void
        +DeactivateAsync(ConfigurationId) void
    }
    class IAuthTokenRepository {
        <<interface>>
        +GetByIdAsync(AuthTokenId) AuthToken
        +GetByRefreshTokenAsync(string) AuthToken
        +GetByUserAndFingerprintAsync(UserId, string, ApiContext) AuthToken
        +GetActiveByUserIdAsync(UserId, ApiContext) AuthToken[]
        +InsertAsync(AuthToken) AuthToken
        +UpdateAsync(AuthToken) void
        +RevokeAllForUserAsync(UserId, ApiContext) void
        +RevokeAsync(AuthTokenId) void
    }
    class ITokenBlacklistService {
        <<interface>>
        +BlacklistTokenAsync(string, DateTime) void
        +IsBlacklistedAsync(string) bool
        +BlacklistUserTokensAsync(int, DateTime) void
        +IsUserBlacklistedAsync(int, DateTime) bool
    }
    class ConfigurationRepository {
        <<Repository>>
    }
    class AuthTokenRepository {
        <<Repository>>
    }
    class TokenBlacklistService {
        <<Service>>
    }
    class IMemoryCache {
        <<cache>>
    }
    AuthController --> ForgotPasswordCommandHandler
    AuthController --> VerifyOneTimePasswordCommandHandler
    AuthController --> ResendOneTimePasswordCommandHandler
    AuthController --> ResetPasswordCommandHandler
    AuthController --> ChangePasswordCommandHandler
    ForgotPasswordCommandHandler --> IUserRepository
    ForgotPasswordCommandHandler --> IPasswordResetRepository
    ForgotPasswordCommandHandler --> ITenantResolutionService
    ForgotPasswordCommandHandler --> INotificationSender
    VerifyOneTimePasswordCommandHandler --> IUserRepository
    VerifyOneTimePasswordCommandHandler --> IPasswordResetRepository
    ResendOneTimePasswordCommandHandler --> IUserRepository
    ResendOneTimePasswordCommandHandler --> IPasswordResetRepository
    ResendOneTimePasswordCommandHandler --> ITenantResolutionService
    ResendOneTimePasswordCommandHandler --> INotificationSender
    ResetPasswordCommandHandler --> IUserRepository
    ResetPasswordCommandHandler --> IUserVerificationRepository
    ResetPasswordCommandHandler --> IUserContactMappingRepository
    ResetPasswordCommandHandler --> IPasswordResetRepository
    ResetPasswordCommandHandler --> IPasswordService
    ResetPasswordCommandHandler --> ITokenService
    ChangePasswordCommandHandler --> IUserRepository
    ChangePasswordCommandHandler --> IPasswordService
    IUserRepository <|.. UserRepository
    IPasswordResetRepository <|.. PasswordResetRepository
    ITenantResolutionService <|.. TenantResolutionService
    INotificationSender <|.. NotificationSender
    IUserVerificationRepository <|.. UserVerificationRepository
    IUserContactMappingRepository <|.. UserContactMappingRepository
    IPasswordService <|.. PasswordService
    ITokenService <|.. TokenService
    UserRepository --> AuthDbContext
    UserRepository --> UserManager
    PasswordResetRepository --> AuthDbContext
    TenantResolutionService --> IConfigurationRepository
    UserVerificationRepository --> AuthDbContext
    UserContactMappingRepository --> AuthDbContext
    PasswordService --> IUserRepository
    PasswordService --> UserManager
    TokenService --> IAuthTokenRepository
    TokenService --> IUserRepository
    TokenService --> ITokenBlacklistService
    IConfigurationRepository <|.. ConfigurationRepository
    IAuthTokenRepository <|.. AuthTokenRepository
    ITokenBlacklistService <|.. TokenBlacklistService
    ConfigurationRepository --> AuthDbContext
    AuthTokenRepository --> AuthDbContext
    TokenBlacklistService --> IMemoryCache
    style AuthController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style ForgotPasswordCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style VerifyOneTimePasswordCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ResendOneTimePasswordCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ResetPasswordCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ChangePasswordCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style IUserRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IPasswordResetRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ITenantResolutionService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style INotificationSender fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IUserVerificationRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IUserContactMappingRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IPasswordService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ITokenService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style UserRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style PasswordResetRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style TenantResolutionService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style NotificationSender fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style UserVerificationRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style UserContactMappingRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style PasswordService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style TokenService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AuthDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
    style UserManager fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style IConfigurationRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IAuthTokenRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ITokenBlacklistService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ConfigurationRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AuthTokenRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style TokenBlacklistService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style IMemoryCache fill:#ffffff,stroke:#8a8a99,color:#1f1f28
```

## Email and mobile codes

CQRS, command side only.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class AuthController {
        <<Controller>>
    }
    class ResendMobileOtpCommandHandler {
        <<Command handler>>
        +HandleAsync(ResendMobileOtpCommand) PasswordResponse
    }
    class VerifyMobileOtpCommandHandler {
        <<Command handler>>
        +HandleAsync(VerifyMobileOtpCommand) PasswordResponse
    }
    class ResendEmailOtpCommandHandler {
        <<Command handler>>
        +HandleAsync(ResendEmailOtpCommand) PasswordResponse
    }
    class VerifyEmailOtpCommandHandler {
        <<Command handler>>
        +HandleAsync(VerifyEmailOtpCommand) PasswordResponse
    }
    class IUserRepository {
        <<interface>>
        +GetByIdAsync(UserId) User
        +GetByIdWithContactMappingAsync(UserId) User
        +GetByEmailAsync(string) User
        +GetByEmailWithContactMappingAsync(string) User
        +GetByUserNameAsync(string) User
        +GetRolesAsync(User) string[]
        +CheckPasswordAsync(User, string) bool
        +InsertAsync(User) User
        +UpdateAsync(User) void
        +DeleteAsync(User) void
    }
    class IOtpRepository {
        <<interface>>
        +GetUserMobileOtpAsync(int) UserOtpCheck
        +UpsertUserMobileOtpAsync(UserOtpCheck) void
        +AddUserMobileOtpHistoryAsync(UserOtpCheckHistory) void
        +GetEmailOtpAsync(string) EmailOtpVerification
        +UpsertEmailOtpAsync(EmailOtpVerification) void
    }
    class IUserAddressDetailsRepository {
        <<interface>>
        +GetByUserIdAsync(int) UserAddressDetails
        +UpsertAsync(UserAddressDetails) void
    }
    class ITenantResolutionService {
        <<interface>>
        +ResolveByActivationKeyAndSiteUrlAsync(string, string) ConfigurationInfo
        +ResolveByActivationKeyAsync(string) ConfigurationInfo
        +ResolveByIdAsync(ConfigurationId) ConfigurationInfo
        +ResolveByIdAsync(int) ConfigurationInfo
        +ValidateConfigurationAsync(int) bool
        +ValidateCredentialsAsync(string, string) bool
    }
    class INotificationSender {
        <<interface>>
        +SendEmailAsync(string, string, string, string) void
        +SendSmsAsync(string, string) void
    }
    class IUserVerificationRepository {
        <<interface>>
        +GetByUserIdAsync(int) UserVerification
        +GetOrCreateAsync(int, int) UserVerification
        +UpdateAsync(UserVerification) void
    }
    class IUserContactMappingRepository {
        <<interface>>
        +GetLatestByUserIdAsync(int) UserContactMapping
        +UpdateAsync(UserContactMapping) void
    }
    class ITokenService {
        <<interface>>
        +GenerateTokensAsync(User, string[], string, ApiContext, AuthToken) TokenCreatedResult
        +RefreshTokensAsync(string, string, string) TokenCreatedResult
        +RevokeRefreshTokenAsync(UserId, string, ApiContext) void
        +ValidateTokenAsync(string) ValidateTokenResponse
        +GetUserIdFromToken(string) int
    }
    class UserRepository {
        <<Repository>>
    }
    class OtpRepository {
        <<Repository>>
    }
    class UserAddressDetailsRepository {
        <<Repository>>
    }
    class TenantResolutionService {
        <<Service>>
    }
    class NotificationSender {
        <<Service>>
    }
    class UserVerificationRepository {
        <<Repository>>
    }
    class UserContactMappingRepository {
        <<Repository>>
    }
    class TokenService {
        <<Service>>
    }
    class AuthDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    class UserManager {
        <<ASP.NET Core Identity>>
    }
    class IConfigurationRepository {
        <<interface>>
        +GetByIdAsync(ConfigurationId) Configuration
        +GetByActivationKeyAsync(string) Configuration
        +GetByActivationKeyAndSiteUrlAsync(string, string) Configuration
        +GetBySiteUrlAsync(string) Configuration
        +GetByAssociatedUserIdAsync(int) Configuration
        +GetAllActiveAsync() Configuration[]
        +ActivationKeyExistsAsync(string) bool
        +SiteUrlExistsAsync(string) bool
        +InsertAsync(Configuration) Configuration
        +UpdateAsync(Configuration) void
        +DeactivateAsync(ConfigurationId) void
    }
    class IAuthTokenRepository {
        <<interface>>
        +GetByIdAsync(AuthTokenId) AuthToken
        +GetByRefreshTokenAsync(string) AuthToken
        +GetByUserAndFingerprintAsync(UserId, string, ApiContext) AuthToken
        +GetActiveByUserIdAsync(UserId, ApiContext) AuthToken[]
        +InsertAsync(AuthToken) AuthToken
        +UpdateAsync(AuthToken) void
        +RevokeAllForUserAsync(UserId, ApiContext) void
        +RevokeAsync(AuthTokenId) void
    }
    class ITokenBlacklistService {
        <<interface>>
        +BlacklistTokenAsync(string, DateTime) void
        +IsBlacklistedAsync(string) bool
        +BlacklistUserTokensAsync(int, DateTime) void
        +IsUserBlacklistedAsync(int, DateTime) bool
    }
    class ConfigurationRepository {
        <<Repository>>
    }
    class AuthTokenRepository {
        <<Repository>>
    }
    class TokenBlacklistService {
        <<Service>>
    }
    class IMemoryCache {
        <<cache>>
    }
    AuthController --> ResendMobileOtpCommandHandler
    AuthController --> VerifyMobileOtpCommandHandler
    AuthController --> ResendEmailOtpCommandHandler
    AuthController --> VerifyEmailOtpCommandHandler
    ResendMobileOtpCommandHandler --> IUserRepository
    ResendMobileOtpCommandHandler --> IOtpRepository
    ResendMobileOtpCommandHandler --> IUserAddressDetailsRepository
    ResendMobileOtpCommandHandler --> ITenantResolutionService
    ResendMobileOtpCommandHandler --> INotificationSender
    VerifyMobileOtpCommandHandler --> IUserRepository
    VerifyMobileOtpCommandHandler --> IUserVerificationRepository
    VerifyMobileOtpCommandHandler --> IUserContactMappingRepository
    VerifyMobileOtpCommandHandler --> IOtpRepository
    VerifyMobileOtpCommandHandler --> ITokenService
    ResendEmailOtpCommandHandler --> IUserRepository
    ResendEmailOtpCommandHandler --> IUserVerificationRepository
    ResendEmailOtpCommandHandler --> IUserContactMappingRepository
    ResendEmailOtpCommandHandler --> IOtpRepository
    ResendEmailOtpCommandHandler --> ITenantResolutionService
    ResendEmailOtpCommandHandler --> INotificationSender
    VerifyEmailOtpCommandHandler --> IUserRepository
    VerifyEmailOtpCommandHandler --> IUserVerificationRepository
    VerifyEmailOtpCommandHandler --> IUserContactMappingRepository
    VerifyEmailOtpCommandHandler --> IOtpRepository
    IUserRepository <|.. UserRepository
    IOtpRepository <|.. OtpRepository
    IUserAddressDetailsRepository <|.. UserAddressDetailsRepository
    ITenantResolutionService <|.. TenantResolutionService
    INotificationSender <|.. NotificationSender
    IUserVerificationRepository <|.. UserVerificationRepository
    IUserContactMappingRepository <|.. UserContactMappingRepository
    ITokenService <|.. TokenService
    UserRepository --> AuthDbContext
    UserRepository --> UserManager
    OtpRepository --> AuthDbContext
    UserAddressDetailsRepository --> AuthDbContext
    TenantResolutionService --> IConfigurationRepository
    UserVerificationRepository --> AuthDbContext
    UserContactMappingRepository --> AuthDbContext
    TokenService --> IAuthTokenRepository
    TokenService --> IUserRepository
    TokenService --> ITokenBlacklistService
    IConfigurationRepository <|.. ConfigurationRepository
    IAuthTokenRepository <|.. AuthTokenRepository
    ITokenBlacklistService <|.. TokenBlacklistService
    ConfigurationRepository --> AuthDbContext
    AuthTokenRepository --> AuthDbContext
    TokenBlacklistService --> IMemoryCache
    style AuthController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style ResendMobileOtpCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style VerifyMobileOtpCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ResendEmailOtpCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style VerifyEmailOtpCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style IUserRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IOtpRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IUserAddressDetailsRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ITenantResolutionService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style INotificationSender fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IUserVerificationRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IUserContactMappingRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ITokenService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style UserRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style OtpRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style UserAddressDetailsRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style TenantResolutionService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style NotificationSender fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style UserVerificationRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style UserContactMappingRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style TokenService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AuthDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
    style UserManager fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style IConfigurationRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IAuthTokenRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ITokenBlacklistService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ConfigurationRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AuthTokenRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style TokenBlacklistService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style IMemoryCache fill:#ffffff,stroke:#8a8a99,color:#1f1f28
```

## Tenant lookup

Not CQRS:  a plain application service that only reads.

```mermaid
classDiagram
    direction LR
    class ConfigurationController {
        <<Controller>>
    }
    class ITenantResolutionService {
        <<interface>>
        +ResolveByActivationKeyAndSiteUrlAsync(string, string) ConfigurationInfo
        +ResolveByActivationKeyAsync(string) ConfigurationInfo
        +ResolveByIdAsync(ConfigurationId) ConfigurationInfo
        +ResolveByIdAsync(int) ConfigurationInfo
        +ValidateConfigurationAsync(int) bool
        +ValidateCredentialsAsync(string, string) bool
    }
    class TenantResolutionService {
        <<Service>>
    }
    class IConfigurationRepository {
        <<interface>>
        +GetByIdAsync(ConfigurationId) Configuration
        +GetByActivationKeyAsync(string) Configuration
        +GetByActivationKeyAndSiteUrlAsync(string, string) Configuration
        +GetBySiteUrlAsync(string) Configuration
        +GetByAssociatedUserIdAsync(int) Configuration
        +GetAllActiveAsync() Configuration[]
        +ActivationKeyExistsAsync(string) bool
        +SiteUrlExistsAsync(string) bool
        +InsertAsync(Configuration) Configuration
        +UpdateAsync(Configuration) void
        +DeactivateAsync(ConfigurationId) void
    }
    class ConfigurationRepository {
        <<Repository>>
    }
    class AuthDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    ConfigurationController --> ITenantResolutionService
    ITenantResolutionService <|.. TenantResolutionService
    TenantResolutionService --> IConfigurationRepository
    IConfigurationRepository <|.. ConfigurationRepository
    ConfigurationRepository --> AuthDbContext
    style ConfigurationController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style ITenantResolutionService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style TenantResolutionService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style IConfigurationRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ConfigurationRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AuthDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
```

## All commands

13 commands and the handler of each.

```mermaid
classDiagram
    direction LR
    class ChangePasswordCommand {
        <<Command>>
        +string CurrentPassword
        +string NewPassword
        +string ReenterPassword
    }
    class ChangePasswordCommandHandler {
        <<Command handler>>
        +HandleAsync(ChangePasswordCommand) PasswordResponse
    }
    class ForgotPasswordCommand {
        <<Command>>
        +string Email
    }
    class ForgotPasswordCommandHandler {
        <<Command handler>>
        +HandleAsync(ForgotPasswordCommand) PasswordResponse
    }
    class LoginCommand {
        <<Command>>
        +string Email
        +string Password
        +string Fingerprint
        +string ApiContext
        +int ConfigurationId
        +bool IsSocialLogin
    }
    class LoginCommandHandler {
        <<Command handler>>
        +HandleAsync(LoginCommand) LoginResponseModel
    }
    class LogoutCommand {
        <<Command>>
        +string Fingerprint
        +string ApiContext
    }
    class LogoutCommandHandler {
        <<Command handler>>
        +HandleAsync(LogoutCommand) Unit
    }
    class RefreshTokenCommand {
        <<Command>>
        +string RefreshToken
        +string AccessToken
        +string Fingerprint
    }
    class RefreshTokenCommandHandler {
        <<Command handler>>
        +HandleAsync(RefreshTokenCommand) TokenCreatedResult
    }
    class RegisterCommand {
        <<Command>>
        +string Email
        +string Password
        +string FirstName
        +string LastName
        +int ConfigurationId
        +bool IsParentSiteUser
    }
    class RegisterCommandHandler {
        <<Command handler>>
        +HandleAsync(RegisterCommand) UserRegistrationResult
    }
    class ResendEmailOtpCommand {
        <<Command>>
        +int UserId
        +string Email
        +string UserIp
        +string UserAgent
    }
    class ResendEmailOtpCommandHandler {
        <<Command handler>>
        +HandleAsync(ResendEmailOtpCommand) PasswordResponse
    }
    class ResendMobileOtpCommand {
        <<Command>>
        +int UserId
        +string MobilePhone
        +string UserIp
        +string UserAgent
        +int SignedInUserId
    }
    class ResendMobileOtpCommandHandler {
        <<Command handler>>
        +HandleAsync(ResendMobileOtpCommand) PasswordResponse
    }
    class ResendOneTimePasswordCommand {
        <<Command>>
        +int UserId
    }
    class ResendOneTimePasswordCommandHandler {
        <<Command handler>>
        +HandleAsync(ResendOneTimePasswordCommand) PasswordResponse
    }
    class ResetPasswordCommand {
        <<Command>>
        +int UserId
        +string Password
        +string ReenterPassword
        +string ResetToken
        +string UserIp
        +string UserAgent
    }
    class ResetPasswordCommandHandler {
        <<Command handler>>
        +HandleAsync(ResetPasswordCommand) PasswordResponse
    }
    class VerifyEmailOtpCommand {
        <<Command>>
        +int UserId
        +string Email
        +string Otp
        +string UserIp
        +string UserAgent
    }
    class VerifyEmailOtpCommandHandler {
        <<Command handler>>
        +HandleAsync(VerifyEmailOtpCommand) PasswordResponse
    }
    class VerifyMobileOtpCommand {
        <<Command>>
        +int UserId
        +string Otp
        +string UserIp
        +string UserAgent
        +string Fingerprint
    }
    class VerifyMobileOtpCommandHandler {
        <<Command handler>>
        +HandleAsync(VerifyMobileOtpCommand) PasswordResponse
    }
    class VerifyOneTimePasswordCommand {
        <<Command>>
        +int UserId
        +string OneTimePassword
    }
    class VerifyOneTimePasswordCommandHandler {
        <<Command handler>>
        +HandleAsync(VerifyOneTimePasswordCommand) PasswordResponse
    }
    ChangePasswordCommand ..> ChangePasswordCommandHandler : handled by
    ForgotPasswordCommand ..> ForgotPasswordCommandHandler : handled by
    LoginCommand ..> LoginCommandHandler : handled by
    LogoutCommand ..> LogoutCommandHandler : handled by
    RefreshTokenCommand ..> RefreshTokenCommandHandler : handled by
    RegisterCommand ..> RegisterCommandHandler : handled by
    ResendEmailOtpCommand ..> ResendEmailOtpCommandHandler : handled by
    ResendMobileOtpCommand ..> ResendMobileOtpCommandHandler : handled by
    ResendOneTimePasswordCommand ..> ResendOneTimePasswordCommandHandler : handled by
    ResetPasswordCommand ..> ResetPasswordCommandHandler : handled by
    VerifyEmailOtpCommand ..> VerifyEmailOtpCommandHandler : handled by
    VerifyMobileOtpCommand ..> VerifyMobileOtpCommandHandler : handled by
    VerifyOneTimePasswordCommand ..> VerifyOneTimePasswordCommandHandler : handled by
    style ChangePasswordCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ChangePasswordCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ForgotPasswordCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ForgotPasswordCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style LoginCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style LoginCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style LogoutCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style LogoutCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RefreshTokenCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RefreshTokenCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RegisterCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RegisterCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ResendEmailOtpCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ResendEmailOtpCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ResendMobileOtpCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ResendMobileOtpCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ResendOneTimePasswordCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ResendOneTimePasswordCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ResetPasswordCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ResetPasswordCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style VerifyEmailOtpCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style VerifyEmailOtpCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style VerifyMobileOtpCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style VerifyMobileOtpCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style VerifyOneTimePasswordCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style VerifyOneTimePasswordCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
```

## All queries

2 queries and the handler of each.

```mermaid
classDiagram
    direction LR
    class GetCurrentUserQuery {
        <<Query>>
    }
    class GetCurrentUserQueryHandler {
        <<Query handler>>
        +HandleAsync(GetCurrentUserQuery) UserInfo
    }
    class ValidateTokenQuery {
        <<Query>>
        +string AccessToken
    }
    class ValidateTokenQueryHandler {
        <<Query handler>>
        +HandleAsync(ValidateTokenQuery) ValidateTokenResponse
    }
    GetCurrentUserQuery ..> GetCurrentUserQueryHandler : handled by
    ValidateTokenQuery ..> ValidateTokenQueryHandler : handled by
    style GetCurrentUserQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetCurrentUserQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style ValidateTokenQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style ValidateTokenQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
```

## Domain model

AuthDbContext does not dispatch the domain events, so nothing reacts to them yet.  Dotted lines with an ID are links by ID only, not object references.  Violet = domain, grey = value object or enumeration, yellow = domain event, blue = read model.

```mermaid
classDiagram
    direction LR
    class User {
        <<Aggregate root>>
        +string FirstName
        +string LastName
        +string Guid
        +int ConfigurationId
        +bool IsSuperAuthorizedAccount
        +int UserTypeId
        +UserStatus UserStatus
        +bool IsRegistrationCompleted
        +bool IsSocial
        +int SocialMediaId
        +bool IsParentSiteUser
        +DateTime LastSiteLoginTime
        +int PasswordHashType
        +bool IsNotNewUser
        +string Title
        +string ProfileImage
        +string Bio
        +string LinkedIn
        +bool IsWebsiteVisibility
        +int DisplayOrder
        +int AdminTypeId
        +int EntityStatusId
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +UserContactMapping[] UserContactMapping
        +bool IsActive
        +bool IsLocked
        +bool IsDeleted
        +bool CanLogin
        +bool HasMd5Password
        +bool HasBcryptPassword
        +Create(...) User$
        +EnsureCanLogin() void
        +Lock() void
        +Unlock() void
        +Delete() void
        +RecordLogin() void
        +MarkAsNotNewUser() void
        +MigratePassword(string) void
        +UpdatePassword(string, int) void
        +UpdateProfile(string, string) void
        +CompleteRegistration() void
    }
    class PasswordReset {
        <<Entity>>
        +int Id
        +int UserId
        +bool IsForgot
        +DateTime OneTimePasswordExpiryDate
        +string OneTimePassword
        +int Attempt
        +int ResendAttempts
        +string Token
        +DateTime CreatedDate
        +DateTime UpdatedDate
    }
    class AuthToken {
        <<Entity>>
        +int UserId
        +string RefreshToken
        +string Fingerprint
        +ApiContext ApiContext
        +int ConfigurationId
        +DateTime LastRefreshedAt
        +DateTime ExpiresAt
        +bool IsRevoked
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +bool IsExpired
        +bool IsValid
        +Create(...) AuthToken$
        +IsExpiredWithLifetime(int) bool
        +Refresh(string, int) void
        +Revoke(string) void
        +CanBeThrottled(int) bool
        +MatchesFingerprint(string) bool
        +IsValidFingerprintFormat(string) bool$
    }
    class UserVerification {
        <<Entity>>
        +int Id
        +int UserId
        +bool IsEmailVerified
        +int EmailVerifiedBy
        +DateTime EmailVerifiedDatetime
        +bool IsMobileVerified
        +DateTime MobileVerificationDatetime
        +string VerificationId
        +bool IsAccountVerified
        +int AccountVerifiedBy
        +DateTime AccountVerifiedDatetime
        +DateTime VerificationExpiryDate
        +int AcquisitionCriteriaUpdatedBy
        +DateTime AcquisitionCriteriaDate
        +int ConfigurationId
        +int HostedConfigurationId
    }
    class UserAddressDetails {
        <<Entity>>
        +int Id
        +int UserId
        +string Street
        +string Suite
        +string City
        +string State
        +string ZipCode
        +string Address
        +string Country
        +string WorkPhone
        +string MobilePhone
    }
    class Configuration {
        <<Aggregate root>>
        +string SiteName
        +string SiteUrl
        +string ActivationKey
        +ConfigurationStatus Status
        +DateTime ActiveDate
        +DateTime ExpiredDate
        +int AssociatedUserId
        +bool IsParentSite
        +bool IsParentSiteSubscription
        +bool IsActiveChildPlugin
        +string FromEmail
        +string EmailSignature
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +bool IsActive
        +bool IsInactive
        +bool CanBeUsed
        +bool IsExpired
        +Create(...) Configuration$
        +EnsureCanBeUsed() void
        +Activate() void
        +Deactivate() void
        +SetExpiration(DateTime) void
        +NormalizeSiteUrl(string) string$
        +NormalizeActivationKey(string) string$
        +ValidateCredentials(string, string) bool
        +ValidateActivationKey(string) bool
        +UpdateSiteInfo(string, string) void
        +RegenerateActivationKey(string) void
        +SetAssociatedUser(int) void
    }
    class UserOtpCheckHistory {
        <<Entity>>
        +int Id
        +int UserId
        +string Ip
        +string Otp
        +int Status
        +DateTime CreatedDate
        +DateTime UpdatedDate
    }
    class EmailOtpVerification {
        <<Entity>>
        +int Id
        +string Email
        +string Otp
        +bool IsActive
        +bool IsVerified
        +int RetryCount
        +DateTime CreatedDate
        +DateTime LastModifiedAt
    }
    class UserContactMapping {
        <<Entity>>
        +int Id
        +int UserId
        +int UserTypeId
        +int Status
        +int SubscriptionTypeId
        +int IndustryRoleId
        +int ConfigurationId
        +int BrokerTypeId
        +int InvestorTypeId
        +User User
    }
    class UserOtpCheck {
        <<Entity>>
        +int Id
        +int UserId
        +string Ip
        +string Otp
        +DateTime OtpTime
        +DateTime OtpLastSent
        +int OtpTries
        +int Status
        +int VerificationAttempts
        +DateTime CreatedDate
        +DateTime UpdatedDate
    }
    class UserStatus {
        <<Value object>>
        +UserStatusType Value
        +int IntValue
        +bool IsActive
        +bool IsLocked
        +bool IsDeleted
        +bool CanLogin
        +From(int) UserStatus$
        +From(UserStatusType) UserStatus$
    }
    class UserId {
        <<Value object>>
        +From(int) UserId$
        +Create() UserId$
    }
    class ConfigurationStatus {
        <<Value object>>
        +ConfigurationStatusType Value
        +int IntValue
        +bool IsActive
        +bool IsInactive
        +bool CanBeUsed
        +From(int) ConfigurationStatus$
        +From(ConfigurationStatusType) ConfigurationStatus$
    }
    class AuthTokenId {
        <<Value object>>
        +From(int) AuthTokenId$
        +Create() AuthTokenId$
    }
    class ConfigurationId {
        <<Value object>>
        +From(int) ConfigurationId$
        +FromNullable(int) ConfigurationId$
        +Create() ConfigurationId$
    }
    class UserLoggedInEvent {
        <<Domain event>>
        +int UserId
        +string Email
        +string ApiContext
        +string Fingerprint
        +DateTime OccurredOn
    }
    class UserLoggedOutEvent {
        <<Domain event>>
        +int UserId
        +string ApiContext
        +bool AllSessions
        +DateTime OccurredOn
    }
    class UserPasswordChangedEvent {
        <<Domain event>>
        +int UserId
        +bool WasMigration
        +DateTime OccurredOn
    }
    class UserStatusChangedEvent {
        <<Domain event>>
        +int UserId
        +string OldStatus
        +string NewStatus
        +DateTime OccurredOn
    }
    class RefreshTokenCreatedEvent {
        <<Domain event>>
        +int TokenId
        +int UserId
        +string ApiContext
        +DateTime ExpiresAt
        +DateTime OccurredOn
    }
    class RefreshTokenRevokedEvent {
        <<Domain event>>
        +int TokenId
        +int UserId
        +string Reason
        +DateTime OccurredOn
    }
    class ConfigurationStatusChangedEvent {
        <<Domain event>>
        +int ConfigurationId
        +bool IsActive
        +DateTime OccurredOn
    }
    User --> UserStatus : UserStatus
    User "1" --> "*" UserContactMapping : UserContactMapping
    Configuration "1" <.. "*" User : ConfigurationId
    User ..> UserStatusChangedEvent : raises
    User ..> UserPasswordChangedEvent : raises
    User "1" <.. "*" PasswordReset : UserId
    User "1" <.. "*" AuthToken : UserId
    Configuration "1" <.. "*" AuthToken : ConfigurationId
    AuthToken ..> RefreshTokenRevokedEvent : raises
    User "1" <.. "*" UserVerification : UserId
    Configuration "1" <.. "*" UserVerification : ConfigurationId
    User "1" <.. "*" UserAddressDetails : UserId
    Configuration --> ConfigurationStatus : Status
    User "1" <.. "*" UserOtpCheckHistory : UserId
    UserContactMapping --> User : User
    User "1" <.. "*" UserContactMapping : UserId
    Configuration "1" <.. "*" UserContactMapping : ConfigurationId
    User "1" <.. "*" UserOtpCheck : UserId
    style User fill:#e2dcf8,stroke:#5b3fc4,color:#20124d
    style PasswordReset fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style AuthToken fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style UserVerification fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style UserAddressDetails fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style Configuration fill:#e2dcf8,stroke:#5b3fc4,color:#20124d
    style UserOtpCheckHistory fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style EmailOtpVerification fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style UserContactMapping fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style UserOtpCheck fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style UserStatus fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style UserId fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style ConfigurationStatus fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style AuthTokenId fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style ConfigurationId fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style UserLoggedInEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style UserLoggedOutEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style UserPasswordChangedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style UserStatusChangedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style RefreshTokenCreatedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style RefreshTokenRevokedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style ConfigurationStatusChangedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
```
