---
name: test-authoring
description: Use when adding or changing tests and the level, structure, and quality of the test must follow the repository's own expectations.
version: 1.0.0
skill-id: test-authoring.1.0.0
---
# Test Authoring

Write tests that fail when the behavior breaks and pass when it works. The level and structure
come from the repository; this skill holds the rules that apply at every level.

**Core principle:** A test that cannot fail proves nothing. Write it, watch it fail, then make it
pass.

## Pre-Flight

1. Read `.github/docs/conventions.md` — test naming and file layout.
2. Read `.github/docs/code-style.md` — testing expectations and coverage policy.
3. Read `.github/docs/donts.md` — testing anti-patterns to avoid.

## The Cycle

1. **Write the test first.** It must fail for the right reason before any implementation exists.
2. **Run it.** Confirm it fails, and that it fails on the assertion, not on a setup error.
3. **Implement** the smallest change that makes it pass.
4. **Run it again.** Confirm it passes.
5. **Refactor** with the test green.
6. **Verify the test catches the bug.** Revert the fix, confirm the test fails, restore the fix,
   confirm it passes. A test that passes both ways catches nothing.

## Choosing the Level

| What you are testing | Level |
|----------------------|-------|
| A pure function or a single unit of logic | Unit |
| A component's rendered behavior | Component |
| A real boundary: HTTP, database, or service wiring | Integration |
| A user journey through the running app | End to end |

Test at the lowest level that can catch the failure. Push a test up a level only when the lower
level cannot observe the behavior.

## Quality Rules

- Assert observable behavior, not internal state.
- One behavior per test. A test name that needs "and" is two tests.
- Each test sets up its own data. No test depends on another's leftovers.
- Use semantic selectors, not CSS classes or positions.
- Mock only what you do not own. Do not mock the thing under test.
- Cover the error paths and the boundaries, not just the happy path.
- No skipped, disabled, or commented-out tests.

## Common Mistakes

| Mistake | Fix |
|---------|-----|
| Testing implementation details | Assert what the caller or user observes |
| Brittle selectors | Use stable, semantic selectors |
| Shared state between tests | Set up per test, tear down per test |
| Mocking the unit under test | Mock only external dependencies |
| A test that passes without the fix | Verify the red-green cycle |

## Subskills

- `tdd-workflow` — the full tests-first workflow with coverage targets.
- `integration-testing` — the repository's integration-test infrastructure and patterns.
- `e2e-testing` — the repository's end-to-end framework, page objects, and flake control.

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `test-authoring.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "test-authoring.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: test-authoring.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
