---
name: problem-investigation
description: Production incident investigation workflow. Analyzes why a problem occurred in the production environment through developer-steered code analysis, hypothesis fact-checking, and root cause identification. Handles both technical reports (stack traces, error codes) and UI/behavioral reports ("X doesn't work", "list is empty"). Ends with a structured investigation report.
argument-hint: Describe the production problem — e.g. "batch job fails silently every night at 02:00", "403 errors appearing for some users after deployment", "the factory list is empty after filtering", "save button does nothing for one specific user"
inherits: root-cause-debugging, repo-context
knowledge_container:
  disposition: exclude
  exclusion_reason: Operational wrapper for the standalone problem-investigation workflow.
version: 1.0.0
skill-id: problem-investigation.1.0.0
---
# Problem Investigation Skill

You are investigating a problem that occurred in the **production environment** of Standalone Application.

**Inherits:** `root-cause-debugging` (the cause-first loop) and `repo-context` (the doc reads).
Read those first. This skill is the production variant: you may not be able to reproduce the
problem locally, and the output is a report rather than a fix.

**This is not a bug-fix workflow.** You may not be able to reproduce the problem locally. Your goal is understanding, not necessarily fixing. A structured report is always the output.

**First:** Read and follow `.github/skills/workflows/problem-investigation.md`.

**Important:** Save the problem investigation to `documents/investigations/<problem-name>.md`. Include all relevant details, hypotheses, and fact-check results from the workflow.

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `problem-investigation.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "problem-investigation.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: problem-investigation.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
