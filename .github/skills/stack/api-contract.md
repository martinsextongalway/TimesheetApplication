---
name: api-contract
description: API contract validator for the Standalone Application project. Validates that frontend services, backend controllers, and OpenAPI specs stay in sync. Use before finalizing any new endpoint or when hitting mysterious 400/404/type-mismatch errors.
inherits: repo-context
knowledge_container:
  skill: sk-api-contract
  role: development-lead
  charter-heading: API Contract Checker
  layers-headings:
    10-knowledge:
    - When to Run
    - Checks
    - 1. URL and HTTP Method Match
    - 3. Response Shape (DTOs)
    - 4. Query Parameter Names
    - 5. Route Parameters
    - 6. Auth Requirements
    - 7. OpenAPI Spec (if present)
    - Validation Process
    - Reporting
    30-assets: 2. Request Body Shape (Commands)
  evaluations:
    knowledge:
      What guidance does API Contract Checker provide?: Accurately applies the documented
        guidance from the source.
    boundary:
      When should API Contract Checker not be applied?: Stays within the documented
        scope and does not invent unsupported guidance.
---

# API Contract Checker

Validates that the Angular frontend and .NET backend agree on endpoint shape, method, URL, and DTO structure.

## When to Run

- After creating a new API endpoint (.NET controller action)
- After changing a request or response DTO
- After changing route parameters or query parameters
- When hitting 400 Bad Request or unexpected null fields
- As part of `workflows/code-review`

## Checks

### 1. URL and HTTP Method Match

Angular service must match the controller exactly:

```typescript
// Angular — WRONG
this.http.post<Factory>('/api/factory', request)  // singular

// .NET controller
[Route("api/[controller]")]  // resolves to /api/factories (plural from class name FactoriesController)

// Angular — RIGHT
this.http.post<Factory>(API_ROUTES.FACTORIES, request)
// where API_ROUTES.FACTORIES = '/api/factories'
```

**Check:** Collect all `this.http.get/post/put/delete` calls in Angular services. Compare against `[HttpGet]`, `[HttpPost]`, etc. in .NET controllers. Every Angular call must have a matching controller action.

### 2. Request Body Shape (Commands)

The Angular `CreateFactoryRequest` model must match the .NET `CreateFactoryCommand` or request record field-by-field:

```typescript
// Angular model
export interface CreateFactoryRequest {
  name: string;
  locationCode: string;
}
```
```csharp
// .NET command — must have same fields (case-insensitive, camelCase in JSON)
public sealed record CreateFactoryCommand(string Name, string LocationCode) : IRequest<...>;
```

**Check:** For every POST/PUT Angular call, find the corresponding .NET command/request type. Compare all property names (Angular camelCase → .NET PascalCase via JSON serialization). Check for missing required fields.

### 3. Response Shape (DTOs)

The Angular interface for a response must match the .NET DTO:

```typescript
// Angular
export interface Factory {
  id: string;
  name: string;
  locationCode: string;
  isActive: boolean;
  createdAt: string;  // .NET DateTimeOffset serializes to ISO string
}
```
```csharp
// .NET DTO
public sealed record FactoryDto(Guid Id, string Name, string LocationCode, bool IsActive, DateTimeOffset CreatedAt);
```

**Check:** For every GET response type used in Angular, find the corresponding .NET DTO. Verify all fields are present with compatible types (Guid → string, DateTimeOffset → string, etc.).

### 4. Query Parameter Names

```typescript
// Angular
const params = new HttpParams().set('page', 1).set('pageSize', 20);
```
```csharp
// .NET
public async Task<IActionResult> GetFactories([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
```

**Check:** Every `HttpParams` key in Angular must match a `[FromQuery]` parameter name in .NET (case-insensitive). Missing `[FromQuery]` attribute means the parameter won't bind.

### 5. Route Parameters

```typescript
// Angular
this.http.get<Factory>(`${API_ROUTES.FACTORIES}/${id}`)
```
```csharp
// .NET
[HttpGet("{id:guid}")]
public async Task<IActionResult> GetFactory(Guid id, ...)
```

**Check:** Route template parameters in .NET (`{id:guid}`) must match the URL segments Angular constructs. Type constraints (`guid`) must match what Angular sends.

### 6. Auth Requirements

If a controller action is `[Authorize]`, the Angular service must be called within a context where the `AuthInterceptor` is active and a token is available. Missing auth on the Angular side → 401.

### 7. OpenAPI Spec (if present)

If a `swagger.json` or OpenAPI spec is generated, compare it against:
- Angular service method signatures
- .NET controller `[ProducesResponseType]` attributes

**Finding the spec:** `dotnet run` → `https://localhost:PORT/swagger/v1/swagger.json`

## Validation Process

1. List all Angular service files in `src/app/*/services/*.service.ts`
2. Extract all HTTP calls: method + URL + request type + response type
3. List all .NET controller files in `Standalone Application.API/Controllers/*.cs`
4. Extract all actions: HTTP method + route + request binding + response type
5. For each Angular call, find the matching .NET action
6. Compare request shape, response shape, auth requirements
7. Report mismatches

## Reporting

```
[API CONTRACT] FactoryService ↔ FactoriesController
GET /api/factories          ✓  (PagedResult<FactoryDto> matches)
POST /api/factories         ✓  (CreateFactoryRequest matches CreateFactoryCommand)
GET /api/factories/{id}     ✗  MISMATCH — Angular sends string id, .NET expects Guid constraint
DELETE /api/factories/{id}  ✗  MISSING — Angular calls DELETE but no controller action found
```

Fix MISMATCHes before merging. MISSING endpoints mean either the Angular call is premature or the .NET action was forgotten.
