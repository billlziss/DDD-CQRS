# Entity relationship diagrams

Made from the real tables in SQL Server, created with `database/setup.ps1`'s scripts.

## Identity:  keys and relationships

17 tables, 19 foreign keys.  Owner: AuthService.  UserDirectoryService and ConfigurationService read it too.  Shows only keys and the IDs that link tables or databases.

```mermaid
erDiagram
    Users |o--o| Configurations : "AssociatedUserId"
    Users ||--o{ PasswordResets : "UserId"
    Users ||--o{ UserAddressDetails : "UserId"
    Users ||--o{ UserOtpCheck : "UserId"
    Users ||--o{ UserOtpCheckHistory : "UserId"
    Configurations |o--o{ Users : "ConfigurationId"
    Users ||--o{ UserVerification : "UserId"
    Configurations |o--o{ UserVerification : "ConfigurationId"
    Configurations |o--o{ UserVerification : "HostedConfigurationId"
    AspNetRoles ||--o{ AspNetRoleClaims : "RoleId (cascade)"
    Users ||--o{ AspNetUserClaims : "UserId (cascade)"
    Users ||--o{ AspNetUserLogins : "UserId (cascade)"
    Users ||--o{ AspNetUserRoles : "UserId (cascade)"
    AspNetRoles ||--o{ AspNetUserRoles : "RoleId (cascade)"
    Users ||--o{ AspNetUserTokens : "UserId (cascade)"
    Users ||--o{ UserContactMapping : "UserId (cascade)"
    Configurations |o--o{ UserContactMapping : "ConfigurationId"
    Users ||--o{ UserRefreshTokens : "UserId"
    Users ||--o| UserWatermark : "UserId (cascade)"
    AspNetRoleClaims {
        int Id PK
        int RoleId FK
    }
    AspNetRoles {
        int Id PK
        nvarchar NormalizedName UK
    }
    AspNetUserClaims {
        int Id PK
        int UserId FK
    }
    AspNetUserLogins {
        nvarchar LoginProvider PK
        nvarchar ProviderKey PK
        int UserId FK
    }
    AspNetUserRoles {
        int UserId PK,FK
        int RoleId PK,FK
    }
    AspNetUserTokens {
        int UserId PK,FK
        nvarchar LoginProvider PK
        nvarchar Name PK
    }
    Configurations {
        int ConfigurationId PK
        int AssociatedUserId FK,UK
    }
    EmailOtpVerification {
        int Id PK
    }
    PasswordResets {
        int Id PK
        int UserId FK
    }
    UserAddressDetails {
        int Id PK
        int UserId FK
    }
    UserContactMapping {
        int Id PK
        int UserId FK
        int ConfigurationId FK
    }
    UserOtpCheck {
        int Id PK
        int UserId FK
    }
    UserOtpCheckHistory {
        int Id PK
        int UserId FK
    }
    UserRefreshTokens {
        int Id PK
        int UserId FK
    }
    Users {
        int Id PK
        int ConfigurationId FK
        nvarchar NormalizedUserName UK
    }
    UserVerification {
        int Id PK
        int UserId FK
        int ConfigurationId FK
        int HostedConfigurationId FK
    }
    UserWatermark {
        int UserId PK,FK
    }
```

## Identity:  all columns – Accounts, tenants and codes

Every column with its SQL Server type.  "null" marks columns that may be empty.

```mermaid
erDiagram
    Users |o--o| Configurations : "AssociatedUserId"
    Users ||--o{ PasswordResets : "UserId"
    Users ||--o{ UserAddressDetails : "UserId"
    Users ||--o{ UserOtpCheck : "UserId"
    Users ||--o{ UserOtpCheckHistory : "UserId"
    Configurations |o--o{ Users : "ConfigurationId"
    Users ||--o{ UserVerification : "UserId"
    Configurations |o--o{ UserVerification : "ConfigurationId"
    Configurations |o--o{ UserVerification : "HostedConfigurationId"
    Users ||--o{ UserContactMapping : "UserId (cascade)"
    Configurations |o--o{ UserContactMapping : "ConfigurationId"
    Users ||--o{ UserRefreshTokens : "UserId"
    Users ||--o| UserWatermark : "UserId (cascade)"
    Configurations {
        int ConfigurationId PK
        nvarchar SiteName
        nvarchar SiteUrl
        nvarchar ActivationKey
        int Status
        datetime2 ActiveDate
        datetime2 ExpiredDate "null"
        int AssociatedUserId FK,UK "null"
        bit IsParentSite
        bit IsParentSiteSubscription "null"
        bit IsActiveChildPlugin "null"
        nvarchar FromEmail "null"
        nvarchar EmailSignature "null"
        datetime2 CreatedDate
        datetime2 UpdatedDate "null"
    }
    EmailOtpVerification {
        int Id PK
        nvarchar Email
        nvarchar Otp
        bit IsActive
        bit IsVerified
        int RetryCount
        datetime2 CreatedDate
        datetime2 LastModifiedAt "null"
    }
    PasswordResets {
        int Id PK
        int UserId FK
        bit IsForgot
        datetime2 OneTimePasswordExpiryDate
        nvarchar OneTimePassword
        int Attempt
        int ResendAttempts
        nvarchar Token "null"
        datetime2 CreatedDate
        datetime2 UpdatedDate "null"
    }
    UserAddressDetails {
        int Id PK
        int UserId FK
        nvarchar Street "null"
        nvarchar Suite "null"
        nvarchar City "null"
        nvarchar State "null"
        nvarchar ZipCode "null"
        nvarchar Address "null"
        nvarchar Country "null"
        nvarchar WorkPhone "null"
        nvarchar MobilePhone "null"
    }
    UserContactMapping {
        int Id PK
        int UserId FK
        int UserTypeId "null"
        int Status
        int SubscriptionTypeId "null"
        int IndustryRoleId "null"
        int ConfigurationId FK "null"
        int BrokerTypeId "null"
        int InvestorTypeId "null"
    }
    UserOtpCheck {
        int Id PK
        int UserId FK
        nvarchar Ip "null"
        nvarchar Otp
        datetime2 OtpTime "null"
        datetime2 OtpLastSent "null"
        int OtpTries
        int Status
        int VerificationAttempts
        datetime2 CreatedDate
        datetime2 UpdatedDate "null"
    }
    UserOtpCheckHistory {
        int Id PK
        int UserId FK
        nvarchar Ip "null"
        nvarchar Otp
        int Status
        datetime2 CreatedDate
        datetime2 UpdatedDate "null"
    }
    UserRefreshTokens {
        int Id PK
        int UserId FK
        nvarchar RefreshToken "null"
        nvarchar Fingerprint "null"
        datetime2 LastRefreshedAt
        datetime2 LastModifiedAt "null"
    }
    Users {
        int Id PK
        varchar FirstName "null"
        varchar LastName "null"
        varchar Guid "null"
        int ConfigurationId FK "null"
        bit IsSuperAuthorizedAccount "null"
        int UserTypeId "null"
        int Status
        bit IsRegistrationCompleted
        bit IsSocial
        int SocialMediaId "null"
        bit IsParentSiteUser
        datetime2 LastSiteLoginTime "null"
        bit IsNotNewUser
        nvarchar Title "null"
        nvarchar ProfileImage "null"
        nvarchar Bio "null"
        nvarchar LinkedIn "null"
        bit IsWebsiteVisibility "null"
        int DisplayOrder "null"
        int AdminTypeId "null"
        int EntityStatusId "null"
        datetime2 CreatedDate
        datetime2 UpdatedDate "null"
        nvarchar Username "null"
        nvarchar NormalizedUserName UK "null"
        varchar Email "null"
        nvarchar NormalizedEmail "null"
        bit EmailConfirmed
        nvarchar Password "null"
        nvarchar SecurityStamp "null"
        nvarchar ConcurrencyStamp "null"
        bit TwoFactorEnabled
        datetimeoffset LockoutEnd "null"
        bit LockoutEnabled
        int AccessFailedCount
    }
    UserVerification {
        int Id PK
        int UserId FK
        bit IsEmailVerified "null"
        int EmailVerifiedBy "null"
        datetime2 EmailVerifiedDatetime "null"
        bit IsMobileVerified "null"
        datetime2 MobileVerificationDatetime "null"
        nvarchar VerificationId "null"
        bit IsAccountVerified "null"
        int AccountVerifiedBy "null"
        datetime2 AccountVerifiedDatetime "null"
        datetime2 VerificationExpiryDate "null"
        int AcquisitionCriteriaUpdatedBy "null"
        datetime2 AcquisitionCriteriaDate "null"
        int ConfigurationId FK "null"
        int HostedConfigurationId FK "null"
    }
    UserWatermark {
        int UserId PK,FK
        datetime2 LastModifiedAt
    }
```

## Identity:  all columns – ASP.NET Core Identity tables

Every column with its SQL Server type.  "null" marks columns that may be empty.

```mermaid
erDiagram
    AspNetRoles ||--o{ AspNetRoleClaims : "RoleId (cascade)"
    Users ||--o{ AspNetUserClaims : "UserId (cascade)"
    Users ||--o{ AspNetUserLogins : "UserId (cascade)"
    Users ||--o{ AspNetUserRoles : "UserId (cascade)"
    AspNetRoles ||--o{ AspNetUserRoles : "RoleId (cascade)"
    Users ||--o{ AspNetUserTokens : "UserId (cascade)"
    Users {
        int Id PK
    }
    AspNetRoleClaims {
        int Id PK
        int RoleId FK
        nvarchar ClaimType "null"
        nvarchar ClaimValue "null"
    }
    AspNetRoles {
        int Id PK
        nvarchar Name "null"
        nvarchar NormalizedName UK "null"
        nvarchar ConcurrencyStamp "null"
    }
    AspNetUserClaims {
        int Id PK
        int UserId FK
        nvarchar ClaimType "null"
        nvarchar ClaimValue "null"
    }
    AspNetUserLogins {
        nvarchar LoginProvider PK
        nvarchar ProviderKey PK
        nvarchar ProviderDisplayName "null"
        int UserId FK
    }
    AspNetUserRoles {
        int UserId PK,FK
        int RoleId PK,FK
    }
    AspNetUserTokens {
        int UserId PK,FK
        nvarchar LoginProvider PK
        nvarchar Name PK
        nvarchar Value "null"
    }
```

## Content:  keys and relationships

30 tables, 10 foreign keys.  Owner: ContentService.  StaticDataService reads it too.  Shows only keys and the IDs that link tables or databases.  The 15 lookup tables without relationships are left out here and shown in full below.

```mermaid
erDiagram
    WPPosts ||--o{ InsightDocumentTracking : "InsightId"
    WPPosts ||--o{ InsightPageTracking : "InsightId"
    WPPosts |o--o{ InsightsPageTrackHistory : "InsightId"
    AcquisitionCriteriaType |o--o{ AcquisitionCriteriaSubType : "AcquisitionTypeId"
    WPPosts ||--o{ FeaturedInsights : "InsightId (cascade)"
    WPPosts ||--o{ InsightElements : "InsightId (cascade)"
    InsightElementTypes ||--o{ InsightElements : "InsightElementTypeId (cascade)"
    WPPosts ||--o{ InsightImages : "InsightId (cascade)"
    WPPosts ||--o{ InsightsMapping : "InsightId (cascade)"
    WPPosts ||--o{ InsightTags : "InsightId (cascade)"
    AcquisitionCriteriaSubType {
        int Id PK
        int AcquisitionTypeId FK
    }
    AcquisitionCriteriaType {
        int Id PK
    }
    ContactFormSubmissions {
        int Id PK
        int ConfigurationId
    }
    FeaturedInsights {
        int Id PK
        int InsightId FK
        int ConfigurationId
    }
    InsightDocumentTracking {
        int Id PK
        int UserId
        int InsightId FK
        int ConfigurationId
        int HostedConfigurationId
    }
    InsightElements {
        int Id PK
        int InsightId FK
        int InsightElementTypeId FK
    }
    InsightElementTypes {
        int Id PK
    }
    InsightImages {
        int Id PK
        int InsightId FK
        int UserId
    }
    InsightPageAccess {
        int Id PK
        int UserId
        int ConfigurationId
    }
    InsightPageTracking {
        int Id PK
        int UserId
        int InsightId FK
        int ConfigurationId
        int HostedConfigurationId
    }
    InsightsMapping {
        int Id PK
        int InsightId FK
        int ConfigurationId
    }
    InsightsPageTrackHistory {
        int Id PK
        int InsightId FK
        int UserId
        int ConfigurationId
        int HostedConfigurationId
    }
    InsightTags {
        int Id PK
        int InsightId FK
    }
    Newsletters {
        int Id PK
        nvarchar Email UK
        int UserId
    }
    WPPosts {
        int Id PK
        int ConfigurationId
    }
```

## Content:  all columns – Insights, newsletter and contact form

Every column with its SQL Server type.  "null" marks columns that may be empty.

```mermaid
erDiagram
    WPPosts ||--o{ InsightDocumentTracking : "InsightId"
    WPPosts ||--o{ InsightPageTracking : "InsightId"
    WPPosts |o--o{ InsightsPageTrackHistory : "InsightId"
    WPPosts ||--o{ FeaturedInsights : "InsightId (cascade)"
    WPPosts ||--o{ InsightElements : "InsightId (cascade)"
    InsightElementTypes ||--o{ InsightElements : "InsightElementTypeId (cascade)"
    WPPosts ||--o{ InsightImages : "InsightId (cascade)"
    WPPosts ||--o{ InsightsMapping : "InsightId (cascade)"
    WPPosts ||--o{ InsightTags : "InsightId (cascade)"
    ContactFormSubmissions {
        int Id PK
        nvarchar FirstName
        nvarchar LastName
        nvarchar Phone "null"
        nvarchar Email
        nvarchar Subject "null"
        nvarchar Message "null"
        nvarchar FilePath "null"
        nvarchar FileName "null"
        nvarchar FileMimeType "null"
        nvarchar IpAddress "null"
        nvarchar UserAgent "null"
        int ConfigurationId "null"
        datetime2 CreatedDate
        datetime2 LastModifiedAt
    }
    FeaturedInsights {
        int Id PK
        int InsightId FK
        int ConfigurationId
        int DisplayOrder "null"
        datetime2 CreatedDate "null"
        datetime2 LastModifiedAt "null"
    }
    InsightDocumentTracking {
        int Id PK
        int UserId "null"
        int InsightId FK
        nvarchar UserIP "null"
        datetime2 DateEntered
        datetime2 LastModifiedAt "null"
        int ConfigurationId "null"
        int HostedConfigurationId "null"
    }
    InsightElements {
        int Id PK
        int InsightId FK
        int InsightElementTypeId FK
        int ElementOrder "null"
        nvarchar Content "null"
        datetime2 LastModifiedAt "null"
    }
    InsightElementTypes {
        int Id PK
        nvarchar Name "null"
    }
    InsightImages {
        int Id PK
        int InsightId FK
        nvarchar ImageId "null"
        int UserId "null"
        bit IsProcess "null"
        bit IsDelete
        datetime2 CreatedDate "null"
        nvarchar UniqueId "null"
        nvarchar Filename "null"
        bit IsSaveFTP "null"
        smallint ImageMode
        nvarchar Thumbnail "null"
        int ImageOrder "null"
        bit IsUploaded
        datetime2 LastModifiedAt "null"
        nvarchar FilePath "null"
        int PageCount "null"
    }
    InsightPageAccess {
        int Id PK
        int IndustryRoleId "null"
        int UserId "null"
        nvarchar Email "null"
        int Access "null"
        bit HasDefaultAccess "null"
        int ConfigurationId "null"
        int ApprovedBy "null"
        datetime2 ApprovedDate "null"
        int RejectedBy "null"
        datetime2 RejectedDate "null"
        int CreatedBy "null"
        datetime2 CreatedDate "null"
        int UpdatedBy "null"
        datetime2 UpdatedDate "null"
        datetime2 LastModifiedAt "null"
    }
    InsightPageTracking {
        int Id PK
        int UserId "null"
        int InsightId FK
        nvarchar UserIP "null"
        bit BrowseFromMobile "null"
        datetime2 DateEntered
        datetime2 LastModifiedAt "null"
        int ConfigurationId "null"
        int HostedConfigurationId "null"
    }
    InsightsMapping {
        int Id PK
        int InsightId FK
        int ConfigurationId
        int SaveStatusId "null"
        bit IsFeatured "null"
        int DisplayOrder "null"
        bit ModifiedByHost "null"
        int CreatedBy "null"
        datetime2 CreatedDate "null"
        int UpdatedBy "null"
        datetime2 UpdatedDate "null"
        datetime2 LastModifiedAt "null"
    }
    InsightsPageTrackHistory {
        int Id PK
        int InsightId FK "null"
        int UserId "null"
        nvarchar UserIP "null"
        nvarchar Token "null"
        int ConfigurationId "null"
        int HostedConfigurationId "null"
        int Status "null"
        int CreatedBy "null"
        datetime2 CreatedDate "null"
    }
    InsightTags {
        int Id PK
        int InsightId FK
        nvarchar TagName "null"
        bit IsSelected
        bit IsDeleted
        datetime2 LastModifiedAt "null"
    }
    Newsletters {
        int Id PK
        nvarchar Email UK
        int UserId "null"
        nvarchar RequestIp "null"
        datetime2 CreatedDate
        datetime2 CreatedAt
        datetime2 UpdatedAt
        datetime2 LastModifiedAt
    }
    WPPosts {
        int Id PK
        int PostAuthor "null"
        datetime2 PostDate "null"
        nvarchar PostTitle "null"
        nvarchar PostExcerpt "null"
        nvarchar PostStatus "null"
        int CommentStatus "null"
        datetime2 PostModified "null"
        nvarchar PostContentFiltered "null"
        nvarchar Guid "null"
        int CommentCount "null"
        nvarchar Authors "null"
        smallint FeaturedInsight "null"
        nvarchar Category "null"
        nvarchar PostTags "null"
        nvarchar DocumentPermission "null"
        datetime2 PublishedDate "null"
        nvarchar KeyPhrase "null"
        nvarchar MetaDescription "null"
        int DisplayOrder "null"
        nvarchar InsightVideoLink "null"
        bit IsDeleted
        datetime2 DeletedDate "null"
        datetime2 LastModifiedAt "null"
        datetime2 PostDateGMT "null"
        datetime2 PostModifiedGMT "null"
        smallint PostVisibility "null"
        int ConfigurationId "null"
        int InsightElements "null"
        bit HasImageRights "null"
        nvarchar PrivateListingUrl "null"
        nvarchar BlobStorageUrl "null"
        nvarchar UrlSlug "null"
        nvarchar HashId "null"
        int SaveStatusId "null"
    }
```

## Content:  all columns – Lookup tables, part 1

Every column with its SQL Server type.  "null" marks columns that may be empty.

```mermaid
erDiagram
    AcquisitionCriteriaType |o--o{ AcquisitionCriteriaSubType : "AcquisitionTypeId"
    AcquisitionCriteriaSubType {
        int Id PK
        nvarchar Name "null"
        int AcquisitionTypeId FK "null"
        smallint Status
    }
    AcquisitionCriteriaType {
        int Id PK
        nvarchar Name "null"
        int ModuleId "null"
        int RegionId "null"
        smallint Status
    }
    BrokerType {
        int Id PK
        nvarchar Type "null"
        bit Active
        bit IsAdminType
    }
    BuildingClass {
        int Id PK
        nvarchar Description "null"
    }
    Companies {
        int Id PK
        nvarchar CompanyName "null"
        bit IsDelete
    }
    Countries {
        int Id PK
        nvarchar Code "null"
        nvarchar CountryName "null"
    }
    ExchangeStatus {
        int Id PK
        nvarchar ExchangeStatusName "null"
        nvarchar Code "null"
        bit Active
    }
```

## Content:  all columns – Lookup tables, part 2

Every column with its SQL Server type.  "null" marks columns that may be empty.

```mermaid
erDiagram
    IndustryRole {
        int Id PK
        nvarchar Role "null"
        smallint DisplayOrder "null"
        bit Active
    }
    InvestorType {
        int Id PK
        nvarchar Type "null"
        bit Active
    }
    LeaseCategory {
        int Id PK
        nvarchar Name "null"
    }
    LeaseListingType {
        int Id PK
        nvarchar Description "null"
        bit Active
    }
    PreferredModules {
        int Id PK
        nvarchar Name "null"
        smallint Status
    }
    PropertyConditions {
        int Id PK
        nvarchar Description "null"
        bit Active
    }
    PropertyStatus {
        int Id PK
        nvarchar Description "null"
        bit IsActive
    }
```

## Content:  all columns – Lookup tables, part 3

Every column with its SQL Server type.  "null" marks columns that may be empty.

```mermaid
erDiagram
    RateTimePeriod {
        int Id PK
        nvarchar Description "null"
        int SortOrder
        bit Active
    }
    SpaceNeeds {
        int Id PK
        nvarchar Name "null"
        int order "null"
        bit Active
    }
    States {
        int Id PK
        nvarchar Code "null"
        nvarchar StateName "null"
    }
```

## Property:  keys and relationships

19 tables, 16 foreign keys.  Owner: PropertyService.  Shows only keys and the IDs that link tables or databases.

```mermaid
erDiagram
    Property |o--o{ DocumentVaultListingPageAccess : "PropertyId"
    Property ||--o{ FavoriteProperty : "PropertyId"
    Property ||--o{ OeplPropertyTracker : "PropertyId"
    Property ||--o{ PropertyAddress : "PropertyId"
    Property ||--o{ PropertyAgents : "PropertyId"
    Property ||--o| PropertyFinancialDetails : "PropertyId"
    Property ||--o{ PropertyHighlights : "PropertyId"
    Property ||--o{ PropertyListingSetting : "PropertyId"
    Property ||--o{ TourRequests : "PropertyId"
    Property |o--o{ UserNotifications : "PropertyId"
    TeamSubCategory ||--o{ UserTeamCategories : "TeamCategoryId (cascade)"
    Property ||--o{ PropertyPressRelease : "PropertyId"
    Property ||--o{ PressreleaseHistory : "PropertyId"
    Property ||--o{ PropertyAcquisitionCriteria : "PropertyId"
    Property ||--o{ PropertyPhysicalDetails : "PropertyId"
    PropertyAddress |o--o{ PropertyPhysicalDetails : "PropertyAddressId"
    DocumentVaultListingPageAccess {
        int Id PK
        int UserId
        int PropertyId FK
        int ConfigurationId
    }
    FavoriteProperty {
        int Id PK
        int PropertyId FK
        int AdminId
        int ConfigurationId
    }
    ListingPageAccess {
        int Id PK
        int UserId
        int ConfigurationId
    }
    OeplPropertyTracker {
        int Id PK
        int PropertyId FK
        int UserId
        int ConfigurationId
    }
    PressreleaseHistory {
        int Id PK
        int PropertyId FK
        int UserId
        int ConfigurationId
    }
    Property {
        int Id PK
        int ConfigurationId
    }
    PropertyAcquisitionCriteria {
        int Id PK
        int PropertyId FK
    }
    PropertyAddress {
        int Id PK
        int PropertyId FK
    }
    PropertyAgents {
        int Id PK
        int PropertyId FK
        int AgentId
    }
    PropertyFinancialDetails {
        int Id PK
        int PropertyId FK,UK
    }
    PropertyHighlights {
        int Id PK
        int PropertyId FK
    }
    PropertyListingSetting {
        int Id PK
        int PropertyId FK
    }
    PropertyPhysicalDetails {
        int Id PK
        int PropertyId FK
        int PropertyAddressId FK
    }
    PropertyPressRelease {
        int Id PK
        int PropertyId FK
    }
    TeamSubCategory {
        int Id PK
        int ConfigurationId
    }
    TourRequests {
        int Id PK
        int PropertyId FK
        int UserId
    }
    UserLicense {
        int Id PK
        int UserId
    }
    UserNotifications {
        int Id PK
        int UserId
        int PropertyId FK
        int RelatedUserId
        int ConfigurationId
        int HostedConfigurationId
    }
    UserTeamCategories {
        int Id PK
        int UserId
        int TeamCategoryId FK
    }
```

## Property:  all columns – Listing details

Every column with its SQL Server type.  "null" marks columns that may be empty.

```mermaid
erDiagram
    Property ||--o{ PropertyAddress : "PropertyId"
    Property ||--o| PropertyFinancialDetails : "PropertyId"
    Property ||--o{ PropertyHighlights : "PropertyId"
    Property ||--o{ PropertyListingSetting : "PropertyId"
    Property ||--o{ PropertyPressRelease : "PropertyId"
    Property ||--o{ PropertyAcquisitionCriteria : "PropertyId"
    Property ||--o{ PropertyPhysicalDetails : "PropertyId"
    PropertyAddress |o--o{ PropertyPhysicalDetails : "PropertyAddressId"
    Property {
        int Id PK
        varchar Name
        nvarchar Title "null"
        nvarchar MetaDescription "null"
        text PropertyContent "null"
        text CDDescription "null"
        varchar FeaturedImage "null"
        varchar BannerImage "null"
        varchar FeaturedImageAltText "null"
        varchar BannerImageAltText "null"
        varchar URLSlug "null"
        varchar PrivateURL "null"
        varchar PrivateURLSlug "null"
        nvarchar HashId "null"
        int PropertyStatusId "null"
        datetime2 StatusDate
        int EntityStatusId
        int SaveStatusId
        int FeaturedHome
        int PrivateList
        int DisplayOrder
        int FeaturedCloseDeal
        int FeaturedCloseDealOrder
        int Occupancy
        varchar APN "null"
        varchar MainVideo "null"
        datetime2 ReportDate "null"
        int ConfigurationId "null"
        bit IsCollab "null"
        smallint CollabStatus
        bit ShowVideoInPageBanner
        bit ShowVideoInPhotoReel
        bit IsImageRight
        datetime2 ImageRightDate
        int ImageRightBy
        int EncumbranceTypeId
        int HotelAssetTypeId
        int HotelClassificationTypeId
        int LaborTypeId
        int OwnershipInterestTypeId
        int LeaseCategoryId "null"
        bit IsMigrated "null"
        bit IsDocumentVaultNotificationEnabled "null"
        bit IsCustomWebsite "null"
        int CreatedBy
        int UpdatedBy "null"
        datetime2 CreatedDate
        datetime2 ModifiedDate "null"
    }
    PropertyAddress {
        int Id PK
        int PropertyId FK
        nvarchar Address1 "null"
        nvarchar Address2 "null"
        nvarchar City "null"
        nvarchar State "null"
        nvarchar Country "null"
        nvarchar ZipCode "null"
        nvarchar SubMarket "null"
        decimal Latitude "null"
        decimal Longitude "null"
        bit IsDeleted
        int DeletedBy "null"
        datetime2 DeletedDate "null"
        int CreatedBy
        int UpdatedBy "null"
        datetime2 CreatedDate
        datetime2 ModifiedDate "null"
    }
    PropertyFinancialDetails {
        int Id PK
        int PropertyId FK,UK
        decimal Price "null"
        decimal PricePSF "null"
        decimal AskingPrice
        decimal AcresPrice "null"
        bit IsUnpriced
        bit IsConfidential
        bit IsSaleConfidentialPSF
        decimal T12CapRate "null"
        decimal InPlaceCapRate "null"
        decimal Year1CapRate "null"
        decimal MarkToMarketCapRate "null"
        decimal StabilizedCapRate "null"
        int InPlaceNOI "null"
        int Year1NOI "null"
        int T12NOI "null"
        int StabilizedNOI "null"
        nvarchar InPlaceRents "null"
        nvarchar MarketRents "null"
        decimal AvgInPlaceRentsBelowMarket "null"
        int InvestmentPeriod "null"
        decimal LeveredIRR "null"
        decimal UnleveredIRR "null"
        decimal ReturnOnCost "null"
        decimal CashOnCash "null"
        decimal Yr10EquityMultiple "null"
        nvarchar YrlRR10 "null"
        decimal GRM "null"
        decimal PotentialGRM "null"
        decimal Walt "null"
        decimal CapitalInvested "null"
        decimal ADR "null"
        decimal RevPAR "null"
        int CreatedBy
        int UpdatedBy "null"
        datetime2 CreatedDate
        datetime2 ModifiedDate "null"
    }
    PropertyPhysicalDetails {
        int Id PK
        int PropertyId FK
        int PropertyAddressId FK "null"
        nvarchar Building "null"
        decimal SqFeet
        smallint YearBuilt "null"
        int YearRenovated "null"
        decimal LotSize
        nvarchar Stories "null"
        nvarchar FloorPlates "null"
        nvarchar Elevators "null"
        nvarchar ParkingRatio "null"
        int TotalParking "null"
        int ParkingStalls "null"
        nvarchar ZoningType "null"
        int ZoningTypeId "null"
        int BuildingClassId "null"
        decimal AvailableSpace "null"
        int Occupancy "null"
        decimal LoadFactorPercent "null"
        decimal OperatingExpensesPerSF "null"
        nvarchar APN "null"
        int OwnershipInterestTypeId "null"
        decimal OfficePercentage "null"
        nvarchar ClearHeightMinMax "null"
        int DockHighDoors "null"
        int GradeLevelDoors "null"
        nvarchar ColumnSpacingFt "null"
        int TruckCourtDepthFt "null"
        decimal OutdoorStorageSF "null"
        decimal FloorLoadingPSF "null"
        int SprinklerTypeId "null"
        nvarchar PowerSupply "null"
        decimal InlineSF "null"
        int FrontageFt "null"
        int TrafficCount "null"
        nvarchar CoTenancyClauses "null"
        int SignageRightsId "null"
        int AvgUnitSizeSf "null"
        decimal AvgRentMo "null"
        decimal TwelveMonthLeaseExp "null"
        decimal DevelopableAcres "null"
        int EntitlementId "null"
        int TopographyId "null"
        nvarchar AccessFrontage "null"
        nvarchar HighestBestUse "null"
        nvarchar LotDimensions "null"
        int Beds "null"
        int Rooms "null"
        int OperatingRooms "null"
        int MeetingSpaceSf "null"
        nvarchar FbOutlets "null"
        int ClimateControlledId "null"
        int DriveupAccessId "null"
        decimal PueRatio "null"
        decimal PowerCapacityMw "null"
        decimal AvailablePowerMw "null"
        int CoolingRedundancyId "null"
        int GeneratorBackupId "null"
        int NoOfStages "null"
        int CeilingHeightFt "null"
        int LoadingDockId "null"
        int PowerSupplyAmps "null"
        int DressingRooms "null"
        int OfficeSf "null"
        int PetPolicyId "null"
        decimal GrossLeasableArea "null"
        decimal AvailableGLA "null"
        decimal TotalUnits "null"
        decimal AvailableUnits "null"
        decimal TotalAcres "null"
        decimal BuildingSF "null"
        decimal AvailableBuildingSF "null"
        int TotalRooms "null"
        int AvailableRooms "null"
        decimal WhiteSpaceSF "null"
        decimal AvailableWhiteSpaceSF "null"
        decimal StageSF "null"
        decimal AvailableStageSF "null"
        int SortOrder "null"
        int CreatedBy
        int UpdatedBy "null"
        datetime2 CreatedDate
        datetime2 ModifiedDate "null"
    }
    PropertyAcquisitionCriteria {
        int Id PK
        int PropertyId FK
        int AcquisitionCriteriaTypeId
        int AcquisitionCriteriaSubTypeId "null"
    }
    PropertyHighlights {
        int Id PK
        int PropertyId FK
        int EntityStatusId
        nvarchar Icon
        nvarchar Field
        nvarchar DisplayLabel
        smallint SortingOrder
        datetime2 LastModifiedAt "null"
    }
    PropertyListingSetting {
        int Id PK
        int PropertyId FK
        int PrivacyLevelId "null"
        datetime2 LastModifiedAt "null"
    }
    PropertyPressRelease {
        int Id PK
        int PropertyId FK
        int IsPressReleaseFile
        nvarchar PressReleaseFile "null"
        nvarchar PressReleaseLink "null"
    }
```

## Property:  all columns – Activity, access and agents

Every column with its SQL Server type.  "null" marks columns that may be empty.

```mermaid
erDiagram
    Property |o--o{ DocumentVaultListingPageAccess : "PropertyId"
    Property ||--o{ FavoriteProperty : "PropertyId"
    Property ||--o{ OeplPropertyTracker : "PropertyId"
    Property ||--o{ PropertyAgents : "PropertyId"
    Property ||--o{ TourRequests : "PropertyId"
    Property |o--o{ UserNotifications : "PropertyId"
    TeamSubCategory ||--o{ UserTeamCategories : "TeamCategoryId (cascade)"
    Property ||--o{ PressreleaseHistory : "PropertyId"
    Property {
        int Id PK
    }
    DocumentVaultListingPageAccess {
        int Id PK
        int IndustryRoleId "null"
        int UserId "null"
        nvarchar UserEmail "null"
        int PropertyId FK "null"
        int Access "null"
        bit HasDefaultAccess "null"
        int ConfigurationId "null"
        int ApprovedBy "null"
        datetime2 ApprovedDate "null"
        int RejectedBy "null"
        datetime2 RejectedDate "null"
        int CreatedBy "null"
        datetime2 CreatedDate "null"
        int UpdatedBy "null"
        datetime2 UpdatedDate "null"
        datetime2 LastModifiedAt "null"
    }
    FavoriteProperty {
        int Id PK
        int PropertyId FK
        int AdminId
        bit Favorite
        int ConfigurationId "null"
        datetime2 CreatedDate
        datetime2 ModifiedDate "null"
    }
    ListingPageAccess {
        int Id PK
        int IndustryRoleId "null"
        int UserId "null"
        nvarchar Email "null"
        int Access "null"
        bit HasDefaultAccess "null"
        int ConfigurationId "null"
        int ApprovedBy "null"
        datetime2 ApprovedDate "null"
        int RejectedBy "null"
        datetime2 RejectedDate "null"
        int CreatedBy "null"
        datetime2 CreatedDate "null"
        int UpdatedBy "null"
        datetime2 UpdatedDate "null"
        datetime2 LastModifiedAt "null"
    }
    OeplPropertyTracker {
        int Id PK
        int PropertyId FK
        int UserId "null"
        nvarchar IpAddress "null"
        int Device
        int ConfigurationId "null"
        datetime2 CreatedDate
        datetime2 ModifiedDate "null"
    }
    PressreleaseHistory {
        int Id PK
        int PropertyId FK
        int UserId
        nvarchar FileName
        nvarchar IP
        datetime2 CreateDate
        int ConfigurationId
    }
    PropertyAgents {
        int Id PK
        int PropertyId FK
        int AgentId
        smallint SortOrder
        int EntityStatusId
        bit IsNotificationEnabled
        bit IsCANotificationEnabled
        bit IsAdditionalAgent
        bit ListingPageAccess
        int CreatedBy
        int UpdatedBy "null"
        datetime2 CreatedDate
        datetime2 ModifiedDate "null"
    }
    TeamSubCategory {
        int Id PK
        nvarchar Name "null"
        int ConfigurationId "null"
        bit IsDeleted
    }
    TourRequests {
        int Id PK
        int PropertyId FK
        int UserId "null"
        nvarchar Name
        nvarchar Email
        nvarchar Subject
        nvarchar Message
        nvarchar IpAddress "null"
        datetime2 CreatedDate
        datetime2 LastModifiedAt
    }
    UserLicense {
        int Id PK
        int UserId
        nvarchar State "null"
        nvarchar Text "null"
    }
    UserNotifications {
        int Id PK
        int UserId
        bit IsRead
        int EntityStatusId "null"
        int TypeId "null"
        int PropertyId FK "null"
        int RelatedUserId "null"
        int ConfigurationId "null"
        nvarchar AdditionalData "null"
        datetime2 LastModifiedAt "null"
        int HostedConfigurationId "null"
        datetime2 CreatedDate "null"
        int InsightId "null"
        int DDRequestedId "null"
        int InsightPageId "null"
        int ListingPageId "null"
        int NoteMentionedId "null"
        int OMRequestedId "null"
        int PrivacyPageRequestedId "null"
    }
    UserTeamCategories {
        int Id PK
        int UserId
        int TeamCategoryId FK
    }
```

## Document:  keys and relationships

7 tables, 5 foreign keys.  Owner: DocumentService.  Shows only keys and the IDs that link tables or databases.

```mermaid
erDiagram
    DatumDirectory |o--o{ DatumDirectory : "ParentId"
    DatumDirectory ||--o{ DatumDirectoryFile : "DirectoryId"
    DatumDirectoryFile |o--o{ DocumentVault : "DirectoryFileId"
    DatumDirectory ||--o{ DocumentVaultOMAccess : "DatumDirectoryId"
    DocumentVaultOMAccess ||--o{ DocumentVaultOMAccessHistory : "DocumentVaultOMAccessId"
    DatumDirectory {
        int Id PK
        int PropertyId
        int ParentId FK
        int ConfigurationId
    }
    DatumDirectoryFile {
        int Id PK
        int DirectoryId FK
        int PropertyId
        int ConfigurationId
    }
    DocumentVault {
        int Id PK
        int PropertyId
        int UserId
        int DirectoryFileId FK
        int ConfigurationId
        int HostedConfigurationId
    }
    DocumentVaultOMAccess {
        int Id PK
        int DatumDirectoryId FK
        int UserId
        int ConfigurationId
    }
    DocumentVaultOMAccessHistory {
        int Id PK
        int DocumentVaultOMAccessId FK
    }
    NDATracker {
        int Id PK
        int UserId
        int PropertyId
        int ConfigurationId
        int HostedConfigurationId
    }
    WPOsdUserPropertiesRelations {
        int Id PK
        int UserId
        int PropertyId
        int ConfigurationId
        int DdApprovedByUserId
    }
```

## Document:  all columns

Every column with its SQL Server type.  "null" marks columns that may be empty.

```mermaid
erDiagram
    DatumDirectory |o--o{ DatumDirectory : "ParentId"
    DatumDirectory ||--o{ DatumDirectoryFile : "DirectoryId"
    DatumDirectoryFile |o--o{ DocumentVault : "DirectoryFileId"
    DatumDirectory ||--o{ DocumentVaultOMAccess : "DatumDirectoryId"
    DocumentVaultOMAccess ||--o{ DocumentVaultOMAccessHistory : "DocumentVaultOMAccessId"
    DatumDirectory {
        int Id PK
        int PropertyId
        int ParentId FK "null"
        nvarchar Name
        nvarchar BlobContainer "null"
        nvarchar BlobPath "null"
        int SortOrder
        int EntityStatusId
        int ConfigurationId "null"
        int AccessLevel
        int CreatedBy "null"
        int UpdatedBy "null"
        datetime2 CreatedDate
        datetime2 ModifiedDate "null"
    }
    DatumDirectoryFile {
        int Id PK
        int DirectoryId FK
        int PropertyId
        nvarchar FileName
        nvarchar OriginalFileName "null"
        nvarchar BlobPath "null"
        nvarchar ContentType "null"
        bigint FileSize "null"
        int SortOrder
        int EntityStatusId
        int ConfigurationId "null"
        int CreatedBy "null"
        int UpdatedBy "null"
        datetime2 CreatedDate
        datetime2 ModifiedDate "null"
    }
    DocumentVault {
        int Id PK
        int PropertyId
        int UserId
        int DirectoryFileId FK "null"
        nvarchar FilePath "null"
        nvarchar DocumentType
        datetime2 DownloadDateTime
        int ConfigurationId "null"
        int HostedConfigurationId "null"
        nvarchar UserIpAddress "null"
        int DeviceType
        nvarchar FileIdsString "null"
    }
    DocumentVaultOMAccess {
        int Id PK
        int DatumDirectoryId FK
        int UserId
        nvarchar UserEmail "null"
        int Access
        int IndustryRoleId "null"
        int ConfigurationId "null"
        int CreatedBy "null"
        int UpdatedBy "null"
        datetime2 CreatedDate
        datetime2 ModifiedDate "null"
    }
    DocumentVaultOMAccessHistory {
        int Id PK
        int DocumentVaultOMAccessId FK
        int PreviousStatus
        int NewStatus
        int ChangedBy "null"
        datetime2 ChangedAt
        nvarchar Notes "null"
    }
    NDATracker {
        int Id PK
        int UserId
        int PropertyId
        nvarchar IPAddress "null"
        datetime2 CreatedDateTime
        bit NDASigned
        nvarchar DocId "null"
        nvarchar PDFFile "null"
        nvarchar EmailTo "null"
        int ConfigurationId "null"
        int HostedConfigurationId "null"
    }
    WPOsdUserPropertiesRelations {
        int Id PK
        int UserId
        int PropertyId
        nvarchar DocId "null"
        bit NDASigned
        datetime2 NDASignedDateTime "null"
        nvarchar NDAPDF "null"
        nvarchar NDAIP "null"
        int DuediligenceRequestStatus
        bit DDApproved
        nvarchar DocumentRole
        int ConfigurationId "null"
        int CreatedBy "null"
        int UpdatedBy "null"
        datetime2 CreatedDate
        datetime2 ModifiedDate "null"
        datetime2 DdRequestedDateTime "null"
        datetime2 DdApprovedDateTime "null"
        int DdApprovedByUserId "null"
    }
```

## ApiKey:  keys and relationships

5 tables, 2 foreign keys.  Owner: ApiKeyService.  Shows only keys and the IDs that link tables or databases.

```mermaid
erDiagram
    ScopeActions ||--o{ ScopeDefinitions : "ActionId"
    ScopeResources ||--o{ ScopeDefinitions : "ResourceId"
    ApiKeys {
        int Id PK
        int UserId
        nvarchar KeyHash UK
    }
    EndpointScopeMappings {
        int Id PK
    }
    ScopeActions {
        int Id PK
        varchar Code UK
    }
    ScopeDefinitions {
        int Id PK
        int ActionId FK
        int ResourceId FK
        varchar ScopeString UK
    }
    ScopeResources {
        int Id PK
        varchar Code UK
    }
```

## ApiKey:  all columns

Every column with its SQL Server type.  "null" marks columns that may be empty.

```mermaid
erDiagram
    ScopeActions ||--o{ ScopeDefinitions : "ActionId"
    ScopeResources ||--o{ ScopeDefinitions : "ResourceId"
    ApiKeys {
        int Id PK
        int UserId
        nvarchar Label
        nvarchar KeyHash UK
        nvarchar Scopes
        datetime2 CreatedAt
        datetime2 ExpiresAt "null"
        datetime2 LastUsedAt "null"
        datetime2 RevokedAt "null"
        nvarchar CreatedBy
        nvarchar RevokedBy "null"
    }
    EndpointScopeMappings {
        int Id PK
        nvarchar HttpMethod
        nvarchar RoutePattern
        nvarchar AllowedScopes
        bit IsActive
        datetime2 CreatedAt
    }
    ScopeActions {
        int Id PK
        varchar Code UK
        varchar Name
        varchar Description "null"
        int DisplayOrder
        bit IsActive
        datetime2 CreatedAt
    }
    ScopeDefinitions {
        int Id PK
        int ActionId FK
        int ResourceId FK
        varchar ScopeString UK
        varchar Description "null"
        bit IsWildcard
        bit IsActive
        datetime2 CreatedAt
        int CreatedBy "null"
        int UpdatedBy "null"
    }
    ScopeResources {
        int Id PK
        varchar Code UK
        varchar Name
        varchar Description "null"
        int DisplayOrder
        bit IsActive
        datetime2 CreatedAt
    }
```

## Enrichment:  all columns

One table.  Owner: CompanyEnrichment.

```mermaid
erDiagram
    Companies {
        uniqueidentifier Id PK
        nvarchar AddressStreet "null"
        nvarchar AddressCity "null"
        nvarchar AddressState "null"
        nvarchar AddressPostalCode "null"
        nvarchar AddressCountry "null"
        decimal AnnualRevenueAmount "null"
        nvarchar AnnualRevenueCurrency "null"
        datetime2 CreatedAt
        nvarchar Domain UK "null"
        nvarchar Description "null"
        int EmployeeCount "null"
        nvarchar EmployeeRange "null"
        datetime2 EnrichedAt "null"
        nvarchar EnrichmentSource "null"
        int EnrichmentScore
        int FoundedYear "null"
        nvarchar Industry "null"
        datetime2 LastRefreshedAt "null"
        nvarchar LegalName "null"
        nvarchar LogoUrl "null"
        nvarchar Name
        nvarchar Phone "null"
        nvarchar Sector "null"
        nvarchar SocialLinkedIn "null"
        nvarchar SocialTwitter "null"
        nvarchar SocialFacebook "null"
        nvarchar SocialCrunchbase "null"
        nvarchar Status
    }
```

## IDs that point to another database

SQL Server cannot enforce these, so no foreign key exists.  The code has to keep them right.  Matched by column name and how the code uses the column.

```mermaid
flowchart LR
    SIdentity[("Identity")]
    SContent[("Content")]
    SProperty[("Property")]
    SDocument[("Document")]
    SApiKey[("ApiKey")]
    subgraph TContent["Content database"]
        TContentAcquisitionCriteriaSubType["AcquisitionCriteriaSubType"]
        TContentAcquisitionCriteriaType["AcquisitionCriteriaType"]
        TContentBrokerType["BrokerType"]
        TContentIndustryRole["IndustryRole"]
        TContentInvestorType["InvestorType"]
        TContentPropertyStatus["PropertyStatus"]
    end
    subgraph TIdentity["Identity database"]
        TIdentityConfigurations["Configurations"]
        TIdentityUsers["Users"]
    end
    subgraph TProperty["Property database"]
        TPropertyProperty["Property"]
    end
    SIdentity -. "IndustryRoleId (1 table)" .-> TContentIndustryRole
    SIdentity -. "BrokerTypeId (1 table)" .-> TContentBrokerType
    SIdentity -. "InvestorTypeId (1 table)" .-> TContentInvestorType
    SContent -. "ConfigurationId (8 tables)<br/>HostedConfigurationId (3 tables)" .-> TIdentityConfigurations
    SContent -. "UserId (6 tables)<br/>ApprovedBy (1 table)" .-> TIdentityUsers
    SProperty -. "IndustryRoleId (2 tables)" .-> TContentIndustryRole
    SProperty -. "UserId (8 tables)<br/>ApprovedBy (2 tables)<br/>AdminId (1 table)<br/>AgentId (1 table)<br/>RelatedUserId (1 table)" .-> TIdentityUsers
    SProperty -. "ConfigurationId (8 tables)<br/>HostedConfigurationId (1 table)" .-> TIdentityConfigurations
    SProperty -. "PropertyStatusId (1 table)" .-> TContentPropertyStatus
    SProperty -. "AcquisitionCriteriaTypeId (1 table)" .-> TContentAcquisitionCriteriaType
    SProperty -. "AcquisitionCriteriaSubTypeId (1 table)" .-> TContentAcquisitionCriteriaSubType
    SDocument -. "PropertyId (5 tables)" .-> TPropertyProperty
    SDocument -. "ConfigurationId (6 tables)<br/>HostedConfigurationId (2 tables)" .-> TIdentityConfigurations
    SDocument -. "UserId (4 tables)" .-> TIdentityUsers
    SDocument -. "IndustryRoleId (1 table)" .-> TContentIndustryRole
    SApiKey -. "UserId (1 table)" .-> TIdentityUsers
```
