**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-12.58
**Updated:** 2026.11.30-14.12
**Purpose:** Define every project-specific term used in the bot code and its documentation, and say where each lives in the code.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: docs agent C for n1
RM.prov.supersedes: docs/reference/01_glossary.md (2026.11.30 first edition)
RM.prov.grounding: frozen source .super/source-3f7f431 (FirstBot, src, config/personas), run 183 logs and plan, team docs 2026.11.30-11.08 runs report, 2026.11.30-11.09 feature matrix, 2026.11.30-07.23 code-path guide v2, source docs/2026.11.26-04.44
```

# Glossary

Code locations are relative to the source root at commit 3f7f431. A definition marked "(team usage)" records how team documents use a word that has no single definition in code; it is **ASSUMED** to mean what is written. Everything else is **SUPPORTED** by the cited source. Evidence labels (DEMONSTRATED, SUPPORTED, ASSUMED, UNKNOWN) are defined in the [README](../D16_00_README.md). The split between Valve's brain and Valve's execution code is defined in [chapter 1, section 1.0](../chapters/D26_01_system-architecture.md#10-valves-code-and-valves-brain); the lead chapters [brain-off movement](../chapters/D24_00a_brain-off-movement.md) and [brain-off aim, fire, abilities and purchases](../chapters/D25_00b_brain-off-aim-fire-abilities-purchases.md) apply it.

## Systems and people

| Term | Definition | Where |
|---|---|---|
| Deadlock | Valve's multiplayer hero shooter. The bots run on an isolated dedicated server. | |
| Deadworks | Third-party framework that hosts .NET inside the Deadlock dedicated server and exposes engine, entity and bot-brain functions to C# as `DeadworksManaged.Api` and `DeadworksManaged.Game`. Our plugins derive from its `DeadworksPluginBase`. | `FirstBot/FirstBot.csproj`; `FirstBot/N5PluginBase.cs:4` |
| Valve's native bot | The C++ bot AI shipped in the server. Each bot pawn has a brain object (`CCitadelPlayerBotNPCBrain`, a CAI NPC) with schedules, tasks, a navigator and an enemy. Our code reaches it through Deadworks bindings and raw field reads. It has two parts, defined in the next two rows. See [chapter 2](../chapters/D27_02_valve-native-bot.md). | `ValveAimResearchAdapter.cs`, `NativeFieldReader.cs` |
| Valve's brain | The decision layer of Valve's native bot: condition gathering, schedule selection, task sequencing, enemy choice, and its own decisions to move, shoot, cast and buy. The design goal is that it is off and our reactive utility engine decides. | [chapter 1, section 1.0](../chapters/D26_01_system-architecture.md#10-valves-code-and-valves-brain) |
| Valve's execution code | The routines of Valve's native bot that carry out a decision: navigator and path following, steering and locomotion, jump, mantle and zipline traversal, view and aim, firing, ability casting, item purchase. Welcome for reuse when our code, not the brain, invokes it and the call does not re-engage the brain. | [chapter 1, section 1.0](../chapters/D26_01_system-architecture.md#10-valves-code-and-valves-brain) |
| Brain on, brain off | Whether Valve's brain is deciding. In the configurations documented here this follows the match-wide native AI flag (`Bots.SetAiEnabled`). | `LeashAiGuard.cs` |
| Replica directive | USER's 2026.11.28 ruling (about 12:52; acceptance bar about 16:51) to build a faithful replica of Valve's brain in our code. | `2026.11.28-12.52_user-thinking_valve-brain-replica.md` (project root) |
| Benchmark use | Running Valve's brain after the replica directive only as a reference: a pure-Valve game, or the shadow or observe comparison of the replica against Valve. Permitted. | [chapter 1, section 1.0](../chapters/D26_01_system-architecture.md#10-valves-code-and-valves-brain) |
| DRIFT | USER's 2026.11.30 label for Valve's brain running and deciding for bots our code controls after the replica directive. Runs before the directive (1 to 133) are labelled by era, not judged. | [chapter 1, section 1.0](../chapters/D26_01_system-architecture.md#10-valves-code-and-valves-brain) |
| CAI | Source engine's NPC AI framework (schedules made of tasks, conditions that interrupt them). Valve's bot brain is built on it, and the replica copies its loop. | `src/Utility/ValveReplica/ValveScheduler.cs:2-14` |
| FirstBot | Our plugin assembly and also its main plugin class. The name is historical ("headless adaptation of the source-checked FirstBot exercise", `FirstBot.cs:8`). | `FirstBot/` |
| N5 | Prefix of almost every environment variable and log marker (`N5_*`). Its origin is not documented in the code. A few variables use `N4_`, `N7_` or `REPLICA_` prefixes instead. | everywhere |
| n1 to n9 | Call signs of the team's numbered AI agents (n1 command, n2 adversarial reviewer, n5 primary implementer, n6 secondary implementer, n8 decompile researcher, n9 scorer and so on). Source comments cite their rulings by time, for example "n2 08:32:39". (team usage) | comments |
| USER | The human lead. Comments cite USER rulings by time. | comments |
| Run, run N | One launched match on the isolated server, numbered linearly. Run 183 used commit 3f7f431. Log files are `bot/logs/runN-*`. See the [run register](D39_05_run-register.md). | |
| 6882, 6883, 6890 | Deadlock server build numbers. Native field offsets are guarded to 6882 and 6883. | `src/Utility/ValveReplica/ValveNativeFields.cs` (`ValveVersionGuard`); run 183 `N5_VERSION_PROBE` |
| Jank | Visibly unnatural bot behaviour (stalls, loops, oscillation). Run reports lead with it. (team usage) | |
| Movement executor | Whatever turns a goal point into locomotion: ours or Valve's, and the text says which. The team says "movement executor", never "walker", because Walker is a Deadlock structure. | `LeashMovementExecutor`, `Decision/Fixtures/LeashingFixture.cs:4` |

## Game terms used in the code

| Term | Definition | Where |
|---|---|---|
| Team 2 / team 3 | The two Deadlock teams: team 2 is Hidden King (Amber), team 3 is Archmother (Sapphire). | `Decision/Fixtures/LeashingFixture.cs:10` |
| Lane 1, 4, 6 | The three lanes, numbered by Deadlock's `LaneColor` values. | `FirstBot.cs:168`, `LaneGeometryCatalog.cs` |
| Trooper | A lane creep (`CNPC_Trooper`). Waves of troopers walk each lane. | `NativeCandidateInventory.cs` |
| Wave, wave front, front | A group of troopers; the front is the furthest progress of our grounded troopers along our lane. | `LeashingNativeController.cs:236-240` |
| Guardian | The first lane tower (tier 1). A game structure, not code. | `StructureRole=="guardian"`, `LeashingNativeController.cs:241` |
| Walker | The second lane structure (tier 2). A game structure; never a name for movement code. | `LeashingNativeController.WalkerDamageEvidence.cs` |
| Barrack, T3, base guardian | Tier-3 base structures. | `LeashingNativeController.PhaseGate.cs:18` |
| Shrine | Base structures that protect the Patron; they stand on a plinth. | `src/Utility/PlinthRoute.cs` |
| Plinth | The raised platform under a Shrine, about 250 to 385 units above the pit floor. Several fixes concern climbing onto it. | `src/Utility/PlinthClimbPolicy.cs:10`, `PlinthStaging.cs:11` |
| Patron | The base core; destroying it ends the match. Its aoe_wave is the "curse wave". | `src/Utility/BaseAssaultPolicy.cs`, `LeashingNativeController.CurseWave.cs:7-24` |
| Mid boss | The neutral boss in the map centre. | `LeashingNativeController.MidBoss.cs` |
| Soul, soul orb | Deadlock's currency; troopers drop orbs that must be collected. | `LeashingNativeController.Souls.cs`, `SoulObserver.cs` |
| Rune | A power-up pickup (`citadel_pickup_modifier`). | `RuneObserver.cs`, `src/Utility/RunePolicy.cs` |
| Urn, idol | The Urn objective: an idol carried to a delivery point. | `src/Utility/UrnPolicy.cs`, `src/Utility/ValveReplica/ValveIdolAssignment.cs` |
| Camp | A neutral creep camp in the jungle. | `src/Utility/CampPolicy.cs` |
| Zipline | Rails along lanes that heroes ride. | `LeashingNativeController.ZiplineTravel.cs`, `ValveZiplineFinder.cs` |
| Infernus | The hero used for every seat (`Heroes.Inferno`). | `FirstBot.LeashingFixture.cs:75` |
| Usercmd | One player input command (movement axes, view angles, button bits) as a protobuf `CCitadelUserCmdPB`. Bots get usercmds too; `OnProcessUsercmds` lets a plugin read or change them. | `FirstBot.cs:238` |
| ConVar | A server console variable. Valve's bot brain reads many, for example `citadel_bot_brain_stop_shooting_los_time`. | `LeashAiGuard.cs` |
| Navmesh, hull, snap | The navigation mesh; hull 0 is the player hull; snapping projects a point to the nearest navmesh point (`Nav.GetNearestPoint`). | `GlobalNav.cs`, `NavProjection.cs` |

## Fixtures, seats and modes

| Term | Definition | Where |
|---|---|---|
| Fixture | The fixed set of bots a run creates and how they are placed. There are a movement probe, a lane fixture, the leash fixture and the observe fixture. | `FirstBot.cs`, `FirstBot.LeashingFixture.cs`, `FirstBot.ObserveFixture.cs` |
| Seat | One slot in a fixture: team, lane and ordinal (`LeashingSeat`). Its `Mode` string such as `leash-2-4-1` labels the bot. | `Decision/Fixtures/LeashingFixture.cs:6-21` |
| M1, six versus six | `N5_M1_SIX_V_SIX=1`: two seats per lane per team, 12 bots. Without it there is one per lane per team. | `Decision/Fixtures/LeashingFixture.cs:31-33` |
| Owned bot, ownership | A bot our code created and registered in `BotOwnership`. Only owned bots are planned and commanded. Reference and observe seats are deliberately not owned. | `BotOwnership.cs` |
| Seated, seating | Under CONTROL, a team-2 actor registered on the Delegation executor. The run is valid only when all expected team-2 actors are seated; `N5_REPLICA_CONTROL_SEATED` or `N5_REPLICA_CONTROL_SKIPPED` records it. | `ReplicaControl.cs:229-254`, `src/Utility/ValveReplica/ReplicaSeating.cs` |
| Reference seats | Under CONTROL, the team-3 bots: added natively, given a lane, never owned or commanded. The observer still reads them. | `FirstBot.LeashingFixture.cs:42-44,77-84`; `ObserveFixture.ReferenceSeats` |
| Observe fixture | `N5_OBSERVE_FIXTURE=1`: adds 12 unowned seats and lets Valve's brain decide and drive; used for the Valve-only baseline (benchmark use). | `FirstBot.ObserveFixture.cs:6-24` |
| Leash, leashing, leash slice | Our persona-driven policy, scoped to staying on the lane behind the wave, pressuring structures and retreating to heal. "Slice" is the enabled scope (`N5_LEASHING_SLICE`). The controller class takes its name from it. | `LeashingNativeController.cs:26`; `Decision/Activities/LeashingActivities.cs:143-147` |
| Persona | Embedded JSON profile that sets the leash policy's weights (standoff, targets, health, danger, hot stove, motor). Two exist: `leash-aggressive` and `leash-cautious`; each team is assigned one by `N5_LEASH_TEAM2_PERSONA` and `N5_LEASH_TEAM3_PERSONA`. | `config/personas/leash-*.json`; `Decision/Fixtures/LeashingFixture.cs:35-41` |
| Executor | Per-team choice of how goals become movement: `ours` (our path follower), `valve` (goal handed to Valve's navigator through `MoveTo`), `delegation` (goal handed to `MoveTo` through `GoalDelegationAdapter`). | `LeashMovementExecutor`; `LeashingNativeController.cs:138` |
| Delegation | The executor that drives Valve's movement executor with our goals: our code decides the goal and request cadence; Valve's execution code performs path finding, steering, keys, view and recovery, invoked by our `MoveTo` through the brain's schedule machinery. Not a reimplementation of Valve's motor. It requires native AI on, so the brain is also on and decides; after the replica directive that is **DRIFT** for controlled bots. | `Decision/Motor/GoalDelegationAdapter.cs:33-35`; `LeashingNativeController.Delegation.cs` |
| Native aim, F17 exception | `N5_LEASH_NATIVE_AIM=1`: Valve's AI stays on; the brain decides aim and fire and Valve's aim and fire code executes them; our code supplies goals and optionally an enemy. Logged as a "USER-approved native-perception research/F17 exception" because native aim uses Valve's own perception rather than our fair-play perception. | `LeashAiGuard.cs:8,44`; `LeashingNativeController.cs:154` |
| AI-off | Mode where native AI is disabled (`Bots.SetAiEnabled(false)`) and our code writes the usercmd. Our code decides; locomotion uses Valve's navigator, invoked by our code through `ApplyMovement` with the brain off. | `FirstBot.cs:247-269`; `LeashingNativeController.cs:577-593` |
| Option B | The team's name for building our own execution on the AI-off path (own aim `N5_B_AIM`, reload, unstick, zipline, plinth climb). (team usage) | `LeashingNativeController.BAim.cs:1`, `OwnReload.cs`, `OwnUnstick.cs`, `OwnZipline.cs` |
| Comparator | A team running a different executor or persona in the same match for comparison. | `LeashingNativeController.cs:633` ("selected per team in the comparison") |
| CONTROL, replica control | `N5_REPLICA_CONTROL=1`: the replica of Valve's brain chooses schedule, goal and enemy for seated team-2 bots. Needs `N5_VALVE_REPLICA=1` and `N7_VALVE_PICK_LOS=1`, refuses EXACT_INPUTS and captured stand. Seating requires native AI on, so Valve's brain decides whatever the replica does not: **DRIFT** for team 2. | `ReplicaControl.cs:12-37` |
| Guard (AI guard) | Our 5-second check of native AI and brain ConVars; a mismatch stops the run. | `LeashAiGuard.cs:13-48` |
| Bypass guard | Launch refusal under CONTROL if any of four persona features that could move a seated bot is enabled. | `src/Utility/ValveReplica/ReplicaBypassEnv.cs` |
| Autostart | `N5_PROBE_AUTOSTART=1`, or CONTROL with the leash slice: `FirstBot` adds the fixture itself, retrying every 5 s up to 12 attempts. | `FirstBot.cs:405-411` |

## Perception

| Term | Definition | Where |
|---|---|---|
| Admission, admitted | A native fact becomes usable by policy only after it passes our perception boundary for one observer: range, FOV, line of sight, freshness. Each admitted field is flagged in `PolicyField`. | `PolicyPerception.cs:8,90`; `TeamKnowledge.cs:109-146`; `Model/PolicyFields.cs` |
| Policy frame | The admitted snapshot for one bot: self plus admitted entities. | `PolicyFrame`, `Model/Perception.cs:119` |
| Observer range | 2,500 units, the developer limit of our perception. | `TeamKnowledge.cs:62` |
| Belief, lease | `Belief` copies a policy frame into `Estimate` values; a `Lease` is valid only until the next rebuild, so stale references cannot be used. | `Decision/Belief.cs` |
| Estimate | A value with status (known, estimated, unknown), source, age and spread. Unknown values stay unknown instead of becoming defaults. | `Decision/Estimate.cs` |
| Firing proof, firing lease | A fresh per-frame line-of-fire check for the current focus; Attack is allowed only when it passes. | `PolicyPerception.CaptureFiring`, `FiringLease` (`Decision/Motor/CoupledMotor.cs:71`) |
| Producer | Code that reads native state to produce candidate facts before admission (for example `NativeTargetFacts`). | `NativeTargetFacts.cs`, `NativePlanningSight.cs` |
| Map-public, public event | Facts any player knows (static map, structure deaths announced to all) that may bypass line of sight. | `PolicyPerception.cs:8-9`; `PhaseController.cs` |
| Team sight | Allies' legitimate sightings shared with teammates, under specific flags. | `Model/TeamSightMemory.cs`, `NativeLeashObservation.cs` |

## Decision

| Term | Definition | Where |
|---|---|---|
| Actor | Our per-bot state inside `LeashingNativeController`. Also used in logs as the bot's pawn handle. | `LeashingNativeController.cs:31-119` |
| Life | Counter incremented at each respawn of an actor; most state is keyed by handle and life. | `LeashingNativeController.cs:178` |
| Epoch | Revision of an activity's parameter state; commands carry it so stale commands are rejected. | `Decision/Parameters/ParameterState.cs`; `ReplicaControl.cs:262-273` |
| Plan | The decision step for one actor, about every 0.2 s. | `LeashingNativeController.cs:204-425` |
| Activity | A committed behaviour run by `ActivityRunner` with `Enter`, `Tick`, `Exit`. The leash slice has three: LanePresence, PressureStructure, RetreatHeal. | `Decision/Activities/ActivityRunner.cs:14-21`; `LeashingActivities.cs:140-142` |
| Option | One scored candidate for selection (activity kind, target, goal). | `ScoredOption`, `Decision/Selection/UtilitySelector.cs` |
| Utility | Our scoring of options from weighted terms; also the name of the `Bot.Utility` library. | `UtilityScoring`, `UtilitySelector` |
| Utility winner | The option selected in a plan; logged as `N5_UTILITY_WINNER`. | `LeashingNativeController.UtilityWinner.cs` |
| Incumbent | The currently running option; several adjustments favour keeping it (hysteresis). | `UtilitySelector.Select` |
| Phase, phase gate | Match phases LANING, ROAMING, ENDING; the phase gate decides which extra options (camps, runes, roaming, ending content) may be offered. | `src/Contracts/PhaseGate.cs:2`; `LeashingNativeController.PhaseGate.cs` |
| Phase offer, phase plan | A detached scored plan offered by phase content, committed through the same runner. | `LeashingNativeController.PhaseGate.cs:102-111` |
| Hot stove | A damage-rate trigger: when damage taken in a short window exceeds a fraction (0.3) of max health, the current spot is marked hot and escape positions are preferred until it calms. | `Decision/Positioning/HotStove.cs`; `LeashingNativeController.HotStove.cs`; `docs/2026.11.26-04.29_spec_hot-stove-utility.md` |
| Stand, stand point | The point a bot should stand at for its activity. | `LeashCommand.Stand` |
| Hold | (1) In our activities: stay in place (`HoldOnly`). (2) Hold delivery: an experimental way to make a bot stop without the brain resuming, `N5_HOLD_DELIVERY`. (3) Replica order Hold: the replica's schedule needs no travel, so the move request is released. | `LeashExecutionPort.Tick`; `LeashingNativeController.HoldDelivery.cs`; `ValveControlPlan.cs` |
| Focus | The entity our bot is currently looking at or attacking. | `Actor.Focus` |
| Native free | No enemy is imposed on Valve's brain, so the brain decides the enemy itself. | `LeashingNativeController.NativeAim.cs:75-81` |
| One-value unit | A proposal to price farm, push and rotation in one unit (souls or soul-equivalents). Off by default. | `src/Utility/OneValueUnitPolicy.cs:8` |
| Anti-oscillation, switch cost | Score adjustments that discourage flipping between options. | `src/Utility/OscillationGuard.cs`, `SwitchCost.cs`, `PricedSwitchCost.cs` |
| Fix A ... Fix H, J-numbers, P-numbers, R-numbers | Team labels for numbered fixes and features cited in comments. (team usage) | comments |

## Execution and the native seam

| Term | Definition | Where |
|---|---|---|
| Command, `LeashCommand` | The per-frame output of an activity: stand, face point, target, move and fire requests, stamped with actor, tick and epoch. | `Decision/Activities/LeashingActivities.cs:6` |
| ScalarCommandIntent | The composed axes, view and button values for one bot, valid for two ticks, written into the real usercmd in the usercmd hook. | `Model/ScalarCommandIntent.cs`; `FirstBot.cs:362` |
| MoveTo, Stop, SetEnemy, SetSchedule, ApplyMovement | Deadworks bindings into Valve's brain: request travel to a point, cancel travel, impose an enemy, request a schedule, and fill a usercmd's locomotion from the navigator. `MoveTo` invokes Valve's navigator through the brain's schedule machinery (`SCHED_FORCED_GO`); `ApplyMovement` reads the navigator's execution output into our command. | `ValveAimResearchAdapter.cs:41,73`; `StopSeam.cs:16`; `Delegation.cs:60`; `LeashingNativeController.cs:591` |
| Request cadence, leg, reassert | `GoalDelegationAdapter` splits long goals into legs of at most 1,000 units, re-sends after stalls or drift, and limits re-assertions. | `Decision/Motor/GoalDelegationAdapter.cs:14-31` |
| Reason (delegation reason) | Why the adapter issued a request: `FirstGoal`, `GoalChanged`, `Resume`, `Arrived`, `StallRetry`, ... Run reports cite them by number; reason 17 is `ForcedGoEndedNativeReselect` (the forced-go schedule ended and Valve's brain re-selected on its own, so our goal is re-sent). | `DelegationReason`, `GoalDelegationAdapter.cs:6` |
| Forced go | `SCHED_FORCED_GO`, the native schedule a `MoveTo` request runs under, as observed in receipts: our goal entering the brain's schedule machinery. What `MoveTo` does internally is not decoded per the sources of this entry; [chapter 5, section 3.1](../chapters/D30_05_replica-side-by-side.md#31-movement-order-one-frame-in-replica_control) reports a later static decode (`ForceNpcGo`). | `LeashingNativeController.Delegation.cs:33` |
| Arrive release, arrival completes | CONTROL options: on arrival send no Stop (`N5_REPLICA_ARRIVE_RELEASE`), or let arrival complete the replica's Move (`N5_REPLICA_ARRIVAL_COMPLETES`). | `ReplicaControl.cs:22-26` |
| Snap null | A goal for which the navmesh snap returned nothing, so the unsnapped goal was sent. | `LeashingNativeController.Delegation.cs:107-129` |
| Stop seam | The single owner of native Stop calls, coordinating hold delivery and arrival inhibition. | `LeashingNativeController.StopSeam.cs` |
| Port (ability, purchase, rune melee, zipline travel) | A gated adapter that turns a policy intent into ordinary input or a native command at the ability-attempt or usercmd seam. | `LeashingNativeController.AbilityPort.cs`, `PurchasePortIntegration.cs`, `AbilityButtonAdapter.cs` |

## Replica and its evaluation

| Term | Definition | Where |
|---|---|---|
| Replica, Valve replica | Our C# re-implementation of Valve's bot brain from decompile research, in `Bot.Utility.ValveReplica`; pure code with no game references. | `src/Utility/ValveReplica/`; `FirstBot/ValveReplicaFlag.cs:2-5` |
| Shadow | The replica run alongside Valve's brain in log-only mode: it computes what it would choose from the same inputs and logs it beside Valve's actual choice. Nothing is commanded. Benchmark use of the brain, permitted after the replica directive. | `src/Utility/ValveReplica/ValveShadow.cs:3-15` |
| Observe, observer | `NativeBrainObserver` (`N5_NATIVE_BRAIN_OBSERVE`): reads Valve's brain every frame and writes `N5_NATIVE_BRAIN_OBSERVE` rows. Also hosts the shadow and, under CONTROL, the replica's selection. | `NativeBrainObserver.cs:7-15` |
| Schedule | A CAI behaviour made of an ordered task list, for example `SCHED_BOT_PUSH_LANE`, `SCHED_BOT_RETREAT_WALK`, `SCHED_MOVE_WITHOUT_GOAL`. | `src/Utility/ValveReplica/ValveSchedules.cs:12` |
| Task | One step of a schedule; reports Running, Complete or Failed. | `ValveScheduler.cs:16` |
| Re-selection, reselect | The instant a schedule ends (complete, failed, interrupted) and the ladder picks the next. Valve has no timer-driven reselection. The replica's picks are scored only at Valve's re-selections. | `ValveScheduler.cs:2-11`; `NativeBrainObserveSampler.Reselected` |
| Ladder, rule NN | The ordered selection rules of Valve's `SelectSchedule`, numbered 01 to 18 in the replica (01 TestOverride ... 18 PushLane; 06 is a director pre-pass), plus a fallback. | `src/Utility/ValveReplica/ValveScheduleLadder.cs` |
| Think | One evaluation of the replica (`ValveHostedThink.Think`) on one frame's inputs. | `ValveHostedThink.cs:26` |
| Director, front, lane goal | Valve's lane director logic: where each lane's front is and the PUSH_LANE goal point. Replicated in `ValveDirector*`, `ValvePushLane`. | `ValveDirector.cs`, `ValvePushLane.cs` |
| Front drop | Dropping the raised lane-front point to the floor with traces, as Valve does (`N5_VALVE_REPLICA_NATIVE_FRONT_DROP`, optional up trace). | `src/Utility/ValveReplica/ValveGroundDrop.cs`; `FirstBot/NativeFrontDrop.cs` |
| Order: Move, Hold, Yield | The replica's instruction under CONTROL: Move hands a goal to the Delegation executor; Hold asks for no travel; Yield hands the decision to Valve's brain because the replica does not host what the schedule needs. Hold and Yield both release our move request, so the brain decides (**DRIFT** in control runs). | `ValveControlPlan.cs:3-12`; `ReplicaControl.cs:266-273` |
| Applied, computed | An order is applied only on a Delegation-executor actor; orders computed for other actors (team 3) are logged with `applied:false`. | `ReplicaControl.cs:81-99,210` |
| Hosted, host input, substitute | Facts the replica needs that the host (FirstBot) supplies. A substitute is our stand-in for a Valve value we do not read (for example home = centroid of team spawns, base = own Patron). | `src/Utility/ValveReplica/ValveHomeSubstitute.cs:7`; `ValveInputMode.cs:4-7` |
| FAIR, EXACT_INPUTS | Two input modes for the shadow. FAIR (default) uses substitutes. EXACT (`N5_VALVE_REPLICA_EXACT_INPUTS=1`) feeds Valve's own captured values, so an unmodified replica can be compared for identical behaviour; CONTROL refuses it because those values were written by Valve's brain. | `src/Utility/ValveReplica/ValveInputMode.cs:3-7`; `FirstBot/ValveReplicaFlag.cs:8-9`; `ReplicaControl.cs:15-19` |
| Captured stand | Valve's own stand point read from brain offset `+0x1714`, usable as the replica's input under `N5_VALVE_REPLICA_CAPTURED_STAND`. Refused by CONTROL. | `ValveReplicaFlag.cs:10-11` |
| Read order, class A / B / C | Which frame each replica input is read from: class A from the current row t, classes B and C from the previous frame t-1, to match when Valve's brain reads them. | `src/Utility/ValveReplica/ValveInputClass.cs`; `ValveReplay.cs:78` |
| Rule C4 | Under CONTROL, nothing Valve's brain wrote (schedule, goal, enemy, re-evaluate flag) may feed an order; remaining brain reads are listed. | `ReplicaControl.cs:8-9,119` |
| Rule (A) | The team's identity test: the replica must choose the same schedule, task, goal point and enemy as Valve at every native re-selection, when fed Valve's own captured inputs. As of the 11:08 report it is not shown: every scored row is BNE. | `ValveReplicaFlag.cs:8` (comment); `src/Utility/ValveReplica/ValveRowContract.cs`; report 2026.11.30-11.08 |
| VALID, IDENTICAL, FAIL, BNE | Rule (A) scoring outcomes per decision row. BNE means "bar not evaluable": the row cannot be scored, for example because an input was a substitute. (team usage) | report 2026.11.30-11.08 |
| Row contract | The schema and provenance requirements each observer row must meet to be scored. | `ValveRowContract.cs:34` |
| Assumed20, Assumed20 zipline | The declared retreat health threshold of 20 used when lane flag F is not modelled; the flag `N5_REPLICA_ASSUMED20_ZIPLINE` keeps the zipline upgrade on that path, which removed a retreat-walk loop. | `ReplicaControl.cs:32-33`; `ValveShadow.cs` |
| Decoy goal | In scoring, another team-2 actor's goal at the same second, used as a chance baseline for "toward goal". (team usage) | report 2026.11.30-11.08 |
| Steered share | Share of team-2 frames in which our Move order is the active schedule. (team usage) | report 2026.11.30-11.08 |

## Evidence and logging

| Term | Definition | Where |
|---|---|---|
| Receipt | A JSON diagnostic row recording what our code requested or observed, with an explicit scope that says what it does not prove, for example `N5_DELEGATION_RECEIPT`, `N5_NATIVE_TARGET_RECEIPT`, `N5_CONFIG_RECEIPT`. | `EvidenceJournalWorker.EnqueueDiagnostic` call sites |
| Config receipt | `N5_CONFIG_RECEIPT`: build commit and every effective `N5_*` value, logged at load. | `ConfigReceipt.cs:9` |
| Diagnostics log, completions file | The two evidence files written by the journal worker: `<N5_EVIDENCE_COMPLETIONS_FILE>` and `<...>.diagnostics.log`. | `EvidenceJournalWorker.cs:62-63` |
| Decision trace, leash trace | Binary-schema rows (begin, candidate, end, terms, context, damage, parameter) per decision and frame, written to `N5_LEASH_TRACE_FILE`. | `Decision/Trace/DecisionTrace.cs`; `LeashingNativeController.cs:684-720`; `config/decision-trace-schema-v1.json` |
| Evidence window | The measured part of a run; after it ends, callbacks stop measuring and the journal drains before quit. | `PluginFrameCosts.EndWindow`; `FirstBot.cs:385` |
| Sampler, coalescing | Rules that emit unchanged receipts at a reduced rate while emitting changes immediately. | `Model/NativeTargetReceiptSampler.cs`, `src/Utility/NativeBrainObserveSampler.cs` |
| Probe | A one-off read-only investigation (movement probe, guardian nav probe, shop probe). | `FirstBot.cs:81`, `GuardianNavProbe.cs`, `NativeShopProbe.cs` |
| Offset, RVA | A byte offset into a native object, or a relative virtual address of a native function, found by decompiling Valve's binary. See the [native symbol map](D40_06_native-symbol-map.md). | `src/Utility/ValveReplica/ValveNativeFields.cs` |
| Supported, tested | Team labels: "tested" means counted in a game run, "supported" means read in code or unit-tested. These docs use DEMONSTRATED and SUPPORTED for the same split. | report 2026.11.30-11.09 |
