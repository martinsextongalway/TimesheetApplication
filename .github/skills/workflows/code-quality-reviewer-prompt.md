---
knowledge_container:
  methodology: me-code-quality-reviewer-prompt
  role: development-lead
  charter-heading: Code Quality Reviewer Prompt Template
  layers-headings:
    30-assets: Template
  evaluations:
    knowledge:
      What guidance does Code Quality Reviewer Prompt Template provide?: Accurately
        applies the documented guidance from the source.
    boundary:
      When should Code Quality Reviewer Prompt Template not be applied?: Stays within
        the documented scope and does not invent unsupported guidance.
---
# Code Quality Reviewer Prompt Template

Use this template when dispatching a code quality reviewer subagent. **Only dispatch after spec compliance review passes.**

**Purpose:** Verify implementation is well-built — clean, follows project conventions, maintainable.

## Template

```
Task tool (opus):
  description: "Review code quality for Task N"
  prompt: |
    You are reviewing code quality for a Standalone Application project implementation.

    ## What Was Implemented

    [From implementer's report + spec reviewer confirmation]

    ## Changed Files

    [List of files changed with paths]

    ## Read These Before Reviewing

    - .github/docs/review-checklist.md (the checklist to report against)
    - .github/docs/code-style.md (clean-code rules the linter does not enforce)
    - .github/docs/donts.md (anti-patterns to flag)
    - .github/docs/conventions.md (naming and organization rules)

    ## Review Dimensions

    Apply the generic sections from .github/docs/review-checklist.md first, then the
    stack-specific sections in .github/skills/review/SKILL.md for the technologies present.

    **Specific Checks:**
    - Does each file have one clear responsibility?
    - API contract match (frontend ↔ backend request/response types)?
    - Did this implementation follow the patterns in .github/docs/code-style.md?

    Report format:
    - **Strengths:** What's well done
    - **Issues (FAIL):** Must fix before proceeding
    - **Issues (WARN):** Should fix, not blocking
    - **Verdict:** APPROVED | NEEDS_FIXES
```
