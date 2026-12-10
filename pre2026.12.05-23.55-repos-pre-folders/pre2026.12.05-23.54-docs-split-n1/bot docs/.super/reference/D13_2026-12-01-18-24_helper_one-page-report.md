**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.01-18.24
**Updated:** 2026.12.03-13.36
**Purpose:** The one-page report to USER written 2026-11-30 (cut v4): what works, what does not, what was decided.
**Audience:** The attending developer who inherits the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor) for n1; package reviewed by n2, as reported by n1
RM.prov.grounding: copy of command/2026.11.30-11.10_helper_report-1200-user-report-onepage-cut-v4.md
```

> **As-of note.** This is a copy of `command/2026.11.30-11.10_helper_report-1200-user-report-onepage-cut-v4.md`, written 11:10 on 2026-11-30 and not rewritten since. Valve function addresses and network endpoints were removed from this copy (nothing else was changed). Where it names the live build as 6889, 6890 or 6891, that is stale or wrong; see build facts. Anything it calls "staged", "awaiting" or "next" was overtaken by later runs: see the run ledger for 183 and after. Labels in it keep their meaning: TESTED is counted from game runs; SUPPORTED is read in code, decoded, or unit tested.

# Valve-brain replica: one page for USER, 12:00

**Labels.** TESTED = measured from run rows by a script n2 or n9 reran. SUPPORTED = read in code or decoded statically, not run. UNKNOWN = no file shows it. All runs: build 6883, isolated server, one run per build. Our replica issues no buy or cast orders; Valve's own brain may cast while we yield.

## The finding
**Rule (A), our brain choosing what Valve's chooses at every re-selection, 100 percent, is NOT SHOWN.** Runs 154 to 157 and 161 were all "not evaluable" (VALID 0, IDENTICAL 0, FAIL 0; n9, counts not independently recomputed); nothing since 161 was scored for identity. Control runs earn no rule (A) credit. What we have is a replica that **drives the movement executor on team 2 and is not yet shown to steer**. Team 3 is Valve's own bots, the reference.

## Jank first (177 and 182 are full runs; 180 stopped)
**Update at 11:10 (182 scored; n2 rulings 11:06 and 11:08):** the retreat-order flood below is fixed at full length in 182 (0 loop rows against 186 in 177, TESTED, one run), the front drop failed in the first live minute only, and the other jank is unchanged. Details in the run list.

1. **Retreat order flood (TESTED rows, cause TESTED).** 2,807 same-goal Retreat orders on the ZiplineUsable interrupt, about one per frame, on four actors. It is a decision flood in our log: 2,747 of 2,804 loop orders have no engine MoveTo, the pawns keep running home (median 395 u/s), and leaving the loop windows out moves the shares by 0 to 1 point. Cause is ours: at 15 to 18% HP our declared Assumed20 rule forces the walk without the zipline facts, which read usable and reachable; native walks while usable in 1 of 201 rows. Fix 40a1370: in run 180's first 257 s the loop rows fell from 186 to 0 (TESTED, n2); that run stopped early by a false stop rule (n2's error), so full length is SUPPORTED until 182 is scored.
2. **The stuck Yield: fixed in 177 (TESTED).** In 175 every multi-task Yield was the last order of its life (20 of 20; 2,017 of 3,228 team-2 actor-seconds silent); 176 repeated it (18 of 18). Cause in code (SUPPORTED): WouldEnd false on task 0. In 177: 0 stuck.
3. **Resume over its bar (TESTED):** 2.5 per actor-minute against 1. The goals sent after a PushLane order sit about 1,000 u from the pawn: that cap is our own declared LegLength default, not Valve's (SUPPORTED, code read). MoveTo (56 per actor-minute) is report-only: 1.48 per steered second against 1.55 in 176, because our order is now active 62% of frames, not 16%.
4. **Floating goals (TESTED, cause SUPPORTED).** Our front drops to the lane-node z while native traces to the floor; 60 of 1,616 snap rows (3.7%) have no mesh point, on two actors. **Run 179 (native-style front drop) stopped itself at 86 s:** the drop failed 97% in the first live minute and 0.9% after 61 s (n2, one run, 86 s), not wholesale; the 32% whole-run hit rate (n9) mixes both. All 3,864 misses start 136 u over a lane guardian's origin, inside its own collision: for the first live minute the front is the guardian itself (front formula, SUPPORTED). Whether Valve's first-minute front is the floor or guardian plus 128 is UNKNOWN (n8). Next candidate: the up trace, run 183.
5. **Goal re-send churn (TESTED).** Stopped 180: 59 MoveTo per actor-minute; 753 of 988 GoalChanged Moves re-send an identical goal. Fix 3bb9578 is built and reviewed, not run, queued after 182.
6. **FORCED_GO walks (SUPPORTED, n8).** Its dwell is report-only with no control label; 175's 56.8 s stretch is native carrying our Move. Who walks the pawn under our Move is UNKNOWN until n9's speed split. Riding is real ziplining and not the cause (TESTED).

## Does our goal pull the bots? (TESTED, n7's decoy cut)
| Team 2 closes on | 174 | 175 | 176 | 177 |
|---|---|---|---|---|
| our goal | 32% | 39% | 36% | 48% |
| a decoy goal | 26% | 33% | 33% | 35% |
| native's goal | 37% | 49% | 50% | 35% |

177 is the first run where team 2 closes on our goal more than on native's (lead over the decoy 13 points; team 3's own, 11), and the loop does not explain it. One run: **not shown to steer**. Our order was the active schedule in 62% of frames (176: 16%, 175: 18%).

## Declared deviations (flags default OFF)
1. ARRIVAL_COMPLETES (175) and YIELD_ENDS (177) each end a whole multi-task Valve schedule on one Complete: a declared collapse; our re-check is a 2 s wait. WORKING_LANE (176) had no measurable effect.
2. Arrival radius: Valve 48 u plus 0.1 u (SUPPORTED); ours 100 u, 250 u, 60 u.
3. Valve's ±200 u stand re-roll cannot be matched; offsets up to about 400 u remain.

## Demo and next
Run 177's recording is at bot\demos\run177-CONTROL-6v6-b4e6ca2-6883-1x\recording.dem (39,993,697 bytes): **recorded, not play-verified**; no live join (clientJoinSupported false). Runs: 179 stopped at 86 s; 180 at 256 s (false stop); 181 by the network guard at 2.4 s (our own server's socket to [endpoint omitted], cause UNKNOWN). **182 (40a1370, full length, game 687 s): loop fix TESTED at full length (0 loop rows against 186 in 177, one run); jank unchanged: Yield 15.8, GoalChanged 36.5, MoveTo 58.6, Resume 2.15 per actor-minute; steered 50% against 62%; snap-null 29 of 1,732.** Then the front-drop up trace (183, staged) and 3bb9578 (184).

## Decisions for you
1. 6883 or 6890, and demo joinability. The live Steam install updated to 6890 at 10:29; our isolated server and every result stay on 6883. Moving needs about 25 minutes of staging plus n8 re-finding about 45 native offsets (our guard refuses to read on 6890); n2: nothing migrates today without your word. 2. New hooks or Deadworks patches: none needed so far; 179 uses the existing Trace.TraceShape. 3. Endpoint guard stops (runs 169 and 181): the allowed set is yours. 4. Replica-faithful, or hold the pawn (declared deviation, not run). 5. Sign-in expiry 12-01 to 12-04 (`claude auth login`); the 12-entry auto-memory store (we recommend a wipe). 6. For information: we proceed under default-OFF labelled flags unless you object.

## Honest misses
Runs 164 to 169 gave no result. Withdrawn on the way: that Riding explained the fade; a 20.3 s FORCED_GO figure that counted dead rows; the ruling that FORCED_GO dwell was a wait; the claim that the loop drove MoveTo; n2's first reading of the loop's cause; the "grid anchor" and "match phase" readings of 179's misses; 180's false stop rule (n2's error); a sentence that the loop pawns stutter. Each build from 172 to 177 removed one jank and exposed the next.
