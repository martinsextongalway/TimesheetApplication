---
name: feature
description: Extend an existing feature with new functionality — impact analysis, design, implement, verify. Use when adding capabilities to something that already exists.
argument-hint: <feature description>
inherits: delivery-pipeline, repo-context, test-authoring
knowledge_container:
  methodology: me-feature-expansion
  role: development-lead
  charter-heading: Pre-Flight
  tags: feature, implementation, delivery
  layers-headings:
    10-knowledge: Feature Expansion Workflow
    20-methodology:
    - 'Phase 1: Impact Analysis'
    - 'Phase 2: Design'
    - 'Phase 3: Implement'
    - 'Phase 4: Unit Testing'
    - 'Phase 5: Test & Verify'
  evaluations:
    knowledge:
      What sequence does this workflow use to extend an existing feature?: Describes the documented impact, design, implementation, testing, and verification phases.
    boundary:
      Should a large change requiring new domain entities remain in this workflow?: No; it follows the documented escalation to the new-feature workflow.
version: 1.0.0
skill-id: feature.1.0.0
---
# Feature Expansion Workflow

For adding functionality to existing features. Lighter than new-system but still structured.

**Inherits:** `delivery-pipeline` (the phase sequence), `repo-context` (the doc reads),
`test-authoring` (the test rules). Read those first. This skill adds the impact-analysis detail
and the layer order for this repository.

## Pre-Flight

1. Run `repo-context` — read `.github/docs/donts.md`, `.github/docs/conventions.md`, and `.github/docs/architecture.md`.
2. Read the relevant domain file from `.github/docs/systems/` if it exists
3. Display pipeline progress:

```
## Pipeline Progress
- [→] Impact Analysis
- [ ] Design
- [ ] Implement
- [ ] Unit Testing
- [ ] Verify
- [ ] Retrospective
- [ ] Docs Sync
```

## Phase 1: Impact Analysis

Announce: `[IMPACT] <feature> on <FeatureName>`

1. **Scope the change** — what exactly is being added? New endpoint? New store method? New component? New DB column?
2. **Map affected files:**
   - Backend: domain entity, command/query handler, validator, DTO, controller, ORM config, migration
   - Frontend: model interface, service, store, component(s), route
3. **Check downstream effects:**
   - Does changing a DTO break the frontend interface?
   - Does adding a DB column require a migration?
   - Does a new endpoint require a new store method?
   - Does the change break existing API consumers (other features calling this API)?
4. **E2E selector impact** — grep the markup of every component you are modifying for `data-cy` attributes. If any are found:
   - Dispatch a subagent to search the E2E test suite for those selector values
   - List which E2E tests reference them and what they assert
   - Flag any test that would break if the element is moved, renamed, or removed
   - If breakage is unavoidable, update the selectors and note the E2E changes required
5. **Contract impact** — does this change the API contract? Run the `stack/api-contract` check first.

Present impact summary to user. Get approval before proceeding.

## Phase 2: Design

Announce: `[DESIGN] <feature>`

Keep it brief — this is an extension, not a new feature:
- What changes to existing endpoints (if any)?
- New endpoints? Request/response shape?
- New store state fields?
- New DB columns/indexes?
- Any migration needed?

If the feature is large enough to need new domain entities or a new route tree, escalate to `.github/skills/new-feature/SKILL.md` instead.

## Phase 3: Implement

Announce: `[IMPLEMENT] <feature>`

Order of changes:
1. **Domain first** — add properties or methods to the entity (with private setters and guard clauses)
2. **DTO** — add fields to existing DTOs or create new ones
3. **Command/Query** — add properties or create new command/query records
4. **Validator** — add/update validation rules
5. **Handler** — implement the change
6. **ORM config** — update column mappings if schema changed
7. **Migration** — generate and apply if schema changed
8. **Controller** — update action or add new action
9. **Frontend model** — sync the interface with the updated DTO
10. **Frontend service** — add/update the HTTP method
11. **Frontend store** — add/update the store method and state
12. **Frontend component** — expose new state/actions to the template

Follow `.github/docs/code-style.md` for all code.

## Phase 4: Unit Testing

Announce: `[UNIT TESTS] <feature>`

Follow `test-authoring`. Write tests before running build/verification. Tests must cover all new code paths.

- **Backend** — for each new component, add tests in the relevant test project. Cover the not-found path, the happy path, and the failure mapping. Mock the repository or service boundary.
- **Frontend** — for each new component, add a spec alongside it. Cover creation, input rendering, output emission on interaction, and the presence of the `data-cy` attributes the E2E suite targets.

## Phase 5: Test & Verify

Announce: `[VERIFY] <feature>`

1. Update existing tests for changed behavior
2. Run the repository's build and test commands — all pass
3. Run the `stack/api-contract` check — verify the frontend ↔ backend contract still matches
4. Manual browser test if frontend changed

Run retrospective and docs-sync via the quality skills when complete.

**Feature request:** $ARGUMENTS

**Important:** Save the design to `documents/specs/<feature-name>.md` and the implementation plan to `documents/implementation/<feature-name>-plan.md` if sized L/XL.

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `feature.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "feature.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: feature.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
