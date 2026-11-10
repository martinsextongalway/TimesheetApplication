---
name: delivery-pipeline
description: Use when a change moves from understanding to shipped code and the same phases must run every time — impact, design, implement, test, verify, retro, docs.
version: 1.0.0
skill-id: delivery-pipeline.1.0.0
---
# Delivery Pipeline

The phase sequence every implementation skill runs. The phases are fixed; the depth of each one
scales with the task size. Subskills inherit this and add their stack-specific steps inside the
phases.

**Iron rule:** No phase is skipped silently. If a phase does not apply, say so and move on.

## The Phases

```
## Pipeline Progress
- [→] Impact
- [ ] Design
- [ ] Implement
- [ ] Test
- [ ] Verify
- [ ] Retrospective
- [ ] Docs Sync
```

### 1. Impact

Announce: `[IMPACT] <change>`

- Scope the change: what exactly is being added or altered?
- Map every file the change touches, grouped by layer.
- Check downstream effects: who consumes what you are changing?
- Check contract impact: does a public shape change?
- Present the impact summary and get approval before designing.

### 2. Design

Announce: `[DESIGN] <change>`

- State the approach and the alternatives you rejected.
- Name the files to create and modify.
- For a large change, write the design to `documents/specs/<name>.md` and get approval.

### 3. Implement

Announce: `[IMPLEMENT] <change>`

- Follow the layer order the subskill defines.
- Follow `code-style.md` and `conventions.md` for every file.
- Make the smallest change that satisfies the design.

### 4. Test

Announce: `[TEST] <change>`

- Write the test that fails without the change, then make it pass.
- Cover the error paths, not just the happy path.
- A change with no test is unfinished.

### 5. Verify

Announce: `[VERIFY] <change>`

- Run the repository's verification command and read the full output.
- Do not claim success without fresh evidence from this session.
- See `quality/verification` for the evidence gate.

### 6. Retrospective

Run `quality/retrospective`. Capture what worked, what did not, and any new anti-pattern.

### 7. Docs Sync

Run `quality/docs-sync`. Update `architecture.md`, `systems.md`, and `conventions.md` if the
change altered structure, features, or conventions.

## Scaling the Pipeline

| Size | Phases to run |
|------|---------------|
| S | Impact (brief), Implement, Test, Verify |
| M | All phases, design inline |
| L | All phases, design written and approved |
| XL | All phases, design written, split into sub-plans |

Verification and retrospective never get skipped. Everything else is negotiable with the user.

## Subskills

- `bug-fix` — replaces Impact and Design with root-cause investigation and pattern analysis.
- `feature` — adds the impact-analysis detail for extending an existing feature.
- `new-feature` — adds the full design gate and the layer-by-layer build order.

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `delivery-pipeline.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "delivery-pipeline.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: delivery-pipeline.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
