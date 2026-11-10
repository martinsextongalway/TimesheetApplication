---
name: executing-plans
description: Use when you have a written implementation plan to execute inline (Size S/M). Covers loading the plan, critical review, step-by-step task execution with TodoWrite tracking, and stop-when-blocked discipline.
knowledge_container:
  methodology: me-executing-plans
  role: development-lead
  charter-heading: Executing Plans (Inline)
  layers-headings:
    10-knowledge:
    - When to Use
    - When NOT to Use
    - The Process
    - When to Stop and Ask
    20-methodology:
    - 'Step 1: Load and Review Plan'
    - 'Step 2: Create Task Tracker'
    - 'Step 3: Execute Tasks'
    - 'Step 4: Final Verification'
    - When to Deviate from the Plan
    - 'Anti-Pattern: "I Know Better Than The Plan"'
  evaluations:
    knowledge:
      What guidance does Executing Plans (Inline) provide?: Accurately applies the documented
        guidance from the source.
    boundary:
      When should Executing Plans (Inline) not be applied?: Stays within the documented
        scope and does not invent unsupported guidance.
---

# Executing Plans (Inline)

Load a plan from `documents/implementation/`, review it critically, execute every task in order, verify each one. This is the inline execution path for Size S/M plans. For Size L/XL, use `workflows/subagent-dispatch` instead.

**Core principle:** Follow the plan exactly. Plans have exact code for a reason — the writing-plans workflow already made the design decisions. Your job is execution, not redesign.

## When to Use

- You have a completed plan (from `workflows/writing-plans`) saved to `documents/implementation/`
- Complexity estimation sized this as S or M
- The plan has fewer than ~8 tasks (beyond that, subagent-dispatch keeps context cleaner)

## When NOT to Use

- **Size L/XL** → use `workflows/subagent-dispatch` instead
- **No written plan** → go back to `workflows/writing-plans` first
- **Plan is stale** → if the codebase changed significantly since the plan was written, re-run writing-plans

## The Process

### Step 1: Load and Review Plan

1. Read the plan file from `documents/implementation/<feature-name>-plan.md`
2. Read the spec it references from `documents/specs/<feature-name>.md`
3. Review the plan critically before touching any code:
   - Are the file paths still valid? (files may have moved since the plan was written)
   - Are the dependencies correct? (another system may have changed its interface)
   - Are there any steps that feel vague or ambiguous?
   - Does the task ordering make sense given current codebase state?
4. **If concerns:** Raise them with the user before starting. Don't guess through ambiguity.
5. **If no concerns:** Proceed to step 2.

### Step 2: Create Task Tracker

Create a TodoWrite entry for each task in the plan. Display the task progress:

```
## Task Progress
- [ ] Task 1: <description> (<model>)
- [ ] Task 2: <description> (<model>)
- [ ] Task 3: <description> (<model>)
...
```

The model tier from the plan is informational here (since you're executing inline, not dispatching subagents), but it signals the expected complexity of each task.

### Step 3: Execute Tasks

For each task in order:

1. **Mark as in_progress** — update TodoWrite and re-display task progress with `[→]`
2. **Read the files** you're about to modify — verify they match what the plan expects
3. **Follow each step exactly** — the plan has bite-sized steps with exact code. Use that code. If you think the plan's code is wrong, STOP and raise it with the user rather than silently deviating.
4. **Run the verification step** — every task in the plan ends with a verify step. Run it. Check the result. Don't skip.
5. **Commit** — if the plan specifies a commit message, use it. One commit per task keeps history granular.
6. **Mark as completed** — update TodoWrite and re-display task progress with `[x]`

```
## Task Progress
- [x] Task 1: Create domain entity
- [x] Task 2: Define command and DTO
- [→] Task 3: Implement handler — in progress
- [ ] Task 4: Wire EF configuration
- [ ] Task 5: Create controller action
```

### Step 4: Final Verification

After all tasks complete:

1. Re-read the spec (`documents/specs/<feature-name>.md`) and walk through every requirement — is it implemented?
2. Check all new files follow conventions (naming, regions, tooltips)
3. Verify no task was silently skipped or partially completed
4. Hand off to `quality/verification` for the evidence-based completion check

## When to Stop and Ask

**STOP executing immediately when:**

- A verification step fails and the fix isn't obvious
- You discover the plan's code doesn't compile against the current codebase
- An instruction is ambiguous — two reasonable interpretations exist
- A dependency is missing that the plan didn't account for
- You've attempted 2 fixes for the same issue without success
- The plan references a file or type that doesn't exist

**Ask the user for clarification rather than guessing.** A wrong guess mid-plan can cascade — Task 4 builds on Task 3's output, and a bad Task 3 poisons everything downstream.

## When to Deviate from the Plan

Almost never. But these are legitimate reasons:

- **Typo in the plan** — obvious misspelling in a class name, wrong file extension. Fix it and note the deviation.
- **Import/using statement missing** — the plan didn't list a `using` that's clearly needed. Add it.
- **Plan references an old API** — a method signature changed since the plan was written. Update the call to match the current API.

For anything beyond trivial corrections: **stop and ask.** The plan was reviewed by the user. Don't silently redesign during execution.

## Anti-Pattern: "I Know Better Than The Plan"

The plan went through self-review, user review, and spec validation. If you think a step is wrong, you might be right — but you might also be missing context from the design phase. Raise it rather than acting on it.

This is especially important for:
- Changing the task ordering
- Skipping a task you think is unnecessary
- Adding tasks that weren't in the plan
- Modifying the architecture (new events, new dependencies, different patterns)

All of these require going back to the user.
