# Databases

One SQL Server, six databases.  Every table has one owner, and only the owner writes to it.

| Database | Tables | Owner (read and write) | Read only |
|---|---|---|---|
| Identity | 17 | `auth_service` | `user_directory_service`, `configuration_service` |
| Content | 30 | `content_service` | `static_data_service` |
| Property | 19 | `property_service` | |
| Document | 7 | `document_service` | |
| ApiKey | 5 | `api_key_service` | |
| Enrichment | 1 | `company_enrichment_service` | |

There is one exception:  `configuration_service` may also update `ActiveDate` and `UpdatedDate` in `Configurations`, to record when a site was last active.

The names in the last two columns are SQL logins.  Each login can open its own database only.

## Create everything

```powershell
cd database
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass

# Local SQL Server with Windows sign-in
.\setup.ps1 -SampleData

# SQL Server in Docker, or any server with a SQL login (asks for the password)
.\setup.ps1 -Server "localhost,1433" -User sa -SampleData
```

`-SampleData` is optional and adds a few made-up rows.  The script is safe to run again.

It prints one connection string per service, once.  Give each service its own as `ConnectionStrings:DefaultConnection`, through an environment variable, user secrets or Key Vault.  Never commit them.  `-ResetPasswords` creates new ones.

To use SSMS instead, open `01-create-databases.sql` and press F5.  That creates the databases and tables without the logins.

## Files

| File | Purpose |
|---|---|
| `setup.ps1` | Runs the scripts below in order |
| `01-create-databases.sql` | Generated from the EF Core migrations.  Don't edit it by hand |
| `02-service-logins.sql` | One login per service, with its permissions |
| `03-sample-data.sql` | Optional made-up data |

## Where the tables come from

Each owning service has these two migrations in its `Migrations` folder:

- `InitialCreate` is exactly what EF Core reads from the C# entity configurations, including 16 foreign keys.
- `AddInferredForeignKeys` is written by hand.  It adds what the code implies but the EF model doesn't state.

What the second one adds:

- 30 foreign keys between tables in the same database, such as `PropertyAddress.PropertyId` to `Property`.  None of them cascade.
- `UserWatermark` and the trigger `trg_Users_To_UserWatermark`, which UserDirectoryService reads and AuthService names.  `UserWatermark` also has a cascading foreign key to `Users`.
- `PropertyPressRelease` and `PressreleaseHistory`, which PropertyService uses through raw SQL.  Their column sizes are a guess, and each has a foreign key to `Property`.

PropertyService also has `AddPropertySearchTables`, for the search filters:

- `PropertyPhysicalDetails` comes from the C# class.  Its text and decimal sizes are a guess.
- `PropertyAcquisitionCriteria` is new.  It records each property's types, because nothing in the code did.

IDs that point to another database, such as `PropertyAgents.AgentId`, have no foreign key, because SQL Server can't enforce one across databases.

## Mentioned in the code but not created

- The stored procedure `dbo.AIsearchProperty`.  PropertyService calls it to fill Azure Search, but the code doesn't show what it returns.
- The tables `PropertyImage` and `PropertyTenancy`.  C# classes describe them, but nothing maps the classes to tables or uses them.
- The `*_Trigger` names in ContentService.  They only tell EF Core how to save rows, and nothing shows what the triggers do.

## Change a table later

1. Change the C# entity configuration in the service that owns the table.
2. Add a migration from the service's folder, for example:

   ```powershell
   $env:KeyVault__Enabled = "false"
   $env:ConnectionStrings__DefaultConnection = "Server=.;Database=unused"
   $env:Microservices__AuthService__BaseUrl = "http://localhost:5058"
   dotnet ef migrations add YourChange --project PropertyService.Infrastructure --startup-project PropertyService.API
   ```

   AuthService also needs `$env:Jwt__Key` set to any long value.  CompanyEnrichment first needs the `Microsoft.EntityFrameworkCore.Design` package in its API project.
3. Apply it with `dotnet ef database update --connection "..."` and the same `--project` options.  Use an administrator login, because the service logins can't change tables.
4. Refresh that database's section in `01-create-databases.sql` with `dotnet ef migrations script --idempotent`.
