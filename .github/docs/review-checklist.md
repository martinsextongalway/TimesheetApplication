# Review Checklist

The review checklist for Standalone Application.

Every review skill reads this file and reports each item as `PASS`, `WARN`, `FAIL`, or `N/A`.
Mark an item `N/A` when the technology is not present in the change. Never mark it `FAIL` for
being absent.

## How to Use
- Detect the technologies in the change first, then apply only the matching sections.
- Report findings by severity, with a file and line reference for each.
- A `FAIL` is a blocking issue. A `WARN` should be fixed. A `PASS` needs no comment.

## Correctness
- [ ] The change does what the task asked, and nothing unrelated.
- [ ] Edge cases are handled: empty, null, boundary, and error paths.
- [ ] No behavior change is left untested.

## Architecture and Boundaries
- [ ] The change respects the layer boundaries in `architecture.md`.
- [ ] No business logic sits in a transport or presentation layer.
- [ ] New dependencies point in the allowed direction.

## Contracts
- [ ] Public interfaces and API shapes are unchanged, or every caller is updated.
- [ ] Request and response shapes match on both sides of the boundary.
- [ ] Schema changes ship with a migration.

## Reliability and Errors
- [ ] Expected failures are handled, not thrown past the boundary.
- [ ] No swallowed errors; every caught error is recorded or re-raised.
- [ ] Async work is awaited or explicitly detached with error handling.

## Security
- [ ] Input is validated at the trust boundary.
- [ ] Authorization is checked, not just authentication.
- [ ] No secrets, tokens, or internal details leak into responses or logs.

## Performance
- [ ] No unbounded query, list, or loop over an unbounded collection.
- [ ] No repeated work that could be hoisted or cached.
- [ ] No accidental N+1 access pattern.

## Tests
- [ ] New behavior has a test that fails without the change.
- [ ] Tests assert observable behavior, not implementation details.
- [ ] No skipped, disabled, or order-dependent tests.

## Conventions
- [ ] Naming and structure follow `conventions.md`.
- [ ] No entry in `donts.md` is violated.
- [ ] Style follows `code-style.md` for anything the linter does not enforce.

## Reporting
Group findings by severity and reference the file and line for each:

```
FAIL  <file>:<line> — <what is wrong and what to do instead>
WARN  <file>:<line> — <what to improve>
PASS  <file> — <what was done well>
```

Profile emphasis: business logic in controllers, missing cancellation tokens, and unvalidated inputs.
