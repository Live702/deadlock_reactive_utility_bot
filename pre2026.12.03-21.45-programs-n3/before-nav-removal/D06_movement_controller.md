**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-17.15
**Updated:** 2026.12.03-21.47
**Purpose:** Explain movement controller: versions and results within the eight-page module edition.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: chapter
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), consolidating the existing documentation under USER’s eight-page instruction
RM.prov.grounding: Existing project documentation, retained bot/code-r2 source and source history; attending developer’s play review; no new game run
```

## Recap

**Deadworks** is the server plugin framework. **Native code** is compiled machine code. A **scheduler** advances task sequences called schedules. **HMC** is our homebrew movement controller, written for this project. **NVMC** is the native Valve movement controller, the movement code in Valve's own bots, which we drive by sending it goals. Amber and Sapphire are the two teams in the test matches; where a result compares the controllers, it is stated as HMC against NVMC.

Reactive utility selects the destination. A player input command carries view angles, forward and sideways movement, and buttons. Valve’s navigation and its autonomous decisions are different responsibilities, although historical calls often entered both.

**Evidence conventions.** TESTED identifies a measurement counted from a named game run by a team script. SUPPORTED identifies code, offline checks or retained reports. UNKNOWN identifies an unestablished result. The attending developer’s play observations are qualitative judgments. This edition reorganizes the existing evidence; it adds no game tests.

# Movement controller: versions and results

Movement carries out the decision layer’s destination. **Path planning** finds a route through walkable areas; **path following** advances through its intermediate points, or waypoints. A movement routine converts the desired direction into forward/sideways input and buttons, which the game’s normal character code consumes.

## The movement arrangements

The label "our movement" covered several different arrangements. Understanding which part was ours is essential when interpreting a run or choosing code to reuse.

| Arrangement | Our responsibility | Existing machinery used |
|---|---|---|
| Custom route follower | Choose and shorten a route, advance waypoints, slow near the destination and attempt recovery when stuck | Engine navigation-mesh queries find routes across the map's walkable areas; Deadworks `Bots.SetMoveInput` converts the next target point into movement input |
| Delegated movement | Choose the goal and decide when to send, cancel or replace an order | Valve's bot receives `MoveTo`; its scheduler advances the tasks that build and follow the path |
| Later AI-flag-off integration | Choose goals, compose the final player command and add recovery or traversal rules | Valve pathing is still reached through `MoveTo`; `ApplyMovement` uses that path to produce movement input |

The Deadworks `SetMoveInput` helper is outside the supplied bot source, so the custom-follower path does not establish that we implemented the complete conversion from a world-space target to player input.

The later integration disabled the game's AI switches, but it did not stop the brain's complete execution loop. The scheduler still carried the move orders and sometimes selected a fallback movement task after failure. This is why a run labeled "AI off" cannot establish complete independence from Valve's brain.



[![Historical custom and delegated movement arrangements](diagrams/historical-movement-paths.svg)](diagrams/historical-movement-paths.svg)

Our route follower could walk bots down a lane, advance through waypoints, slow near a destination and stop on arrival.

We also fixed unwanted jumping during deliberate holds. Valve’s ledge-climb input was still reaching the character while our code controlled movement; blocking that input during a hold removed the recorded hops.

## Where movement fell short

**Too much standing still.** Bots sometimes held a destination too long, repeatedly chose the place where they already stood, or stayed in retreat after recovering health. These cases needed changes to goal selection as well as movement.

**Unreliable traversal.** Bots struggled to board ziplines and reach raised base platforms. Recovery actions could get a bot moving again without resolving the route that had failed.

## Comparison with Valve

Valve-controlled bots traveled more consistently in the observed tests, and Valve’s movement supported full games. Our follower remained less dependable, particularly when recovering from a failed route or crossing difficult terrain.

The work therefore shifted toward reusing or faithfully reconstructing Valve’s movement code. Later integrations combined our chosen goals and final character inputs with Valve’s pathing and task machinery.



## Movement version map

| Implementation | Code revision or files | What our code owns | What remains in existing machinery |
|---|---|---|---|
| Custom route follower | `GlobalNav.cs`, `ApprovedGroundMovement.cs`, `FirstBot.cs: ComposeForFrame` | Route selection/shortening, waypoint progress, braking and recovery attempts. | Engine route queries and Deadworks `SetMoveInput` for target-point input. |
| Delegated movement | `facdeb3` onward; `GoalDelegationAdapter.cs` | Goal selection, order delivery and resend cadence. | Valve builds and follows the path, including task handling and recovery. |
| Hold-input correction | `c63d30a`, `N5_HOLD_MANTLE_BLOCK` | Blocks the climb input during an intentional hold. | Other movement paths vary with configuration. |
| Missing-route fallback | `f5defde` | Detects a missing custom path segment and requests a fallback. | Valve executes that fallback. |
| Later 6v6 integration | `84adc00` through `5512499` | Final command composition and custom recovery/traversal additions. | Valve pathing and schedules still run under disabled AI settings. |
| Direct native bridge | `e6db99f` | Our native goal/aim integration and command delivery. | Movement still enters `MoveTo` and forced-go tasks. |
| C++ movement reconstruction | `6b57a8a`, branch `n1/move-reconstruct`, retained head `ab79a34` | Copied movement calculations and observation comparison. | Valve drives the observed bots; the copy’s full command output remains unproven. |

## Run table

| Run or comparison | Observed result | Material learning or limitation |
|---|---|---|
| 5 | Ran for about nine minutes and exited cleanly. The run register carries a team report of a user judgment that the combined bot looked lifelike (**SUPPORTED**). | A promising early hybrid, but the judgment does not isolate movement quality and no comparable movement score is recorded. |
| 7d | Across its six seats, bots stood still for roughly five to seven minutes of an eight-minute window. All six fired. | The route/follower candidate was not practically mobile enough. Its causes included holding and input-delivery failures. |
| 11 versus 12 | The HMC (Amber team) still spent about half or more of each eight-minute window stationary. The NVMC (Sapphire team) recorded no stationary time under the report's metric. | Near-goal holding remained even after changes intended to make the bot leave unproductive positions. |
| 12, exit condition | The new condition for leaving a held position never fired in the observed sample. | The test does not establish whether that condition would fix the intended case. |
| 13a–40 | Orders went through the NVMC. | These runs tested our choice and delivery of goals, not the HMC. |
| 43–48 | About 85,000 completed decisions were recorded, but none included all inputs needed to replay the decision. | Final scores could be inspected; complete decision reproduction and tuning from those records remained limited. |
| 8 and 56 | The attending developer observed stalling and hopping during play (**Attending developer judged**). | Input ownership and goal progress needed investigation alongside route following. |
| 57 versus 65 | Recorded hold hops fell from 71 to none after a hold-only mantle-input block. | A useful input-ownership finding. The builds differed in other ways too, so the comparison does not isolate the block as the sole cause. |
| 67 | Tested an exit from repeatedly selecting the position already held. | Its quantitative outcome is **UNKNOWN** in the evidence assembled here. |
| 71 | One lane stood still for about six minutes after no acceptable path segment was found. | A failed route needs an explicit response; zero movement can otherwise persist. |
| 74 | Added fallback to the NVMC when our path segment was missing; exited cleanly. | The configuration acquired a native-path dependency. A clean exit alone does not show the stall frequency improved. |
| Selected runs 60–75 | Ten games ended normally with the NVMC on both teams. | The NVMC supported progression through a match; these were not HMC wins. |
| 109, 125, 127, 130, 133 | Five later 6v6 games reached the game's normal ending. | The combined integration could complete matches, while still using Valve paths and scheduler machinery. |
| 118 | About one fifth of bot time was recorded as stuck. | Recovery quality varied substantially between versions. |
| 134 | The staged demonstration stopped with an error before game end. | Its clocks disagree in the source records; see the duration note below. |

The early speed comparisons and the later match completions answer different questions. The former expose movement weaknesses over short windows; the latter establish that a larger integration could reach an ending. Neither provides a controlled, end-to-end demonstration that the HMC matched the NVMC.

| Later run | Movement configuration | Result |
|---|---|---|
| 183 | Replica-selected goals through Valve’s active bot | Completed the test window; held-position and ground-projection problems remained. |
| 184 | Native bridge with Valve pathing/tasks | Bots reached their selected lane goals. Native scheduling still carried those orders. |
| 187 | Copied movement observing pure-Valve bots | Forward/sideways axes matched on 427,636 of 428,152 commands; other input fields were not fully established. |

## Measurement reference

Durations are elapsed game time, and distance and speed use the game’s world-coordinate units. The tables preserve the source comparison conditions and exact lookup values where useful.

### Early follower measurements

### Independent-follower candidate: run 7d

The report defines "stationary" as horizontal displacement within one world unit for at least three seconds during the same life. The observation window was eight minutes. 

| Bot seat | Stationary time | Average speed, world units/second |
|---|---:|---:|
| Amber 1 | 288 seconds | 39 |
| Amber 4 | 308 seconds | 30 |
| Amber 6 | 302 seconds | 38 |
| Sapphire 1 | 303 seconds | 30 |
| Sapphire 4 | 361 seconds | 18 |
| Sapphire 6 | 418 seconds | Less than 1 |

Sapphire 6 traveled only about 330 world units in total. The frame-cost report also exceeded the team's allotted time for a simulation step: about 35 milliseconds against a roughly 16-millisecond allowance. That allowance was an engineering check, not the user's criterion for lifelike play.

### HMC movement: runs 11 and 12

Each observation window was eight minutes. Stationary time remained substantial even when the bot was near its current destination.

| HMC seat (Amber team) | Stationary time, run 11 | Stationary time, run 12 | Average speed, run 11 | Average speed, run 12 |
|---|---:|---:|---:|---:|
| 1 | 263 seconds | 244 seconds | 94 units/second | 101 units/second |
| 4 | 252 seconds | 247 seconds | 104 units/second | 97 units/second |
| 6 | 293 seconds | 288 seconds | 72 units/second | 77 units/second |

A separate NVMC-only reference, called "Native C" in the reports, recorded roughly 360–390 world units/second on two seats. Different runs and seatings make that a sense of scale rather than a controlled speed comparison. The record contains no matched HMC-versus-NVMC result establishing equivalent movement quality.

### Holding, recovery and traversal

**Mantling** is climbing over a ledge. A **plinth** is the raised platform around an enemy shrine. The task is complete only when the bot reaches and can use the destination; selecting a climb or sending movement input is an intermediate step.

| Issue | Evidence | What remains unresolved |
|---|---|---|
| Re-selecting the current position | Most sampled stationary windows in run 8 were holds very close to a newly selected stand point. | The decision could be unproductive even when the executor correctly held the goal. |
| Direction input without travel | Runs 7/7b recorded stationary bots; reports attributed this to missing direction keys on that path. | Input values and actual displacement need separate checks. |
| Jumping during a deliberate hold | Run 57: 71 hold hops in 259 holds. Run 65 with hold-mantle blocking: none in 230 holds. | Other changes prevent a single-variable causal conclusion. |
| Repeated recovery actions | Run 109 recorded about 890 recovery steps and 410 recoveries; run 133 about 500 steps and 260 recoveries. | More recovery activity is not itself evidence of better route completion. |
| Stuck time | About 13 percent in run 107; roughly 2–4 percent in runs 109–132, with other changes in flight. Run 118 was worse, at about 20 percent. | The improvement cannot be assigned to one recovery change from this comparison. |
| Ziplines | Two rides recorded in run 122 and two in 124; other reported tests generally recorded none. | The custom boarding metric disagreed with the observed rides. Reliable boarding was not established. |
| Shrine platforms | One judged climb in run 127, none in run 130. Earlier run 109 selected platform approaches without reaching them. | The climb features were not shown to resolve base entry consistently. |
| Tower pressure | Run 111 never named a tower in about 44,000 tower-trade decisions; run 116 recorded no applied hero damage on structures. | Completed movement and a game ending did not establish useful hero pressure on objectives. |
| Native fallback under disabled AI switches | Native fallback movement appeared in about 3 percent of sampled run-107 states and about 13 percent in run 109. | The native scheduler remained active, so these runs cannot establish complete brain independence. |

A schedule is Valve's sequence of tasks for an activity. Sending `MoveTo` installs such a sequence; the native task runner builds and advances the path. The later integration used that route even though our code wrote the final player input.

### Full-game outcomes

The five normal endings in the later integration occurred after approximately 18–25 minutes of game time. This is elapsed time in the simulated match, not the time on a wall clock.

| Run | Ending game time | Result in the inherited register |
|---|---:|---|
| 109 | About 18½ minutes | Normal game end |
| 125 | About 22 minutes | Normal game end |
| 127 | About 21½ minutes | Normal game end |
| 130 | About 19½ minutes | Normal game end |
| 133 | About 25 minutes | Normal game end |
| 134 | About 15 minutes on the manifest's game clock | Error; no game end |

For run 134, the register records about 16 minutes while the manifest's game clock records about 15 minutes. How those time bases relate is **UNKNOWN** in the source. This discrepancy does not change the recorded outcome: the run stopped before a normal game ending.

| Lookup | Location or identifier |
|---|---|
| Detailed inherited run entries | Run register |
| Later control and reconstruction runs | [Run ledger](A3_valve_brain.md#run-table) |
| Movement calls, source paths and AI-switch observations | Movement mechanism record |
| Hold-only mantle-input block | Commit `c63d30a`, setting `N5_HOLD_MANTLE_BLOCK` in the supplied `bot/code-r2` history |
| Custom follower and input composition | `FirstBot/FirstBot.cs`, `ComposeForFrame`; `FirstBot/GlobalNav.cs`; `FirstBot/ApprovedGroundMovement.cs` |
| Delegated goal delivery | `FirstBot/Decision/Motor/GoalDelegationAdapter.cs` |
| Custom recovery and traversal | `FirstBot/LeashingNativeController.OwnUnstick.cs`, `FirstBot/LeashingNativeController.OwnZipline.cs`, `FirstBot/LeashingNativeController.PlinthClimb.cs` |

Run labels and source settings should be checked before reproducing a test. Several historical configurations combined our goals with Valve movement, and settings named `ours` still used existing helpers. The [movement overview](D06_movement_controller.md) explains those responsibilities; the global [runs-and-learnings page](D04_perception_reactive_utility_and_meta.md#run-table) identifies useful starting points across the project.

## Code lookup

The custom code remains in the sibling `bot/code-r2` repository. The paths below are relative to that repository. Offline checks run the relevant code without launching a game.

| Start here | What to inspect |
|---|---|
| `FirstBot/GlobalNav.cs`, `FirstBot/ApprovedGroundMovement.cs` | Route queries, approved path segments and the custom follower |
| `FirstBot/FirstBot.cs`, method `ComposeForFrame` | The split between the custom follower, `SetMoveInput`, near-goal braking and the brain-path movement mode |
| `FirstBot/Decision/Motor/GoalDelegationAdapter.cs` | Goal delivery and order cadence when using Valve's movement |
| `FirstBot/LeashingNativeController.OwnUnstick.cs`, `FirstBot/LeashingNativeController.OwnArrival.cs` | Recovery and arrival handling |
| `FirstBot/LeashingNativeController.OwnZipline.cs`, `FirstBot/LeashingNativeController.PlinthClimb.cs` | The incomplete traversal attempts |
| `tests/ExecutorIndependence`, `tests/CombinedHoldArrival` | Offline checks of movement isolation and hold/arrival coordination |

The custom recovery, zipline and plinth features are controlled by settings such as `N5_OWN_UNSTICK`, `N5_OWN_ZIPLINE` and `N5_PLINTH_CLIMB`; the supplied code leaves those features off by default. Inspect the setting and the selected implementation together rather than treating a filename as evidence that a feature was active in a run.

The test projects target .NET 10 and run Python extraction checks during their build. They can be inspected or run offline from `bot/code-r2` with `dotnet run --project tests/ExecutorIndependence` and `dotnet run --project tests/CombinedHoldArrival`. These commands were checked against the supplied project files, not executed for this documentation revision; their present pass status is **UNKNOWN** here. Passing them would check the encoded code behavior; movement quality still requires the relevant game comparison.

The reconstructed movement implementation is in `native/botcore/src/reconstructed_movement.cpp` on `n1/move-reconstruct`, alongside `movement_compare.cpp` and `movement_reader.cpp`. Run 187 observed Valve-controlled bots; it did not deploy that copy as the full movement controller for a team.

## Hooks

Copy a prompt into your LLM with this bundle available to it. Each one hooks a runbook in the `.super` folder, and pasting it authorizes what that runbook lists; the stop points are described on [D01](D01_overview.md#ask-your-llm-to-get-started).

**Change the movement module**

```text
Follow the runbook 2026.12.03-21.30_program_change-a-module.md in the .super folder of these docs. I want to change the movement module so that [describe the behavior]. Say whether the change belongs to the HMC or to how goals are sent to the NVMC, and start from the revision D06's version map names.
```

**Compare HMC and NVMC in a match**

```text
Follow the runbook 2026.12.03-21.30_program_run-a-match.md in the .super folder of these docs. Plan a run that puts the HMC on one team and the NVMC on the other, tell me which of the retained plans and flags would allow it, and stop at anything the runbook says cannot be done.
```

**Review a match for stalls**

```text
Follow the runbook 2026.12.03-21.30_program_review-a-match-replay.md in the .super folder of these docs. Focus my notes on standing still, hopping and failed routes, and show the delegation and movement rows beside each note.
```

**Reproduce the stationary-time runs**

```text
Follow the runbook 2026.12.03-21.30_program_reproduce-a-historical-run.md in the .super folder of these docs. Use run 182 and then the HMC runs 11 and 12 as far as the bundle holds them, and tell me what stops an exact repeat.
```

**Check the movement tests**

```text
Follow the runbook 2026.12.03-21.30_program_build-and-test-the-bot.md in the .super folder of these docs. Run ExecutorIndependence and CombinedHoldArrival first and report what they show.
```

## Navigation

1. [Previous: Aim controller: versions and results](D05_aim_controller.md)
2. [Contents](D00_00_README.md)
3. [Next: Appendix: reuse philosophy](A1_reuse_philosophy.md)
