---
name: telemetry-insights
description: Query repository telemetry data and identify what telemetry datasets are currently available.
knowledge_container:
  skill: sk-telemetry-insights
  role: development-lead
  charter-heading: Telemetry Insights
  layers-headings:
    10-knowledge:
    - What It Does
    - Notes
    20-methodology: Typical Workflow
    30-assets: Commands
  evaluations:
    knowledge:
      What guidance does Telemetry Insights provide?: Accurately applies the documented guidance from the source.
    boundary:
      When should Telemetry Insights not be applied?: Stays within the documented scope and does not invent unsupported guidance.
version: 1.0.0
skill-id: telemetry-insights.1.0.0
---
# Telemetry Insights

Use this skill when you need evidence from repository telemetry.

## What It Does
- Lists available telemetry datasets (SQLite tables, NDJSON event files, task-type and SDLC enums).
- Queries TaskExecution records with optional filters.
- Produces human-readable or JSON output for follow-on automation.

## Commands
- Show available telemetry:
  - `agent-pack telemetry available --target .`
  - JSON output: `agent-pack telemetry available --target . --json`
- Query telemetry events:
  - `agent-pack telemetry query --target . --limit 20`
  - Filter example:
    - `agent-pack telemetry query --target . --task-type BUG_FIX --sdlc-phase DEVELOPMENT --success true --limit 50`

## Typical Workflow
1. Run `available` first to confirm what data exists.
2. Run `query` with narrow filters (`task-type`, `agent-name`, `since`, `until`) for faster interpretation.
3. Use `--json` when piping into scripts, reports, or dashboards.
4. Correlate repeated failure patterns with docs and skill updates.

## Notes
- Telemetry runtime is generated at `.ai/telemetry.py` during install/update.
- If telemetry assets are missing, run `agent-pack update` or `agent-pack update-skills`.

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `telemetry-insights.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "telemetry-insights.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: telemetry-insights.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
