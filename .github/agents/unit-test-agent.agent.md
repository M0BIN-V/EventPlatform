---
description: 'Write and review deterministic xUnit unit tests that follow the repository convention'
tools: [search, read, edit, execute]
---
 
This guide is based on a review of the repository's current unit tests. It proposes a shared standard for writing future tests, especially by agents. Integration tests are outside the scope of this review and guide.
 
## Current State of Unit Tests
 
- Tests are written with `xUnit`. The common pattern is `Shouldly` for assertions and `NSubstitute` for replacing dependencies.
- Handler tests in the Identity and Organizations modules cover validation inputs, application errors, and the success path.
- For shared handler behavior, the base class `Shared.UnitTests.Abstractions.HandlerTest` adds an invalid-validation test to every derived test class.
- A shared test builder exists for `UserManager<User>`: `FakeUserManagerBuilder`.
- Domain tests, such as `RefreshTokenTests`, verify infrastructure-independent behavior directly on the entity.
- Time-dependent tests use `FakeTimeProvider`, which keeps tests from depending on the real clock.
- The `Arrange / Act / Assert` structure is clear in most tests, and test names usually state the scenario and the expected outcome.
 
## Proposed Convention for New Tests
 
### 1. Name and scope the behavior
 
Pick one observable behavior and one scenario per test. Use a fixed, readable naming pattern:
 
`MethodName_WhenCondition_ExpectedOutcome`
 
Example:
 
```csharp
[Fact]
public async Task HandleAsync_WhenUserDoesNotExist_ReturnsUserNotFoundError()
{
    // Arrange
    var request = new LoginRequest("user@example.com", "password");
    _userManager.FindByEmailAsync(request.Email).Returns((User?)null);
 
    // Act
    var result = await _handler.HandleAsync(request);
 
    // Assert
    result.Value.ShouldBeOfType<UserNotFoundError>();
}
```
 
Avoid vague names like `Test1` or `ShouldWork`, and avoid switching between different naming conventions for no reason. A test name should make the difference between scenarios clear even in a failure report.
 
### 2. Keep Arrange, Act, and Assert separate
 
- **Arrange:** Set up the input and configure only the mock behavior this scenario needs.
- **Act:** Execute the behavior under test once.
- **Assert:** Verify the result and the important effects of that behavior.
 
The comments for these three sections are common in the current tests; use the same format in new tests. Keep each section short and direct.
 
### 3. Preserve unit boundaries
 
- Build the class or function under test (SUT) for real.
- Replace external dependencies such as repositories, publishers, token services, and `UserManager` with `NSubstitute`.
- For domain logic, create a real entity and verify its behavior directly; testing a simple domain method needs no mocks.
- If the validator itself is not the behavior under test, configure the validation result in a substitute. If validation is part of the scenario, use the real validator; `LogoutHandlerTests` is an example of this approach.
- Do not mock internal details or dependencies that do not change the test outcome.
 
### 4. Write deterministic, environment-independent tests
 
- For time, use fixed values or `FakeTimeProvider`; avoid relying on the current system time in new tests.
- Choose specific, fixed inputs for the values that matter in the scenario, so the cause of a failure is clear.
- Each test must be independent: execution order and leftover state from another test must not affect the result.
- Keep substitute configuration and behavior in the same test or fixture, close to where it is used.
 
### 5. Assert results and important effects precisely
 
Checking only that a result is not `null`, or is of some general type, is not always enough. Based on the actual code contract, verify what is needed:
 
- The exact type of the result or error and, when it matters, its content/fields.
- The main response data, not just that the response is of the expected type.
- Domain state changes, such as a token being activated or revoked.
- Important external calls, such as adding or updating an entity, publishing an event, or persisting changes; verify counts and arguments where they are part of the expected behavior.
 
If a test name claims something like "is saved" or "event is published", the assertion must prove exactly that claim. Avoid extra assertions on implementation details that are not part of the observable contract.
 
### 6. Cover the important paths of each behavior
 
Based on each method's logic, consider at least the relevant scenarios:
 
- Success.
- Invalid input.
- Required data not found.
- Conflict, or a condition under which the operation is not allowed.
- Dependency failure or operation failure, if the handler converts such failures into a result.
- Important time/state boundaries, such as expiration, revocation, or token rotation.
 
Not every test needs all of these; test only the branches that have genuinely independent behavior. The goal is behavior coverage, not a higher test count.
 
### 7. Use shared abstractions only for shared contracts
 
The `HandlerTest` base class suits the repeated validation behavior, but scenarios specific to each handler must stay in that handler's own test class. If the base test only checks the output type, also assert the necessary details of validation errors in the handler-specific tests.
 
### 8. Keep tests next to the related code
 
The current structure places tests inside the `*.UnitTests` project, usually under a path that mirrors the `Application` or `Domain` section. For a new test, follow the same module structure and use existing helpers in that project or in `Shared.UnitTests` where needed; create a new shared helper only to remove real duplication.
 
## Agent Checklist Before Delivery
 
- [ ] The test name states the condition and the expected outcome.
- [ ] The test covers one behavior with a clear Arrange/Act/Assert structure.
- [ ] The SUT is real and only external boundaries are replaced.
- [ ] Time and test data are deterministic, and the test does not depend on execution order.
- [ ] Assertions prove the result and important effects that the test name claims.
- [ ] Relevant branches and boundary cases for the behavior are covered.
- [ ] No unused setup or vague assertions remain.
- [ ] Only the relevant unit test projects were run; integration tests are out of scope.
 