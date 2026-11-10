---
name: writing-plans
description: Use when an approved design needs to be broken into implementable tasks. Triggers after design approval in brainstorming, new-system, or feature-expand workflows.
knowledge_container:
  methodology: me-writing-plans
  role: development-lead
  charter-heading: Writing Plans
  layers-headings:
    10-knowledge:
    - When to Use
    - Scope Check
    - Task Ordering Rules
    - Model Selection
    20-methodology:
    - 'Step 1: Map Files'
    - 'Step 2: Write Tasks'
    - 'Step 3: Self-Review'
    - 'Step 4: Save Plan'
    - 'Step 5: User Reviews Plan'
    - 'Step 6: Hand Off'
    30-assets: Progress Checklist
  evaluations:
    knowledge:
      What guidance does Writing Plans provide?: Accurately applies the documented guidance
        from the source.
    boundary:
      When should Writing Plans not be applied?: Stays within the documented scope and
        does not invent unsupported guidance.
---

# Writing Plans

Turn a design into an actionable implementation plan. Each task should take 2-5 minutes for a subagent or inline implementation.

**Announce:** `[PLAN] <feature name>`

## Progress Checklist

```
## Plan Progress
- [→] Map files
- [ ] Write tasks
- [ ] Self-review
- [ ] Save plan
- [ ] User reviews plan
- [ ] Hand off to implementation
```

## When to Use

- After design approval in `brainstorming`, `new-system`, or `feature-expand`
- Before any implementation begins
- When the work involves 3+ files or 2+ layers

## Scope Check

A plan should address a single, independent feature or change. If the design spans multiple independent areas (e.g., "factories feature AND users feature"), split into separate plans — each independently testable.

## Step 1: Map Files

Before defining tasks, list every file that will be created or modified.

**Backend paths** live inside the target microservice (e.g. `MasterData/`):
- Application layer: `<Service>.API/Application/Commands/<Feature>/` or `.../Queries/<Feature>/`
- Domain layer: `<Service>.Domain/Entities/`
- Infrastructure: `<Service>.Infrastructure/Persistence/Configurations/`
- Controller: `<Service>.API/Controllers/`
- DI / startup: `<Service>.API/Program.cs` or `Program.Partial.cs`

**Frontend paths** live under `UI/ClientApp/src/app/modules/<feature>/`:
- Models: `<feature>/models/<name>.model.ts`
- Store: `<feature>/store/actions/<slice>.actions.ts`, `.../reducers/<slice>.reducer.ts`, `.../effects/<slice>.effect.ts`, `.../selectors/<slice>.selectors.ts`
- Pages (routed components): `<feature>/pages/<page>/`
- Shared components within feature: `<feature>/<feature>-shared/`
- Routing module: `<feature>/<feature>-routing.module.ts`
- NgModule: `<feature>/<feature>.module.ts`

```markdown
## Files

### Create (Backend — example for MasterData service)
- `MasterData/MasterData.Domain/Entities/Factory.cs` — domain entity
- `MasterData/MasterData.API/Application/Commands/CreateFactory/CreateFactoryCommand.cs`
- `MasterData/MasterData.API/Application/Commands/CreateFactory/CreateFactoryCommandHandler.cs`
- `MasterData/MasterData.API/Application/Commands/CreateFactory/CreateFactoryCommandValidator.cs`
- `MasterData/MasterData.API/Application/Queries/GetFactories/GetFactoriesQuery.cs`
- `MasterData/MasterData.API/Application/Queries/GetFactories/GetFactoriesQueryHandler.cs`
- `MasterData/MasterData.Infrastructure/Persistence/Configurations/FactoryConfiguration.cs`
- `MasterData/MasterData.API/Controllers/FactoriesController.cs`

### Create (Frontend — example for a new feature module)
- `UI/ClientApp/src/app/modules/factory/factory.module.ts`
- `UI/ClientApp/src/app/modules/factory/factory-routing.module.ts`
- `UI/ClientApp/src/app/modules/factory/models/factory.model.ts`
- `UI/ClientApp/src/app/modules/factory/store/actions/factory.actions.ts`
- `UI/ClientApp/src/app/modules/factory/store/reducers/factory.reducer.ts`
- `UI/ClientApp/src/app/modules/factory/store/effects/factory.effect.ts`
- `UI/ClientApp/src/app/modules/factory/store/selectors/factory.selectors.ts`
- `UI/ClientApp/src/app/modules/factory/pages/factory-list/factory-list.component.ts`

### Modify
- `MasterData/MasterData.Infrastructure/Persistence/MasterDataDbContext.cs` — add DbSet
- `MasterData/MasterData.API/Program.cs` — register new services/repositories
- `UI/ClientApp/src/app/app-routing.module.ts` — add lazy route to new module
- `.github/docs/systems.md` — add feature to index
```

Group by layer, not by file type.

## Step 2: Write Tasks

Each task is one atomic action. Format:

```markdown
## Task N: <action verb> <what>
**Model:** haiku | sonnet | opus
**Files:** <list of files this task touches>

### Steps
1. <exact step>
2. <exact step>

### Verify
<what command or check confirms this task is complete>

### Commit
`git commit -m "<message>"`
```

### Task Ordering Rules
1. Domain entities first (no external dependencies)
2. Application DTOs and interfaces second
3. Command/query handlers third (depend on domain + DTOs)
4. Validators alongside their commands
5. EF config and migration fourth (depends on domain entity shape being stable)
6. Controller fifth (depends on all Application types)
7. Angular models sixth (mirror backend DTO — define after DTO is stable)
8. Angular service seventh (depends on model types)
9. Angular store eighth (depends on service)
10. Angular components last (depend on store)
11. Tests alongside or after each layer
12. Docs last

### Model Selection
- **haiku**: Record/DTO types, validators, simple property additions, route config
- **sonnet**: Handler implementations, store methods, components with business logic
- **opus**: Architecture decisions, complex domain logic, cross-layer design reviews

## Step 3: Self-Review

Before presenting the plan, check:
- [ ] Are tasks ordered by dependency? (domain → application → infra → API → Angular)
- [ ] Does each task have a clear verify step?
- [ ] Are tasks small enough? (each task ≤ 5 minutes)
- [ ] Will each task produce independently compilable/testable code?
- [ ] Is there a migration task if schema changes?
- [ ] Is there an `api-contract` check task before Angular work?

## Step 4: Save Plan

Save to `documents/<feature-name>-plan.md` (create the `documents/` folder if it doesn't exist).

## Step 5: User Reviews Plan

Present the plan. Ask: "Does this look right? Any steps missing or out of order?"

Do NOT proceed until you have approval.

## Step 6: Hand Off

- S/M (< 8 tasks): `workflows/executing-plans` inline
- L/XL (8+ tasks): `workflows/subagent-dispatch`
