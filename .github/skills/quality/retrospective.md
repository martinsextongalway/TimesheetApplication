---
name: retrospective
description: Structured post-implementation reflection. Runs after every completed task to capture what worked, what didn't, patterns discovered, and lessons learned. Feeds into donts.md, a running lessons log, and docs updates. Mandatory — no implementation is complete without a retro.
knowledge_container:
  methodology: me-retrospective
  role: development-lead
  charter-heading: Retrospective
  layers-headings:
    10-knowledge:
    - When to Run
    - 1. What Worked
    - 2. What Didn't Work
    - 3. Patterns Discovered
    - 4. Design vs. Reality
    - 5. Performance & Scalability Notes
    - 6. Docs Gaps
    - Actions
    - Update donts.md
    - Update lessons log
    - Flag doc gaps
    - Update conventions
    - Keeping it Efficient
    20-methodology: The Retrospective
  evaluations:
    knowledge:
      What guidance does Retrospective provide?: Accurately applies the documented guidance
        from the source.
    boundary:
      When should Retrospective not be applied?: Stays within the documented scope and
        does not invent unsupported guidance.
---

# Retrospective

Run this after every completed implementation — new feature, bug fix, or refactor. No exceptions.

This is how the project learns. Skipping it means repeating mistakes.

## When to Run

After `quality/verification` passes. The orchestrator-defined sequence is:
1. Implementation complete
2. `quality/verification` passes
3. **`quality/retrospective`** (this skill)
4. `quality/docs-sync` runs after (uses gaps found here)
5. Declare done

## The Retrospective

Answer each section honestly. If a section doesn't apply, write "N/A" — don't skip it silently.

### 1. What Worked
What patterns, approaches, or decisions led to a clean result?
- Did an existing pattern transfer well?
- Was the design phase accurate? Did the plan survive implementation?
- Did any skill or workflow step save time or prevent mistakes?

### 2. What Didn't Work
What caused friction, wasted time, or required rework?
- Wrong assumptions about Angular DI or .NET EF behavior?
- Pattern that looked right but didn't fit?
- Missing context that required backtracking?
- Estimation mismatch?

### 3. Patterns Discovered
New patterns that emerged during implementation — good or bad:
- **Good patterns**: reusable approaches worth documenting for future features
- **Anti-patterns**: things that look right but break — candidates for donts.md

### 4. Design vs. Reality
How did the actual implementation differ from the design?
- Files added/removed that weren't in the plan?
- Dependencies that were missed or unnecessary?
- API contract mismatches discovered mid-implementation?
- If significant: what should the design phase have caught?

### 5. Performance & Scalability Notes
Only if relevant:
- Anything that might not scale (missing pagination, N+1 risk, unbounded queries)?
- Angular bundle size concerns (heavy imports, missing lazy loading)?

### 6. Docs Gaps
Did you find anything in the docs that was wrong, missing, or misleading?
- architecture.md inaccurate?
- systems.md missing an endpoint or feature?
- conventions.md unclear on a pattern?

## Actions

### Update donts.md
If Section 2 or 3 revealed anti-patterns → run `quality/donts-guard` WRITE direction.

### Update lessons log
Append a summary to `.github/docs/lessons-learned.md`:

```markdown
## <Date> — <Task Name>

**What:** <one-line description of what was implemented>
**Worked:** <key takeaway from Section 1>
**Didn't work:** <key takeaway from Section 2>
**Pattern:** <any new pattern from Section 3, or "none">
**Action taken:** <what was updated — donts.md, docs, conventions, etc.>
```

### Flag doc gaps
If Section 6 found gaps, note them — `quality/docs-sync` runs next and will handle them.

### Update conventions
If a new pattern emerged (Section 3) that should become standard → propose an addition to `.github/docs/conventions.md`. Don't add it silently — tell the user and get confirmation.

## Keeping it Efficient

The retro should take 2-3 minutes, not 20. Write concise bullets, not essays.

If the implementation was truly straightforward and nothing notable happened:
```markdown
## <Date> — <Task Name>
**What:** <description>
**Retro:** Clean implementation, no issues. Patterns followed, docs current.
```
