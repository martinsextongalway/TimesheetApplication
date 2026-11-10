---
name: caveman
description: Toggle token-compressed communication mode. Cuts ~60-75% output tokens. Use with lite/full/ultra/stop.
argument-hint: lite | full | ultra | stop
knowledge_container:
  disposition: exclude
  exclusion_reason: Repository-operational agent-output control that delegates to generated installed content.
version: 1.0.0
skill-id: caveman.1.0.0
---
# Caveman Mode Control

Read `.github/skills/quality/caveman.md` and apply the requested intensity level.

This skill is project-agnostic — it works the same way regardless of stack.

**Command:** $ARGUMENTS

If no argument given, toggle to `full` (default caveman mode).
If argument is `stop`, disable caveman mode and return to normal prose.

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `caveman.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "caveman.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: caveman.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
