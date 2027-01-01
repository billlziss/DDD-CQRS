# Class diagrams:  StaticDataService

Made from the C# code on main.

## API to database

Not CQRS:  one application service, and it only reads.

```mermaid
classDiagram
    direction LR
    class CommonController {
        <<Controller>>
    }
    class IStaticDataService {
        <<interface>>
        +GetStaticDataAsync() StaticDataResponseModel
        +GetRegionCriteriaAsync(int[]) RegionCriteriaResponseModel
    }
    class StaticDataApplicationService {
        <<Service>>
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
        +GetCompaniesAsync() Company[]
        +GetListingStatusesAsync() ListingStatus[]
        +GetBuildingClassesAsync() BuildingClass[]
        +GetLeaseListingTypesAsync() LeaseListingType[]
        +GetRateTimePeriodsAsync() RateTimePeriod[]
        +GetPropertyConditionsAsync() PropertyCondition[]
        +GetLeaseCategoriesAsync() LeaseCategory[]
    }
    class IMemoryCache {
        <<cache>>
    }
    class StaticDataRepository {
        <<Repository>>
    }
    class StaticDataDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    CommonController --> IStaticDataService
    IStaticDataService <|.. StaticDataApplicationService
    StaticDataApplicationService --> IStaticDataRepository
    StaticDataApplicationService --> IMemoryCache
    IStaticDataRepository <|.. StaticDataRepository
    StaticDataRepository --> StaticDataDbContext
    style CommonController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style IStaticDataService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style StaticDataApplicationService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style IStaticDataRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IMemoryCache fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style StaticDataRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style StaticDataDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
```

## Domain model

Dotted lines with an ID are links by ID only, not object references.  Violet = domain, grey = value object or enumeration, yellow = domain event, blue = read model.  The same classes as in ContentService, for the same tables.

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
