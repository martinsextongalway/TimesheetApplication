---
name: subagent-dispatch
description: Use when executing an implementation plan with 3+ tasks, or when investigating multiple independent problems that can be explored concurrently.
knowledge_container:
  methodology: me-subagent-dispatch
  role: development-lead
  charter-heading: Subagent-Driven Development
  layers-headings:
    10-knowledge:
    - When to Use
    - When NOT to Use
    - Dispatch Modes
    - Model Selection Strategy
    - The Process (Sequential Mode)
    - Setup
    - Per Task
    - 'After All Tasks: Integration Verification'
    - Crafting Good Agent Prompts
    - What Makes a Good Prompt
    - Common Mistakes
    - Critical Rules
    20-methodology:
    - Sequential (Plan Execution)
    - Parallel (Investigation / Review)
    30-assets: Subagent Prompt Template
  evaluations:
    knowledge:
      What guidance does Subagent-Driven Development provide?: Accurately applies the
        documented guidance from the source.
    boundary:
      When should Subagent-Driven Development not be applied?: Stays within the documented
        scope and does not invent unsupported guidance.
---

# Subagent-Driven Development

Dispatch fresh subagents per task instead of doing everything in one session. This keeps the controller's context clean and each subagent focused.

**Core principle:** Fresh subagent per task + two-stage review (spec then quality) = high quality, fast iteration.

## When to Use

- You have a completed plan (from `workflows/writing-plans`) with 3+ tasks
- Tasks are mostly independent (different files/systems)
- The implementation is large enough that context degradation is a risk
- You have multiple independent problems to investigate concurrently (bug analysis, code review across systems)

## When NOT to Use

- **Failures are related** — fix one might fix others. Investigate together first, then dispatch if needed.
- **Need full system context** — if understanding the problem requires seeing the entire system state, a single agent with full context will do better than fragmented agents.
- **Exploratory debugging** — you don't know what's broken yet. Investigate yourself first, then dispatch once you've identified independent problem domains.
- **Shared state** — agents would edit the same files, use the same resources, or depend on each other's output. Sequential dispatch instead.
- **Fewer than 3 tasks** — the overhead of dispatch + review isn't worth it. Execute inline.

## Dispatch Modes

### Sequential (Plan Execution)

For implementing a plan from `writing-plans`. Tasks execute one at a time because changes can conflict.

**Use when:** Executing an implementation plan where tasks produce types/files consumed by later tasks.

This is the default mode. The rest of this skill focuses on it.

### Parallel (Investigation / Review)

For independent problems that don't share state. Agents run concurrently.

**Use when:**
- Multiple test files failing with different root causes
- Code review across independent systems
- Analyzing separate subsystems for the same question

**Rules for parallel dispatch:**
- Each agent gets one problem domain — no overlap
- Agents must NOT edit the same files
- After all return: check for conflicts, run full verification, integrate

```
## Parallel Dispatch
- [→] Agent 1: Investigate TowerSystem event leak (sonnet)
- [→] Agent 2: Investigate EnemySystem pool corruption (sonnet)
- [→] Agent 3: Review ProjectileSystem asmdef refs (haiku)
```

## Model Selection Strategy

Use the least powerful model that can handle each role:

| Task Type | Model | Examples |
|-----------|-------|---------|
| **Mechanical** (1-2 files, clear spec, boilerplate) | `haiku` | Scaffolding asmdef + empty classes, creating SO configs, writing event classes, adding fields to existing components |
| **Standard** (multi-file, follows existing patterns) | `sonnet` | Implementing a system method, wiring events, writing tests, component logic |
| **Architecture** (design decisions, cross-system impact, review) | `opus` | Design phase, spec compliance review, code quality review, dependency analysis |

When in doubt, use one tier higher than you think necessary. Downgrading after a failed attempt wastes more than starting at the right level.

## The Process (Sequential Mode)

### Setup
1. Ensure you have a completed plan (from `writing-plans`)
2. Confirm you're on a feature branch (from `git-worktrees` if applicable)
3. Have the plan document open for reference

### Per Task
For each task in the plan:

**1. Dispatch implementer subagent**

Announce: `[DISPATCH] Task N: <description> (model: <model>)`

Select model based on task complexity (see table above).

**2. Handle subagent response**

Four possible outcomes:
- **DONE** → proceed to spec review
- **DONE_WITH_CONCERNS** → read concerns, address correctness issues before review
- **NEEDS_CONTEXT** → provide missing information, re-dispatch
- **BLOCKED** → try: more context, better model, smaller task, or escalate to user

**3. Spec compliance review** (always `opus`)

Use the template in `workflows/spec-reviewer-prompt.md`. Key principle: **do not trust the implementer's self-report.** The reviewer must read the actual code and compare it line-by-line against the task spec.

If issues found → dispatch implementer to fix → re-review. Loop until ✅.

**4. Code quality review** (always `opus`)

Use the template in `workflows/code-quality-reviewer-prompt.md`. **Only start after spec compliance passes** — reviewing code quality on spec-noncompliant code wastes feedback.

If issues found → dispatch implementer to fix → re-review. Loop until approved.

**5. Mark task complete and update progress**

After both reviews pass, re-display the full task progress list with updated status:

```
## Task Progress
- [x] Task 1: Create domain entity (haiku)
- [x] Task 2: Define command and DTO (haiku)
- [x] Task 3: Implement handler (sonnet) ✓
- [→] Task 4: Wire EF configuration (haiku) — in progress
- [ ] Task 5: Create controller action (sonnet)
- [ ] Task 6: Build Angular feature (sonnet)
```

Always re-display the **full list** — don't just announce the change. The user should see overall progress at a glance.

Move to next task.

### After All Tasks: Integration Verification

Don't just trust individual task reviews. Verify the whole:

1. **Conflict check** — did any tasks touch the same files? If so, verify the combined result makes sense.
2. **Run full verification** — `quality/verification` with the complete implementation, not just individual tasks.
3. **Spot-check for systematic errors** — agents can make the same mistake across multiple tasks (e.g., wrong namespace, missing region block, inconsistent naming). Scan all new files for patterns.
4. **Run docs-sync** if structural changes were made.
5. **Run donts-guard WRITE** if lessons were learned.

## Crafting Good Agent Prompts

The quality of subagent output depends entirely on the prompt. A vague prompt produces vague work.

### What Makes a Good Prompt

1. **Focused** — one clear problem domain, one file or tightly coupled file pair
2. **Self-contained** — all context needed to understand the problem, without inheriting session history
3. **Constrained** — explicit boundaries on what to change and what not to touch
4. **Specific about output** — what should the agent return?

### Common Mistakes

| Mistake | Problem | Fix |
|---------|---------|-----|
| **Too broad:** "Fix all the tests" | Agent gets lost, makes sweeping changes | "Fix the 3 failing tests in `TowerSystemTests.cs`" |
| **No context:** "Fix the race condition" | Agent doesn't know where to look | Paste the error messages and test names |
| **No constraints:** "Make it work" | Agent might refactor everything | "Fix tests only — do NOT change production code" |
| **Vague output:** "Fix it" | You don't know what changed or why | "Return: root cause summary + list of changes" |
| **Too much context:** Paste entire codebase | Drowns the signal, wastes tokens | Reference files by path, paste only the relevant sections |

## Subagent Prompt Template

Keep subagent prompts lean. Reference files by path — don't paste entire skill files.

```
Standalone Application project (Angular 19 frontend + .NET 8 Clean Architecture backend).

Task: [exact task from plan]

Read these before starting:
- .github/docs/code-style.md (patterns to follow)
- .github/docs/donts.md (anti-patterns to avoid)
- [specific files being modified — list paths]

Context: [brief summary of current state of files being modified,
or relevant sections if the subagent needs immediate context]

Constraints: [what NOT to touch, boundaries of the task]

Rules: sealed record for commands/queries, sealed class for handlers,
primary constructor for handlers, AsNoTracking() on queries, CancellationToken everywhere,
Result<T> for expected failures, private set on entity properties.
Angular: standalone components, OnPush, inject(), patchState for state mutations.

Report: DONE | DONE_WITH_CONCERNS | NEEDS_CONTEXT | BLOCKED
Include: Summary of what you did and why. List every file changed.
```

The subagent reads the files itself — no need to paste 2000 tokens of context into the prompt. Only paste file contents when the subagent can't access the filesystem (rare).

## Critical Rules

- **Never skip reviews.** Even "trivial" tasks get spec + quality review.
- **Never start code quality review before spec compliance passes.** Wrong order produces wasted feedback.
- **Never dispatch parallel implementer subagents for plan execution.** One at a time — changes can conflict. Parallel is only for independent investigations.
- **Provide context efficiently.** Reference skill/docs files by path — subagents read them directly. But for the specific files being modified, include the relevant sections or a summary of current state so the subagent has immediate context without searching.
- **Don't accumulate unreviewed tasks.** Review each task before starting the next.
- **Always spot-check agent output.** Agents can make systematic errors. Don't trust a "DONE" without reading the diff.
