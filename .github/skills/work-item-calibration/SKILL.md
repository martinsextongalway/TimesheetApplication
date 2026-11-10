---
name: work-item-calibration
description: Use when a project's work item fields, states or transitions need to be established from the real tracker and confirmed before the profile is written
version: 1.0.0
skill-id: work-item-calibration.1.0.0
---
# Work Item Calibration Workflow

Use this skill to establish the project's work item schema and workflow policy from evidence, never from assumption.

## When to use
- A confirmed profile is missing, or its `fields`, `states` or `transitions` are unset.
- A tracker (Azure DevOps, Jira, GitHub Issues) is in use and its configuration is the authority.
- A task lifecycle record needs the project's real states before routing.

## Scope
Write only `.agent-pack/profile.json`. Do not create tracker items, states or transitions.

## Process
1. Look for the real configuration before asking anything:
   - Azure DevOps: `az boards work-item show --expand relations`, `az devops invoke --area wit --resource workitemtypes`, a process export, or a checked-in process template.
   - Jira: workflow and field scheme exports, or `jira` CLI output.
   - GitHub Issues: labels, milestones and project fields.
   - Repository evidence: `.github/ISSUE_TEMPLATE/`, `docs/`, ADO YAML, an existing `.agent-pack/profile.json`.
2. Record what the evidence shows, with the source path or command for each value.
3. Ask the maintainer to confirm the business meaning of every state and transition. A state name in a config is not its meaning.
4. Write only confirmed values. Leave anything unconfirmed out and list it as an open question.
5. Validate: `python -m agent_pack_cli profile validate --target .`
6. Report the diff and the open questions.

## Required questions
Ask these before writing, and record the answer beside the value:
- Which tracker is authoritative, and where is its configuration?
- For each field: name, type, and whether it is required?
- For each state: what does it mean in this project's process?
- For each transition: who may make it, and what must be true first?
- Which states are terminal?
- Who confirms this schema, and on what date?

## Never invent
- A state, transition or field the evidence does not show is an open question, not a default.
- A plausible-looking workflow is worse than a missing one: the lifecycle gates read this profile.
- If the tracker is unreachable, ask the maintainer to paste the configuration. Do not reconstruct it from memory.

## Output shape
`.agent-pack/profile.json`:
- `fields`: `[{ "name": ..., "type": "string|number|boolean|date|enum|list|object", "required": true|false }]`
- `states`: `["..."]`
- `transitions`: `[{ "from": "...", "to": "..." }]`
- `confirmedBy`, `confirmedAt`: the maintainer and date that confirmed it.

The validator rejects states declared without transitions, transitions naming an unknown state, duplicate field names, and a missing `confirmedBy`/`confirmedAt`.

## Confirmation
Do not write until the maintainer has confirmed every value. Present the proposed profile and the open questions, then wait.

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `work-item-calibration.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "work-item-calibration.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: work-item-calibration.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
