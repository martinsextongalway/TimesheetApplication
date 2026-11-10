---
knowledge_container:
  methodology: me-root-cause-tracing
  role: development-lead
  charter-heading: Root Cause Tracing
  layers-headings:
    10-knowledge:
    - When to Use
    - The Tracing Process
    - 1. Observe the Symptom
    - 2. Find Immediate Cause
    - '3. Ask: What Called This?'
    - 4. Keep Tracing Up
    - 5. Find Original Trigger
    - Stack-Specific Tracing Paths
    - 'Angular: Signal Not Updating Component'
    - 'Angular: HTTP 400 on API Call'
    - '.NET: Handler Returns Wrong Data'
    - '.NET: MediatR Handler Not Found'
    - Adding Instrumentation
    - Key Principle
  evaluations:
    knowledge:
      What guidance does Root Cause Tracing provide?: Accurately applies the documented
        guidance from the source.
    boundary:
      When should Root Cause Tracing not be applied?: Stays within the documented scope
        and does not invent unsupported guidance.
---
# Root Cause Tracing

Supporting technique for the bug-fix workflow. Use when the bug manifests deep in the call stack and the immediate error location isn't where the real problem is.

**Core principle:** Trace backward through the call chain until you find the original trigger, then fix at the source.

## When to Use

- Error happens deep in execution (not at entry point)
- Stack trace shows a long call chain
- Unclear where invalid data originated
- The "obvious fix" at the error site doesn't feel right

## The Tracing Process

### 1. Observe the Symptom
```
Error: NullReferenceException in GetFactoriesQueryHandler.Handle() at line 24
```

### 2. Find Immediate Cause
What code directly causes this?
```csharp
// dbContext is null — but it's injected via constructor
var factories = await dbContext.Factories.AsNoTracking().ToListAsync(ct);
```

### 3. Ask: What Called This?
```
GetFactoriesQueryHandler.Handle()
  → called by MediatR pipeline
  → handler registered in DI container
  → AppDbContext resolved from DI
```

### 4. Keep Tracing Up
What value was passed?
- DI resolution for `AppDbContext` returns null
- `AppDbContext` not registered in `Program.cs`
- `AddDbContext<AppDbContext>()` call is missing or on wrong service collection

### 5. Find Original Trigger
```csharp
// In Program.cs — missing registration
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
// ↑ AddInfrastructure forgot to call builder.Services.AddDbContext<AppDbContext>(...)
```

**Root cause:** Missing DI registration, not handler code.

## Stack-Specific Tracing Paths

### Angular: Signal Not Updating Component
```
Symptom: Factory list shows stale data after create
→ Component reads store.factories() signal
→ Signal value unchanged after createFactory() called
→ Store createFactory() method called patchState with wrong property
→ State shape: { factoryList: [] } but patchState set { factories: [] }
→ Root cause: Property name mismatch in patchState call
```

### Angular: HTTP 400 on API Call
```
Symptom: POST /api/factories returns 400
→ Angular sends CreateFactoryRequest body
→ .NET FluentValidation rejects it
→ Check response body for ValidationProblemDetails.errors
→ Error: "LocationCode: Location code is required."
→ Angular was sending { name, location_code } (snake_case from old API)
→ .NET expects { name, locationCode } (camelCase via System.Text.Json)
→ Root cause: Angular model used snake_case property name
```

### .NET: Handler Returns Wrong Data
```
Symptom: GET /api/factories returns factories with null names
→ FactoryDto.Name is null
→ AutoMapper mapping FactoryDto ← Factory
→ Factory.Name is populated correctly in DB
→ AutoMapper profile maps "factory.FullName" → FactoryDto.Name
→ Entity property is "Name", not "FullName"
→ Root cause: AutoMapper profile uses wrong source property name
```

### .NET: MediatR Handler Not Found
```
Symptom: InvalidOperationException: No handler registered for CreateFactoryCommand
→ MediatR.Send(new CreateFactoryCommand(...)) throws
→ Handler not found in service container
→ AddMediatR() called but assembly scan missed the Application assembly
→ Root cause: AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(X).Assembly))
           where X is in wrong assembly
```

## Adding Instrumentation

When you can't trace manually, add temporary logging:

**.NET:**
```csharp
// Before the problematic operation
logger.LogDebug("[TRACE] {Handler}: dbContext null={IsNull}, entity={Entity}",
    nameof(GetFactoriesQueryHandler), dbContext is null, entity?.Id);
```

**Angular:**
```typescript
// In store method, before patchState
console.debug('[TRACE] FactoryStore.loadFactories — before patchState, result:', result);
```

**Rules:**
- Use structured logging (named parameters, not string interpolation in .NET)
- Prefix with `[TRACE]` for easy search/removal
- Log BEFORE the dangerous operation
- **Remove all instrumentation after fixing.** Don't commit trace logs.

## Key Principle

**NEVER fix just where the error appears.** Trace back to find the original trigger.

If the fix is at the symptom site, you're probably masking the real bug. The exception is when the symptom site genuinely IS the source (e.g., a guard clause that should have been there).
