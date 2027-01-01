# Sequence diagrams:  CompanyEnrichment

Green = INSERT, amber = UPDATE, red = DELETE, blue = a read that uses more than one table.  Simple single-table reads are left out.

## Create a company

Database work:  INSERT, UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as CompaniesController
    end
    box rgb(253, 240, 228) Application
        participant H as CreateCompanyCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as Company
    end
    box rgb(232, 244, 233) Infrastructure
        participant G as EnrichmentOrchestrator
        participant R as CompanyRepository
        participant X as CompanyEnrichmentDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Enrichment database
    end
    User->>C:  POST /api/companies
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>R:  ExistsAsync
    R->>X:  LINQ query
    X->>DB:  SELECT Companies (does the domain exist?)
    H->>D:  Company.Create(...)
    Note over D:  raises CompanyCreatedEvent, which is never dispatched
    rect rgb(214, 240, 214)
        H->>R:  AddAsync, SaveChangesAsync
        R->>X:  Add, SaveChangesAsync
        X->>DB:  INSERT Companies
    end
    opt enrich immediately
        H->>G:  EnrichAsync(company)
        alt a provider has data
            G->>D:  ApplyEnrichment(data)
        else no provider (always, for now)
            G->>D:  MarkEnrichmentFailed(reason)
        end
        rect rgb(255, 236, 196)
            H->>R:  SaveChangesAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE Companies
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Enrich a company

No data provider is registered yet, so every run ends as failed.

Database work:  UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as CompaniesController
    end
    box rgb(253, 240, 228) Application
        participant H as EnrichCompanyCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as Company
    end
    box rgb(232, 244, 233) Infrastructure
        participant G as EnrichmentOrchestrator
        participant R as CompanyRepository
        participant X as CompanyEnrichmentDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Enrichment database
    end
    User->>C:  POST /api/companies/{id}/enrich
    C->>H:  HandleAsync(command)
    H->>R:  GetByIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT Companies
    H->>G:  EnrichAsync(company)
    alt a provider has data
        G->>D:  ApplyEnrichment(data)
    else no provider (always, for now)
        G->>D:  MarkEnrichmentFailed(reason)
    end
    rect rgb(255, 236, 196)
        H->>R:  SaveChangesAsync
        R->>X:  SaveChangesAsync
        X->>DB:  UPDATE Companies
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Refresh a company

Database work:  UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as CompaniesController
    end
    box rgb(253, 240, 228) Application
        participant H as RefreshEnrichmentCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as Company
    end
    box rgb(232, 244, 233) Infrastructure
        participant G as EnrichmentOrchestrator
        participant R as CompanyRepository
        participant X as CompanyEnrichmentDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Enrichment database
    end
    User->>C:  POST /api/companies/{id}/refresh
    C->>H:  HandleAsync(command)
    H->>R:  GetByIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT Companies
    Note over H:  answers 409 when the company was never enriched
    H->>D:  RequestRefresh()
    H->>G:  EnrichAsync(company)
    alt a provider has data
        G->>D:  ApplyEnrichment(data)
    else no provider (always, for now)
        G->>D:  MarkEnrichmentFailed(reason)
    end
    rect rgb(255, 236, 196)
        H->>R:  SaveChangesAsync
        R->>X:  SaveChangesAsync
        X->>DB:  UPDATE Companies
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Enrich many companies

One transaction per company.

Database work:  UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as CompaniesController
    end
    box rgb(253, 240, 228) Application
        participant H as BulkEnrichCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as Company
    end
    box rgb(232, 244, 233) Infrastructure
        participant G as EnrichmentOrchestrator
        participant R as CompanyRepository
        participant X as CompanyEnrichmentDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Enrichment database
    end
    User->>C:  POST /api/companies/bulk-enrich
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>R:  GetByIdsAsync
    R->>X:  LINQ query
    X->>DB:  SELECT Companies
    loop each company
        H->>G:  EnrichAsync(company)
        alt a provider has data
            G->>D:  ApplyEnrichment(data)
        else no provider (always, for now)
            G->>D:  MarkEnrichmentFailed(reason)
        end
        rect rgb(255, 236, 196)
            H->>R:  SaveChangesAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE Companies
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```
