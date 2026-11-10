---
name: code-review
description: Use when reviewing a change — a pull request, a set of files, or a feature — and findings must be reported by severity against the repository's own checklist.
version: 1.0.0
skill-id: code-review.1.0.0
---
# Code Review

Review a change against the repository's own standards and report findings by severity. The
checklist lives in the repo, not in this skill, so it stays true to the code.

**Core principle:** The reviewer reads the actual change and cites evidence. No finding without a
file and line reference.

## Pre-Flight

1. Read `.github/docs/review-checklist.md` — the checklist to report against.
2. Read `.github/docs/donts.md` — anti-patterns to flag.
3. Read `.github/docs/conventions.md` — naming and structure rules.
4. Read `.github/docs/code-style.md` — clean-code rules the linter does not enforce.
5. Read `.github/docs/architecture.md` if the change crosses a layer boundary.

## Stack Detection (Required)

Before applying any checklist section:

1. Detect the technologies present in the change.
2. Apply only the sections for those technologies.
3. Mark every other section `N/A`. Never mark it `FAIL` for being absent.
4. Do not assume a framework that the change does not show.

## Severity Levels

- **Critical** — must fix before merge. Security issue, broken behavior, or architecture violation.
- **Performance** — should fix. Unbounded work, repeated work, or an N+1 access pattern.
- **Suggestion** — nice to have. Style, naming, clarity, testability.
- **Positive** — good practice observed. Call it out explicitly.

## Process

1. Read the whole change before forming an opinion. Note the kind of change: feature, refactor,
   fix, config, or test.
2. For each changed file, identify its layer, then apply the matching checklist sections.
3. Record each finding with its severity, file, line, and the fix.
4. Check the change against `donts.md` explicitly. A match is always Critical.
5. Write the review in the format below.
6. Post a short summary in chat. Keep the detail in the file.

## Output Format

```markdown
# Review — <target>
**Date**: <yyyy-MM-dd HH:mm>
**Files Changed**: <N>

## Executive Summary
<2-4 sentences: what the change does, overall quality, merge recommendation>

## Critical Issues (Must Fix)
<Numbered list. Each entry: file + line + what is wrong + how to fix.>
<If none: "None — no blocking issues found.">

## Performance Concerns (Should Fix)
<Numbered list, same format.>

## Suggestions (Nice to Have)
<Numbered list.>

## Positive Observations
<What was done well, with file references.>

## Detailed Analysis by File
### `<file path>`
<2-5 lines on what changed and the key findings.>

## Recommendation
- [ ] Approve — ready to merge
- [ ] Approve with Minor Changes
- [x] Request Changes — critical issues must be fixed
- [ ] Needs Discussion — architectural questions first

## Follow-up Actions
<Specific, actionable items.>
```

Mark the recommendation from the findings: no Critical issues means Approve or Approve with Minor
Changes; any Critical issue means Request Changes; architectural ambiguity means Needs Discussion.

## Error States

| Symptom | Cause | Action |
|---------|-------|--------|
| Change is empty | Nothing to review | Say so and stop |
| Change is very large | Hard to review as one unit | Offer to review by file group |
| Checklist section does not apply | Technology absent | Mark `N/A`, not `FAIL` |

## Subskills

- `review` — adds the Azure DevOps PR workflow and the stack-specific checklist sections for this
  repository.

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `code-review.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "code-review.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: code-review.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
