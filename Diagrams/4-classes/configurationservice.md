# Class diagrams:  ConfigurationService

Made from the C# code on main.

## API to database

Partly CQRS:  writes go through IConfigurationCommandService and reads through ITenantResolutionService, but there are no command, query or handler classes.

```mermaid
classDiagram
    direction LR
    class ConfigurationsController {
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
    class IConfigurationCommandService {
        <<interface>>
        +ActivateAsync(string, string) ConfigurationInfo
        +AddPageAsync(string, string) bool
    }
    class TenantResolutionService {
        <<Service>>
    }
    class ConfigurationCommandService {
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
        +IsUsableAsync(string, string) bool
        +IsUsableAsync(ConfigurationId) bool
        +ActivationKeyExistsAsync(string) bool
        +SiteUrlExistsAsync(string) bool
        +InsertAsync(Configuration) Configuration
        +SaveActiveDateAsync(Configuration) void
        +UpdateAsync(Configuration) void
        +DeactivateAsync(ConfigurationId) void
    }
    class IMemoryCache {
        <<cache>>
    }
    class ConfigurationRepository {
        <<Repository>>
    }
    class ConfigurationDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    ConfigurationsController --> ITenantResolutionService
    ConfigurationsController --> IConfigurationCommandService
    ITenantResolutionService <|.. TenantResolutionService
    IConfigurationCommandService <|.. ConfigurationCommandService
    TenantResolutionService --> IConfigurationRepository
    TenantResolutionService --> IMemoryCache
    ConfigurationCommandService --> IConfigurationRepository
    ConfigurationCommandService --> IMemoryCache
    IConfigurationRepository <|.. ConfigurationRepository
    ConfigurationRepository --> ConfigurationDbContext
    style ConfigurationsController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style ITenantResolutionService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IConfigurationCommandService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style TenantResolutionService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ConfigurationCommandService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style IConfigurationRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IMemoryCache fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ConfigurationRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ConfigurationDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
```

## Domain model

Dotted lines with an ID are links by ID only, not object references.  Violet = domain, grey = value object or enumeration, yellow = domain event, blue = read model.

```mermaid
classDiagram
    direction TB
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
    class ConfigurationId {
        <<Value object>>
        +From(int) ConfigurationId$
        +FromNullable(int) ConfigurationId$
        +Create() ConfigurationId$
    }
    Configuration --> ConfigurationStatus : Status
    style Configuration fill:#e2dcf8,stroke:#5b3fc4,color:#20124d
    style ConfigurationStatus fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style ConfigurationId fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
```
