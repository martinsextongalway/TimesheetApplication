---
name: problem-investigation
description: Production incident investigation through developer-steered code analysis. Handles both technical reports (stack traces, error codes) and UI/behavioral reports. Fact-check gates enforce developer confirmation before every major direction change. Ends with a structured investigation report — root cause, fix, or pointers.
knowledge_container:
  methodology: me-problem-investigation
  role: development-lead
  charter-heading: Pre-Flight
  tags: incident, investigation, root-cause
  layers-headings:
    10-knowledge:
    - Escalation Rules
    - Anti-Patterns to Avoid
    20-methodology:
    - 'Phase 1: Intake & Input Classification'
    - 'Phase 2: Scope Declaration (Developer-Steered)'
    - 'Phase 3: Hypothesis Formation + Gate 1'
    - 'Phase 4: Targeted Investigation'
    - 'Phase 5: Root Cause Tracing + Gate 2'
    - 'Phase 6: Investigation Report'
  evaluations:
    knowledge:
      What must happen before deeper investigation of a hypothesis?: Requires the documented
        developer confirmation gate.
    boundary:
      May this workflow implement a fix?: No; it ends with investigation reporting unless
        the developer explicitly instructs otherwise.
---

# Problem Investigation Workflow

Systematic analysis of production problems where local reproduction may be impossible. The developer's production knowledge is the primary steering mechanism. The agent reads code and tests hypotheses — the developer confirms or redirects at every gate.

**Iron Rules — this workflow:**
1. Every hypothesis must be confirmed by the developer before deeper investigation.
2. **Never quote code blocks to the developer.** Reference file paths and method names to explain reasoning — never paste code.
3. **Never implement a fix.** Investigation ends with a report and pointers. Only plan or write a fix if the developer explicitly instructs it.

## Pre-Flight

Orchestrator already ran donts-guard READ. Don't re-read donts.md.

Load if not already in context:
- `.github/docs/architecture.md` — service map and data flow paths
- `.github/docs/systems.md` — feature index (load specific domain file only if already narrowed to one feature)

Display pipeline progress:

```
## Pipeline Progress
- [→] Intake & Input Classification
- [ ] Scope Declaration (developer-steered)
- [ ] Hypothesis Formation + Gate 1
- [ ] Targeted Investigation
- [ ] Root Cause Tracing + Gate 2
- [ ] Investigation Report
```

---

## Phase 1: Intake & Input Classification

Announce: `[INTAKE] collecting problem description`

### Step 1 — Collect the Minimum Viable Description

Ask for all at once in a single block (do not ask one-by-one):

```
To start the investigation, please provide:

1. **Symptoms** — what does the user/system see? (error message, wrong data, missing UI, unexpected behavior)
2. **Stack trace or logs** — paste any available (partial is fine — skip if none)
3. **Affected scope** — which users, factories, or data entities are affected? All or a specific subset?
4. **When** — first occurrence, frequency, reproducible on every attempt or intermittent?
5. **Recent changes** — any deployments, config changes, or data imports around the time it started?
```

Do NOT proceed until at least item 1 is answered. Items 2–5 are optional but improve accuracy.

---

### Step 2 — Classify Input Type

**This determines the entire investigation strategy. Classify before doing anything else.**

Examine what was provided and assign one of two modes:

#### TECHNICAL input
Present when ANY of these exist:
- An exception type (e.g., `NullReferenceException`, `SqlException`, `HttpRequestException`)
- A stack trace (even partial)
- An HTTP status code in an error context (400, 401, 403, 404, 500…)
- An error code or error message from the system (e.g., `FN-1042`, `"Object reference not set…"`)
- A log line with a specific error payload

**Strategy:** Start at the error location and trace backward through the call chain to find the origin.

#### BEHAVIORAL input
Present when the description is purely about what the user *observed* — with no error signal:
- "The list is empty but it should have data"
- "The save button does nothing"
- "The page loads but the grid never shows"
- "A specific user can't access the feature"
- "After action X, the data is wrong"
- "The filter doesn't change the results"

**Strategy:** Start at the user action and trace forward through Angular → HTTP → Backend handler → Data layer to find where the expected behavior breaks.

#### MIXED input
Both a behavioral description AND some technical signal are present.
**Strategy:** Use the behavioral description to understand the user impact and the technical signal as the entry point. Start at the error location (technical path) but stay aware of the user-facing consequence when framing hypotheses.

---

Announce the classification:

```
**Input type detected:** <Technical / Behavioral / Mixed>
**Reason:** <one sentence explaining what signals were used>
**Investigation strategy:** <Trace backward from error / Trace forward from user action / Both>
```

Then parse:
- **Signal type**: exception, HTTP error, wrong data, missing data, silent failure, access denied, performance
- **Affected service**: which Traefik-routed service is implicated? (see architecture.md service map)
- **Layer hint**: frontend, backend, data, messaging, configuration

---

## Phase 2: Scope Declaration (Developer-Steered)

Announce: `[SCOPE] narrowing investigation area`

This phase exists because the developer knows the production configuration and which areas are active. The agent cannot efficiently search the entire codebase blind.

Present your initial service/layer read based on intake. **Tailor the questions to the input type.**

### If input is TECHNICAL

```
My initial read:
- **Entry point:** <exception type / HTTP status / error code>
- **Likely service:** <service name>
- **Likely layer:** <Backend handler / DB query / Messaging / Configuration>

Quick confirms:
A) Does the stack trace point to the right service — <X>?
B) Is this surfaced to the user or a silent/backend failure?
C) Production-only, or reproducible elsewhere?
```

### If input is BEHAVIORAL

```
My initial read:
- **User action:** <what triggers the problem>
- **Expected:** <what should happen>
- **Actual:** <what happens instead>
- **Likely area:** <Angular feature / service>

Quick confirms:
A) All users affected, or specific ones?
B) Tied to specific data (factory type, status, etc.)?
C) Any error in the browser console?
```

### If input is MIXED

Ask the behavioral confirms first (user impact), then the technical confirm (is the error location correct).

---

**Wait for the developer's response.** Record the declared scope:
- Primary service(s)
- Primary layer(s)
- Specific feature area (if given)
- Production-specific config hints (if given)
- Any additional behavioral or technical details from the response

---

## Phase 3: Hypothesis Formation + Gate 1

Announce: `[HYPOTHESIS] forming root cause hypothesis`

**The search strategy differs by input type.**

### Technical Mode — Search Strategy

1. Locate the error origin: search for the exception type, method name, or error code from the stack trace
2. Read the method/class where the error occurs
3. Trace one level up (what calls this?) to understand whether the error is at the origin or propagated
4. Check: is this a known donts.md pattern (N+1, missing `AsNoTracking`, `.Result` deadlock, swallowed exception, missing `CancellationToken`)?
5. Check: is the error conditional — does it happen only for specific input values or config states?

### Behavioral Mode — Search Strategy

Behavioral problems have no technical anchor, so start from the user-facing layer and trace inward:

1. **Identify the Angular entry point** — find the component or page handling the described action
2. **Trace the store interaction** — what action is dispatched? What effect handles it? What API is called?
3. **Find the API endpoint** — locate the controller action and handler
4. **Read the handler logic** — does it have conditions that could silently return empty or wrong data?
5. **Check the data query** — wrong filter? Missing `Include`? Incorrect projection?
6. **Check permissions/guards** — is there an authorization check that could silently exclude data?
7. **Check the Angular rendering** — is there a condition in the template that hides data (e.g., `*ngIf` on a loading flag that never resets)?

For behavioral problems, ask **one lightweight clarifying question** before forming hypotheses if a key piece is ambiguous:

```
**Quick clarification before I read the code:**
<One specific question, e.g.:
  "When the grid is empty — is there a loading spinner visible, or does it appear to have finished loading?"
  "Does this happen immediately on page load, or only after performing the filter action?"
  "Is the browser Network tab showing a request going out, or is no request made at all?">
```

This avoids reading in the wrong direction without costing much developer time.

---

Using the intake + declared scope + input-type strategy, form **at most 3 hypotheses**, ranked by likelihood. For each:
- **What:** one-sentence description of the potential root cause
- **Why:** what in the system behavior or configuration supports this
- **Location:** `<file path>` → `<class/method>` — describe what it does, do not quote code
- **Gaps:** what you cannot confirm without more information

### Gate 1 — Mandatory Developer Confirmation

**STOP. Do not investigate further until the developer responds.**

Present the hypotheses:

```
## Gate 1 — Hypothesis Review

Ranked by likelihood:

### Hypothesis 1 (Most Likely): <title>
**Cause:** <what could go wrong and why>
**Location:** `<file path>` → `<class/method>`
**Gap:** <one thing you can't confirm — e.g. "is X config value different in prod?">

### Hypothesis 2: <title>
...

### Hypothesis 3 (Least Likely): <title>
...

**Which of these fits? Or point me elsewhere — I'll adjust.**
```

Record the developer's response and discard the rejected hypotheses. Proceed only on the confirmed direction.

---

## Phase 4: Targeted Investigation

Announce: `[INVESTIGATE] <confirmed hypothesis>`

Deep-read the specific code path confirmed by the developer. Follow the path matching the input type.

**Output rule:** Do not quote code to the developer. Describe what you find — reference file and method names, explain the logic in plain language, never paste code snippets. The developer knows their codebase; your value is the analysis, not the listing.

---

### Technical Path — Trace Backward from Error

**Goal:** find where the error originates, not just where it surfaces.

1. Start at the method where the exception or error code is thrown
2. Read outward: who calls this? Is the error at the origin or re-thrown from a deeper call?
3. Check: MediatR pipeline — did a validator or behavior throw before the handler ran?
4. Check: EF Core query (N+1? missing `AsNoTracking`? wrong join? missing entity?)
5. Check: async patterns (`.Result`, `.Wait()`, fire-and-forget, missing `CancellationToken`)
6. Check: MassTransit consumer — is this a redelivered message hitting a non-idempotent consumer?
7. Check: any conditional logic gated on config or feature flags that differs in production
8. Check: DTO mapping — is a required field null because the mapping is missing or the source is null?

---

### Behavioral Path — Trace Forward from User Action

**Goal:** find where the expected behavior diverges from actual behavior in the execution chain.

#### Stage 1 — Angular Layer

1. Locate the component handling the described action (button click, page load, filter change, etc.)
2. Read the template: is there an `*ngIf`, `| async`, or loading-state condition that could hide data silently?
3. Read the component: what action is dispatched on the triggering event?
4. Check: is the action actually dispatched? (look for guard conditions before dispatch)

#### Stage 2 — NgRx Store Layer

5. Find the effect handling the dispatched action
6. Check: does `catchError` exist? If missing — an API error kills the effect stream silently
7. Check: does the success action patch state correctly? (wrong property name = data present in state but selector misses it)
8. Check: does the selector read from the correct state slice?

#### Stage 3 — HTTP / API Layer

9. Find the Angular service method making the HTTP call
10. Check: is the URL correct? (wrong path prefix, wrong query parameters, missing filter parameters)
11. Check: is the request body/params serialized correctly? (camelCase vs. snake_case, missing fields)

#### Stage 4 — Backend Handler Layer

12. Locate the .NET controller action and handler
13. Read the handler: is there a condition that returns empty or default when it shouldn't?
14. Check: EF Core query — does it filter correctly? Would it return empty for the affected data?
15. Check: authorization — is there a permission check that silently filters out data for certain users/roles?
16. Check: DTO projection — is a field mapped correctly or defaulted to null/empty?

#### Stage 5 — Data Layer

17. If the query looks correct in code, probe the data: ask one targeted question:

```
**Data hint (lightweight):**
Does the affected <entity> have <specific property> set to <value>?
I'm asking because the query filters on this property and an edge case exists for <condition>.
```

---

### Configuration Path (both modes)

If a config value is suspected at any point:

```
**Config check (lightweight):**
Could you confirm the value of `<specific setting>` in your production appsettings?
I'm asking because <reason — e.g., "the code path branches at this value and the problematic branch runs when it's set to X">.
```

One targeted value per question. Never ask for entire config files.

---

## Phase 5: Root Cause Tracing + Gate 2

Announce: `[ROOT CAUSE] tracing to origin`

Trace backwards from the identified code problem to find where it was introduced:

1. **When was this code last changed?** (search for related patterns or read file history if available)
2. **Is this a regression?** — worked before, then broke. Or has it always been broken?
3. **Is this a donts.md pattern?** — check against known anti-patterns explicitly

Match against common introduction points based on input type:

#### Technical Mode — Common Origins
| Origin Type | Evidence |
|---|---|
| Missing null/error guard | Code throws where a return or default should be used instead |
| Async anti-pattern | `.Result`, `.Wait()`, or fire-and-forget near the error |
| Missing registration or config | DI resolution null, or config value not set in production |
| Unhandled edge case | Exception only for specific data values not covered in tests |
| Integration contract drift | Two services evolved independently; one expects a field the other stopped sending |

#### Behavioral Mode — Common Origins
| Origin Type | Evidence |
|---|---|
| Silent effect failure | `catchError` missing — effect dies on first API error, feature stops working silently |
| Wrong state property | `patchState` or reducer sets a differently-named property; selector reads the old name |
| Template condition never resets | Loading flag stays `true` after error, hiding the content permanently |
| Query filter too strict | Handler filters exclude the affected records due to an unintended condition |
| Permission check too broad | Authorization policy excludes a valid role or user type |
| Missing data relationship | Query returns empty because a join or `Include` is missing for this data shape |
| Deployment artifact | Behavioral change started after a specific deployment — regression in logic |

### Gate 2 — Confirm Root Cause Before Closing

**STOP. Present the root cause finding and get developer confirmation before producing the report.**

```
## Gate 2 — Root Cause Confirmation

**Finding:** <clear statement of what is wrong>
**Location:** `<file path>` → `<class/method>`
**How it causes the symptom:**
  [Technical] Error occurs at <X> because <Y>. The call originates at <Z>.
  [Behavioral] User action triggers <X>. At step <Y>, the behavior diverges because <Z>.

**Confidence:** <High / Medium / Low>
  - High: evidence is definitive
  - Medium: points strongly here, but prod config or data not confirmed
  - Low: consistent with symptoms, but multiple paths remain open

**Does this match what you see in production?**
If yes, I'll produce the investigation report.
If no, tell me what's different — I'll revise.

*(A fix will only be planned or written if you explicitly ask for it.)*
```

---

## Phase 6: Investigation Report

Announce: `[REPORT] generating investigation report`

Produce **two separate comment blocks** regardless of confidence level — one for the business team and one for the developer. Both are always present.

---

### Block 1 — Business Team Comment

> **Audience:** non-technical stakeholders, product owners, business analysts.
> **Rules:** no code, no file paths, no stack traces, no technical jargon. Plain language only. Maximum ~10 lines. Focus on: what broke, why it broke, what the resolution is.

```markdown
## Business Summary

**Problem:** <One sentence describing what the user experienced — e.g. "The list was not displaying data after applying a filter.">

**Why it happened:** <Plain-language explanation of the root cause. Describe what went wrong in terms of system behavior, not code. E.g.: "A configuration value used in production differs from the one used during testing, causing the system to apply an overly strict filter that excluded all results." or "An update to one part of the system was not aligned with a related part, causing the feature to stop working for a specific set of users.">

**Resolution:** <What needs to happen to fix it. Plain language. E.g.: "The configuration needs to be corrected in the production environment." or "A code correction is needed to align the two parts of the system." or "No code change is needed — the affected data records need to be updated.">

**Status:** <Investigation complete — fix identified / Investigation complete — further verification needed / Under investigation>

**Confidence:** <High / Medium / Low>
```

---

### Block 2 — Developer Technical Report

> **Audience:** developers and technical leads.
> **Rules:** include file paths, class/method names, and the causal chain. Describe the fix as a pointer — what needs to change and where — but do not write code. No code blocks.

```markdown
## Technical Investigation Report

**Problem:** <one-sentence summary of the reported symptom>
**Input type:** <Technical / Behavioral / Mixed>
**Date investigated:** <today>
**Confidence:** <High / Medium / Low>

---

### Root Cause Analysis

#### Why It Happened
<Clear explanation of what code path, configuration, or data condition causes the symptom.>

#### Causal Chain
<!-- Technical mode: error propagation path -->
<!-- Behavioral mode: user-action → execution → divergence path -->
1. <step>
2. <step>
3. <step — where it breaks>

#### Where It Was Introduced
**File:** `<path/to/file>`
**Class / Method:** `<ClassName.MethodName()>`
**Nature:** <Code bug / Configuration gap / Data edge case / Integration mismatch / Silent failure / Unknown>

<If unknown or Low confidence, state what evidence was found and what remains uncertain.>

---

### Fix Pointer

> *Only include when confidence is High or Medium and a change is clearly needed. Describe what to change in plain language — do not write code. Implementation only happens if the developer explicitly asks.*

**Type:** <Code change / Configuration change / Data correction>

**What to change:**
<Plain-language description — e.g. "The query in `XHandler` needs to include the `Y` relationship" or "The `Z` config key is missing in production appsettings.">

**Files involved:**
- `<file path>` — <what needs to change, described in words>

**Risk:** <Low / Medium / High>

---

### Configuration / Data Action

> *Include when the fix involves production configuration or a data correction.*

<Specific config key to change, or data condition to correct. Keep it targeted.>

---

### Unresolved Questions

> *Include only when confidence is Medium or Low.*

<What could not be confirmed and why. Specific, not vague.>

---

### Next Steps for Developer

> *Always include. Even High-confidence reports should tell the developer what to verify.*

- [ ] <Specific action, e.g., "Confirm `MaxBatchSize` setting in production appsettings">
- [ ] <Specific action, e.g., "Open browser DevTools Network tab — check whether the API call is made and what it returns">
- [ ] <Specific action, e.g., "Check if affected records have `IsActive = false`">
- [ ] <Specific action, e.g., "Review the handler at `Batch.API/Handlers/ProcessBatchHandler.cs` line ~45">
- [ ] <If a fix is needed: ask Copilot to implement it via the bug-fix workflow>
```

---

### Writing Rules for Block 1

Apply these when filling in the Business Summary:

| Do | Don't |
|---|---|
| "The system applied a filter that excluded all results" | "The EF Core query had a missing `Include` on the navigation property" |
| "A recent update caused two parts of the system to fall out of sync" | "The DTO mapping was not updated after the handler response shape changed" |
| "The feature stopped working for users without the Admin role" | "The `[Authorize(Policy = "FactoryWrite")]` attribute excluded the Viewer role" |
| "A configuration value needs to be corrected in production" | "The `MaxPageSize` appsetting is set to 0 in prod" |
| "No code change needed — affected records need to be corrected" | "Run `UPDATE Factories SET IsActive = 1 WHERE FactoryTypeId = 3`" |

If the root cause is unknown (Low confidence), the Business Summary should say: *"The investigation identified [N] possible causes. Further verification is needed before a resolution can be confirmed."* — and list the possibilities in plain language.

---

## Escalation Rules

If after Gate 2 the root cause is still unclear, choose the appropriate path:

| Situation | Action |
|---|---|
| Multiple equally likely hypotheses remain | List all in the report with specific code evidence for each. Recommend which to investigate first and why. |
| Problem requires production log access you don't have | State exactly what log query or trace ID would resolve the ambiguity. |
| Problem requires production data inspection | State exactly which DB query would confirm or deny the hypothesis. |
| Problem is in a third-party dependency or infrastructure | Note the boundary and provide specific evidence pointing outside the codebase. |
| Developer says the hypothesis is wrong but can't say why | Return to Phase 2 — ask a fresh scope declaration question based on what was ruled out. |
| Behavioral: no Angular/backend code path explains the behavior | Ask the developer to open DevTools Network tab and report: was a request made? What was the response? |
| Behavioral: behavior is user-specific | Probe permissions — ask which role/permission the affected user has vs. a working user. |

---

## Anti-Patterns to Avoid

- **Skipping input type classification** — applying the technical path to a behavioral report means searching for an error that doesn't exist
- **For behavioral: starting at the backend** — always trace from the Angular layer inward; the problem may never reach the backend
- **Proposing a fix before Gate 2 is confirmed** — wastes developer time on a wrong direction
- **Quoting code blocks** — reference file and method names; never paste code. The developer knows their codebase.
- **Asking for entire config files** — ask for one specific value at a time
- **Asking more than one question at a time** — keep questions simple and direct; batch only the minimum viable set
- **Implementing a fix unprompted** — investigation ends with a report. Code changes only happen when explicitly instructed.
- **Vague conclusions** — "something in the backend might be wrong" is not an output. Specific evidence, specific file, specific hypothesis, always.
- **Ignoring donts.md patterns** — many production problems are repeats of known anti-patterns. Check explicitly.
- **For behavioral: assuming it's a data problem first** — rule out code and configuration before asking about data; data questions are harder for developers to answer quickly
