**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.01-18.24
**Updated:** 2026.12.03-11.21
**Purpose:** n9's one page on rule A identity standing and the control-run picture, runs 154 to 182.
**Audience:** The receiving developer who inherits the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor) for n1; first-party review by n2 pending
RM.prov.grounding: copy of 2026.11.30-11.08_helper_rule-a-standing-and-control-runs-168-182.md (n9, n7, n2)
```

> **As-of note.** This is a copy of `2026.11.30-11.08_helper_rule-a-standing-and-control-runs-168-182.md`, written 11:08 on 2026-11-30 and not rewritten since. Valve function addresses and network endpoints were removed from this copy (nothing else was changed). Where it names the live build as 6889, 6890 or 6891, that is stale or wrong; see build facts. Anything it calls "staged", "awaiting" or "next" was overtaken by later runs: see the run ledger for 183 and after. Labels in it keep their meaning: TESTED is counted from game runs; SUPPORTED is read in code, decoded, or unit tested.

# Where we stand: identity (rule A) and control, kept apart

These are two different questions. **Identity** asks whether our replica chooses what Valve's brain chooses. **Control** asks whether our code actually moves bots in a live game. A control result says nothing about identity, and no control run earns rule (A) credit.

## 1. Identity, rule (A): NOT SHOWN

Rule (A): same schedule, task, goal point and enemy as Valve at every native re-selection, fed Valve's own captured inputs.

| scored run | decision points | VALID | IDENTICAL | FAIL | BNE (bar not evaluable) |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 154 | 7,138 | 0 | 0 | 0 | all |
| 155 | 6,860 | 0 | 0 | 0 | all |
| 156 | 9,100 | 0 | 0 | 0 | all |
| 157 | 7,162 | 0 | 0 | 0 | all |
| 161 | 4,831 | 0 | 0 | 0 | all |

BNE is neither pass nor fail: we cannot yet run the test. No run since 161 has been scored for identity. (tested)

Why every row is BNE: some inputs are derived by us rather than read from Valve (161: 4,831 of 4,831); the held enemy is Valve's just-chosen enemy, so agreement is circular (161: 3,872); the goal point is Valve's own output fed back (161: 4,744); and four inputs are written by the same decision on the same tick (enemy, repick deadline, enemy-choice flag, stand; tested on 157 and 161). Per-decision counts are diagnostic only, not accuracy, and are not summed into a percentage.

Open gaps: inputs we derive (VALID stays 0 until read or reproduced); the goal point (161: 0 of 3,441 stand rows within 1 u of Valve's, median miss 724 u, cause unknown); the enemy retention fix in 8e030d8 not yet scored under rule (A) (supported).

## 2. Control: runs 168 to 182, with 179 and 180 listed as stopped runs (in-game outcomes only, no rule A credit)

Control = a row or frame counts as ours only if applied is true and the executor is set. Valve's native AI stays on for every bot. Team 2 sits on the delegation executor; team 3 is the untouched reference. Runs 164, 165, 166 and 167 are NOT control (nothing applied).

| | 168 (53595ef) | 170 (53595ef) | 172 (df10e53) | 173 (533ec7b) | 174 (d691c1e) | 175 (2bd3d3d) | 176 (70b0c94) | 177 (b4e6ca2) | 179 STOPPED (77b287d) | 180 STOPPED (40a1370) | 182 (40a1370) |
|---|---|---|---|---|---|---|---|---|---|---|---|
| length | 18 s only | 568 s | 576 s | 540 s window | 540 s window (log 571 s) | 540 s window (log 591 s) | 540 s window (log 564 s) | 540 s window (log 552 s) | 86 s, stopped, UNSCORED | 257 s, stopped, UNSCORED | 540 s window (log 687 s) |
| team 2 seated | 6 of 6 | 6 of 6 | 5 of 6 by 35 s | 5 of 6 by 35 s | 5 of 6 by 35 s | 6 of 6 by 35 s | 6 of 6 by 35 s | 6 of 6 by 35 s | 6 of 6 by 35 s | 6 of 6 by 35 s | 6 of 6 by 35 s |
| team 3 applied | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 |
| frames our move order is active (replica-steered) | 19% | 22% | 37% | 28% | 37% | 18% | 16% | 62% | not scored | not scored | 50% |
| native inside our Move | 74% | 40% | 25% | 27% | 30% | 7% | 3% | 9% | not scored | not scored | 17% |
| released to native | 6% | 38% | 37% | 46% | 34% | 75% | 81% | 29% | not scored | not scored | 32% |
| reason-17 re-asserts per actor-minute | 10 to 22 per actor in 16 s | 21.8 | 30.9 | 5.0 | 3.3 | 3.8 | 1.8 | 5.1 | not scored | not scored | 9.8 |
| toward the replica goal / decoy goal / native goal (share of 1 s buckets) | 36% / 38% / 25% (96 s) | 25% / 25% / 34% | 27% / 22% / 32% | 21% / 19% / 31% | 32% / 26% / 37% | 39% / 33% / 49% | 36% / 33% / 50% | 48% / 35% / 35% | not scored | not scored | 44% / 33% / 36% |
| median distance to order goal | 858 u | 393 u | 136 u | 90 u | 174 u | 412 u | 339 u | 445 u | not scored | not scored | 583 u |
| longest team-2 hold | not scored | about 350 s (one bot) | 18 s | 99 s | 4 s | 8 s | 10 s | 26 s | not scored | not scored | 23 s |

Reading, plainly. Our move order is the active schedule in about a quarter to a third of team-2 frames (the row 'frames our move order is active' measures whose schedule runs, not steering toward a goal), while Valve's brain runs the rest; native's goal still pulls harder than ours (37% against 32% on 174). Each change moved the dominant jank: 170 and 172 were a re-assert loop (native overwrites our move about 47 ms after each MoveTo; the goal sat above the mesh so arrival never fired); 173 fixed that (5.0 per actor-minute) and replaced it with an arrive-stop and resume tug-of-war at the hold boundary (1,658 resumes, 1,663 arrived-stops, one actor held 99 s). Run 174 (ARRIVE_RELEASE, d691c1e) is the answer to that: the hold is gone (longest 4 s) and reason-17 stays low (3.3), with no arrive-stop at all. Team 2 moves toward the replica goal about as often as toward a decoy goal (another actor's goal at the same time), 21% against 19% on 173, so we cannot say the replica goal is what the pawns follow. Builds differ between runs (and 172 also carries a seating change), so run-to-run changes are confounded and are not attributed to one commit. Team 2 died less than team 3 on 172 and 173 and trailed it in souls; none of this is an accuracy measure.

Run 175 (ARRIVAL_COMPLETES, 2bd3d3d) keeps the hold gone (longest 8 s) and reason 17 low (3.8), and cuts Resume from 872 to 38 and raises our order rows from 98 to 451, but our move order is active in only 18% of team-2 frames: 236 of the 451 orders are Yield, so 75% of frames are released to native. Toward the replica goal 39% against 33% for a decoy and 49% for native's goal.

Run 176 (WORKING_LANE fed from the native lane, 70b0c94) passes its lane check: on 2,276 team-2 think rows carrying both values, the lane fed to the replica equals Valve's WorkingLane on all 2,276 (100%); the fed value is read from the same native field, so this confirms the wiring, not an independent derivation. But the bots then stall: our move order is active in 41% of team-2 frames up to 200 s and 1% after; 97% of frames after 200 s are released to native. 19 of 178 applied Yields are the last order of their life (median 91 s to the life's last think row, max 408 s), so a Yield never re-selects. Reason 17 is 1.8 per actor-minute and Resume 0.57, the lowest yet; the jank is now the stuck Yield, not a loop. Whole-run toward-goal is 36% replica goal against 33% decoy and 50% native.

Run 177 (YIELD_ENDS_SCHEDULE, b4e6ca2) fixes the stuck Yield: no multi-task Yield is left as the last order of its life (6 of 952 applied Yields are, 0 silent over 5 s; 176 had 19 of 178), and our move order is the active schedule in 62% of team-2 frames (176: 16%). The cost is a new loop: 2,816 applied Retreat Moves on SCHED_BOT_RETREAT_WALK, 2,807 caused by Interrupt:ZiplineUsable, the same goal re-sent about every frame, in four actors, and MoveTo is 56 per actor-minute and Resume 2.5, both over their bars. Excluding the four loop actors' windows (the first to last loop order: 22, 22, 13 and 160 s, so seconds, not minutes 4 to 5) removes 216 of 3,202 team-2 frames and leaves the shares unchanged: active 64% to 65%, released 28% to 26%, and the replica-goal share of seconds 43% to 43% (decoy 26% to 26%), so the loop does not explain the 48% and the lead over native's goal. These pawns are not frozen during the loop: median speed 395 u/s on FORCED_GO, 1% below 20 u/s. The 48% / 35% / 35% in the table is n7's jank5 figure; my own split uses a different denominator and decoy, so only its with-versus-without comparison is meant. Self-verified.

Three follow-ups on 177, measured from the log (self-verified). MoveTo: the 3,026 team-2 MoveTo receipts are spread over all six actors (437 to 624 each) and across the match; only 166 fall inside the four loop actors' windows and only 57 join to a loop order (2,747 of the 2,804 loop orders have no receipt at all), so the loop is order-row churn and not the MoveTo load. Without the 166 in-window receipts MoveTo is 53 per actor-minute, still over the bar of 25; there are no duplicate receipts (3,026 unique actor and tick). Per replica-steered snapshot frame the rate is about the same in both runs (177: 3,026 per 2,038 frames; 176: 783 per 504), so MoveTo per actor-minute rose because our order is active four times longer, not because of a new defect; whether the bar of 25 still fits a run where we steer 62% of frames is n2's call. Resume: all 133 follow a PushLane Move and are the first MoveTo after one; the pawn-to-goal distance is bimodal (53 under 600 u, 58 within 950 to 1,050 u), and the same 1,000 u cluster is in 19% of GoalChanged MoveTos (378 of 1,960; run 176: 5%) so 'far' is a property of the goals now being sent, not of Resume; why those goals are about 1,000 u is not examined. snapNull: 60 of 1,616 NAV_SNAP rows (3.7%; 176: 15.4%), all from two actors, 9 distinct goal points, all at preSnap z about 1,093 (snapped median 324), reasons ForcedGoEndedNativeReselect 37, GoalChanged 20; toward-goal after a snapNull row is 26% (14 of 54 s) against 60% after a snapped row (1,350 of 2,255 s), the same direction as 176 (29% against 49%), so a goal the navmesh does not accept is where bots do not close. Earlier in this file's lineage the 177 paragraph said the loop drives MoveTo and Resume over their bars: withdrawn by the above.

Run 179 (77b287d, front drop on) was stopped after 86 s of game time and is NOT a result: its column carries only what a checkpoint can say, and every control row is 'not scored' so nobody reads 86 s as a run. What the 86 s do show: the checkpoint passes (6 of 6 team-2 bots applied with the executor by 35 s, 0 on team 3), and the front drop traces hit on 32.2% of 5,698 logged drops (1,834 hits, every one with fraction under 1; the other 3,864 are startInSolid with the raised point kept; team 2 33.7% of 3,474, team 3 29.9% of 2,224). That is under the 50% line n2 set, so by his rule it is a stop-and-report on the mask reading and not a jank result: the trace starts inside solid on two thirds of drops, which is what a wrong collision mask or a start point inside geometry would do (interpretation, not tested). The 16% hit figure in n1's request is not what my count gives (32.2% by drop); I do not know its definition. Bars on the 86 s for reference only: snap-null sends 0 of 328 rows, Interrupt:ZiplineUsable rows 6 (all PushLane), MoveTo 1.33 per steered second; none of these is scored.

Runs 180 and 182 (40a1370, the Assumed20 zipline flag on) answer the loop. Run 180 was stopped after 257 s and is NOT a result: the checkpoint passes (6 of 6 seated by 35 s, 0 on team 3), and in those 257 s the zipline rows were 15 applied team-2 rows (22 in the whole log), RETREAT_WALK orders 13 (0.51 per actor-minute against 177's 52.15), MoveTo 58.8 and Resume 2.73 per actor-minute, snap-null 99 sends; none of that is scored. Run 182, the full 540 s window with the same build, is the scored run: zipline loop gone (12 applied Interrupt:ZiplineUsable rows over 540 s against 2,817 in 177; bar 20, PASS; RETREAT_WALK 0.22 per actor-minute), and on team 3 native RETREAT_WALK happens only when the zipline is not usable (56 of 56 in 177, 12 of 12 in 180), so the open item is the usable test, not node or reachable (both pass 100% on both teams). The rest of 182 is not better than 177: our order is active in 50% of team-2 frames (177: 62%), native inside our Move is 17% (9%), reason-17 is 9.8 per actor-minute (5.1), toward the replica goal 44% (48%), median goal distance 583 u (445 u); Yield 15.8, GoalChanged 36.5 and MoveTo 58.6 per actor-minute are unchanged from 177, Resume is 2.15 (bar 1, FAIL) and snap-null sends are 29 (bar 5, FAIL; 177: 60). Longest hold 23 s (PASS). One match each: team 2 has 8 deaths against 32 and a median soul count of 278 against 328, which does not establish strength. The flag fixes the loop and nothing else on the jank list; why steering fell from 62% to 50% is not examined.

**One definition of toward-goal.** The row above is n7's jank5 measure, the yardstick in n2's 173 bar: a 1-second bucket counts when the pawn's 2D distance to the goal fell by 100 u or more; decoy = another team-2 actor's goal at that second. It is the only toward-goal figure in this page. An earlier figure of mine (46 to 53% of steps heading within 60 degrees of the order goal, chance 35 to 36%) is a different measure of the same idea; it is withdrawn from this page and must not be quoted beside the row above.

## 3. Checks on the evidence
Figures come from score_control.py and n7's jank5.py, which I ran and checked myself; n2 reviewed the method and corrected several early tables (168 steering split, team-3 yardstick withdrawn), but no one has independently recomputed the 168-174 numbers. Run 168 is 18 s and is a plumbing check only. Frame schedule shares are binned estimates from sparse samples.
