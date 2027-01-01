# Class diagrams:  PropertyService

Made from the C# code on main.

## Read properties

CQRS, query side.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class PropertyController {
        <<Controller>>
    }
    class SearchPropertiesQueryHandler {
        <<Query handler>>
        -IValidator~SearchPropertiesQuery~ validator
        +HandleAsync(SearchPropertiesQuery) PagedResult~PropertyResponseModel~
    }
    class GetTotalByFilterQueryHandler {
        <<Query handler>>
        +HandleAsync(GetTotalByFilterQuery) int
    }
    class GetPropertyQueryHandler {
        <<Query handler>>
        +HandleAsync(GetPropertyQuery) PropertyResponseModel
    }
    class GetPropertyPreviewQueryHandler {
        <<Query handler>>
        -IValidator~GetPropertyPreviewQuery~ validator
        +HandleAsync(GetPropertyPreviewQuery) PropertyResponseModel
    }
    class GetFeaturedListingsQueryHandler {
        <<Query handler>>
        +HandleAsync(GetFeaturedListingsQuery) PropertyResponseModel[]
    }
    class GetPropertyByGuidQueryHandler {
        <<Query handler>>
        -IValidator~GetPropertyByGuidQuery~ validator
        +HandleAsync(GetPropertyByGuidQuery) PropertyResponseModel
    }
    class GetPropertyHighlightsQueryHandler {
        <<Query handler>>
        -IValidator~GetPropertyHighlightsQuery~ validator
        +HandleAsync(GetPropertyHighlightsQuery) PropertyHighlightResponseModel[]
    }
    class IPropertyRepository {
        <<interface>>
        +GetByIdAsync(PropertyId) Property
        +GetByHashIdAsync(string) Property
        +GetByGuidAsync(string) Property
        +GetByUrlSlugAsync(string) Property
        +SearchAsync(int, int, int, bool) Property[]
        +AddAsync(Property) void
        +UpdateAsync(Property) void
        +DeleteAsync(Property) void
        +ExistsByHashIdAsync(string) bool
        +ExistsByUrlSlugAsync(string) bool
        +GetFeaturedListingsAsync(int, int) Property[]
        +GetTotalByFilterAsync(PropertySearchFilter) int
        +AdvancedSearchAsync(PropertySearchFilter) tuple
        +GetByIdsAsync(int[]) Property[]
    }
    class IPropertyHighlightsRepository {
        <<interface>>
        +GetByPropertyIdAsync(int) PropertyHighlights[]
    }
    class PropertyRepository {
        <<Repository>>
    }
    class PropertyHighlightsRepository {
        <<Repository>>
    }
    class PropertyServiceDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    PropertyController --> SearchPropertiesQueryHandler
    PropertyController --> GetTotalByFilterQueryHandler
    PropertyController --> GetPropertyQueryHandler
    PropertyController --> GetPropertyPreviewQueryHandler
    PropertyController --> GetFeaturedListingsQueryHandler
    PropertyController --> GetPropertyByGuidQueryHandler
    PropertyController --> GetPropertyHighlightsQueryHandler
    SearchPropertiesQueryHandler --> IPropertyRepository
    GetTotalByFilterQueryHandler --> IPropertyRepository
    GetPropertyQueryHandler --> IPropertyRepository
    GetPropertyPreviewQueryHandler --> IPropertyRepository
    GetFeaturedListingsQueryHandler --> IPropertyRepository
    GetPropertyByGuidQueryHandler --> IPropertyRepository
    GetPropertyHighlightsQueryHandler --> IPropertyHighlightsRepository
    GetPropertyHighlightsQueryHandler --> IPropertyRepository
    IPropertyRepository <|.. PropertyRepository
    IPropertyHighlightsRepository <|.. PropertyHighlightsRepository
    PropertyRepository --> PropertyServiceDbContext
    PropertyHighlightsRepository --> PropertyServiceDbContext
    style PropertyController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style SearchPropertiesQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetTotalByFilterQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetPropertyQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetPropertyPreviewQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetFeaturedListingsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetPropertyByGuidQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetPropertyHighlightsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style IPropertyRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IPropertyHighlightsRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style PropertyRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style PropertyHighlightsRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style PropertyServiceDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
```

## Change properties

CQRS, command side.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class PropertyController {
        <<Controller>>
    }
    class CreatePropertyCommandHandler {
        <<Command handler>>
        -IValidator~CreatePropertyCommand~ validator
        +HandleAsync(CreatePropertyCommand) PropertyResponseModel
    }
    class UpdatePropertyCommandHandler {
        <<Command handler>>
        -IValidator~UpdatePropertyCommand~ validator
        +HandleAsync(UpdatePropertyCommand) PropertyResponseModel
    }
    class DeletePropertyCommandHandler {
        <<Command handler>>
        -IValidator~DeletePropertyCommand~ validator
        +HandleAsync(DeletePropertyCommand) bool
    }
    class AddPressReleaseHistoryCommandHandler {
        <<Command handler>>
        -IValidator~AddPressReleaseHistoryCommand~ validator
        +HandleAsync(AddPressReleaseHistoryCommand) AddPressReleaseHistoryResponse
    }
    class IPropertyRepository {
        <<interface>>
        +GetByIdAsync(PropertyId) Property
        +GetByHashIdAsync(string) Property
        +GetByGuidAsync(string) Property
        +GetByUrlSlugAsync(string) Property
        +SearchAsync(int, int, int, bool) Property[]
        +AddAsync(Property) void
        +UpdateAsync(Property) void
        +DeleteAsync(Property) void
        +ExistsByHashIdAsync(string) bool
        +ExistsByUrlSlugAsync(string) bool
        +GetFeaturedListingsAsync(int, int) Property[]
        +GetTotalByFilterAsync(PropertySearchFilter) int
        +AdvancedSearchAsync(PropertySearchFilter) tuple
        +GetByIdsAsync(int[]) Property[]
    }
    class IPressReleaseService {
        <<interface>>
        +GetPressReleaseInfoAsync(int) PressReleaseInfo
        +AddPressReleaseHistoryAsync(int, int, string, string, int) void
    }
    class PropertyRepository {
        <<Repository>>
    }
    class PressReleaseService {
        <<Service>>
    }
    class PropertyServiceDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    PropertyController --> CreatePropertyCommandHandler
    PropertyController --> UpdatePropertyCommandHandler
    PropertyController --> DeletePropertyCommandHandler
    PropertyController --> AddPressReleaseHistoryCommandHandler
    CreatePropertyCommandHandler --> IPropertyRepository
    UpdatePropertyCommandHandler --> IPropertyRepository
    DeletePropertyCommandHandler --> IPropertyRepository
    AddPressReleaseHistoryCommandHandler --> IPressReleaseService
    AddPressReleaseHistoryCommandHandler --> IPropertyRepository
    IPropertyRepository <|.. PropertyRepository
    IPressReleaseService <|.. PressReleaseService
    PropertyRepository --> PropertyServiceDbContext
    PressReleaseService --> PropertyServiceDbContext
    style PropertyController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style CreatePropertyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style UpdatePropertyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style DeletePropertyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style AddPressReleaseHistoryCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style IPropertyRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IPressReleaseService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style PropertyRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style PressReleaseService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style PropertyServiceDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
```

## Favorites and visitor actions

CQRS.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class PropertyFavoriteController {
        <<Controller>>
    }
    class AddFavoriteCommandHandler {
        <<Command handler>>
        -IValidator~AddFavoriteCommand~ validator
        +HandleAsync(AddFavoriteCommand) bool
    }
    class RemoveFavoriteCommandHandler {
        <<Command handler>>
        -IValidator~RemoveFavoriteCommand~ validator
        +HandleAsync(RemoveFavoriteCommand) bool
    }
    class GetFavoritePropertiesQueryHandler {
        <<Query handler>>
        -IValidator~GetFavoritePropertiesQuery~ validator
        +HandleAsync(GetFavoritePropertiesQuery) PagedResult~PropertyResponseModel~
    }
    class PropertyInteractionController {
        <<Controller>>
    }
    class SharePropertyCommandHandler {
        <<Command handler>>
        -IValidator~SharePropertyCommand~ validator
        +HandleAsync(SharePropertyCommand) bool
    }
    class ContactPropertyCommandHandler {
        <<Command handler>>
        -IValidator~ContactPropertyCommand~ validator
        +HandleAsync(ContactPropertyCommand) bool
    }
    class RecordPageViewCommandHandler {
        <<Command handler>>
        -IValidator~RecordPageViewCommand~ validator
        +HandleAsync(RecordPageViewCommand) bool
    }
    class RequestInquireCommandHandler {
        <<Command handler>>
        -IValidator~RequestInquireCommand~ validator
        +HandleAsync(RequestInquireCommand) bool
    }
    class TourSharingPropertyCommandHandler {
        <<Command handler>>
        -IValidator~TourSharingPropertyCommand~ validator
        +HandleAsync(TourSharingPropertyCommand) TourSharingPropertyResponse
    }
    class IPropertyRepository {
        <<interface>>
        +GetByIdAsync(PropertyId) Property
        +GetByHashIdAsync(string) Property
        +GetByGuidAsync(string) Property
        +GetByUrlSlugAsync(string) Property
        +SearchAsync(int, int, int, bool) Property[]
        +AddAsync(Property) void
        +UpdateAsync(Property) void
        +DeleteAsync(Property) void
        +ExistsByHashIdAsync(string) bool
        +ExistsByUrlSlugAsync(string) bool
        +GetFeaturedListingsAsync(int, int) Property[]
        +GetTotalByFilterAsync(PropertySearchFilter) int
        +AdvancedSearchAsync(PropertySearchFilter) tuple
        +GetByIdsAsync(int[]) Property[]
    }
    class IFavoritePropertyRepository {
        <<interface>>
        +GetByUserAndPropertyAsync(int, int) FavoriteProperty
        +GetByUserIdAsync(int, int) FavoriteProperty[]
        +GetFavoritePropertyIdsAsync(int, int) int[]
        +IsFavoriteAsync(int, int) bool
        +AddAsync(FavoriteProperty) void
        +UpdateAsync(FavoriteProperty) void
        +DeleteAsync(FavoriteProperty) void
        +GetCountByUserIdAsync(int, int) int
    }
    class IEmailService {
        <<interface>>
        +SendEmailAsync(string, EmailRecipient[], string, string, string) bool
    }
    class IPropertyAgentRepository {
        <<interface>>
        +GetByPropertyIdAsync(PropertyId) PropertyAgent[]
        +GetNotificationEnabledAgentsAsync(PropertyId) PropertyAgent[]
        +GetNotificationEnabledAgentIdsAsync(PropertyId) int[]
        +GetByIdAsync(PropertyAgentId) PropertyAgent
        +AddAsync(PropertyAgent) void
        +UpdateAsync(PropertyAgent) void
        +DeleteAsync(PropertyAgent) void
    }
    class IUserInfoService {
        <<interface>>
        +GetUsersByIdsAsync(int[]) UserInfo[]
        +GetUserByIdAsync(int) UserInfo
        +GetAgentsByConfigurationIdAsync(int, bool, bool) AgentInfo[]
        +GetAgentsByChildSiteAsync(int, int, int, bool) AgentsByChildSiteResult
        +GetAgentByUsernameAsync(string) AgentInfo
        +GetAgentsByIdsAsync(int[]) AgentInfo[]
        +GetAdminUserIdsAsync(int) int[]
        +GetRecentlyModifiedUserIdsAsync(int) int[]
    }
    class IPropertyPageViewRepository {
        <<interface>>
        +AddAsync(PropertyPageView) void
        +GetViewCountByPropertyIdAsync(int) int
        +GetByPropertyIdAsync(int, DateTime, DateTime) PropertyPageView[]
    }
    class IAgentRepository {
        <<interface>>
        +GetByIdAsync(int) Agent
        +GetByIdsAsync(int[]) Agent[]
        +GetByUsernameAsync(string) Agent
        +GetAgentsAsync(int, bool, bool) Agent[]
        +GetAgentsChildSiteAsync(int, int, int, bool) tuple
    }
    class ITourRequestRepository {
        <<interface>>
        +AddAsync(TourRequest) TourRequest
        +GetByPropertyIdAsync(int) TourRequest[]
        +GetByUserIdAsync(int) TourRequest[]
    }
    class PropertyRepository {
        <<Repository>>
    }
    class FavoritePropertyRepository {
        <<Repository>>
    }
    class SendGridEmailService {
        <<Service>>
    }
    class PropertyAgentRepository {
        <<Repository>>
    }
    class AuthServiceUserInfoService {
        <<Service>>
    }
    class PropertyPageViewRepository {
        <<Repository>>
    }
    class AgentRepository {
        <<Repository>>
    }
    class TourRequestRepository {
        <<Repository>>
    }
    class PropertyServiceDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    PropertyFavoriteController --> AddFavoriteCommandHandler
    PropertyFavoriteController --> RemoveFavoriteCommandHandler
    PropertyFavoriteController --> GetFavoritePropertiesQueryHandler
    PropertyInteractionController --> SharePropertyCommandHandler
    PropertyInteractionController --> ContactPropertyCommandHandler
    PropertyInteractionController --> RecordPageViewCommandHandler
    PropertyInteractionController --> RequestInquireCommandHandler
    PropertyInteractionController --> TourSharingPropertyCommandHandler
    AddFavoriteCommandHandler --> IPropertyRepository
    AddFavoriteCommandHandler --> IFavoritePropertyRepository
    RemoveFavoriteCommandHandler --> IPropertyRepository
    RemoveFavoriteCommandHandler --> IFavoritePropertyRepository
    GetFavoritePropertiesQueryHandler --> IFavoritePropertyRepository
    GetFavoritePropertiesQueryHandler --> IPropertyRepository
    SharePropertyCommandHandler --> IPropertyRepository
    SharePropertyCommandHandler --> IEmailService
    ContactPropertyCommandHandler --> IPropertyRepository
    ContactPropertyCommandHandler --> IPropertyAgentRepository
    ContactPropertyCommandHandler --> IUserInfoService
    ContactPropertyCommandHandler --> IEmailService
    RecordPageViewCommandHandler --> IPropertyRepository
    RecordPageViewCommandHandler --> IPropertyPageViewRepository
    RequestInquireCommandHandler --> IPropertyRepository
    RequestInquireCommandHandler --> IPropertyAgentRepository
    RequestInquireCommandHandler --> IUserInfoService
    RequestInquireCommandHandler --> IEmailService
    TourSharingPropertyCommandHandler --> IPropertyRepository
    TourSharingPropertyCommandHandler --> IPropertyAgentRepository
    TourSharingPropertyCommandHandler --> IAgentRepository
    TourSharingPropertyCommandHandler --> ITourRequestRepository
    TourSharingPropertyCommandHandler --> IEmailService
    IPropertyRepository <|.. PropertyRepository
    IFavoritePropertyRepository <|.. FavoritePropertyRepository
    IEmailService <|.. SendGridEmailService
    IPropertyAgentRepository <|.. PropertyAgentRepository
    IUserInfoService <|.. AuthServiceUserInfoService
    IPropertyPageViewRepository <|.. PropertyPageViewRepository
    IAgentRepository <|.. AgentRepository
    ITourRequestRepository <|.. TourRequestRepository
    PropertyRepository --> PropertyServiceDbContext
    FavoritePropertyRepository --> PropertyServiceDbContext
    PropertyAgentRepository --> PropertyServiceDbContext
    PropertyPageViewRepository --> PropertyServiceDbContext
    AgentRepository --> IUserInfoService
    AgentRepository --> PropertyServiceDbContext
    TourRequestRepository --> PropertyServiceDbContext
    style PropertyFavoriteController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style AddFavoriteCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RemoveFavoriteCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style GetFavoritePropertiesQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style PropertyInteractionController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style SharePropertyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ContactPropertyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RecordPageViewCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RequestInquireCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style TourSharingPropertyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style IPropertyRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IFavoritePropertyRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IEmailService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IPropertyAgentRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IUserInfoService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IPropertyPageViewRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IAgentRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ITourRequestRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style PropertyRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style FavoritePropertyRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style SendGridEmailService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style PropertyAgentRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AuthServiceUserInfoService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style PropertyPageViewRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AgentRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style TourRequestRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style PropertyServiceDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
```

## Agents and search index

CQRS.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class AgentController {
        <<Controller>>
    }
    class GetAgentsQueryHandler {
        <<Query handler>>
        +HandleAsync(GetAgentsQuery) AgentListResponseModel
    }
    class GetAgentByUsernameQueryHandler {
        <<Query handler>>
        -IValidator~GetAgentByUsernameQuery~ validator
        +HandleAsync(GetAgentByUsernameQuery) AgentResponseModel
    }
    class GetAgentsChildSiteQueryHandler {
        <<Query handler>>
        +HandleAsync(GetAgentsChildSiteQuery) AgentChildSiteResponseModel
    }
    class IndexController {
        <<Controller>>
    }
    class UploadPropertiesIndexCommandHandler {
        <<Command handler>>
        +HandleAsync(UploadPropertiesIndexCommand) IndexUploadResult
    }
    class UploadUsersIndexCommandHandler {
        <<Command handler>>
        +HandleAsync(UploadUsersIndexCommand) IndexUploadResult
    }
    class IAgentRepository {
        <<interface>>
        +GetByIdAsync(int) Agent
        +GetByIdsAsync(int[]) Agent[]
        +GetByUsernameAsync(string) Agent
        +GetAgentsAsync(int, bool, bool) Agent[]
        +GetAgentsChildSiteAsync(int, int, int, bool) tuple
    }
    class ITeamSubCategoryRepository {
        <<interface>>
        +GetByConfigurationIdAsync(int) TeamSubCategory[]
        +GetAgentCountAsync(int, int[]) int
        +GetAgentCountsBatchAsync(int[], int[]) Dictionary
    }
    class IAzureSearchIndexService {
        <<interface>>
        +UploadPropertiesToIndexAsync(int) IndexUploadResult
        +UploadUsersToIndexAsync(int) IndexUploadResult
    }
    class AgentRepository {
        <<Repository>>
    }
    class TeamSubCategoryRepository {
        <<Repository>>
    }
    class AzureSearchIndexService {
        <<Service>>
    }
    class IUserInfoService {
        <<interface>>
        +GetUsersByIdsAsync(int[]) UserInfo[]
        +GetUserByIdAsync(int) UserInfo
        +GetAgentsByConfigurationIdAsync(int, bool, bool) AgentInfo[]
        +GetAgentsByChildSiteAsync(int, int, int, bool) AgentsByChildSiteResult
        +GetAgentByUsernameAsync(string) AgentInfo
        +GetAgentsByIdsAsync(int[]) AgentInfo[]
        +GetAdminUserIdsAsync(int) int[]
        +GetRecentlyModifiedUserIdsAsync(int) int[]
    }
    class PropertyServiceDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    class AuthServiceUserInfoService {
        <<Service>>
    }
    AgentController --> GetAgentsQueryHandler
    AgentController --> GetAgentByUsernameQueryHandler
    AgentController --> GetAgentsChildSiteQueryHandler
    IndexController --> UploadPropertiesIndexCommandHandler
    IndexController --> UploadUsersIndexCommandHandler
    GetAgentsQueryHandler --> IAgentRepository
    GetAgentsQueryHandler --> ITeamSubCategoryRepository
    GetAgentByUsernameQueryHandler --> IAgentRepository
    GetAgentsChildSiteQueryHandler --> IAgentRepository
    UploadPropertiesIndexCommandHandler --> IAzureSearchIndexService
    UploadUsersIndexCommandHandler --> IAzureSearchIndexService
    IAgentRepository <|.. AgentRepository
    ITeamSubCategoryRepository <|.. TeamSubCategoryRepository
    IAzureSearchIndexService <|.. AzureSearchIndexService
    AgentRepository --> IUserInfoService
    AgentRepository --> PropertyServiceDbContext
    TeamSubCategoryRepository --> PropertyServiceDbContext
    AzureSearchIndexService --> IUserInfoService
    IUserInfoService <|.. AuthServiceUserInfoService
    style AgentController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style GetAgentsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetAgentByUsernameQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetAgentsChildSiteQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style IndexController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style UploadPropertiesIndexCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style UploadUsersIndexCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style IAgentRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ITeamSubCategoryRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IAzureSearchIndexService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style AgentRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style TeamSubCategoryRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style AzureSearchIndexService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style IUserInfoService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style PropertyServiceDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
    style AuthServiceUserInfoService fill:#e3f1e4,stroke:#3c8743,color:#12330f
```

## Page access checks

CQRS by name, but both query handlers also write.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class UserAccessController {
        <<Controller>>
    }
    class CheckUserPageAccessQueryHandler {
        <<Query handler that also writes>>
        -IValidator~CheckUserPageAccessQuery~ validator
        +HandleAsync(CheckUserPageAccessQuery) UserPageAccessResponse
    }
    class PropertyPrivacyController {
        <<Controller>>
    }
    class CheckPropertyPrivacyAccessQueryHandler {
        <<Query handler that also writes>>
        -IValidator~CheckPropertyPrivacyAccessQuery~ validator
        +HandleAsync(CheckPropertyPrivacyAccessQuery) PropertyPrivacyAccessResponse
    }
    class IListingPageAccessRepository {
        <<interface>>
        +GetByIndustryRoleAsync(int, int) ListingPageAccess
        +GetByUserIdAsync(int, int) ListingPageAccess
        +GetByUserIdOrEmailAsync(int, string, int) ListingPageAccess
        +CheckAllIndustryRolesHaveDefaultAccessAsync(int) bool
        +CreateOrUpdateAccessRequestAsync(int, int, int) int
        +GetByIdAsync(int) ListingPageAccess
    }
    class IUserNotificationRepository {
        <<interface>>
        +CreateListingPageAccessNotificationAsync(int, int, int, int) void
        +CreatePrivacyPageAccessNotificationAsync(int, int, int, int, int) void
        +GetAdminUserIdsAsync(int) int[]
        +GetPropertyAgentUserIdsAsync(int) int[]
    }
    class IDocumentVaultListingPageAccessRepository {
        <<interface>>
        +GetPropertyPrivacyLevelAsync(int) int
        +CheckAllIndustryRolesHaveDefaultAccessAsync(int) bool
        +GetByIndustryRoleAsync(int, int) DocumentVaultListingPageAccess
        +GetByUserIdAsync(int, int) DocumentVaultListingPageAccess
        +GetByUserIdOrEmailAsync(int, string, int) DocumentVaultListingPageAccess
        +CreateOrUpdateAccessRequestAsync(int, int, int, int) int
    }
    class ListingPageAccessRepository {
        <<Repository>>
    }
    class UserNotificationRepository {
        <<Repository>>
    }
    class DocumentVaultListingPageAccessRepository {
        <<Repository>>
    }
    class PropertyServiceDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    class IUserInfoService {
        <<interface>>
        +GetUsersByIdsAsync(int[]) UserInfo[]
        +GetUserByIdAsync(int) UserInfo
        +GetAgentsByConfigurationIdAsync(int, bool, bool) AgentInfo[]
        +GetAgentsByChildSiteAsync(int, int, int, bool) AgentsByChildSiteResult
        +GetAgentByUsernameAsync(string) AgentInfo
        +GetAgentsByIdsAsync(int[]) AgentInfo[]
        +GetAdminUserIdsAsync(int) int[]
        +GetRecentlyModifiedUserIdsAsync(int) int[]
    }
    class AuthServiceUserInfoService {
        <<Service>>
    }
    UserAccessController --> CheckUserPageAccessQueryHandler
    PropertyPrivacyController --> CheckPropertyPrivacyAccessQueryHandler
    CheckUserPageAccessQueryHandler --> IListingPageAccessRepository
    CheckUserPageAccessQueryHandler --> IUserNotificationRepository
    CheckPropertyPrivacyAccessQueryHandler --> IDocumentVaultListingPageAccessRepository
    CheckPropertyPrivacyAccessQueryHandler --> IUserNotificationRepository
    IListingPageAccessRepository <|.. ListingPageAccessRepository
    IUserNotificationRepository <|.. UserNotificationRepository
    IDocumentVaultListingPageAccessRepository <|.. DocumentVaultListingPageAccessRepository
    ListingPageAccessRepository --> PropertyServiceDbContext
    UserNotificationRepository --> PropertyServiceDbContext
    UserNotificationRepository --> IUserInfoService
    DocumentVaultListingPageAccessRepository --> PropertyServiceDbContext
    IUserInfoService <|.. AuthServiceUserInfoService
    style UserAccessController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style CheckUserPageAccessQueryHandler fill:#f6d5e5,stroke:#b0246a,color:#470b29
    style PropertyPrivacyController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style CheckPropertyPrivacyAccessQueryHandler fill:#f6d5e5,stroke:#b0246a,color:#470b29
    style IListingPageAccessRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IUserNotificationRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IDocumentVaultListingPageAccessRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ListingPageAccessRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style UserNotificationRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style DocumentVaultListingPageAccessRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style PropertyServiceDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
    style IUserInfoService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style AuthServiceUserInfoService fill:#e3f1e4,stroke:#3c8743,color:#12330f
```

## All commands

13 commands and the handler of each.

```mermaid
classDiagram
    direction LR
    class AddFavoriteCommand {
        <<Command>>
        +int PropertyId
        +int UserId
        +int ConfigurationId
    }
    class AddFavoriteCommandHandler {
        <<Command handler>>
        +HandleAsync(AddFavoriteCommand) bool
    }
    class AddPressReleaseHistoryCommand {
        <<Command>>
        +int PropertyId
        +int UserId
    }
    class AddPressReleaseHistoryCommandHandler {
        <<Command handler>>
        +HandleAsync(AddPressReleaseHistoryCommand) AddPressReleaseHistoryResponse
    }
    class ContactPropertyCommand {
        <<Command>>
        +int PropertyId
        +string Subject
        +string Message
        +int UserId
    }
    class ContactPropertyCommandHandler {
        <<Command handler>>
        +HandleAsync(ContactPropertyCommand) bool
    }
    class CreatePropertyCommand {
        <<Command>>
        +string Name
        +string Title
        +string MetaDescription
        +int CreatedBy
        +int ConfigurationId
    }
    class CreatePropertyCommandHandler {
        <<Command handler>>
        +HandleAsync(CreatePropertyCommand) PropertyResponseModel
    }
    class DeletePropertyCommand {
        <<Command>>
        +int PropertyId
    }
    class DeletePropertyCommandHandler {
        <<Command handler>>
        +HandleAsync(DeletePropertyCommand) bool
    }
    class RecordPageViewCommand {
        <<Command>>
        +int PropertyId
        +int UserId
        +string UserIpAddress
        +int DeviceType
        +int ConfigurationId
    }
    class RecordPageViewCommandHandler {
        <<Command handler>>
        +HandleAsync(RecordPageViewCommand) bool
    }
    class RemoveFavoriteCommand {
        <<Command>>
        +int PropertyId
        +int UserId
    }
    class RemoveFavoriteCommandHandler {
        <<Command handler>>
        +HandleAsync(RemoveFavoriteCommand) bool
    }
    class RequestInquireCommand {
        <<Command>>
        +int PropertyId
        +string FirstName
        +string LastName
        +string Email
        +string WorkPhone
        +string Message
    }
    class RequestInquireCommandHandler {
        <<Command handler>>
        +HandleAsync(RequestInquireCommand) bool
    }
    class SharePropertyCommand {
        <<Command>>
        +int PropertyId
        +string ShareEmails
        +string YourEmail
        +string YourName
        +string Subject
        +string Message
        +string PropertyUrl
        +string[] Recipients
    }
    class SharePropertyCommandHandler {
        <<Command handler>>
        +HandleAsync(SharePropertyCommand) bool
    }
    class TourSharingPropertyCommand {
        <<Command>>
        +int PropertyId
        +string Message
        +string YourName
        +string YourEmail
        +int UserId
        +string UserIpAddress
        +int ConfigurationId
    }
    class TourSharingPropertyCommandHandler {
        <<Command handler>>
        +HandleAsync(TourSharingPropertyCommand) TourSharingPropertyResponse
    }
    class UpdatePropertyCommand {
        <<Command>>
        +int PropertyId
        +string Title
        +string MetaDescription
        +string PropertyContent
        +string CDDescription
        +int UpdatedBy
    }
    class UpdatePropertyCommandHandler {
        <<Command handler>>
        +HandleAsync(UpdatePropertyCommand) PropertyResponseModel
    }
    class UploadPropertiesIndexCommand {
        <<Command>>
        +int ConfigurationId
    }
    class UploadPropertiesIndexCommandHandler {
        <<Command handler>>
        +HandleAsync(UploadPropertiesIndexCommand) IndexUploadResult
    }
    class UploadUsersIndexCommand {
        <<Command>>
        +int ConfigurationId
    }
    class UploadUsersIndexCommandHandler {
        <<Command handler>>
        +HandleAsync(UploadUsersIndexCommand) IndexUploadResult
    }
    AddFavoriteCommand ..> AddFavoriteCommandHandler : handled by
    AddPressReleaseHistoryCommand ..> AddPressReleaseHistoryCommandHandler : handled by
    ContactPropertyCommand ..> ContactPropertyCommandHandler : handled by
    CreatePropertyCommand ..> CreatePropertyCommandHandler : handled by
    DeletePropertyCommand ..> DeletePropertyCommandHandler : handled by
    RecordPageViewCommand ..> RecordPageViewCommandHandler : handled by
    RemoveFavoriteCommand ..> RemoveFavoriteCommandHandler : handled by
    RequestInquireCommand ..> RequestInquireCommandHandler : handled by
    SharePropertyCommand ..> SharePropertyCommandHandler : handled by
    TourSharingPropertyCommand ..> TourSharingPropertyCommandHandler : handled by
    UpdatePropertyCommand ..> UpdatePropertyCommandHandler : handled by
    UploadPropertiesIndexCommand ..> UploadPropertiesIndexCommandHandler : handled by
    UploadUsersIndexCommand ..> UploadUsersIndexCommandHandler : handled by
    style AddFavoriteCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style AddFavoriteCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style AddPressReleaseHistoryCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style AddPressReleaseHistoryCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ContactPropertyCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ContactPropertyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CreatePropertyCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CreatePropertyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style DeletePropertyCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style DeletePropertyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RecordPageViewCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RecordPageViewCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RemoveFavoriteCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RemoveFavoriteCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RequestInquireCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RequestInquireCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style SharePropertyCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style SharePropertyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style TourSharingPropertyCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style TourSharingPropertyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style UpdatePropertyCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style UpdatePropertyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style UploadPropertiesIndexCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style UploadPropertiesIndexCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style UploadUsersIndexCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style UploadUsersIndexCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
```

## All queries

13 queries and the handler of each.

```mermaid
classDiagram
    direction LR
    class CheckPropertyPrivacyAccessQuery {
        <<Query>>
        +int UserId
        +string Email
        +int IndustryRoleId
        +int PropertyId
        +int ConfigurationId
        +bool IsRequest
        +string UserIp
    }
    class CheckPropertyPrivacyAccessQueryHandler {
        <<Query handler that also writes>>
        +HandleAsync(CheckPropertyPrivacyAccessQuery) PropertyPrivacyAccessResponse
    }
    class CheckUserPageAccessQuery {
        <<Query>>
        +int UserId
        +string Email
        +int IndustryRoleId
        +int ConfigurationId
        +bool IsRequest
    }
    class CheckUserPageAccessQueryHandler {
        <<Query handler that also writes>>
        +HandleAsync(CheckUserPageAccessQuery) UserPageAccessResponse
    }
    class GetAgentByUsernameQuery {
        <<Query>>
        +string Username
        +int ConfigurationId
    }
    class GetAgentByUsernameQueryHandler {
        <<Query handler>>
        +HandleAsync(GetAgentByUsernameQuery) AgentResponseModel
    }
    class GetAgentsChildSiteQuery {
        <<Query>>
        +int ConfigurationId
        +int UserTypeId
        +int Limit
        +bool RikiSuperAdmin
    }
    class GetAgentsChildSiteQueryHandler {
        <<Query handler>>
        +HandleAsync(GetAgentsChildSiteQuery) AgentChildSiteResponseModel
    }
    class GetAgentsQuery {
        <<Query>>
        +int ConfigurationId
        +bool Order
        +bool OrderAZRetail
    }
    class GetAgentsQueryHandler {
        <<Query handler>>
        +HandleAsync(GetAgentsQuery) AgentListResponseModel
    }
    class GetFavoritePropertiesQuery {
        <<Query>>
        +int UserId
        +int ConfigurationId
        +int PageNumber
        +int PageSize
    }
    class GetFavoritePropertiesQueryHandler {
        <<Query handler>>
        +HandleAsync(GetFavoritePropertiesQuery) PagedResult~PropertyResponseModel~
    }
    class GetFeaturedListingsQuery {
        <<Query>>
        +int UserId
        +int ConfigurationId
    }
    class GetFeaturedListingsQueryHandler {
        <<Query handler>>
        +HandleAsync(GetFeaturedListingsQuery) PropertyResponseModel[]
    }
    class GetPropertyByGuidQuery {
        <<Query>>
        +string Guid
    }
    class GetPropertyByGuidQueryHandler {
        <<Query handler>>
        +HandleAsync(GetPropertyByGuidQuery) PropertyResponseModel
    }
    class GetPropertyHighlightsQuery {
        <<Query>>
        +int PropertyId
        +int PropertyType
    }
    class GetPropertyHighlightsQueryHandler {
        <<Query handler>>
        +HandleAsync(GetPropertyHighlightsQuery) PropertyHighlightResponseModel[]
    }
    class GetPropertyPreviewQuery {
        <<Query>>
        +int PropertyId
        +string HashId
    }
    class GetPropertyPreviewQueryHandler {
        <<Query handler>>
        +HandleAsync(GetPropertyPreviewQuery) PropertyResponseModel
    }
    class GetPropertyQuery {
        <<Query>>
        +int PropertyId
        +string HashId
        +string UrlSlug
    }
    class GetPropertyQueryHandler {
        <<Query handler>>
        +HandleAsync(GetPropertyQuery) PropertyResponseModel
    }
    class GetTotalByFilterQuery {
        <<Query>>
    }
    class GetTotalByFilterQueryHandler {
        <<Query handler>>
        +HandleAsync(GetTotalByFilterQuery) int
    }
    class SearchPropertiesQuery {
        <<Query>>
        +int AgentId
        +int UserId
        +int PageNumber
        +int PageSize
        +string SortColumn
        +string SortOrder
    }
    class SearchPropertiesQueryHandler {
        <<Query handler>>
        +HandleAsync(SearchPropertiesQuery) PagedResult~PropertyResponseModel~
    }
    CheckPropertyPrivacyAccessQuery ..> CheckPropertyPrivacyAccessQueryHandler : handled by
    CheckUserPageAccessQuery ..> CheckUserPageAccessQueryHandler : handled by
    GetAgentByUsernameQuery ..> GetAgentByUsernameQueryHandler : handled by
    GetAgentsChildSiteQuery ..> GetAgentsChildSiteQueryHandler : handled by
    GetAgentsQuery ..> GetAgentsQueryHandler : handled by
    GetFavoritePropertiesQuery ..> GetFavoritePropertiesQueryHandler : handled by
    GetFeaturedListingsQuery ..> GetFeaturedListingsQueryHandler : handled by
    GetPropertyByGuidQuery ..> GetPropertyByGuidQueryHandler : handled by
    GetPropertyHighlightsQuery ..> GetPropertyHighlightsQueryHandler : handled by
    GetPropertyPreviewQuery ..> GetPropertyPreviewQueryHandler : handled by
    GetPropertyQuery ..> GetPropertyQueryHandler : handled by
    GetTotalByFilterQuery ..> GetTotalByFilterQueryHandler : handled by
    SearchPropertiesQuery ..> SearchPropertiesQueryHandler : handled by
    style CheckPropertyPrivacyAccessQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style CheckPropertyPrivacyAccessQueryHandler fill:#f6d5e5,stroke:#b0246a,color:#470b29
    style CheckUserPageAccessQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style CheckUserPageAccessQueryHandler fill:#f6d5e5,stroke:#b0246a,color:#470b29
    style GetAgentByUsernameQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetAgentByUsernameQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetAgentsChildSiteQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetAgentsChildSiteQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetAgentsQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetAgentsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetFavoritePropertiesQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetFavoritePropertiesQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetFeaturedListingsQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetFeaturedListingsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetPropertyByGuidQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetPropertyByGuidQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetPropertyHighlightsQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetPropertyHighlightsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetPropertyPreviewQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetPropertyPreviewQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetPropertyQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetPropertyQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetTotalByFilterQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetTotalByFilterQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style SearchPropertiesQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style SearchPropertiesQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
```

## Domain model:  property

Dotted lines with an ID are links by ID only, not object references.  Violet = domain, grey = value object or enumeration, yellow = domain event, blue = read model.  The three events are dispatched, but no handler listens.  PropertyImage and PropertyTenancy have no table.

```mermaid
classDiagram
    direction LR
    class PropertyPhysicalDetails {
        <<Entity>>
        +PropertyId PropertyId
        +PropertyAddressId PropertyAddressId
        +string Building
        +decimal SqFeet
        +short YearBuilt
        +int YearRenovated
        +decimal LotSize
        +string Stories
        +string FloorPlates
        +string Elevators
        +string ParkingRatio
        +int TotalParking
        +int ParkingStalls
        +string ZoningType
        +int ZoningTypeId
        +int BuildingClassId
        +decimal AvailableSpace
        +int Occupancy
        +decimal LoadFactorPercent
        +decimal OperatingExpensesPerSF
        +string APN
        +int OwnershipInterestTypeId
        +decimal OfficePercentage
        +string ClearHeightMinMax
        +more 59 properties
        +Create(...) PropertyPhysicalDetails$
        +Update(...) void
    }
    class PropertyFinancialDetails {
        <<Entity>>
        +PropertyId PropertyId
        +decimal Price
        +decimal PricePSF
        +decimal AskingPrice
        +decimal AcresPrice
        +bool IsUnpriced
        +bool IsConfidential
        +bool IsSaleConfidentialPSF
        +decimal T12CapRate
        +decimal InPlaceCapRate
        +decimal Year1CapRate
        +decimal MarkToMarketCapRate
        +decimal StabilizedCapRate
        +int InPlaceNOI
        +int Year1NOI
        +int T12NOI
        +int StabilizedNOI
        +string InPlaceRents
        +string MarketRents
        +decimal AvgInPlaceRentsBelowMarket
        +int InvestmentPeriod
        +decimal LeveredIRR
        +decimal UnleveredIRR
        +decimal ReturnOnCost
        +more 13 properties
        +Create(...) PropertyFinancialDetails$
        +Update(...) void
    }
    class PropertyTenancy {
        <<Entity>>
        +PropertyId PropertyId
        +PropertyAddressId PropertyAddressId
        +string Tenancy
        +int NumberOfTenants
        +int Units
        +int TenancyTypeId
        +int CreatedBy
        +int UpdatedBy
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +Create(...) PropertyTenancy$
        +Update(...) void
    }
    class PropertyHighlights {
        <<Entity>>
        +int Id
        +int PropertyId
        +int EntityStatusId
        +string Icon
        +string Field
        +string DisplayLabel
        +short SortingOrder
        +DateTime LastModifiedAt
    }
    class PropertyAddress {
        <<Entity>>
        +PropertyId PropertyId
        +string Address1
        +string Address2
        +string City
        +string State
        +string Country
        +string ZipCode
        +string SubMarket
        +decimal Latitude
        +decimal Longitude
        +bool IsDeleted
        +int DeletedBy
        +DateTime DeletedDate
        +int CreatedBy
        +int UpdatedBy
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +Create(...) PropertyAddress$
        +Update(...) void
        +SoftDelete(int) void
    }
    class PropertyImage {
        <<Entity>>
        +PropertyId PropertyId
        +string ImageURL
        +string Filename
        +string Thumbnail
        +string ImageAltText
        +int ImageOrder
        +int ImageMode
        +bool IsUploaded
        +bool IsDeleted
        +int CreatedBy
        +int UpdatedBy
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +Create(...) PropertyImage$
        +Update(...) void
        +MarkAsDeleted() void
    }
    class Property {
        <<Aggregate root>>
        +string Name
        +string Title
        +string MetaDescription
        +string PropertyContent
        +string CDDescription
        +string FeaturedImage
        +string BannerImage
        +string FeaturedImageAltText
        +string BannerImageAltText
        +string URLSlug
        +string PrivateURL
        +string PrivateURLSlug
        +string HashId
        +int PropertyStatusId
        +DateTime StatusDate
        +int EntityStatusId
        +int SaveStatusId
        +int FeaturedHome
        +int PrivateList
        +int DisplayOrder
        +int FeaturedCloseDeal
        +int FeaturedCloseDealOrder
        +int Occupancy
        +string APN
        +more 23 properties
        +Create(string, int, int) Property$
        +UpdateBasicInfo(...) void
        +SetHashId(string) void
        +SetURLSlug(string) void
        +SetFeaturedImage(string, string) void
        +SetBannerImage(string, string) void
        +UpdateStatus(int) void
        +RecordView(int, string) void
    }
    class PropertyAcquisitionCriteria {
        <<Entity>>
        +int Id
        +PropertyId PropertyId
        +int AcquisitionCriteriaTypeId
        +int AcquisitionCriteriaSubTypeId
        +Create(PropertyId, int, int) PropertyAcquisitionCriteria$
    }
    class PropertyViewedEvent {
        <<Domain event>>
        +int PropertyId
        +int UserId
        +string UserIpAddress
        +DateTime OccurredOn
    }
    class PropertyUpdatedEvent {
        <<Domain event>>
        +int PropertyId
        +string Name
        +int UpdatedBy
        +DateTime OccurredOn
    }
    class PropertyCreatedEvent {
        <<Domain event>>
        +int PropertyId
        +string Name
        +int CreatedBy
        +int ConfigurationId
        +DateTime OccurredOn
    }
    Property "1" <.. "*" PropertyPhysicalDetails : PropertyId
    PropertyAddress "1" <.. "*" PropertyPhysicalDetails : PropertyAddressId
    Property "1" <.. "*" PropertyFinancialDetails : PropertyId
    Property "1" <.. "*" PropertyTenancy : PropertyId
    PropertyAddress "1" <.. "*" PropertyTenancy : PropertyAddressId
    Property "1" <.. "*" PropertyHighlights : PropertyId
    Property "1" <.. "*" PropertyAddress : PropertyId
    Property "1" <.. "*" PropertyImage : PropertyId
    Property ..> PropertyCreatedEvent : raises
    Property ..> PropertyUpdatedEvent : raises
    Property ..> PropertyViewedEvent : raises
    Property "1" <.. "*" PropertyAcquisitionCriteria : PropertyId
    style PropertyPhysicalDetails fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style PropertyFinancialDetails fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style PropertyTenancy fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style PropertyHighlights fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style PropertyAddress fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style PropertyImage fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style Property fill:#e2dcf8,stroke:#5b3fc4,color:#20124d
    style PropertyAcquisitionCriteria fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style PropertyViewedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style PropertyUpdatedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style PropertyCreatedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
```

## Domain model:  activity, access and agents

Dotted lines with an ID are links by ID only, not object references.  Violet = domain, grey = value object or enumeration, yellow = domain event, blue = read model.

```mermaid
classDiagram
    direction TB
    class TeamSubCategory {
        <<Entity>>
        +int Id
        +string Name
        +int ConfigurationId
        +bool IsDeleted
    }
    class DocumentVaultListingPageAccess {
        <<Entity>>
        +int Id
        +int IndustryRoleId
        +int UserId
        +string UserEmail
        +int PropertyId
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
        +CreateAccessRequest(int, int, int) DocumentVaultListingPageAccess$
        +UpdateToRequested(int, int) void
    }
    class UserTeamCategory {
        <<Entity>>
        +int Id
        +int UserId
        +int TeamCategoryId
        +TeamSubCategory TeamSubCategory
    }
    class PropertyAgent {
        <<Entity>>
        +PropertyId PropertyId
        +int AgentId
        +short SortOrder
        +int EntityStatusId
        +bool IsNotificationEnabled
        +bool IsCANotificationEnabled
        +bool IsAdditionalAgent
        +bool HasListingPageAccess
        +int CreatedBy
        +int UpdatedBy
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +Create(...) PropertyAgent$
        +Update(...) void
    }
    class UserLicense {
        <<Entity>>
        +int Id
        +int UserId
        +string State
        +string Text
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
    class PropertyListingSetting {
        <<Entity>>
        +int Id
        +int PropertyId
        +int PrivacyLevelId
        +DateTime LastModifiedAt
    }
    class TourRequest {
        <<Entity>>
        +int Id
        +int PropertyId
        +int UserId
        +string Name
        +string Email
        +string Subject
        +string Message
        +string IpAddress
        +DateTime CreatedDate
        +DateTime LastModifiedAt
        +Create(...) TourRequest$
    }
    class FavoriteProperty {
        <<Entity>>
        +int PropertyId
        +int AdminId
        +bool Favorite
        +int ConfigurationId
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +Create(int, int, int) FavoriteProperty$
        +ToggleFavorite() void
        +SetFavorite(bool) void
    }
    class UserNotification {
        <<Entity>>
        +int Id
        +int UserId
        +bool IsRead
        +int EntityStatusId
        +int TypeId
        +int PropertyId
        +int RelatedUserId
        +int ConfigurationId
        +string AdditionalData
        +DateTime LastModifiedAt
        +int HostedConfigurationId
        +DateTime CreatedDate
        +int InsightId
        +int DDRequestedId
        +int InsightPageId
        +int ListingPageId
        +int NoteMentionedId
        +int OMRequestedId
        +int PrivacyPageRequestedId
        +CreateListingPageAccessNotification(...) UserNotification$
        +CreatePrivacyPageAccessNotification(...) UserNotification$
    }
    class ListingPageAccess {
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
        +CreateAccessRequest(int, int) ListingPageAccess$
        +UpdateToRequested(int, int) void
    }
    class Agent {
        <<Entity>>
        +int Id
        +string GuId
        +string FirstName
        +string LastName
        +string Email
        +string ProfileImage
        +string Title
        +int CompanyId
        +int IndustryRoleId
        +int InvestorTypeId
        +int BrokerTypeId
        +string LinkedIn
        +string CorporateLicense
        +string Bio
        +int UserTypeId
        +int Status
        +int TeamSubCategoryId
        +string Username
        +int ConfigurationId
        +bool IsSuperAuthorizedAccount
        +more 22 properties
    }
    class PropertyPageView {
        <<Entity>>
        +int PropertyId
        +int UserId
        +string UserIpAddress
        +int DeviceType
        +int ConfigurationId
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +Create(...) PropertyPageView$
    }
    UserTeamCategory --> TeamSubCategory : TeamSubCategory
    Agent "1" <.. "*" PropertyAgent : AgentId
    Agent "1" --> "*" UserLicense : Licenses
    Agent --> UserAddressDetails : AddressDetails
    Agent "1" --> "*" UserTeamCategory : TeamCategories
    TeamSubCategory "1" <.. "*" Agent : TeamSubCategoryId
    style TeamSubCategory fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style DocumentVaultListingPageAccess fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style UserTeamCategory fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style PropertyAgent fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style UserLicense fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style UserAddressDetails fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style PropertyListingSetting fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style TourRequest fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style FavoriteProperty fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style UserNotification fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style ListingPageAccess fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style Agent fill:#f2effc,stroke:#7e6bcb,color:#20124d
    style PropertyPageView fill:#f2effc,stroke:#7e6bcb,color:#20124d
```
