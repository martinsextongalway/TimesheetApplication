---
name: complexity-estimation
description: Quick task sizing before starting work. Estimates complexity, selects the right workflow depth, and sets expectations. Run at the start of every task, after the orchestrator classifies the task type but before the workflow begins.
knowledge_container:
  methodology: me-complexity-estimation
  role: development-lead
  charter-heading: Complexity Estimation
  layers-headings:
    10-knowledge:
    - When to Run
    - Quick Assessment
    - 1. How many files will this touch?
    - 2. How many systems are involved?
    - 3. Does it introduce new patterns?
    - 4. Layer span?
    - Sizing Matrix
    - Announce
    - Override
    - Common Misjudgments
  evaluations:
    knowledge:
      What guidance does Complexity Estimation provide?: Accurately applies the documented
        guidance from the source.
    boundary:
      When should Complexity Estimation not be applied?: Stays within the documented
        scope and does not invent unsupported guidance.
---

# Complexity Estimation

Size the task before diving in. This takes 30 seconds and prevents using a sledgehammer on a thumbtack (or a thumbtack on a wall).

## When to Run

After the orchestrator classifies the task type, before the workflow starts. The estimation determines which pipeline depth to use.

## Quick Assessment

Answer these questions:

### 1. How many files will this touch?
- **1-2 files** → Small
- **3-6 files** → Medium
- **7+ files** → Large

### 2. How many systems are involved?
- **1 system** → Contained
- **2-3 systems** → Cross-cutting
- **4+ systems** → Architectural

### 3. Does it introduce new patterns?
- **Follows existing patterns exactly** → Low risk
- **Extends a pattern to a new context** → Medium risk
- **Needs a pattern that doesn't exist yet** → High risk

### 4. Layer span?
- **Single layer** (only frontend, or only backend) → Low overhead
- **Two layers** (frontend + backend, or backend + DB) → Medium overhead
- **Full stack** (frontend + backend + DB migration) → Full ceremony

## Sizing Matrix

| Files | Systems | Pattern Risk | Size | Pipeline |
|-------|---------|-------------|------|----------|
| 1-2 | 1 | Low | **S** | Inline — skip brainstorming, writing-plans, subagents |
| 3-6 | 1-2 | Low-Med | **M** | Standard workflow — design phase + inline execution |
| 3-6 | 2-3 | Med-High | **L** | Full pipeline — brainstorming → plans → subagents |
| 7+ | 3+ | Any | **XL** | Full pipeline + git worktree + consider splitting the task |

## Announce

After estimation, state the result in one line:

```
[SIZE: M] 4 files, 2 layers (handler + Angular service), follows existing CQRS pattern
→ Standard workflow, inline execution
```

Or:

```
[SIZE: XL] New feature (12+ files), full stack (domain → API → Angular), new DB migration
→ Full pipeline: brainstorm → branch → plan → subagents → verify → retro
```

## Override

If the user says "just do it" or "keep it simple" — respect that. Downgrade the pipeline but note what you're skipping:

```
[SIZE: L → overridden to M] Skipping brainstorming and subagents per user request.
Will still run verification and retrospective.
```

Verification and retrospective never get skipped. Everything else is negotiable.

## Common Misjudgments

- **"Quick config change"** that actually requires a DB migration → Medium, not Small
- **"Add a field to a DTO"** that changes the Angular interface and needs store updates → Medium
- **"Simple bug fix"** where the root cause is in the architecture (wrong DI lifetime, N+1 query) → could be Large
- **"New endpoint"** that actually needs a new domain entity and migration → Large or XL

When in doubt, size up. It's cheaper to skip unused pipeline steps than to discover mid-implementation that you needed them.
