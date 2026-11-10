---
name: docs-calibration
description: Use when repository docs need to be aligned with real code and validated with the user before updates
knowledge_container:
  methodology: me-docs-calibration
  role: development-lead
  charter-heading: Scope
  tags: documentation, calibration, validation
  layers-headings:
    10-knowledge: Technology Focus
    20-methodology: Process
    30-assets: Required Validation Questions
  evaluations:
    knowledge:
      What repository documentation does this workflow calibrate?: Identifies only the documented target files and validation approach.
    boundary:
      Can this workflow update documentation without user validation of uncertain facts?: No; it preserves the documented validation requirement.
version: 1.0.0
skill-id: docs-calibration.1.0.0
---
# Docs Calibration Workflow

Use this skill to keep repository reference docs accurate.

## Scope
Update these files only after user validation:
- .github/docs/architecture.md
- .github/docs/conventions.md
- .github/docs/donts.md
- .github/docs/systems.md
- .github/docs/code-style.md
- .github/docs/review-checklist.md

## Process
1. Scan the repository structure and runtime entry points.
2. Read API routes, models, services, tests, and README files.
3. Draft inferred facts and assumptions for each target doc.
4. Ask the user concise validation questions for uncertain or ambiguous points.
5. Update each doc with verified information and mark unknowns clearly.
6. Run verification checks and report what changed.

## Required Validation Questions
Ask before writing if uncertain:
- Runtime scope: single service vs multi-service
- Auth model: current enforcement and intended boundary
- Deployment state: local-only vs active CI/CD
- Systems index policy: implemented-only vs roadmap-inclusive
- Sector/framework mapping: code-accurate vs aspirational
- Conventions style strictness and any team exceptions
- Code style: which rules the formatter or linter already enforces, so `code-style.md` does not repeat them
- Review checklist: which checks are blocking (`FAIL`) versus advisory (`WARN`), and which technologies the checklist must cover

## Output Requirements
- Keep content concrete and code-backed.
- Avoid stack sections that are not present unless explicitly marked N/A.
- Include a short assumptions section where user confirmation is pending.
- Verification command: python -m pytest -q

## Technology Focus
- Stack: python, fastapi
- Profile: python-fastapi
- Preserve existing repository terminology where possible.

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `docs-calibration.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "docs-calibration.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: docs-calibration.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
