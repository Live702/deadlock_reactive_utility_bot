**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.01-18.24
**Updated:** 2026.12.03-12.30
**Purpose:** Run ledger: each game run from the replica work (150 to 187), with its commit, flags, change, outcome and label, plus the parked candidate commits.
**Audience:** The receiving developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor) for n1; package reviewed by n2, as reported by n1
RM.prov.grounding: run register detail (this package, .super), n9 and n7 scorers, n2 rulings, native-bridge run notes; figures not recomputed by n4 are SUPPORTED
```

# Run ledger

This is the lookup reference for the later runs: replica scoring, delegated control, the native adapter and the movement-reconstruction observer. It keeps exact run numbers, commits, flags, outcomes and labels. For the findings and the best experiments to start from, read [Runs and learnings](.super/reference/D147_runs-and-learnings.md) first. The [full run register](.super/D23_2026-12-01-18-24_helper_run-register-detail.md) also lists the earlier milestone runs.

All runs used an isolated build 6883 server on the map `dl_midtown`, with six bots per team where the run reached the configured match. Times are local, 2026-11-28 to 2026-11-30. The modes differ and are named in each section, so the settings of one section do not describe the others.

**Label per row.** TESTED means the outcome or count was recomputed from the run's own logs by a scorer run on this team (n2, n7 or n9). SUPPORTED means it was taken from a team note or a commit subject and not recomputed. A column with no entry for a run means nothing was recorded.

## Terms used in the tables

| Term | Meaning |
|---|---|
| Replica | Our attempted copy of Valve's decision rules. |
| Shadow run | Valve plays and our replica predicts its decisions. |
| Rule A | The replica must make the same choice as Valve from the same relevant inputs. A row is VALID when it qualified for that comparison and IDENTICAL when the qualifying choice matched. |
| Control | Our decision layer chooses goals for a team and sends them to the game. |
| Delegation | Our code sends a goal to Valve's movement machinery rather than moving the bot itself. |
| Schedule | The native bot's sequence of tasks. |
| Commit and flags | A source revision, and the configuration switches that turn candidate code on. |
| MoveTo, Yield, Resume | MoveTo is a movement order. Yield and Resume are log labels for handing control back and for trying to resume a move. Resume rates below are counts per bot-minute; other integers are counts. |
| Steer | Share of team-2 frames in which the replica's goal was steered, overridden by Valve inside our Move, or released. |
| Front-drop check | An attempt to project a lane-front position onto world geometry. |
| Oscillation and jank | Oscillation is repeated unnecessary switching between actions or positions. Jank is visibly erratic behavior such as jumping in place or repeatedly changing orders; the team's jank bars were numerical checks for particular symptoms. |

## 1. Snapshot

USER's rule is that the snapshot is the last completed run. The register distinguishes three runs, and the distinction matters because only one of them had our decision layer playing.

| Question | Run and commit | What happened |
|---|---|---|
| Last completed run overall | 187, `6b57a8a`, branch `n1/move-reconstruct` | 600 s, clean exit. A movement copy observed pure-Valve bots; our bot was not playing. |
| Last completed control run | 183, `3f7f431` | 622.6 s, clean exit, scored. Front-drop check failed; no team score. |
| Last control run with every jank bar scored and reviewed | 182, `40a1370` | Ended by the harness stop at 686 s, which overran its 540 s window. |

Runs 179, 180 and 181 were stopped early and are not results. Section 4 says what each run after 182 was.

## 2. Rule A scoring runs (observe and shadow, Valve plays both teams), 154 to 161

Flags on all: `VALVE_REPLICA=1`, `NATIVE_BRAIN_OBSERVE=1`, `N5_VALVE_REPLICA_EXACT_INPUTS=1` (the replica is fed Valve's exact inputs).

| Run | Commit and change | Outcome | Rule A result | Label |
|---|---|---|---|---|
| 154 | 74bda43: rule 12 modifier inputs | game 1,504 s, clean | 7,138 re-selections: VALID 0, IDENTICAL 0, FAIL 0; schedule mismatch 1,325 (18.6 %) | TESTED |
| 155 | 74bda43, speed request 4x (1.66 achieved) | game 1,327 s | 6,860 rows: VALID 0, all benefit-of-doubt-not-earned | TESTED speed; SUPPORTED score |
| 156 | 6bb4968: lane paths 1 and 3 marked not-earned | game 1,965 s | 9,100 rows: VALID 0 | TESTED speed; SUPPORTED score |
| 157 | 189398e: two more inputs read from Valve's data | game 1,385 s | 7,162 rows: VALID 0; mismatch 1,266 (17.7 %) | TESTED |
| 158 | ad5abff | stopped at 43 s (a row writer threw; fixed in bc9a64d) | none | TESTED |
| 159 | 189398e | stopped, no game time | none | TESTED |
| 160 | bc9a64d | refused before launch (live build differed from isolated build; see build facts) | none | TESTED |
| 161 | bc9a64d: record one more input; first run under the build-mismatch fallback | stopped at game 884 s | 4,831 rows: VALID 0; mismatch 1,234 (25.5 %); 3,872 rows used circular enemy retention | TESTED |

Rows 149 and earlier were not scored for rule A (149: first run built for it, stopped at 62 s).

No row reached a VALID comparison, so rule A was never confirmed or refuted. The reported mismatch percentages cannot be read as decision errors or as agreement, because the inputs behind them were incomplete. Run 161 shows the cause most plainly: 3,872 of its 4,831 rows used circular enemy retention, meaning the replica was reading state that our own earlier decision had written.

## 3. Control runs (CONTROL: team 2 on our decision layer through Delegation, team 3 Valve, Valve aim), 162 to 183

All 1x speed, `N5_REPLICA_CONTROL=1`, `LEASH_NATIVE_AIM=1`, `B_AIM=0`. "Steer" is the share of team-2 frames the replica's goal was steered, Valve overrode it inside our Move, or it was released.

| Run | Commit and change (flag) | Outcome | Notes | Label |
|---|---|---|---|---|
| 162 to 167 | 12610ea, fb62e25, 8e030d8, 046933c, 53595ef | 25 to 557 s; plumbing runs | order rows not applied until 168; 167 never started the fixture | TESTED |
| 168 | 53595ef | 17 s | first applied control: seated receipt, 24 applied order rows | TESTED |
| 169 | 53595ef | stopped before game clock | network guard fired on an HTTPS endpoint | TESTED |
| 170 | 53595ef | 567 s | first full-length control; Valve overwrites our Move about 47 ms after each MoveTo | SUPPORTED |
| 171 | none | no files | number unused or unlogged | none |
| 172 | df10e53 (`GOAL_NAV_SNAP`) | 575 s | steer 37 / 25 / 37 %; confounded by a seating change | SUPPORTED |
| 173 | 533ec7b (snap geometry) | 596 s | arrive-stop and resume tug-of-war, 1,658 resumes | SUPPORTED |
| 174 | d691c1e (`ARRIVE_RELEASE`) | 570 s | hold gone; steer 37 / 30 / 34 % | SUPPORTED |
| 175 | 2bd3d3d (`ARRIVAL_COMPLETES`) | 590 s | stuck Yield: 20 of 20 multi-task Yields last of their life | SUPPORTED |
| 176 | 70b0c94 (`WORKING_LANE`) | 563 s | lane input equals Valve's on 2,276 of 2,276 rows | SUPPORTED |
| 177 | b4e6ca2 (`YIELD_ENDS`) | 556 s | stuck Yield fixed; new zipline retreat loop (2,816 applied Retreat Moves); steer 62 / 9 / 29 % | TESTED |
| 178 | none | no files | | none |
| 179 | 77b287d (`NATIVE_FRONT_DROP` diagnostics) | 85 s, stopped by its own rule, not a result | drop failures 96.7 % in the first live minute, 0.9 % after 61 s (26 s of data) | TESTED |
| 180 | 40a1370 (`ASSUMED20_ZIPLINE`) | 255 s, stopped by a mis-specified stop rule, not a result | zipline-interrupt retreat rows 186 (177, same window) to 0 | TESTED |
| 181 | 40a1370 | 1.3 s, network guard (from our own server process) | cause unknown | TESTED |
| **182** | **40a1370** | **686 s; stop overran its 540 s window** | zipline loop 12 rows (bar 20, PASS); Resume 2.15 (bar 1, FAIL); stuck-null snaps 29 (bar 5, FAIL); steer 50 / 17 / 32 %; hold 23 s; deaths team 2 8, team 3 32 | TESTED |

The sequence reads as a chain of defects, each fix exposing the next. Applied control first worked at run 168. Run 170 showed that Valve overwrites our Move about 47 ms after each MoveTo, which is why later runs worked on arrival and steering behavior. The arrive-stop and resume tug-of-war (173) and the stuck Yield (175) were each addressed and replaced by the next defect, a zipline retreat loop (177), and then by front-drop and stuck-state failures that were still failing at run 183. The row-level bars in run 182 show the end state: the zipline loop passed while Resume and stuck-state checks failed.
## 4. Runs 183 to 187

| Run | Commit and change | Outcome | Label |
|---|---|---|---|
| 183 (last completed control run) | 3f7f431: native front drop with up trace (`FRONT_DROP_UP_TRACE`) | 622.6 s, clean exit (runtimeExit 0 and gateExit 0). Front drop failed 6,408 of 35,454 (18.1 %) from 61 s (bar at most 10, FAIL) and 3,826 of 3,922 (97.6 %) in the first 60 s, recomputed by n2 (TESTED); stuck-null snaps 14 (FAIL); one actor held 261 s in a PushLane Move / failed-task loop; deaths 11 vs 35. No team score; demo not play-verified. | TESTED (n2, n9, n7 scorers) |
| 184 | e6db99f, bridge on branch n1/native-bridge-3f7f431, AI switches disabled for all 12 seats; native brain update was not demonstrated stopped, and movement still used its forced-go scheduler | 600 s; Valve's aim routine ran 402,889 times with no fault and its yaw points at our target within 0.01 degrees (p90); server ran at half speed (0.50), cause inferred (console logging) | SUPPORTED (team note, not recomputed here) |
| 185, 186 | e6db99f (185) and bb8d7f0 (186), pure-Valve benchmarks (186 records Valve's own aim output) | 600 s each; Valve's bots settle at the same aim height as the bridge (70.4 against 70.5 units); in motion Valve's median yaw error is 2.2 degrees with 15.9 % of samples settled | SUPPORTED |
| 187 (last completed run overall) | 6b57a8a, branch n1/move-reconstruct; movement copy observing pure-Valve bots | 600 s; movement axes equal to Valve's on 427,636 of 428,152 commands (99.88 %); axes only, not full input parity | SUPPORTED |

## 5. Parked candidates (built, never accepted)

These were written as flag-gated candidates, default off, and were not accepted into any tested run. Do not assume they work.

1. **37f2f35**: front drop candidate A, the trace ignores the structure the front was built from (`FRONT_DROP_IGNORE_STRUCTURE`). Not run.
2. **6c35e24**: front drop candidate B, start-in-solid counts as a hit at the start point (`FRONT_DROP_SOLID_IS_HIT`). Not run.
3. **e2300ba**: zipline condition align, raise ZiplineUsable only when usable and node and reachable (`ZIPLINE_CONDITION_ALIGN`). Written by the team, not run.
4. **3bb9578**: a new utility goal on a destination already travelled to sends no MoveTo (`SAME_GOAL_NO_RESEND`). It was planned as the next control run; the number 184 was then used by the native-bridge run, and this candidate was never run.

Not accepted means no run exercised the flag and no one judged it. 3f7f431 was run (183) and failed its bar, so it is also not accepted.
