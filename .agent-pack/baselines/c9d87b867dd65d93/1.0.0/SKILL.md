---
name: new-feature
description: Full ceremony for creating a new full-stack feature — frontend feature module + backend API endpoint + DB migration. Use when adding an entirely new vertical slice.
argument-hint: <feature name or description>
inherits: delivery-pipeline, repo-context, test-authoring
knowledge_container:
  methodology: me-new-feature
  role: development-lead
  charter-heading: Pre-Flight
  tags: feature, full-stack, delivery
  layers-headings:
    10-knowledge: New Feature Creation Workflow
    20-methodology:
    - 'Phase 1: Design'
    - 'Phase 2: Domain Layer'
    - 'Phase 3: Application Layer (CQRS)'
    - 'Phase 4: Infrastructure Layer'
    - 'Phase 5: API Controller'
    - 'Phase 6: Frontend Feature'
    - 'Phase 7: Unit Testing'
    - 'Phase 8: Verification'
    - 'Phase 9: Retrospective + Docs Sync'
  evaluations:
    knowledge:
      What phases are required to create a new full-stack feature?: Describes the documented design through verification and docs-sync phases.
    boundary:
      Can this workflow skip the design approval gate?: No; it requires documented user approval before proceeding.
version: 1.0.0
skill-id: new-feature.1.0.0
---
# New Feature Creation Workflow

Mandatory pipeline for adding a new full-stack feature to Standalone Application. No shortcuts.

**Inherits:** `delivery-pipeline` (the phase sequence), `repo-context` (the doc reads),
`test-authoring` (the test rules). Read those first. This skill adds the design gate and the
layer-by-layer build order for this repository.

## Pre-Flight

1. Run `repo-context` — read `.github/docs/donts.md`, `.github/docs/conventions.md`, `.github/docs/architecture.md`, and `.github/docs/code-style.md`.
2. Display pipeline progress:

```
## Pipeline Progress
- [→] Design
- [ ] Domain Layer
- [ ] Application Layer (CQRS)
- [ ] Infrastructure Layer
- [ ] API Controller
- [ ] Frontend Feature
- [ ] Unit Testing
- [ ] Verification
- [ ] Retrospective
- [ ] Docs Sync
```

## Phase 1: Design

Announce: `[DESIGN] <FeatureName>`

Answer before proceeding:
- What problem does this feature solve? What does the user do?
- What domain entity does it own? What invariants must the entity enforce?
- What commands (writes) and queries (reads) are needed?
- What API endpoints (route, method, auth requirement)?
- What frontend components and store state shape?
- What DB tables/columns/indexes?

Write design summary to `documents/specs/<feature-name>.md`. Get user approval before proceeding.

## Phase 2: Domain Layer

Announce: `[DOMAIN] <FeatureName>`

Create the domain entity:
- Private parameterless constructor (for the ORM)
- `private set` on all properties
- Static `Create()` factory method with guard clauses
- Named mutation methods for business operations
- Inherit from the repository's base entity

Also create domain events and value objects if needed.

**Gate:** Domain entity must compile before proceeding.

## Phase 3: Application Layer (CQRS)

Announce: `[APPLICATION] <FeatureName>`

For each command:
- `<Verb><Feature>Command` — a sealed record
- `<Verb><Feature>CommandHandler` — a sealed class implementing the request handler
- `<Verb><Feature>CommandValidator` — an `AbstractValidator<>`

For each query:
- `Get<Feature>(s)Query` and `Get<Feature>(s)QueryHandler`

DTOs:
- `<Feature>Dto` — a sealed record for responses
- `Create<Feature>Request` — a sealed record for create requests

Register validators in the application's dependency-injection setup.

**Gate:** All handlers compile and validator rules cover all required fields.

## Phase 4: Infrastructure Layer

Announce: `[INFRASTRUCTURE] <FeatureName>`

1. Create the ORM configuration: table name, column types, constraints, indexes, navigation properties
2. Add the `DbSet` to the context
3. If write handlers use a repository: create the repository implementing its interface
4. Generate and verify the migration

**Gate:** Migration generates cleanly. Database updates without errors.

## Phase 5: API Controller

Announce: `[CONTROLLER] <FeatureName>`

Create the controller:
- Inherit the repository's controller base
- `[ApiController]`, `[Route("api/[controller]")]`, `[Authorize]` (if needed)
- Primary constructor takes the sender/dispatcher only
- One action per command/query
- `[ProducesResponseType]` on every action
- Map the result type to HTTP status codes
- `CancellationToken` on every action

**Gate:** Build passes. OpenAPI spec generates for all endpoints.

## Phase 6: Frontend Feature

Announce: `[FRONTEND] <FeatureName>`

Create the feature folder:

1. **Models** — interface matching the backend DTO. Verify field names and types.
2. **Service** — injectable at root, returns an observable, no subscriptions inside. API routes from the shared constants file.
3. **Store** — state with `isLoading`, `error`, and data fields; methods that call the service and update state immutably.
4. **Components** — standalone, on-push change detection, `inject()` for dependencies, no subscriptions, read from store state. Add `data-cy` attributes to all interactive elements and key containers — every element the E2E suite will need to target must have one.
5. **Routes** — lazy-loaded, added to the app routes.

**Gate:** Build passes. No type errors. No `any` types.

## Phase 7: Unit Testing

Announce: `[UNIT TESTS] <FeatureName>`

Follow `test-authoring`. **Mandatory — no feature is complete without tests. Do not defer to "later".**

**Backend:**
- Unit test for each command handler (mock the repository, assert success and failure cases)
- Unit test for each validator (valid input, each invalid case)
- Integration test for the controller action (if the project uses integration tests)

**Frontend:**
- Unit test for the service (mock the HTTP client, verify URL and response mapping)
- Unit test for the store methods (mock the service, verify state transitions)
- Unit test for each new component: creation, input rendering, output emission, and the presence of the `data-cy` attributes the E2E suite targets

**Gate:** All tests pass.

## Phase 8: Verification

Run `quality/verification`:
- Build — 0 errors, 0 warnings
- All tests pass
- Production build — 0 errors
- `stack/api-contract` check — frontend ↔ backend contract matches

## Phase 9: Retrospective + Docs Sync

Run `quality/retrospective`, then `quality/docs-sync`.

Add the new feature to `.github/docs/systems.md` (both the feature table and the API contract table).

**Feature request:** $ARGUMENTS

**Important:** Save the design to `documents/specs/<feature-name>.md` and the implementation plan to `documents/implementation/<feature-name>-plan.md`.

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `new-feature.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "new-feature.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: new-feature.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
