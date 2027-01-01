# Class diagrams:  CompanyEnrichment

Made from the C# code on main.

## API to database

The fullest CQRS:  the search query has its own read repository, which returns CompanySummary instead of the Company aggregate.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class CompaniesController {
        <<Controller>>
    }
    class GetCompanyByIdQueryHandler {
        <<Query handler>>
        +HandleAsync(GetCompanyByIdQuery) CompanyModel
    }
    class GetCompanyByDomainQueryHandler {
        <<Query handler>>
        +HandleAsync(GetCompanyByDomainQuery) CompanyModel
    }
    class SearchCompaniesQueryHandler {
        <<Query handler>>
        -IValidator~SearchCompaniesQuery~ validator
        +HandleAsync(SearchCompaniesQuery) PagedResult~CompanySummary~
    }
    class CreateCompanyCommandHandler {
        <<Command handler>>
        -IValidator~CreateCompanyCommand~ validator
        +HandleAsync(CreateCompanyCommand) CompanyModel
    }
    class EnrichCompanyCommandHandler {
        <<Command handler>>
        +HandleAsync(EnrichCompanyCommand) EnrichmentResultModel
    }
    class RefreshEnrichmentCommandHandler {
        <<Command handler>>
        +HandleAsync(RefreshEnrichmentCommand) EnrichmentResultModel
    }
    class BulkEnrichCommandHandler {
        <<Command handler>>
        -IValidator~BulkEnrichCommand~ validator
        +HandleAsync(BulkEnrichCommand) BulkEnrichResultModel
    }
    class ICompanyRepository {
        <<interface>>
        +GetByIdAsync(CompanyId) Company
        +GetByDomainAsync(CompanyDomain) Company
        +GetByIdsAsync(CompanyId[]) Company[]
        +ExistsAsync(CompanyDomain) bool
        +AddAsync(Company) void
        +Update(Company) void
        +SaveChangesAsync() int
    }
    class ICompanyReadRepository {
        <<interface>>
        +SearchAsync(string, string, EnrichmentStatus, int, int, int) PagedResult~CompanySummary~
        +GetStaleCompaniesAsync(int, int) CompanySummary[]
    }
    class IEnrichmentOrchestrator {
        <<interface>>
        +EnrichAsync(Company) bool
    }
    class CompanyRepository {
        <<Repository>>
    }
    class CompanyReadRepository {
        <<Repository>>
    }
    class EnrichmentOrchestrator {
        <<Service>>
    }
    class CompanyEnrichmentDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    class IEnrichmentProvider {
        <<interface>>
        +EnrichAsync(string, string) EnrichmentData
        +IsAvailableAsync() bool
    }
    class IDomainEventDispatcher {
        <<interface>>
        +DispatchAsync(IDomainEvent[]) void
    }
    CompaniesController --> GetCompanyByIdQueryHandler
    CompaniesController --> GetCompanyByDomainQueryHandler
    CompaniesController --> SearchCompaniesQueryHandler
    CompaniesController --> CreateCompanyCommandHandler
    CompaniesController --> EnrichCompanyCommandHandler
    CompaniesController --> RefreshEnrichmentCommandHandler
    CompaniesController --> BulkEnrichCommandHandler
    GetCompanyByIdQueryHandler --> ICompanyRepository
    GetCompanyByDomainQueryHandler --> ICompanyRepository
    SearchCompaniesQueryHandler --> ICompanyReadRepository
    CreateCompanyCommandHandler --> ICompanyRepository
    CreateCompanyCommandHandler --> IEnrichmentOrchestrator
    EnrichCompanyCommandHandler --> ICompanyRepository
    EnrichCompanyCommandHandler --> IEnrichmentOrchestrator
    RefreshEnrichmentCommandHandler --> ICompanyRepository
    RefreshEnrichmentCommandHandler --> IEnrichmentOrchestrator
    BulkEnrichCommandHandler --> ICompanyRepository
    BulkEnrichCommandHandler --> IEnrichmentOrchestrator
    ICompanyRepository <|.. CompanyRepository
    ICompanyReadRepository <|.. CompanyReadRepository
    IEnrichmentOrchestrator <|.. EnrichmentOrchestrator
    CompanyRepository --> CompanyEnrichmentDbContext
    CompanyReadRepository --> CompanyEnrichmentDbContext
    EnrichmentOrchestrator --> IEnrichmentProvider
    CompanyEnrichmentDbContext --> IDomainEventDispatcher
    style CompaniesController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style GetCompanyByIdQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetCompanyByDomainQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style SearchCompaniesQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style CreateCompanyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style EnrichCompanyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RefreshEnrichmentCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style BulkEnrichCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ICompanyRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ICompanyReadRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IEnrichmentOrchestrator fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style CompanyRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style CompanyReadRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style EnrichmentOrchestrator fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style CompanyEnrichmentDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
    style IEnrichmentProvider fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IDomainEventDispatcher fill:#ffffff,stroke:#8a8a99,color:#1f1f28
```

## All commands

4 commands and the handler of each.

```mermaid
classDiagram
    direction LR
    class BulkEnrichCommand {
        <<Command>>
        +Guid[] CompanyIds
    }
    class BulkEnrichCommandHandler {
        <<Command handler>>
        +HandleAsync(BulkEnrichCommand) BulkEnrichResultModel
    }
    class CreateCompanyCommand {
        <<Command>>
        +string Name
        +string Domain
        +bool EnrichImmediately
    }
    class CreateCompanyCommandHandler {
        <<Command handler>>
        +HandleAsync(CreateCompanyCommand) CompanyModel
    }
    class EnrichCompanyCommand {
        <<Command>>
        +Guid CompanyId
    }
    class EnrichCompanyCommandHandler {
        <<Command handler>>
        +HandleAsync(EnrichCompanyCommand) EnrichmentResultModel
    }
    class RefreshEnrichmentCommand {
        <<Command>>
        +Guid CompanyId
    }
    class RefreshEnrichmentCommandHandler {
        <<Command handler>>
        +HandleAsync(RefreshEnrichmentCommand) EnrichmentResultModel
    }
    BulkEnrichCommand ..> BulkEnrichCommandHandler : handled by
    CreateCompanyCommand ..> CreateCompanyCommandHandler : handled by
    EnrichCompanyCommand ..> EnrichCompanyCommandHandler : handled by
    RefreshEnrichmentCommand ..> RefreshEnrichmentCommandHandler : handled by
    style BulkEnrichCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style BulkEnrichCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CreateCompanyCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CreateCompanyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style EnrichCompanyCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style EnrichCompanyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RefreshEnrichmentCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RefreshEnrichmentCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
```

## All queries

3 queries and the handler of each.

```mermaid
classDiagram
    direction LR
    class GetCompanyByDomainQuery {
        <<Query>>
        +string Domain
    }
    class GetCompanyByDomainQueryHandler {
        <<Query handler>>
        +HandleAsync(GetCompanyByDomainQuery) CompanyModel
    }
    class GetCompanyByIdQuery {
        <<Query>>
        +Guid CompanyId
    }
    class GetCompanyByIdQueryHandler {
        <<Query handler>>
        +HandleAsync(GetCompanyByIdQuery) CompanyModel
    }
    class SearchCompaniesQuery {
        <<Query>>
        +string SearchTerm
        +string Industry
        +EnrichmentStatus Status
        +int MinEnrichmentScore
        +int Page
        +int PageSize
    }
    class SearchCompaniesQueryHandler {
        <<Query handler>>
        +HandleAsync(SearchCompaniesQuery) PagedResult~CompanySummary~
    }
    GetCompanyByDomainQuery ..> GetCompanyByDomainQueryHandler : handled by
    GetCompanyByIdQuery ..> GetCompanyByIdQueryHandler : handled by
    SearchCompaniesQuery ..> SearchCompaniesQueryHandler : handled by
    style GetCompanyByDomainQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetCompanyByDomainQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetCompanyByIdQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetCompanyByIdQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style SearchCompaniesQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style SearchCompaniesQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
```

## Domain model

Dotted lines with an ID are links by ID only, not object references.  Violet = domain, grey = value object or enumeration, yellow = domain event, blue = read model.  The events are raised, but no dispatcher is registered, so nothing reacts yet.

```mermaid
classDiagram
    direction TB
    class CompanyId {
        <<Value object>>
        +Guid Value
        +Create() CompanyId$
        +From(Guid) CompanyId$
    }
    class Money {
        <<Value object>>
        +decimal Amount
        +string Currency
        +FromUsd(decimal) Money$
        +From(decimal, string) Money$
    }
    class Address {
        <<Value object>>
        +string Street
        +string City
        +string State
        +string PostalCode
        +string Country
        +Address Empty
        +bool IsEmpty
        +ToSingleLine() string
    }
    class EnrichmentScore {
        <<Value object>>
        +int Value
        +From(int) EnrichmentScore$
        +Calculate(Company) EnrichmentScore$
    }
    class SocialProfiles {
        <<Value object>>
        +string LinkedIn
        +string Twitter
        +string Facebook
        +string Crunchbase
        +SocialProfiles Empty
    }
    class CompanyDomain {
        <<Value object>>
        +string Value
        +From(string) CompanyDomain$
    }
    class EnrichmentStatus {
        <<enumeration>>
    }
    class CompanyEnrichedEvent {
        <<Domain event>>
        +DateTime OccurredAt
    }
    class EnrichmentRefreshRequestedEvent {
        <<Domain event>>
        +DateTime OccurredAt
    }
    class EnrichmentFailedEvent {
        <<Domain event>>
        +DateTime OccurredAt
    }
    class CompanyCreatedEvent {
        <<Domain event>>
        +DateTime OccurredAt
    }
    class Company {
        <<Aggregate root>>
        +Address Address
        +Money AnnualRevenue
        +DateTime CreatedAt
        +CompanyDomain Domain
        +string Description
        +int EmployeeCount
        +string EmployeeRange
        +DateTime EnrichedAt
        +string EnrichmentSource
        +EnrichmentScore EnrichmentScore
        +int FoundedYear
        +CompanyId Id
        +string Industry
        +DateTime LastRefreshedAt
        +string LegalName
        +string LogoUrl
        +string Name
        +string Phone
        +string Sector
        +SocialProfiles SocialProfiles
        +EnrichmentStatus Status
        +Create(string, CompanyDomain) Company$
        +ApplyEnrichment(EnrichmentData) void
        +MarkEnrichmentFailed(string) void
        +RequestRefresh() void
        +NeedsRefresh(int) bool
    }
    class EnrichmentData {
        <<Value object>>
        +string LegalName
        +string Description
        +string Industry
        +string Sector
        +int EmployeeCount
        +string EmployeeRange
        +Money AnnualRevenue
        +int FoundedYear
        +Address Address
        +SocialProfiles SocialProfiles
        +string LogoUrl
        +string Phone
        +string Source
    }
    class CompanySummary {
        <<Value object>>
    }
    class PagedResult {
        <<Value object>>
        +int TotalPages
        +bool HasNextPage
        +bool HasPreviousPage
    }
    Company --> Address : Address
    Company --> Money : AnnualRevenue
    Company --> CompanyDomain : Domain
    Company --> EnrichmentScore : EnrichmentScore
    Company --> CompanyId : Id
    Company --> SocialProfiles : SocialProfiles
    Company --> EnrichmentStatus : Status
    Company ..> CompanyCreatedEvent : raises
    Company ..> CompanyEnrichedEvent : raises
    Company ..> EnrichmentFailedEvent : raises
    Company ..> EnrichmentRefreshRequestedEvent : raises
    EnrichmentData --> Money : AnnualRevenue
    EnrichmentData --> Address : Address
    EnrichmentData --> SocialProfiles : SocialProfiles
    style CompanyId fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style Money fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style Address fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style EnrichmentScore fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style SocialProfiles fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style CompanyDomain fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style EnrichmentStatus fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style CompanyEnrichedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style EnrichmentRefreshRequestedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style EnrichmentFailedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style CompanyCreatedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style Company fill:#e2dcf8,stroke:#5b3fc4,color:#20124d
    style EnrichmentData fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style CompanySummary fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style PagedResult fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
```
