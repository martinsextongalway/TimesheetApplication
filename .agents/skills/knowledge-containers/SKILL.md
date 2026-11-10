---
name: knowledge-containers
description: Use when a task needs organization, client, industry, solution, skill, role, method, or function knowledge referenced by .agent-pack/knowledge-containers.generated.json.
---

# Knowledge containers

Resolve repository knowledge references before answering or changing domain-specific work.

## Process

1. Read `.agent-pack/knowledge-containers.generated.json`.
2. Run `agent-pack knowledge --target . --check` before using time-sensitive content.
3. Match the task against each container's `container_id`, `name`, `description`, `relationships`, and `status`.
4. Resolve the selected container location:
   - For `pull`, join the repository root with `target_path`.
   - For `reference`, expand environment variables such as `%OneDriveCommercial%` in `source_ref`.
5. Read `container.yaml` and the `00` charter layer first.
6. Load only relevant layers:
   - `10` for facts, terminology, and context.
   - `20` for methods and processes.
   - `30` for templates and working assets.
   - `40` for decisions and rationale.
   - `50` for agent instructions and evaluation material.
7. Follow relationships only when the selected container points to knowledge needed by the task.
8. Warn when `review_by` is in the past.
9. Name the container id and version used in the response or work note.

## Freshness

Treat `update-available`, `customized-update-available`, `missing`, and `source-missing` from the check command as blockers until the user confirms how to proceed. For `refresh-due`, warn the user before relying on time-sensitive content.

If a referenced path is unavailable, ask the user to restore the OneDrive shortcut or run `agent-pack knowledge --target . --check`.
