# Class diagrams:  ContentService

Made from the C# code on main.

## Read insights

CQRS, query side.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class InsightController {
        <<Controller>>
    }
    class GetInsightListingQueryHandler {
        <<Query handler>>
        -IValidator~GetInsightListingQuery~ validator
        +HandleAsync(GetInsightListingQuery) InsightListingResponseModel
    }
    class GetInsightCategoriesQueryHandler {
        <<Query handler>>
        +HandleAsync(GetInsightCategoriesQuery) string[]
    }
    class GetInsightPageQueryHandler {
        <<Query handler that also writes>>
        +HandleAsync(GetInsightPageQuery) InsightDetailModel
    }
    class GetRelatedInsightsQueryHandler {
        <<Query handler>>
        +HandleAsync(GetRelatedInsightsQuery) InsightListingItemModel[]
    }
    class GetFeaturedInsightsQueryHandler {
        <<Query handler>>
        +HandleAsync(GetFeaturedInsightsQuery) InsightListingItemModel[]
    }
    class CheckInsightPageTokenQueryHandler {
        <<Query handler that also writes>>
        +HandleAsync(CheckInsightPageTokenQuery) CheckInsightPageResponseModel
    }
    class CheckInsightPageAccessQueryHandler {
        <<Query handler that also writes>>
        +HandleAsync(CheckInsightPageAccessQuery) InsightPageAccessResponseModel
    }
    class GetPreviewInsightQueryHandler {
        <<Query handler>>
        +HandleAsync(GetPreviewInsightQuery) InsightDetailModel
    }
    class IInsightRepository {
        <<interface>>
        +GetByIdAsync(int) Insight
        +GetByHashIdAsync(int) Insight
        +GetByUrlSlugAsync(string) Insight
        +GetListingAsync(int, string, int, int) tuple
        +GetCategoriesAsync(int) string[]
        +GetRelatedInsightsAsync(int, string, int) Insight[]
        +GetFeaturedInsightsAsync(int) Insight[]
        +GetPreviewAsync(int) Insight
        +AddAsync(Insight) Insight
        +UpdateAsync(Insight) void
    }
    class IAuthServiceConfigurationClient {
        <<interface>>
        +GetByIdAsync(int) ConfigurationDto
        +GetBySiteUrlAsync(string) ConfigurationDto
    }
    class IHashIdService {
        <<interface>>
        +Encode(int, int) string
        +Decode(string) int
    }
    class IInsightPageTrackingRepository {
        <<interface>>
        +AddAsync(InsightPageTracking) InsightPageTracking
    }
    class IInsightsPageTrackHistoryRepository {
        <<interface>>
        +GetByTokenAsync(string) InsightsPageTrackHistory
        +AddAsync(InsightsPageTrackHistory) InsightsPageTrackHistory
        +UpdateAsync(InsightsPageTrackHistory) void
    }
    class IInsightPageAccessRepository {
        <<interface>>
        +GetByUserIdAsync(int, int) InsightPageAccess
        +GetByIndustryRoleAsync(int, int) InsightPageAccess
        +GetDefaultAccessByConfigurationAsync(int) InsightPageAccess[]
        +AddAsync(InsightPageAccess) InsightPageAccess
        +UpdateAsync(InsightPageAccess) void
    }
    class InsightRepository {
        <<Repository>>
    }
    class AuthServiceConfigurationClient {
        <<Service>>
    }
    class HashIdService {
        <<Service>>
    }
    class InsightPageTrackingRepository {
        <<Repository>>
    }
    class InsightsPageTrackHistoryRepository {
        <<Repository>>
    }
    class InsightPageAccessRepository {
        <<Repository>>
    }
    class ContentServiceDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    InsightController --> GetInsightListingQueryHandler
    InsightController --> GetInsightCategoriesQueryHandler
    InsightController --> GetInsightPageQueryHandler
    InsightController --> GetRelatedInsightsQueryHandler
    InsightController --> GetFeaturedInsightsQueryHandler
    InsightController --> CheckInsightPageTokenQueryHandler
    InsightController --> CheckInsightPageAccessQueryHandler
    InsightController --> GetPreviewInsightQueryHandler
    GetInsightListingQueryHandler --> IInsightRepository
    GetInsightListingQueryHandler --> IAuthServiceConfigurationClient
    GetInsightListingQueryHandler --> IHashIdService
    GetInsightCategoriesQueryHandler --> IInsightRepository
    GetInsightPageQueryHandler --> IInsightRepository
    GetInsightPageQueryHandler --> IInsightPageTrackingRepository
    GetInsightPageQueryHandler --> IAuthServiceConfigurationClient
    GetInsightPageQueryHandler --> IHashIdService
    GetRelatedInsightsQueryHandler --> IInsightRepository
    GetRelatedInsightsQueryHandler --> IAuthServiceConfigurationClient
    GetRelatedInsightsQueryHandler --> IHashIdService
    GetFeaturedInsightsQueryHandler --> IInsightRepository
    GetFeaturedInsightsQueryHandler --> IAuthServiceConfigurationClient
    GetFeaturedInsightsQueryHandler --> IHashIdService
    CheckInsightPageTokenQueryHandler --> IInsightsPageTrackHistoryRepository
    CheckInsightPageAccessQueryHandler --> IInsightPageAccessRepository
    GetPreviewInsightQueryHandler --> IInsightRepository
    GetPreviewInsightQueryHandler --> IHashIdService
    IInsightRepository <|.. InsightRepository
    IAuthServiceConfigurationClient <|.. AuthServiceConfigurationClient
    IHashIdService <|.. HashIdService
    IInsightPageTrackingRepository <|.. InsightPageTrackingRepository
    IInsightsPageTrackHistoryRepository <|.. InsightsPageTrackHistoryRepository
    IInsightPageAccessRepository <|.. InsightPageAccessRepository
    InsightRepository --> ContentServiceDbContext
    InsightPageTrackingRepository --> ContentServiceDbContext
    InsightsPageTrackHistoryRepository --> ContentServiceDbContext
    InsightPageAccessRepository --> ContentServiceDbContext
    style InsightController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style GetInsightListingQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetInsightCategoriesQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetInsightPageQueryHandler fill:#f6d5e5,stroke:#b0246a,color:#470b29
    style GetRelatedInsightsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetFeaturedInsightsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style CheckInsightPageTokenQueryHandler fill:#f6d5e5,stroke:#b0246a,color:#470b29
    style CheckInsightPageAccessQueryHandler fill:#f6d5e5,stroke:#b0246a,color:#470b29
    style GetPreviewInsightQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style IInsightRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IAuthServiceConfigurationClient fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IHashIdService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IInsightPageTrackingRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IInsightsPageTrackHistoryRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IInsightPageAccessRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style InsightRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AuthServiceConfigurationClient fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style HashIdService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style InsightPageTrackingRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style InsightsPageTrackHistoryRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style InsightPageAccessRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ContentServiceDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
```

## Change insights data

CQRS, command side.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class InsightController {
        <<Controller>>
    }
    class TrackInsightDocumentCommandHandler {
        <<Command handler>>
        -IValidator~TrackInsightDocumentCommand~ validator
        +HandleAsync(TrackInsightDocumentCommand) InsightDocumentModel
    }
    class CreateNonHostedInsightRedirectCommandHandler {
        <<Command handler>>
        +HandleAsync(CreateNonHostedInsightRedirectCommand) NonHostedInsightResponseModel
    }
    class TrackInsightPageViewCommandHandler {
        <<Command handler>>
        -IValidator~TrackInsightPageViewCommand~ validator
        +HandleAsync(TrackInsightPageViewCommand) bool
    }
    class ShareInsightEmailCommandHandler {
        <<Command handler>>
        +HandleAsync(ShareInsightEmailCommand) ShareInsightEmailResponse
    }
    class IInsightRepository {
        <<interface>>
        +GetByIdAsync(int) Insight
        +GetByHashIdAsync(int) Insight
        +GetByUrlSlugAsync(string) Insight
        +GetListingAsync(int, string, int, int) tuple
        +GetCategoriesAsync(int) string[]
        +GetRelatedInsightsAsync(int, string, int) Insight[]
        +GetFeaturedInsightsAsync(int) Insight[]
        +GetPreviewAsync(int) Insight
        +AddAsync(Insight) Insight
        +UpdateAsync(Insight) void
    }
    class IInsightDocumentTrackingRepository {
        <<interface>>
        +AddAsync(InsightDocumentTracking) InsightDocumentTracking
    }
    class IInsightsPageTrackHistoryRepository {
        <<interface>>
        +GetByTokenAsync(string) InsightsPageTrackHistory
        +AddAsync(InsightsPageTrackHistory) InsightsPageTrackHistory
        +UpdateAsync(InsightsPageTrackHistory) void
    }
    class IAuthServiceConfigurationClient {
        <<interface>>
        +GetByIdAsync(int) ConfigurationDto
        +GetBySiteUrlAsync(string) ConfigurationDto
    }
    class IInsightPageTrackingRepository {
        <<interface>>
        +AddAsync(InsightPageTracking) InsightPageTracking
    }
    class IEmailNotificationService {
        <<interface>>
        +SendContactFormNotificationAsync(string, string, string, string, string, string) void
        +SendInsightSharingEmailAsync(string, string, string[], string, string, string, string, int) void
    }
    class InsightRepository {
        <<Repository>>
    }
    class InsightDocumentTrackingRepository {
        <<Repository>>
    }
    class InsightsPageTrackHistoryRepository {
        <<Repository>>
    }
    class AuthServiceConfigurationClient {
        <<Service>>
    }
    class InsightPageTrackingRepository {
        <<Repository>>
    }
    class EmailNotificationService {
        <<Service>>
    }
    class ContentServiceDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    InsightController --> TrackInsightDocumentCommandHandler
    InsightController --> CreateNonHostedInsightRedirectCommandHandler
    InsightController --> TrackInsightPageViewCommandHandler
    InsightController --> ShareInsightEmailCommandHandler
    TrackInsightDocumentCommandHandler --> IInsightRepository
    TrackInsightDocumentCommandHandler --> IInsightDocumentTrackingRepository
    CreateNonHostedInsightRedirectCommandHandler --> IInsightRepository
    CreateNonHostedInsightRedirectCommandHandler --> IInsightsPageTrackHistoryRepository
    CreateNonHostedInsightRedirectCommandHandler --> IAuthServiceConfigurationClient
    TrackInsightPageViewCommandHandler --> IInsightPageTrackingRepository
    ShareInsightEmailCommandHandler --> IInsightRepository
    ShareInsightEmailCommandHandler --> IEmailNotificationService
    IInsightRepository <|.. InsightRepository
    IInsightDocumentTrackingRepository <|.. InsightDocumentTrackingRepository
    IInsightsPageTrackHistoryRepository <|.. InsightsPageTrackHistoryRepository
    IAuthServiceConfigurationClient <|.. AuthServiceConfigurationClient
    IInsightPageTrackingRepository <|.. InsightPageTrackingRepository
    IEmailNotificationService <|.. EmailNotificationService
    InsightRepository --> ContentServiceDbContext
    InsightDocumentTrackingRepository --> ContentServiceDbContext
    InsightsPageTrackHistoryRepository --> ContentServiceDbContext
    InsightPageTrackingRepository --> ContentServiceDbContext
    style InsightController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style TrackInsightDocumentCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CreateNonHostedInsightRedirectCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style TrackInsightPageViewCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ShareInsightEmailCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style IInsightRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IInsightDocumentTrackingRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IInsightsPageTrackHistoryRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IAuthServiceConfigurationClient fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IInsightPageTrackingRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IEmailNotificationService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style InsightRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style InsightDocumentTrackingRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style InsightsPageTrackHistoryRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AuthServiceConfigurationClient fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style InsightPageTrackingRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style EmailNotificationService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ContentServiceDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
```

## Contact, newsletter, lookup data and settings

CQRS.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class ContactFormController {
        <<Controller>>
    }
    class SubmitContactFormCommandHandler {
        <<Command handler>>
        -IValidator~SubmitContactFormCommand~ validator
        +HandleAsync(SubmitContactFormCommand) SubmitContactFormResponse
    }
    class NewsletterController {
        <<Controller>>
    }
    class SubscribeNewsletterCommandHandler {
        <<Command handler>>
        -IValidator~SubscribeNewsletterCommand~ validator
        +HandleAsync(SubscribeNewsletterCommand) SubscribeNewsletterResponse
    }
    class CommonController {
        <<Controller>>
    }
    class GetStaticDataQueryHandler {
        <<Query handler>>
        +HandleAsync(GetStaticDataQuery) StaticDataResponseModel
    }
    class GetRegionCriteriaQueryHandler {
        <<Query handler>>
        +HandleAsync(GetRegionCriteriaQuery) RegionCriteriaResponseModel
    }
    class ConfigurationController {
        <<Controller>>
    }
    class GetConfigurationQueryHandler {
        <<Query handler>>
        +HandleAsync(GetConfigurationQuery) ConfigurationResponseModel
    }
    class IContactFormSubmissionRepository {
        <<interface>>
        +AddAsync(ContactFormSubmission) ContactFormSubmission
    }
    class IEmailNotificationService {
        <<interface>>
        +SendContactFormNotificationAsync(string, string, string, string, string, string) void
        +SendInsightSharingEmailAsync(string, string, string[], string, string, string, string, int) void
    }
    class INewsletterRepository {
        <<interface>>
        +GetByEmailAsync(string) Newsletter
        +AddAsync(Newsletter) Newsletter
    }
    class IStaticDataRepository {
        <<interface>>
        +GetExchangeStatusesAsync() ExchangeStatus[]
        +GetIndustryRolesAsync() IndustryRole[]
        +GetBrokerTypesAsync() BrokerType[]
        +GetInvestorTypesAsync() InvestorType[]
        +GetSpaceNeedsAsync() SpaceNeeds[]
        +GetCountriesAsync() Country[]
        +GetStatesAsync() State[]
        +GetStatesByCountryAsync(int) State[]
        +GetCompaniesAsync() Company[]
        +GetListingStatusesAsync() ListingStatus[]
        +GetBuildingClassesAsync() BuildingClass[]
        +GetLeaseListingTypesAsync() LeaseListingType[]
        +GetRateTimePeriodsAsync() RateTimePeriod[]
        +GetPropertyConditionsAsync() PropertyCondition[]
    }
    class IMemoryCache {
        <<cache>>
    }
    class IAuthServiceConfigurationClient {
        <<interface>>
        +GetByIdAsync(int) ConfigurationDto
        +GetBySiteUrlAsync(string) ConfigurationDto
    }
    class ContactFormSubmissionRepository {
        <<Repository>>
    }
    class EmailNotificationService {
        <<Service>>
    }
    class NewsletterRepository {
        <<Repository>>
    }
    class StaticDataRepository {
        <<Repository>>
    }
    class AuthServiceConfigurationClient {
        <<Service>>
    }
    class ContentServiceDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    ContactFormController --> SubmitContactFormCommandHandler
    NewsletterController --> SubscribeNewsletterCommandHandler
    CommonController --> GetStaticDataQueryHandler
    CommonController --> GetRegionCriteriaQueryHandler
    ConfigurationController --> GetConfigurationQueryHandler
    SubmitContactFormCommandHandler --> IContactFormSubmissionRepository
    SubmitContactFormCommandHandler --> IEmailNotificationService
    SubscribeNewsletterCommandHandler --> INewsletterRepository
    GetStaticDataQueryHandler --> IStaticDataRepository
    GetStaticDataQueryHandler --> IMemoryCache
    GetRegionCriteriaQueryHandler --> IStaticDataRepository
    GetConfigurationQueryHandler --> IAuthServiceConfigurationClient
    IContactFormSubmissionRepository <|.. ContactFormSubmissionRepository
    IEmailNotificationService <|.. EmailNotificationService
    INewsletterRepository <|.. NewsletterRepository
    IStaticDataRepository <|.. StaticDataRepository
    IAuthServiceConfigurationClient <|.. AuthServiceConfigurationClient
    ContactFormSubmissionRepository --> ContentServiceDbContext
    NewsletterRepository --> ContentServiceDbContext
    StaticDataRepository --> ContentServiceDbContext
    style ContactFormController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style SubmitContactFormCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style NewsletterController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style SubscribeNewsletterCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CommonController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style GetStaticDataQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetRegionCriteriaQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style ConfigurationController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style GetConfigurationQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style IContactFormSubmissionRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IEmailNotificationService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style INewsletterRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IStaticDataRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IMemoryCache fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IAuthServiceConfigurationClient fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ContactFormSubmissionRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style EmailNotificationService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style NewsletterRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style StaticDataRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AuthServiceConfigurationClient fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ContentServiceDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
```

## All commands

6 commands and the handler of each.

```mermaid
classDiagram
    direction LR
    class CreateNonHostedInsightRedirectCommand {
        <<Command>>
        +string HashId
        +int UserId
        +string UserIP
        +int ConfigurationId
    }
    class CreateNonHostedInsightRedirectCommandHandler {
        <<Command handler>>
        +HandleAsync(CreateNonHostedInsightRedirectCommand) NonHostedInsightResponseModel
    }
    class ShareInsightEmailCommand {
        <<Command>>
        +int InsightId
        +string ShareEmail
        +string YourEmail
        +string YourName
        +string Subject
        +string Message
        +string InsightUrl
        +int ConfigurationId
    }
    class ShareInsightEmailCommandHandler {
        <<Command handler>>
        +HandleAsync(ShareInsightEmailCommand) ShareInsightEmailResponse
    }
    class SubmitContactFormCommand {
        <<Command>>
        +string FirstName
        +string LastName
        +string Email
        +string Phone
        +string Subject
        +string Message
        +string FilePath
        +string FileName
        +string FileMimeType
        +string IpAddress
        +string UserAgent
        +int ConfigurationId
    }
    class SubmitContactFormCommandHandler {
        <<Command handler>>
        +HandleAsync(SubmitContactFormCommand) SubmitContactFormResponse
    }
    class SubscribeNewsletterCommand {
        <<Command>>
        +string Email
        +int UserId
        +string RequestIp
    }
    class SubscribeNewsletterCommandHandler {
        <<Command handler>>
        +HandleAsync(SubscribeNewsletterCommand) SubscribeNewsletterResponse
    }
    class TrackInsightDocumentCommand {
        <<Command>>
        +int InsightId
        +int UserId
        +string UserIP
        +int ConfigurationId
    }
    class TrackInsightDocumentCommandHandler {
        <<Command handler>>
        +HandleAsync(TrackInsightDocumentCommand) InsightDocumentModel
    }
    class TrackInsightPageViewCommand {
        <<Command>>
        +int InsightId
        +int UserId
        +string UserIP
        +string Device
        +int ConfigurationId
        +int HostedConfigurationId
        +bool IsNonHosted
    }
    class TrackInsightPageViewCommandHandler {
        <<Command handler>>
        +HandleAsync(TrackInsightPageViewCommand) bool
    }
    CreateNonHostedInsightRedirectCommand ..> CreateNonHostedInsightRedirectCommandHandler : handled by
    ShareInsightEmailCommand ..> ShareInsightEmailCommandHandler : handled by
    SubmitContactFormCommand ..> SubmitContactFormCommandHandler : handled by
    SubscribeNewsletterCommand ..> SubscribeNewsletterCommandHandler : handled by
    TrackInsightDocumentCommand ..> TrackInsightDocumentCommandHandler : handled by
    TrackInsightPageViewCommand ..> TrackInsightPageViewCommandHandler : handled by
    style CreateNonHostedInsightRedirectCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CreateNonHostedInsightRedirectCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ShareInsightEmailCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ShareInsightEmailCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style SubmitContactFormCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style SubmitContactFormCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style SubscribeNewsletterCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style SubscribeNewsletterCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style TrackInsightDocumentCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style TrackInsightDocumentCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style TrackInsightPageViewCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style TrackInsightPageViewCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
```

## All queries

11 queries and the handler of each.

```mermaid
classDiagram
    direction LR
    class CheckInsightPageAccessQuery {
        <<Query>>
        +int ConfigurationId
        +int UserId
        +string Email
        +int IndustryRoleId
        +bool IsRequest
    }
    class CheckInsightPageAccessQueryHandler {
        <<Query handler that also writes>>
        +HandleAsync(CheckInsightPageAccessQuery) InsightPageAccessResponseModel
    }
    class CheckInsightPageTokenQuery {
        <<Query>>
        +string Token
        +int CurrentUserId
    }
    class CheckInsightPageTokenQueryHandler {
        <<Query handler that also writes>>
        +HandleAsync(CheckInsightPageTokenQuery) CheckInsightPageResponseModel
    }
    class GetConfigurationQuery {
        <<Query>>
        +int ConfigurationId
    }
    class GetConfigurationQueryHandler {
        <<Query handler>>
        +HandleAsync(GetConfigurationQuery) ConfigurationResponseModel
    }
    class GetFeaturedInsightsQuery {
        <<Query>>
        +int ConfigurationId
    }
    class GetFeaturedInsightsQueryHandler {
        <<Query handler>>
        +HandleAsync(GetFeaturedInsightsQuery) InsightListingItemModel[]
    }
    class GetInsightCategoriesQuery {
        <<Query>>
        +int ConfigurationId
    }
    class GetInsightCategoriesQueryHandler {
        <<Query handler>>
        +HandleAsync(GetInsightCategoriesQuery) string[]
    }
    class GetInsightListingQuery {
        <<Query>>
        +int ConfigurationId
        +string Category
        +int Page
        +int PageSize
    }
    class GetInsightListingQueryHandler {
        <<Query handler>>
        +HandleAsync(GetInsightListingQuery) InsightListingResponseModel
    }
    class GetInsightPageQuery {
        <<Query>>
        +int ConfigurationId
        +string InsightId
        +bool IsInsightView
        +string Device
        +string UserIP
        +int UserId
    }
    class GetInsightPageQueryHandler {
        <<Query handler that also writes>>
        +HandleAsync(GetInsightPageQuery) InsightDetailModel
    }
    class GetPreviewInsightQuery {
        <<Query>>
        +string HashId
        +int ConfigurationId
    }
    class GetPreviewInsightQueryHandler {
        <<Query handler>>
        +HandleAsync(GetPreviewInsightQuery) InsightDetailModel
    }
    class GetRegionCriteriaQuery {
        <<Query>>
        +int[] RegionIds
    }
    class GetRegionCriteriaQueryHandler {
        <<Query handler>>
        +HandleAsync(GetRegionCriteriaQuery) RegionCriteriaResponseModel
    }
    class GetRelatedInsightsQuery {
        <<Query>>
        +int ConfigurationId
        +string Category
        +int ExcludeInsightId
    }
    class GetRelatedInsightsQueryHandler {
        <<Query handler>>
        +HandleAsync(GetRelatedInsightsQuery) InsightListingItemModel[]
    }
    class GetStaticDataQuery {
        <<Query>>
    }
    class GetStaticDataQueryHandler {
        <<Query handler>>
        +HandleAsync(GetStaticDataQuery) StaticDataResponseModel
    }
    CheckInsightPageAccessQuery ..> CheckInsightPageAccessQueryHandler : handled by
    CheckInsightPageTokenQuery ..> CheckInsightPageTokenQueryHandler : handled by
    GetConfigurationQuery ..> GetConfigurationQueryHandler : handled by
    GetFeaturedInsightsQuery ..> GetFeaturedInsightsQueryHandler : handled by
    GetInsightCategoriesQuery ..> GetInsightCategoriesQueryHandler : handled by
    GetInsightListingQuery ..> GetInsightListingQueryHandler : handled by
    GetInsightPageQuery ..> GetInsightPageQueryHandler : handled by
    GetPreviewInsightQuery ..> GetPreviewInsightQueryHandler : handled by
    GetRegionCriteriaQuery ..> GetRegionCriteriaQueryHandler : handled by
    GetRelatedInsightsQuery ..> GetRelatedInsightsQueryHandler : handled by
    GetStaticDataQuery ..> GetStaticDataQueryHandler : handled by
    style CheckInsightPageAccessQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style CheckInsightPageAccessQueryHandler fill:#f6d5e5,stroke:#b0246a,color:#470b29
    style CheckInsightPageTokenQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style CheckInsightPageTokenQueryHandler fill:#f6d5e5,stroke:#b0246a,color:#470b29
    style GetConfigurationQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetConfigurationQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetFeaturedInsightsQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetFeaturedInsightsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetInsightCategoriesQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetInsightCategoriesQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetInsightListingQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetInsightListingQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetInsightPageQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetInsightPageQueryHandler fill:#f6d5e5,stroke:#b0246a,color:#470b29
    style GetPreviewInsightQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetPreviewInsightQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetRegionCriteriaQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetRegionCriteriaQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetRelatedInsightsQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetRelatedInsightsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetStaticDataQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetStaticDataQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
```

## Domain model:  insights

Dotted lines with an ID are links by ID only, not object references.  Violet = domain, grey = value object or enumeration, yellow = domain event, blue = read model.  No domain events are raised.

```mermaid
classDiagram
    direction TB
    class InsightDocumentTracking {
        <<Entity>>
        +int Id
        +int UserId
        +int InsightId
        +string UserIP
        +DateTime DateEntered
        +DateTime LastModifiedAt
        +int ConfigurationId
        +int HostedConfigurationId
        +Create(...) InsightDocumentTracking$
    }
    class Insight {
        <<Aggregate root>>
        +int PostAuthor
        +DateTime PostDate
        +string PostTitle
        +string PostExcerpt
        +string PostStatus
        +int CommentStatus
        +DateTime PostModified
        +string PostContentFiltered
        +string Guid
        +int CommentCount
        +string Authors
        +short FeaturedInsight
        +string Category
        +string PostTags
        +string DocumentPermission
        +DateTime PublishedDate
        +string KeyPhrase
        +string MetaDescription
        +int DisplayOrder
        +string InsightVideoLink
        +bool IsDeleted
        +DateTime DeletedDate
        +DateTime LastModifiedAt
        +DateTime PostDateGMT
        +DateTime PostModifiedGMT
        +short PostVisibility
        +int ConfigurationId
        +int InsightElements
        +bool HasImageRights
        +string PrivateListingUrl
        +string BlobStorageUrl
        +string UrlSlug
        +string HashId
        +int SaveStatusId
        +InsightImage[] Images
        +InsightElement[] Elements
        +InsightTag[] Tags
        +InsightsMapping[] Mappings
        +Create(...) Insight$
        +MarkAsDeleted() void
        +Publish() void
    }
    class ContactFormSubmission {
        <<Entity>>
        +int Id
        +string FirstName
        +string LastName
        +string Phone
        +string Email
        +string Subject
        +string Message
        +string FilePath
        +string FileName
        +string FileMimeType
        +string IpAddress
        +string UserAgent
        +int ConfigurationId
        +DateTime CreatedDate
        +DateTime LastModifiedAt
        +Create(...) ContactFormSubmission$
    }
    class InsightsMapping {
        <<Entity>>
        +int Id
        +int InsightId
        +int ConfigurationId
        +int StageStatusId
        +int SaveStatusId
        +bool IsFeatured
        +int DisplayOrder
        +bool ModifiedByHost
        +int CreatedBy
        +DateTime CreatedDate
        +int UpdatedBy
        +DateTime UpdatedDate
        +DateTime LastModifiedAt
        +Insight Insight
    }
    class InsightTag {
        <<Entity>>
        +int Id
        +int InsightId
        +string TagName
        +bool IsSelected
        +bool IsDeleted
        +DateTime LastModifiedAt
        +Insight Insight
    }
    class InsightElement {
        <<Entity>>
        +int Id
        +int InsightId
        +int InsightElementTypeId
        +int ElementOrder
        +string Content
        +DateTime LastModifiedAt
        +Insight Insight
        +InsightElementType ElementType
    }
    class InsightPageTracking {
        <<Entity>>
        +int Id
        +int UserId
        +int InsightId
        +string UserIP
        +bool BrowseFromMobile
        +DateTime DateEntered
        +DateTime LastModifiedAt
        +int ConfigurationId
        +int HostedConfigurationId
        +Create(...) InsightPageTracking$
    }
    class FeaturedInsight {
        <<Entity>>
        +int Id
        +int InsightId
        +int ConfigurationId
        +int DisplayOrder
        +DateTime CreatedDate
        +DateTime LastModifiedAt
        +Insight Insight
        +Create(int, int, int) FeaturedInsight$
    }
    class Newsletter {
        <<Entity>>
        +int Id
        +string Email
        +int UserId
        +string RequestIp
        +DateTime CreatedDate
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +DateTime LastModifiedAt
        +Create(string, int, string) Newsletter$
    }
    class InsightImage {
        <<Entity>>
        +int Id
        +int InsightId
        +string ImageId
        +int UserId
        +bool IsProcess
        +bool IsDelete
        +DateTime CreatedDate
        +string UniqueId
        +string Filename
        +bool IsSaveFTP
        +short ImageMode
        +string Thumbnail
        +int ImageOrder
        +bool IsUploaded
        +DateTime LastModifiedAt
        +string FilePath
        +int PageCount
        +Insight Insight
        +Create(...) InsightImage$
    }
    class InsightsPageTrackHistory {
        <<Entity>>
        +int Id
        +int InsightId
        +int UserId
        +string UserIP
        +string Token
        +int ConfigurationId
        +int HostedConfigurationId
        +int Status
        +int CreatedBy
        +DateTime CreatedDate
        +Create(...) InsightsPageTrackHistory$
        +MarkAsUsed() void
    }
    class InsightElementType {
        <<Entity>>
        +int Id
        +string Name
    }
    class InsightPageAccess {
        <<Entity>>
        +int Id
        +int IndustryRoleId
        +int UserId
        +string Email
        +int Access
        +bool HasDefaultAccess
        +int ConfigurationId
        +int ApprovedBy
        +DateTime ApprovedDate
        +int RejectedBy
        +DateTime RejectedDate
        +int CreatedBy
        +DateTime CreatedDate
        +int UpdatedBy
        +DateTime UpdatedDate
        +DateTime LastModifiedAt
        +Create(int, int, int) InsightPageAccess$
        +Approve(int) void
        +Reject(int) void
    }
    Insight "1" <.. "*" InsightDocumentTracking : InsightId
    Insight "1" --> "*" InsightImage : Images
    Insight "1" --> "*" InsightElement : Elements
    Insight "1" --> "*" InsightTag : Tags
    Insight "1" --> "*" InsightsMapping : Mappings
    InsightsMapping --> Insight : Insight
    Insight "1" <.. "*" InsightsMapping : InsightId
    InsightTag --> Insight : Insight
    Insight "1" <.. "*" InsightTag : InsightId
    InsightElement --> Insight : Insight
    InsightElement --> InsightElementType : ElementType
    Insight "1" <.. "*" InsightElement : InsightId
    InsightElementType "1" <.. "*" InsightElement : InsightElementTypeId
    Insight "1" <.. "*" InsightPageTracking : InsightId
    FeaturedInsight --> Insight : Insight
    Insight "1" <.. "*" FeaturedInsight : InsightId
    InsightImage --> Insight : Insight
    Insight "1" <.. "*" InsightImage : InsightId
    Insight "1" <.. "*" InsightsPageTrackHistory : InsightId
    style InsightDocumentTracking fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style Insight fill:#e2dcf8,stroke:#5b3fc4,color:#20124d
    style ContactFormSubmission fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style InsightsMapping fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style InsightTag fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style InsightElement fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style InsightPageTracking fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style FeaturedInsight fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style Newsletter fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style InsightImage fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style InsightsPageTrackHistory fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style InsightElementType fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style InsightPageAccess fill:#f2effc,stroke:#7e6bcb,color:#20124d
```

## Domain model:  lookup data

Dotted lines with an ID are links by ID only, not object references.  Violet = domain, grey = value object or enumeration, yellow = domain event, blue = read model.

```mermaid
classDiagram
    direction TB
    class LeaseListingType {
        <<Entity>>
        +int Id
        +string Description
        +bool Active
        +string Name
    }
    class ListingStatus {
        <<Entity>>
        +int Id
        +string Description
        +bool IsActive
        +string Name
    }
    class AcquisitionCriteriaType {
        <<Entity>>
        +int Id
        +string Name
        +int ModuleId
        +int RegionId
        +short Status
        +AcquisitionCriteriaSubType[] SubTypes
    }
    class IndustryRole {
        <<Entity>>
        +int Id
        +string Role
        +short DisplayOrder
        +bool Active
    }
    class ExchangeStatus {
        <<Entity>>
        +int Id
        +string ExchangeStatusName
        +string Code
        +bool Active
    }
    class State {
        <<Entity>>
        +int Id
        +string Code
        +string StateName
        +string Name
    }
    class LeaseCategory {
        <<Entity>>
        +int Id
        +string Name
        +bool Active
    }
    class Country {
        <<Entity>>
        +int Id
        +string Code
        +string CountryName
        +bool Active
        +string Name
    }
    class Company {
        <<Entity>>
        +int Id
        +string CompanyName
        +bool IsDelete
        +bool Active
        +string Name
    }
    class InvestorType {
        <<Entity>>
        +int Id
        +string Type
        +bool Active
    }
    class BuildingClass {
        <<Entity>>
        +int Id
        +string Description
        +bool Active
        +string Name
    }
    class PropertyCondition {
        <<Entity>>
        +int Id
        +string Description
        +bool Active
        +string Name
    }
    class SpaceNeeds {
        <<Entity>>
        +int Id
        +string Name
        +int Order
        +bool Active
    }
    class BrokerType {
        <<Entity>>
        +int Id
        +string Type
        +bool Active
        +bool IsAdminType
    }
    class RateTimePeriod {
        <<Entity>>
        +int Id
        +string Description
        +int SortOrder
        +bool Active
        +string Name
        +int DisplayOrder
    }
    class AcquisitionCriteriaSubType {
        <<Entity>>
        +int Id
        +string Name
        +int AcquisitionTypeId
        +short Status
        +AcquisitionCriteriaType AcquisitionType
    }
    class PreferredModule {
        <<Entity>>
        +int Id
        +string Name
        +short Status
    }
    AcquisitionCriteriaType "1" --> "*" AcquisitionCriteriaSubType : SubTypes
    AcquisitionCriteriaSubType --> AcquisitionCriteriaType : AcquisitionType
    style LeaseListingType fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style ListingStatus fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style AcquisitionCriteriaType fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style IndustryRole fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style ExchangeStatus fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style State fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style LeaseCategory fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style Country fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style Company fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style InvestorType fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style BuildingClass fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style PropertyCondition fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style SpaceNeeds fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style BrokerType fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style RateTimePeriod fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style AcquisitionCriteriaSubType fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style PreferredModule fill:#f2effc,stroke:#7e6bcb,color:#20124d
```
