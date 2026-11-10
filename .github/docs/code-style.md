# Code Style

Clean code guidelines for Standalone Application.

This is the shared reference every implementation and review skill reads. Keep it concrete and
code-backed: a rule earns its place only when a reviewer could point at a line and say it is
violated. Do not restate what the formatter or linter already enforces.

## Naming
- Files, classes, functions, and tests: define the exact casing and suffix rules.
- Booleans: define the affirmative prefix convention (`Is`, `Has`, `Can`).
- Avoid abbreviations, type suffixes in names, and repeating the type in member names.

## Functions and Modules
- One responsibility per function; define the size ceiling before a split is required.
- Prefer pure functions and explicit inputs over hidden state.
- Define the maximum nesting depth and the control-statement ceiling per function.

## Error Handling
- Define which failures are raised, which are returned, and which are logged and swallowed.
- Never swallow an error without recording it.
- Define the boundary where errors are translated into user-facing messages.

## Comments and Documentation
- Comment the why, not the what. Delete commented-out code.
- Public surface: define what must be documented and in what form.

## Dependencies and Boundaries
- Define what may import what, and where a new dependency must be declared.
- Prefer the standard library and existing helpers over a new dependency.

## Testing Expectations
- Define the test level required for each kind of change.
- Define the coverage policy and any excluded paths.

## Style Strictness
- State what the formatter or linter already enforces, so reviewers do not repeat it.
- State what is left to judgement.

## Assumptions
- List anything here that is not yet confirmed against the code.

Profile emphasis: solution/project layout, DTO mapping, and handler/service naming.
