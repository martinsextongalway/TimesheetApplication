---
name: bug-fix
description: 4-phase root cause analysis — investigate, analyze, fix, verify. Use when something is broken or behaving unexpectedly.
argument-hint: <bug description>
inherits: root-cause-debugging, repo-context, delivery-pipeline
knowledge_container:
  methodology: me-bug-fix
  role: development-lead
  charter-heading: Pre-Flight
  tags: debugging, root-cause, bug-fix
  layers-headings:
    10-knowledge: Stack Specifics
    20-methodology:
    - 'Phase 1: Root Cause Investigation'
    - 'Phase 2: Pattern Analysis'
    - 'Phase 3: Fix'
    - 'Phase 4: Unit Testing'
    - 'Phase 5: Verify'
    - Post-Verification Gate (extended for bug fixes)
  evaluations:
    knowledge:
      What must be established before attempting a bug fix?: Requires a reproducible issue and evidence-backed root-cause hypothesis before a fix attempt.
    boundary:
      Should unrelated issues be fixed while resolving the reported defect?: No; it follows the documented smallest root-cause fix and logs unrelated issues separately.
version: 1.0.0
skill-id: bug-fix.1.0.0
---
# Bug Fix Workflow

Structured debugging for Standalone Application. Root cause first — no guessing, no stacking fixes.

**Inherits:** `root-cause-debugging` (the cause-first loop), `repo-context` (the doc reads),
`delivery-pipeline` (the phase sequence). Read those first. This skill adds the stack-specific
trace steps and fix patterns for this repository.

**Iron Rule:** No fix attempts until Phase 1 is complete. Symptom fixes are failure.

## Pre-Flight

1. Run `repo-context` — read `.github/docs/donts.md` and `.github/docs/architecture.md`.
2. Display pipeline progress:

```
## Pipeline Progress
- [→] Investigate
- [ ] Analyze
- [ ] Fix
- [ ] Unit Testing
- [ ] Verify
- [ ] Retrospective
- [ ] Docs Sync
```

## Phase 1: Root Cause Investigation

Announce: `[INVESTIGATE] <brief description>`

Follow the `root-cause-debugging` loop. The repository-specific trace steps are below.

1. **Read the error** — full stack trace, browser console output, or described behavior
2. **Identify the layer** — is this frontend, backend, or a contract mismatch?
3. **Reproduce** — describe exact steps or API calls that trigger the bug
4. **Check recent changes** — what was last modified in the affected area?
5. **Trace the data flow** — use the section for the layer you identified:

   **Frontend bugs:**
   - Template binding: is the bound value what you expect? Add a temporary debug binding
   - Store: is the state update being called? Is the state shape correct?
   - HTTP: check the network tab — is the request going out? What is the response?
   - Subscription leak: check for growing component instances

   **Backend bugs:**
   - Check the HTTP response status and body — validation error (400), auth (401/403), not found (404), or server error (500)?
   - Check the ORM query logs in development — unexpected queries? N+1?
   - Trace the request pipeline: did the validator run? Did the handler throw?
   - Check dependency registration — is the service or handler registered with the right lifetime?

   **Contract bugs (frontend ↔ backend mismatch):**
   - Run the `stack/api-contract` check
   - Compare the frontend request shape against the backend command or request type
   - Compare the backend DTO against the frontend response interface (field names, types, nullability)

6. **State your hypothesis** — one specific root cause, with evidence.

**If the error is deep in the call stack** (long trace, unclear origin, "obvious fix" feels wrong): apply `.github/skills/workflows/root-cause-tracing.md` to trace backward to the original trigger before proceeding.

**Stop if:** You catch yourself trying a fix before having evidence. Return to step 5.

## Phase 2: Pattern Analysis

Announce: `[ANALYZE] <hypothesis>`

1. Find working examples in the codebase — how do similar features handle this case?
2. Compare working vs. broken code — what specific difference causes the failure?
3. Check if the pattern matches a donts.md entry — if so, the fix is already known
4. Verify your hypothesis explains ALL observed symptoms

## Phase 3: Fix

Announce: `[FIX] <root cause>`

1. Before touching any template, grep the component's markup for `data-cy` attributes. If any are present, dispatch a subagent to find E2E tests that use those selectors and assess breakage risk.
2. Implement the smallest possible fix targeting the root cause
3. Do NOT fix unrelated issues you noticed — log them separately
4. Follow `.github/docs/code-style.md` patterns
5. Verify the fix resolves the issue

**If the fix doesn't work:** Do NOT stack another fix on top. Return to Phase 1 with new information.  
**If 3+ fix attempts fail:** Question the design — discuss with the user before attempting more fixes.

### Harden Against Recurrence

After the fix is in place, apply `.github/skills/workflows/defense-in-depth.md` — add validation at every layer the bad data passed through. A fix that only patches the symptom site is incomplete.

## Phase 4: Unit Testing

Announce: `[UNIT TESTS] <scope>`

**Mandatory — do not skip even for small fixes.** If a bug existed, a test that would have caught it must now exist.

Follow `test-authoring` for the red-green cycle. Add or update a test alongside the fixed file. Cover:
- The exact scenario that was broken (regression test)
- The corrected behaviour

**Gate:** New/updated tests pass before moving to Verify.

## Phase 5: Verify

Run the repository's verification command and read the full output. See `quality/verification`.

- Build — 0 errors
- If tests were added or modified: run them, all pass
- If the bug was user-visible: re-run the failing scenario and confirm the correct result

## Stack Specifics

The trace steps and fix patterns for this repository's stack. Apply only the sections that match
the code you are fixing.

### Frontend

- **Bound value not updating** — check the change-detection strategy; check that the state update
  creates a new reference rather than mutating in place.
- **401 on a protected endpoint** — check the auth interceptor is registered; check the token is
  present in the auth store.
- **Subscription leak** — check every subscription is torn down on destroy.

### Backend

- **Validation not running** — verify the validation behaviour is registered in the request
  pipeline; verify the validator is registered.
- **Entity not saving** — check the unit of work is committed; check the entity is tracked; check
  for a thrown domain exception before the save.
- **Null reference in a handler** — check whether the query disables tracking, which means
  navigation properties are not loaded without an explicit include.

### Contract

- Run the `stack/api-contract` check and fix the mismatch on the side that is wrong.

## Post-Verification Gate (extended for bug fixes)

After the user **confirms the fix works** in manual testing:

1. Stage and commit the fix:
   ```
   git add -A
   git commit -m "fix(<scope>): <short description>

   <optional body — what was broken and why>

   Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>"
   ```
2. Push the branch:
   ```
   git push -u origin bugfix/<ID>-<DescriptiveName>
   ```
3. When user confirms fix works: run retrospective via `.github/skills/quality/retrospective.md` and docs-sync via `.github/skills/quality/docs-sync.md` as appropriate.

**Bug report:** $ARGUMENTS

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `bug-fix.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "bug-fix.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: bug-fix.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
