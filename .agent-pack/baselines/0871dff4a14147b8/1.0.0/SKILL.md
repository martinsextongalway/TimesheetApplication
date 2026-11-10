---
name: repo-context
description: Use when starting any implementation, review, or debugging task and the repository's own standards must be loaded before any file is written.
version: 1.0.0
skill-id: repo-context.1.0.0
---
# Repository Context

Load the repository's own standards before touching code. Every workflow skill inherits this
step, so it lives here once instead of being repeated in each one.

**Iron rule:** No file is written before the applicable docs below are read. A rule you did not
read is a rule you will break.

## The Docs

Read from `.github/docs/`. Read only the ones that apply to the task.

| Doc | Read it when | What it gives you |
|-----|--------------|-------------------|
| `donts.md` | Always, before writing code | Anti-patterns already paid for. Check every file you touch against it. |
| `conventions.md` | Always, before writing code | Naming, structure, and organization rules. |
| `architecture.md` | The change crosses a layer or adds a module | Boundaries, ownership, and allowed dependencies. |
| `code-style.md` | You are writing or reviewing code | Clean-code rules the linter does not enforce. |
| `review-checklist.md` | You are reviewing a change | The checklist to report against. |
| `systems.md` | The change adds or alters a feature or endpoint | The feature and API index to keep current. |

## Process

1. Identify the task type: implementation, review, or debugging.
2. Read `donts.md` and `conventions.md` in full. These always apply.
3. Read `architecture.md` if the change crosses a layer boundary or adds a module.
4. Read `code-style.md` before writing or reviewing code.
5. Read `review-checklist.md` before reviewing.
6. Read `systems.md` if a feature or endpoint is added or changed.
7. For each file you are about to create or modify, state in one line which `donts.md` entry
   applies and how you are avoiding it. If none applies, say so.

## When a Doc Is Missing

A missing doc is a gap, not a licence to guess.

- Do not invent the rule. Record the gap and continue with the rules you do have.
- If the gap blocks the task, ask the user for the missing standard.
- Do not create the doc yourself unless the task is to calibrate docs. Use the calibration
  skills for that.

## Subskills

These skills inherit this step and add their own specifics:

- `bug-fix` — adds the debugging-specific reads and the pipeline phases.
- `feature` — adds the impact-analysis reads.
- `new-feature` — adds the design-phase reads.
- `review` — adds the review-checklist and stack-detection reads.
- `integration-testing` — adds the test-infrastructure reads.
- `e2e-testing` — adds the repository test-surface reads.

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `repo-context.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "repo-context.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: repo-context.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
