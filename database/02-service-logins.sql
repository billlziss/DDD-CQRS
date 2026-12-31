-- Creates one SQL login per service and gives it access to its own database only.
-- setup.ps1 fills in the passwords. To run it by hand, use sqlcmd with -v for each $(..._password).
-- An existing login keeps its password unless ResetPasswords is 1.

USE [master];
GO

IF SUSER_ID(N'auth_service') IS NULL
    CREATE LOGIN [auth_service] WITH PASSWORD = N'$(auth_service_password)';
ELSE IF '$(ResetPasswords)' = '1'
    ALTER LOGIN [auth_service] WITH PASSWORD = N'$(auth_service_password)';
GO
IF SUSER_ID(N'user_directory_service') IS NULL
    CREATE LOGIN [user_directory_service] WITH PASSWORD = N'$(user_directory_service_password)';
ELSE IF '$(ResetPasswords)' = '1'
    ALTER LOGIN [user_directory_service] WITH PASSWORD = N'$(user_directory_service_password)';
GO
IF SUSER_ID(N'configuration_service') IS NULL
    CREATE LOGIN [configuration_service] WITH PASSWORD = N'$(configuration_service_password)';
ELSE IF '$(ResetPasswords)' = '1'
    ALTER LOGIN [configuration_service] WITH PASSWORD = N'$(configuration_service_password)';
GO
IF SUSER_ID(N'content_service') IS NULL
    CREATE LOGIN [content_service] WITH PASSWORD = N'$(content_service_password)';
ELSE IF '$(ResetPasswords)' = '1'
    ALTER LOGIN [content_service] WITH PASSWORD = N'$(content_service_password)';
GO
IF SUSER_ID(N'static_data_service') IS NULL
    CREATE LOGIN [static_data_service] WITH PASSWORD = N'$(static_data_service_password)';
ELSE IF '$(ResetPasswords)' = '1'
    ALTER LOGIN [static_data_service] WITH PASSWORD = N'$(static_data_service_password)';
GO
IF SUSER_ID(N'property_service') IS NULL
    CREATE LOGIN [property_service] WITH PASSWORD = N'$(property_service_password)';
ELSE IF '$(ResetPasswords)' = '1'
    ALTER LOGIN [property_service] WITH PASSWORD = N'$(property_service_password)';
GO
IF SUSER_ID(N'document_service') IS NULL
    CREATE LOGIN [document_service] WITH PASSWORD = N'$(document_service_password)';
ELSE IF '$(ResetPasswords)' = '1'
    ALTER LOGIN [document_service] WITH PASSWORD = N'$(document_service_password)';
GO
IF SUSER_ID(N'api_key_service') IS NULL
    CREATE LOGIN [api_key_service] WITH PASSWORD = N'$(api_key_service_password)';
ELSE IF '$(ResetPasswords)' = '1'
    ALTER LOGIN [api_key_service] WITH PASSWORD = N'$(api_key_service_password)';
GO
IF SUSER_ID(N'company_enrichment_service') IS NULL
    CREATE LOGIN [company_enrichment_service] WITH PASSWORD = N'$(company_enrichment_service_password)';
ELSE IF '$(ResetPasswords)' = '1'
    ALTER LOGIN [company_enrichment_service] WITH PASSWORD = N'$(company_enrichment_service_password)';
GO

USE [Identity];
GO

IF USER_ID(N'auth_service') IS NULL CREATE USER [auth_service] FOR LOGIN [auth_service];
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::dbo TO [auth_service];
GO

IF USER_ID(N'user_directory_service') IS NULL CREATE USER [user_directory_service] FOR LOGIN [user_directory_service];
GRANT SELECT ON [dbo].[Users] TO [user_directory_service];
GRANT SELECT ON [dbo].[UserContactMapping] TO [user_directory_service];
GRANT SELECT ON [dbo].[UserAddressDetails] TO [user_directory_service];
GRANT SELECT ON [dbo].[UserWatermark] TO [user_directory_service];
DENY SELECT ON [dbo].[Users] ([Password], [SecurityStamp]) TO [user_directory_service];
GO

IF USER_ID(N'configuration_service') IS NULL CREATE USER [configuration_service] FOR LOGIN [configuration_service];
GRANT SELECT ON [dbo].[Configurations] TO [configuration_service];
GRANT UPDATE ON [dbo].[Configurations] ([ActiveDate], [UpdatedDate]) TO [configuration_service];
GO

USE [Content];
GO

IF USER_ID(N'content_service') IS NULL CREATE USER [content_service] FOR LOGIN [content_service];
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::dbo TO [content_service];
GO

IF USER_ID(N'static_data_service') IS NULL CREATE USER [static_data_service] FOR LOGIN [static_data_service];
GRANT SELECT ON [dbo].[ExchangeStatus] TO [static_data_service];
GRANT SELECT ON [dbo].[IndustryRole] TO [static_data_service];
GRANT SELECT ON [dbo].[BrokerType] TO [static_data_service];
GRANT SELECT ON [dbo].[InvestorType] TO [static_data_service];
GRANT SELECT ON [dbo].[SpaceNeeds] TO [static_data_service];
GRANT SELECT ON [dbo].[Countries] TO [static_data_service];
GRANT SELECT ON [dbo].[States] TO [static_data_service];
GRANT SELECT ON [dbo].[Companies] TO [static_data_service];
GRANT SELECT ON [dbo].[PropertyStatus] TO [static_data_service];
GRANT SELECT ON [dbo].[BuildingClass] TO [static_data_service];
GRANT SELECT ON [dbo].[LeaseListingType] TO [static_data_service];
GRANT SELECT ON [dbo].[RateTimePeriod] TO [static_data_service];
GRANT SELECT ON [dbo].[PropertyConditions] TO [static_data_service];
GRANT SELECT ON [dbo].[LeaseCategory] TO [static_data_service];
GRANT SELECT ON [dbo].[AcquisitionCriteriaType] TO [static_data_service];
GRANT SELECT ON [dbo].[AcquisitionCriteriaSubType] TO [static_data_service];
GRANT SELECT ON [dbo].[PreferredModules] TO [static_data_service];
GO

USE [Property];
GO

IF USER_ID(N'property_service') IS NULL CREATE USER [property_service] FOR LOGIN [property_service];
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::dbo TO [property_service];
GO

USE [Document];
GO

IF USER_ID(N'document_service') IS NULL CREATE USER [document_service] FOR LOGIN [document_service];
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::dbo TO [document_service];
GO

USE [ApiKey];
GO

IF USER_ID(N'api_key_service') IS NULL CREATE USER [api_key_service] FOR LOGIN [api_key_service];
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::dbo TO [api_key_service];
GO

USE [Enrichment];
GO

IF USER_ID(N'company_enrichment_service') IS NULL CREATE USER [company_enrichment_service] FOR LOGIN [company_enrichment_service];
GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::dbo TO [company_enrichment_service];
GO
