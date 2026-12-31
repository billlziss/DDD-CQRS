-- Optional sample data. Everything here is made up: names, addresses, prices and companies.
-- Each block only runs when its table is empty, so it never touches existing rows.
-- IDs line up across databases: tenant 1, agents 1-3 and properties 1-5 are the same everywhere.
-- The sample users have no password, so nobody can sign in as them.

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
SET NOCOUNT ON;
GO

USE [Identity];
GO
IF NOT EXISTS (SELECT 1 FROM Configurations) AND NOT EXISTS (SELECT 1 FROM Users)
BEGIN
    BEGIN TRANSACTION;

    SET IDENTITY_INSERT Configurations ON;
    INSERT INTO Configurations (ConfigurationId, SiteName, SiteUrl, ActivationKey, Status, ActiveDate, IsParentSite, CreatedDate)
    VALUES (1, N'Sample Realty (demo)', N'https://demo.example.com', N'sample-activation-key', 1, GETUTCDATE(), 1, GETUTCDATE());
    SET IDENTITY_INSERT Configurations OFF;

    SET IDENTITY_INSERT Users ON;
    INSERT INTO Users (Id, FirstName, LastName, ConfigurationId, IsSuperAuthorizedAccount, UserTypeId, Status, IsRegistrationCompleted, IsSocial,
                       IsParentSiteUser, IsNotNewUser, Title, Bio, IsWebsiteVisibility, DisplayOrder, AdminTypeId, EntityStatusId, CreatedDate,
                       Username, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, TwoFactorEnabled, LockoutEnabled, AccessFailedCount)
    VALUES
        (1, 'Alex',   'Sample', 1, 0, 1, 1, 1, 0, 1, 1, N'Managing Director', N'Made-up agent for demos.', 1, 1, 1, 1, GETUTCDATE(), N'alex.sample',   N'ALEX.SAMPLE',   'alex@example.com',   N'ALEX@EXAMPLE.COM',   1, 0, 1, 0),
        (2, 'Jordan', 'Demo',   1, 0, 1, 1, 1, 0, 1, 1, N'Senior Associate',  N'Made-up agent for demos.', 1, 2, NULL, 1, GETUTCDATE(), N'jordan.demo', N'JORDAN.DEMO',   'jordan@example.com', N'JORDAN@EXAMPLE.COM', 1, 0, 1, 0),
        (3, 'Casey',  'Test',   1, 0, 1, 1, 1, 0, 1, 1, N'Associate',         N'Made-up agent for demos.', 1, 3, NULL, 1, GETUTCDATE(), N'casey.test',  N'CASEY.TEST',    'casey@example.com',  N'CASEY@EXAMPLE.COM',  1, 0, 1, 0);
    SET IDENTITY_INSERT Users OFF;

    INSERT INTO UserContactMapping (UserId, UserTypeId, Status, ConfigurationId) VALUES (1, 1, 1, 1), (2, 1, 1, 1), (3, 1, 1, 1);
    INSERT INTO UserAddressDetails (UserId, Street, City, State, ZipCode, Country, WorkPhone)
    VALUES (1, N'100 Example St', N'Austin', N'TX', N'78701', N'USA', N'555-0100'),
           (2, N'100 Example St', N'Austin', N'TX', N'78701', N'USA', N'555-0101'),
           (3, N'200 Sample Ave', N'Denver', N'CO', N'80202', N'USA', N'555-0102');
    COMMIT;
END
GO

USE [Content];
GO
IF NOT EXISTS (SELECT 1 FROM Countries) INSERT INTO Countries (Code, CountryName) VALUES (N'US', N'United States'), (N'CA', N'Canada');
IF NOT EXISTS (SELECT 1 FROM States) INSERT INTO States (Code, StateName) VALUES (N'AZ', N'Arizona'), (N'CO', N'Colorado'), (N'FL', N'Florida'), (N'GA', N'Georgia'), (N'TX', N'Texas');
IF NOT EXISTS (SELECT 1 FROM PropertyStatus) INSERT INTO PropertyStatus (Description, IsActive) VALUES (N'Active', 1), (N'Under Contract', 1), (N'Closed', 1);
IF NOT EXISTS (SELECT 1 FROM BuildingClass) INSERT INTO BuildingClass (Description) VALUES (N'A'), (N'B'), (N'C');
IF NOT EXISTS (SELECT 1 FROM IndustryRole) INSERT INTO IndustryRole (Role, DisplayOrder, Active) VALUES (N'Broker', 1, 1), (N'Investor', 2, 1), (N'Lender', 3, 1);
IF NOT EXISTS (SELECT 1 FROM InvestorType) INSERT INTO InvestorType (Type, Active) VALUES (N'Private', 1), (N'Institutional', 1);
IF NOT EXISTS (SELECT 1 FROM BrokerType) INSERT INTO BrokerType (Type, Active, IsAdminType) VALUES (N'Listing Broker', 1, 0), (N'Tenant Rep', 1, 0);
IF NOT EXISTS (SELECT 1 FROM ExchangeStatus) INSERT INTO ExchangeStatus (ExchangeStatusName, Code, Active) VALUES (N'Not in an exchange', N'NONE', 1), (N'In a 1031 exchange', N'1031', 1);
IF NOT EXISTS (SELECT 1 FROM SpaceNeeds) INSERT INTO SpaceNeeds (Name, [order], Active) VALUES (N'Under 5,000 SF', 1, 1), (N'5,000 SF or more', 2, 1);
IF NOT EXISTS (SELECT 1 FROM AcquisitionCriteriaType) AND NOT EXISTS (SELECT 1 FROM AcquisitionCriteriaSubType)
BEGIN
    SET IDENTITY_INSERT AcquisitionCriteriaType ON;
    INSERT INTO AcquisitionCriteriaType (Id, Name, Status) VALUES (1, N'Retail', 1), (2, N'Industrial', 1), (3, N'Multifamily', 1), (4, N'Office', 1);
    SET IDENTITY_INSERT AcquisitionCriteriaType OFF;
    SET IDENTITY_INSERT AcquisitionCriteriaSubType ON;
    INSERT INTO AcquisitionCriteriaSubType (Id, Name, AcquisitionTypeId, Status) VALUES (1, N'Distribution', 2, 1), (2, N'Business park', 4, 1), (3, N'Medical office', 4, 1);
    SET IDENTITY_INSERT AcquisitionCriteriaSubType OFF;
END
IF NOT EXISTS (SELECT 1 FROM LeaseCategory) INSERT INTO LeaseCategory (Name) VALUES (N'Direct'), (N'Sublease');
IF NOT EXISTS (SELECT 1 FROM LeaseListingType) INSERT INTO LeaseListingType (Description, Active) VALUES (N'Triple net', 1), (N'Full service', 1);
IF NOT EXISTS (SELECT 1 FROM RateTimePeriod) INSERT INTO RateTimePeriod (Description, SortOrder, Active) VALUES (N'Per month', 1, 1), (N'Per year', 2, 1);
IF NOT EXISTS (SELECT 1 FROM PropertyConditions) INSERT INTO PropertyConditions (Description, Active) VALUES (N'Move-in ready', 1), (N'Needs work', 1);
IF NOT EXISTS (SELECT 1 FROM Companies) INSERT INTO Companies (CompanyName, IsDelete) VALUES (N'Example Holdings (demo)', 0), (N'Sample Logistics (demo)', 0);
IF NOT EXISTS (SELECT 1 FROM WPPosts)
    INSERT INTO WPPosts (PostAuthor, PostDate, PostTitle, PostExcerpt, PostStatus, Category, PublishedDate, IsDeleted, ConfigurationId, UrlSlug, HashId, SaveStatusId)
    VALUES (1, DATEADD(DAY, -30, GETUTCDATE()), N'Sample market update',       N'Made-up article for demos.', N'Active', N'Research', DATEADD(DAY, -30, GETUTCDATE()), 0, 1, N'sample-market-update', N'1001', 2),
           (2, DATEADD(DAY, -10, GETUTCDATE()), N'Sample guide to cap rates',  N'Made-up article for demos.', N'Active', N'Guides',   DATEADD(DAY, -10, GETUTCDATE()), 0, 1, N'sample-guide-to-cap-rates', N'1002', 2);
GO

USE [Property];
GO
IF NOT EXISTS (SELECT 1 FROM Property)
BEGIN
    BEGIN TRANSACTION;

    DECLARE @p TABLE (Id int, Name varchar(200), Slug varchar(255), Occupancy int, Featured int, Street nvarchar(255), City nvarchar(100), State nvarchar(100), Zip nvarchar(20),
                      Lat decimal(18,8), Lng decimal(18,8), Price decimal(18,2), PSF decimal(18,2), Cap decimal(18,4), NOI int, Agent int);
    INSERT INTO @p VALUES
        (1, 'Sample Plaza',             'sample-plaza',             92, 1, N'1 Example Blvd',   N'Austin',  N'TX', N'78701', 30.26720000,  -97.74310000,  12500000, 312.50, 6.2500,  781250, 1),
        (2, 'Demo Distribution Center', 'demo-distribution-center', 100, 1, N'25 Test Pkwy',    N'Dallas',  N'TX', N'75201', 32.77670000,  -96.79700000,  28400000, 142.00, 5.7500, 1633000, 2),
        (3, 'Example Apartments',       'example-apartments',       95, 0, N'300 Sample Ave',   N'Denver',  N'CO', N'80202', 39.73920000, -104.99030000,  41000000, 268.00, 5.1000, 2091000, 3),
        (4, 'Placeholder Office Park',  'placeholder-office-park',  78, 0, N'48 Mock Dr',       N'Atlanta', N'GA', N'30303', 33.74900000,  -84.38800000,  18900000, 175.00, 7.4000, 1398600, 1),
        (5, 'Test Medical Building',    'test-medical-building',    88, 0, N'512 Fictional Rd', N'Phoenix', N'AZ', N'85004', 33.44840000, -112.07400000,   9750000, 355.00, 6.6000,  643500, 2);

    SET IDENTITY_INSERT Property ON;
    INSERT INTO Property (Id, Name, Title, URLSlug, HashId, PropertyStatusId, StatusDate, EntityStatusId, SaveStatusId, FeaturedHome, PrivateList, DisplayOrder,
                          FeaturedCloseDeal, FeaturedCloseDealOrder, Occupancy, ConfigurationId, CollabStatus, ShowVideoInPageBanner, ShowVideoInPhotoReel, IsImageRight,
                          ImageRightDate, ImageRightBy, EncumbranceTypeId, HotelAssetTypeId, HotelClassificationTypeId, LaborTypeId, OwnershipInterestTypeId, CreatedBy, CreatedDate)
    SELECT Id, Name, Name + ' (demo listing)', Slug, CONCAT('demo-', Id), 1, GETUTCDATE(), 1, 2, Featured, 0, Id,
           0, 0, Occupancy, 1, 0, 0, 0, 1, GETUTCDATE(), 1, 0, 0, 0, 0, 0, 1, DATEADD(DAY, -Id, GETUTCDATE())
    FROM @p;
    SET IDENTITY_INSERT Property OFF;

    INSERT INTO PropertyAddress (PropertyId, Address1, City, State, Country, ZipCode, Latitude, Longitude, IsDeleted, CreatedBy, CreatedDate)
    SELECT Id, Street, City, State, N'USA', Zip, Lat, Lng, 0, 1, GETUTCDATE() FROM @p;

    INSERT INTO PropertyFinancialDetails (PropertyId, Price, AskingPrice, PricePSF, IsUnpriced, IsConfidential, IsSaleConfidentialPSF, Year1CapRate, InPlaceCapRate, Year1NOI, InPlaceNOI, CreatedBy, CreatedDate)
    SELECT Id, Price, Price, PSF, 0, 0, 0, Cap, Cap, NOI, NOI, 1, GETUTCDATE() FROM @p;

    INSERT INTO PropertyAgents (PropertyId, AgentId, IsNotificationEnabled, CreatedBy, CreatedDate)
    SELECT Id, Agent, 1, 1, GETUTCDATE() FROM @p;

    INSERT INTO PropertyHighlights (PropertyId, EntityStatusId, Icon, Field, DisplayLabel, SortingOrder)
    SELECT Id, 1, N'percent', N'Occupancy', CONCAT(Occupancy, N'% occupied'), 1 FROM @p;

    INSERT INTO PropertyListingSetting (PropertyId, PrivacyLevelId) SELECT Id, 1 FROM @p;
    COMMIT;
END
GO
IF NOT EXISTS (SELECT 1 FROM PropertyPhysicalDetails)
    INSERT INTO PropertyPhysicalDetails (PropertyId, SqFeet, LotSize, YearBuilt, CreatedBy, CreatedDate)
    SELECT p.Id, v.SqFeet, v.Acres, v.YearBuilt, 1, GETUTCDATE()
    FROM (VALUES (1, 40000, 1.2, 1998), (2, 200000, 14.5, 2019), (3, 152985, 6.0, 2008), (4, 108000, 9.3, 1987), (5, 27465, 2.1, 2015)) v (Id, SqFeet, Acres, YearBuilt)
    JOIN Property p ON p.Id = v.Id AND p.HashId = CONCAT('demo-', v.Id);
-- Types match the sample AcquisitionCriteriaType and AcquisitionCriteriaSubType rows in the Content database
IF NOT EXISTS (SELECT 1 FROM PropertyAcquisitionCriteria)
    INSERT INTO PropertyAcquisitionCriteria (PropertyId, AcquisitionCriteriaTypeId, AcquisitionCriteriaSubTypeId)
    SELECT p.Id, v.TypeId, v.SubTypeId
    FROM (VALUES (1, 1, NULL), (2, 2, 1), (3, 3, NULL), (4, 4, 2), (5, 4, 3)) v (Id, TypeId, SubTypeId)
    JOIN Property p ON p.Id = v.Id AND p.HashId = CONCAT('demo-', v.Id);
GO

USE [Document];
GO
IF NOT EXISTS (SELECT 1 FROM DatumDirectory)
BEGIN
    BEGIN TRANSACTION;
    SET IDENTITY_INSERT DatumDirectory ON;
    INSERT INTO DatumDirectory (Id, PropertyId, ParentId, Name, SortOrder, ConfigurationId, AccessLevel, CreatedBy, CreatedDate)
    VALUES (1, 1, NULL, N'Public', 1, 1, 1, 1, GETUTCDATE()), (2, 1, NULL, N'Offering memorandum', 2, 1, 2, 1, GETUTCDATE());
    SET IDENTITY_INSERT DatumDirectory OFF;
    INSERT INTO DatumDirectoryFile (DirectoryId, PropertyId, FileName, OriginalFileName, ContentType, FileSize, ConfigurationId, CreatedBy, CreatedDate)
    VALUES (1, 1, N'sample-brochure.pdf', N'sample-brochure.pdf', N'application/pdf', 1024, 1, 1, GETUTCDATE()),
           (2, 1, N'sample-offering.pdf', N'sample-offering.pdf', N'application/pdf', 2048, 1, 1, GETUTCDATE());
    COMMIT;
END
GO

USE [ApiKey];
GO
IF NOT EXISTS (SELECT 1 FROM ScopeActions) AND NOT EXISTS (SELECT 1 FROM ScopeResources) AND NOT EXISTS (SELECT 1 FROM ScopeDefinitions)
BEGIN
    BEGIN TRANSACTION;
    INSERT INTO ScopeActions (Code, Name, DisplayOrder, IsActive, CreatedAt) VALUES ('read', 'Read', 1, 1, GETUTCDATE()), ('write', 'Write', 2, 1, GETUTCDATE());
    INSERT INTO ScopeResources (Code, Name, DisplayOrder, IsActive, CreatedAt) VALUES ('properties', 'Properties', 1, 1, GETUTCDATE()), ('users', 'Users', 2, 1, GETUTCDATE());
    INSERT INTO ScopeDefinitions (ActionId, ResourceId, ScopeString, IsWildcard, IsActive, CreatedAt)
    SELECT a.Id, r.Id, a.Code + ':' + r.Code, 0, 1, GETUTCDATE() FROM ScopeActions a CROSS JOIN ScopeResources r;
    COMMIT;
END
GO

USE [Enrichment];
GO
IF NOT EXISTS (SELECT 1 FROM Companies)
    INSERT INTO Companies (Id, Name, Domain, Industry, EmployeeCount, AddressCity, AddressState, AddressCountry, CreatedAt, EnrichmentScore, Status)
    VALUES ('11111111-1111-1111-1111-111111111111', N'Example Holdings (demo)', N'holdings.example.com',  N'Real estate', 120, N'Austin', N'TX', N'USA', GETUTCDATE(), 0, N'Pending'),
           ('22222222-2222-2222-2222-222222222222', N'Sample Logistics (demo)', N'logistics.example.com', N'Logistics',   850, N'Dallas', N'TX', N'USA', GETUTCDATE(), 0, N'Pending');
GO
