# Sequence diagrams:  AuthService

Green = INSERT, amber = UPDATE, red = DELETE, blue = a read that uses more than one table.  Simple single-table reads are left out.

## Register

Tested:  the account is created, but the role never is.  The API still reports success.

Database work:  INSERT, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AuthController
    end
    box rgb(253, 240, 228) Application
        participant H as RegisterCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as User
    end
    box rgb(232, 244, 233) Infrastructure
        participant P as PasswordService
        participant I as UserManager
        participant R as UserRepository
        participant X as AuthDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  POST /api/v1/auth/register
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    rect rgb(213, 230, 252)
        H->>R:  GetByEmailAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users JOIN UserContactMapping
    end
    H->>D:  User.Create(...), adds a UserContactMapping
    H->>P:  HashPassword
    H->>D:  UpdatePassword(hash)
    rect rgb(214, 240, 214)
        Note over R,DB:  One SaveChangesAsync, one transaction
        H->>R:  InsertAsync
        R->>X:  Add, SaveChangesAsync
        X->>DB:  INSERT Users
        X->>DB:  INSERT UserContactMapping
    end
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads two tables in two queries
        H->>I:  AddToRoleAsync(user, role)
        I->>X:  look up the role
        X->>DB:  SELECT AspNetRoles
        X->>DB:  SELECT AspNetUserRoles
    end
    I-->>H:  error: security stamp is null
    Note over H:  caught and logged, so no AspNetUserRoles row is saved
    H-->>C:  result
    C-->>User:  HTTP response
```

## Sign in

Each save is its own transaction.

Database work:  INSERT, UPDATE, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AuthController
    end
    box rgb(253, 240, 228) Application
        participant H as LoginCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as User
    end
    box rgb(232, 244, 233) Infrastructure
        participant P as PasswordService
        participant T as TokenService
        participant R as Repositories
        participant X as AuthDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  POST /api/v1/auth/login
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    rect rgb(213, 230, 252)
        H->>R:  UserRepository.GetByEmailAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users JOIN UserContactMapping
    end
    opt child site
        H->>R:  ConfigurationRepository.GetByActivationKeyAndSiteUrlAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Configurations
    end
    H->>P:  VerifyPasswordAsync (MD5, then bcrypt, then Identity)
    opt old password format
        H->>P:  MigratePasswordAsync
        rect rgb(255, 236, 196)
            P->>R:  UserRepository.UpdateAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE Users (new hash)
        end
    end
    rect rgb(213, 230, 252)
        H->>R:  UserRepository.GetRolesAsync
        R->>X:  LINQ query
        X->>DB:  SELECT AspNetUserRoles JOIN AspNetRoles
    end
    H->>D:  RecordLogin()
    rect rgb(255, 236, 196)
        H->>R:  UserRepository.UpdateAsync
        R->>X:  SaveChangesAsync
        X->>DB:  UPDATE Users (last login)
    end
    H->>T:  GenerateTokensAsync
    T->>R:  AuthTokenRepository.GetByUserAndFingerprintAsync
    R->>X:  LINQ query
    X->>DB:  SELECT UserRefreshTokens
    alt known device
        rect rgb(255, 236, 196)
            T->>R:  AuthTokenRepository.UpdateAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE UserRefreshTokens
        end
    else new device
        rect rgb(214, 240, 214)
            T->>R:  AuthTokenRepository.InsertAsync
            R->>X:  Add, SaveChangesAsync
            X->>DB:  INSERT UserRefreshTokens
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Refresh the tokens

Database work:  UPDATE, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AuthController
    end
    box rgb(253, 240, 228) Application
        participant H as RefreshTokenCommandHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant T as TokenService
        participant Q as TokenBlacklistService
        participant R as Repositories
        participant X as AuthDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  POST /api/v1/auth/refresh
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>T:  RefreshTokensAsync
    T->>Q:  is the token or user signed out? (memory)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads four tables in three queries
        T->>R:  AuthTokenRepository.GetByRefreshTokenAsync
        R->>X:  LINQ query
        X->>DB:  SELECT UserRefreshTokens
        T->>R:  UserRepository.GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users
        T->>R:  UserRepository.GetRolesAsync
        R->>X:  LINQ query
        X->>DB:  SELECT AspNetUserRoles JOIN AspNetRoles
    end
    rect rgb(255, 236, 196)
        T->>R:  AuthTokenRepository.UpdateAsync
        R->>X:  SaveChangesAsync
        X->>DB:  UPDATE UserRefreshTokens
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Sign out

The sign-out list is held in memory, so it does not reach a second copy of the service.

Database work:  DELETE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AuthController
    end
    box rgb(253, 240, 228) Application
        participant H as LogoutCommandHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant T as TokenService
        participant Q as TokenBlacklistService
        participant R as AuthTokenRepository
        participant X as AuthDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  POST /api/v1/auth/logout
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>T:  RevokeRefreshTokenAsync
    T->>Q:  BlacklistUserTokensAsync (memory)
    alt device is known
        T->>R:  GetByUserAndFingerprintAsync
        R->>X:  LINQ query
        X->>DB:  SELECT UserRefreshTokens
        rect rgb(253, 214, 210)
            T->>R:  RevokeAsync
            R->>X:  Remove, SaveChangesAsync
            X->>DB:  DELETE UserRefreshTokens (this device)
        end
    else no device given
        rect rgb(253, 214, 210)
            T->>R:  RevokeAllForUserAsync
            R->>X:  Remove, SaveChangesAsync
            X->>DB:  DELETE UserRefreshTokens (all devices)
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Validate a token

The other services call this for every signed-in request.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AuthController
    end
    box rgb(253, 240, 228) Application
        participant H as ValidateTokenQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant T as TokenService
        participant R as UserRepository
        participant X as AuthDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  POST /api/v1/auth/validate
    C->>H:  HandleAsync(query)
    H->>H:  ValidateAndThrowAsync(query)
    H->>T:  ValidateTokenAsync
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads three tables in two queries
        H->>R:  GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users
        H->>R:  GetRolesAsync
        R->>X:  LINQ query
        X->>DB:  SELECT AspNetUserRoles JOIN AspNetRoles
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Get the current user

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AuthController
    end
    box rgb(253, 240, 228) Application
        participant H as GetCurrentUserQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant T as TokenService
        participant R as UserRepository
        participant X as AuthDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  GET /api/v1/auth/user
    C->>H:  HandleAsync(query)
    H->>H:  ValidateAndThrowAsync(query)
    H->>T:  ValidateTokenAsync
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads three tables in two queries
        H->>R:  GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users
        H->>R:  GetRolesAsync
        R->>X:  LINQ query
        X->>DB:  SELECT AspNetUserRoles JOIN AspNetRoles
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Change password

Database work:  UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AuthController
    end
    box rgb(253, 240, 228) Application
        participant H as ChangePasswordCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as User
    end
    box rgb(232, 244, 233) Infrastructure
        participant P as PasswordService
        participant R as UserRepository
        participant X as AuthDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  POST /api/v1/change-password
    C->>H:  HandleAsync(command)
    H->>R:  GetByIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT Users
    H->>P:  VerifyPasswordAsync(old), HashPassword(new)
    H->>D:  UpdatePassword(hash)
    Note over D:  raises UserPasswordChangedEvent, which is never dispatched
    rect rgb(255, 236, 196)
        H->>R:  UpdateAsync
        R->>X:  SaveChangesAsync
        X->>DB:  UPDATE Users
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Forgot password

Database work:  INSERT, UPDATE, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AuthController
    end
    box rgb(253, 240, 228) Application
        participant H as ForgotPasswordCommandHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as AuthDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    box rgb(248, 248, 248) Outside this service
        participant G as SendGrid
    end
    User->>C:  POST /api/v1/forgot-password
    C->>H:  HandleAsync(command)
    rect rgb(213, 230, 252)
        H->>R:  UserRepository.GetByEmailWithContactMappingAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users JOIN UserContactMapping
    end
    opt tenant headers sent
        H->>R:  ConfigurationRepository.GetByActivationKeyAndSiteUrlAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Configurations
    end
    H->>R:  PasswordResetRepository.GetByUserIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT PasswordResets
    alt first request
        rect rgb(214, 240, 214)
            H->>R:  PasswordResetRepository.UpsertAsync
            R->>X:  Add, SaveChangesAsync
            X->>DB:  INSERT PasswordResets
        end
    else asked before
        rect rgb(255, 236, 196)
            H->>R:  PasswordResetRepository.UpsertAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE PasswordResets
        end
    end
    H->>G:  SendEmailAsync(code)
    H-->>C:  result
    C-->>User:  HTTP response
```

## Resend the one-time password

Database work:  INSERT, UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AuthController
    end
    box rgb(253, 240, 228) Application
        participant H as ResendOneTimePasswordCommandHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as AuthDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    box rgb(248, 248, 248) Outside this service
        participant G as SendGrid
    end
    User->>C:  POST /api/v1/resend-onetime-password
    C->>H:  HandleAsync(command)
    H->>R:  UserRepository.GetByIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT Users
    opt tenant headers sent
        H->>R:  ConfigurationRepository.GetByActivationKeyAndSiteUrlAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Configurations
    end
    H->>R:  PasswordResetRepository.GetByUserIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT PasswordResets
    alt first request
        rect rgb(214, 240, 214)
            H->>R:  PasswordResetRepository.UpsertAsync
            R->>X:  Add, SaveChangesAsync
            X->>DB:  INSERT PasswordResets
        end
    else asked before
        rect rgb(255, 236, 196)
            H->>R:  PasswordResetRepository.UpsertAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE PasswordResets
        end
    end
    H->>G:  SendEmailAsync(code)
    H-->>C:  result
    C-->>User:  HTTP response
```

## Verify the one-time password

Database work:  UPDATE, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AuthController
    end
    box rgb(253, 240, 228) Application
        participant H as VerifyOneTimePasswordCommandHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as AuthDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  POST /api/v1/verify-onetime-password
    C->>H:  HandleAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads two tables in two queries
        H->>R:  UserRepository.GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users
        H->>R:  PasswordResetRepository.GetByUserIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT PasswordResets
    end
    alt wrong code
        rect rgb(255, 236, 196)
            H->>R:  PasswordResetRepository.UpsertAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE PasswordResets (one more attempt)
        end
    else right code
        rect rgb(255, 236, 196)
            H->>R:  PasswordResetRepository.UpsertAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE PasswordResets (reset token)
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Reset password

Four separate transactions.  A failure part way leaves the earlier changes saved.

Database work:  INSERT, UPDATE, DELETE, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AuthController
    end
    box rgb(253, 240, 228) Application
        participant H as ResetPasswordCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as User
    end
    box rgb(232, 244, 233) Infrastructure
        participant P as PasswordService
        participant T as TokenService
        participant R as Repositories
        participant X as AuthDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  POST /api/v1/reset-password
    C->>H:  HandleAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads four tables in three queries
        H->>R:  UserRepository.GetByIdWithContactMappingAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users JOIN UserContactMapping
        H->>R:  PasswordResetRepository.GetByUserIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT PasswordResets
        H->>R:  UserVerificationRepository.GetByUserIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT UserVerification
    end
    H->>H:  compare the reset token
    H->>P:  HashPassword(new)
    H->>D:  UpdatePassword(hash)
    rect rgb(255, 236, 196)
        H->>R:  UserRepository.UpdateAsync
        R->>X:  SaveChangesAsync
        X->>DB:  UPDATE Users
    end
    rect rgb(255, 236, 196)
        H->>R:  PasswordResetRepository.UpsertAsync
        R->>X:  SaveChangesAsync
        X->>DB:  UPDATE PasswordResets (token cleared)
    end
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads three tables in two queries
        H->>R:  UserContactMappingRepository.GetLatestByUserIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT UserContactMapping
        H->>R:  UserRepository.GetRolesAsync
        R->>X:  LINQ query
        X->>DB:  SELECT AspNetUserRoles JOIN AspNetRoles
    end
    H->>T:  GenerateTokensAsync
    T->>R:  AuthTokenRepository.GetByUserAndFingerprintAsync
    R->>X:  LINQ query
    X->>DB:  SELECT UserRefreshTokens
    alt known device
        rect rgb(255, 236, 196)
            T->>R:  AuthTokenRepository.UpdateAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE UserRefreshTokens
        end
    else new device
        rect rgb(214, 240, 214)
            T->>R:  AuthTokenRepository.InsertAsync
            R->>X:  Add, SaveChangesAsync
            X->>DB:  INSERT UserRefreshTokens
        end
    end
    rect rgb(253, 214, 210)
        H->>R:  PasswordResetRepository.DeleteAsync
        R->>X:  Remove, SaveChangesAsync
        X->>DB:  DELETE PasswordResets
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Resend the email code

Database work:  INSERT, UPDATE, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AuthController
    end
    box rgb(253, 240, 228) Application
        participant H as ResendEmailOtpCommandHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as AuthDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    box rgb(248, 248, 248) Outside this service
        participant G as SendGrid
    end
    User->>C:  POST /api/v1/resend-email-otp
    C->>H:  HandleAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads five tables in five queries
        H->>R:  UserRepository.GetByIdWithContactMappingAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users JOIN UserContactMapping
        H->>R:  UserVerificationRepository.GetByUserIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT UserVerification
        H->>R:  UserContactMappingRepository.GetLatestByUserIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT UserContactMapping
        H->>R:  OtpRepository.GetEmailOtpAsync
        R->>X:  LINQ query
        X->>DB:  SELECT EmailOtpVerification
        H->>R:  ConfigurationRepository.GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Configurations
    end
    H->>G:  SendEmailAsync(code)
    alt first code
        rect rgb(214, 240, 214)
            H->>R:  OtpRepository.UpsertEmailOtpAsync
            R->>X:  Add, SaveChangesAsync
            X->>DB:  INSERT EmailOtpVerification
        end
    else sent before
        rect rgb(255, 236, 196)
            H->>R:  OtpRepository.UpsertEmailOtpAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE EmailOtpVerification
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Verify the email code

Each save is its own transaction.

Database work:  INSERT, UPDATE, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AuthController
    end
    box rgb(253, 240, 228) Application
        participant H as VerifyEmailOtpCommandHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as AuthDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  POST /api/v1/verify-email-otp
    C->>H:  HandleAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads three tables in two queries
        H->>R:  UserRepository.GetByIdWithContactMappingAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users JOIN UserContactMapping
        H->>R:  OtpRepository.GetEmailOtpAsync
        R->>X:  LINQ query
        X->>DB:  SELECT EmailOtpVerification
    end
    alt wrong code
        rect rgb(255, 236, 196)
            H->>R:  OtpRepository.UpsertEmailOtpAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE EmailOtpVerification (one more attempt)
        end
        opt third wrong code
            rect rgb(255, 236, 196)
                H->>R:  UserVerificationRepository.UpdateAsync
                R->>X:  SaveChangesAsync
                X->>DB:  UPDATE UserVerification
            end
            rect rgb(255, 236, 196)
                H->>R:  UserContactMappingRepository.UpdateAsync
                R->>X:  SaveChangesAsync
                X->>DB:  UPDATE UserContactMapping (Status 2)
            end
        end
    else right code
        opt no verification row yet
            rect rgb(214, 240, 214)
                H->>R:  UserVerificationRepository.GetOrCreateAsync
                R->>X:  Add, SaveChangesAsync
                X->>DB:  INSERT UserVerification
            end
        end
        rect rgb(255, 236, 196)
            H->>R:  UserVerificationRepository.UpdateAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE UserVerification
        end
        rect rgb(255, 236, 196)
            H->>R:  UserContactMappingRepository.UpdateAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE UserContactMapping (Status 1)
        end
        rect rgb(255, 236, 196)
            H->>R:  OtpRepository.UpsertEmailOtpAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE EmailOtpVerification
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Resend the mobile code

Three separate transactions after the text message is sent.

Database work:  INSERT, UPDATE, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AuthController
    end
    box rgb(253, 240, 228) Application
        participant H as ResendMobileOtpCommandHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as AuthDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    box rgb(248, 248, 248) Outside this service
        participant G as Twilio
    end
    User->>C:  POST /api/v1/resend-mobile-otp
    C->>H:  HandleAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads five tables in four queries
        H->>R:  UserRepository.GetByIdWithContactMappingAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users JOIN UserContactMapping
        H->>R:  UserAddressDetailsRepository.GetByUserIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT UserAddressDetails
        H->>R:  OtpRepository.GetUserMobileOtpAsync
        R->>X:  LINQ query
        X->>DB:  SELECT UserOtpCheck
        H->>R:  ConfigurationRepository.GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Configurations
    end
    H->>G:  SendSmsAsync(code)
    alt first code
        rect rgb(214, 240, 214)
            H->>R:  OtpRepository.UpsertUserMobileOtpAsync
            R->>X:  Add, SaveChangesAsync
            X->>DB:  INSERT UserOtpCheck
        end
    else sent before
        rect rgb(255, 236, 196)
            H->>R:  OtpRepository.UpsertUserMobileOtpAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE UserOtpCheck
        end
    end
    rect rgb(214, 240, 214)
        H->>R:  OtpRepository.AddUserMobileOtpHistoryAsync
        R->>X:  Add, SaveChangesAsync
        X->>DB:  INSERT UserOtpCheckHistory
    end
    alt no address row yet
        rect rgb(214, 240, 214)
            H->>R:  UserAddressDetailsRepository.UpsertAsync
            R->>X:  Add, SaveChangesAsync
            X->>DB:  INSERT UserAddressDetails
        end
    else address row exists
        rect rgb(255, 236, 196)
            H->>R:  UserAddressDetailsRepository.UpsertAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE UserAddressDetails
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Verify the mobile code

Up to five separate transactions.

Database work:  INSERT, UPDATE, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AuthController
    end
    box rgb(253, 240, 228) Application
        participant H as VerifyMobileOtpCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as User
    end
    box rgb(232, 244, 233) Infrastructure
        participant T as TokenService
        participant R as Repositories
        participant X as AuthDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  POST /api/v1/verify-mobile-otp
    C->>H:  HandleAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads four tables in four queries
        H->>R:  OtpRepository.GetUserMobileOtpAsync
        R->>X:  LINQ query
        X->>DB:  SELECT UserOtpCheck
        H->>R:  UserRepository.GetByIdWithContactMappingAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users JOIN UserContactMapping
        H->>R:  UserVerificationRepository.GetOrCreateAsync
        R->>X:  LINQ query
        X->>DB:  SELECT UserVerification
        H->>R:  UserContactMappingRepository.GetLatestByUserIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT UserContactMapping
    end
    opt no verification row yet
        rect rgb(214, 240, 214)
            X->>DB:  INSERT UserVerification
        end
    end
    alt wrong code
        rect rgb(255, 236, 196)
            H->>R:  OtpRepository.UpsertUserMobileOtpAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE UserOtpCheck (one more attempt)
        end
        opt third wrong code
            rect rgb(255, 236, 196)
                H->>R:  UserVerificationRepository.UpdateAsync
                R->>X:  SaveChangesAsync
                X->>DB:  UPDATE UserVerification
            end
            rect rgb(255, 236, 196)
                H->>R:  UserContactMappingRepository.UpdateAsync
                R->>X:  SaveChangesAsync
                X->>DB:  UPDATE UserContactMapping (Status 2)
            end
        end
    else right code
        rect rgb(255, 236, 196)
            H->>R:  OtpRepository.UpsertUserMobileOtpAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE UserOtpCheck (code cleared)
        end
        rect rgb(255, 236, 196)
            H->>R:  UserVerificationRepository.UpdateAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE UserVerification
        end
        rect rgb(255, 236, 196)
            H->>R:  UserContactMappingRepository.UpdateAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE UserContactMapping (Status 1)
        end
        H->>D:  CompleteRegistration()
        rect rgb(255, 236, 196)
            H->>R:  UserRepository.UpdateAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE Users
        end
        rect rgb(213, 230, 252)
            H->>R:  UserRepository.GetRolesAsync
            R->>X:  LINQ query
            X->>DB:  SELECT AspNetUserRoles JOIN AspNetRoles
        end
        H->>T:  GenerateTokensAsync
        T->>R:  AuthTokenRepository.GetByUserAndFingerprintAsync
        R->>X:  LINQ query
        X->>DB:  SELECT UserRefreshTokens
        alt known device
            rect rgb(255, 236, 196)
                T->>R:  AuthTokenRepository.UpdateAsync
                R->>X:  SaveChangesAsync
                X->>DB:  UPDATE UserRefreshTokens
            end
        else new device
            rect rgb(214, 240, 214)
                T->>R:  AuthTokenRepository.InsertAsync
                R->>X:  Add, SaveChangesAsync
                X->>DB:  INSERT UserRefreshTokens
            end
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```
