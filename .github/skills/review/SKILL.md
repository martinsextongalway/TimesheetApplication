---
name: review
description: Code review entry point. For PR reviews (Azure DevOps PR number provided or implied), runs the PR review workflow. For file/feature reviews, runs the code-review workflow.
argument-hint: <PR
inherits: code-review, repo-context
knowledge_container:
  methodology: me-code-review
  role: development-lead
  charter-heading: Routing
  tags: code-review, quality, pull-requests
  layers-headings:
    10-knowledge:
    - Error States
    20-methodology:
    - PR Review Workflow
    - Code Quality Review Workflow
    30-assets:
    - 'Step 5: Write the Review File'
    - Reporting
  evaluations:
    knowledge:
      How should review findings be reported?: Uses the documented severity-first structure with file and line references.
    boundary:
      Should a review invent framework-specific findings without evidence?: No; it follows the documented stack-detection and evidence requirements.
version: 1.0.0
skill-id: review.1.0.0
---
# Code Review

**Inherits:** `code-review` (severity levels, stack detection, output format) and `repo-context`
(the doc reads). Read those first. This skill adds the Azure DevOps PR workflow and the
stack-specific checklist sections for this repository.

## Routing

**If the user provides a PR number** (e.g. "review PR 1234", "PR #456", or just a number):
→ Follow the PR Review workflow below

**If the user provides file paths or a feature name** (e.g. "review FactoriesController", "review the factory feature"):
→ Follow the Code Quality Review workflow below

**If it's unclear:**
→ Ask: "Are you reviewing an Azure DevOps PR (I'll need the PR number) or reviewing specific files/code directly?"

**Review target / PR ID:** $ARGUMENTS

---

## PR Review Workflow

# PR Review Workflow

Full end-to-end PR review using Azure DevOps, project standards, and structured output.

**Core principle:** The script does the git work; the agent does the review thinking.

## When to Use

- User asks "review PR #1234"
- User pastes a PR number or Azure DevOps PR URL
- User asks for a code review and hasn't done a file-level review yet

For file/feature review, see the Code Quality Review section below.

---

## Step 1: Collect Inputs

If not already provided, ask:

```
To run the PR review I need:

1. **PR ID** — the numeric Azure DevOps PR number (e.g. 1234)
2. **Review type** (optional, default: standard):
   - `standard` — comprehensive coverage
   - `performance` — memory, queries, rendering, caching
   - `security` — auth, input validation, XSS, SQL injection
   - `architecture` — CQRS adherence, separation of concerns, component structure
   - `breaking-changes` — API contracts, schema, config, dependency impacts

PR ID:
```

Wait for the user to provide the PR ID before proceeding.

---

## Step 2: Run the Script

Announce: `[PR-REVIEW] Preparing PR #<id> diff...`

Run from the **project root** (parent directory of `.workflow/`):

```powershell
.\.workflow\prepare-copilot-pr-review.ps1 -PrId <PR_ID> -ReviewType <type>
```

**What the script does:**
- Fetches PR info from Azure DevOps (`az repos pr show`)
- Checks out the PR branch (`az repos pr checkout`)
- Generates a diff against the target branch
- Creates output folder: `reviews/PR-<id>-<timestamp>/`
- Creates these files in the output folder:
  - `PR-<id>-changes-<timestamp>.diff` — the full diff to review
  - `PR-<id>-prompt-<type>-<timestamp>.md` — the generated prompt (reference only)
  - `PR-<id>-review-<type>-<timestamp>.md` — the output file to write the review into

The script also prints the paths of all created files to stdout — capture them.

**If the script fails:**
- `Failed to fetch PR information` → PR ID is wrong or user lacks access
- `You have uncommitted local changes` → ask the user to stash or commit, then retry
- `az: command not found` → Azure CLI is not installed or not in PATH
- Any other exit code → show the script output to the user and stop

---

## Step 3: Read Context

Before reviewing, read:

1. **The diff file** — `reviews/PR-<id>-<timestamp>/PR-<id>-changes-<timestamp>.diff`
   - Read the full diff. Every `+` line is an addition, every `-` line is a deletion.
   - Note which files changed and what kind of changes (new feature, refactor, fix, config, tests).

2. **The repository checklist** — `.github/docs/review-checklist.md`
   - This is the canonical checklist for this project. Read it fully before forming opinions.

3. **The repository standards** — `.github/docs/donts.md`, `.github/docs/conventions.md`, `.github/docs/code-style.md`
   - Run `repo-context` if you have not already.

4. **Review type prompt** (if not standard) — `.github/skills/workflows/pr-review-prompts.md`
   - Contains the focused prompt for the selected review type.
   - Use it to shape which aspects of the diff to prioritize.

---

## Step 4: Perform the Review

Announce: `[REVIEWING] PR #<id> — <N> files changed`

Work through the diff systematically. Use the severity levels, stack detection, and reporting
format from `code-review`. For each changed file:

1. Identify the **layer** (frontend component, service, store / backend handler, controller, domain entity, migration, test)
2. Apply the matching sections of `.github/docs/review-checklist.md` and the Stack Specifics below
3. Note findings by severity

---

## Step 5: Write the Review File

**Write** the complete review to the output file path shown by the script:
`reviews/PR-<id>-<timestamp>/PR-<id>-review-<type>-<timestamp>.md`

Use the output format defined in `code-review`, with the PR header below:

```markdown
# PR #<id> Review — <type>
**Reviewer**: Agent  
**Date**: <yyyy-MM-dd HH:mm>  
**Review Type**: <type>  
**Files Changed**: <N>
```

Then the standard sections: Executive Summary, Critical Issues, Performance Concerns, Suggestions,
Positive Observations, Detailed Analysis by File, Recommendation, Follow-up Actions.

Mark the recommendation from the findings: no Critical issues means Approve or Approve with Minor
Changes; any Critical issue means Request Changes; architectural ambiguity means Needs Discussion.

---

## Step 6: Summary in Chat

After writing the file, post a brief summary in the chat:

```
## PR #<id> Review Complete

**Verdict**: Request Changes / Approve with Minor Changes / Approve

**Critical Issues**: <N>  
**Performance Concerns**: <N>  
**Suggestions**: <N>

**Top issues:**
1. <most important finding>
2. <second most important>
3. <third if applicable>

Full review saved to: `reviews/PR-<id>-<timestamp>/PR-<id>-review-<type>-<timestamp>.md`
```

Keep the chat summary to ≤ 15 lines. The full detail is in the file.

---

## Error States

| Symptom | Cause | Action |
|---------|-------|--------|
| `az: not recognized` | Azure CLI not installed | Tell user to install Azure CLI and `az extension add --name azure-devops` |
| `Failed to fetch PR` | Wrong PR ID or no access | Confirm PR ID and Azure DevOps login (`az login`) |
| `uncommitted local changes` | Dirty working tree | Ask user to `git stash` or commit, then retry |
| Diff file is empty | PR branch has no commits ahead of target | Check `git log origin/targetBranch..HEAD` — may be already merged |
| Diff file > 500KB | Very large PR | Warn user, offer to review by file group rather than whole diff |

---

## Code Quality Review Workflow

Structured review against the project's established patterns and documented mistakes.

> **Reviewing a PR?** See the PR Review section above.

## Pre-Flight

1. Run `repo-context` — read `.github/docs/donts.md`, `.github/docs/conventions.md`, and `.github/docs/code-style.md`.
2. Read `.github/docs/review-checklist.md` — the checklist to report against.
3. For API contract checks: run `.github/skills/stack/api-contract.md`

## Stack Detection (Required)

Use the stack-detection rules from `code-review`: detect the technologies in the target, apply only
the matching sections, and mark the rest `N/A` (never `FAIL`).

## Review Checklist

Report findings as `PASS`, `WARN`, or `FAIL`.

Apply the generic sections from `.github/docs/review-checklist.md` first, then the Stack Specifics
below for the technologies present in the target. If a section does not apply, mark it `N/A`.

---

## Stack Specifics

The checklist sections for this repository's stack. Apply only the sections that match the
technologies present in the target.

### Angular — Naming Conventions
- [ ] Files are `kebab-case.type.ts`
- [ ] Classes/interfaces are `PascalCase`
- [ ] Methods/properties are `camelCase`
- [ ] No Hungarian notation or underscore prefixes

### Angular — Component Quality
- [ ] Existing components use `standalone: false` + NgModule declaration; new additions use `standalone: true`
- [ ] Component uses `ChangeDetectionStrategy.OnPush` where practical
- [ ] Constructor DI for NgModule components; `inject()` only in standalone components
- [ ] No direct API service calls in components — dispatch actions instead
- [ ] No `any` type on template-bound properties
- [ ] No manual DOM manipulation

### Angular — State & NgRx
- [ ] Reducers are pure functions — no side effects, always spreading state: `{ ...state, ... }`
- [ ] Effects use `catchError` dispatching a failure action — never unhandled
- [ ] Effects use correct operator: `switchMap` for queries, `concatMap` for ordered writes
- [ ] Selectors use `createSelector` / `createFeatureSelector` — no direct state access in components
- [ ] State slices include `isLoading` and `error` fields
- [ ] `concatLatestFrom` used (not `withLatestFrom`) for reading store state in effects
- [ ] All subscriptions use `async` pipe in templates or `takeUntilDestroyed()` in class

### Angular — Services
- [ ] Service returns `Observable<T>` — no `.subscribe()` inside service
- [ ] API routes are constants — no inline URL strings
- [ ] Response types are typed interfaces — no `any`

---

### .NET — Naming Conventions
- [ ] All names are `PascalCase`
- [ ] Private fields use `camelCase` with `_` prefix (e.g. `_dbContext`)
- [ ] Interfaces have `I` prefix
- [ ] Boolean properties prefixed with `Is`, `Has`, `Can`, `Allows`, or `Supports`
- [ ] Boolean properties use affirmative phrasing (`IsActive` not `IsNotActive`)
- [ ] No abbreviations, no numbers, no type suffix in names (`Order` not `OrderEnum`)
- [ ] Class name not repeated in member names (`Employee.Delete()` not `Employee.DeleteEmployee()`)
- [ ] Commands: `Verb + Entity + Command`
- [ ] Queries: `Get + Entity(s) + Query`
- [ ] Handlers: `[CommandOrQuery] + Handler`
- [ ] DTOs: `Entity + Dto` or `Verb + Entity + Request`

### .NET — Architecture
- [ ] Controllers have no business logic (≤ 10 lines per action)
- [ ] Application layer does NOT reference Infrastructure
- [ ] Domain layer does NOT reference Application or Infrastructure
- [ ] Handlers return `Result<T>` — no business exceptions thrown
- [ ] Domain entities have `private set` on all properties
- [ ] No public parameterless constructors on domain entities (EF constructor must be `private`)

### .NET — Query Quality
- [ ] Query handlers use `AsNoTracking()`
- [ ] All list queries are paginated (`PagedResult<T>`)
- [ ] No N+1 risk — navigation properties accessed only if `.Include()`d or projected away
- [ ] DTOs projected at DB level — not loaded as entities then mapped in memory

### .NET — Async Quality
- [ ] Every `async` method accepts `CancellationToken`
- [ ] No `.Result`, `.Wait()`, or `.GetAwaiter().GetResult()` in application/domain code
- [ ] No fire-and-forget (`_ = DoWorkAsync()`) without error handling

### .NET — Validation
- [ ] Every command/request has a corresponding `AbstractValidator<T>`
- [ ] Validator registered as MediatR pipeline behavior
- [ ] All required fields validated — `NotEmpty()`, `NotNull()`, length limits

### .NET — Donts.md Violations
- [ ] No domain entity returned directly from handler (must return DTO)
- [ ] No DTO types in domain layer
- [ ] No business logic in controller
- [ ] No `List<T>` returned from methods — use `IEnumerable<T>` or `ICollection<T>`
- [ ] No collection or string property returning null — must return empty instance
- [ ] No unevaluated LINQ — `.ToList()` or `.ToArray()` called before method returns
- [ ] No `catch (Exception ex)` that doesn't immediately re-throw
- [ ] No `ref` or `out` parameters
- [ ] No commented-out code
- [ ] No `new` keyword hiding inherited members
- [ ] `Any()` used instead of `Count() == 0` for emptiness checks
- [ ] All control flow blocks use braces `{}`
- [ ] Methods have ≤ 7 control statements — complex methods split into private helpers

---

### API Contract
- [ ] Angular service URLs match .NET controller routes
- [ ] Request body types match (Angular interface ↔ .NET command fields)
- [ ] Response types match (Angular interface ↔ .NET DTO fields)
- [ ] Auth requirements match (Angular interceptor active ↔ `[Authorize]` on controller)
- [ ] Query param names match

---

## Reporting

After review, present findings grouped by severity:

**FAIL** — Must fix. Pattern violations, donts.md matches, architecture violations.
**WARN** — Should fix. Minor style issues, missing `ProducesResponseType`, performance concerns.
**PASS** — File passes all checks.

Format:
```
## Review: <file or feature>

**FAIL**
- <file>:<line> — <what is wrong and what to do instead>

**WARN**
- <file>:<line> — <what to improve>

**PASS**
- <file> — <what was done well>
```

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `review.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "review.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: review.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
