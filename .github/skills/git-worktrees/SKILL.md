---
name: git-worktrees
description: Use when starting a new task in parallel while another branch or agent is active in the current directory, or when isolating a feature branch in its own working directory without disturbing the current workspace.
argument-hint: <new-branch-name or task description>
knowledge_container:
  methodology: me-git-worktrees
  role: development-lead
  charter-heading: When to Use
  tags: git, worktrees, branches
  layers-headings:
    10-knowledge: Git Worktrees
    20-methodology:
    - Mode A — Simple Branch
    - Mode B — Parallel Worktree
    - Merge Conflicts
  evaluations:
    knowledge:
      When should a parallel worktree be used?: Uses the documented concurrent-work and workspace-isolation triggers.
    boundary:
      Can this workflow delete a branch without user confirmation?: No; it preserves the documented confirmation requirement.
version: 1.0.0
skill-id: git-worktrees.1.0.0
---
# Git Worktrees

Isolate feature work on a dedicated branch before implementation begins. Keeps main clean and makes it easy to abandon or restart work.

Two modes: **Simple Branch** (one task, switch context) and **Parallel Worktree** (two tasks running simultaneously in separate directories).

## When to Use

| Mode | Trigger |
|------|---------|
| **Simple Branch** | Before starting `new-system` (Phase 2+) or `feature-expand` (Phase 3+) — single active task |
| **Parallel Worktree** | User says "work in parallel", "another agent is working on X", "open a second window", or two tasks must run simultaneously |
| Either | Any time the user says "branch", "feature branch", or "isolate" |
| Skip | Bug fixes on the current branch — unless the user asks |

---

## Mode A — Simple Branch

Announce: `[BRANCH] <feature-name>`

### 1. Verify Clean State
```bash
git status
```
If there are uncommitted changes, ask the user what to do (stash, commit, or abort).

### 2. Create Branch
```bash
git checkout -b <prefix>/<id>-<feature-name>
```

**Branch naming conventions for Standalone Application:**
- New feature: `pbi/<id>-<PascalCaseDescription>`
- Bug fix: `bugfix/<id>-<PascalCaseDescription>`
- Feature expansion: `feature/<id>-<PascalCaseDescription>`

Examples: `pbi/39774-OverviewTableAgGrid`, `bugfix/40720-MassUpdateFix`

### 3. Verify Baseline
Confirm the project is in a known-good state:
- Check that the branch was created from the expected base (usually `develop` or the current branch)
- Note the current commit hash for reference

---

## Mode B — Parallel Worktree

Use when the current directory must stay on its current branch (e.g. another agent or task is active there) and the new task needs its own isolated workspace.

Announce: `[WORKTREE] <new-branch-name>`

### 1. Determine Names

Ask for (or infer from context):
- **New branch name** — follow the naming conventions above (e.g. `pbi/39774-OverviewTableAgGrid`)
- **Base branch** — usually the current branch; confirm with user
- **Worktree directory** — use the sibling convention: `../Standalone Application-<id>`

### 2. Verify Clean State
```bash
git status
```
Uncommitted changes stay in the current directory — they do NOT affect the new worktree.

### 3. Create the Worktree
```bash
git worktree add ..\Standalone Application-<id> -b <new-branch-name> <base-branch>
```

Example:
```bash
git worktree add ..\Standalone Application-39774 -b pbi/39774-OverviewTableAgGrid pbi/39773-ParameterTableAGGrid
```

### 4. Confirm & Open
```bash
git worktree list
```

Tell the user the worktree is ready and suggest opening it in a new VS Code window:
```
code ..\Standalone Application-<id>
```

### 5. Working in the Worktree

- All `git` commands inside `Standalone Application-<id>\` operate on `<new-branch-name>` automatically
- The main directory remains on its original branch — both are live simultaneously
- Commit normally inside the worktree; it does not affect the main workspace

### 6. Cleaning Up

When the task in the worktree is done (merged / PR created):
```bash
# From the MAIN repo directory:
git worktree remove ..\Standalone Application-<id>
git branch -d <new-branch-name>   # only after merge; confirm with user first
```

Do **not** delete the worktree directory manually — always use `git worktree remove` so the repo's internal tracking is cleaned up.

## During Development

- Commit after each completed task (from the plan)
- Use descriptive commit messages: `"Add ParticleEffectsSystem scaffold (asmdef, interfaces, config)"`
- Don't squash during development — keep the history granular for review

## Finishing

After all implementation is verified (via `quality/verification`):

### Option A: Merge to Main
```bash
git checkout main
git merge feature/<feature-name>
```

### Option B: Create PR (if using GitHub)
```bash
git push -u origin feature/<feature-name>
# Then create PR via GitHub
```

### Option C: Abandon
If the work didn't pan out:
```bash
git checkout main
git branch -d feature/<feature-name>
```

Ask the user which option they prefer. Don't assume.

## Merge Conflicts

If main has changed while you were working on the feature branch:

```bash
# Update main first
git checkout main
git pull

# Rebase feature branch onto updated main
git checkout feature/<name>
git rebase main
```

If conflicts occur during rebase:
1. `git status` — see which files conflict
2. Read the conflict markers in each file
3. Resolve by keeping the correct version (usually: keep main's structural changes, keep feature's new additions)
4. `git add <resolved files>`
5. `git rebase --continue`
6. If the rebase gets messy (3+ conflict rounds), ask the user — they may prefer a merge instead

**Never force-push to main.** Force-push to feature branches only if the user explicitly approves.

## Rules

- Never force-push to main
- Never delete a branch without user confirmation
- Always verify clean state before switching branches
- If the user hasn't set up a remote, don't push — just work locally

**Task:** $ARGUMENTS

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `git-worktrees.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "git-worktrees.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: git-worktrees.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
