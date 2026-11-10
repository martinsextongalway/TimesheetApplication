---
name: integration-testing
description: Add or extend integration tests for any Standalone Application microservice — infrastructure setup, dependency mocking, DB seeding, teardown, and test class patterns.
argument-hint: <service and endpoint/feature to test, e.g. "MasterData POST /api/v1/workbenchmetadata/search" or "ReportDataProvider EmailSubscribers grouped email logic">
inherits: test-authoring, repo-context
knowledge_container:
  skill: sk-integration-testing
  role: development-lead
  charter-heading: Pre-Flight
  tags: testing, integration, dotnet
  layers-headings:
    10-knowledge: Reference
    20-methodology:
    - 'Phase 1: Exploration'
    - 'Phase 2: Scaffold'
    - 'Phase 3: Implement'
    - 'Phase 4: Verify'
    30-assets: Test Class Options
  evaluations:
    knowledge:
      What integration-test infrastructure does this skill prescribe?: Uses the documented host, database, mock, fixture, and cleanup patterns.
    boundary:
      Should integration tests leave seeded data behind after a test?: No; it requires unconditional teardown of shared test data.
version: 1.0.0
skill-id: integration-testing.1.0.0
---
# Integration Testing Workflow

**Inherits:** `test-authoring` (the red-green cycle and test quality rules) and `repo-context`
(the doc reads). Read those first. This skill adds the integration-test infrastructure and
patterns for this repository.

Integration tests live in `<Service>/tests/<Service>.IntegrationTests/`.
They boot the **real ASP.NET Core host** via `WebApplicationFactory`, hit a **real SQL Server** (localhost only, enforced at startup), and replace all external HTTP service dependencies with **Moq** mocks.

This pattern is consistent across ReportDataProvider and MasterData. Use whichever approach already exists in the target service — don't mix styles within the same project.

---

## Pre-Flight

1. Run `repo-context` — read `.github/docs/donts.md`, `.github/docs/conventions.md`, and `.github/docs/code-style.md`.
2. Locate the target service's integration test project: `<Service>/tests/<Service>.IntegrationTests/`
3. Open `Configuration/<Service>ApiFactory.cs` and `<Service>ApiFixture.cs` — note registered mocks, collection name, and exposed properties
4. Display pipeline progress:

```
## Pipeline Progress
- [→] Exploration
- [ ] Scaffold
- [ ] Implement
- [ ] Verify
```

---

## Phase 1: Exploration

Announce: `[EXPLORE] <service name>`

1. Open `Configuration/<Service>ApiFactory.cs` — identify all registered mocks and which IIdentityService strategy is used (pure Moq vs. concrete double)
2. Open `Configuration/Database.cs` — identify existing seed helpers that can be reused
3. Find the closest existing test to what you're writing — use it as a structural template
4. Confirm the `[CollectionDefinition]` name — you'll need the exact string for `[Collection("...")]`

---

## Phase 2: Scaffold

Announce: `[SCAFFOLD] <feature/endpoint name>`

1. Create `<Feature>/` subfolder if it doesn't exist
2. Create `<Feature>/<FeatureName>Tests.cs` — pick the right test class option from Reference below (A/B/C/D)
3. Create `<Feature>/Database.cs` — `partial class Database` with seed and teardown stubs
4. Wire `[Collection("...")]` — copy the exact collection name from the existing `ApiCollection` class

---

## Phase 3: Implement

Announce: `[IMPLEMENT] <test name(s)>`

Follow `.github/docs/code-style.md` for all code style.

1. Write Database seed helpers first
2. Write teardown helpers (IDisposable, IAsyncLifetime, or try/finally — see Reference)
3. Configure mock setups in Arrange
4. Write the test method(s) following the naming convention (`MethodName_Condition_ExpectedResult`)
5. Ensure teardown is unconditional — test DB is shared; leave no orphaned rows

---

## Phase 4: Verify

Announce: `[VERIFY]`

Run only the target project's tests:

```bash
dotnet test <Service>/tests/<Service>.IntegrationTests/<Service>.IntegrationTests.csproj --verbosity normal
```

All tests must pass — including pre-existing ones. If new tests fail, fix before claiming done.

When verification passes: present manual testing checklist; run retrospective if patterns were learned.

---

## Reference

### Infrastructure — Shared Structure

Every service integration test project has the same five building blocks:

| Class | Naming convention | Purpose |
|---|---|---|
| `WebApplicationFactory<Program>` subclass | `<Service>ApiFactory` | Boots the full host; registers all mocks |
| `IAsyncLifetime + IDisposable` fixture | `<Service>ApiFixture` | Creates/destroys the DB; exposes `Client`, `Database`, all `Mock<T>` |
| `[CollectionDefinition]` class | `<Service>ApiCollection` | Ties all test classes to the same shared fixture instance |
| `TestBase` | `TestBase` | Convenience base: provides `_client` and `_database` via `[Collection("...")]` |
| `partial class Database` | `Database` | Wraps the service's `DbContext` directly — all seed and teardown helpers |

#### Fixture lifecycle

```
[xUnit collection starts]
  → <Service>ApiFixture.InitializeAsync()
      → _database.CreateDatabaseAsync()   // EnsureCreated — creates schema
[all tests in collection run — same HttpClient and Database instance shared]
  → <Service>ApiFixture.DisposeAsync()
      → _database.DeleteDatabaseAsync()   // EnsureDeleted — drops the DB
```

> **Note:** ReportDataProvider also calls `DeleteDatabaseAsync()` in `InitializeAsync()` before creating, to clear any leftover state from a crashed previous run. Add this if tests run in an environment where prior state could leak.

The DB is **created once per collection run**, not per test. Tests clean up their own data.

---

### Setting Up a New Test Project

If creating a new service's test project, model it after an existing one:

#### Factory (`<Service>ApiFactory.cs`)

```csharp
public class MyServiceApiFactory : WebApplicationFactory<Program>
{
    private readonly Mock<ITrackerService> _trackerServiceMock = new();
    private readonly Mock<IRequestExecutionService> _requestExecutionServiceMock;
    public Mock<IRequestExecutionService> RequestExecutionServiceMock => _requestExecutionServiceMock;

    public MyServiceApiFactory()
    {
        _requestExecutionServiceMock = new Mock<IRequestExecutionService>();
    }

    internal Database GetDatabase() =>
        Services.CreateScope().ServiceProvider.GetRequiredService<Database>();

    internal Mock<ITrackerService> GetTrackerServiceMock() =>
        Services.CreateScope().ServiceProvider.GetRequiredService<Mock<ITrackerService>>();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "IntegrationTest");
        BuildConfiguration().ValidateConfiguration();

        builder.UseSetting("https_port", "<port>");
        base.ConfigureWebHost(builder);

        builder.ConfigureServices(services =>
        {
            services.AddScoped<Database>();
            services.AddSingleton(_requestExecutionServiceMock.Object);
        });

        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IPolicyEvaluator, MockPolicyEvaluator>();

            // Register each mock as both the interface (for DI) and Mock<T> (for test access)
            services.AddScoped(_ => _trackerServiceMock.Object);
            services.AddScoped(_ => _trackerServiceMock);
        });

        builder.UseEnvironment("Development");
    }

    private static IConfiguration BuildConfiguration() =>
        new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json", optional: true)
            .Build();
}
```

#### Fixture (`<Service>ApiFixture.cs`)

```csharp
public sealed class MyServiceApiFixture : IAsyncLifetime, IDisposable
{
    private bool disposed;
    private readonly MyServiceApiFactory _factory;
    private readonly Database _database;
    private readonly Mock<ITrackerService> _trackerServiceMock;

    public HttpClient Client => _factory.CreateClient();
    public Database Database => _database;
    public Mock<ITrackerService> TrackerServiceMock => _trackerServiceMock;

    public MyServiceApiFixture()
    {
        _factory = new MyServiceApiFactory();
        _database = _factory.GetDatabase();
        _trackerServiceMock = _factory.GetTrackerServiceMock();
    }

    public async Task InitializeAsync() => await _database.CreateDatabaseAsync();
    public async Task DisposeAsync() => await _database.DeleteDatabaseAsync();

    public void Dispose()
    {
        if (!disposed) { _factory.Dispose(); disposed = true; }
        GC.SuppressFinalize(this);
    }
}
```

#### Collection and TestBase

```csharp
[CollectionDefinition("MyService API")]
public class MyServiceApiCollection : ICollectionFixture<MyServiceApiFixture> { }

[Collection("MyService API")]
public class TestBase
{
    protected readonly HttpClient _client;
    protected readonly Database _database;

    public TestBase(MyServiceApiFixture server)
    {
        _database = server.Database;
        _client = server.Client;
    }
}
```

---

### Authorization — Always Bypassed

`MockPolicyEvaluator` is registered globally in the factory. All requests are pre-authenticated with fixed claims — no per-test auth setup needed.

Standard claims set (consistent across all services):

```csharp
new Claim("GenericPermission", "MANAGE"),
new Claim(ClaimTypes.Role, "IntegrationTest"),
new Claim(ClaimTypes.NameIdentifier, "Integration"),
new Claim("default_plant", "3001"),
new Claim("email", "integration.user@email.com")
```

**MasterData** also registers a `TestAuthHandler` alongside `MockPolicyEvaluator` to satisfy scheme-based auth requirements:

```csharp
services.AddAuthentication(defaultScheme: "TestScheme")
    .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("TestScheme", options => { });
```

If the target service uses `AddAuthentication` in its pipeline (not just policy evaluation), add both.

---

### Mocking External Services

All external service dependencies are replaced with `Mock<T>`. Two strategies exist — match whichever the target service already uses.

#### Strategy A — Pure Moq for all services (MasterData style)

Every external service, including `IIdentityService`, is a `Mock<T>` fully configurable per test.

```csharp
// In factory ConfigureTestServices:
services.AddTransient(_ => _identityServiceMock.Object);
services.AddTransient(_ => _identityServiceMock);

// Exposed on fixture:
public Mock<IIdentityService> IdentityServiceMock => _identityServiceMock;

// In test Arrange:
_identityServiceMock
    .Setup(s => s.GetReportingUnitsAuthorizedAsync(It.IsAny<List<string>>(), It.IsAny<bool>()))
    .ReturnsAsync(reportingUnits);
```

Use when `IIdentityService` behavior varies between tests.

#### Strategy B — Concrete test double for fixed-behavior services (ReportDataProvider style)

`IIdentityService` is replaced with `IdentityServiceMockHandler` — a concrete class returning sensible fixed values. Other services remain `Mock<T>`.

```csharp
// In factory ConfigureTestServices:
services.SwapTransient<IIdentityService, IdentityServiceMockHandler>();
```

`SwapTransient` removes all existing transient registrations and substitutes the implementation:

```csharp
public static void SwapTransient<TService, TImplementation>(this IServiceCollection services)
    where TImplementation : class, TService
{
    var existing = services
        .Where(x => x.ServiceType == typeof(TService) && x.Lifetime == ServiceLifetime.Transient)
        .ToList();
    foreach (var d in existing) services.Remove(d);
    services.AddTransient(typeof(TService), typeof(TImplementation));
}
```

Use when all tests need the same predictable identity behavior and per-test setup would be noise.

#### Registering mocks — always register both the object and the wrapper

```csharp
// Factory:
services.AddScoped(_ => _trackerServiceMock.Object);   // used by DI
services.AddScoped(_ => _trackerServiceMock);           // used by tests for setup/verify

// Fixture exposes:
public Mock<ITrackerService> TrackerServiceMock => _trackerServiceMock;
```

#### Resetting mocks between tests

```csharp
public MyTests(MyServiceApiFixture fixture)
{
    _fixture = fixture;
    _fixture.RequestExecutionServiceMock.Reset(); // clears all setups and recorded calls
}
```

#### Setup and verify

```csharp
// Arrange
_trackerServiceMock
    .Setup(s => s.GetLoadAsync(It.IsNotNull<int>()))
    .ReturnsAsync(new Load { LoadID = 4, ScenID = 1, EntityID = 1 });

// Assert
_trackerServiceMock.Verify(s => s.SendServiceHistoryAsync(
    It.Is<ServiceHistoryDto>(sh =>
        sh.LoadID == expectedLoadId &&
        sh.Status == ServiceStatus.Successful)),
    Times.Once);
```

---

### Database — Seeding Data

#### `Database` is a `partial class` — one file per feature area

```
<Service>.IntegrationTests/
  Configuration/Database.cs              ← core: constructor, EnsureCreated/Deleted, shared helpers
  Workbench/Database.cs                  ← partial: incident/occurrence helpers for Workbench tests
  AggregatedIncidents/DataSeed.cs        ← partial: AggregationSet helpers
  GenericReport/ReportDatabaseHelper.cs  ← partial: Report/ReportLink helpers
```

Add a new partial file alongside your test class:

```csharp
namespace <Service>.IntegrationTests
{
    public partial class Database
    {
        public async Task InsertMyFeatureData(...)
        {
            await _context.MyEntities.AddAsync(new MyEntity { ... });
            await _context.SaveChangesAsync();
        }

        public async Task RemoveMyFeatureData()
        {
            _context.MyEntities.RemoveRange(_context.MyEntities);
            await _context.SaveChangesAsync();
        }
    }
}
```

#### Raw SQL seeding — two approaches

**Inline SQL in C# (ReportDataProvider style)** — for small, self-contained test tables:

```csharp
internal async Task CreateTestTable()
{
    await _context.Database.BeginTransactionAsync();
    try
    {
        await _context.Database.ExecuteSqlRawAsync(@"
            IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'MyTestTable')
            BEGIN
                CREATE TABLE [dbo].[MyTestTable] ([Id] INT IDENTITY(1,1) NOT NULL, ...)
                INSERT [dbo].[MyTestTable] VALUES (...)
            END");
        await _context.Database.CommitTransactionAsync();
    }
    catch
    {
        await _context.Database.RollbackTransactionAsync();
        throw;
    }
}
```

**External `.sql` files (MasterData style)** — for larger datasets that benefit from SQL tooling:

```csharp
private readonly string dataSourcesPath =
    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MyFeature", "DataSources");

internal async Task CreateAndSeedMyTable() =>
    await SeedingHelper.ExecuteScriptFromFileAsync(_context,
        Path.Combine(dataSourcesPath, "InsertMyTable.sql"));
```

SQL files must be set to **Copy to Output Directory = Always** in the `.csproj`.

#### Querying raw tables for assertions

```csharp
internal async Task<List<Dictionary<string, object>>> GetRowsFromTable(string tableName)
{
    var results = new List<Dictionary<string, object>>();
    using var command = _context.Database.GetDbConnection().CreateCommand();
    command.CommandText = $"SELECT * FROM {tableName}";
    await _context.Database.OpenConnectionAsync();
    using var reader = await command.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        var row = new Dictionary<string, object>();
        for (int i = 0; i < reader.FieldCount; i++)
            row[reader.GetName(i)] = reader.GetValue(i) == DBNull.Value ? null : reader.GetValue(i);
        results.Add(row);
    }
    return results;
}
```

---

### Test Class Options

#### Option A — Inherit `TestBase` (no mock access needed)

```csharp
[Collection("MyService API")]
public class MyFeatureTests : TestBase
{
    public MyFeatureTests(MyServiceApiFixture fixture) : base(fixture) { }

    [Fact]
    public async Task MyEndpoint_Condition_ExpectedResult() { ... }
}
```

#### Option B — Take the fixture directly (need to setup/verify mocks)

```csharp
[Collection("MyService API")]
public class MyFeatureTests
{
    private readonly Database _database;
    private readonly HttpClient _client;
    private readonly Mock<ITrackerService> _trackerServiceMock;

    public MyFeatureTests(MyServiceApiFixture fixture)
    {
        _database = fixture.Database;
        _client = fixture.Client;
        _trackerServiceMock = fixture.TrackerServiceMock;
    }
}
```

#### Option C — Shared mock setup in constructor + `IDisposable` cleanup

```csharp
[Collection("MyService API")]
public class MyFeatureTests : TestBase, IDisposable
{
    public MyFeatureTests(MyServiceApiFixture fixture) : base(fixture)
    {
        fixture.RulesManagementApiServiceMock
            .Setup(t => t.GetExtendedRules(It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<bool>()))
            .ReturnsAsync(_database.Rules);
        _database.InsertSharedData();
    }

    public void Dispose()
    {
        _database.ClearSharedData();
        GC.SuppressFinalize(this);
    }
}
```

#### Option D — Per-test isolation with `IAsyncLifetime`

```csharp
[Collection("MyService API")]
public class MyFeatureTests : TestBase, IAsyncLifetime
{
    public MyFeatureTests(MyServiceApiFixture fixture) : base(fixture) { }

    public async Task InitializeAsync() => await _database.InsertSharedFixtures();
    public async Task DisposeAsync() => await _database.RemoveSharedFixtures();
}
```

---

### Teardown Patterns

| Pattern | When to use |
|---|---|
| Constructor seed + `IDisposable.Dispose` | Shared setup, all tests in the class need the same data |
| `IAsyncLifetime.InitializeAsync/DisposeAsync` | Async setup/teardown, or different data per test |
| `try/finally` inside a test | Small isolated data for a single test |

```csharp
[Fact]
public async Task MyEndpoint_Condition_ExpectedResult()
{
    var inserted = await _database.InsertMyData();
    try
    {
        var response = await _client.GetAsync($"/api/v1/my-endpoint?id={inserted.Id}");
        response.EnsureSuccessStatusCode();
        // assert...
    }
    finally
    {
        await _database.RemoveMyData(inserted);
    }
}
```

---

### Assertions

Prefer FluentAssertions (`.Should()`) throughout. Do not mix xUnit `Assert.*` with FluentAssertions in the same project.

```csharp
// HTTP status
response.EnsureSuccessStatusCode();
response.StatusCode.Should().Be(HttpStatusCode.OK);

// Response body — System.Text.Json (preferred)
var content = await response.Content.ReadFromJsonAsync<ApiResponse<MyViewModel>>();
content.Should().NotBeNull();
content!.Result.SomeField.Should().Be(expectedValue);
content!.Result.SomeCollection.Should().HaveCount(2);

// Response body — Newtonsoft (if already used in the target service)
var raw = await response.Content.ReadAsStringAsync();
var result = JsonConvert.DeserializeObject<ApiResponse<MyViewModel>>(raw);
result.Should().NotBeNull();

// Mock verification
_trackerServiceMock.Verify(s => s.SendServiceHistoryAsync(
    It.Is<ServiceHistoryDto>(sh => sh.LoadID == 4 && sh.Status == ServiceStatus.Successful)),
    Times.Once);

// DB state
(await _database.IsIncidentResolved(incidentId, scenarioId)).Should().BeTrue();
(await _database.GetUpdatedIncidents()).Should().HaveCount(1);
```

---

### Test Naming Convention

```
MethodName_Condition_ExpectedResult
```

Examples:
- `EditIncidentAsync_ShouldReturnConflict_IfIncidentAlreadyResolved`
- `GetWorkbenchSearch_ShouldReturnSearch_WithFilters`
- `GetFlatAggregatedIncidents_WithValidAggregationSetId_ReturnsAggregatedIncidents`
- `ExecuteStoredProcedure_WithRequiredParameters_ShouldReturnOk`

Use `[Theory]` + `[InlineData]` for multiple input combinations on the same endpoint.

---

### Checklist

- [ ] Test class is in a subfolder matching the feature: `<Feature>/MyFeatureTests.cs`
- [ ] DB seed helpers are in a `partial class Database` file in the same subfolder
- [ ] `[Collection("MyService API")]` present — via `TestBase` or directly on the class
- [ ] Constructor takes the fixture (directly or via `TestBase`)
- [ ] Mocks needing per-test setup are fetched from the fixture and configured in Arrange
- [ ] If mocks need clean state across tests in a class, `Reset()` called in constructor
- [ ] Teardown always guaranteed (try/finally, `Dispose`, or `DisposeAsync`)
- [ ] FluentAssertions (`.Should()`) used consistently — no mixed `Assert.*` calls
- [ ] Test name follows `MethodName_Condition_ExpectedResult`
- [ ] Inline raw SQL creation is wrapped in a transaction with rollback on failure
- [ ] External `.sql` seed files have **Copy to Output = Always** in the `.csproj`
- [ ] Connection string in `appsettings.json` points to localhost — `ValidateConfiguration` enforces this at startup

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `integration-testing.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "integration-testing.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: integration-testing.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
