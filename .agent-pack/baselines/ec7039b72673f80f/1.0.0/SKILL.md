---
name: sdlc-gates-calibration
description: Use when the quality gates that must pass before merge or release need to be agreed, evidenced and linked to the skills that satisfy them
version: 1.0.0
skill-id: sdlc-gates-calibration.1.0.0
---
# SDLC Gates Calibration Workflow

Use this skill to agree what must pass before merge and before release, what evidence proves it, and which bundled skill produces that evidence.

## When to use
- A project has no agreed merge or release gates.
- A gate exists but nobody can say what evidence closes it.
- The task lifecycle reports missing mandatory evidence and the project has not defined what that evidence is.

## Scope
Write only:
- `.agent-pack/profile.json` (the `gates` section)
- the task record's evidence references, via `python -m agent_pack_cli task evidence`

Do not invent a gate, a skill or an evidence format.

## Process
1. Read the real pipeline: `azure-pipelines.yml`, `.github/workflows/`, build scripts, branch policies, release notes.
2. Read the lifecycle stages the gates must line up with: `agent_pack_cli/lifecycle.py` (`WORKFLOWS`).
3. List every gate the pipeline actually enforces, with the command or check that enforces it.
4. Ask the maintainer the questions below for each gate.
5. For each gate, link the bundled skill that produces its evidence, by exact catalog id.
6. Where no bundled skill matches, record the gap explicitly and name the manual step that closes it.
7. Write the confirmed gates to the profile and record the evidence reference on the task.
8. Verify: `python -m agent_pack_cli profile validate --target .` and `python -m agent_pack_cli task status <task-id>`.
9. Report the gates, the linked skills and the gaps.

## Required questions
- Which gates block a merge, and which block a release?
- For each gate: what command or check enforces it, and where does it run?
- What evidence closes the gate, and where is that evidence stored?
- Who may waive the gate, and what is recorded when they do?
- Which lifecycle stage does the gate belong to (`plan`, `review`, `implement`, `verify`)?
- Which bundled skill produces the evidence, if any?

## Linking a skill
- `python -m agent_pack_cli skills --browser` lists the catalog; `bundled_bundles/bundles.json` shows role coverage.
- Use the exact id, for example `generic:skill:review`.
- No match is a gap: record `"skill": null` and the manual step. A made-up id fails bundle validation.

## Output shape
`.agent-pack/profile.json`:
- `gates`: `[{ "name": ..., "stage": "plan|review|implement|verify", "evidence": ..., "skill": "<catalog id>"|null, "gap": "<manual step>"|null }]`
- `confirmedBy`, `confirmedAt`: the maintainer and date that confirmed the gates.

Task evidence:
- `python -m agent_pack_cli task evidence <task-id> --stage <stage> --ref <reference>`
- The lifecycle refuses `complete` while a mandatory stage has no evidence.

## Confirmation
Do not write until the maintainer has confirmed every gate, its evidence and its skill link. Present the proposed gates and the gaps, then wait.

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `sdlc-gates-calibration.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "sdlc-gates-calibration.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: sdlc-gates-calibration.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
