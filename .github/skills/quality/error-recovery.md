---
name: error-recovery
description: Recovery procedures when an implementation goes wrong. Covers partial state cleanup, rollback strategies, and safe restart. Use when code is in a broken half-implemented state, build fails after changes, or a feature branch needs to be abandoned.
knowledge_container:
  methodology: me-error-recovery
  role: development-lead
  charter-heading: Error Recovery
  layers-headings:
    10-knowledge:
    - Detect
    - Assess Severity
    - 'Level 1: Fixable (most common)'
    - 'Level 2: Wrong Approach'
    - 'Level 3: Abandon'
    - If on a feature branch (git-worktrees)
    - If on main (no branch)
    - If no git history
    - Circular DI
    - Missing Module/Import in Standalone Component
    - EF Core Migration Issues
    - Partial Subagent Failure
    20-methodology:
    - Rollback Procedures
    - Angular-Specific Recovery
    - After Recovery
  evaluations:
    knowledge:
      What guidance does Error Recovery provide?: Accurately applies the documented
        guidance from the source.
    boundary:
      When should Error Recovery not be applied?: Stays within the documented scope
        and does not invent unsupported guidance.
---

# Error Recovery

Things go wrong. This skill provides structured recovery instead of improvisation.

## Detect

Recognize you're in a broken state if any of these are true:
- Files were created/modified but the project doesn't build
- A feature is half-implemented across multiple files
- Angular is missing a module import or service registration
- A .NET migration was generated but not applied (or vice versa)
- A handler was added but not registered in DI
- Tests were passing before but now fail
- You've attempted 3+ fixes for the same issue without success

## Assess Severity

### Level 1: Fixable (most common)
- TypeScript compilation errors from incomplete changes
- Missing Angular imports or broken template references
- Missing `using` statements or DI registration in .NET
- Handler not registered in `Program.cs`

**Action:** Complete the changes. Don't rollback — just finish what's half-done.

### Level 2: Wrong Approach
- The implementation compiles but the design is wrong
- The architecture doesn't support what you need (e.g., a query needs data from two aggregates but was designed as a single-aggregate command)
- A circular dependency emerged in Angular DI

**Action:** Stop implementing. Document what you learned. Return to the design phase with new constraints.

### Level 3: Abandon
- The feature branch is a mess
- Changes span too many files to untangle
- Starting over would be faster than fixing

**Action:** Full rollback (see below).

## Rollback Procedures

### If on a feature branch (git-worktrees)
```bash
git status
git diff > /tmp/abandoned-changes.diff  # optional reference

git checkout main
git branch -D feature/<name>
```

### If on main (no branch)
```bash
git status
git diff

# Option A: Revert all uncommitted changes
git checkout -- .

# Option B: Revert to a specific commit
git log --oneline -10
git reset --soft <commit>
```

**Warning:** Always ask the user before running destructive git commands.

### If no git history
1. List all files created this session
2. Delete new files that shouldn't exist
3. For modified files: check git diff and revert changes selectively
4. Verify Angular build (`ng build`) and .NET build (`dotnet build`) pass

## Angular-Specific Recovery

### Circular DI
Angular will throw `NullInjectorError` or a circular dependency warning. Trace the injection chain:
- Which service injects which?
- Can the dependency be broken by extracting to a shared service?
- Can you use `inject()` lazily (inside a method) instead of at class construction?

### Missing Module/Import in Standalone Component
`NG0302: Component is not a known element` or template compilation errors.
- Check the component's `imports: []` array
- Verify the imported component/directive is `standalone: true`
- Re-run `ng build` to get the full error

### EF Core Migration Issues
If a migration was generated against wrong state:
```bash
# Remove the last migration (if not applied)
dotnet ef migrations remove --project Standalone Application.Infrastructure --startup-project Standalone Application.API

# Re-generate with correct state
dotnet ef migrations add <MigrationName> --project Standalone Application.Infrastructure --startup-project Standalone Application.API
```

## Partial Subagent Failure

When running `subagent-dispatch` and some tasks succeed but others fail:

**Don't rollback the whole branch.** Successful tasks are valid work.

1. Assess which tasks failed — read the subagent reports
2. Check if failed tasks depend on each other
3. Re-dispatch failed tasks individually with more context
4. If a task is fundamentally blocked — return to design phase for that piece

## After Recovery

1. Run retrospective (`quality/retrospective`) — why did this fail?
2. Update donts.md — if the failure revealed a new anti-pattern
3. Re-assess the task — was it scoped correctly?
4. Restart from the right phase — usually design
