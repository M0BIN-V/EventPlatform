---
name: backend-feature-implementation
description: Conventions and step-by-step workflow for writing backend code in this repo (.NET 11 modular monolith, Minimal API, EF Core + PostgreSQL, FluentValidation, Wolverine). Use when creating or editing endpoints, handlers, validators, repositories, entity configurations, migrations, Options/config, DI installers, auth, or messaging in Backend/ and AppHost/. Do not use for writing or editing tests; tests have their own skill.
---

# Backend API Skill

Follow what the codebase already does. If a rule here conflicts with what you see in the nearest sibling feature, mirror the sibling and mention the difference.
Do not write or modify tests with this skill. Use the testing skill for that.

## Stack

- .NET 11 (`net11.0`), ASP.NET Core **Minimal API** (no Controllers), EF Core + Npgsql (PostgreSQL), FluentValidation, Wolverine (messaging), Polly (resilience), Aspire (AppHost, ServiceDefaults), Scrutor (handler scanning).
- Package versions are centralized in `Directory.Packages.props`. Add packages there, never with an inline `Version` in a `.csproj`.
- There is no Redis/cache, no MediatR, no mapping library (AutoMapper/Mapster), no global exception middleware, no API versioning. Do not introduce any of these unless explicitly asked.

## Project layout

- `Backend/WebApi`: composition root only (`Program.cs`, `ServiceInstallers/`). No business logic.
- `Backend/Modules/<Module>/Src/<Module>.{Domain,Application,Infrastructure,Presentation}` (+ `.Contracts` when other modules need its public types).
- `Backend/Modules/Shared/BuildingBlocks`: shared `IHandler`, `Error`, `EntityBase`, `IUnitOfWork`, EF helpers, validation-to-HTTP extensions, `IMessagePublisher`.
- `ServiceDefaults`: telemetry and health checks. `AppHost`: local infra (PostgreSQL, PgAdmin, MailPit, SeaweedFS) and migration runners.
- Dependencies point inward: Presentation → Application, Infrastructure → Application/Domain. Cross-module calls go through the other module's `Contracts` project only.

## Request flow

Endpoint (Presentation) → `IHandler<TRequest, TResponse>` (Application) → validator → repository interface (Application) → EF implementation (Infrastructure) → `IUnitOfWork.SaveChangesAsync`.

## Rules

### Handlers (Application)
- One feature = one folder `Application/Features/<UseCase>/` containing `<UseCase>Request.cs`, `<UseCase>Response.cs`, `<UseCase>Handler.cs`, and the validator.
- Handlers implement `IHandler<TRequest, TResponse>` and are picked up automatically by the Scrutor scan as Scoped. Do not register them manually.
- Expected failures are returned, not thrown. Model the response as a `union` of the success type, domain error records (deriving from `Error(Id, Message)`), and `List<ValidationFailure>`.
- Get the current user via `ICurrentUser` inside the handler, not via `ClaimsPrincipal` passed from the endpoint.
- Use `TimeProvider` for time. Never `DateTime.UtcNow`.

### Validation
- Write a FluentValidation `AbstractValidator<TRequest>` next to the handler. It is discovered through `AddValidatorsFromAssembly` in the module's Application installer.
- The handler calls `ValidateAsync(request, ct)` itself and returns the failures. Endpoints convert them with `ValidationFailureExtensions` into `ValidationProblem`.

### Persistence
- Repository interfaces live in `Application/Common/Contracts/Persistence`. Implementations live in `Infrastructure/Persistence/Repositories` and are registered in the Infrastructure installer.
- Save only through the module's Unit of Work. Do not call `DbContext.SaveChanges` from handlers.
- Entities derive from `EntityBase` (Guid v7 ids). Identity uses `IdentityUser` with string ids.
- Configure entities with `IEntityTypeConfiguration<T>` in `Infrastructure/Persistence/EntityConfigurations`, loaded by `ApplyConfigurationsFromAssembly`. Use Fluent API, not attributes. Name new classes `<Entity>Config`.
- Each module has its own DbContext and schema (`identity`, `organization`, `files`) with `UseCamelCaseNamingConvention()`. Do not mix schemas across modules.

### Endpoints (Presentation)
- Define endpoints in a static `<Module>EndpointExtensions` class with `MapGroup`. The base path is `/api`, then the module group (`/identity`, `/organizations`). Routes are lower-case, e.g. `POST /api/identity/register`, `PUT /api/organizations/{slug}`.
- Return typed `Results<...>` and map every handler outcome explicitly with a `switch`: `201 Created`, `409` for conflicts, `404` for not found, `ValidationProblem` for validation. Keep status codes consistent with sibling endpoints.
- Add OpenAPI metadata (name, tag, summary) like the sibling endpoints.
- Map between Presentation DTOs and Application requests manually. Do not add a mapper library.
- Protected endpoints call `.RequireAuthorization()`. Follow how the group and route already do it.
- Accept a `CancellationToken` in every endpoint and pass it through to the handler and all async calls.

### Auth
- JWT Bearer (HMAC-SHA256) with ASP.NET Identity. Roles: `Admin`, `User`, `Organizer`. Roles are in the token, but no role policies exist yet. Add policies only when asked, and define them centrally.
- Never write secrets, keys, or passwords into code or committed config. Read them from configuration, user-secrets, or AppHost parameters.

### Configuration and DI
- Settings use the Options pattern: an Options class, `Configure<TOptions>(configuration.GetSection(...))` in the module installer. Keep the config key names identical to the property names and make sure the value is actually consumed.
- Register services in the module's Application/Infrastructure installer only. Register each service in exactly one place. Lifetimes: handlers, repositories and UoW are Scoped; stateless services Singleton; the email service is Transient.

### Messaging (Wolverine)
- Cross-module side effects go through `IMessagePublisher` (events), handled by Wolverine handlers in the receiving module. Do not use Wolverine for ordinary HTTP request handling.
- Wolverine uses durable local queues and EF transactions (`AutoApplyTransactions`). Do not start manual transactions.

### Async and resilience
- All I/O is async. Pass `CancellationToken` through every layer.
- Use Polly pipelines for calls to external services (see the email resilience pipeline).

### Style
- `Nullable` and `ImplicitUsings` are on. Use file-scoped namespaces matching the project name, PascalCase, primary constructors, and `record` for DTOs, requests and responses.
- Code, identifiers and comments are in English.
- Keep names consistent: `*Handler`, `*Request`, `*Response`, `*Repository`, `*Config`, `*EndpointExtensions`.

## Checklist: new feature or endpoint

1. Pick the module. If a new entity is needed, add it in `Domain/Entities`.
2. Create `Application/Features/<UseCase>/` with request, response (`union`), validator and handler.
3. Add or extend the repository interface in Application, the implementation in Infrastructure, and register it.
4. Add or update the `IEntityTypeConfiguration<T>` and the DbContext `DbSet` if there is a new entity.
5. Add the endpoint to the module's `EndpointExtensions`: bind input, call the handler, map every outcome to an HTTP result, add `RequireAuthorization()` if needed, add OpenAPI metadata, forward the `CancellationToken`.
6. If the schema changed, add a migration and update the snapshot for that module's DbContext, and make sure `AppHost/AppHost.cs` runs that module's migrations.
7. If new settings are needed, add an Options class, bind it in the installer, and add the keys to `appsettings*.json` (no secrets).
8. Build in Release and fix warnings before finishing.

## Known inconsistencies: do not copy these

- `EntityConfigurations` classes are named both `Config` and `Configuration`. Use `Config`.
- Most existing endpoints do not forward `CancellationToken`. New code must forward it.
- `IEmailService` is registered twice (module installer and `EmailServiceInstaller`). Register once.
- Email options `RetryCount` / `BackoffBaseSeconds` are not used by the Polly pipeline (values are hard-coded there). Do not add config keys that nothing reads.
- `ClaimsPrincipal` is injected into some endpoints but unused. Do not inject unused parameters.
- Files module migrations are not run by AppHost like Identity and Organizations. Register new migrations explicitly.
- Hard-coded values with TODOs (e.g. upload expiry in `CreateUploadHandler`) belong in Options.

## Reference files (look at these first)

- `Backend/WebApi/Program.cs`: middleware order and route mapping
- `Backend/WebApi/ServiceInstallers/{ModulesInstaller,AuthInstaller,WolverineInstaller}.cs`
- `Backend/Modules/Shared/BuildingBlocks/Application/IHandler.cs` and `Application/Extensions/DependencyInjection.cs`
- `Backend/Modules/Shared/BuildingBlocks/Presentation/Extensions/ValidationFailureExtensions.cs`
- `Backend/Modules/Shared/BuildingBlocks/Infrastructure/Extensions/EfCoreExtensions.cs`
- `Backend/Modules/Organizations/Src/Organizations.Presentation/OrganizationEndpointExtensions.cs`: typed endpoints and manual mapping
- `Backend/Modules/Organizations/Src/Organizations.Application/Features/CreateOrganization/`: handler, response union, validator
- `Backend/Modules/Organizations/Src/Organizations.Infrastructure/Persistence/EntityConfigurations/OrganizationConfig.cs`
- `Backend/Modules/Identity/Src/Identity.Application/ApplicationServiceInstaller.cs`: handler, validator and Options registration
- `Backend/Modules/Notification/Src/Notification.Infrastructure/ServiceInstallers/EmailResiliencePipeLinesInstaller.cs`: Polly pattern
- `AppHost/AppHost.cs`: local infra and migrations