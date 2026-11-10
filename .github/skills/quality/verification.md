---
name: verification
description: Use when about to claim work is complete, fixed, passing, or ready — before committing, creating PRs, or moving to the next task. Requires running verification commands and confirming output before making any success claims.
knowledge_container:
  methodology: me-verification
  role: development-lead
  charter-heading: Verification Before Completion
  layers-headings:
    10-knowledge:
    - The Iron Law
    - The Gate
    - Common Verification Failures
    - Regression Test Red-Green Cycle
    - Agent Delegation Verification
    - Red Flags — STOP Immediately
    - Rationalization Prevention
    - When To Apply
    - New Full-Stack Feature
    - Bug Fix
    - Feature Expansion
    - Reporting Format
    - The Bottom Line
    20-methodology: Code Review
    30-assets: Verification Checklist by Task Type
  evaluations:
    knowledge:
      What guidance does Verification Before Completion provide?: Accurately applies
        the documented guidance from the source.
    boundary:
      When should Verification Before Completion not be applied?: Stays within the documented
        scope and does not invent unsupported guidance.
---

# Verification Before Completion

Claiming work is complete without verification is dishonesty, not efficiency.

**Core principle:** Evidence before claims, always.

**Violating the letter of this rule is violating the spirit of this rule.**

## The Iron Law

```
NO COMPLETION CLAIMS WITHOUT FRESH VERIFICATION EVIDENCE
```

If you haven't run the verification in this session, you cannot claim it passes.

## The Gate

Before claiming ANY status or expressing ANY satisfaction:

1. **IDENTIFY** — What specific command or check proves this claim?
2. **RUN** — Execute the full check (fresh, complete — not a cached or partial result)
3. **READ** — Full output, check exit codes, count failures
4. **VERIFY** — Does the output actually confirm the claim?
   - If NO → state actual status with evidence
   - If YES → state claim WITH evidence
5. **ONLY THEN** — Make the claim

**Skip any step = lying, not verifying.**

This gate applies before saying any of these (or anything similar):
- "Done", "Complete", "Fixed", "Ready", "Working"
- "This should work", "That should fix it"
- "All tests pass", "No issues"
- "Great!", "Perfect!", any expression of satisfaction about work state

## Common Verification Failures

| Claim | What Actually Proves It | NOT Sufficient |
|-------|------------------------|----------------|
| Tests pass | Test command output: 0 failures | Previous run, "should pass", "looks correct" |
| Build succeeds | Build command: exit 0 | Linter passing, "logs look good" |
| Bug fixed | Original symptom tested and passes | Code changed, assumed fixed |
| Regression test works | Red-green cycle verified | Test passes once (see below) |
| Agent completed task | VCS diff shows correct changes | Agent reports "success" |
| Requirements met | Line-by-line spec checklist | Tests passing (tests ≠ requirements) |
| No regressions | Dependent systems checked | Changed system works in isolation |

### Regression Test Red-Green Cycle

When writing a test that catches a bug:

```
1. Write the test
2. Run it → MUST PASS (fix is in place)
3. Revert the fix
4. Run it → MUST FAIL (proves test catches the bug)
5. Restore the fix
6. Run it → MUST PASS (proves fix addresses it)
```

If you skip steps 3-4, you don't know if the test actually catches anything.

### Agent Delegation Verification

When a subagent reports DONE:

```
1. Read the VCS diff — what actually changed?
2. Verify changes match the task spec
3. Check for systematic errors (wrong naming, missing layer separation, bad patterns)
4. Run the task's verification step yourself
5. THEN accept the completion
```

Never trust an agent's self-report. Verify independently.

## Red Flags — STOP Immediately

If you catch yourself doing any of these, **stop and go back to step 1 of the gate**:

- Using confidence language: "should", "probably", "seems like", "I think"
- Expressing satisfaction before verification: "Great!", "Perfect!", "That should do it!"
- About to commit, push, or create a PR without running verification
- Trusting a subagent's report without reading the diff
- Relying on partial verification and extrapolating to the whole
- Skipping checks because the change was "small"
- Checking one thing and extrapolating to everything
- Thinking "just this once" or "I'm confident enough"
- ANY wording implying success without having run verification

## Rationalization Prevention

| Excuse | Reality |
|--------|---------|
| "Should work now" | RUN the verification |
| "I'm confident" | Confidence ≠ evidence |
| "Just this once" | No exceptions |
| "Linter passed" | Linter ≠ compiler ≠ tests ≠ requirements |
| "Agent said success" | Verify independently |
| "The change was trivial" | Trivial changes break things too |
| "Partial check is enough" | Partial proves nothing about the whole |
| "Different wording so rule doesn't apply" | Spirit over letter. Always. |
| "I already checked earlier" | Earlier ≠ now. Run it fresh. |

## When To Apply

**ALWAYS before:**
- Any claim of completion, success, or correctness
- Any expression of satisfaction about work state
- Committing, PR creation, task completion
- Moving to the next task in a plan
- Accepting subagent work
- Running retrospective (verify first, reflect second)

## Verification Checklist by Task Type

### New Full-Stack Feature
- [ ] All files listed in the plan exist
- [ ] `dotnet build` — 0 errors, 0 warnings
- [ ] `ng build --configuration production` — 0 errors, 0 TypeScript errors
- [ ] Domain entity has `private set` on all properties and a `private` EF constructor
- [ ] All commands/queries have a registered `AbstractValidator<T>`
- [ ] ValidationBehavior is registered as a MediatR pipeline behavior
- [ ] Controller actions return `Result<T>` mapped to HTTP status codes
- [ ] Controller actions have `[ProducesResponseType]` attributes
- [ ] `AsNoTracking()` on all query handlers
- [ ] All list endpoints paginated (`PagedResult<T>`)
- [ ] EF migration generated and applied
- [ ] Angular model interface matches .NET DTO (run `stack/api-contract` check)
- [ ] Angular components use `ChangeDetectionStrategy.OnPush`
- [ ] Store state includes `isLoading` and `error` fields
- [ ] All subscriptions use `takeUntilDestroyed()` or `async` pipe
- [ ] Tests exist and cover core logic (if applicable)
- [ ] `dotnet test` — all pass
- [ ] `ng test --watch=false` — all pass
- [ ] architecture.md updated
- [ ] systems.md index + API contract table updated

### Bug Fix
- [ ] Root cause identified and documented
- [ ] Fix targets the root cause (not a symptom)
- [ ] Original bug scenario no longer reproduces
- [ ] Regression test red-green cycle verified (if testable)
- [ ] `dotnet build && dotnet test` — all pass
- [ ] `ng build && ng test --watch=false` — all pass
- [ ] No regressions in connected features (check systems.md for dependents)
- [ ] donts.md updated if this was a pattern mistake

### Code Review
- [ ] All FAIL items have been addressed
- [ ] Re-review confirms fixes pass
- [ ] No new issues introduced by fixes

### Feature Expansion
- [ ] Impact analysis documented — all affected layers identified
- [ ] `stack/api-contract` check passes — Angular ↔ .NET contract matches
- [ ] Existing functionality still works (feature is additive)
- [ ] New DB columns have a migration
- [ ] Interface changes are backward-compatible (or all callers updated)
- [ ] Tests cover new behavior (if testable)
- [ ] Docs updated if endpoints/state shape/dependencies changed

## Reporting Format

When declaring completion:

```
[VERIFIED] <what was done>
Checked:
- <what you verified> → <result>
- <what you verified> → <result>
```

Keep it brief but specific. The point is evidence, not ceremony.

## The Bottom Line

No shortcuts for verification. Run the check. Read the output. THEN claim the result. This is non-negotiable.
