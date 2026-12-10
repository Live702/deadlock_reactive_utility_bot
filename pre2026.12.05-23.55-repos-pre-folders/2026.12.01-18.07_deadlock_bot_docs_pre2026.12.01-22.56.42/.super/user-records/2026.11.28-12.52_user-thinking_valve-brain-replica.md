**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.28-12.52
**Updated:** 2026.11.28-12.52
**Purpose:** Record USER's ruling that a faithful homebrew replica of Valve's brain supersedes all other work.
**Audience:** Every instance working on this root.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: decision
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: USER voice in n3 chat 2026.11.28 about 12:40-12:51 ("Have this supersede any further work ... a perfectly replicated valve brain that you fully understand with a full implementation reference ... tests that demonstrate that you understand every element of that brain ... then begin the progression toward implementing our reactive utility system in that brain or leveraging that brain"; "Complete the work, I'll return")
RM.trace.derives: 2026.11.28-03.55_user-thinking_ci-option-b-homebrew-brain-mvp.md
```

# A homebrew replica of Valve's brain

## Ruling

This supersedes all other work. Build a faithful homebrew copy of Valve's bot brain in our code, re-implemented from the decompile description. No code is copied. It must come with a full implementation reference and with tests that show we understand every element.

Then, unless USER redirects, move toward our reactive utility system. It can be built into the replica, or it can drive the replica, whichever makes more sense.

## USER's reasoning

Valve's brain is a working reference, and every formula it uses is exposed in the decompile. The homebrew brain spent about 25 runs inventing and hand-tuning mechanisms that Valve has already solved, such as commitment, switching, and fight or retreat. The right method is to decode how Valve does a thing, re-implement it exactly, check it piece by piece with flags, and only then try to improve on it.

## Coverage (n8, 12:50, from the existing 6882 analysis)

- **Decoded:** aim and target selection; the schedule vocabulary and difficulty knobs, as data.
- **Decodable without a new import (about 2 to 3 hours):** the SelectSchedule ladder, the retreat trigger, the PUSH_LANE stand, and the objective choice.
- **Missing from the existing analysis:** fight-or-flee scoring, item picks, and ability casts. Covering these needs a fresh Ghidra import. That is USER-gated because the import hashes the binary. It is not approved yet; USER was asked at 12:51.

## Unchanged

- Isolated server only.
- No code copied from the decompile.
- No hashing.
- 1x speed.
- Every element goes behind a flag, default OFF, and is reviewed by n2.
- The staged 13:15 demo, run 134, goes ahead unless USER says stop.

## Acceptance bar (USER, about 16:51; team agreement 16:53)

USER: an unmodified replica of Valve's code must show identical behaviour to Valve's native brain under the same conditions. A partial match such as 69 or 72 percent is diagnostic progress, not replication. Every mismatch is a replication, integration or measurement defect until it is resolved.

The team agreed unanimously: n2, n4, n5, n6, n7, n8 and n9.

### Validation rule

- **Where:** at every native re-selection instant, in a pure Valve game, on the same build, tick and bot.
- **Inputs:** the replica runs in EXACT_INPUTS mode on Valve's own captured inputs and persistent state.
- **Random outcomes:** these are read from where Valve stores them, not re-drawn.
- **Pass:** the replica must choose the same schedule, task, goal point and enemy, 100 percent.
- **Unmatched conditions:** if any input, state, timing or numeric condition cannot be matched, that row is recorded as a failure to establish the baseline. It is never a relaxation of the rule.
- **Whole-game trajectories:** these cannot be identical without control of the engine's random number generator and physics. They are compared only distributionally, and they are not the acceptance bar.
