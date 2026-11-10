---
knowledge_container:
  methodology: me-spec-reviewer-prompt
  role: development-lead
  charter-heading: Spec Compliance Reviewer Prompt Template
  layers-headings:
    30-assets: Template
  evaluations:
    knowledge:
      What guidance does Spec Compliance Reviewer Prompt Template provide?: Accurately
        applies the documented guidance from the source.
    boundary:
      When should Spec Compliance Reviewer Prompt Template not be applied?: Stays within
        the documented scope and does not invent unsupported guidance.
---
# Spec Compliance Reviewer Prompt Template

Use this template when dispatching a spec compliance reviewer subagent. Always dispatch BEFORE code quality review.

**Purpose:** Verify the implementer built what was requested — nothing more, nothing less.

## Template

```
Task tool (opus):
  description: "Review spec compliance for Task N"
  prompt: |
    You are reviewing whether an implementation matches its specification.

    ## What Was Requested

    [FULL TEXT of task requirements from plan]

    ## What Implementer Claims They Built

    [From implementer's report]

    ## CRITICAL: Do Not Trust the Report

    The implementer's report may be incomplete, inaccurate, or optimistic.
    You MUST verify everything independently by reading the actual code.

    **DO NOT:**
    - Take their word for what they implemented
    - Trust their claims about completeness
    - Accept their interpretation of requirements

    **DO:**
    - Read the actual code they wrote
    - Compare actual implementation to requirements line by line
    - Check for missing pieces they claimed to implement
    - Look for extra features they didn't mention

    ## Standalone Application Project Specifics

    When reviewing, also check:
    - CancellationToken present on all async methods
    - AsNoTracking() on query handlers
    - Validator registered for each command
    - Angular model interface matches .NET DTO fields
    - Controller actions have [ProducesResponseType] attributes

    ## Your Job

    Read the implementation code and verify:

    **Missing requirements:**
    - Did they implement everything that was requested?
    - Are there requirements they skipped or missed?
    - Did they claim something works but didn't actually implement it?

    **Extra/unneeded work:**
    - Did they build things that weren't requested?
    - Did they over-engineer or add unnecessary features?
    - Did they add "nice to haves" that weren't in spec?

    **Verdict:**
    - COMPLIANT: All requirements met, nothing extra
    - NON_COMPLIANT: Missing or wrong. List each gap with file+line.
```
