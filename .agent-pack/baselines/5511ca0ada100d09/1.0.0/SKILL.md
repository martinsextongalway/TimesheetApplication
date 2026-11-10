---
name: brainstorm
description: Socratic design refinement — turn a vague idea into an approved design before any code is written. Use when exploring "what if" ideas or when scope is unclear.
argument-hint: <idea or feature description>
knowledge_container:
  methodology: me-brainstorm
  role: development-lead
  charter-heading: When to Use
  tags: design, discovery, brainstorming
  layers-headings:
    10-knowledge: Brainstorming
    20-methodology: Process
    30-assets: Progress Checklist
  evaluations:
    knowledge:
      What must happen before implementation begins for an unclear feature idea?: Explains the documented context, questioning, design, specification, review, and approval flow.
    boundary:
      Should this workflow write implementation code before the user approves the design?: No; it preserves the documented approval gate.
version: 1.0.0
skill-id: brainstorm.1.0.0
---
# Brainstorming

Turn ideas into designs through collaborative dialogue. The goal is a clear, approved design — not code.

**Iron Rule:** Do NOT write any code, scaffold any files, or take any implementation action until you have presented a design and the user has approved it. This applies to EVERY task regardless of perceived simplicity.

## When to Use

- User describes a vague idea: "I want factories to have sensors" or "what if we could export reports"
- User asks "how should I..." or "what's the best way to..."
- Before Phase 1 of `new-system` or `feature-expand` — if the scope is unclear
- Any time you're not sure what the user actually wants

## Progress Checklist

```
## Brainstorming Progress
- [→] Explore project context
- [ ] Ask clarifying questions
- [ ] Propose approaches
- [ ] Present design (section by section)
- [ ] Write spec document
- [ ] Spec self-review
- [ ] User reviews spec
- [ ] Hand off to implementation
```

## Process

### 1. Explore Project Context

Read the relevant docs:
- `.github/docs/architecture.md` — where does this fit in the stack?
- `.github/docs/systems.md` (index) — identify which feature/module this touches, then load the relevant domain file from `.github/docs/systems/`

Read `.github/docs/donts.md` — if the idea would hit a known anti-pattern, flag it during design rather than mid-implementation.

**Scope check:** Before detailed questions, assess scope. If the request describes multiple independent features (e.g., "add sensor tracking, historical graphs, and an alert system"), decompose first. Each sub-project gets its own spec → plan → implementation cycle.

### 2. Ask Clarifying Questions

**One question per message.** Wait for the answer before asking the next.

**Follow-up rule:** If the user responds with a question about your question, answer theirs first. Stay on the current topic until the user gives a clear answer. A question about your question is not an answer.

Good questions to explore:
- What does the user see in the UI? What action triggers this?
- Which existing features or API endpoints does this touch?
- Does this need new DB tables or just new API fields?
- Read or write — or both?
- What's the simplest version that would be useful?

### 3. Explore Approaches

Present 2-3 approaches with trade-offs. **Lead with your recommendation and explain why.**

For each approach, cover:
- **How it works** (1-2 sentences)
- **Fits existing patterns?** Does it follow the Angular signal store + Clean Architecture patterns?
- **Layer impact** — new domain entity? New handler? New Angular feature module?
- **Complexity** — how many files, how much new code?
- **Trade-offs** — what does this approach sacrifice?

### 4. Present Design (Section by Section)

Break the design into logical sections. Present one section at a time and get approval before continuing. For a full-stack feature:

1. **Domain model** — what entities, value objects, or domain events are needed?
2. **API contract** — what endpoints, request/response shapes, auth requirements?
3. **Application layer** — what commands and queries? What validation rules?
4. **Frontend** — what Angular components, store shape, routes?
5. **Database** — any new tables, columns, or indexes?

**Get explicit "looks good" before moving to the next section.**

### 5. Write Spec Document

Save the approved design to `documents/specs/<feature-name>.md`. Include:
- Feature responsibility (1 sentence)
- API contract (endpoints, request/response types)
- Domain changes (entities, methods, events)
- Application layer (commands, queries, validators)
- Frontend (feature folder structure, store state shape, component list)
- Database changes (migrations needed)
- Out-of-scope items (YAGNI list)

### 6. Spec Self-Review

Before presenting to user, review the spec for:
- Missing error cases (what happens if entity not found? validation fails?)
- Missing auth requirements
- Missing pagination on list endpoints
- TypeScript/C# type mismatches between frontend and backend
- Any donts.md violations in the proposed design

### 7. User Reviews Spec

Present the spec and ask: "Does this match what you had in mind? Anything to add or change?"

Do NOT proceed to implementation until you have explicit approval.

### 8. Hand Off to Implementation

After approval, determine workflow:
- **S/M task**: go directly to `executing-plans` inline
- **L/XL task**: go to `git-worktrees` → `writing-plans` → `executing-plans` or `subagent-dispatch`

**User's idea:** $ARGUMENTS

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `brainstorm.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "brainstorm.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: brainstorm.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
