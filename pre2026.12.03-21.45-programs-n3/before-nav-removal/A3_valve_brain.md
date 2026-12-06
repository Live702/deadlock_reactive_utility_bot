**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-17.15
**Updated:** 2026.12.03-21.47
**Purpose:** Explain appendix: valve’s brain and the replica within the eight-page module edition.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: appendix
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), consolidating the existing documentation under USER’s eight-page instruction
RM.prov.grounding: Existing project documentation, retained bot/code-r2 source and source history; attending developer’s play review; no new game run
```

## Recap

A decision layer chooses an activity; an execution layer moves, aims and operates the character. Valve’s movement path can also depend on its task machinery. Disabling the AI settings did not stop that machinery in the historical integrations.

**Evidence conventions.** TESTED identifies a measurement counted from a named game run by a team script. SUPPORTED identifies code, offline checks or retained reports. UNKNOWN identifies an unestablished result. The attending developer’s play observations are qualitative judgments. This edition reorganizes the existing evidence; it adds no game tests.

# Appendix: Valve’s brain and the replica

Valve’s bot brain combines several responsibilities. It gathers conditions, chooses an enemy, selects an activity, runs the tasks for that activity and supplies character commands. The team also built a **replica**: our attempted copy of selected Valve decision rules. That is a different decision system from the project’s reactive utility brain.

## The native decision cycle

A **condition** is a fact relevant to the current behavior, such as being silenced or able to use a zipline. A **schedule** is an ordered group of tasks for an activity. A task can request a path, wait for travel or perform another step. The **scheduler** advances those tasks and selects another schedule when the current one ends, fails or is interrupted.

[![Valve brain decisions, tasks and their execution dependencies](diagrams/valve-brain-task-cycle.svg)](diagrams/valve-brain-task-cycle.svg)

The candidate reading describes schedule selection as an ordered, first-matching rule ladder. That differs from reactive utility, where available actions compete through scores. Both need state and observations, but they choose behavior differently.

## Why disabling AI did not stop the brain

The AI settings gated parts of Valve’s bot behavior. Its condition gathering, enemy handling and task runner could still execute. Ordinary selection could fall back to idle, while a failed task could take a different fallback route.

This mattered for movement. `MoveTo` installed a forced-move schedule; the task runner asked the navigator for a path and maintained the movement task. The movement-input routine also checked the current task. The scheduler was state inside the brain object and advanced through its update, rather than an independent library.

Aim was coupled mainly through data: the routine read fields from the brain object, selected a target source and wrote angle outputs. Our adapter supplied some of those fields. The stationary adapter run did not establish that all state would remain valid after the native update was fully stopped.

## The replica and its modes

In **shadow mode**, Valve played while our copy computed a predicted decision. In **control mode**, our copy sent selected goals to Valve’s active bot. A **Move** order supplied a destination, **Hold** requested no travel, and **Yield** left the activity to Valve.

The historical control path hosted some lane and retreat goals. Other activities yielded to Valve, including substantial objective, zipline, purchase and ability behavior. The live behavior therefore combined our orders and Valve’s decisions.

**Rule A** required the same decision from the same relevant inputs. Some replica inputs were substitutes; some depended on state already written by the replica. The strict scoring accepted no comparison rows as valid. Diagnostic agreement rates remain useful for investigation, but the intended equivalence check was unfinished.

## Version map

| Implementation | Source revision or files | What it does |
|---|---|---|
| Valve native brain | Examined builds 6882/6883 | Condition gathering, enemy choice, schedule ladder, tasks and native execution calls. |
| Pure C# replica | `src/Utility/ValveReplica/`; representative snapshot `3f7f431` | Models schedules, lane/retreat choices, targeting and selected other rules. |
| Live observer and shadow host | `NativeBrainObserver.cs`, `NativeFieldReader.cs`; `bf1cc64` first live shadow | Reads the native context and logs predicted decisions alongside it. |
| Replica control | `ReplicaControl.cs`, `ValveControlPlan.cs`, `GoalDelegationAdapter.cs`; `40a1370`, `3f7f431` | Maps hosted schedules into Move/Hold/Yield and sends native requests. |
| Unrun candidates | `37f2f35`, `6c35e24`, `e2300ba`, `3bb9578` | Alternate ground projection, zipline condition and resend changes, retained behind disabled settings. |

## Run table

The tables are the detailed run lookup. **Seating** registers a bot with a control path; a failed or null **snap** means a proposed position could not be placed on valid ground. Times are elapsed game seconds unless a row states otherwise. **VALID** marks a row that qualified for Rule A; **IDENTICAL** marks a qualifying match. **Flags** are configuration switches. A **front-drop** check projects a proposed lane position onto the world’s ground. **Oscillation** is repeated unnecessary switching of actions or positions. **Resume** records a renewed move request; its rate is measured per bot-minute. The historical “jank” checks measured symptoms such as repeated orders or stuck positions. “Steer” shares divide frames into our goal carried, Valve overrode it, or control released.

### Shadow comparisons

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

### Control experiments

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

### Native adapter and reconstruction

| Run | Commit and change | Outcome | Label |
|---|---|---|---|
| 183 (last completed control run) | 3f7f431: native front drop with up trace (`FRONT_DROP_UP_TRACE`) | 622.6 s, clean exit (runtimeExit 0 and gateExit 0). Front drop failed 6,408 of 35,454 (18.1 %) from 61 s (bar at most 10, FAIL) and 3,826 of 3,922 (97.6 %) in the first 60 s, recomputed by n2 (TESTED); stuck-null snaps 14 (FAIL); one actor held 261 s in a PushLane Move / failed-task loop; deaths 11 vs 35. No team score; demo not play-verified. | TESTED (n2, n9, n7 scorers) |
| 184 | e6db99f, bridge on branch n1/native-bridge-3f7f431, AI switches disabled for all 12 seats; native brain update was not demonstrated stopped, and movement still used its forced-go scheduler | 600 s; Valve's aim routine ran 402,889 times with no fault and its yaw points at our target within 0.01 degrees (p90); server ran at half speed (0.50), cause inferred (console logging) | SUPPORTED (team note, not recomputed here) |
| 185, 186 | e6db99f (185) and bb8d7f0 (186), pure-Valve benchmarks (186 records Valve's own aim output) | 600 s each; Valve's bots settle at the same aim height as the bridge (70.4 against 70.5 units); in motion Valve's median yaw error is 2.2 degrees with 15.9 % of samples settled | SUPPORTED |

The latest completed control run was **183**; **182** had the fuller scoring review. The latest completed run overall was **187**, an observer comparison with Valve controlling the bots.

## Source lookup

| Subject | Code in `bot/code-r2` |
|---|---|
| Schedule selection and task state | `src/Utility/ValveReplica/ValveScheduler.cs`, `ValveScheduleLadder.cs`, `ValveSchedules.cs` |
| Lane and retreat | `ValvePushLane.cs`, `ValveLaneNodes.cs`, `ValveRetreat.cs`, `ValveSafeSpotScore.cs` in that directory |
| Targets and visibility | `ValveTargeting.cs`, `ValvePickLos.cs`, `ReplicaEnemyState.cs` |
| Shop and abilities | `ValveShopAndAbilities.cs`, `ValveAbilityRule.cs`; several paths had no live plugin caller |
| Native reads and control | `FirstBot/NativeBrainObserver.cs`, `NativeFieldReader.cs`, `ReplicaControl.cs` |

A proposed hook to skip the brain’s update and maintain enough task state for direct native movement was studied, then dropped when the project chose the C++ reconstruction direction. It was not built as a completed brain-off movement path.

## Hooks

Copy a prompt into your LLM with this bundle available to it. Each one hooks a runbook in the `.super` folder, and pasting it authorizes what that runbook lists; the stop points are described on [D01](D01_overview.md#ask-your-llm-to-get-started).

**Reproduce a run from the table**

```text
Follow the runbook 2026.12.03-21.30_program_reproduce-a-historical-run.md in the .super folder of these docs, for the run I name from the A3 run table.
```

**Look at Valve's decisions in a match**

```text
Follow the runbook 2026.12.03-21.30_program_review-a-match-replay.md in the .super folder of these docs. Show me the N5_NATIVE_BRAIN_OBSERVE rows for the window around each note.
```

**Observe Valve's brain in a new match**

```text
Follow the runbook 2026.12.03-21.30_program_run-a-match.md in the .super folder of these docs. Run the REF kind so the replica observes Valve's brain, with my chosen length.
```

**Check a decoded rule against the code**

```text
Pick the rule on A3 that I name, find the code that implements it under the ValveReplica folder, and tell me which offline tests cover it and whether any live run showed it.
```

**Port the brain reads to a new build**

```text
Follow the runbook 2026.12.03-21.30_program_port-to-a-new-game-build.md in the .super folder of these docs. Report which of the brain's field reads would be refused on my build.
```

## Navigation

1. [Previous: Appendix: decompilation](A2_decompilation.md)
2. [Contents](D00_00_README.md)
