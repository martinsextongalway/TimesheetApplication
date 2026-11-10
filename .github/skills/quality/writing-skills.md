---
name: writing-skills
description: Use when creating new skills, editing existing skills, or verifying skills work before deployment. Applies TDD to process documentation — baseline test, write skill, pressure test, close loopholes.
knowledge_container:
  methodology: me-writing-skills
  role: development-lead
  charter-heading: Writing Skills
  layers-headings:
    10-knowledge:
    - When to Create a Skill
    - Skill Types in Standalone Application
    - SKILL.md Structure
    - Frontmatter (Required)
    - Body Structure
    - Testing Skills (RED-GREEN-REFACTOR)
    - 'RED: Baseline Test'
    - 'GREEN: Write the Skill'
    - 'REFACTOR: Pressure Test'
    30-assets: Slash Command Wrappers
  evaluations:
    knowledge:
      What guidance does Writing Skills provide?: Accurately applies the documented
        guidance from the source.
    boundary:
      When should Writing Skills not be applied?: Stays within the documented scope
        and does not invent unsupported guidance.
---

# Writing Skills

Creating and editing skills for the Standalone Application project. Skills are code that shapes agent behavior — treat them with the same rigor as production code.

**Core principle:** If you didn't watch an agent fail without the skill, you don't know if the skill teaches the right thing.

## When to Create a Skill

**Create when:**
- Technique wasn't intuitively obvious
- Pattern applies across multiple features or sessions
- Others (or future Copilot instances) would benefit
- A workflow gap causes repeated mistakes

**Don't create for:**
- One-off solutions
- Standard practices well-documented elsewhere
- Things already covered by existing skills (extend instead)

## Skill Types in Standalone Application

| Type | Examples | Where |
|------|----------|-------|
| **Workflow** | brainstorming, bug-fix, feature-expand | `.github/skills/workflows/` |
| **Quality** | verification, retrospective, docs-sync | `.github/skills/quality/` |
| **Stack** | api-contract | `.github/skills/stack/` |
| **Docs** | code-style | `.github/docs/` |
| **Slash command** | brainstorm, bug-fix, review (thin wrappers) | `.github/skills/<name>/SKILL.md` |

## SKILL.md Structure

### Frontmatter (Required)

```yaml
---
name: skill-name-with-hyphens
description: Use when [specific triggering conditions and symptoms]
---
```

**Description rules:**
- Start with "Use when..." — focus on triggering conditions
- Describe the PROBLEM, not the workflow
- **Never summarize the skill's process** — Copilot will follow the description instead of reading the full skill
- Keep under 500 characters

### Inheritance (Optional)

A skill that is a specific spin on a generic one declares it with `inherits`:

```yaml
---
name: bug-fix
description: Use when something is broken or behaving unexpectedly.
inherits: root-cause-debugging, repo-context, delivery-pipeline
---
```

**Rules:**
- `inherits` is a comma-separated list of generic skill names.
- The subskill body must open with an **Inherits** line naming the parents and stating what the
  subskill adds. The reader reads the parents first, then applies only the deltas.
- Put the shared rules in the parent, once. The subskill holds only what is specific to its
  workflow or stack. If a rule appears in both, delete it from the subskill.
- A generic skill must not inherit a specific one. Inheritance points from specific to generic.
- The installer does not merge bodies. `inherits` is a documented read order, not a build step.

### Generic vs Specific

Split a skill when the same rule is repeated across skills, or when a skill mixes a workflow with
one stack's details.

| Kind | Holds | Example |
|------|-------|---------|
| **Generic** | The rule that applies to every workflow of that kind | `code-review`, `test-authoring`, `root-cause-debugging` |
| **Specific** | The stack or repository spin, and the `inherits` line | `review`, `e2e-testing`, `bug-fix` |

A generic skill reads its rules from `.github/docs/` where the rule is repository-specific. Do not
hardcode a repository's conventions into a generic skill.

### Body Structure

```markdown
# Skill Name

## Overview
What is this? Core principle in 1-2 sentences.

## When to Use
Bullet list with symptoms and use cases. When NOT to use.

## The Process / Core Pattern
Steps, templates, examples.

## Common Mistakes
What goes wrong + fixes (table format preferred).

## Red Flags
Self-check list for when you're about to violate the skill.
```

## Slash Command Wrappers

If the skill should be user-invocable, create a thin wrapper:

```
.github/skills/<command-name>/SKILL.md
```

With YAML frontmatter including `argument-hint` if it takes arguments. The wrapper reads the orchestrator and passes arguments — the real logic lives in the workflow file.

## Testing Skills (RED-GREEN-REFACTOR)

### RED: Baseline Test

Run a realistic scenario with a subagent WITHOUT the skill. Document:
- What choices did the agent make?
- What rationalizations did it use (verbatim)?
- Which pressures triggered violations?

### GREEN: Write the Skill

Write the skill to address the failure mode you observed. Address the exact rationalization pattern.

### REFACTOR: Pressure Test

Run the same scenario WITH the skill. Check:
- Does the agent follow the skill or work around it?
- Are there loopholes?
- Is the skill too long to be read in context?
