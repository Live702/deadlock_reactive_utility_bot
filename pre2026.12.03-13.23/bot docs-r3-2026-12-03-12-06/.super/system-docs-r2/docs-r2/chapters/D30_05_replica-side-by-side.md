**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-12.39
**Updated:** 2026.11.30-14.12
**Purpose:** Set Valve's native bot brain beside our C# replica mechanic by mechanic, and trace one REPLICA_CONTROL frame, the enemy path and the buy and ability switches from origin to game state.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: docs agent D for n1
RM.prov.supersedes: docs/chapters/05_replica-side-by-side.md (2026.11.30 first edition)
RM.prov.grounding: n8 Valve specs under _scratch/valve-replica/spec (07.00, 07.25, 07.52, 09.05, 09.39, 05.58) and REFERENCE.md via a read-only research subagent; frozen source 3f7f431 (FirstBot/ReplicaControl.cs, NativeBrainObserver.cs, LeashingNativeController.NativeAim.cs, .Delegation.cs, .StopSeam.cs, ValveAimResearchAdapter.cs, FirstBot.cs, PurchasePortIntegration.cs, Decision/Motor/GoalDelegationAdapter.cs, src/Utility/ValveReplica/*); run 183 logs (manifest, diagnostics log) counted by this agent; rule-A helper 2026.11.30-11.08; feature matrix 2026.11.30-11.09; code-path guide 2026.11.30-07.23 v2; Valve-side decode artifacts and team mail as cited
```

# Chapter 5: Valve's brain and our replica, side by side

## Evidence legend

| Tag | Meaning |
|---|---|
| **DEMONSTRATED** | Observed in a game run. The run number and log file are cited. Counts marked "this chapter's count" were made by the docs agent from the raw log and have not been reviewed by n2 or n9. |
| **SUPPORTED** | Read in source (`path:line` at 3f7f431, relative to the frozen snapshot), in a Valve decode artifact with an address, or shown by a named unit test. It shows what the code says, not what the game does. |
| **ASSUMED** | A declared value or an inference that no artifact establishes. |
| **UNKNOWN** | No file shows it. |

Two different questions run through this chapter and are never merged:

1. **Behavioural parity** (shadow or observe mode): does the replica choose what Valve chooses when both see Valve's inputs? Running Valve's brain for this comparison is benchmarking, the use the 2026.11.28 replica directive permits ([chapter 1, section 1.0](D26_01_system-architecture.md#10-valves-code-and-valves-brain)). The acceptance bar is rule (A): the same schedule, task, goal point and enemy at every native re-selection, 100 percent, in EXACT_INPUTS mode. Rule (A) is **not shown**: five scored runs (154, 155, 156, 157, 161) give 0 valid rows, because every decision row is "baseline not established" (BNE) (`2026.11.30-11.08_helper_rule-a-standing-and-control-runs-168-182.md`, section 1). **DEMONSTRATED** (that the score is 0 valid).
2. **Operational control** (REPLICA_CONTROL mode): does the replica's decision reach the game and move a bot? Partly. In run 183 the replica's orders were applied to all six team-2 bots and Valve's execution code carried out the Move orders (the navigator, entered through the brain's schedule machinery), but Valve's brain also stayed on and decided every mechanic the replica does not host. That brain use on bots our code controls is **DRIFT** under USER's 2026.11.30 ruling. Details in section 4. Under the design goal, the use of Valve's navigator is not the defect; the brain deciding is. The lead chapters [brain-off movement](D24_00a_brain-off-movement.md) and [brain-off aim, fire, abilities and purchases](D25_00b_brain-off-aim-fire-abilities-purchases.md) cover how the execution pieces can run with the brain off.

Terms used throughout:

| Term | Meaning |
|---|---|
| Brain | Valve's per-bot AI object, `CCitadelPlayerBotNPCBrain`, a Source `CAI_BaseNPC` with a schedule/task scheduler, enemy services and a navigator. In this documentation "the brain" means its decision layer (conditions, schedule selection, tasks, enemy choice, its own move, shoot, cast and buy decisions); the navigator and motor are Valve's execution code ([chapter 1, section 1.0](D26_01_system-architecture.md#10-valves-code-and-valves-brain)). |
| Schedule, task | A schedule is an ordered list of tasks (for example `SCHED_BOT_PUSH_LANE` = `GET_PATH_TO_LOCATION`, `WAIT_FOR_MOVEMENT`). The brain re-selects a schedule only when the current one completes, fails or is interrupted. |
| Ladder | Valve's `SelectSchedule`, a strict first-match list of 18 rules plus a fallback. |
| Movement executor | In this chapter, Valve's native code that turns a navigator goal into path following and usercmd movement: execution code. Our own movement code is named explicitly where it appears. This document never calls either anything else. |
| Seat, seated | A team-2 bot registered on our `Delegation` executor, the only executor the replica can drive. |
| Order | The replica's per-bot output under control: **Move** (to a goal point), **Hold** (no travel), or **Yield** (Valve's brain decides). |
| Shadow | The replica computed beside Valve on observed inputs and only logged. |

Sibling chapters: the native brain itself is in [02_valve-native-bot.md](D27_02_valve-native-bot.md), the interop seams in [03_interfaces-and-interop.md](D28_03_interfaces-and-interop.md), our own code structure in [04_our-implementation.md](D29_04_our-implementation.md), control and observability rows in [06_control-and-observability.md](D31_06_control-and-observability.md), evidence status in [07_status-and-evidence.md](D32_07_status-and-evidence.md). Native addresses are collected in [../reference/06_native-symbol-map.md](../reference/D40_06_native-symbol-map.md), flags in [../reference/04_flags-and-modes.md](../reference/D38_04_flags-and-modes.md), runs in [../reference/05_run-register.md](../reference/D39_05_run-register.md).

## 1. What actually runs in REPLICA_CONTROL

The control mode is easy to over-read. This table states, per layer, who decides and whose code executes on a seated team-2 bot, and who invokes Valve's execution code. **DRIFT** marks layers where Valve's brain decides for these bots. All rows **SUPPORTED** by the source cited, and the run-183 column is **DEMONSTRATED** (this chapter's count, `bot/logs/run183-CONTROL-6v6-3f7f431-6883-1x-evidence-completions.jsonl.diagnostics.log`).

| Layer | Who decides | Who executes | Source | Run 183 |
|---|---|---|---|---|
| Schedule choice | Replica (`ValveScheduler` + `ValveScheduleLadder`) | (bookkeeping only) | `FirstBot/ReplicaControl.cs:192-212` | 1,922 team-2 order rows, 1,916 applied |
| Travel goal for PUSH_LANE and RETREAT_WALK | Replica (`ValveControlPlan` Move) | Valve navigator and movement executor, invoked by our `brain.MoveTo` through the brain's `SCHED_FORCED_GO` | `src/Utility/ValveReplica/ValveControlPlan.cs:19-35`, `FirstBot/ValveAimResearchAdapter.cs:66-75` | 638 Move orders (33%), 3,083 MoveTo requests |
| Every other schedule | Valve's brain (the replica says Yield or Hold): **DRIFT** | Valve's own native schedule tasks, invoked by the brain | `ValveControlPlan.cs:22,26-33` | 1,155 Yield (60%), 129 Hold (7%) |
| Enemy | Replica (`ReplicaEnemyState`), when it has one; Valve's brain otherwise (**DRIFT**) | Valve's enemy services via `brain.SetEnemy`; the brain picks freely when the replica has none | `FirstBot/LeashingNativeController.NativeAim.cs:67-83`, `FirstBot/ValveAimResearchAdapter.cs:19-60` | 912 of 1,922 orders carried no enemy |
| Aim, fire, reload | Valve's brain: **DRIFT** | Valve's aim and fire code, invoked by the brain | `FirstBot/ReplicaControl.cs:7`; `ApplyNativeInput` only observes the usercmd (`NativeAim.cs:293-294`, `ValveAimResearchAdapter.cs:114-121`) | not measured here |
| Ability casting | Valve's brain: **DRIFT** | Valve's cast code, invoked by the brain | no host caller of `ValveAbilityChooser` (see section 2) | 3,140 native AbilityExecuted events on team-2 bots |
| Buying | Valve's brain: **DRIFT** | Valve's purchase code, invoked by the brain | no host caller of `ValveShop`; our buy paths off | 53 item upgrades appeared in team-2 inventories |
| Path finding, steering, traversal, stuck recovery | Execution only: follows the goal set by the replica on Move orders, by the brain otherwise | Valve's navigator and movement executor, invoked by our `MoveTo` on Move orders and by the brain otherwise | `FirstBot/Decision/Motor/GoalDelegationAdapter.cs:33-34` (comment: "Valve's movement executor owns path finding, stick values/keys, view, traversal and recovery") | not measured here |
| Leg splitting, re-send and retry cadence of the goal | Ours (declared priors, not Valve) | | `GoalDelegationAdapter.cs:14-22,76-200` | 482 Stop requests |

The plain reading: under REPLICA_CONTROL the replica decides the schedule choice and two travel goals, and it may supply the enemy. Valve's brain stays on and decides everything else (**DRIFT**). Valve's execution code does the actual walking, invoked by our `MoveTo` on Move orders and by the brain otherwise. The walking by Valve's code is not the defect; the brain deciding is.

## 2. Mechanic-by-mechanic correspondence

Status vocabulary for the "Correspondence" column:

| Status | Meaning |
|---|---|
| REPLICATED | Our code is written to the decoded rule and has unit tests (**SUPPORTED**). Parity with Valve in game is not shown for any row (rule (A) at 0 valid). |
| APPROXIMATED | The rule is followed but a constant, timing or step is declared rather than decoded. |
| SUBSTITUTED | The rule may be followed, but its inputs are our own (public state, our probe, our RNG) instead of Valve's. |
| NOT REPLICATED | No C# equivalent runs in the live plugin (the code may exist offline). |
| UNKNOWN (Valve) | The Valve side is not decoded. |

"Use" column: **CONTROL** means the C# element changes what a seated bot does in REPLICA_CONTROL; **SHADOW** means computed and logged only; **OFFLINE** means unit tests only, with no caller in `FirstBot/` (checked by searching `FirstBot/` and the live think chain for the class name, **SUPPORTED**); **VALVE** means Valve's native code does it in control: unless the row says our code invokes it, the brain decides and invokes its own execution code. In control runs, every **VALVE** row and every "yields" entry where the brain decides is **DRIFT** under the 2026.11.30 ruling; a row where Valve's code only executes our goal is not.

Valve addresses below are 6882 RVAs as cited in our source comments, which name n8's decode notes as their origin. The decode artifacts behind them are listed in [02_valve-native-bot.md](D27_02_valve-native-bot.md) and [../reference/06_native-symbol-map.md](../reference/D40_06_native-symbol-map.md). Where this chapter cites only the source comment, the Valve-side evidence is **SUPPORTED** at second hand (static decode, never run).

### 2.1 Perception inputs

| | Valve element | C# element | Correspondence | Use |
|---|---|---|---|---|
| Conditions | `GatherConditions` 0x8256c0, every think: REEVALUATE (brain +0x1898, not while dashing), ZIPLINE_USABLE (0x3bfbc0), SILENCED (state 17), HOLDING_IDOL (state 155). HEALTH_CRITICAL, OBJECTIVE_LOST, OUT_OF_AMMO have no setter on 6882 (`ValveScheduler.cs:18-28` comment). | `ValveConditions.Gather` `src/Utility/ValveReplica/ValveScheduler.cs:40-49`. Under control the facts are built in one place, `ReplicaControl.Conditions` `FirstBot/ReplicaControl.cs:167-168`, with Reevaluate false, dash false, Silenced null. | REPLICATED in the pure function; SUBSTITUTED in control (only ZiplineUsable and HoldingIdol can fire; Reevaluate is declared false, `ReplicaControl.cs:56-57,195`) | CONTROL, SHADOW |
| Own state | Brain reads its pawn (health, modifiers, zipline state) inside the think. | `NativeBrainObserver.CaptureC` `FirstBot/NativeBrainObserver.cs:783`, record `CFrame` `:659-660` (alive, health, position, game state, fountain, zipline, idol, zip usable, native fields, obscured). | SUBSTITUTED (read from public entity state and version-guarded native fields after Valve's think, not inside it; the read order is the subject of the frame-order probe `:684-690`) | CONTROL, SHADOW |
| Enemy memory | Brain enemy memory at brain +0xd40, filled by `UpdateEnemies` (`ValveShadow.cs:44` comment). | Control: `ReplicaEnemyStep` `NativeBrainObserver.cs:79-97` builds the replica's own memory from the public trooper, hero and structure census (`ReplicaCandidateHandles` `:99-107`) and our own LOS probe `NativePickLos` (`:108-117`). Shadow: `ResolveMemory(native)` reads Valve's memory (`:807`). | SUBSTITUTED in control (by design, rule C4, `ReplicaControl.cs:8-9,121-122`); shadow reads Valve's | CONTROL, SHADOW |
| Pick LOS | LOS trace 0xd52fa0, mask 0x1041 (`ValvePickLos.cs:5` comment; feature matrix row 3.1). | `ValvePickLos` `src/Utility/ValveReplica/ValvePickLos.cs:8-43`, host trace `FirstBot/NativePickLos.cs:41-101`. | REPLICATED for the seen bit: 23,133 eligible rows, 0 mismatches per the feature matrix row 3.1 (**DEMONSTRATED** by n9, run not named there; equivalence of one bit, not of the choice) | CONTROL, SHADOW |

### 2.2 Schedule selection

| | Valve element | C# element | Correspondence | Use |
|---|---|---|---|---|
| Ladder | `SelectSchedule` 0x864390 (6882), strict first match; rule 6 is the Director pre-pass 0x865b30, a side effect (`ValveScheduleLadder.cs:2-6,58`). | `ValveScheduleLadder.Decoded` `src/Utility/ValveReplica/ValveScheduleLadder.cs:59-79`; `Select` `:47-57` (an Unknown row fails closed and is skipped). Fallback `SCHED_MOVE_WITHOUT_GOAL` `:79`. | REPLICATED (order and predicates). Tests: `ValveReplicaScheduleTests.cs`, `ValveReselectionDataTests.cs` | CONTROL, SHADOW |
| Ladder facts | Valve evaluates its own fields at the instant of re-selection. | `ValveShadow.Think` `ValveShadow.cs:103-140` builds STRICT and ASSUMED facts; `ValveHostedThink.Think` `ValveHostedThink.cs:28-45` overlays hosted LaneGoal, DefendBase, flag F, zipline-from-base and retreat, and forces `Attack=false` (`:39`). Control uses `shadow.AssumedFacts with ReevaluateFlag=false` (`ReplicaControl.cs:194-195`). | Mixed. Rule 05 SUBSTITUTED (declared false). Rule 08 APPROXIMATED (threshold 20 assumed when flag F is unknown, `ValveShadow.cs:131-132`). Rule 09 reads Valve's own +0x1890 (`NativeBrainObserver.cs:858`, listed in `ReplicaControl.ValveBrainInputsStillRead` `:119`). Rule 15 forced false (decoded dead on 6882 per n8). Rules 01, 02, 14, 17 take declared defaults when unread (`ValveShadow.cs:84-99`). | CONTROL, SHADOW |
| Lane number fed to the ladder's lane goal | Brain working lane m_pBot +0x4990 (`ReplicaControl.cs:27`, n8). | `ValveLaneInput.Choose` `src/Utility/ValveReplica/ValveLaneInput.cs:11-13`. With `N5_REPLICA_WORKING_LANE=1` (ON in run 183) control feeds Valve's working-lane field; otherwise the controller's AssignedLane. | SUBSTITUTED either way. With the flag ON this is a Valve-written field feeding control that `ValveBrainInputsStillRead` (`ReplicaControl.cs:119`) does not list. | CONTROL |

### 2.3 Task execution

| | Valve element | C# element | Correspondence | Use |
|---|---|---|---|---|
| Task lists | Bot schedule loader 0x832360, generic loader 0x6e3360 (FAIL, FORCED_GO), from the 6872 classification `2026.11.25-23.37_effort_native-bot-reuse/binary/schedule-classification-6872-n8/bot-schedule-registration-groups.json` (`ValveSchedules.cs:2-5`). 6882 confirmation of every list pending (same comment). | `ValveSchedules.Tasks` `src/Utility/ValveReplica/ValveSchedules.cs:24-45`; interrupt sets `:69-83` (loader 0x832d00). | REPLICATED as data (6872 source, 6882 confirmation pending: APPROXIMATED for 6883) | CONTROL, SHADOW |
| Task loop | CAI `RunTask` / task status; re-selection only on completion, failure or interrupt, no timer (n8 13:29, `ValveScheduler.cs:2-11`). | `ValveScheduler.Tick` `ValveScheduler.cs:111-139`; `WouldEnd` `:144-154`. | REPLICATED for the loop logic. In control, Tick runs only on frames where WouldEnd is true (`NativeBrainObserver.cs:789,866`), so a non-last task advances only through the two declared flags (`ValveScheduler.cs:95-102`). | CONTROL |
| Task status | Native tasks report their own status. | PUSH_LANE: `ValveTaskSemantics.Status` `ValveScheduler.cs:62-76` (100 u, GET_PATH decoded at 0x809110). All others: host-declared in `ReplicaControl.Status` `ReplicaControl.cs:174-189` (100 u arrival for RETREAT_WALK, 120 s move timeout, 2 s Hold recheck, RandomFloat(1,2) for MOVE_WITHOUT_GOAL via `ReplicaWait.cs:2-15`). `PathBuilt` is never supplied (`ReplicaControl.cs:170`: third argument null), so GET_PATH completes only inside 100 u. | APPROXIMATED (declared timings, `ReplicaControl.Assumptions` `:57`) | CONTROL |
| Task execution | Native tasks move, aim, cast, ride. | None. The replica executes no task. A Move hands a goal to Valve's execution code (the navigator through `MoveTo`, section 3.1); every other schedule is left to the brain's own task code (**DRIFT** in control). | NOT REPLICATED | VALVE |
| Retreat latch | brain +0x1720, set by rule 08, cleared by rule 12. | `ValveScheduler.RetreatLatch` `ValveScheduler.cs:84,135`. | REPLICATED | CONTROL (no consumer reads it under control: **SUPPORTED** by search) |

### 2.4 Enemy selection and retention

| | Valve element | C# element | Correspondence | Use |
|---|---|---|---|---|
| Choose and retain | `ChooseEnemy` 0x5e7ba0, `ShouldChooseNewEnemy` 0xd66090, `BestEnemy` 0xd47310, candidate builder 0xd51360, sort 0xd43790/0xd45350, `PriorityEvaluator` 0x828310 (`ValveTargeting.cs:3`). | `ValveEnemyPicker.Choose` `src/Utility/ValveReplica/ValveTargeting.cs:126`, `ValveEnemyRetention.Keep` `:163`, `ReplicaEnemyState.Step` `src/Utility/ValveReplica/ReplicaEnemyState.cs:39-56`. Tests: `ValveEnemyPickTests.cs`, `ReplicaEnemyStateTests.cs`. | REPLICATED logic, SUBSTITUTED inputs: own memory, re-pick interval 0.2 s declared, jitter 0, dirty only on enemy death and own death or respawn, own seeded RNG (`ReplicaControl.EnemyAssumptions` `:120`) | CONTROL (handed to Valve, section 3.2) |
| Set enemy | `SetEnemy` 0x618a10. | Deadworks `brain.SetEnemy(entity)` called from `ValveAimResearchAdapter.TickTarget` `FirstBot/ValveAimResearchAdapter.cs:41` only when Valve's current enemy differs. | Ours calls Valve's | CONTROL |
| Retention parity | Valve's deadline and dirty flag are written by the same think that picks. | Shadow feeds Valve's previous-frame values (`ValveRetentionPrev`, `NativeBrainObserver.cs:786`). | Rule (A) BNE: run 157 enemy retention 1,133 identical, 1 fail, 6,028 BNE (feature matrix row 3.1, a diagnostic, not accuracy) | SHADOW |

### 2.5 Aim and fire

| | Valve element | C# element | Correspondence | Use |
|---|---|---|---|---|
| Aim point and error | `AimUpdate` 0x8705d0, aim-target source 0x82d7a0, per-shot error 0x82d050, hero and NPC aim points 0x8088c0 / 0xd474c0 (`ValveAim.cs:3`). Final smoothing and recoil: not decoded (feature matrix row 3.4, n8 11.03). | `ValveAim` `src/Utility/ValveReplica/ValveAim.cs:13-61`. Its only reference outside its file is `ValveZiplineTasks.cs`, which itself has no host caller. | NOT REPLICATED in the plugin (OFFLINE code). Smoothing UNKNOWN (Valve). | VALVE |
| Fire and reload | `CombatDecision` 0x854260, `GunAttack` 0x8558b0, `Reload` 0x855cd0 (`ValveGun.cs:3`). | `ValveGun`, `ValveReload` `src/Utility/ValveReplica/ValveGun.cs:11-53`. No reference outside the file. | NOT REPLICATED in the plugin (OFFLINE) | VALVE |
| Our homebrew aim | (none) | `ValveAimMotor` `FirstBot/Decision/Motor/ValveAimMotor.cs:41`, driven by `LeashingNativeController.BAim.cs` only with `N5_B_AIM=1` and the native brain off (`BAim.cs:6,17`). Control requires `N5_LEASH_NATIVE_AIM=1` (`ReplicaSeating.cs:12`), so the two cannot combine: the seating guard ties replica control to brain-on aim. `N5_B_AIM=0` in run 183 (manifest). | not used in control | none |

### 2.6 Movement, navigation and goal points

| | Valve element | C# element | Correspondence | Use |
|---|---|---|---|---|
| PUSH_LANE goal | `LaneGoal` 0x81da20, StandPoint and SafeSpot (0x80b9e0 / 0x80aff0 / 0x823360, `ValveSafeSpotScore.cs:3`). | `ValveLaneGoal.Evaluate` `src/Utility/ValveReplica/ValvePushLane.cs:142`, hosted by `ValveReplayHost.Host` `ValveReplayHost.cs:104-150`, output `GoalPreSnap` (`:149`) becomes the Move goal (`ReplicaControl.cs:202`). | APPROXIMATED and SUBSTITUTED: in control the input mode is FAIR, so `SpotWorld` returns null (`NativeBrainObserver.cs:269-271`) and SafeSpot tests are the all-pass substitute (`ValveReplayHost.cs:12,123`); the base point is the Patron position unless EXACT (`:111`). Rule (A) goal parity: 0 of 3,441 stand rows within 1 u of Valve's in run 161, median miss 724 u (rule-A helper, section 1, **DEMONSTRATED**). | CONTROL |
| RETREAT_WALK goal | `RetreatChooser` 0x81dc60; Valve's home point. | `Home(team)`: centroid of `info_team_spawn` entities, `NativeBrainObserver.cs:34-41` via `ValveHomeSubstitute`. | SUBSTITUTED (`ReplicaControl.Assumptions`: `RetreatHome=substitute`, `:57`) | CONTROL |
| Goal snap | Valve's own snap for PUSH_LANE: not established (`ReplicaControl.cs:34-35`). | Optional `Nav.GetNearestPoint(goal, 500, hull 0)` via `ReplicaGoalSnap.Resolve` `FirstBot/LeashingNativeController.Delegation.cs:51`, flag `N5_REPLICA_GOAL_NAV_SNAP` (ON in run 183). | SUBSTITUTED (diagnostic). Run 183: 14 of 1,745 snaps returned null (this chapter's count). | CONTROL |
| Goal delivery | Valve's schedule writes its navigator goal itself. | `GoalDelegationAdapter.Update` `FirstBot/Decision/Motor/GoalDelegationAdapter.cs:76-200`: legs of at most 1,000 u (`:194`), goal change at 150 u (`:155`), arrival 50 u, request tolerance 40 u, 3 s stall retry, 0.75 s re-assert interval, refusal after 3 failed re-asserts (`:174-179`). All declared priors, "NOT recovered native scheduler thresholds" (`:14-17`). | SUBSTITUTED (our cadence) | CONTROL |
| Path following and steering | Navigator `m_pNavigator->m_pPath`, movement executor; hull-aware distance 0x6baf10 / 0x6bb330 (feature matrix row 4.2). MoveTo's native target: see section 3.1. | Valve's own, invoked by our code through `brain.MoveTo`. A pure C# movement executor exists (`ReplicaSteering`, `ReplicaTraversal`, `ReplicaStuck` in `src/Utility/ValveReplica/ValveMovement.cs:36-189`, tests `ReplicaMovementTests.cs`) but has no host caller. | NOT REPLICATED in the plugin; Valve's execution code executes. Under the design goal this reuse is acceptable; the open issue is that `MoveTo` passes through the brain's schedule machinery while the brain is on | VALVE (execution of our goal) |

### 2.7 Lane push and lane front

| | Valve element | C# element | Correspondence | Use |
|---|---|---|---|---|
| Front S/O and blend | Director front, per active lane and team (`ValveDirector.cs:18-35` comments, 0x84d880, 0x8a6590). | `ValveDirectorFront.Compute` `src/Utility/ValveReplica/ValveDirector.cs:38`, `ValveFrontPoints` `:54`. | APPROXIMATED: the first-minute front formula is unresolved (feature matrix row 2.2) | CONTROL (through the PUSH_LANE goal) |
| Ground drop | Two 2,000 u traces, mask 0x3011, 0xc661b0 via 0xc66170 (`ValveGroundDrop.cs:3,14`). | `ValveGroundDrop`, host `FirstBot/NativeFrontDrop.cs`, flags `N5_VALVE_REPLICA_NATIVE_FRONT_DROP=1` and `..._UP_TRACE=1` in run 183. | APPROXIMATED (mask bits not decoded) | CONTROL |
| Lane nodes | Lane marker paths, resampling 0x2608740, next node 0x8a89b0 (`ValveLaneNodes.cs:37,89`). | `ValveLaneNodes`, `ValveLanePathTable` (generated table), lane geometry from `LaneGeometryCatalog` unless `N7_VALVE_EXACT_LANE_PATHS=1` (`NativeBrainObserver.cs:139-145`). | REPLICATED as data when the exact table is used; else SUBSTITUTED | CONTROL |
| Lane assignment and objective plan | `ChangeLane` 0x807260, objective planner 0x817090, lane objective at controller +0x4998. | `ValveLaneAssigner`, `ValveObjectivePlanner` `ValveDirector.cs:93-187`. Under control the lane objective input is set to null (`NativeBrainObserver.cs:859`). | NOT REPLICATED in control (lane comes from Valve's working lane or AssignedLane, section 2.2) | SHADOW / OFFLINE |

### 2.8 Retreat

| | Valve element | C# element | Correspondence | Use |
|---|---|---|---|---|
| Trigger | `ShouldRetreat` 0x8075a0 (`ValveRetreat.cs:2`); threshold 15 or 20 percent by lane flag F. | `ValveRetreat.Decide` `src/Utility/ValveReplica/ValveRetreat.cs:56-73`; hosted F in `ValveHostedThink.cs:43`. | APPROXIMATED: when F is unknown, ASSUMED threshold 20 (`ValveShadow.cs:131-132`) | CONTROL |
| Variant | Walk versus zipline by zipline-usable 0x3bfbc0, node finder, reachability. | Same function `:65-72`; `N5_REPLICA_ASSUMED20_ZIPLINE=1` (run 183) keeps the zipline upgrade when usable, node and reachable are all true (`ValveShadow.cs:132`). | APPROXIMATED (zipline-usable value assumed; feature matrix row 5.1) | CONTROL selects; RETREAT_WALK is a Move, RETREAT_ZIPLINE is a Yield |
| Execution | RETREAT_WALK tasks, RETREAT_ZIPLINE tasks. | Move to `Home` for walk; Yield for zipline (`ValveControlPlan.cs:30-33`). Run 183 team 2: 24 RETREAT_WALK Moves, 67 RETREAT_ZIPLINE Yields (this chapter's count). | walk SUBSTITUTED goal, Valve executes; zipline VALVE | CONTROL / VALVE |

### 2.9 Ziplines

| | Valve element | C# element | Correspondence | Use |
|---|---|---|---|---|
| Riding rule | rule 11, MODIFIER_STATE_USING_ZIPLINE 89. | Ladder row `ValveScheduleLadder.cs:71`. | REPLICATED | CONTROL (yields) |
| Zipline from base | 0x81e3f0. | `ValveZipFromBase.Decide` `src/Utility/ValveReplica/ValveZipFromBase.cs:26`, called in `ValveHostedThink.cs:42`. | REPLICATED per decode; 18 of 119 scored rows disagreed in the run-157 diagnostic (feature matrix row 1.12) | CONTROL (yields) |
| Node finder | 0xc3f1b0; nav projection 0x54de00. | `ValveZiplineFinder.Find` / `Facts` `ValveZiplineFinder.cs:57,77`, host `ZipFinding` `NativeBrainObserver.cs:843`. | REPLICATED with SUBSTITUTED projection (`Nav.GetNearestPoint`, `ValveZiplineFinder.cs:8-9`) | CONTROL |
| Board, ride, dismount | Tasks 0x8566a0, 0x856910; attach state; hold gate 0x4b7a60. | `ValveZiplineTasks` `src/Utility/ValveReplica/ValveZiplineTasks.cs:48-132`, no host caller. | NOT REPLICATED in the plugin (OFFLINE) | VALVE (ZIPLINING, USE_ZIPLINE_FROM_BASE, RETREAT_ZIPLINE all Yield) |

### 2.10 Shop and abilities

| | Valve element | C# element | Correspondence | Use |
|---|---|---|---|---|
| Shop | Shop think 0x858a40 (siblings 0x859130, 0x877d20), buy-now 0xc6f0f0 / 0x864e30 / 0xc626c0 / 0x8650c0 (`ValveShopAndAbilities.cs:2`). Item choice random per n8 (feature matrix row 7.4). | `ValveShop.Choose` `src/Utility/ValveReplica/ValveShopAndAbilities.cs:46`, "nothing here sends a buy" (`:4-5`). No host caller. | NOT REPLICATED in the plugin (OFFLINE) | VALVE |
| Ability chooser | 0x853a40, pending-ability clear 0x7d8bb0; pending ability at brain +0x1890. | `ValveAbilityChooser` `ValveShopAndAbilities.cs:57`, `ValveAbilityRule.Evaluate` `ValveAbilityRule.cs:32`. No host caller. | NOT REPLICATED in the plugin (OFFLINE) | VALVE |
| USE_ABILITY selection | Rule 09 fires on +0x1890 != 0xffff. | Ladder row 09 reads Valve's +0x1890 (`NativeBrainObserver.cs:858`), Plan yields (`NotHosted:BotUseAbility`). Run 183: 175 team-2 USE_ABILITY Yields. | SUBSTITUTED (the trigger is Valve's own output) | CONTROL yields to VALVE |
| Kill switches | (none) | `REPLICA_DISABLE_BUY`, `REPLICA_DISABLE_ABILITIES` `FirstBot/ReplicaControl.cs:41-45`. They gate only our own paths; see section 5. | n/a | none on Valve |

### 2.11 Objectives and idols

| | Valve element | C# element | Correspondence | Use |
|---|---|---|---|---|
| Defend base | Census 0x81c350 (enemy hero pawns within 2,000 u 2-D of the base point; `ValveReplayHost.cs:94-97`). | `ValveReplayHost.DefendBase` `ValveReplayHost.cs:90`. Plan yields (`NotHosted:BotDefendBase`). | REPLICATED selection; base point SUBSTITUTED (Patron) in FAIR mode | CONTROL yields to VALVE. Run 183: 572 team-2 DEFEND_BASE Yields, the largest single order class (this chapter's count) |
| Defend objective | Rule 16, controller +0x4998 = 2. | Ladder row 16; LaneMode input is null under control (`NativeBrainObserver.cs:859`), so the ASSUMED `LaneMode=0` makes it never fire (`ValveShadow.cs:124`). | NOT REPLICATED in control | none |
| Return and retrieve idol | 0x81e200, 0x81df20; idol assignment 0x872cb0. | `ValveReturnIdol.Decide` `ValveReturnIdol.cs:21`; `ValveIdolAssignment` (observer `IdolMapObserve`); `RetrieveIdol` defaults false when unread (`ValveShadow.cs:92`). Plan yields. | APPROXIMATED selection, VALVE execution | CONTROL yields |
| Support ally, attack | 0x81bd40, 0x81bad0 (Priority always 0, gate dead on 6882 per n8). | Ladder rows 14, 15; Attack forced false (`ValveHostedThink.cs:39`). | REPLICATED as dead | none |

### 2.12 Difficulty and randomness

| | Valve element | C# element | Correspondence | Use |
|---|---|---|---|---|
| Difficulty | `CBotDifficultyDefinition` constructor 0x73c1c0, serializer 0x751ef0, record at bot +0x4b98; `bot_difficulty.vdata`. | `ValveDifficulty` `src/Utility/ValveReplica/ValveDifficulty.cs:7-79`, chosen by the pawn's native difficulty name (`:76`); unknown name means no hosting (`NativeBrainObserver.cs:826-827`). | REPLICATED as data; unauthored fields null (UNKNOWN) | CONTROL, SHADOW |
| RNG | Valve's shared global stream (`ValveRngStreams.cs:2-4`). | `ValveRandom` = `System.Random(seed)` `ValveAim.cs:5-10`; per-bot host RNG seeded by handle (`NativeBrainObserver.cs:828`); enemy RNG `ValveRngStreams.Seed` (`ReplicaControl.cs:134`); MOVE_WITHOUT_GOAL wait hash (`ReplicaWait.cs:6-15`). | SUBSTITUTED by design: "cannot be matched draw-for-draw" (`ValveRngStreams.cs:2-4`). Rule (A) requires random outcomes read from Valve's storage, not re-drawn, so every row with a draw is BNE until Valve's stored outcome is read. | CONTROL, SHADOW |

## 3. End-to-end traces

Control direction is written as "caller -> callee". "Data" is what crosses the hop. Every hop is **SUPPORTED** by the line cited unless tagged otherwise. Line numbers are at 3f7f431; the code-path guide (`2026.11.30-07.23_helper_replica-control-code-path-guide-53595ef-v2.md`) was written at 53595ef, and section 6 lists where its line numbers no longer match.

### 3.1 Movement order: one frame in REPLICA_CONTROL

![Communication diagram of one REPLICA_CONTROL frame](../diagrams/d-replica-control-communication.svg)

![Sequence diagram of one REPLICA_CONTROL frame](../diagrams/d-replica-control-sequence.svg)

Two plugin hooks are involved. Hook A is `NativeBrainObserver.OnGameFrameCore`; hook B is `FirstBot.OnGameFrameCore`. Both are Deadworks frame callbacks. The source does not fix their order within one server frame, so whether an order selected in hook A is applied in the same frame or the next one is **UNKNOWN**. The order is stored per bot and re-applied every frame until replaced, so the uncertainty is at most one frame of latency.

**Preconditions.** Control is on only if `N5_REPLICA_CONTROL=1`, `N5_VALVE_REPLICA=1`, `N7_VALVE_PICK_LOS=1` and neither EXACT_INPUTS nor CAPTURED_STAND is set (`ReplicaControl.cs:14-20`). The launch is refused if a locomotion bypass env var is on or team 2 is not on Delegation with native aim (`ReplicaControl.cs:229-230`, `ReplicaSeating.cs:9-13`, `ReplicaBypassEnv.cs:34-46`). Run 183 config receipt: `replicaControl.enabled=true`, all four bypasses `"0"`, `team2Executor=delegation`, and `N5_REPLICA_CONTROL_SEATED delegation=6 expected=6` (**DEMONSTRATED**, run 183 diagnostics log, first lines).

| # | Caller -> callee | `file:line` | Data passed | What happens |
|---|---|---|---|---|
| A1 | Deadworks -> `NativeBrainObserver.OnGameFrameCore` | `FirstBot/NativeBrainObserver.cs:505-519` | `simulating` | Loops over owned bots, observe-fixture seats and reference seats (`:514`). |
| A2 | -> `Observe(handle,tick)` | `:752-795` | handle, tick | Reads Valve's current schedule, task and enemy (`:758-765`) for logging and for the Yield-completion test. |
| A3 | -> `CaptureC(pawn,tick,alive)` | `:783` | pawn | Returns `CFrame` (`:659-660`): alive, health, position, zip usable, holding idol, native fields. |
| A4 | -> `ReplicaControl.Due` | `:789` -> `FirstBot/ReplicaControl.cs:155-160` | handle, life, now, position, alive, zipUsable, holdingIdol, Valve schedule name | Builds `Status`, `Conditions`, `TaskInputs` and asks `ValveScheduler.WouldEnd` (`ValveScheduler.cs:144-154`). Returns `controlDue`. No state change. |
| A5 | -> `ReplicaEnemyStep` -> `ReplicaControl.StepEnemy` -> `ReplicaEnemyState.Step` | `:791`, `:79-97` -> `ReplicaControl.cs:130-143` -> `ReplicaEnemyState.cs:39-56` | eye, team, difficulty, lazy perception, LOS probe | Updates the replica's own `EnemyNow` (section 3.2). |
| A6 | -> `ReplicaControl.Tally` | `:793` -> `ReplicaControl.cs:86-116` | position, Valve schedule, Valve enemy | Counts controlled, yielded, held frames; writes `N5_REPLICA_CONTROL_STATE` every 10 s. Measurement only. |
| A7 | early return | `:794-795` | | If no row is due and `controlDue` is false, stop here. |
| A8 | -> `ValveHostedThink.Think` | `:865` -> `src/Utility/ValveReplica/ValveHostedThink.cs:28-45` | difficulty, `ValveShadowObservation` (`:844-848`), host, per-bot RNG, `ValveHostInputs` (`:856-860`) | `ValveReplayHost.Host` computes lane front, lane goal, DefendBase, flag F and the pre-snap goal (`ValveReplayHost.cs:104-150`); `ValveShadow.Think` builds STRICT and ASSUMED ladder facts (`ValveShadow.cs:103-140`). Returns `ValveShadowResult` and `hosted`. |
| A9 | -> `ReplicaControl.Select` (only if `controlDue`) | `:866` -> `ReplicaControl.cs:192-212` | `shadow`, `hosted`, `Home(team)`, Valve schedule name, zipUsable, holdingIdol | Takes `AssumedFacts with ReevaluateFlag=false` (`:194-195`). |
| A10 | `Select` -> `ValveScheduler.Tick` | `ReplicaControl.cs:200` -> `ValveScheduler.cs:111-139` | now, task status, conditions, facts, task inputs | Ends the schedule (first selection, after fail, interrupt, failed or last task complete) and calls `ValveScheduleLadder.Select(facts)` (`ValveScheduler.cs:134`). If Tick does not end the schedule although Due said it would, the frame is counted as a peek disagreement and no order is made (`ReplicaControl.cs:201`). |
| A11 | `Select` -> `ValveControlPlan.Plan` | `ReplicaControl.cs:202` -> `ValveControlPlan.cs:19-35` | schedule, rule, `{PushGoal = hosted.GoalPreSnap, RetreatHome = Home(team)}`, `EnemyNow` | Returns `ValveControlOrder`: Move for PUSH_LANE or RETREAT_WALK with a usable goal; Hold for None, BOT_IDLE, WAIT_FOR_REEVALUATE, FAIL; Yield otherwise. |
| A12 | order store | `ReplicaControl.cs:203-210` | order | `State.Order`, `OrderAt`, Yield wait; writes `N5_REPLICA_CONTROL_ORDER` with `applied` true only on the Delegation executor. |
| B1 | Deadworks -> `FirstBot.OnGameFrameCore` -> `PlanCommandIntents` | `FirstBot/FirstBot.cs:370`, `:412`, `:340-368` | | `CheckSeating` (`:344`) writes the seated receipt once. Then for each owned live bot `ComposeForFrame` (`:360`). |
| B2 | -> `LeashingNativeController.Apply` -> `ApplyNativeAim` | `FirstBot.cs:274-275` -> `FirstBot/LeashingNativeController.cs:494-501` -> `LeashingNativeController.NativeAim.cs:95` | pawn, scratch usercmd | Under control our two emergencies are skipped (`LeashingNativeController.cs:499-500`). With native aim on, control goes to `ApplyNativeAim`. |
| B3 | our planners | `NativeAim.cs:97-98` | | `PlanRuneMelee`, `PlanMidBossFire`, `PlanAbility`, `PlanLevelUp` each return at once when their own flag is off (`Runes.cs:191`, `MidBoss.cs:42`, `AbilityPort.cs:25`, `AbilityLevelUp.cs:29`). They are not gated by the control flag itself. |
| B4 | utility cancellation off | `NativeAim.cs:100,109` | | Both persona cancellations are disabled under control. |
| B5 | -> `SetNativeEnemy(...,"frame")` | `NativeAim.cs:116` -> `:58-92` | | Enemy path, section 3.2. |
| B6 | persona runner | `NativeAim.cs:116` | `Context(a)` | `a.Runner.Tick` still runs our utility persona and produces `intent`; the next line replaces it. |
| B7 | -> `ReplicaControl.TryOrder` and `Command` | `NativeAim.cs:117` -> `ReplicaControl.cs:75-80`, `:270-273` | stored order, actor, tick, epoch | Move: `LeashCommand` with `Stand = goal` (source `Replica`), `MoveRequested = true`. Hold or Yield: `Stand = default`, `MoveRequested = false`. The command is stamped with this frame's actor, tick and epoch, which the executor checks. |
| B8 | no order yet | `NativeAim.cs:118` -> `ReplicaControl.cs:266-267` | | Same release form, so the persona's stand never reaches a seated bot. |
| B9 | bypass returns | `NativeAim.cs:127-170` | | Rune platform, Urn, hold delivery and zipline travel can each return before the executor. All four are off and refused at launch under control. |
| B10 | -> `ApplyDelegatedMovement` | `NativeAim.cs:172-175` -> `LeashingNativeController.Delegation.cs:17-106` | intent | Validity requires a live brain and `intent.Actor`/`Tick` equal to this frame (`:21-22`). Threat override is off under control (`:27`). |
| B11 | -> `GoalDelegationAdapter.Update` | `Delegation.cs:36-37` -> `FirstBot/Decision/Motor/GoalDelegationAdapter.cs:76-200` | life, brain handle, epoch, tick, now, own position, `Stand`, `MoveRequested`, native receipt (`Delegation.cs:30-34`) | Returns a `DelegationOrder`: `MoveTo` with a leg goal at most 1,000 u ahead (`:194`), `Stop`, or `None`. Reasons include FirstGoal, GoalChanged, Resume, NextLeg, StallRetry, DriftRetry, Arrived, NativeRefused. |
| B12 | -> `ReplicaControl.NoteRefused` / `NoteArrived` | `Delegation.cs:38-39` -> `ReplicaControl.cs:214-225` | | A refusal fails the Move at the next peek; arrival completes it when `N5_REPLICA_ARRIVAL_COMPLETES=1` (ON in run 183). |
| B13 | goal snap | `Delegation.cs:51-53` | leg goal | With `N5_REPLICA_GOAL_NAV_SNAP=1`, `Nav.GetNearestPoint(goal, 500, hull 0)`. |
| B14 | -> `ValveAimResearchAdapter.RequestValveMove` -> `brain.MoveTo` | `Delegation.cs:54` -> `FirstBot/ValveAimResearchAdapter.cs:66-75` | pawn, leg goal, `run = true`, `tolerance = 40` | **The native call.** Deadworks' `CCitadelPlayerBotNPCBrain.MoveTo(goal, run, tolerance)`. The receipt string is "REQUESTED"; acceptance and adherence are not observed by this call. |
| B14' | Stop path | `Delegation.cs:56-58` -> `StopSeam.cs:46-48` -> `:16` | | With hold delivery and own-arrival inhibit off (run 183), `CancelNativeOrder` calls `brain.Stop()`. |
| B15 | placeholders | `Delegation.cs:65` | | Writes zero axes into the scratch command, which this executor never sends ("unused cached placeholders", `:63-64`). |
| C1 | Deadworks -> `FirstBot.OnProcessUsercmdsCore` -> `ApplyNativeInput` | `FirstBot.cs:238-245` -> `NativeAim.cs:267-316` | each usercmd | Enemy again (`:275`), then `ObserveCommand` reads the usercmd and writes nothing for the Delegation executor (`:293-294`, `ValveAimResearchAdapter.cs:113-121`). |

**What Valve's code does with the order.** The 07:23 code-path guide says "The native behind MoveTo is not decoded". That was overtaken two minutes later: n8 decoded it at 07:25 (mail `command/mailbox/to-claude/2026.11.30-07.25.31_claude-servitor-8_3901671.md`, spec `_scratch/valve-replica/spec/2026.11.30-07.25_spec_valve-moveto-native-forced-go-schedule.md`, n2 accepted it as static at 07:26). Deadworks `MoveTo` calls `NativeNpcMoveTo` -> `CAI_BaseNPC::ForceNpcGo`, located in 6883 at 0x1805f3c10 by its Deadworks signature. It stores the goal, tolerance and run flag in the brain, is never vetoed, and sets `SCHED_FORCED_GO` = `GET_PATH_TO_LASTPOSITION`, `WAIT_FOR_MOVEMENT`; the path is built on the next think and the native movement routine 0x854810 steers along it (**SUPPORTED**, static). FORCED_GO has no interrupt conditions. It ends on arrival (default 48 u, or the tolerance we pass, 40 u), on a path failure, or on another SetSchedule; then Valve's ladder re-selects, and if that yields PUSH_LANE its path task replaces the navigator request (`_scratch/valve-replica/spec/2026.11.30-09.05_spec_valve-forced-go-end-conditions-wait-for-movement.md`, `...-07.52_spec_valve-forced-go-overwrite-native-reselect.md`, `...-09.39_spec_valve-push-lane-walk-and-forced-go-request.md`; **SUPPORTED**, static). `brain.Stop()` maps to `NativeNpcStopMoving` -> `CAI_Navigator::StopMoving`; that slot is decoded only on an older build, not on 6882 or 6883 (**UNKNOWN** for 6883). Observed behaviour: after each MoveTo in run 183, a probe reads Valve's schedule at +0.05, +0.25 and +0.5 s (`Delegation.cs:115-130`). At +0.05 s it was `SCHED_FORCED_GO` in 970 of 1,745 probes (55.6 percent) and `SCHED_MOVE_WITHOUT_GOAL` in 758 (43.4 percent); the remaining 17 were other bot schedules. At +0.5 s: 912 FORCED_GO, 768 MOVE_WITHOUT_GOAL (**DEMONSTRATED**, run 183 `N5_REPLICA_NAV_SNAP` rows, this chapter's count). `SCHED_FORCED_GO` is a generic schedule of `GET_PATH_TO_LAST_POSITION`, `WAIT_FOR_MOVEMENT` (`ValveSchedules.cs:43`). So in a little over half of the moves the brain's schedule machinery visibly adopted a forced-go path at once; in the rest its own MOVE_WITHOUT_GOAL schedule was running 50 ms later, cause **UNKNOWN** (the forced-go may have been replaced, may have ended, or may not have started). Earlier runs point the same way: run 168 and run 170 showed FORCED_GO ending about 47 ms after each MoveTo and falling to MOVE_WITHOUT_GOAL (median dwell 47 ms in 170), and for run 172 n2 settled the fast ends as arrival, because the pawn was already within 50 u of the snapped goal in 484 of 487 cases (team mail 2026.11.30-07.43.05 and 08.21.19 from command-2, **DEMONSTRATED** as reported there; not recounted here). Because Valve never re-issues a MoveTo itself, the bot keeps walking toward our goal only while our adapter keeps re-sending it; between sends Valve's brain decides through its own schedule (**DRIFT**). That is the mechanism behind the high MoveTo rate: our code competes with a brain that is on.

What follows inside Valve (path build, steering, usercmd synthesis) is Valve's movement executor, execution code invoked here by our `MoveTo`; see [02_valve-native-bot.md](D27_02_valve-native-bot.md). Its effect reaches the game as an ordinary bot usercmd that our hook C reads and does not change.

**Operational result.** Run 182 (40a1370, same seam): replica-steered frames 50 percent, toward the replica goal in 44 percent of 1 s buckets against 33 percent for a decoy goal, median 583 u from the order goal, MoveTo 58.6 per actor-minute against a bar of 25 (rule-A helper section 2 and feature matrix item 3, **DEMONSTRATED** by n9 and n2). Run 183 (3f7f431, this build): 1,922 team-2 order rows (638 Move, 1,155 Yield, 129 Hold), 3,083 MoveTo and 482 Stop requests over about 620 s of game time on six bots (**DEMONSTRATED**, this chapter's count; not yet scored by n9 or n2).

### 3.2 Enemy and aim path

| # | Caller -> callee | `file:line` | Data passed | What happens |
|---|---|---|---|---|
| E1 | observer -> `ReplicaEnemyStep` | `NativeBrainObserver.cs:791`, `:79-97` | pawn, `CFrame` | Builds a lazy perception closure: enemy-team troopers, heroes and lane structures within the brain's pick range (`c.Native.PickRange`) that our LOS probe sees now are stamped as seen (`:86-93`). Valve's enemy memory is not read. |
| E2 | -> `ReplicaControl.StepEnemy` | `ReplicaControl.cs:130-143` | now, alive, eye, team, difficulty, obscured, closures | Notifies own death or respawn; skips when dead. |
| E3 | -> `ReplicaEnemyState.Step` | `src/Utility/ValveReplica/ReplicaEnemyState.cs:39-56` | | If the held enemy still resolves and retention keeps it (`ValveEnemyRetention.Keep`, `ValveTargeting.cs:163`), keep it. Else build perception and run `ValveEnemyPicker.Choose` (`ValveTargeting.cs:126`); arm the deadline now + 0.2 s + one draw from its own RNG. |
| E4 | stored | `ReplicaControl.cs:142` | handle or null | `EnemyNow`. Copied onto each order by `TryOrder` (`:79`), so the enemy is current every frame, not frozen at selection. |
| E5 | `ApplyNativeAim` -> `SetNativeEnemy` | `NativeAim.cs:116` (frame) and `:275` (usercmd) -> `:58-92` | | Our own rune, soul and utility focus are computed (`:60-65`), then replaced by the replica's enemy (`:67-72`); an invalid or dead entity becomes null. |
| E6 | null enemy | `NativeAim.cs:75-81` | | No call to Valve; Valve's brain picks its own enemy ("no-choice -> native free"). |
| E7 | -> `ValveAimResearchAdapter.TickTarget` | `NativeAim.cs:83` -> `ValveAimResearchAdapter.cs:19-60` | pawn, chosen entity | Reads `brain.Enemy`; if it differs, calls `brain.SetEnemy(chosen)` (`:41`), then reads it back and `m_flTimeEnemyChanged`. |
| E8 | Valve | native | | Valve's aim (`AimUpdate` 0x8705d0, execution), combat decision (a brain-layer decision in the motor) and gun code act on whatever enemy the brain now holds. Per n8's static decode, an externally set enemy survives until `ShouldChooseNewEnemy` fires, at most the 0.2 s re-pick deadline; `ChooseEnemy` may then pick again nearest-first and overwrite it, and it is the only non-null enemy writer in the DLL (`_scratch/valve-replica/spec/2026.11.30-05.58_spec_valve-menemy-writers-outside-chooseenemy.md`, **SUPPORTED**, static). Whether `SetEnemy` resets that deadline is **UNKNOWN**. Our adapter re-issues `SetEnemy` on every disagreement, so the two can trade the enemy back and forth (**ASSUMED** from the code; no live test of the override found). The deadworks `SetEnemy` binding has not been matched to Valve's brain `SetEnemy` 0x618a10 (**UNKNOWN**). |

Run 183, team-2 target receipts (sampled: unchanged receipts once per 64 ticks, changes and disagreements immediately, `NativeAim.cs:79-86`): 4,313 of 10,221 were "no-choice -> native free" and 1,284 issued a `SetEnemy` (**DEMONSTRATED**, this chapter's count; shares are of sampled rows, not of frames). The replica's enemy therefore governs Valve's aim only part of the time, and the brain's own pick governs the rest (**DRIFT**).

Aim parity is **not shown**: no C# aim code runs under control (section 2.5), and the earlier "lifelike" hybrid build used Valve's own aim (feature matrix item 6).

### 3.3 Buying and abilities, and what the two kill switches do

**Where the switches are read.** `REPLICA_DISABLE_BUY` and `REPLICA_DISABLE_ABILITIES` are read once at load (`FirstBot/ReplicaControl.cs:41-45`) and used at six sites, all of them our own features (**SUPPORTED**):

| Switch | Read at | Effect when `1` |
|---|---|---|
| BUY | `FirstBot/PurchasePortIntegration.cs:8` | Forces `InterceptEnabled` false. With the native purchase patch compiled in (`FirstBot/FirstBot.csproj:7`, `N5_NATIVE_PURCHASE_PATCH`) and `N5_BUY_INTERCEPT=1`, `PurchasePre` would block or substitute Valve's purchase events (`LeashingNativeController.Purchases.NativeHook.cs:7-21`). Disabling the intercept therefore lets Valve's original purchase through unmodified. |
| BUY | `PurchasePortIntegration.cs:9` | Forces `CommandEnabled` false: our own `buyitem` command path is off. |
| ABILITIES | `LeashingNativeController.AbilityPort.cs:9` | Our ability port off (`PlanAbility` returns at `:25`). |
| ABILITIES | `LeashingNativeController.AbilityLevelUp.cs:13` | Our level-up planner off. |
| ABILITIES | `LeashingNativeController.SustainedFire.cs:27` | Our utility ability intent off. |
| ABILITIES | `LeashingNativeController.HotStove.cs:11` | Our hot-stove DPS release off. |

Neither switch touches Valve's native shop or ability code. The source says so itself: "They do NOT stop Valve's native brain from casting an ability it schedules ... or from buying natively if the game does so; stopping that needs a native hook" (`ReplicaControl.cs:38-40`). Under control the replica also yields every USE_ABILITY schedule to Valve (`ValveControlPlan.cs:32-33`), triggered by Valve's own pending-ability field.

**What happened in run 183.** Both switches were on (config receipt `replicaDisable: {buy: true, abilities: true}`), and every underlying gate was already off by its own flag (`N5_BUY=0`, `N5_BUY_INTERCEPT=0`, `N5_ABILITY_PORT=0`, `N5_ABILITY_LEVELUP=0`, `N5_UTILITY_ABILITY_INTENT=0`, `N5_HOT_STOVE_DPS_RELEASE=0`, run 183 manifest `effectiveN5`). So in run 183 the switches changed nothing. On the six seated team-2 bots the log shows 53 item upgrades entering inventory (first at about 63 s of game time, with the wallet falling, for example 600 to 40 souls), 1,831 native `AbilityCastStarted` and 3,140 `AbilityExecuted` events (zipline ability included), and 175 USE_ABILITY Yields (**DEMONSTRATED**, run 183 `N5_NATIVE_ACTION_OBSERVED` and `N5_NATIVE_BRAIN_OBSERVE` ability-cast rows, this chapter's count). The inventory rows carry their own caveat ("not proof of purchase causality"); with all our buy paths off, Valve's native shop is the only buyer left in the plugin's configuration (**SUPPORTED** inference, not a direct observation of the native shop call).

Conclusion: the code-path guide's sentence "Buying and abilities are off with REPLICA_DISABLE_BUY and REPLICA_DISABLE_ABILITIES" is true only of our own buying and casting. Bots under REPLICA_CONTROL still buy and cast: Valve's brain decides, and invokes Valve's purchase and cast code (**DRIFT**).

## 4. The parallel architecture: Valve's think loop beside the replica's

![Valve's think loop beside the replica, with correspondence edges](../diagrams/d-valve-vs-replica-parallel.svg)

Valve's loop is static decode by n8 for 6882, with n8 stating that the 6883 RVAs match across the brain cluster (**SUPPORTED**, static; nothing in it was run). Main artifacts, relative to the repository root: `_scratch/valve-replica/REFERENCE.md` (n8's consolidated reference), `_scratch/valve-replica/spec/2026.11.28-19.10_spec_valve-frame-order-and-input-writers.md` (frame order), `_scratch/valve-replica/spec/2026.11.30-07.00_spec_valve-native-tick-movement-and-gate.md`, `_scratch/valve-replica/spec/2026.11.30-07.25_spec_valve-moveto-native-forced-go-schedule.md`, `_scratch/valve-replica/spec/2026.11.30-09.39_spec_valve-push-lane-walk-and-forced-go-request.md`, and `2026.11.25-23.37_effort_native-bot-reuse/2026.11.28-02.50_research_valve-bot-targeting-aim-fire-6882.md` and `2026.11.28-04.16_research_valve-movement-zipline-aim-fire-6882.md`. The frame order (pawn tick, then brain think, then Director) is static for the Director's position and inferred from a 44 of 44 row match for the other two (**ASSUMED** in part).

The replica's loop is per frame, per seated bot, in our plugin. It is not interleaved with Valve's phases; it reads Valve's state after Valve's think (`NativeBrainObserver.cs:684-690` frame-order probe).

| Step | Valve native (address, what it does) | Replica under control (`file:line`) | Correspondence | In control |
|---|---|---|---|---|
| 1 | P3 bot tick 0x856d10; brain-disabled gate 0x841270, false in normal play. | Flag and seating guard `ReplicaControl.cs:14-20,229-254`; the gate exists only as ladder rule 02 (`ValveBrainDisabledGate.cs:29`). | APPROXIMATED | ours (guard) |
| 2 | `UpdateInputCommands` 0x848440, part a: `CombatDecision` 0x854260 calls the ability chooser 0x853a40 (writes pending ability +0x1890 and REEVALUATE +0x1898), then the first true of ability use, parry, melee, reload 0x855cd0, roll, `GunAttack` 0x8558b0 (0.75 s reaction, dot at least 0.9, 0.5 s fire after LOS loss). | None in the plugin (`ValveGun.cs`, `ValveAbilityChooser` offline). | NOT REPLICATED | Valve |
| 3 | Part b: aim 0x8705d0, no lead, per-shot error 0x82d050. | None in the plugin (`ValveAim.cs` offline). | NOT REPLICATED | Valve |
| 4 | Part c: movement 0x854810, only during nine movement tasks; direction from the navigator path point (brain +0xef8); writes axes +0x1724/+0x1728 and buttons. Part d: command builder 0x8092c0, stuck check 0x80e700, recovery 0x86f910. | `GoalDelegationAdapter.Update` decides when to send which leg goal; `brain.MoveTo` / `brain.Stop` (`Delegation.cs:36-58`). | SUBSTITUTED cadence; Valve steers | Valve executes our goal |
| 5 | P2 brain think 0x60fa60: `UpdateEnemies` 0xd62160 clears a dead enemy; `ChooseEnemy` 0x5e7ba0 re-picks only when `ShouldChooseNewEnemy` 0xd66090 holds (no enemy, invalid, dirty, or the 0.2 s deadline at +0x1564 passed); nearest-first in effect because every priority is 0 on 6882. | `ReplicaEnemyState.Step` (`ReplicaEnemyState.cs:39-56`) on our own census and LOS probe (`NativeBrainObserver.cs:79-97`). | logic REPLICATED, inputs SUBSTITUTED | ours, handed over by `SetEnemy` |
| 6 | Condition updater 0x8256c0 every think: REEVALUATE (from +0x1898 unless dashing), ZIPLINE_USABLE, SILENCED, HOLDING_IDOL. | `ReplicaControl.Conditions` -> `ValveConditions.Gather` (`ReplicaControl.cs:167-168`, `ValveScheduler.cs:40-49`), Reevaluate forced false. | SUBSTITUTED | ours |
| 7 | Schedule maintainer: re-select only on completion, failure or interrupt; no timer. | `ReplicaControl.Due` -> `ValveScheduler.WouldEnd`, host statuses (`ReplicaControl.cs:155-189`). | APPROXIMATED (declared statuses) | ours |
| 8 | `SelectSchedule` 0x864390 (brain vtable +0xc48), first match, 18 rules plus fallback; rule 6 pre-pass 0x865b30; rule 18 `LaneGoal` 0x81da20 writes the goal to +0x1714. | `ValveHostedThink.Think` then `ValveScheduler.Tick` -> `ValveScheduleLadder.Select` (`NativeBrainObserver.cs:865-866`, `ReplicaControl.cs:200`). | REPLICATED order; facts mixed (section 2.2) | ours |
| 9 | Install the schedule and run its tasks. PUSH_LANE: `GET_PATH_TO_LOCATION` (setter 0x809110 installs the navigator request) then `WAIT_FOR_MOVEMENT` (7 s timeout). | `ValveControlPlan.Plan` -> Move, Hold or Yield (`ReplicaControl.cs:202`). The replica runs no task. | NOT REPLICATED | Valve (Move: through FORCED_GO) |
| 10 | Shop think 0x858a40: uniform random item, `buyitem` through pawn vtable slot 391. Its caller on 6882 is UNKNOWN. | None in the plugin (`ValveShop` offline). | NOT REPLICATED | Valve |
| 11 | P1 `Director::Think` 0x86cba0 in post-entity think, time-sliced, gated on IsBotMatch 0xa37890: lane fronts, lane changes (40 s minimum), objectives. | `ValveReplayHost.Host` inside step 8, per bot per think (`ValveReplayHost.cs:104-150`). | APPROXIMATED (not time-sliced; FAIR substitutes) | ours (goal only) |
| 12 | Difficulty record at bot +0x4b98 (0x73c1c0); nine RandomFloat/RandomInt sites on the global stream. | `ValveDifficulty` data; `System.Random` per bot and per stream. | difficulty REPLICATED, RNG SUBSTITUTED | ours |
| hand-off | `ForceNpcGo` 0x1805f3c10 (6883): stores goal +0xd58, tolerance +0xda0, run +0xdd4, then sets `SCHED_FORCED_GO` = `GET_PATH_TO_LASTPOSITION`, `WAIT_FOR_MOVEMENT`. FORCED_GO has no interrupt conditions; it ends on arrival (default 48 u, or the tolerance), on a path failure, or when anything calls SetSchedule. Then the ladder re-selects, and a PUSH_LANE path task replaces the navigator request. | `brain.MoveTo` (`ValveAimResearchAdapter.cs:73`). | the seam | the only movement entry |

The two loops are not a step-for-step copy in control mode. They are two brains on one pawn: the replica (our code) and Valve's brain, which is on. Valve's loop runs in full every frame for every team-2 bot. The replica's loop runs beside it, chooses a schedule, and reaches Valve only at three points: `MoveTo` or `Stop` (step 4 and the hand-off row), `SetEnemy` (step 5), and the read of Valve's own +0x1890 that makes the replica yield to Valve's ability schedule (step 2 into step 8). Everything Valve's loop does in steps 2, 3, 4, 9 and 10 is what the bot actually does. Of these, steps 3 (aim), 4 (movement keys, command builder, stuck recovery) and the task run of step 9 are execution code, which the design goal is willing to reuse. Steps 2 (combat action and ability choice) and 10 (shop choice) are decisions, and steps 5 to 8 of Valve's own loop keep deciding in parallel with the replica; those are the brain-on violations, **DRIFT** in post-directive control runs.

## 5. State machine of the replica scheduler

![State diagram of the replica scheduler and the order it yields](../diagrams/d-replica-scheduler-state.svg)

Key properties, all **SUPPORTED** by `ValveScheduler.cs`:

1. There is no time-based re-selection. A schedule ends only on completion of its last task, a failed task, or an interrupt in its mask (`:2-11`, `:118-129`). This mirrors n8's 13:29 decode of Valve's cadence.
2. A failure goes to `SCHED_FAIL`, which re-selects on the next tick (`:119`, `:131`).
3. The BOT_IDLE `TASK_WAIT` completes 2.0 s after it started (`:92`, `:117`).
4. Under control the scheduler is ticked only when the per-frame peek says it would end (`ReplicaControl.cs:155-164`, `NativeBrainObserver.cs:789,866`). Without `N5_REPLICA_ARRIVAL_COMPLETES` and `N5_REPLICA_YIELD_ENDS`, a multi-task schedule (PUSH_LANE, USE_ABILITY) stays on task 0 indefinitely. Run 176, without YIELD_ENDS, had 19 of 178 applied Yields as the last order of their life; run 177 with it had 6 of 952 (rule-A helper section 2, **DEMONSTRATED**). Both flags were on in run 183.
5. The control layer's Hold and Yield completions (2 s, RandomFloat(1,2) s, or Valve's schedule name changing) are host declarations, not decoded Valve timings (`ReplicaControl.cs:48-57`).

## 6. Where the team's helper documents disagree with the snapshot

| Claim | Source of the claim | What 3f7f431 shows |
|---|---|---|
| Movement goes through "our homebrew pathing"; row 4.2 "our homebrew nav / pathing stands in ... no Valve code runs on team 2" | Feature matrix `2026.11.30-11.09`, section 2 item 3 and row 4.2 | Path finding and steering are Valve's: the executor calls `brain.MoveTo` (`ValveAimResearchAdapter.cs:73`), and the adapter comment says Valve's movement executor owns path finding, keys, view, traversal and recovery (`GoalDelegationAdapter.cs:33-34`). Ours is only the goal, the 1,000 u leg split and the re-send cadence. Valve's whole brain runs on team 2 with AI on (`ReplicaSeating.cs:3`). The claim misdescribes the execution route, but under the design goal Valve's navigator executing our goal is acceptable. The defect is the last sentence: the brain is on and decides (**DRIFT**). |
| Row 4.1 lists `ValveMovement.cs` among the movement files | Feature matrix row 4.1 | `ValveMovement.cs` (`ReplicaSteering`, `ReplicaTraversal`, `ReplicaStuck`) has no caller outside `src/Utility/ValveReplica` and the tests. |
| "The shop and ability rules are written" (as part of what works) | Feature matrix item 4 | Written and unit-tested, but `ValveShop` and `ValveAbilityChooser` have no host caller; in control Valve's brain decides to buy and cast (**DRIFT**). Same for `ValveAim`, `ValveGun`, `ValveEngage`, `ValveZiplineTasks`. |
| "Buying and abilities are off with REPLICA_DISABLE_BUY and REPLICA_DISABLE_ABILITIES" | Code-path guide v2, "What is switched off" | Only our own paths. Run 183 shows native buying and casting on seated bots with both switches on (section 3.3). The guide's next sentence does say Valve still casts and buys. |
| `ValveBrainInputsStillRead` lists the Valve-brain reads that reach control | `ReplicaControl.cs:119` | It omits Valve's working lane (m_pBot +0x4990), which feeds the lane goal when `N5_REPLICA_WORKING_LANE=1` (`ValveLaneInput.cs:11-13`), ON in run 183. |
| "The native behind MoveTo is not decoded" | Code-path guide v2, "Not yet proven" | Decoded at 07:25 by n8 as `ForceNpcGo` 0x1805f3c10 -> `SCHED_FORCED_GO` (static; section 3.1). |
| Move arrival uses "Valve's own 100 u" | `ReplicaControl.cs:50` comment | 100 u is PUSH_LANE's `GET_PATH_TO_LOCATION` tolerance. The executed native schedule under a Move is FORCED_GO, which arrives at its own tolerance (default 48 u; we pass 40 u), and our adapter declares arrival at 50 u (`GoalDelegationAdapter.cs:22`). Three radii are in play for one Move. |
| Native buying in control runs | The guide asserts it; the Valve-side research for this chapter found no observation in earlier reports or mail | Run 183 shows 53 item upgrades entering team-2 inventories with all our buy paths off (section 3.3). |
| Line numbers | Code-path guide v2 (53595ef) | Moved at 3f7f431: `SeatingRefusal` :194 -> :229; `CheckSeating` :197 -> :234; `Due` :132 -> :155; `Tally` :63 -> :86; `Select` :164 -> :192; `Command` :231 -> :270; `NoOrderCommand` :229 -> :266; `NoteRefused` :185 -> :221; `ReplicaDisable` :19-23 -> :41-45; `ValveScheduler` class :73 -> :77, `Tick` :93 -> :111, `WouldEnd` :123 -> :144; `ValveHostedThink.Think` :26 -> :28; `ValveControlPlan.Plan` :16 -> :19; observer `Select` call :865 -> :866 (`:865` is now the hosted think). The `NativeAim.cs`, `Delegation.cs`, `ValveAimResearchAdapter.cs` and `FirstBot.cs:344` references still match. |

## 7. Open gaps

1. `MoveTo` is decoded statically (`ForceNpcGo` 0x1805f3c10 -> `SCHED_FORCED_GO`); `Stop` is not decoded on 6883, and the Deadworks `SetEnemy` binding is not matched to Valve's 0x618a10. **UNKNOWN**.
2. Why about 43 percent of MoveTo requests in run 183 found Valve in `SCHED_MOVE_WITHOUT_GOAL` 50 ms later: **UNKNOWN**.
3. How long Valve keeps an enemy set from outside: at most the 0.2 s re-pick deadline by static decode; whether `SetEnemy` resets the deadline, and the real override share, are **UNKNOWN**. The `DisagreesBefore` receipts can measure it.
4. The order of the two frame hooks within one server frame: **UNKNOWN**.
5. Rule (A) parity for every mechanic: **not shown** (0 valid rows). Run 183 is not scored by n9 or n2; the run-183 counts here are this chapter's own.
6. Aim, fire, shop, ability, zipline-task and movement-executor replicas exist only offline. Wiring any of them into control would require a host caller and, for aim and fire, a seating mode with the brain off, which the current guard refuses.

## Questions for the brain-off chapter

1. Can Valve's navigator execute a replica Move goal with the brain off, so that Hold, Yield and the brain's re-selection between sends no longer apply? **UNKNOWN**; the Deadworks doc for `ApplyMovement` names an AI-off route ([chapter 3](D28_03_interfaces-and-interop.md)), untested under control.
2. With the brain off, what executes the schedules the replica does not host (USE_ABILITY, DEFEND_BASE, the zipline schedules, idols)? Today each is a Yield to the brain. **UNKNOWN**.
3. Can the offline `ValveAim`, `ValveGun`, `ValveAbilityChooser` and `ValveShop` decisions be carried out by Valve's aim, gun, cast and `buyitem` routines invoked by our code, rather than by our own executors? **UNKNOWN**.
4. `brain.Stop()` maps to `CAI_Navigator::StopMoving`, decoded only on an older build. Is it pure execution (navigator) or does it also trigger re-selection? **UNKNOWN** for 6883.
5. Does `SetEnemy` matter with the brain off, that is, does Valve's aim or gun code read the brain's enemy slot when the brain does not think? **UNKNOWN**.
