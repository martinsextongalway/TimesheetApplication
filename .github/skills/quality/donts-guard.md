---
name: donts-guard
description: Bidirectional donts.md management. READ before writing any code to prevent known mistakes. WRITE to donts.md when a bug fix or review reveals a new anti-pattern. Automatically triggered by other workflow skills — not typically invoked standalone.
knowledge_container:
  methodology: me-donts-guard
  role: development-lead
  charter-heading: Donts Guard
  layers-headings:
    10-knowledge:
    - Before Writing Code (READ direction)
    - After Discovering a Mistake (WRITE direction)
    - Entry Format
  evaluations:
    knowledge:
      What guidance does Donts Guard provide?: Accurately applies the documented guidance
        from the source.
    boundary:
      When should Donts Guard not be applied?: Stays within the documented scope and
        does not invent unsupported guidance.
---

# Donts Guard

Enforces bidirectional use of `.github/docs/donts.md` — the project's institutional memory of mistakes.

## Before Writing Code (READ direction)

1. Read `.github/docs/donts.md` in full
2. For every file you are about to create or modify, check if any dont applies:
   - **Angular / State**: Signal mutation? Naked subscriptions? HTTP in component? State from outside store?
   - **Angular / Components**: `any` type? Direct DOM? Missing OnPush? Cross-feature imports?
   - **.NET / Queries**: N+1? Missing `AsNoTracking()`? Unbounded list?
   - **.NET / Async**: Blocking `.Result`/`.Wait()`? Missing `CancellationToken`? Fire-and-forget?
   - **.NET / Architecture**: Logic in controller? Public entity setters? Wrong DI lifetime? Application → Infrastructure reference? Repository for reads?
   - **.NET / Patterns**: DTO in domain? Exception for expected failure? Entity returned from handler?
   - **Code Style (both)**: Magic strings? Missing loading/error state?
3. If a dont is relevant, state which one and how you are avoiding it. One line per relevant dont.

## After Discovering a Mistake (WRITE direction)

When a bug fix, code review, or debugging session reveals a new anti-pattern:

1. Identify the category (Angular/State, Angular/Components, .NET/Queries, .NET/Async, .NET/Architecture, .NET/Patterns, Code Style — or create a new one)
2. Write a concise entry following the existing format:
   - Bold the mistake: `**Did X when Y was correct**`
   - Explain why it breaks and what to do instead in 1-2 sentences
3. Append to the appropriate section in `.github/docs/donts.md`
4. If the mistake came from an existing pattern being wrong, also update the relevant docs (architecture.md, conventions.md)

## Entry Format

```markdown
- **<What was done wrong>**: <Why it breaks and what to do instead>. <Concrete example if helpful>.
```

Keep entries atomic — one mistake per bullet.
