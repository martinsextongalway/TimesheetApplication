---
name: docs-sync
description: Auto-update architecture documentation after feature changes. Updates architecture.md, systems.md, and conventions.md to reflect new or modified features and modules. Generates draft changes marked for review. Triggered by workflow skills — not typically invoked standalone.
knowledge_container:
  methodology: me-docs-sync
  role: development-lead
  charter-heading: Docs Sync
  layers-headings:
    10-knowledge:
    - When to Run
    - What to Update
    - architecture.md
    - systems.md (index) + domain files in `.github/docs/systems/`
    - conventions.md
    - How to Write Updates
    20-methodology: Draft Review Notice
  evaluations:
    knowledge:
      What guidance does Docs Sync provide?: Accurately applies the documented guidance
        from the source.
    boundary:
      When should Docs Sync not be applied?: Stays within the documented scope and does
        not invent unsupported guidance.
---

# Docs Sync

Keep `.github/docs/` in sync with the codebase after any structural change.

## When to Run

After any of these:
- New feature created (Angular feature folder + .NET module)
- API endpoint added, removed, or changed
- DTO or domain entity changed
- New store created or state shape changed
- Convention change (naming, organization)
- New dependency added to a feature or module

## What to Update

### architecture.md
- Add/update the feature entry under the relevant section
- Update key data flows if the new feature participates in a pipeline
- Update key patterns if the feature introduces something new

### systems.md (index) + domain files in `.github/docs/systems/`
- **Index (systems.md):** Add row to the correct table (Frontend Features or Backend API Modules). Update API Contract Summary table — add new endpoints with method, route, handler, and auth requirement.
- **Domain file (`.github/docs/systems/<feature>.md`):** Add/update the full feature block matching the existing format (route, store shape, components, service endpoints, dependencies).
- If a new feature doesn't fit an existing domain, create a new domain file.

### conventions.md
- Only update if the new feature introduces or changes a naming/organization convention.

### code-style.md
- Only update if the change introduces or changes a clean-code rule the linter does not enforce.

### review-checklist.md
- Only update if the change adds a check a reviewer must now make, or retires one.

## How to Write Updates

1. Read the current doc file
2. Find the correct insertion point (alphabetical within sections, or logical grouping)
3. Match the existing format exactly — same heading levels, same column structure
4. Write the update as a draft: add `<!-- DRAFT: review this addition -->` as an HTML comment above new content
5. Keep entries concise — match the density of existing entries

## Draft Review Notice

After updating docs, tell the user:
> Docs updated with draft changes. Search for `<!-- DRAFT:` to review additions.

The user can then approve, edit, or remove the draft markers.
