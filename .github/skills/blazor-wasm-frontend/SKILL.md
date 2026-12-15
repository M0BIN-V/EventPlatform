---
name: blazor-wasm-frontend
description: Build and modify the Blazor WebAssembly (WASM) frontend of a project whose backend is a custom .NET Web API documented in an OpenAPI file named WebApi.Json. Use this skill whenever the user asks to implement, add, change, or fix any frontend feature, page, component, form, table, service, DTO/model, or API call in the Blazor app, or says things like "implement feature X", "add a page for Y", "connect this to the API", "show the list of Z" — even if they never mention OpenAPI or WebApi.Json. Always read the backend contract in WebApi.Json before writing any code that talks to the API, instead of guessing endpoints, DTO shapes, or validation rules.
---

# Blazor WASM frontend + OpenAPI-driven development

The frontend is a **Blazor WebAssembly** app. The backend is a **.NET Web API written by the user**, and its contract is the OpenAPI document **`WebApi.Json`** (find it in the repo, e.g. search for the file name). It is the single source of truth for endpoints, request/response models, enums, auth, and validation. Never invent endpoints or DTO fields — read them from that file.

If the user writes in Persian, reply in Persian (keep code and technical terms in English).

## Workflow for every feature request

1. **Look at the existing Blazor project first**: `.csproj`, `Program.cs`, folder layout, the UI library in use, how HttpClient and auth are set up, and how existing pages/services are written. Match these conventions; use the defaults below only where the project has none.
2. **Read `WebApi.Json`** for everything the feature touches: the relevant paths/operations (parameters, request body, responses, security) and every schema they reference, including nested ones and enums. The file can be large, so read just the relevant parts rather than the whole thing.
3. **Implement**: models → API service → page/component → registration, routing, navigation. Briefly tell the user which endpoints you used.
4. **Build** (`dotnet build`) and fix errors.
5. **If the contract lacks something** the feature needs (endpoint, field, filter, enum value, response type), don't fake it silently. Say exactly what is missing in the backend, and if reasonable implement against the expected shape with a `// TODO(backend)` comment.
6. **If `WebApi.Json` seems outdated** (the frontend already calls endpoints that aren't in it, or the user mentions a backend change), ask the user to re-export it.

## Mapping the contract to C#

- **Models:** one C# type per needed schema, in the project's Models/Dtos folder, in the project's style (record or class). Property names follow the JSON names (camelCase by default with System.Text.Json).
- **Types:** honor `nullable`/`required`; `date-time` → `DateTime`/`DateTimeOffset`, `date` → `DateOnly`, `uuid` → `Guid`, `int64` → `long`.
- **Enums:** copy as C# enums. If the schema shows them as strings, use `JsonStringEnumConverter`; if integers, don't.
- **Validation:** turn `required`, `minLength`, `maxLength`, `minimum`, `maximum`, `pattern`, `format: email` into DataAnnotations on form models so client validation matches the server.
- **Paging/filtering:** if list endpoints take `page`, `pageSize`, `search`, `sort`, etc., use them in the UI instead of filtering client-side.
- **Auth:** check the security schemes and per-operation `security`. For protected endpoints use the project's existing auth mechanism and add `[Authorize]` to the pages.

## Default structure (when the project has no convention)

- One **typed API service per tag/controller** (`IAppointmentsApi` + `AppointmentsApi`), registered in `Program.cs` with `AddHttpClient`. Base URL from configuration, never hard-coded.
- Methods map 1:1 to operations, take a `CancellationToken`, and use `System.Net.Http.Json` helpers.
- **Errors:** parse `ProblemDetails`/validation problem responses and show field errors on forms; show friendly messages for other failures; don't swallow exceptions.
- **Components:** pages in `Pages/`, reusable pieces in `Components/`, non-trivial logic in code-behind or services. Show loading and empty states; disable submit while a request is in flight.
- **RTL:** if the app is Persian/RTL, keep new UI consistent with how existing pages handle it.

## Avoid

- Calling endpoints that aren't in `WebApi.Json`, or modifying the backend unless asked.
- Adding NuGet packages or generating an NSwag/Kiota client unless the user asks or the project already uses one (if it does, extend/regenerate it the way the project does).
- Hard-coding URLs, tokens, or secrets.
- Server-only APIs in WASM code; everything goes through the API.

## Final reply

Keep it short: files added/changed, endpoints used, anything missing from the contract, and what to run/test.
