---
name: coding-standards-calibration
description: Use when a project's coding standards and clean-code expectations need to be agreed and written into the conventions and donts docs
version: 1.0.0
skill-id: coding-standards-calibration.1.0.0
---
# Coding Standards Calibration Workflow

Use this skill to turn the team's real coding expectations into the two docs agents read, and to name the bundled skills that implement them.

## When to use
- `.github/docs/conventions.md`, `.github/docs/donts.md`, or `.github/docs/code-style.md` is missing, stale or aspirational.
- A new project or team needs its standards agreed before agents write code.
- A review keeps raising the same point that no doc states.

## Scope
Write only:
- `.github/docs/conventions.md`
- `.github/docs/donts.md`
- `.github/docs/code-style.md`

Do not create other docs. Do not restate what the linter or formatter already enforces.

**Boundary with `docs-calibration`:** this skill agrees the standards with the maintainer and
writes them. `docs-calibration` aligns the docs with the code when they drift. If the standards
are already agreed and only need re-checking against the code, use `docs-calibration` instead.

## Process
1. Read the code, not the intent: sample the real modules, tests and CI config.
2. Read the existing docs and mark each line as code-backed, aspirational or stale.
3. Ask the maintainer the questions below; record the answer for each.
4. Write the confirmed answers into the existing headings, keeping the current structure.
5. Record which bundled skills implement each standard (see Skill coverage).
6. Verify: `python -m agent_pack_cli validate --target .` and `python -m pytest -q`.
7. Report what changed and what is still unconfirmed.

## Required questions
- Naming: what do modules, classes, functions and tests get called here?
- Structure: where does a new module go, and what may import what?
- Error handling: which errors are raised, which are returned, which are logged and swallowed?
- Review expectations: what must a reviewer check before approving?
- Style strictness: what does the formatter or linter already enforce, and what is left to judgement?
- Exceptions: which rules have agreed exceptions, and who granted them?
- Donts: which practices are banned outright, and why?
- Code style: which clean-code rules belong in `code-style.md` rather than `conventions.md`? Keep
  `conventions.md` for naming and structure, and `code-style.md` for function size, error handling,
  comments, and dependency rules.

## Skill coverage
For each standard, name the bundled skill that implements it, using the exact catalog id:
- `python -m agent_pack_cli skills --browser` lists the catalog.
- `agent_pack_cli/bundled_bundles/bundles.json` shows which ids a role receives.
- Record the mapping in a `## Skill coverage` section: standard -> skill id.
- A standard with no matching skill is recorded as a gap, not left blank.

## Output requirements
- Keep every line concrete and code-backed; mark unknowns as open questions.
- Keep the existing headings: Naming, Structure, Reliability and Errors, Testing Standards, Style Strictness, Assumptions.
- Keep donts under: Architecture Boundaries, Contract Stability, Validation and Safety, Data and I/O, Testing Discipline, Assumptions.
- Keep code-style under: Naming, Functions and Modules, Error Handling, Comments and Documentation, Dependencies and Boundaries, Testing Expectations, Style Strictness, Assumptions.
- State the positive target; a dont earns its place only when it cannot be phrased as a convention.

## Confirmation
Do not write until the maintainer has confirmed each standard and each dont. Present the proposed text and the open questions, then wait.

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `coding-standards-calibration.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "coding-standards-calibration.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: coding-standards-calibration.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
