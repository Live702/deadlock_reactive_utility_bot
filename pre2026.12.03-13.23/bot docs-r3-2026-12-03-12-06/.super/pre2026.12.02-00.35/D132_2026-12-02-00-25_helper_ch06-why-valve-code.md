**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-00.25
**Updated:** 2026.12.03-11.22
**Purpose:** Chapter 6 of the handover story: why Valve's code is in the final system at all.
**Audience:** The receiving developer who inherits the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor)
RM.prov.grounding: USER's rulings recorded in ci-fab-meta-return (2026-11-27), ci-option-b-homebrew-brain-mvp (2026-11-28), modular-bot-architecture (2026-11-26), the voice ruling relayed by n1 on 2026-12-01 at 23:10 and the USER rulings of 2026-11-30 recorded in the run ledger. Read by n4; details of the homebrew results belong to chapters 3 to 5.
```

# Chapter 6: why Valve's code is used at all

**Labels.** TESTED means counted from a game run by a script the team ran. SUPPORTED means read in a record, code or note and not recomputed. UNKNOWN means no file shows it.

## 1. The reason, in USER's terms

The goal (chapter 1) was our own reactive utility brain. Valve's code is in the final system for two reasons, as USER put it on 2026-12-01 (voice, relayed by n1):

1. We judged that **writing our own aim and our own movement was too slow** to finish.
2. **Our own aim and movement tests came out fairly bad.**

It was not chosen because Valve's bot is the better decision-maker, and it was not the original plan.

## 2. How the decision arrived (SUPPORTED, from the user-thinking and ruling records)

1. **From the start the plan allowed it.** USER wrote in the return CI of 2026-11-27: if our homebrew movement executor causes too many problems, use Valve's movement instead, and it does not have to be removed. The FAB meta, not the movement backend, was the direction.
2. **The architecture made it a swap.** On 2026-11-26 USER required movement and aim to be adapter modules so that Valve's versions or ours could be selected without changing the utility (chapter 1, section 3).
3. **Option B tried to do it all ourselves.** On 2026-11-28 USER chose a homebrew brain with Valve's bot AI off and aim feel rewritten from the decompile description. n1 then ruled, under USER's direction to use Valve's subroutines, that Valve's native mover may be a locomotion library (turn a path into stick input, face while moving, handle jump, mantle and stuck physics) while every decision stays ours. USER could overrule it.
4. **The hybrid.** USER called the first build that paired our utility with Valve's aim lifelike. This is a USER judgment recorded in the project's milestone note, which names it run 5 of 2026-11-26. We did not recheck the run number or its configuration and this package holds no score for it, so the pairing is SUPPORTED, not TESTED. It is the pairing the final system uses: our decisions, Valve's execution. The records here do not compare it with other pairings.
5. **The later fork.** Work on 2026-11-30 split into a Valve-brain replica and a control build. USER's rulings of 2026-11-30 at 13:58 and 14:16 set the line: Valve's **execution** code may be used, Valve's **decision layer** may not run for bots our code controls. The replica story is told in "Part two" of the README and is not the frame.

## 3. What the final system is

1. Valve's bot, driven through the exposed layer, which is Deadworks and the native bridge (chapter 7), plus what the decompilation work taught us (chapter 8). In the control build our adapter chooses goals and issues native move orders, and Valve's movement executor and native aim carry them out (SUPPORTED, `GoalDelegationAdapter.cs`, commit 40a1370 on the control line).
2. Not all movement computation is ours or Valve's alone: the standalone path follower calls Deadworks `Bots.SetMoveInput`, and the Valve aim motor (`ValveAimMotor.cs`) is our reconstruction of Valve's aim from a decoded model, with developer priors and a deliberate error-resampling divergence. It is neither our earlier from-scratch aim nor the later exact native reconstruction (SUPPORTED, independent code read by n3 and n1). Chapter 5 tells that part.
3. In the pure-Valve builds and the replica, Valve's own brain runs with our code observing.

## 4. What stays unknown

1. How much slower writing our own aim and movement really was than finishing them: nobody measured it. The time judgment is USER's and the team's, recorded as a judgment.
2. A like-for-like score of homebrew execution against Valve's. Chapters 3 to 5 give what was measured and where it stopped.
3. Whether a later effort with more time could make the homebrew path work. No file shows an attempt after the set-aside decision.

## Navigation

1. [Previous: Our own aim: how far it got and why it stalled](2026.12.02-00.25_helper_ch05-homebrew-aim.md)
2. [Contents](D130_00_README.md)
3. [Next: The exposed layer: Deadworks and the native bridge](D131_2026-12-02-00-25_helper-stub_ch07-exposed-api-layer.md)
