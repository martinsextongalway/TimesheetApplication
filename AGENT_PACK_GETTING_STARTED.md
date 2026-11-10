# Agent Pack Getting Started

## Beginner Path

From your repository root, preview the starter setup first:

```powershell
agent-pack setup --starter --hosts copilot,cursor --dry-run
```

Prerequisites: Python 3.10 or newer and the `agent-pack` CLI already available on
PATH. If the command is unavailable, ask your maintainer to provision the CLI;
do not run a project script or install dependencies just to start onboarding.
Choose `copilot`, `cursor`, or both with `--hosts`; each host is checked separately.
Review the proposed files, conflicts, and local telemetry policy before applying:

```powershell
agent-pack setup --starter --hosts copilot,cursor
```

Apply requires interactive confirmation. A non-interactive apply requires `--yes`
after you have reviewed the preview. Preserve customized files and resolve conflicts
explicitly; starter setup is not permission to overwrite them or install the full catalog.
For an explicitly approved unattended apply, use
`agent-pack setup --starter --hosts copilot,cursor --non-interactive --yes`.
The portable onboarding skill is installed at `.agents/skills/onboarding/SKILL.md`
with stable identifier `onboarding.1.0.0`.

Check progress and evidence from the repository root:

```powershell
agent-pack onboarding status --target .
agent-pack onboarding summary --target .
```

Open a fresh chat in your selected host:

- **GitHub Copilot:** select **Orchestrator** in the agent picker.
- **Cursor:** use the installed auto-attached rule in a fresh chat. If rule attachment
  cannot be observed, retain activation unverified and report the missing evidence.

Use this prompt in either host:

> Start repository onboarding. Understand this repository, then suggest one bounded simplification review target and wait for my confirmation.

Expect a short repository summary with file evidence, prerequisites, and separate
lists of commands found versus commands actually executed. Then confirm the proposed
review target, choose another, or stop. Setup approval is not review consent. Review
inspects callers and nearby tests, may find nothing worth simplifying, and applies
no fixes. Dependency installation and side-effecting commands need a separate decision.

Installed files establish presence, not host activation. Keep each capability's
activation unverified until independent host evidence is available; even a successfully
exercised workflow does not certify other capabilities. Staged workers, commands,
MCPs, and hooks are not active merely because their files exist. Agent instructions
do not enforce hooks or CI gates. Missing required docs remain blocking readiness gaps.

### Optional Progress And Controls

The status and summary commands above are read-only. Before an agent runs any record
or feedback command, it must explain the local writes and obtain separate explicit
user permission for local progress. Setup, telemetry, and review consent do not
authorize progress writes. Declining recording does not block onboarding.

Only after that permission, record observed milestones with the actual host,
`copilot` or `cursor`; the default source is `agent-reported`:

```powershell
agent-pack onboarding record --host copilot --milestone workflow_started
```

Milestones are `workflow_started` (workflow began), `understanding_completed`
(summary and unresolved prerequisites delivered), `review_target_confirmed`
(target explicitly approved), and `review_completed` (confirmed review delivered,
even with no findings). `review_target_confirmed` requires `--confirm` and actual
explicit user approval of the target and boundaries, observed before recording.
After an observed explicit feedback answer, record only the chosen outcome,
`useful`, `not_useful`, or `skipped`:

```powershell
agent-pack onboarding feedback --host copilot --outcome useful --confirm
```

Never set human-confirmed flags from silence, defaults, or setup approval. No answer
means no feedback record, not `skipped`. `--source host-observed` requires `--ref`
and `--confirm` plus actual independent host evidence and permission to record it.
The CLI cannot independently validate host evidence; status retains activation unverified.

Local operational progress writes `.agent-pack/onboarding.json` even when telemetry
is disabled. Optional analytics write `.ai/onboarding.db` only when telemetry is
enabled; there is no NDJSON, remote collection, or Git identities.

Choose analytics policy explicitly when applying a reviewed setup preview:

- `agent-pack setup --starter --hosts copilot,cursor --telemetry` explicitly enables
  local analytics in `.ai/config.json`, preserving other config fields.
- `agent-pack setup --starter --hosts copilot,cursor --no-telemetry` disables
  analytics without deleting data.
- Without either flag, existing policy is preserved and new installs are disabled.

Preview removal with `agent-pack onboarding uninstall --dry-run`. Only after
reviewing that preview and explicitly approving removal, apply with
`agent-pack onboarding uninstall --yes`. It removes only unchanged owned starter
assets and preserves `.ai`, session/history files, and custom files.

## Advanced Path

The remaining guide covers advanced/full installation, governance, role bundles,
and maintenance. It is not a prerequisite for the beginner session, and its inventory
does not mean every item was selected, installed, or activated by starter setup.

Project: Standalone Application
Profile: dotnet

## What Was Installed
- Host orchestration instructions
- Core prerequisite docs in .github/docs
- Skills in .github/skills tailored by your setup answers
- Tier 1 capabilities (agents, commands, hooks, MCPs, contexts, manifests) staged under .agent-pack/components - see .github/orchestrator/CAPABILITIES.md
- Agent packs, if any matched this repository - see .github/orchestrator/PACKS.md
- Manifest at .agent-pack/manifest.generated.json
- Knowledge container resolver at .agents/skills/knowledge-containers/SKILL.md
- Stable skill identifiers and measurement instructions in installed `SKILL.md` files
- Project profile at .agent-pack/profile.json (create it, then have a maintainer confirm it)
- Task records at .agent-pack/tasks/ and update snapshots at .agent-pack/rollback/

## Tier 1 Capabilities

Every install stages the orchestrator-bundled set under `.agent-pack/components/`:

| Folder | Contents |
|---|---|
| `agents/` | Worker agents (aitmpl paths, plus `ecc/` for ECC-only agents) |
| `commands/` | Human entry points (review, plan, epic, session, cost, harness) |
| `hooks/` | Hook configs and metadata - staged, not enforced until registered and verified |
| `mcps/` | MCP server configs |
| `contexts/` | Mode preambles (dev, review, research) |
| `manifests/` | ECC install manifests, for reference |

`.github/orchestrator/CAPABILITIES.md` is generated from the same baseline, so it never
drifts from what installed. Nothing is auto-registered with the host: import MCP configs
into your editor's MCP settings and hook configs into your hook configuration yourself.

Route to a **skill**; the skill dispatches to a **worker**. Never route directly to an agent.

## Who Does What

- **Maintainer** (platform engineer, tech lead or product manager): runs `setup`, `profile`, `bundles`, `doctor`, `explain`, `update`, `update-skills` and `rollback`. This is the person who reruns the CLI when a new version is available.
- **Team member**: never runs the CLI. You get the installed files in the repo and use the agents and skills in your editor. If something looks broken, run `agent-pack doctor --target .` and send the output to the maintainer.
- **Task commands** (`agent-pack task ...`) are driven by the agent during a task, not typed by hand.

## Governed Workflow

Run these from the repository root. All take `--target` and default to the current folder.

| Command | Purpose |
|---|---|
| `validate` | Docs and host reference checks, plus warnings for missing or hand-edited managed skills. |
| `doctor` | `validate` plus manifest, host and skill dependency checks. Reports BLOCKING (exit 1), ADVISORY and SKIPPED, each with a remedy. |
| `explain` | Effective configuration with owner/source/version per item, classed core, pack, managed-cache or local. Flags hand-edited and missing skills. |
| `bundles list\|resolve\|install --role R [--tag T]` | Show or install the curated role bundle (baseline plus role plus tags) and where each item came from. `install` writes agents, commands and MCPs under `.agent-pack/components/`; skills install via `skills --browser --role`. |
| `agents --browser` | Browse the bundled agents with an installed/not-installed badge. `--select <id>` installs by id; `--role <role>` installs a role's agents directly. |
| `profile validate\|explain` | Validate `.agent-pack/profile.json`: typed fields, states with transitions, `confirmedBy`/`confirmedAt`, and a `binding: {project, team}` that needs no git repo. |
| `update`, `update-skills` | Refresh the orchestrator and skills. A real run snapshots managed files to `.agent-pack/rollback/` first. |
| `rollback --list`, `rollback --apply [id\|latest]` | Restore snapshotted files if they are unchanged since the update. Hand-edited files are skipped and reported. |
| `task start\|status\|answer\|scope\|action\|evidence\|pause\|resume\|cancel\|complete` | Task lifecycle records in `.agent-pack/tasks/<id>.json`. |

Typical flow:

1. `install`, then `doctor` and `explain` to confirm the baseline.
2. `bundles resolve --role <dev|qa|po|ba|designer|architect|sre|security|data> --tag <tag>` to see what a role would get.
3. Write `.agent-pack/profile.json` and have a maintainer confirm it, then `profile validate`.
4. `task start --intent <criteria_review|implementation> --entry <broad|direct>`. An unknown intent asks a question; answer with `task answer`.
5. Record evidence per stage with `task evidence <id> --stage <name> --ref <ref>`. `task complete` and `task action` are refused until every mandatory stage has evidence, and write stages also need the `review` gate.
6. Before updating, run `update-skills --dry-run`; if an update misbehaves, `rollback --apply latest`.

Workflows: `criteria_review` (gather_criteria, review, report) and `implementation` (plan, review, implement, verify). Broad entry adds a mandatory `prepare_scope` stage; gates are otherwise identical. Tasks store an intent label and evidence references, never prompt text, and freeze the resolved versions and controls at start.

Known limits: rollback does not cover agents, MCP configs, telemetry files, newly created files or the `update` knowledge-resolver skill; the intent table is fixed; a `blocked` task must be restarted; profile binding is checked for shape only, not against an access source.

## CLI Runtime Prerequisites

1. Python 3.10 or newer is installed and available on PATH.
2. You are running commands from the repository root.

Quick check:

- `python --version`

## Standard User Workflow

Install the command once with `python -m pip install -e .` from the Agent Pack CLI checkout, not the target project. Then, from your project folder:

```powershell
agent-pack web --target .
```

1. If the project needs orchestration, click **Start guided setup** and complete the terminal prompts for your host tool, project profile, and verification command. Use `sandbox` to preview or `in-place` for the live project. To select skills separately, answer **Install skills?** with `no` and **AITMPL skills mode** with `none`. Reopen the dashboard after setup. Skip this step for skills-only use.
2. Click **Browse skills**. Choose **Current user** for skills across projects, or **Repository** for project-specific skills, and select your target tools.
3. Stay in **Approved & testing** and select cards marked **Approved**. **For testing** cards are not yet approved. Do not bulk-select the default view for an approved-only installation.
4. Click **Continue**, review any merge choices, and check the terminal summary for installed or skipped skills and their destinations. Dashboard browsing and merge review stay in the same tab.
5. Confirm your agent tool can find the installed skills. Reload it if needed. Use **Explore all skills** only when you want to look beyond the guided set.

Open the user-scoped picker directly when project setup is already complete or unnecessary:

```powershell
agent-pack skills --target . --browser --scope user
```

User skills use `~/.agents/skills`, or `~/.claude/skills` for Claude. The browser otherwise defaults to repository scope. Approvals come from `kc.yml` or `kc.yaml`, including inherited parent-folder values; restart the web CLI after those files change.

## Prerequisites Explained

1. architecture.md
- Purpose: defines structural boundaries and flow.
- Why it matters: orchestration is only as good as system context.
- Profile focus: service boundaries, request/handler flow, and data contract ownership.

2. conventions.md
- Purpose: defines naming, organization, and quality expectations.
- Why it matters: reduces drift and review churn.
- Profile focus: solution/project layout, DTO mapping, and handler/service naming.

3. donts.md
- Purpose: captures anti-patterns discovered by the team.
- Why it matters: prevents repeat incidents.
- Profile focus: business logic in controllers, missing cancellation tokens, and unvalidated inputs.

4. systems.md
- Purpose: index of features/modules and their locations.
- Why it matters: lets agents load only relevant context quickly.

## Effective Usage

1. Start prompts with intent, scope, and acceptance criteria.
2. Let the orchestrator classify and size before implementation.
3. Keep docs updated when behavior or architecture changes.
4. Run validation and automated tests before completion claims.
5. Use sandbox mode in new repos, then switch to in-place once validated.
6. If you use external skill catalogs, re-run install whenever the catalog changes.

## Suggested First Commands

- Install sandbox:
  python -m agent_pack_cli.cli install --host copilot --mode sandbox
- Validate repo:
  python -m agent_pack_cli.cli validate
- Health check (blocking vs advisory, with remedies):
  python -m agent_pack_cli.cli doctor
- Explain effective configuration and provenance:
  python -m agent_pack_cli.cli explain
- Show a role bundle before installing:
  python -m agent_pack_cli.cli bundles resolve --role dev --tag python
- Validate the confirmed project profile:
  python -m agent_pack_cli.cli profile validate
- List update snapshots and restore the latest:
  python -m agent_pack_cli.cli rollback --list
  python -m agent_pack_cli.cli rollback --apply latest
- Print onboarding guidance:
  python -m agent_pack_cli.cli intro --stack-profile dotnet
- Inspect available telemetry datasets:
  python -m agent_pack_cli.cli telemetry available
- Query one skill's telemetry events:
  python -m agent_pack_cli.cli telemetry query --skill-name <skill-name.version> --json
- List agent packs and the agents they bring:
  python -m agent_pack_cli.cli packs
- Export versioned generic and third-party skill/agent ZIPs:
  python -m agent_pack_cli.cli export --distribution all
- Refresh item versions after updating provider files:
  python -m agent_pack_cli.cli catalog-refresh --distribution third-party-aitmpl --dry-run
- Publish refreshed item versions and release artifacts:
  python -m agent_pack_cli.cli publish-distribution --distribution generic --dry-run
- Preview administrator synchronization of upstream provider repositories:
  python -m agent_pack_cli.cli admin-sync
- Find and install skills by requirement:
  python -m agent_pack_cli.cli skills --target .
- Browse and reference knowledge containers:
  python -m agent_pack_cli.cli knowledge --target . --source "<folder-or-sharepoint-url>" --browser

## Skill Discovery

Use `agent-pack skills --target .` when you need one or more bundled skills without running the full installer.

Add `--browser` to choose skills from a searchable local web page instead of the terminal list.
The picker asks which tools should load the skills. Portable, Cursor, Copilot, and BeMind use `.agents/skills`; Claude uses `.claude/skills`.

1. Describe the work you need help with.
2. Select matching skills by number or name.
3. In browser mode, toggle between repository and user scope. Repository scope is the default and preserves the established skill root.
4. Re-run with `--force` when you want to refresh an existing skill.

Use `--query`, `--select`, and `--scope` together for a non-interactive run. Use `--dry-run` to preview destinations. Browser mode starts on **Approved & testing**; choose **Explore all skills** to browse the wider catalog. Testing candidates are not approved skills.

## Agent Packs

If .github/orchestrator/PACKS.md exists, this repository has one or more agent packs installed. Each pack is a specialist team with its own lead agent, reference docs, and tooling scripts.

1. Read PACKS.md for the agent catalog and the npm scripts / dev dependencies the pack expects.
2. Route domain work to the pack's lead agent rather than the generic skill routes.
3. Pack MCP configs are staged under .agent-pack/components/mcps/packs and must be imported into your editor's MCP settings manually.

## PowerShell Module Repositories

Use this flow when your repository is a PowerShell module (`.psd1`/`.psm1`):

1. Install with auto detection:
- `python -m agent_pack_cli.cli install --host copilot --mode sandbox --project-type auto --tech-stack powershell,pester --verification-command "Invoke-Pester"`
2. Or pin the repository type explicitly:
- `python -m agent_pack_cli.cli install --host copilot --mode sandbox --project-type powershell-module --tech-stack powershell,pester --verification-command "Invoke-Pester"`
3. Verify module quality after generation:
- `Invoke-Pester`
- `Invoke-ScriptAnalyzer -Path . -Recurse`

When `--project-type auto` is used, module markers are detected from `*.psd1` or `*.psm1` files.

## Minimum Command Parameters

- install: none required (defaults to `--target . --host copilot --mode sandbox`)
- validate: none required (defaults to `--target .` and all hosts)
- doctor: none required (defaults to `--target .` and all hosts)
- explain: none required (defaults to `--target .`)
- bundles list: none required; bundles resolve requires `--role`
- profile validate: none required (reads `.agent-pack/profile.json`)
- rollback: none required; `--list` or `--apply [id|latest]`
- task start: requires `--intent`; other task actions require a task id
- intro: none required (defaults to `--stack-profile auto`)
- update: none required (defaults to `--target . --host copilot --mode in-place`)
- update-skills: none required (defaults to `--target . --host copilot --mode in-place`)
- skills: none required (searches bundled skills and prompts for selection and scope)
- telemetry available: none required (defaults to `--target .`)
- telemetry query: none required (defaults to `--target . --limit 20`)

## Skill Value Measurement

Installed `SKILL.md` files include a stable `skill-id` and instructions to record telemetry with that identifier. New text artifacts created by a skill may receive an `AI-Skill:` marker; existing files and formats without safe comment syntax are not changed for provenance. Inspect `.agent-pack/manifest.generated.json` to audit installed skill IDs.

For BeMind/OpenCode, `--bemind-value-measurement-plugin` installs an optional fallback telemetry plugin. It records an `orchestrator` fallback event only when it did not observe a successful direct telemetry command.

## Docs Calibration Skill

After opening the repo in your editor, run:

- `/docs-calibration`

This skill scans the codebase, asks targeted validation questions, and updates:
- .github/docs/architecture.md
- .github/docs/conventions.md
- .github/docs/donts.md
- .github/docs/systems.md

## Calibration Skills

Run these in chat after install. Each one inspects the real repo, asks the maintainer to confirm meaning, and writes the confirmed result. None of them invent values.

- `/work-item-calibration`: confirms work item fields, states and transitions, and writes them into `.agent-pack/profile.json`.
- `/coding-standards-calibration`: confirms coding standards and clean-code expectations into `.github/docs/conventions.md` and `.github/docs/donts.md`, and records which bundled skills implement them.
- `/sdlc-gates-calibration`: confirms the quality gates and the evidence each gate needs. It links a matching bundled skill where one exists and records the gap where none does.

## Web Dashboard

`agent-pack web` opens the dashboard. It has cards for Update, Install from scratch, Install skills, Install knowledge, Health check (`doctor`), Explain configuration and List rollbacks. Each card hands off to the CLI and prints in the terminal. `task` and `profile` are CLI-only.

To preselect a role bundle in the skill picker, pass `--role` and `--tag`:

```powershell
agent-pack skills --target . --browser --role dev --tag python
```

Recommended skills are ticked and badged **Role bundle**. Nothing is installed until you submit the picker.
