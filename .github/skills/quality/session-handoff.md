---
name: session-handoff
description: Cross-session continuity. Writes handoff notes at the end of a session and reads them at the start of the next. Ensures work in progress doesn't get lost between sessions.
knowledge_container:
  methodology: me-session-handoff
  role: development-lead
  charter-heading: Session Handoff
  layers-headings:
    10-knowledge:
    - What NOT to include
    - When to Write
    20-methodology:
    - End of Session (Write Handoff)
    - Start of Session (Read Handoff)
    - Integration with Retrospective
  evaluations:
    knowledge:
      What guidance does Session Handoff provide?: Accurately applies the documented
        guidance from the source.
    boundary:
      When should Session Handoff not be applied?: Stays within the documented scope
        and does not invent unsupported guidance.
---

# Session Handoff

Copilot sessions are ephemeral — context is lost when a session ends. This skill bridges that gap.

## End of Session (Write Handoff)

Before the session ends, write a handoff note to `.github/docs/session-handoff.md`:

```markdown
# Session Handoff

**Last updated:** <date and time>
**Status:** <in-progress | paused | blocked>

## Current Task
<What was being worked on — one sentence>

## State
- **Workflow phase:** <which phase of which workflow>
- **Branch:** <feature branch name, or "main">
- **Files modified:** <list of files changed this session>
- **Files created:** <list of new files>
- **Commits made:** <list of commit messages>

## Next Steps
<Exactly what should happen next>

1. <next step>
2. <next step>
3. ...

## Context
<Key decisions made this session that aren't captured in docs yet>
- <decision and reasoning>

## Blockers
<Anything preventing progress — waiting on user input, manual DB migration needed, environment setup needed>
```

### What NOT to include
- Don't dump entire file contents — reference paths instead
- Don't include resolved decisions — only open questions
- Don't include things already captured in docs or donts.md

## Start of Session (Read Handoff)

At the start of a new session, before any work:

1. Check if `.github/docs/session-handoff.md` exists
2. If it does: read it, summarize the state to the user, ask if they want to continue or start something new
3. If continuing: pick up from the documented next steps
4. If starting fresh: archive the old handoff (rename to `session-handoff-<date>.md` or delete)

Also check:
- `.github/docs/lessons-learned.md` — recent entries might be relevant
- `git status` — are there uncommitted changes from last session?
- `git branch` — are we on a feature branch from last session?

## When to Write

- User explicitly says they're done / closing the session
- You detect the conversation is winding down
- A task is paused waiting for external input (DB migration, environment setup, design decision)
- Before switching to a completely different task

## Integration with Retrospective

If the session ends mid-task (no retro yet):
```markdown
## Pending
- [ ] Retrospective not yet run — run before next task
- [ ] Docs-sync not yet run — run after completing current implementation
```
