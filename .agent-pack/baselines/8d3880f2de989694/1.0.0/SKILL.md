---
name: root-cause-debugging
description: Use when something is broken or behaving unexpectedly and the cause is not yet known — before any fix is attempted.
version: 1.0.0
skill-id: root-cause-debugging.1.0.0
---
# Root Cause Debugging

Find the cause before changing code. A fix without a cause is a guess, and a guess that happens
to work leaves the real defect in place.

**Iron rule:** No fix attempt until the cause is stated with evidence. Symptom fixes are failure.

## The Loop

### 1. Read the evidence

- Read the full error: stack trace, log line, console output, or the described behavior.
- Identify the layer the failure is in.
- Note the exact input or state that triggers it.

### 2. Reproduce

- State the exact steps, request, or state that triggers the failure.
- If you cannot reproduce it, say so. An unreproducible bug needs investigation, not a fix.

### 3. Trace the flow

Follow the data from the entry point to the failure:

- Where does the value enter?
- Where is it transformed?
- Where does it diverge from what is expected?

For a deep or unclear stack, trace backward from the failure to the original trigger before
proposing anything.

### 4. State the hypothesis

One specific cause, with the evidence that supports it. Not a list of maybes.

- If the hypothesis does not explain every observed symptom, it is wrong. Keep tracing.
- If you catch yourself trying a fix before you have a hypothesis, stop and go back to step 3.

### 5. Confirm the cause

- Find a working example of the same pattern in the codebase.
- Compare working against broken. Name the specific difference.
- Check whether the cause matches a `donts.md` entry. If it does, the fix is already known.

### 6. Fix the cause

- Make the smallest change that addresses the cause.
- Do not fix unrelated issues you noticed. Log them separately.
- If the fix does not work, do not stack another fix. Return to step 3 with the new information.
- If three attempts fail, question the design with the user before trying again.

### 7. Harden against recurrence

- Add validation at every layer the bad value passed through, not just where it surfaced.
- Add the test that would have caught it. Verify it fails without the fix, then passes with it.

## Red Flags

Stop and return to step 3 if you catch yourself:

- Changing code to see if it helps.
- Adding a guard at the symptom site without knowing why the bad value got there.
- Explaining the failure with "probably" or "should".
- Fixing a second issue before the first is confirmed.

## Subskills

- `bug-fix` — adds the stack-specific trace steps and the fix patterns for this repository.
- `problem-investigation` — the production variant, where reproduction may be impossible and the
  output is a report rather than a fix.

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `root-cause-debugging.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "root-cause-debugging.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: root-cause-debugging.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
