-- Creates the six DDD-CQRS databases and every table in them.
-- GENERATED from the EF Core migrations in each service. Do not edit by hand; see database/README.md.
-- Safe to run again: databases and migrations that already exist are skipped.
-- Run as a login that can create databases, for example in SSMS (open the file and press F5).

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
GO

IF DB_ID(N'Identity') IS NULL CREATE DATABASE [Identity];
GO
IF DB_ID(N'Content') IS NULL CREATE DATABASE [Content];
GO
IF DB_ID(N'Property') IS NULL CREATE DATABASE [Property];
GO
IF DB_ID(N'Document') IS NULL CREATE DATABASE [Document];
GO
IF DB_ID(N'ApiKey') IS NULL CREATE DATABASE [ApiKey];
GO
IF DB_ID(N'Enrichment') IS NULL CREATE DATABASE [Enrichment];
GO

-- ==================== Identity ====================
USE [Identity];
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [Configurations] (
        [ConfigurationId] int NOT NULL IDENTITY,
        [SiteName] nvarchar(max) NOT NULL,
        [SiteUrl] nvarchar(max) NOT NULL,
        [ActivationKey] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [ActiveDate] datetime2 NOT NULL,
        [ExpiredDate] datetime2 NULL,
        [AssociatedUserId] int NULL,
        [IsParentSite] bit NOT NULL,
        [IsParentSiteSubscription] bit NULL,
        [IsActiveChildPlugin] bit NULL,
        [FromEmail] nvarchar(max) NULL,
        [EmailSignature] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        CONSTRAINT [PK_Configurations] PRIMARY KEY ([ConfigurationId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [EmailOtpVerification] (
        [Id] int NOT NULL IDENTITY,
        [Email] nvarchar(max) NOT NULL,
        [Otp] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL,
        [IsVerified] bit NOT NULL,
        [RetryCount] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [LastModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_EmailOtpVerification] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [PasswordResets] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [IsForgot] bit NOT NULL,
        [OneTimePasswordExpiryDate] datetime2 NOT NULL,
        [OneTimePassword] nvarchar(max) NOT NULL,
        [Attempt] int NOT NULL,
        [ResendAttempts] int NOT NULL,
        [Token] nvarchar(max) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        CONSTRAINT [PK_PasswordResets] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [UserAddressDetails] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Street] nvarchar(max) NULL,
        [Suite] nvarchar(max) NULL,
        [City] nvarchar(max) NULL,
        [State] nvarchar(max) NULL,
        [ZipCode] nvarchar(max) NULL,
        [Address] nvarchar(max) NULL,
        [Country] nvarchar(max) NULL,
        [WorkPhone] nvarchar(max) NULL,
        [MobilePhone] nvarchar(max) NULL,
        CONSTRAINT [PK_UserAddressDetails] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [UserOtpCheck] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Ip] nvarchar(max) NULL,
        [Otp] nvarchar(max) NOT NULL,
        [OtpTime] datetime2 NULL,
        [OtpLastSent] datetime2 NULL,
        [OtpTries] int NOT NULL,
        [Status] int NOT NULL,
        [VerificationAttempts] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        CONSTRAINT [PK_UserOtpCheck] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [UserOtpCheckHistory] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Ip] nvarchar(max) NULL,
        [Otp] nvarchar(max) NOT NULL,
        [Status] int NOT NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        CONSTRAINT [PK_UserOtpCheckHistory] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [Users] (
        [Id] int NOT NULL IDENTITY,
        [FirstName] varchar(50) NULL,
        [LastName] varchar(50) NULL,
        [Guid] varchar(32) NULL,
        [ConfigurationId] int NULL,
        [IsSuperAuthorizedAccount] bit NULL,
        [UserTypeId] int NULL,
        [Status] int NOT NULL,
        [IsRegistrationCompleted] bit NOT NULL,
        [IsSocial] bit NOT NULL,
        [SocialMediaId] int NULL,
        [IsParentSiteUser] bit NOT NULL,
        [LastSiteLoginTime] datetime2 NULL,
        [IsNotNewUser] bit NOT NULL,
        [Title] nvarchar(max) NULL,
        [ProfileImage] nvarchar(max) NULL,
        [Bio] nvarchar(max) NULL,
        [LinkedIn] nvarchar(max) NULL,
        [IsWebsiteVisibility] bit NULL,
        [DisplayOrder] int NULL,
        [AdminTypeId] int NULL,
        [EntityStatusId] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [UpdatedDate] datetime2 NULL,
        [Username] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] varchar(255) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [Password] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [UserVerification] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [IsEmailVerified] bit NULL,
        [EmailVerifiedBy] int NULL,
        [EmailVerifiedDatetime] datetime2 NULL,
        [IsMobileVerified] bit NULL,
        [MobileVerificationDatetime] datetime2 NULL,
        [VerificationId] nvarchar(max) NULL,
        [IsAccountVerified] bit NULL,
        [AccountVerifiedBy] int NULL,
        [AccountVerifiedDatetime] datetime2 NULL,
        [VerificationExpiryDate] datetime2 NULL,
        [AcquisitionCriteriaUpdatedBy] int NULL,
        [AcquisitionCriteriaDate] datetime2 NULL,
        [ConfigurationId] int NULL,
        [HostedConfigurationId] int NULL,
        CONSTRAINT [PK_UserVerification] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] int NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] int NOT NULL,
        [RoleId] int NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] int NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [UserContactMapping] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [UserTypeId] int NULL,
        [Status] int NOT NULL,
        [SubscriptionTypeId] int NULL,
        [IndustryRoleId] int NULL,
        [ConfigurationId] int NULL,
        [BrokerTypeId] int NULL,
        [InvestorTypeId] int NULL,
        CONSTRAINT [PK_UserContactMapping] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserContactMapping_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE TABLE [UserRefreshTokens] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [RefreshToken] nvarchar(max) NULL,
        [Fingerprint] nvarchar(max) NULL,
        [LastRefreshedAt] datetime2 NOT NULL,
        [LastModifiedAt] datetime2 NULL DEFAULT (getutcdate()),
        CONSTRAINT [PK_UserRefreshTokens] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserRefreshTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Configurations_AssociatedUserId] ON [Configurations] ([AssociatedUserId]) WHERE [AssociatedUserId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserContactMapping_UserId] ON [UserContactMapping] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserRefreshTokens_UserId] ON [UserRefreshTokens] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [Users] ([NormalizedEmail]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [Users] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172659_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261231172659_InitialCreate', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_Users_ConfigurationId] ON [Users] ([ConfigurationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [Users] ADD CONSTRAINT [FK_Users_Configurations_ConfigurationId] FOREIGN KEY ([ConfigurationId]) REFERENCES [Configurations] ([ConfigurationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [Configurations] ADD CONSTRAINT [FK_Configurations_Users_AssociatedUserId] FOREIGN KEY ([AssociatedUserId]) REFERENCES [Users] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_UserAddressDetails_UserId] ON [UserAddressDetails] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [UserAddressDetails] ADD CONSTRAINT [FK_UserAddressDetails_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_PasswordResets_UserId] ON [PasswordResets] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [PasswordResets] ADD CONSTRAINT [FK_PasswordResets_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_UserOtpCheck_UserId] ON [UserOtpCheck] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [UserOtpCheck] ADD CONSTRAINT [FK_UserOtpCheck_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_UserOtpCheckHistory_UserId] ON [UserOtpCheckHistory] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [UserOtpCheckHistory] ADD CONSTRAINT [FK_UserOtpCheckHistory_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_UserVerification_UserId] ON [UserVerification] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [UserVerification] ADD CONSTRAINT [FK_UserVerification_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_UserVerification_ConfigurationId] ON [UserVerification] ([ConfigurationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [UserVerification] ADD CONSTRAINT [FK_UserVerification_Configurations_ConfigurationId] FOREIGN KEY ([ConfigurationId]) REFERENCES [Configurations] ([ConfigurationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_UserVerification_HostedConfigurationId] ON [UserVerification] ([HostedConfigurationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [UserVerification] ADD CONSTRAINT [FK_UserVerification_Configurations_HostedConfigurationId] FOREIGN KEY ([HostedConfigurationId]) REFERENCES [Configurations] ([ConfigurationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_UserContactMapping_ConfigurationId] ON [UserContactMapping] ([ConfigurationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [UserContactMapping] ADD CONSTRAINT [FK_UserContactMapping_Configurations_ConfigurationId] FOREIGN KEY ([ConfigurationId]) REFERENCES [Configurations] ([ConfigurationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE TABLE [UserWatermark] (
        [UserId] int NOT NULL,
        [LastModifiedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_UserWatermark] PRIMARY KEY ([UserId]),
        CONSTRAINT [FK_UserWatermark_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_UserWatermark_LastModifiedAt] ON [UserWatermark] ([LastModifiedAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    EXEC(N'
    CREATE TRIGGER [dbo].[trg_Users_To_UserWatermark] ON [dbo].[Users]
    AFTER INSERT, UPDATE
    AS
    BEGIN
        SET NOCOUNT ON;

        UPDATE w SET LastModifiedAt = GETUTCDATE()
        FROM [dbo].[UserWatermark] w
        INNER JOIN inserted i ON i.Id = w.UserId;

        INSERT INTO [dbo].[UserWatermark] (UserId, LastModifiedAt)
        SELECT i.Id, GETUTCDATE()
        FROM inserted i
        WHERE NOT EXISTS (SELECT 1 FROM [dbo].[UserWatermark] w WHERE w.UserId = i.Id);
    END');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261231172801_AddInferredForeignKeys', N'8.0.22');
END;
GO

COMMIT;
GO

-- ==================== Content ====================
USE [Content];
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [AcquisitionCriteriaType] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(255) NULL,
        [ModuleId] int NULL,
        [RegionId] int NULL,
        [Status] smallint NOT NULL,
        CONSTRAINT [PK_AcquisitionCriteriaType] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [BrokerType] (
        [Id] int NOT NULL IDENTITY,
        [Type] nvarchar(100) NULL,
        [Active] bit NOT NULL,
        [IsAdminType] bit NOT NULL,
        CONSTRAINT [PK_BrokerType] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [BuildingClass] (
        [Id] int NOT NULL IDENTITY,
        [Description] nvarchar(100) NULL,
        CONSTRAINT [PK_BuildingClass] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [Companies] (
        [Id] int NOT NULL IDENTITY,
        [CompanyName] nvarchar(255) NULL,
        [IsDelete] bit NOT NULL,
        CONSTRAINT [PK_Companies] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [ContactFormSubmissions] (
        [Id] int NOT NULL IDENTITY,
        [FirstName] nvarchar(50) NOT NULL,
        [LastName] nvarchar(50) NOT NULL,
        [Phone] nvarchar(20) NULL,
        [Email] nvarchar(100) NOT NULL,
        [Subject] nvarchar(200) NULL,
        [Message] nvarchar(max) NULL,
        [FilePath] nvarchar(1000) NULL,
        [FileName] nvarchar(255) NULL,
        [FileMimeType] nvarchar(100) NULL,
        [IpAddress] nvarchar(50) NULL,
        [UserAgent] nvarchar(500) NULL,
        [ConfigurationId] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [LastModifiedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_ContactFormSubmissions] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [Countries] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(10) NULL,
        [CountryName] nvarchar(100) NULL,
        CONSTRAINT [PK_Countries] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [ExchangeStatus] (
        [Id] int NOT NULL IDENTITY,
        [ExchangeStatusName] nvarchar(100) NULL,
        [Code] nvarchar(50) NULL,
        [Active] bit NOT NULL,
        CONSTRAINT [PK_ExchangeStatus] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [IndustryRole] (
        [Id] int NOT NULL IDENTITY,
        [Role] nvarchar(100) NULL,
        [DisplayOrder] smallint NULL,
        [Active] bit NOT NULL,
        CONSTRAINT [PK_IndustryRole] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [InsightDocumentTracking] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NULL,
        [InsightId] int NOT NULL,
        [UserIP] nvarchar(100) NULL,
        [DateEntered] datetime2 NOT NULL,
        [LastModifiedAt] datetime2 NULL,
        [ConfigurationId] int NULL,
        [HostedConfigurationId] int NULL,
        CONSTRAINT [PK_InsightDocumentTracking] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [InsightElementTypes] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(255) NULL,
        CONSTRAINT [PK_InsightElementTypes] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [InsightPageAccess] (
        [Id] int NOT NULL IDENTITY,
        [IndustryRoleId] int NULL,
        [UserId] int NULL,
        [Email] nvarchar(255) NULL,
        [Access] int NULL,
        [HasDefaultAccess] bit NULL,
        [ConfigurationId] int NULL,
        [ApprovedBy] int NULL,
        [ApprovedDate] datetime2 NULL,
        [RejectedBy] int NULL,
        [RejectedDate] datetime2 NULL,
        [CreatedBy] int NULL,
        [CreatedDate] datetime2 NULL,
        [UpdatedBy] int NULL,
        [UpdatedDate] datetime2 NULL,
        [LastModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_InsightPageAccess] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [InsightPageTracking] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NULL,
        [InsightId] int NOT NULL,
        [UserIP] nvarchar(100) NULL,
        [BrowseFromMobile] bit NULL,
        [DateEntered] datetime2 NOT NULL,
        [LastModifiedAt] datetime2 NULL,
        [ConfigurationId] int NULL,
        [HostedConfigurationId] int NULL,
        CONSTRAINT [PK_InsightPageTracking] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [InsightsPageTrackHistory] (
        [Id] int NOT NULL IDENTITY,
        [InsightId] int NULL,
        [UserId] int NULL,
        [UserIP] nvarchar(100) NULL,
        [Token] nvarchar(100) NULL,
        [ConfigurationId] int NULL,
        [HostedConfigurationId] int NULL,
        [Status] int NULL,
        [CreatedBy] int NULL,
        [CreatedDate] datetime2 NULL,
        CONSTRAINT [PK_InsightsPageTrackHistory] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [InvestorType] (
        [Id] int NOT NULL IDENTITY,
        [Type] nvarchar(100) NULL,
        [Active] bit NOT NULL,
        CONSTRAINT [PK_InvestorType] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [LeaseCategory] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NULL,
        CONSTRAINT [PK_LeaseCategory] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [LeaseListingType] (
        [Id] int NOT NULL IDENTITY,
        [Description] nvarchar(max) NULL,
        [Active] bit NOT NULL,
        CONSTRAINT [PK_LeaseListingType] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [Newsletters] (
        [Id] int NOT NULL IDENTITY,
        [Email] nvarchar(255) NOT NULL,
        [UserId] int NULL,
        [RequestIp] nvarchar(50) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        [LastModifiedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Newsletters] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [PreferredModules] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(255) NULL,
        [Status] smallint NOT NULL,
        CONSTRAINT [PK_PreferredModules] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [PropertyConditions] (
        [Id] int NOT NULL IDENTITY,
        [Description] nvarchar(50) NULL,
        [Active] bit NOT NULL,
        CONSTRAINT [PK_PropertyConditions] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [PropertyStatus] (
        [Id] int NOT NULL IDENTITY,
        [Description] nvarchar(100) NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_PropertyStatus] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [RateTimePeriod] (
        [Id] int NOT NULL IDENTITY,
        [Description] nvarchar(50) NULL,
        [SortOrder] int NOT NULL,
        [Active] bit NOT NULL,
        CONSTRAINT [PK_RateTimePeriod] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [SpaceNeeds] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NULL,
        [order] int NULL,
        [Active] bit NOT NULL,
        CONSTRAINT [PK_SpaceNeeds] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [States] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(10) NULL,
        [StateName] nvarchar(100) NULL,
        CONSTRAINT [PK_States] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [WPPosts] (
        [Id] int NOT NULL IDENTITY,
        [PostAuthor] int NULL,
        [PostDate] datetime2 NULL,
        [PostTitle] nvarchar(max) NULL,
        [PostExcerpt] nvarchar(max) NULL,
        [PostStatus] nvarchar(50) NULL,
        [CommentStatus] int NULL,
        [PostModified] datetime2 NULL,
        [PostContentFiltered] nvarchar(max) NULL,
        [Guid] nvarchar(500) NULL,
        [CommentCount] int NULL,
        [Authors] nvarchar(500) NULL,
        [FeaturedInsight] smallint NULL,
        [Category] nvarchar(255) NULL,
        [PostTags] nvarchar(max) NULL,
        [DocumentPermission] nvarchar(max) NULL,
        [PublishedDate] datetime2 NULL,
        [KeyPhrase] nvarchar(500) NULL,
        [MetaDescription] nvarchar(1000) NULL,
        [DisplayOrder] int NULL,
        [InsightVideoLink] nvarchar(1000) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedDate] datetime2 NULL,
        [LastModifiedAt] datetime2 NULL,
        [PostDateGMT] datetime2 NULL,
        [PostModifiedGMT] datetime2 NULL,
        [PostVisibility] smallint NULL,
        [ConfigurationId] int NULL,
        [InsightElements] int NULL,
        [HasImageRights] bit NULL,
        [PrivateListingUrl] nvarchar(500) NULL,
        [BlobStorageUrl] nvarchar(1000) NULL,
        [UrlSlug] nvarchar(500) NULL,
        [HashId] nvarchar(max) NULL,
        [SaveStatusId] int NULL,
        CONSTRAINT [PK_WPPosts] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [AcquisitionCriteriaSubType] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(255) NULL,
        [AcquisitionTypeId] int NULL,
        [Status] smallint NOT NULL,
        CONSTRAINT [PK_AcquisitionCriteriaSubType] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AcquisitionCriteriaSubType_AcquisitionCriteriaType_AcquisitionTypeId] FOREIGN KEY ([AcquisitionTypeId]) REFERENCES [AcquisitionCriteriaType] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [FeaturedInsights] (
        [Id] int NOT NULL IDENTITY,
        [InsightId] int NOT NULL,
        [ConfigurationId] int NOT NULL,
        [DisplayOrder] int NULL,
        [CreatedDate] datetime2 NULL,
        [LastModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_FeaturedInsights] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FeaturedInsights_WPPosts_InsightId] FOREIGN KEY ([InsightId]) REFERENCES [WPPosts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [InsightElements] (
        [Id] int NOT NULL IDENTITY,
        [InsightId] int NOT NULL,
        [InsightElementTypeId] int NOT NULL,
        [ElementOrder] int NULL,
        [Content] nvarchar(max) NULL,
        [LastModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_InsightElements] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InsightElements_InsightElementTypes_InsightElementTypeId] FOREIGN KEY ([InsightElementTypeId]) REFERENCES [InsightElementTypes] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_InsightElements_WPPosts_InsightId] FOREIGN KEY ([InsightId]) REFERENCES [WPPosts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [InsightImages] (
        [Id] int NOT NULL IDENTITY,
        [InsightId] int NOT NULL,
        [ImageId] nvarchar(max) NULL,
        [UserId] int NULL,
        [IsProcess] bit NULL,
        [IsDelete] bit NOT NULL,
        [CreatedDate] datetime2 NULL,
        [UniqueId] nvarchar(255) NULL,
        [Filename] nvarchar(500) NULL,
        [IsSaveFTP] bit NULL,
        [ImageMode] smallint NOT NULL,
        [Thumbnail] nvarchar(500) NULL,
        [ImageOrder] int NULL,
        [IsUploaded] bit NOT NULL,
        [LastModifiedAt] datetime2 NULL,
        [FilePath] nvarchar(1000) NULL,
        [PageCount] int NULL,
        CONSTRAINT [PK_InsightImages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InsightImages_WPPosts_InsightId] FOREIGN KEY ([InsightId]) REFERENCES [WPPosts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [InsightsMapping] (
        [Id] int NOT NULL IDENTITY,
        [InsightId] int NOT NULL,
        [ConfigurationId] int NOT NULL,
        [SaveStatusId] int NULL,
        [IsFeatured] bit NULL,
        [DisplayOrder] int NULL,
        [ModifiedByHost] bit NULL,
        [CreatedBy] int NULL,
        [CreatedDate] datetime2 NULL,
        [UpdatedBy] int NULL,
        [UpdatedDate] datetime2 NULL,
        [LastModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_InsightsMapping] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InsightsMapping_WPPosts_InsightId] FOREIGN KEY ([InsightId]) REFERENCES [WPPosts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE TABLE [InsightTags] (
        [Id] int NOT NULL IDENTITY,
        [InsightId] int NOT NULL,
        [TagName] nvarchar(255) NULL,
        [IsSelected] bit NOT NULL,
        [IsDeleted] bit NOT NULL,
        [LastModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_InsightTags] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InsightTags_WPPosts_InsightId] FOREIGN KEY ([InsightId]) REFERENCES [WPPosts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AcquisitionCriteriaSubType_AcquisitionTypeId] ON [AcquisitionCriteriaSubType] ([AcquisitionTypeId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AcquisitionCriteriaType_ModuleId] ON [AcquisitionCriteriaType] ([ModuleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AcquisitionCriteriaType_RegionId] ON [AcquisitionCriteriaType] ([RegionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ContactFormSubmissions_ConfigurationId] ON [ContactFormSubmissions] ([ConfigurationId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ContactFormSubmissions_ConfigurationId_CreatedDate] ON [ContactFormSubmissions] ([ConfigurationId], [CreatedDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ContactFormSubmissions_CreatedDate] ON [ContactFormSubmissions] ([CreatedDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ContactFormSubmissions_Email] ON [ContactFormSubmissions] ([Email]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FeaturedInsights_InsightId] ON [FeaturedInsights] ([InsightId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_InsightElements_InsightElementTypeId] ON [InsightElements] ([InsightElementTypeId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_InsightElements_InsightId] ON [InsightElements] ([InsightId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_InsightImages_InsightId] ON [InsightImages] ([InsightId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_InsightsMapping_InsightId] ON [InsightsMapping] ([InsightId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_InsightTags_InsightId] ON [InsightTags] ([InsightId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Newsletters_Email] ON [Newsletters] ([Email]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Newsletters_Email_CreatedDate] ON [Newsletters] ([Email], [CreatedDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Newsletters_UserId] ON [Newsletters] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172702_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261231172702_InitialCreate', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_InsightPageTracking_InsightId] ON [InsightPageTracking] ([InsightId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [InsightPageTracking] ADD CONSTRAINT [FK_InsightPageTracking_WPPosts_InsightId] FOREIGN KEY ([InsightId]) REFERENCES [WPPosts] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_InsightDocumentTracking_InsightId] ON [InsightDocumentTracking] ([InsightId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [InsightDocumentTracking] ADD CONSTRAINT [FK_InsightDocumentTracking_WPPosts_InsightId] FOREIGN KEY ([InsightId]) REFERENCES [WPPosts] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_InsightsPageTrackHistory_InsightId] ON [InsightsPageTrackHistory] ([InsightId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [InsightsPageTrackHistory] ADD CONSTRAINT [FK_InsightsPageTrackHistory_WPPosts_InsightId] FOREIGN KEY ([InsightId]) REFERENCES [WPPosts] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261231172801_AddInferredForeignKeys', N'8.0.22');
END;
GO

COMMIT;
GO

-- ==================== Property ====================
USE [Property];
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE TABLE [DocumentVaultListingPageAccess] (
        [Id] int NOT NULL IDENTITY,
        [IndustryRoleId] int NULL,
        [UserId] int NULL,
        [UserEmail] nvarchar(255) NULL,
        [PropertyId] int NULL,
        [Access] int NULL,
        [HasDefaultAccess] bit NULL,
        [ConfigurationId] int NULL,
        [ApprovedBy] int NULL,
        [ApprovedDate] datetime2 NULL,
        [RejectedBy] int NULL,
        [RejectedDate] datetime2 NULL,
        [CreatedBy] int NULL,
        [CreatedDate] datetime2 NULL,
        [UpdatedBy] int NULL,
        [UpdatedDate] datetime2 NULL,
        [LastModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_DocumentVaultListingPageAccess] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE TABLE [FavoriteProperty] (
        [Id] int NOT NULL IDENTITY,
        [PropertyId] int NOT NULL,
        [AdminId] int NOT NULL,
        [Favorite] bit NOT NULL,
        [ConfigurationId] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_FavoriteProperty] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE TABLE [ListingPageAccess] (
        [Id] int NOT NULL IDENTITY,
        [IndustryRoleId] int NULL,
        [UserId] int NULL,
        [Email] nvarchar(255) NULL,
        [Access] int NULL,
        [HasDefaultAccess] bit NULL,
        [ConfigurationId] int NULL,
        [ApprovedBy] int NULL,
        [ApprovedDate] datetime2 NULL,
        [RejectedBy] int NULL,
        [RejectedDate] datetime2 NULL,
        [CreatedBy] int NULL,
        [CreatedDate] datetime2 NULL,
        [UpdatedBy] int NULL,
        [UpdatedDate] datetime2 NULL,
        [LastModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_ListingPageAccess] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE TABLE [OeplPropertyTracker] (
        [Id] int NOT NULL IDENTITY,
        [PropertyId] int NOT NULL,
        [UserId] int NULL,
        [IpAddress] nvarchar(50) NULL,
        [Device] int NOT NULL,
        [ConfigurationId] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_OeplPropertyTracker] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE TABLE [Property] (
        [Id] int NOT NULL IDENTITY,
        [Name] varchar(200) NOT NULL,
        [Title] nvarchar(500) NULL,
        [MetaDescription] nvarchar(500) NULL,
        [PropertyContent] text NULL,
        [CDDescription] text NULL,
        [FeaturedImage] varchar(255) NULL,
        [BannerImage] varchar(255) NULL,
        [FeaturedImageAltText] varchar(255) NULL,
        [BannerImageAltText] varchar(255) NULL,
        [URLSlug] varchar(255) NULL,
        [PrivateURL] varchar(255) NULL,
        [PrivateURLSlug] varchar(255) NULL,
        [HashId] nvarchar(255) NULL,
        [PropertyStatusId] int NULL,
        [StatusDate] datetime2 NOT NULL,
        [EntityStatusId] int NOT NULL,
        [SaveStatusId] int NOT NULL,
        [FeaturedHome] int NOT NULL,
        [PrivateList] int NOT NULL,
        [DisplayOrder] int NOT NULL,
        [FeaturedCloseDeal] int NOT NULL,
        [FeaturedCloseDealOrder] int NOT NULL,
        [Occupancy] int NOT NULL,
        [APN] varchar(200) NULL,
        [MainVideo] varchar(255) NULL,
        [ReportDate] datetime2 NULL,
        [ConfigurationId] int NULL,
        [IsCollab] bit NULL,
        [CollabStatus] smallint NOT NULL,
        [ShowVideoInPageBanner] bit NOT NULL,
        [ShowVideoInPhotoReel] bit NOT NULL,
        [IsImageRight] bit NOT NULL,
        [ImageRightDate] datetime2 NOT NULL,
        [ImageRightBy] int NOT NULL,
        [EncumbranceTypeId] int NOT NULL,
        [HotelAssetTypeId] int NOT NULL,
        [HotelClassificationTypeId] int NOT NULL,
        [LaborTypeId] int NOT NULL,
        [OwnershipInterestTypeId] int NOT NULL,
        [LeaseCategoryId] int NULL,
        [IsMigrated] bit NULL,
        [IsDocumentVaultNotificationEnabled] bit NULL,
        [IsCustomWebsite] bit NULL,
        [CreatedBy] int NOT NULL,
        [UpdatedBy] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_Property] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE TABLE [PropertyAddress] (
        [Id] int NOT NULL IDENTITY,
        [PropertyId] int NOT NULL,
        [Address1] nvarchar(255) NULL,
        [Address2] nvarchar(255) NULL,
        [City] nvarchar(100) NULL,
        [State] nvarchar(100) NULL,
        [Country] nvarchar(100) NULL,
        [ZipCode] nvarchar(20) NULL,
        [SubMarket] nvarchar(100) NULL,
        [Latitude] decimal(18,8) NULL,
        [Longitude] decimal(18,8) NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedBy] int NULL,
        [DeletedDate] datetime2 NULL,
        [CreatedBy] int NOT NULL,
        [UpdatedBy] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_PropertyAddress] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE TABLE [PropertyAgents] (
        [Id] int NOT NULL IDENTITY,
        [PropertyId] int NOT NULL,
        [AgentId] int NOT NULL,
        [SortOrder] smallint NOT NULL DEFAULT CAST(0 AS smallint),
        [EntityStatusId] int NOT NULL DEFAULT 1,
        [IsNotificationEnabled] bit NOT NULL DEFAULT CAST(0 AS bit),
        [IsCANotificationEnabled] bit NOT NULL DEFAULT CAST(0 AS bit),
        [IsAdditionalAgent] bit NOT NULL DEFAULT CAST(0 AS bit),
        [ListingPageAccess] bit NOT NULL DEFAULT CAST(1 AS bit),
        [CreatedBy] int NOT NULL,
        [UpdatedBy] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_PropertyAgents] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE TABLE [PropertyFinancialDetails] (
        [Id] int NOT NULL IDENTITY,
        [PropertyId] int NOT NULL,
        [Price] decimal(18,2) NULL,
        [PricePSF] decimal(18,2) NULL,
        [AskingPrice] decimal(18,2) NOT NULL,
        [AcresPrice] decimal(18,2) NULL,
        [IsUnpriced] bit NOT NULL,
        [IsConfidential] bit NOT NULL,
        [IsSaleConfidentialPSF] bit NOT NULL,
        [T12CapRate] decimal(18,4) NULL,
        [InPlaceCapRate] decimal(18,4) NULL,
        [Year1CapRate] decimal(18,4) NULL,
        [MarkToMarketCapRate] decimal(18,4) NULL,
        [StabilizedCapRate] decimal(18,4) NULL,
        [InPlaceNOI] int NULL,
        [Year1NOI] int NULL,
        [T12NOI] int NULL,
        [StabilizedNOI] int NULL,
        [InPlaceRents] nvarchar(100) NULL,
        [MarketRents] nvarchar(100) NULL,
        [AvgInPlaceRentsBelowMarket] decimal(18,2) NULL,
        [InvestmentPeriod] int NULL,
        [LeveredIRR] decimal(18,4) NULL,
        [UnleveredIRR] decimal(18,4) NULL,
        [ReturnOnCost] decimal(18,4) NULL,
        [CashOnCash] decimal(18,4) NULL,
        [Yr10EquityMultiple] decimal(18,4) NULL,
        [YrlRR10] nvarchar(50) NULL,
        [GRM] decimal(18,4) NULL,
        [PotentialGRM] decimal(18,4) NULL,
        [Walt] decimal(18,2) NULL,
        [CapitalInvested] decimal(18,2) NULL,
        [ADR] decimal(18,2) NULL,
        [RevPAR] decimal(18,2) NULL,
        [CreatedBy] int NOT NULL,
        [UpdatedBy] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_PropertyFinancialDetails] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE TABLE [PropertyHighlights] (
        [Id] int NOT NULL IDENTITY,
        [PropertyId] int NOT NULL,
        [EntityStatusId] int NOT NULL,
        [Icon] nvarchar(50) NOT NULL,
        [Field] nvarchar(100) NOT NULL,
        [DisplayLabel] nvarchar(200) NOT NULL,
        [SortingOrder] smallint NOT NULL,
        [LastModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_PropertyHighlights] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE TABLE [PropertyListingSetting] (
        [Id] int NOT NULL IDENTITY,
        [PropertyId] int NOT NULL,
        [PrivacyLevelId] int NULL,
        [LastModifiedAt] datetime2 NULL,
        CONSTRAINT [PK_PropertyListingSetting] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE TABLE [TeamSubCategory] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(256) NULL,
        [ConfigurationId] int NULL,
        [IsDeleted] bit NOT NULL,
        CONSTRAINT [PK_TeamSubCategory] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE TABLE [TourRequests] (
        [Id] int NOT NULL IDENTITY,
        [PropertyId] int NOT NULL,
        [UserId] int NULL,
        [Name] nvarchar(200) NOT NULL,
        [Email] nvarchar(255) NOT NULL,
        [Subject] nvarchar(500) NOT NULL,
        [Message] nvarchar(max) NOT NULL,
        [IpAddress] nvarchar(50) NULL,
        [CreatedDate] datetime2 NOT NULL,
        [LastModifiedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_TourRequests] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE TABLE [UserLicense] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [State] nvarchar(100) NULL,
        [Text] nvarchar(500) NULL,
        CONSTRAINT [PK_UserLicense] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE TABLE [UserNotifications] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [IsRead] bit NOT NULL,
        [EntityStatusId] int NULL,
        [TypeId] int NULL,
        [PropertyId] int NULL,
        [RelatedUserId] int NULL,
        [ConfigurationId] int NULL,
        [AdditionalData] nvarchar(max) NULL,
        [LastModifiedAt] datetime2 NULL,
        [HostedConfigurationId] int NULL,
        [CreatedDate] datetime2 NULL,
        [InsightId] int NULL,
        [DDRequestedId] int NULL,
        [InsightPageId] int NULL,
        [ListingPageId] int NULL,
        [NoteMentionedId] int NULL,
        [OMRequestedId] int NULL,
        [PrivacyPageRequestedId] int NULL,
        CONSTRAINT [PK_UserNotifications] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE TABLE [UserTeamCategories] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [TeamCategoryId] int NOT NULL,
        CONSTRAINT [PK_UserTeamCategories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserTeamCategories_TeamSubCategory_TeamCategoryId] FOREIGN KEY ([TeamCategoryId]) REFERENCES [TeamSubCategory] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_DocumentVaultListingPageAccess_IndustryRoleId_PropertyId] ON [DocumentVaultListingPageAccess] ([IndustryRoleId], [PropertyId]) WHERE [IndustryRoleId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_DocumentVaultListingPageAccess_PropertyId] ON [DocumentVaultListingPageAccess] ([PropertyId]) WHERE [PropertyId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_DocumentVaultListingPageAccess_UserId_PropertyId] ON [DocumentVaultListingPageAccess] ([UserId], [PropertyId]) WHERE [UserId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_FavoriteProperty_AdminId_PropertyId] ON [FavoriteProperty] ([AdminId], [PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_FavoriteProperty_ConfigurationId] ON [FavoriteProperty] ([ConfigurationId]) WHERE [ConfigurationId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FavoriteProperty_PropertyId] ON [FavoriteProperty] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_ListingPageAccess_ConfigurationId] ON [ListingPageAccess] ([ConfigurationId]) WHERE [ConfigurationId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_ListingPageAccess_IndustryRoleId_ConfigurationId] ON [ListingPageAccess] ([IndustryRoleId], [ConfigurationId]) WHERE [IndustryRoleId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_ListingPageAccess_UserId_ConfigurationId] ON [ListingPageAccess] ([UserId], [ConfigurationId]) WHERE [UserId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_OeplPropertyTracker_ConfigurationId] ON [OeplPropertyTracker] ([ConfigurationId]) WHERE [ConfigurationId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OeplPropertyTracker_PropertyId] ON [OeplPropertyTracker] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_OeplPropertyTracker_UserId] ON [OeplPropertyTracker] ([UserId]) WHERE [UserId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Property_ConfigurationId] ON [Property] ([ConfigurationId]) WHERE [ConfigurationId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Property_HashId] ON [Property] ([HashId]) WHERE [HashId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Property_PropertyStatusId] ON [Property] ([PropertyStatusId]) WHERE [PropertyStatusId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_Property_URLSlug] ON [Property] ([URLSlug]) WHERE [URLSlug] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_PropertyAddress_City] ON [PropertyAddress] ([City]) WHERE [City] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PropertyAddress_PropertyId] ON [PropertyAddress] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_PropertyAddress_State] ON [PropertyAddress] ([State]) WHERE [State] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_PropertyAddress_ZipCode] ON [PropertyAddress] ([ZipCode]) WHERE [ZipCode] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PropertyAgents_AgentId] ON [PropertyAgents] ([AgentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PropertyAgents_PropertyId] ON [PropertyAgents] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PropertyAgents_PropertyId_EntityStatusId] ON [PropertyAgents] ([PropertyId], [EntityStatusId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PropertyFinancialDetails_PropertyId] ON [PropertyFinancialDetails] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PropertyHighlights_PropertyId] ON [PropertyHighlights] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PropertyHighlights_PropertyId_EntityStatusId] ON [PropertyHighlights] ([PropertyId], [EntityStatusId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PropertyHighlights_PropertyId_SortingOrder] ON [PropertyHighlights] ([PropertyId], [SortingOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PropertyListingSetting_PropertyId] ON [PropertyListingSetting] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TourRequests_CreatedDate] ON [TourRequests] ([CreatedDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TourRequests_PropertyId] ON [TourRequests] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TourRequests_PropertyId_CreatedDate] ON [TourRequests] ([PropertyId], [CreatedDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TourRequests_UserId] ON [TourRequests] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_UserNotifications_ConfigurationId] ON [UserNotifications] ([ConfigurationId]) WHERE [ConfigurationId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    EXEC(N'CREATE INDEX [IX_UserNotifications_TypeId] ON [UserNotifications] ([TypeId]) WHERE [TypeId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserNotifications_UserId] ON [UserNotifications] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserTeamCategories_TeamCategoryId] ON [UserTeamCategories] ([TeamCategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172706_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261231172706_InitialCreate', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [PropertyAddress] ADD CONSTRAINT [FK_PropertyAddress_Property_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [Property] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [PropertyAgents] ADD CONSTRAINT [FK_PropertyAgents_Property_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [Property] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [PropertyFinancialDetails] ADD CONSTRAINT [FK_PropertyFinancialDetails_Property_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [Property] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [PropertyHighlights] ADD CONSTRAINT [FK_PropertyHighlights_Property_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [Property] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [PropertyListingSetting] ADD CONSTRAINT [FK_PropertyListingSetting_Property_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [Property] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [FavoriteProperty] ADD CONSTRAINT [FK_FavoriteProperty_Property_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [Property] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [OeplPropertyTracker] ADD CONSTRAINT [FK_OeplPropertyTracker_Property_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [Property] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [TourRequests] ADD CONSTRAINT [FK_TourRequests_Property_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [Property] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_UserNotifications_PropertyId] ON [UserNotifications] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [UserNotifications] ADD CONSTRAINT [FK_UserNotifications_Property_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [Property] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [DocumentVaultListingPageAccess] ADD CONSTRAINT [FK_DocumentVaultListingPageAccess_Property_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [Property] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE TABLE [PropertyPressRelease] (
        [Id] int NOT NULL IDENTITY,
        [PropertyId] int NOT NULL,
        [IsPressReleaseFile] int NOT NULL,
        [PressReleaseFile] nvarchar(500) NULL,
        [PressReleaseLink] nvarchar(1000) NULL,
        CONSTRAINT [PK_PropertyPressRelease] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PropertyPressRelease_Property_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [Property] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_PropertyPressRelease_PropertyId] ON [PropertyPressRelease] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE TABLE [PressreleaseHistory] (
        [Id] int NOT NULL IDENTITY,
        [PropertyId] int NOT NULL,
        [UserId] int NOT NULL,
        [FileName] nvarchar(1000) NOT NULL,
        [IP] nvarchar(50) NOT NULL,
        [CreateDate] datetime2 NOT NULL,
        [ConfigurationId] int NOT NULL,
        CONSTRAINT [PK_PressreleaseHistory] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PressreleaseHistory_Property_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [Property] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_PressreleaseHistory_PropertyId] ON [PressreleaseHistory] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261231172801_AddInferredForeignKeys', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231193137_AddPropertySearchTables'
)
BEGIN
    CREATE TABLE [PropertyAcquisitionCriteria] (
        [Id] int NOT NULL IDENTITY,
        [PropertyId] int NOT NULL,
        [AcquisitionCriteriaTypeId] int NOT NULL,
        [AcquisitionCriteriaSubTypeId] int NULL,
        CONSTRAINT [PK_PropertyAcquisitionCriteria] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PropertyAcquisitionCriteria_Property_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [Property] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231193137_AddPropertySearchTables'
)
BEGIN
    CREATE TABLE [PropertyPhysicalDetails] (
        [Id] int NOT NULL IDENTITY,
        [PropertyId] int NOT NULL,
        [PropertyAddressId] int NULL,
        [Building] nvarchar(100) NULL,
        [SqFeet] decimal(18,2) NOT NULL,
        [YearBuilt] smallint NULL,
        [YearRenovated] int NULL,
        [LotSize] decimal(18,4) NOT NULL,
        [Stories] nvarchar(100) NULL,
        [FloorPlates] nvarchar(100) NULL,
        [Elevators] nvarchar(100) NULL,
        [ParkingRatio] nvarchar(100) NULL,
        [TotalParking] int NULL,
        [ParkingStalls] int NULL,
        [ZoningType] nvarchar(100) NULL,
        [ZoningTypeId] int NULL,
        [BuildingClassId] int NULL,
        [AvailableSpace] decimal(18,2) NULL,
        [Occupancy] int NULL,
        [LoadFactorPercent] decimal(18,4) NULL,
        [OperatingExpensesPerSF] decimal(18,2) NULL,
        [APN] nvarchar(100) NULL,
        [OwnershipInterestTypeId] int NULL,
        [OfficePercentage] decimal(18,4) NULL,
        [ClearHeightMinMax] nvarchar(100) NULL,
        [DockHighDoors] int NULL,
        [GradeLevelDoors] int NULL,
        [ColumnSpacingFt] nvarchar(100) NULL,
        [TruckCourtDepthFt] int NULL,
        [OutdoorStorageSF] decimal(18,2) NULL,
        [FloorLoadingPSF] decimal(18,2) NULL,
        [SprinklerTypeId] int NULL,
        [PowerSupply] nvarchar(100) NULL,
        [InlineSF] decimal(18,2) NULL,
        [FrontageFt] int NULL,
        [TrafficCount] int NULL,
        [CoTenancyClauses] nvarchar(500) NULL,
        [SignageRightsId] int NULL,
        [AvgUnitSizeSf] int NULL,
        [AvgRentMo] decimal(18,2) NULL,
        [TwelveMonthLeaseExp] decimal(18,2) NULL,
        [DevelopableAcres] decimal(18,4) NULL,
        [EntitlementId] int NULL,
        [TopographyId] int NULL,
        [AccessFrontage] nvarchar(500) NULL,
        [HighestBestUse] nvarchar(500) NULL,
        [LotDimensions] nvarchar(100) NULL,
        [Beds] int NULL,
        [Rooms] int NULL,
        [OperatingRooms] int NULL,
        [MeetingSpaceSf] int NULL,
        [FbOutlets] nvarchar(500) NULL,
        [ClimateControlledId] int NULL,
        [DriveupAccessId] int NULL,
        [PueRatio] decimal(18,4) NULL,
        [PowerCapacityMw] decimal(18,2) NULL,
        [AvailablePowerMw] decimal(18,2) NULL,
        [CoolingRedundancyId] int NULL,
        [GeneratorBackupId] int NULL,
        [NoOfStages] int NULL,
        [CeilingHeightFt] int NULL,
        [LoadingDockId] int NULL,
        [PowerSupplyAmps] int NULL,
        [DressingRooms] int NULL,
        [OfficeSf] int NULL,
        [PetPolicyId] int NULL,
        [GrossLeasableArea] decimal(18,2) NULL,
        [AvailableGLA] decimal(18,2) NULL,
        [TotalUnits] decimal(18,2) NULL,
        [AvailableUnits] decimal(18,2) NULL,
        [TotalAcres] decimal(18,4) NULL,
        [BuildingSF] decimal(18,2) NULL,
        [AvailableBuildingSF] decimal(18,2) NULL,
        [TotalRooms] int NULL,
        [AvailableRooms] int NULL,
        [WhiteSpaceSF] decimal(18,2) NULL,
        [AvailableWhiteSpaceSF] decimal(18,2) NULL,
        [StageSF] decimal(18,2) NULL,
        [AvailableStageSF] decimal(18,2) NULL,
        [SortOrder] int NULL,
        [CreatedBy] int NOT NULL,
        [UpdatedBy] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_PropertyPhysicalDetails] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PropertyPhysicalDetails_PropertyAddress_PropertyAddressId] FOREIGN KEY ([PropertyAddressId]) REFERENCES [PropertyAddress] ([Id]),
        CONSTRAINT [FK_PropertyPhysicalDetails_Property_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [Property] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231193137_AddPropertySearchTables'
)
BEGIN
    CREATE UNIQUE INDEX [IX_PropertyAcquisitionCriteria_PropertyId_AcquisitionCriteriaTypeId_AcquisitionCriteriaSubTypeId] ON [PropertyAcquisitionCriteria] ([PropertyId], [AcquisitionCriteriaTypeId], [AcquisitionCriteriaSubTypeId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231193137_AddPropertySearchTables'
)
BEGIN
    CREATE INDEX [IX_PropertyPhysicalDetails_PropertyAddressId] ON [PropertyPhysicalDetails] ([PropertyAddressId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231193137_AddPropertySearchTables'
)
BEGIN
    CREATE INDEX [IX_PropertyPhysicalDetails_PropertyId] ON [PropertyPhysicalDetails] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231193137_AddPropertySearchTables'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261231193137_AddPropertySearchTables', N'8.0.22');
END;
GO

COMMIT;
GO

-- ==================== Document ====================
USE [Document];
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE TABLE [DatumDirectory] (
        [Id] int NOT NULL IDENTITY,
        [PropertyId] int NOT NULL,
        [ParentId] int NULL,
        [Name] nvarchar(500) NOT NULL,
        [BlobContainer] nvarchar(500) NULL,
        [BlobPath] nvarchar(1000) NULL,
        [SortOrder] int NOT NULL DEFAULT 0,
        [EntityStatusId] int NOT NULL DEFAULT 1,
        [ConfigurationId] int NULL,
        [AccessLevel] int NOT NULL DEFAULT 1,
        [CreatedBy] int NULL,
        [UpdatedBy] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_DatumDirectory] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE TABLE [DatumDirectoryFile] (
        [Id] int NOT NULL IDENTITY,
        [DirectoryId] int NOT NULL,
        [PropertyId] int NOT NULL,
        [FileName] nvarchar(500) NOT NULL,
        [OriginalFileName] nvarchar(500) NULL,
        [BlobPath] nvarchar(1000) NULL,
        [ContentType] nvarchar(100) NULL,
        [FileSize] bigint NULL,
        [SortOrder] int NOT NULL DEFAULT 0,
        [EntityStatusId] int NOT NULL DEFAULT 1,
        [ConfigurationId] int NULL,
        [CreatedBy] int NULL,
        [UpdatedBy] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_DatumDirectoryFile] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE TABLE [DocumentVault] (
        [Id] int NOT NULL IDENTITY,
        [PropertyId] int NOT NULL,
        [UserId] int NOT NULL,
        [DirectoryFileId] int NULL,
        [FilePath] nvarchar(1000) NULL,
        [DocumentType] nvarchar(50) NOT NULL,
        [DownloadDateTime] datetime2 NOT NULL,
        [ConfigurationId] int NULL,
        [HostedConfigurationId] int NULL,
        [UserIpAddress] nvarchar(50) NULL,
        [DeviceType] int NOT NULL DEFAULT 0,
        [FileIdsString] nvarchar(max) NULL,
        CONSTRAINT [PK_DocumentVault] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE TABLE [DocumentVaultOMAccess] (
        [Id] int NOT NULL IDENTITY,
        [DatumDirectoryId] int NOT NULL,
        [UserId] int NOT NULL,
        [UserEmail] nvarchar(255) NULL,
        [Access] int NOT NULL DEFAULT 1,
        [IndustryRoleId] int NULL,
        [ConfigurationId] int NULL,
        [CreatedBy] int NULL,
        [UpdatedBy] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        CONSTRAINT [PK_DocumentVaultOMAccess] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE TABLE [DocumentVaultOMAccessHistory] (
        [Id] int NOT NULL IDENTITY,
        [DocumentVaultOMAccessId] int NOT NULL,
        [PreviousStatus] int NOT NULL,
        [NewStatus] int NOT NULL,
        [ChangedBy] int NULL,
        [ChangedAt] datetime2 NOT NULL,
        [Notes] nvarchar(1000) NULL,
        CONSTRAINT [PK_DocumentVaultOMAccessHistory] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE TABLE [NDATracker] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [PropertyId] int NOT NULL,
        [IPAddress] nvarchar(50) NULL,
        [CreatedDateTime] datetime2 NOT NULL,
        [NDASigned] bit NOT NULL,
        [DocId] nvarchar(100) NULL,
        [PDFFile] nvarchar(500) NULL,
        [EmailTo] nvarchar(255) NULL,
        [ConfigurationId] int NULL,
        [HostedConfigurationId] int NULL,
        CONSTRAINT [PK_NDATracker] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE TABLE [WPOsdUserPropertiesRelations] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [PropertyId] int NOT NULL,
        [DocId] nvarchar(100) NULL,
        [NDASigned] bit NOT NULL,
        [NDASignedDateTime] datetime2 NULL,
        [NDAPDF] nvarchar(500) NULL,
        [NDAIP] nvarchar(50) NULL,
        [DuediligenceRequestStatus] int NOT NULL DEFAULT 0,
        [DDApproved] bit NOT NULL,
        [DocumentRole] nvarchar(50) NOT NULL DEFAULT N'Public',
        [ConfigurationId] int NULL,
        [CreatedBy] int NULL,
        [UpdatedBy] int NULL,
        [CreatedDate] datetime2 NOT NULL,
        [ModifiedDate] datetime2 NULL,
        [DdRequestedDateTime] datetime2 NULL,
        [DdApprovedDateTime] datetime2 NULL,
        [DdApprovedByUserId] int NULL,
        CONSTRAINT [PK_WPOsdUserPropertiesRelations] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DatumDirectory_ParentId] ON [DatumDirectory] ([ParentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DatumDirectory_PropertyId] ON [DatumDirectory] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DatumDirectory_PropertyId_EntityStatusId] ON [DatumDirectory] ([PropertyId], [EntityStatusId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DatumDirectoryFile_DirectoryId] ON [DatumDirectoryFile] ([DirectoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DatumDirectoryFile_PropertyId] ON [DatumDirectoryFile] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DatumDirectoryFile_PropertyId_EntityStatusId] ON [DatumDirectoryFile] ([PropertyId], [EntityStatusId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DocumentVault_DownloadDateTime] ON [DocumentVault] ([DownloadDateTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DocumentVault_PropertyId] ON [DocumentVault] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DocumentVault_UserId] ON [DocumentVault] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DocumentVault_UserId_PropertyId] ON [DocumentVault] ([UserId], [PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DocumentVaultOMAccess_Access] ON [DocumentVaultOMAccess] ([Access]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DocumentVaultOMAccess_DatumDirectoryId] ON [DocumentVaultOMAccess] ([DatumDirectoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DocumentVaultOMAccess_UserId] ON [DocumentVaultOMAccess] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DocumentVaultOMAccess_UserId_DatumDirectoryId] ON [DocumentVaultOMAccess] ([UserId], [DatumDirectoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DocumentVaultOMAccessHistory_ChangedAt] ON [DocumentVaultOMAccessHistory] ([ChangedAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DocumentVaultOMAccessHistory_DocumentVaultOMAccessId] ON [DocumentVaultOMAccessHistory] ([DocumentVaultOMAccessId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NDATracker_DocId] ON [NDATracker] ([DocId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NDATracker_PropertyId] ON [NDATracker] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NDATracker_UserId] ON [NDATracker] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NDATracker_UserId_PropertyId] ON [NDATracker] ([UserId], [PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WPOsdUserPropertiesRelations_DuediligenceRequestStatus] ON [WPOsdUserPropertiesRelations] ([DuediligenceRequestStatus]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WPOsdUserPropertiesRelations_PropertyId] ON [WPOsdUserPropertiesRelations] ([PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WPOsdUserPropertiesRelations_UserId] ON [WPOsdUserPropertiesRelations] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_WPOsdUserPropertiesRelations_UserId_PropertyId] ON [WPOsdUserPropertiesRelations] ([UserId], [PropertyId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172709_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261231172709_InitialCreate', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [DatumDirectory] ADD CONSTRAINT [FK_DatumDirectory_DatumDirectory_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [DatumDirectory] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [DatumDirectoryFile] ADD CONSTRAINT [FK_DatumDirectoryFile_DatumDirectory_DirectoryId] FOREIGN KEY ([DirectoryId]) REFERENCES [DatumDirectory] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    CREATE INDEX [IX_DocumentVault_DirectoryFileId] ON [DocumentVault] ([DirectoryFileId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [DocumentVault] ADD CONSTRAINT [FK_DocumentVault_DatumDirectoryFile_DirectoryFileId] FOREIGN KEY ([DirectoryFileId]) REFERENCES [DatumDirectoryFile] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [DocumentVaultOMAccess] ADD CONSTRAINT [FK_DocumentVaultOMAccess_DatumDirectory_DatumDirectoryId] FOREIGN KEY ([DatumDirectoryId]) REFERENCES [DatumDirectory] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [DocumentVaultOMAccessHistory] ADD CONSTRAINT [FK_DocumentVaultOMAccessHistory_DocumentVaultOMAccess_DocumentVaultOMAccessId] FOREIGN KEY ([DocumentVaultOMAccessId]) REFERENCES [DocumentVaultOMAccess] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261231172801_AddInferredForeignKeys', N'8.0.22');
END;
GO

COMMIT;
GO

-- ==================== ApiKey ====================
USE [ApiKey];
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172712_InitialCreate'
)
BEGIN
    CREATE TABLE [ApiKeys] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Label] nvarchar(100) NOT NULL,
        [KeyHash] nvarchar(255) NOT NULL,
        [Scopes] nvarchar(500) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [ExpiresAt] datetime2 NULL,
        [LastUsedAt] datetime2 NULL,
        [RevokedAt] datetime2 NULL,
        [CreatedBy] nvarchar(50) NOT NULL,
        [RevokedBy] nvarchar(50) NULL,
        CONSTRAINT [PK_ApiKeys] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172712_InitialCreate'
)
BEGIN
    CREATE TABLE [EndpointScopeMappings] (
        [Id] int NOT NULL IDENTITY,
        [HttpMethod] nvarchar(10) NOT NULL,
        [RoutePattern] nvarchar(500) NOT NULL,
        [AllowedScopes] nvarchar(500) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_EndpointScopeMappings] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172712_InitialCreate'
)
BEGIN
    CREATE TABLE [ScopeActions] (
        [Id] int NOT NULL IDENTITY,
        [Code] varchar(50) NOT NULL,
        [Name] varchar(100) NOT NULL,
        [Description] varchar(500) NULL,
        [DisplayOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_ScopeActions] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172712_InitialCreate'
)
BEGIN
    CREATE TABLE [ScopeDefinitions] (
        [Id] int NOT NULL IDENTITY,
        [ActionId] int NOT NULL,
        [ResourceId] int NOT NULL,
        [ScopeString] varchar(100) NOT NULL,
        [Description] varchar(500) NULL,
        [IsWildcard] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CreatedBy] int NULL,
        [UpdatedBy] int NULL,
        CONSTRAINT [PK_ScopeDefinitions] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172712_InitialCreate'
)
BEGIN
    CREATE TABLE [ScopeResources] (
        [Id] int NOT NULL IDENTITY,
        [Code] varchar(50) NOT NULL,
        [Name] varchar(100) NOT NULL,
        [Description] varchar(500) NULL,
        [DisplayOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_ScopeResources] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172712_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ApiKeys_KeyHash] ON [ApiKeys] ([KeyHash]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172712_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_EndpointScopeMappings_HttpMethod_RoutePattern] ON [EndpointScopeMappings] ([HttpMethod], [RoutePattern]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172712_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ScopeActions_Code] ON [ScopeActions] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172712_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ScopeDefinitions_ActionId] ON [ScopeDefinitions] ([ActionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172712_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ScopeDefinitions_ResourceId] ON [ScopeDefinitions] ([ResourceId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172712_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ScopeDefinitions_ScopeString] ON [ScopeDefinitions] ([ScopeString]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172712_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ScopeResources_Code] ON [ScopeResources] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172712_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261231172712_InitialCreate', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [ScopeDefinitions] ADD CONSTRAINT [FK_ScopeDefinitions_ScopeActions_ActionId] FOREIGN KEY ([ActionId]) REFERENCES [ScopeActions] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    ALTER TABLE [ScopeDefinitions] ADD CONSTRAINT [FK_ScopeDefinitions_ScopeResources_ResourceId] FOREIGN KEY ([ResourceId]) REFERENCES [ScopeResources] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172801_AddInferredForeignKeys'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261231172801_AddInferredForeignKeys', N'8.0.22');
END;
GO

COMMIT;
GO

-- ==================== Enrichment ====================
USE [Enrichment];
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172715_InitialCreate'
)
BEGIN
    CREATE TABLE [Companies] (
        [Id] uniqueidentifier NOT NULL,
        [AddressStreet] nvarchar(500) NULL,
        [AddressCity] nvarchar(200) NULL,
        [AddressState] nvarchar(100) NULL,
        [AddressPostalCode] nvarchar(20) NULL,
        [AddressCountry] nvarchar(100) NULL,
        [AnnualRevenueAmount] decimal(18,2) NULL,
        [AnnualRevenueCurrency] nvarchar(3) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [Domain] nvarchar(255) NULL,
        [Description] nvarchar(4000) NULL,
        [EmployeeCount] int NULL,
        [EmployeeRange] nvarchar(50) NULL,
        [EnrichedAt] datetime2 NULL,
        [EnrichmentSource] nvarchar(100) NULL,
        [EnrichmentScore] int NOT NULL,
        [FoundedYear] int NULL,
        [Industry] nvarchar(200) NULL,
        [LastRefreshedAt] datetime2 NULL,
        [LegalName] nvarchar(500) NULL,
        [LogoUrl] nvarchar(2000) NULL,
        [Name] nvarchar(500) NOT NULL,
        [Phone] nvarchar(50) NULL,
        [Sector] nvarchar(200) NULL,
        [SocialLinkedIn] nvarchar(500) NULL,
        [SocialTwitter] nvarchar(500) NULL,
        [SocialFacebook] nvarchar(500) NULL,
        [SocialCrunchbase] nvarchar(500) NULL,
        [Status] nvarchar(50) NOT NULL,
        CONSTRAINT [PK_Companies] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172715_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Companies_CreatedAt] ON [Companies] ([CreatedAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172715_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Companies_Domain] ON [Companies] ([Domain]) WHERE [Domain] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172715_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Companies_EnrichmentScore] ON [Companies] ([EnrichmentScore]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172715_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Companies_Industry] ON [Companies] ([Industry]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172715_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Companies_Name] ON [Companies] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172715_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Companies_Status] ON [Companies] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261231172715_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261231172715_InitialCreate', N'8.0.22');
END;
GO

COMMIT;
GO
