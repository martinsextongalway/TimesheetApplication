---
name: receiving-code-review
description: Use when receiving code review feedback from the user or external reviewers — before implementing suggestions. Requires technical verification and pushback on incorrect suggestions, not performative agreement.
knowledge_container:
  methodology: me-receiving-code-review
  role: development-lead
  charter-heading: Receiving Code Review
  layers-headings:
    10-knowledge:
    - Overview
    - The Response Pattern
    - Forbidden Responses
    - Handling Unclear Feedback
    - Source-Specific Handling
    - From the User
    - YAGNI Check
    - Implementation Order
    - When to Push Back
    - Acknowledging Correct Feedback
    - Common Mistakes
    20-methodology: Project-Specific Review Patterns
    30-assets: From External Reviewers (PR comments, code review tools)
  evaluations:
    knowledge:
      What guidance does Receiving Code Review provide?: Accurately applies the documented
        guidance from the source.
    boundary:
      When should Receiving Code Review not be applied?: Stays within the documented
        scope and does not invent unsupported guidance.
---

# Receiving Code Review

## Overview

Code review requires technical evaluation, not emotional performance.

**Core principle:** Verify before implementing. Ask before assuming. Technical correctness over social comfort.

## The Response Pattern

```
WHEN receiving code review feedback:

1. READ: Complete feedback without reacting
2. UNDERSTAND: Restate requirement in own words (or ask)
3. VERIFY: Check against codebase reality
4. EVALUATE: Technically sound for THIS codebase?
5. RESPOND: Technical acknowledgment or reasoned pushback
6. IMPLEMENT: One item at a time, verify each
```

## Forbidden Responses

**NEVER:**
- "You're absolutely right!"
- "Great point!" / "Excellent feedback!"
- "Let me implement that now" (before verification)

**INSTEAD:**
- Restate the technical requirement
- Ask clarifying questions
- Push back with technical reasoning if wrong
- Just start working (actions > words)

## Handling Unclear Feedback

```
IF any item is unclear:
  STOP - do not implement anything yet
  ASK for clarification on unclear items

WHY: Items may be related. Partial understanding = wrong implementation.
```

**Example:**
```
User: "Fix items 1-6"
You understand 1,2,3,6. Unclear on 4,5.

❌ WRONG: Implement 1,2,3,6 now, ask about 4,5 later
✅ RIGHT: "I understand items 1,2,3,6. Need clarification on 4 and 5 before proceeding."
```

## Source-Specific Handling

### From the User
- **Trusted** — implement after understanding
- **Still ask** if scope unclear
- **No performative agreement** — skip to action or technical acknowledgment
- If they say "X is broken" — verify before fixing. They might be describing a symptom, not the root cause.

### From External Reviewers (PR comments, code review tools)
```
BEFORE implementing:
  1. Check: Technically correct for THIS codebase?
  2. Check: Breaks existing functionality?
  3. Check: Reason for current implementation?
  4. Check: Does reviewer understand full context?

IF suggestion seems wrong:
  Push back with technical reasoning

IF can't easily verify:
  Say so: "I can't verify this without [X]. Should I investigate or proceed?"

IF conflicts with user's prior decisions:
  Stop and discuss with user first
```

## YAGNI Check

When a reviewer suggests "implementing properly" or adding features:

```
IF reviewer suggests adding features:
  Check: Is this actually used in the codebase?
  
  IF unused: "This endpoint/feature isn't called anywhere. Remove it (YAGNI)?"
  IF used: Implement properly
```

This is especially relevant in the Standalone Application project where features are deliberately scoped — don't over-build because a reviewer suggests it.

## Implementation Order

```
FOR multi-item feedback:
  1. Clarify anything unclear FIRST
  2. Then implement in this order:
     - Blocking issues (compilation errors, broken events)
     - Simple fixes (naming, tooltips, missing attributes)
     - Complex fixes (refactoring, logic changes)
  3. Verify each fix individually
  4. Check for regressions in connected systems (use systems.md event catalog)
```

## Project-Specific Review Patterns

When reviewing feedback against our codebase:

- **"Add error handling"** → Check: does our pattern return `Result.Failure()` from handlers? Don't add try/catch where we use the Result pattern. Reserve exceptions for infrastructure failures.
- **"Make this configurable"** → Check: does this belong as a config value (appsettings.json) or in the domain as a constant? Don't over-configure values that should be invariants.
- **"Extract a class"** → Check: does this warrant a new project layer? Or would it create unnecessary indirection?
- **"Add an interface"** → Check: is this accessed cross-project or needed for testing? If not, interface might be unnecessary.
- **"Add events for this"** → Check: we use MediatR domain events — does anything actually need to react? Don't create events with no handlers.

## When to Push Back

Push back when:
- Suggestion breaks existing Clean Architecture layer boundaries
- Reviewer doesn't understand the Result pattern or CQRS handler pattern
- Violates YAGNI (unused endpoint, domain event with no handler)
- Would create Application → Infrastructure reference (forbidden)
- Conflicts with donts.md entries
- Conflicts with user's architectural decisions

**How to push back:**
- Use technical reasoning, not defensiveness
- Reference the specific convention or pattern
- Show the code that demonstrates why current approach is correct

## Acknowledging Correct Feedback

When feedback IS correct:
```
✅ "Fixed. [Brief description of what changed]"
✅ "Good catch — [specific issue]. Fixed in [location]."
✅ [Just fix it and show in the diff]

❌ "You're absolutely right!"
❌ "Great point!"
❌ "Thanks for catching that!"
```

Actions speak. Just fix it.

## Common Mistakes

| Mistake | Fix |
|---------|-----|
| Performative agreement | State requirement or just act |
| Blind implementation | Verify against codebase first |
| Batch without testing | One at a time, verify each |
| Assuming reviewer is right | Check if breaks things |
| Avoiding pushback | Technical correctness > comfort |
| Partial implementation | Clarify all items first |
| Can't verify, proceed anyway | State limitation, ask for direction |
