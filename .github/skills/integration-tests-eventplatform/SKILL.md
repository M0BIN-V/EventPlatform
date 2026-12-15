---
name: integration-tests-eventplatform
description: Use when writing or modifying integration tests in the EventPlatform backend (ASP.NET Core modular monolith). Explains the stable rules for HTTP-level tests built on the shared harness, and points to the code for current details (modules, helpers, dependencies).
---

# Integration tests in EventPlatform

## Principle: the code is the source of truth
- This guide keeps only stable rules; volatile facts are read from the code.
- If anything here contradicts the current code, follow the code.
- Report the contradiction in your final message so the guide can be corrected.

## Discover the current state (run before starting)
List the integration test projects and the shared harness files:

    Get-ChildItem -Recurse -Filter "*IntegrationTests.csproj"
    Get-ChildItem -Recurse Backend/Modules/Shared/Tests/Shared.IntegrationTests -Include *.cs

- Read `IntegrationTestFixture.cs` to learn the current dependencies (database, email, storage, etc.).
- Read `WebApiFactory.cs` to learn how configuration is injected into the app.
- Read the `*.IntegrationTests.csproj` files to see current tools and references.
- Take names of tools, modules and containers from these sources, never from memory.

## When to write an integration test
- Test the real boundary: endpoint, authentication, handler, database and messaging.
- Pure handler logic belongs in a unit test, in the module's `<Module>.UnitTests` project.
- Before writing a new test, find the closest similar test in the same module and follow its pattern.
- If the module has no integration tests yet, copy the pattern from another module.

## Structure of a test class
- Inherit from `IntegrationTest` in the shared harness.
- When you need to read the database, use the generic `IntegrationTest<TDbContext>`.
- Place the class in the shared integration collection, as existing tests do.
- Each test project has its own `Collections/IntegrationCollection.cs`; if a new module's project lacks one, create it from the other modules' version.
- Never create a new container or factory; use the existing fixture.
- The database is reset before each test and module initializers run again; read the base class for exact details.
- Do not depend on data from other tests; each test creates its own data.
- Get `Client` from the base class and call the API over HTTP.
- Resolve a DbContext from a scope only to verify persisted side effects.

## Reusing helpers
- Before writing any new helper, list the Helpers and Extensions folders in the shared harness.
- If a similar helper exists, extend it.
- Use the existing fakers to generate test data.
- Use the Wolverine extension in the harness to track async messages.

## Authentication in tests
- The `AuthenticateClient(Client)` method on the `IntegrationTest` base class is the way to authenticate; use it.
- It creates a user with a confirmed email, assigns the regular user role, generates a token and sets it as the Bearer header on `Client`.
- For a protected endpoint, call `await AuthenticateClient(Client)` first in Arrange.
- Then call the endpoint with the same `Client` and assert both the HTTP response and the database effect.
- For the unauthenticated case, do not call `AuthenticateClient` and expect `Unauthorized`.
- See `CreateOrganizationTests` in the Organizations module for a full example.

## Message tracking and email confirmation tokens
- The email confirmation token is not read from Mailpit or the database.
- The test runs the registration request under Wolverine tracking.
- It then reads `ConfirmationUrl` from the `ConfirmEmailRequestedEvent` message and parses the URL's query.
- The app converts the token to URL-safe Base64 before placing it in the URL, so take the ready token from that URL.
- See `ConfirmEmailTests` and `LoginUserTests` in the Identity module for examples.
- If you must build a URL by hand, always encode the email and token values.

## External dependencies
- For each scenario, decide which dependencies it really needs.
- Currently no test asserts directly on Mailpit or SeaweedFS; to start doing so, first read the matching helpers in ContainerHelpers.
- Assert on a dependency only when the scenario involves email or file storage.

## Writing a test
- Follow Arrange, Act, Assert, with one scenario per test.
- Besides the status code, assert the important effect: database row, membership, or published message.
- If the endpoint publishes a Wolverine message, run it under tracking and assert the expected message.
- HTTP success alone is not enough for async flows.
- Assert the result of setup steps, such as user creation, so setup failures show up early and clearly.
- Use valid, readable data even in negative tests so the cause of a failure stays clear.
- Leave no unused variables in tests.

## Naming and layout
- Name classes after the operation or feature plus `Tests`, for example `LoginUserTests`.
- Name methods `Operation_WhenCondition_ShouldExpectedOutcome`, for example `LoginUser_WhenPasswordIsInvalid_ShouldReturnBadRequest`.
- Do not add extra suffixes such as `Response` to method names.
- Test files live in the root of the module's integration project, with no per-feature folders.
- Only the collection definition is kept separately, in the `Collections` folder.
- `Shared.IntegrationTests` holds infrastructure only; do not write feature tests there.

## Validation
Run the targeted test:

    dotnet test <project> --filter "FullyQualifiedName~<TestName>"

- Docker must be running, because the fixture uses containers.
- In your final message, say whether the tests were run, and if not, why.
- If Docker is unavailable, never claim the tests passed.
- If any part of this guide does not match the code you find, report it separately.
