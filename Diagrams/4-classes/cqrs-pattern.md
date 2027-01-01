# Class diagrams:  CQRS pattern

Made from the C# code on main.

## How CQRS is built here

The controller takes each handler as a concrete class.  No MediatR.  In most services both sides share one repository and one database.  Only CompanyEnrichment has a separate read repository.  Not every handler has a validator.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction TB
    class ApiController {
        <<Controller>>
        -commandHandler
        -queryHandler
    }
    class SomeCommand {
        <<Command>>
        +the change asked for
    }
    class SomeCommandHandler {
        <<Command handler>>
        +HandleAsync(SomeCommand) Result
    }
    class SomeQuery {
        <<Query>>
        +the filter
    }
    class SomeQueryHandler {
        <<Query handler>>
        +HandleAsync(SomeQuery) Result
    }
    class IValidator {
        <<interface>>
        +ValidateAndThrowAsync(request)
    }
    class AggregateRoot {
        <<Domain>>
        +Create()
        +change methods
        +DomainEvents
    }
    class ISomeRepository {
        <<interface>>
    }
    class SomeRepository {
        <<Repository>>
    }
    class ServiceDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    ApiController ..> SomeCommand : creates
    ApiController ..> SomeQuery : creates
    ApiController --> SomeCommandHandler : write side
    ApiController --> SomeQueryHandler : read side
    SomeCommandHandler ..> SomeCommand
    SomeQueryHandler ..> SomeQuery
    SomeCommandHandler --> IValidator : first line
    SomeQueryHandler --> IValidator : first line
    SomeCommandHandler --> AggregateRoot : changes
    SomeCommandHandler --> ISomeRepository
    SomeQueryHandler --> ISomeRepository
    ISomeRepository <|.. SomeRepository
    SomeRepository --> ServiceDbContext
    style ApiController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style SomeCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style SomeCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style SomeQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style SomeQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style IValidator fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style AggregateRoot fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ISomeRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style SomeRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ServiceDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
```
