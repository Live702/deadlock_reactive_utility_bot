**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-12.39
**Updated:** 2026.11.30-14.12
**Purpose:** State what the bot system can and cannot do today, how each claim was tested, and where team summaries and raw evidence disagree.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: docs agent F for n1
RM.prov.supersedes: docs/chapters/07_status-and-evidence.md (2026.11.30 first edition)
RM.prov.grounding: frozen source 3f7f431 (.super/source-3f7f431); run manifests, server logs and diagnostics logs of runs 107-183 in bot/logs; identity.v10.py rerun on runs 154, 157, 161; score_control.py and jank5.py rerun on runs 182, 183; n2 fd183.py rerun on run 183; helpers 2026.11.30-11.08 (rule A standing), 11.09 (feature matrix), command/11.10 (report body v4), 2026.11.28-12.52 (rule A ruling), 2026.11.28-07.15 (demo one-pager), 2026.11.30-05.48 (build-parity ruling); decompile effort folders as summarised by a read-only sub-agent; git log of bot/
```

# 7. Status and evidence

This chapter is the ledger. It lists every capability with a status, the evidence behind it, and the evidence that is missing. It separates two questions that team reports often run together: does our replica of Valve's brain choose what Valve chooses (behavioural parity), and does our code actually drive a bot (operational control). Where the raw logs could be re-scored inside this documentation pass, they were, and the result is set beside the team's figure.

The chapter uses the vocabulary of [chapter 1, section 1.0](D26_01_system-architecture.md#10-valves-code-and-valves-brain). **Valve's brain** is the decision layer; **Valve's execution code** is the navigator, movement executor, aim, fire, cast and purchase routines. The design goal is that our engine decides, the brain is off, and Valve's execution code runs only when our code invokes it. Use of Valve's execution code is therefore not a defect; the brain deciding is. Under USER's 2026.11.30 ruling, after the 2026.11.28 replica directive (`2026.11.28-12.52_user-thinking_valve-brain-replica.md`) the brain was permitted only as a benchmark: pure-Valve reference games and the shadow or observe comparison. The brain running and deciding for bots our code controls after the directive is marked **DRIFT** below, with its evidence. Runs 1 to 133 are pre-directive and are labelled by era, not judged. How each execution piece can run with the brain off is the subject of [brain-off movement](D24_00a_brain-off-movement.md) and [brain-off aim, fire, abilities and purchases](D25_00b_brain-off-aim-fire-abilities-purchases.md).

## 7.0 How to read this chapter

### Evidence legend

| Tag | Meaning | What it does not mean |
|---|---|---|
| **DEMONSTRATED** | Observed in a game run. The run number and the log are cited. Where marked *recomputed*, the figure was re-derived in this pass from the raw log with the named script. | It does not mean "correct" or "Valve-equivalent". A demonstrated loop is still a loop. |
| **SUPPORTED** | Read in source (`path:line`), in a decompile artifact, or passed by an offline unit test. | It does not mean it works in the game. |
| **ASSUMED** | A declared value or interpretation with no decode or measurement behind it. | It is not a finding. |
| **UNKNOWN** | No file shows it either way. | It is not "probably fine". |

A claim keeps the weakest tag in its chain. A team helper that says TESTED is cited as DEMONSTRATED only when the run and the scoring script are named; it is marked *team-scored, not recomputed* when this pass did not re-derive it.

### Paths

`S/` is the frozen source tree at commit 3f7f431 (run 183's build), kept under this effort's `.super/source-3f7f431/`. `logs/` is the run-log folder `bot/logs/` of the live repository. `<scratch>/` is the team's shared agent scratch folder (`deadlock-scratch`, under the machine's persistent temp area), where the scoring scripts live. Root-level helper files are named by their timestamp, for example `2026.11.30-11.08_helper_...`.

### Terms used throughout

| Term | Meaning |
|---|---|
| Valve brain, native brain | Valve's own C++ bot AI inside `server.dll`: schedule ladder, scheduler, navigator, aim and fire. In this chapter "the brain" means its decision layer (schedule ladder, scheduler, enemy choice, its own choices to shoot, cast and buy); the navigator and the aim and fire routines are Valve's execution code. See [02_valve-native-bot.md](D27_02_valve-native-bot.md). |
| Replica | `S/src/Utility/ValveReplica/`, our C# re-implementation of the Valve brain's decision layer, written from the decompile description, not copied. See [04_our-implementation.md](D29_04_our-implementation.md). |
| Re-selection | The moment the Valve scheduler ends a schedule and picks the next one. Rule (A) is judged only at these instants. |
| Schedule, task | Valve's unit of behaviour (`SCHED_BOT_PUSH_LANE`, `SCHED_MOVE_WITHOUT_GOAL`, ...) and the step inside it. |
| Observe / shadow mode | The replica runs beside Valve's brain on the same bot and logs what it would choose; Valve's brain decides and drives (`N5_VALVE_REPLICA=1`, `N5_NATIVE_BRAIN_OBSERVE=1`). This is benchmark use of the brain, which the directive permits. |
| EXACT_INPUTS | Shadow mode in which every replica input is supposed to be Valve's own captured value (`N5_VALVE_REPLICA_EXACT_INPUTS=1`, `S/FirstBot/ValveReplicaFlag.cs:9`). |
| REPLICA_CONTROL | Control mode: the replica's order (Move, Hold, Yield) is applied to team 2 (`N5_REPLICA_CONTROL=1`, `S/FirstBot/ReplicaControl.cs:12-37`). |
| Movement executor | The layer that turns a goal into motion. Three exist (`S/FirstBot/Decision/Fixtures/LeashingFixture.cs:4`): **Ours** (our own stick input), **Valve** (Valve's brain unseated), **Delegation** (our goal handed to Valve's navigator through `MoveTo`, which enters the brain's schedule machinery). |
| Team 2 / team 3 | In control runs, team 2 is seated on the Delegation executor; team 3 is Valve's unmodified bots, the reference (benchmark use of the brain). |
| DRIFT | Valve's brain running and deciding for bots our code controls after the 2026.11.28 replica directive (USER ruling 2026.11.30). Benchmark use is not drift. |
| BNE | "Baseline not established": a rule (A) row that cannot be judged because an input, state or random draw is not Valve's own. Neither pass nor fail. |
| Reason 17 | `ForcedGoEndedNativeReselect`: our delegation re-asserts a `MoveTo` after Valve's brain ended the forced move and re-selected on its own (`S/FirstBot/Decision/Motor/GoalDelegationAdapter.cs:6`). |
| Jank | Visible bot misbehaviour: loops, stalls, stutter, holds. |

## 7.1 Standing at 12:39 on 2026.11.30, in one table

| Question | Answer | Tag | Evidence |
|---|---|---|---|
| Does the replica choose what Valve chooses (rule (A))? | **Not shown.** Zero rows have ever been judgeable. | DEMONSTRATED (recomputed) | Runs 154, 157, 161: VALID 0, IDENTICAL 0, FAIL 0 (section 7.4.2). |
| Ignoring that, how often does it disagree on the schedule? | On 18 to 26 percent of Valve's re-selections, on inputs that are not Valve's own. A diagnostic, not an accuracy. | DEMONSTRATED (recomputed, diagnostic) | Section 7.4.2, table "diagnostic". |
| Can our replica's orders move bots in a live match? | **Yes, partially.** Six of six team-2 bots are seated and receive replica orders; the replica's Move is the active schedule in 43 to 62 percent of team-2 frames. Valve's navigator executes the paths; Valve's brain stays on and decides aim and fire, and its own schedule whenever the replica yields or holds (**DRIFT**). | DEMONSTRATED (recomputed for 182, 183) | Section 7.5. |
| Has any of our code driven a bot with Valve's AI off? | **Yes, but not the replica.** The homebrew utility brain (Option B) decided movement, aim and fire with native AI off, and aimed and fired itself, and played five 6v6 matches to a native end on build 6882. Its locomotion was executed by Valve's navigator invoked by our code ([chapter 6, section D.3](D31_06_control-and-observability.md#d3-native-brain-disabled-ai-off-with-our-code-driving)). Pre-directive; brain off. | DEMONSTRATED (verified in logs) | Runs 109, 125, 127, 130, 133 (section 7.3.2). |
| Is the latest build (run 183) better than run 182? | **No.** It fails its own front-drop bar and introduces a 261 s hold. Not yet in any team helper. | DEMONSTRATED (recomputed) | Section 7.5.3. |

## 7.2 Implementation status per capability

Statuses follow the assignment's five classes. "Demonstrated" here means the capability itself ran in a game; it never implies Valve parity unless the row says so.

![Capability status map](../diagrams/f-capability-status.svg)

### 7.2.1 IMPLEMENTED-AND-DEMONSTRATED

| # | Capability | Code | Evidence | Tag |
|---|---|---|---|---|
| D1 | Isolated-server launch harness with pre-launch guards (exact-path inbound firewall Block, DNS allow-list, socket polling, live-install metadata check) | harness scripts listed in each manifest's `scripts` block; `S/scripts/resolve-allowed-dns.ps1` | Every manifest 150-183 records `guard.passed: true` and `liveUnchanged: true` (for example `logs/run183-...-manifest.json`). The guard stopped runs 169 and 181 on unexpected HTTPS endpoints. | DEMONSTRATED |
| D2 | Read-only observation of Valve's brain per think (schedule, task, goal slot, enemy, native fields) | `S/FirstBot/NativeBrainObserver.cs` (968 lines), `S/FirstBot/NativeFieldReader.cs` | `N5_NATIVE_BRAIN_OBSERVE` think rows in every diagnostics log 146-183; 20,838 rows read in run 161 alone (recomputed). | DEMONSTRATED |
| D3 | Version pin on native offsets: reads refused outside game builds 6882 and 6883 | `S/src/Utility/ValveReplica/ValveNativeFields.cs:16`, `:202` | Every run 150-183 ran the isolated server at 6883 (`logs/run*-steam.inf`, `ServerVersion=6883`). | SUPPORTED (guard), DEMONSTRATED (6883 runs) |
| D4 | Replica shadow: the replica thinks beside Valve and logs its choice at each re-selection, with a per-input provenance map | `S/src/Utility/ValveReplica/ValveShadow*.cs`, `ValveHostedThink.cs`, `ValveRowContract*.cs` | Runs 154-161 produce 4,831 to 9,100 re-selection rows each with full replica fields (recomputed for 154, 157, 161). Parity is not shown (row D4 demonstrates the instrument, not agreement). | DEMONSTRATED |
| D5 | REPLICA_CONTROL seating: all six team-2 bots on the Delegation executor, none on team 3 | `S/FirstBot/ReplicaControl.cs:226-254`, `S/src/Utility/ValveReplica/ReplicaSeating.cs:9-13` | `N5_REPLICA_CONTROL_SEATED` receipt and checkpoint PASS (6 of 6, team 3 0) in runs 175-177 and 179-183; 5 of 6 in 172-174 (team-scored). Recomputed PASS for 182 and 183 with `score_control.py`. | DEMONSTRATED |
| D6 | Replica orders applied: Move hands the replica's goal to the executor, Hold and Yield hand the decision to Valve's brain (**DRIFT**) | `S/FirstBot/ReplicaControl.cs:192-212`, `:266-273` | Run 183: 632 applied Moves, 1,155 applied Yields, 129 applied Holds on team 2; 0 applied on team 3 (recomputed). First applied orders: run 168 (24 applied rows, 18 s of game). | DEMONSTRATED |
| D7 | Zipline retreat-loop fix (`N5_REPLICA_ASSUMED20_ZIPLINE`) | `S/FirstBot/ReplicaControl.cs:33`; commit 40a1370 | Run 182: 12 applied `Interrupt:ZiplineUsable` rows over 540 s against 2,817 in run 177 (n9) or 0 against 186 (n2, narrower filter). One full-length run. | DEMONSTRATED (team-scored, not recomputed) |
| D8 | Stuck-Yield fix (`N5_REPLICA_YIELD_ENDS`) | `S/FirstBot/ReplicaControl.cs:30-31`, `:162`; commit b4e6ca2 | Run 177: 6 of 952 applied Yields were the last order of their life, against 19 of 178 in run 176. One run. | DEMONSTRATED (team-scored, not recomputed) |
| D9 | Homebrew utility brain in full control, Valve AI off (Option B: our decisions and our aim; locomotion executed by Valve's navigator invoked by our code, per [chapter 6, section D.3](D31_06_control-and-observability.md#d3-native-brain-disabled-ai-off-with-our-code-driving)) | `S/FirstBot/LeashAiGuard.cs:8`, `:37-38`; `S/FirstBot/LeashingNativeController.BAim.cs:17`; `S/src/Utility/*Policy.cs` | Runs 109-134 (build 6882). Every `N5_LEASH_AI_GUARD` readback reports `"aiByte":false` (run 109: 224 of 224; 125: 276; 130: 238; 134: 185; zero `true`). Native match end ("Shutting down match - game over", then the stomp-score line with `Duration`) in the server logs of runs 109 (1,109 s), 125 (1,340 s), 127 (1,286 s), 130 (1,176 s) and 133 (1,518 s). Verified in this pass. The demo one-pager names only 125, 127 and 130; 109 and 133 also ended natively. Run 134, the live USER demo, stopped with an error after 937 s and has no end. | DEMONSTRATED |
| D10 | Outcome recording of each run as a Source 2 demo file | harness; `logs/run*-demo.json` | `logs/run183-...-demo.json`: 46,778,009 bytes, Source 2 header present, `playbackProven: false`. | DEMONSTRATED (file exists); playback UNKNOWN |

### 7.2.2 PARTIALLY FUNCTIONAL

| # | Capability | What works | What does not | Tag and evidence |
|---|---|---|---|---|
| P1 | Replica steering of team 2 under REPLICA_CONTROL | Bots move; the replica's Move is the active schedule in a large share of frames | Valve's brain, still on, pulls toward its own goal as hard as ours (**DRIFT**); churn and failure loops remain (section 7.5) | DEMONSTRATED, runs 170-183 |
| P2 | Lane-front ground drop (`N5_VALVE_REPLICA_NATIVE_FRONT_DROP`, up trace `..._FRONT_DROP_UP_TRACE`) | Uses the existing `Trace.TraceShape` (`S/FirstBot/NativeFrontDrop.cs:6`, `:31`); no new hook | Run 179: 96.7 percent of first-minute drops failed (team-scored). Run 183 with the up trace: 97.6 percent failed in the first 60 s and **18.1 percent failed after 61 s** (6,408 of 35,454), against a bar of at most 10 percent | DEMONSTRATED (183 recomputed with n2's `fd183.py`): **bar FAILED** |
| P3 | Goal snapping to the navmesh (`N5_REPLICA_GOAL_NAV_SNAP`, diagnostic) | Most goals snap | snapNull rows 29 (run 182) and 14 (run 183) against a bar of 5 | DEMONSTRATED (recomputed), bar FAILED both runs |
| P4 | Rule (A) verification harness | Row contract, provenance map, true-tick instants, defect classes all run | Cannot produce a single VALID row: inputs are derived or substituted, and enemy retention reads Valve's same-tick output (section 7.4) | DEMONSTRATED (recomputed) |
| P5 | Working-lane input (`N5_REPLICA_WORKING_LANE`) | The lane fed equals Valve's working lane on 2,276 of 2,276 rows in run 176 | That figure confirms wiring: the value is read from Valve's own field, so it is not an independent derivation and is itself a Valve-written input | DEMONSTRATED (team-scored), SUPPORTED (`S/FirstBot/ReplicaControl.cs:27-29`) |
| P6 | Native speed-up (`+host_timescale 4`, runs 155-161) | Run 155 reached 1.66x | Runs 156, 157 and 161 achieved 0.96x, 0.93x and 0.93x of real time (startup included); run 157's clock readback shows 200 game seconds in 216.7 wall seconds mid-match. The "ts4" label does not describe the speed actually achieved | DEMONSTRATED (manifest `effectiveRate`, `N5_CLOCK_READBACK` in `logs/run157-...diagnostics.log`) |

### 7.2.3 IMPLEMENTED-NOT-RUN

| # | Capability | Code | Status |
|---|---|---|---|
| N1 | Same-goal re-send suppression (`N5_REPLICA_SAME_GOAL_NO_RESEND`) | commit 3bb9578 ("Delegation: a new utility goal identity on the destination already travelled to sends no MoveTo") | Built, reviewed by n2, never enabled in any run manifest 150-183. SUPPORTED only. |
| N2 | Zipline interrupt alignment (`N5_REPLICA_ZIPLINE_CONDITION_ALIGN`) | commit e2300ba | Held; n2 found it could not stop the 177 loop. Not run. |
| N3 | Goal floor retry (`N5_REPLICA_GOAL_FLOOR_RETRY`) | commit ff2c7f4 | Not run. |
| N4 | Captured-stand shadow mode (`N5_VALVE_REPLICA_CAPTURED_STAND`) | `S/FirstBot/ValveReplicaFlag.cs:11` | Not set in any manifest 140-183. |
| N5 | Replica aim and gun model (aim point by class, per-shot error, combat decision, reload) | `S/src/Utility/ValveReplica/ValveAim.cs`, `ValveGun.cs`, `ValveRngStreams.cs` | Unit-tested only (SUPPORTED). Aim is not under REPLICA_CONTROL: `S/FirstBot/ReplicaControl.cs:7` states Valve "still owns path finding, steering, view, aim and fire", and `N5_B_AIM` is 0 in every run 142-183. The brain decides aim and fire for team 2 (**DRIFT** in control runs). |
| N6 | Replica purchase and ability kill switches (`REPLICA_DISABLE_BUY`, `REPLICA_DISABLE_ABILITIES`) | `S/FirstBot/ReplicaControl.cs:41-45` | Not set in any run 150-183. The code comment says they cannot stop the brain's own casting or buying decisions without a native hook. Conflict: chapters 4, 5 and 6 cite run 183's `N5_CONFIG_RECEIPT` with `replicaDisable {buy:true, abilities:true}`; this row was not re-checked in this revision. |
| N7 | Ability, shop and item rules of the replica | `ValveAbilityRule.cs`, `ValveShopAndAbilities.cs` | Unit-tested (SUPPORTED); under control, ability schedules are yielded to Valve's brain, so the brain decides to cast (**DRIFT**). No replica cast or buy has run. |

### 7.2.4 UNIMPLEMENTED

| # | Capability | Why it matters | Source |
|---|---|---|---|
| U1 | Replica of Valve's navigator and path following | All team-2 movement under REPLICA_CONTROL is Valve's pathing toward our goal. The first edition called this the largest gap between "replica" and "Valve brain". Under the design goal the navigator is execution code that may be reused (called by our code) or ported, so replicating it is optional. The gap that matters is that under REPLICA_CONTROL it is reached through `MoveTo` with the brain on. | `S/FirstBot/Decision/Motor/GoalDelegationAdapter.cs:35-36` ("Valve's movement executor owns path finding, stick values/keys, view, traversal and recovery"); feature matrix row 4.2 (not decoded) |
| U2 | Replica in control with Valve's AI off | The design forbids it today: the seating check refuses control unless native AI stays ON. This coupling makes every control run **DRIFT** under the 2026.11.30 ruling. | `S/src/Utility/ValveReplica/ReplicaSeating.cs:12` |
| U3 | Final aim smoothing, recoil and spread (Valve's) | The part a player sees. Our homebrew aim motor stands in. | Feature matrix row 3.4 (not decoded) |
| U4 | Camps, mantle and dash, condition class masks, other heroes' ability choosers, soul-orb targeting | Not decoded or no code identified | Feature matrix rows 6.2, 7.2, 8.1-8.3 |
| U5 | Bot buying on the current builds | No buy route exists without a Deadworks addition (USER decision) | 2026.11.28-07.15 demo one-pager, "Off for the demo" |
| U6 | Native-field support for live build 6890 | About 45 offsets in 24 groups must be re-found; Deadworks signatures untested on 6890 | `S/src/Utility/ValveReplica/ValveNativeFields.cs:16`; report body v4 section 7a |

### 7.2.5 UNVERIFIED

| # | Claim in circulation | Why it is unverified |
|---|---|---|
| V1 | "The replica is Valve's brain" in any behavioural sense | Rule (A) has never produced a judgeable row (section 7.4). |
| V2 | Team 2 follows the replica's goal rather than any goal | Toward-goal shares barely exceed the decoy (another bot's goal at the same second): run 183 36 percent replica against 29 percent decoy and 35 percent Valve's own goal (recomputed with `jank5.py`). |
| V3 | 1,865 unit tests pass on the run-183 build | Reported by n5 and n6; not rerun (no builds in this pass). |
| V4 | Replica ability decode | n8 lists the Infernus chooser decoded; n9 says casts are not decoded (feature matrix section 6, item 2). Unresolved. |
| V5 | Recorded demos play back and cover the match | `playbackProven: false` on every demo record read; no live join (`clientJoinSupported` false under the build-parity fallback). |
| V6 | Valve's first-minute lane front (floor or guardian plus 128 u) | Open question to n8; drives the front-drop bar. |

## 7.3 Behavioural parity versus independent operational control

These are different properties, demonstrated on different runs by different code. No control run earns parity credit, and no parity claim implies control.

![Parity versus control](../diagrams/f-parity-vs-control.svg)

Under the 2026.11.30 ruling, the parity side of this diagram (shadow and pure-Valve reference runs) is benchmark use of Valve's brain. The control side's brain-on runs (168-183) are **DRIFT** for team 2.

### 7.3.1 Behavioural parity (the replica agrees with Valve)

**Definition.** Rule (A), USER's acceptance bar (2026.11.28-12.52_user-thinking_valve-brain-replica.md, "Validation rule"): at every native re-selection, in a pure Valve game, on the same build, tick and bot, the replica runs in EXACT_INPUTS mode on Valve's own captured inputs and persistent state, reads Valve's stored random outcomes, and must choose the same schedule, task, goal point and enemy, 100 percent. A row whose inputs cannot be matched is a failure to establish the baseline, never a relaxation of the rule.

Rule (A) runs Valve's brain in a pure Valve game as the reference: benchmark use, permitted by the directive.

**What has been demonstrated.** Nothing towards the bar. In the five scored runs (154, 155, 156, 157, 161) every re-selection row is BNE. This pass re-ran the scorer on 154, 157 and 161 and reproduced the team's counts exactly (section 7.4.2). No run after 161 has been scored for identity, and none can be under the current design: REPLICA_CONTROL refuses EXACT_INPUTS (`S/FirstBot/ReplicaControl.cs:18-19`), and every run from 162 on is a control run with `N5_VALVE_REPLICA_EXACT_INPUTS` unset (manifests 162-183).

**What the diagnostic rows say.** Read as a diagnostic on rows that are not judgeable, the replica picks a different schedule from Valve on 17.7 to 25.5 percent of re-selections and places its goal outside Valve's random-draw envelope on 51 to 55 percent. Most schedule disagreements are `MOVE_WITHOUT_GOAL` against `PUSH_LANE` (819 of 1,266 on run 157), which is the arrival test reacting to the goal disagreement. When Valve's own goal is fed back in (a circular check of the arrival rule as written in the spec, not of compiled replica code), the two schedules disagree on 58 of 3,437 rows on run 161. The team does not sum these into a percentage, by design; they are given here because they are the only quantitative view of how far the replica is from parity.

### 7.3.2 Independent operational control (our code moves, aims and fires without Valve deciding)

Three different arrangements have run. Only the first is independent control.

| Arrangement | Who decides | Who moves the pawn | Who aims and fires | Valve AI | Runs | Tag | Brain use (2026.11.30 ruling) |
|---|---|---|---|---|---|---|---|
| **Option B, homebrew utility brain** | Our utility policies (`S/src/Utility/*Policy.cs`) | Our executor ("Ours") as configured; on the AI-off path its locomotion is Valve's navigator invoked by our code ([chapter 6, section D.3](D31_06_control-and-observability.md#d3-native-brain-disabled-ai-off-with-our-code-driving)) | Our B-aim (`N5_B_AIM=1`) | **OFF**, read back as `aiByte:false` every 5 s | 107-134 (6882) | DEMONSTRATED: runs 109, 125, 127, 130, 133 reached a native match end | Brain off. Pre-directive except run 134, which the directive let go ahead |
| **Run 5 hybrid** and other "Ours" runs (5, 8-12, 52-58, 65, 67, 71, 74) | Our utility for movement; Valve's brain for aim and fire | Our executor | Valve's brain decides; Valve's aim and fire code executes (`N5_LEASH_NATIVE_AIM=1`) | ON | see [../reference/05_run-register.md](../reference/D39_05_run-register.md) | Movement ours; aim Valve's | Pre-directive; not judged |
| **REPLICA_CONTROL** | The replica's ladder picks schedule, goal and enemy; Valve's brain decides on Yield, Hold, null enemy, aim, fire, casts and buys | Valve's navigator, invoked by our `brain.MoveTo(goal)` through the brain's schedule machinery (`S/FirstBot/ValveAimResearchAdapter.cs:66-75`, called at `S/FirstBot/LeashingNativeController.Delegation.cs:54`); **Valve's brain** otherwise | **Valve's brain** | **ON, required** (`S/src/Utility/ValveReplica/ReplicaSeating.cs:12`) | 168-183 (6883) | DEMONSTRATED as delegation, not as independent control | **DRIFT** for team 2 |

The honest statement for the replica is therefore: **the replica chooses goals for team 2; Valve's navigator walks to them, invoked by our `MoveTo`; Valve's brain, which stays on, decides aim and fire and takes the bot back whenever the replica yields or holds.** The walking by Valve's code is acceptable under the design goal; the brain's decisions are the violation, and **DRIFT** in these post-directive runs. In run 183, 39 percent of team-2 frames were released to the brain and a further 19 percent were frames under our Move in which the brain's own schedule (mostly `SCHED_MOVE_WITHOUT_GOAL`) was running (recomputed, section 7.5).

The 2026.11.30-11.09 feature matrix (section 2, item 3, and row 4.1) says movement goes through "our homebrew pathing". The code says the opposite (`GoalDelegationAdapter.cs:35-36`; `ReplicaControl.cs:7`). This document follows the code. Using Valve's navigator is not itself the problem; the matrix's error matters because it hides that the brain is on.

The independent-control result (Option B) used a different brain, the homebrew utility system that the replica effort superseded on 2026.11.28. Its decisions and aim are ours, and its locomotion was Valve's navigator invoked by our code; nothing in it is claimed to resemble Valve's decisions. The USER memory note that the run-5 hybrid was "lifelike" refers to our utility plus Valve's aim, decided by the brain (pre-directive); it is not evidence for the replica or for our aim.

## 7.4 Methodology

### 7.4.1 Decompilation

Detail is in [02_valve-native-bot.md](D27_02_valve-native-bot.md) and [../reference/06_native-symbol-map.md](../reference/D40_06_native-symbol-map.md). The summary below comes from a read-only survey of the decompile folders; this pass did not re-derive any address.

| Aspect | What was done | Source |
|---|---|---|
| Binary | `server.dll` only, an isolated copy, never the live install. First map on build 6868, remapped through 6871, 6872, 6875, 6877, 6880, 6882; constants compared for 6883. | `2026.11.25-23.40_effort_native-bot-study/tier2-decompilation/2026.11.25-23.50_research_native-brain-static-map-v2.md`; `2026.11.25-23.37_effort_native-bot-reuse/binary/` |
| Primary tools | Python standard library PE reader (`pe_static.py`, `recover_evidence.py`) and GNU objdump 2.46: call targets by E8/E9 rel32 scan, RIP-relative references, schema descriptors and RTTI | static map v2, line 22; n8 session `command/brains/deadlock-bot-mod-v1_8_claude_servitor_native-decompiler/2026.11.30-05.16/` |
| Ghidra | Ghidra 12.2 (JDK 25) headless, one bounded pilot on three functions (0x7ff430, 0x84c450, 0x822580 on 6868). Whole-module auto-analysis never completed. A fresh import is USER-gated because it hashes the binary. | `2026.11.25-23.58_effort_modern-game-decompilation/2026.11.26-00.21_env_ghidra-approved-install.md`, `.../2026.11.26-00.34_research_ghidra-native-three-function-results.md` |
| Not used | IDA, radare2, x64dbg, Frida, WinDbg; no runtime tracer was attached | `2026.11.25-23.37_effort_native-bot-reuse/2026.11.26-00.33_research_native-runtime-tracing-options-reviewed.md` |
| Data | Source2Viewer for VData in `pak01` | `2026.11.25-23.37_effort_native-bot-reuse/2026.11.28-00.18_research_6880-to-6882-native-delta.md:14` |
| Later decode work | Consolidated outside the effort folders, in `_scratch/valve-replica/REFERENCE.md` and about 106 spec files; coverage index: 33 elements, 19 decoded | `_scratch/valve-replica/spec/2026.11.28-13.18_index_valve-decision-coverage.md` |

**How decode findings were verified.**

1. Static self-verification by the decompiling agent (n8). The v2 map says "Developer static verification by n8 only. No independent review or native runtime test has run" (line 116).
2. An adversarial static audit by n4 with an independent PE reader: 13 instruction spans and 2 vtable pointers re-checked, findings F1 to F9 (`2026.11.25-23.58_effort_modern-game-decompilation/2026.11.26-00.19_review_native-static-map-adversarial-audit.md`).
3. Ghidra cross-check of the three pilot functions: instruction listings matched byte for byte (640, 516 and 152 instructions). The file states this proves decoding consistency, not semantic correctness.
4. Live read-back: decoded field offsets are read in game through the Deadworks host under a version guard, try/catch and a plausibility filter (`S/src/Utility/ValveReplica/ValveNativePlausibility.cs`). Seeing a plausible value confirms an offset; it does not confirm the decoded logic.
5. Behavioural confirmation of the decoded logic would be rule (A). It has not happened (section 7.4.2).

Known decode conflicts: the aim model is "decoded" in the 2026.11.28 index but final smoothing and recoil are "not decoded" in the 11.03 inventory; the ability chooser is decoded per n8 and not per n9. Several decode claims were withdrawn on the way (listed in the n8 session file). The tag for every replica rule is therefore SUPPORTED at best.

### 7.4.2 Rule (A) identity scoring

**Instrument.** `<scratch>/n9/b/identity.py` (295 lines) and its successor `identity.v10.py`. Both live in agent scratch, outside version control. The file named `identity.py` is dated 2026.11.28 20:34; `identity.v10.py` (2026.11.30 05:33) is newer and adds one BNE reason (retention t-1 row missing). The team cites "identity.py"; it is not certain which file produced each cited figure. This pass used `identity.v10.py`.

**What it measures** (docstring, lines 1-33):

1. Unit: one native re-selection row. True-tick mode keys each instant on the change of Valve's `m_flTimeStarted` and takes the replica's inputs from the row captured at that tick.
2. Row contract: required fields present; `inputMode` must be `EXACT`; every ladder input must appear in `inputProvenance` as `native-read`, `captured-row`, or `derived` from those two only. A `substitute`, or a value derived from anything else, makes the row BNE.
3. Conditions: build, tick, inputs, seeded state, random outcomes read from Valve.
4. Extra BNE rules: enemy line of sight unknown; zipline lane gate interpreted; enemy retention that reads Valve's same-tick enemy (circular); goal inside the random-draw envelope (334 u along, 534 u lateral), because Valve's side draw is not stored.
5. Identity on VALID rows only: schedule, task, goal and enemy exactly equal. `RULE_A` is "HOLDS" only if every re-selection row is VALID and IDENTICAL.

**Recomputed results** (this pass, 2026.11.30 about 12:32-12:35; outputs kept in `<scratch>/docs-f/`):

| Run | Build | Speed requested | Re-selection rows | Contract pass | VALID | IDENTICAL | FAIL | Verdict | Matches team figure |
|---|---|---|---|---|---|---|---|---|---|
| 154 | 74bda43 | 1x | 7,138 | 0 | 0 | 0 | 0 | NOT SHOWN | yes |
| 155 | 74bda43 | 4x | 6,860 (team) | not recomputed | 0 | 0 | 0 | NOT SHOWN | not recomputed |
| 156 | 6bb4968 | 4x | 9,100 (team) | not recomputed | 0 | 0 | 0 | NOT SHOWN | not recomputed |
| 157 | 189398e | 4x | 7,162 | 0 | 0 | 0 | 0 | NOT SHOWN | yes |
| 161 | bc9a64d | 4x | 4,831 | 0 | 0 | 0 | 0 | NOT SHOWN | yes |

**Why every row fails the contract** (recomputed violation counts):

| Run | Violations on every row |
|---|---|
| 154, 157 | `laneNodes` substitute; `safeSpotTests` substitute; `ownFront`, `enemyFront`, `laneGoal`, `flagF`, `defendLane` derived from non-Valve inputs |
| 161 | `laneNodes` and `safeSpotTests` no longer substitutes, but `ownFront`, `enemyFront`, `safeSpotTests`, `laneGoal`, `flagF`, `defendLane` are derived from `structures` (not a Valve-read input); `respawnFrame` substitute on 2 rows |
| 154 only | 186 rows missing replica fields entirely |

**Diagnostic, not accuracy** (rows are contract-BNE; recomputed from the `DEFECT_CLASSES` block):

| Run | Schedule differs from Valve | Goal outside random envelope | Enemy: circular retention / LOS unknown | Enemy identical / differs (non-circular rows) | Valve goal fed back, spec arrival rule: identical / differs |
|---|---|---|---|---|---|
| 154 | 1,325 of 7,138 (18.6%) | 3,645 (51.1%) | LOS unknown 3,539 | 3,420 / 40 | 4,382 / 106 |
| 157 | 1,266 of 7,162 (17.7%) | 3,766 (52.6%) | circular 6,028 | 1,133 / 1 | 4,592 / 96 |
| 161 | 1,234 of 4,831 (25.5%) | 2,675 (55.4%) | circular 3,872 | 959 / 0 | 3,379 / 58 |

**Known flaws of the identity measurement.**

1. **Circular inputs.** The enemy-retention input is Valve's just-chosen enemy, so agreement on the enemy is partly Valve agreeing with itself (3,872 of 4,831 rows on run 161). Four inputs (enemy, repick deadline, enemy-choice flag, stand) are written by the same decision on the same tick (team finding on 157 and 161).
2. **Derived and substitute inputs.** Lane nodes, safe-spot tests, lane fronts, the lane goal and the defend flag are computed by us from public structures, not read from Valve. Until they are read or reproduced exactly, VALID stays 0.
3. **Unstored randomness.** Valve's stand side draw is not stored, so the goal can never be exact; the envelope test turns it into BNE, not a pass.
4. **Provenance conflicts.** The provenance labels are written by the host code that also builds the inputs; the scorer trusts them. `hostNote` is checked for a provenance word but n1 ruled that is not sufficient alone (`identity.py:59`). The pre-think read order that true-tick mode depends on is marked "CONDITIONAL on n6's pre-think proof" in the script output.
5. **Spec, not code.** The "conditional G1" check tests the arrival rule as written in n7's spec, not the compiled replica (`identity.py:136`).
6. **Unversioned scorer.** The scorer is not in the repository; its name does not identify its version.

**Figures in team helpers that this pass could not reproduce with `identity.py`:** "the goal point is Valve's own output fed back (161: 4,744)" and "0 of 3,441 stand rows within 1 u of Valve's, median miss 724 u" (2026.11.30-11.08 helper, section 1). The per-rule "run 157 diagnostic" counts in the feature matrix (for example PushLane 3,543 / 40 / 97) are not produced by `identity.py` either; their script is UNKNOWN.

### 7.4.3 Control scoring

**Instruments** (all in agent scratch, unversioned):

| Script | Owner | Measures |
|---|---|---|
| `<scratch>/n9/b/score_control.py` (205 lines) | n9 | Checkpoint (at least 5 of 6 team-2 bots applied with an executor by 35 s, none on team 3); order rows by action; frame ownership; steering split (replica-steered = frame under our applied Move while Valve's schedule is `SCHED_FORCED_GO`; native-steered inside Move; released); reason-17 rate; goal distance; team baseline (deaths, souls); nav-snap rows; longest pin within 30 u |
| `<scratch>/n7/jank5.py` (117 lines) | n7 | Five jank numbers in the window from seating to 540 s: forced-move dwell (censored), reason-17 and MoveTo per actor-minute, toward-goal share (1 s buckets in which distance to the goal fell by at least 100 u) against the replica goal, a decoy goal and Valve's own goal, longest hold, arrival share |
| `<scratch>/n2/fd183.py` | n2 | Front-drop failures (start in solid or raised point kept) before and after 61 s of game |

**What these measure and what they do not.** They measure who owned the frame and where the pawn went. They do not measure whether the replica's choice was Valve's choice, and they do not measure play quality. Deaths and souls are one match per build and are not a strength test. Builds differ between consecutive runs, often in more than one change, so run-to-run differences are confounded.

**Known flaws.**

1. Frame shares are binned from sparse schedule samples; the replica-steered share is an estimate.
2. The two toward-goal definitions in circulation (n9's "heading within 60 degrees", n7's "distance fell 100 u in a second") give different numbers for the same run (run 183: 53 percent against 36 percent). Only n7's has a decoy and a Valve-goal yardstick; the other is withdrawn from team reports and should not be quoted.
3. Bars (MoveTo at most 25 per actor-minute, Resume at most 1, snap-null at most 5, hold at most 30 s) are team yardsticks, not Valve values. The MoveTo bar is under review because it scales with the share of frames we steer.
4. Two counts of the same zipline loop differ (n2 0, n9 12 in run 182) because of different filters.

### 7.4.4 Test configurations

| Item | Configuration in runs 150-183 | Source |
|---|---|---|
| Server | Isolated Deadworks dedicated server (`deadworks.exe -dedicated -nomaster -insecure`, `+sv_lan 1`, loopback port 27067), map `dl_midtown` | manifest `argv` |
| Game build | Isolated server 6883 in every run (`logs/run*-steam.inf`) | DEMONSTRATED |
| Live install | 6883 before run 161; **6889** for runs 161-180; **6890** from run 181 (manifest `liveVersionsBefore`) | DEMONSTRATED |
| Build parity | Runs from 160 on used `allowFallbackBuildMismatch`, an n1 instance-thinking ruling, not a USER word, pending USER review | `2026.11.30-05.48_instance-thinking_build-parity-fallback-ruling.md` |
| Fixture | Leashing fixture, 6v6 (`N5_LEASHING_SLICE=1`, `N5_M1_SIX_V_SIX=1`), personas leash-aggressive (team 2) and leash-cautious (team 3) | manifest `effectiveN5` |
| Seating, REF runs 146-161 | Both teams on the Valve executor; replica in shadow; EXACT_INPUTS on from 149. Brain use: benchmark | manifest |
| Seating, CONTROL runs 162-183 | Team 2 on Delegation, team 3 on Valve; native aim on (`N5_LEASH_NATIVE_AIM=1`); `N5_B_AIM=0`. Brain on for all bots: **DRIFT** for team 2 wherever seated (168 onward) | manifest |
| Speed | `+host_timescale 1` except 155-161 (`4`); achieved rate in section 7.2.2 row P6 | manifest `effectiveRate` |
| Length | REF runs about 1,400-2,000 s of game; CONTROL runs scored on a 540 s window | manifests; helpers |
| Input integrity | No launch-time content hashing (USER order); live install checked by metadata only (`hashProvenance`, `liveUnchanged`) | manifest |

### 7.4.5 Pipeline

![Test and benchmark pipeline](../diagrams/f-test-pipeline.svg)

The pipeline is: a candidate commit is staged into a scratch source root; the harness swaps the built plugin into the protected `bot\` folder (swap-lock and `swap-state.json` in the repository root record each swap); the pre-launch guard checks firewall rules, processes and DNS; the server runs with the flag set in a runtime profile (`plan.json`, hash in the manifest); the plugin writes the diagnostics log, snapshots, frame costs and leash trace through a bounded evidence worker; the launcher writes the manifest, live-install check and demo record; scoring scripts in agent scratch read the logs; their outputs reach helper files and the noon report by hand. Two hand-offs carry no integrity link: the scorer version used, and the copy of numbers from script output into helpers.

## 7.5 Control-run outcomes, recomputed

### 7.5.1 Run 182 (40a1370): team figures reproduced

`score_control.py` and `jank5.py` were re-run on `logs/run182-CONTROL-6v6-40a1370-6883-1x-*`. Every figure checked matches the 2026.11.30-11.08 helper: checkpoint PASS 6 of 6; replica-steered 50 percent, native inside our Move 17 percent, released 32 percent; reason-17 9.8 per actor-minute; MoveTo 58.6; toward replica / decoy / Valve goal 44 / 33 / 36 percent; median goal distance 583 u; longest hold 23 s; snapNull 29; deaths 8 against 32; median souls 278 against 328.

### 7.5.2 Runs 168-182 (team-scored)

The run-by-run control table in 2026.11.30-11.08 (section 2) is reproduced in [../reference/05_run-register.md](../reference/D39_05_run-register.md). Only 182 was recomputed in this pass.

### 7.5.3 Run 183 (3f7f431): first score, not in any team document

Run 183 exited cleanly at 11:21 (game 620.7 s, `serverExit 0`). At the time of writing no helper or mail carries its score; the last mail is n5's checkpoint PASS at 11:11.

| Measure | Run 182 | Run 183 | Bar | Source |
|---|---|---|---|---|
| Checkpoint (team 2 seated and applied by 35 s / team 3) | 6 / 0 | 6 / 0 | at least 5 / 0 | `score_control.py` |
| Replica-steered / native inside Move / released (frames) | 50 / 17 / 32 % | 43 / 19 / 39 % | none | `score_control.py` |
| Reason-17 per actor-minute (540 s window) | 9.8 | 11.4 | none | `jank5.py` |
| MoveTo per actor-minute | 58.6 | 54.1 | 25 (under review) | `jank5.py` |
| Toward replica / decoy / Valve goal | 44 / 33 / 36 % | 36 / 29 / 35 % | none | `jank5.py` |
| Median distance to order goal | 583 u | 643 u | none | `score_control.py` |
| Longest team-2 hold | 23 s | **261 s** (one actor; a second 194 s stay in its next life) | 30 s | `jank5.py`, `score_control.py` |
| `NativeRefused` stops | 28 | 107 | none | `jank5.py` |
| snapNull rows | 29 | 14 | 5 | `score_control.py` |
| Front drop failed after 61 s | not logged | 6,408 of 35,454 (18.1%) | at most 10% | `fd183.py` |
| Front drop failed in first 60 s | not logged | 3,826 of 3,922 (97.6%) | reported apart | `fd183.py` |
| Deaths team 2 / team 3; median souls | 8 / 32; 278 / 328 | 11 / 35; 299 / 387.5 | not a strength test | `score_control.py` |

**The 261 s hold, from the order rows.** Actor 3688139469, life 1, from game 17 s to 278 s: the replica issues a `SCHED_BOT_PUSH_LANE` Move; about 3 s later the Move fails and the replica issues `SCHED_FAIL` / Hold (`TaskFailed`); 16 ms later it re-selects the same PushLane Move. About 85 cycles in a row. Valve's think rows for the same actor and window show `SCHED_MOVE_WITHOUT_GOAL` (509 rows) and `SCHED_FORCED_GO` (395 rows). The failure path is the `NativeRefused` or timeout branch of `S/FirstBot/ReplicaControl.cs:185`; the threefold rise in `NativeRefused` stops suggests goals that Valve's mover refuses. Cause UNKNOWN: whether the up-trace front drop produced an unreachable stand is a hypothesis, not tested.

**Reading.** On its own bars, run 183 fails the front-drop test (18.1 percent failures against at most 10), the hold bar (261 s against 30) and the snap-null bar (14 against 5). It is not an improvement over 182 on any steering measure. One run, one match.

## 7.6 Discrepancies between team summaries and raw evidence

| # | Team statement | Raw evidence | Effect |
|---|---|---|---|
| X1 | "Earlier notes calling it 6889 were wrong" (command/2026.11.30-11.10 report body v4, section 7a) | Manifests 161-180 record the live install as 6889 (`liveVersionsBefore`, `liveVersionsAfter` of 180 at 10:22); 181 onward record 6890. 6889 was correct until the Steam update between 10:22 and 10:33. | The correction is itself wrong. The assignment's "live 6889" is stale: live is 6890. |
| X2 | Movement under control goes through "our homebrew pathing" (feature matrix section 2 item 3, row 4.1) | `GoalDelegationAdapter.cs:35-36`, `ReplicaControl.cs:7`, `Delegation.cs:54`: our goal is passed to Valve's `MoveTo`; Valve paths and steers. | Overstates our share of movement execution. Under the design goal the execution route is acceptable; the misstatement matters because it hides that the brain is on (**DRIFT**). |
| X3 | "The replica drives our bots, and the bots do move" (feature matrix section 1 item 1) | True only as delegation; Valve's AI must be on (`ReplicaSeating.cs:12`); 39 to 50 percent of team-2 frames are not under a replica-steered Move (recomputed 182, 183). | "Drives" should read "chooses goals for", while the brain stays on and decides the rest (**DRIFT**). |
| X4 | Runs 155-161 are "4x" / "ts4" | Achieved 1.66x (155) and 0.93-0.96x (156, 157, 161). | Run-speed claims and time budgets based on 4x are wrong. |
| X5 | Rule (A) standing "VALID 0, IDENTICAL 0, FAIL 0" | Reproduced exactly (154, 157, 161). The same output also shows the replica's schedule differing from Valve's on 18 to 26 percent of re-selections (diagnostic). | The headline is accurate but hides how far from parity the diagnostic is. |
| X6 | Rule (A) supporting figures 4,744 and "0 of 3,441, median 724 u" for run 161 | Not produced by `identity.py`; script UNKNOWN. | Unverified. |
| X7 | "identity.py" as the scorer | The file of that name is older than `identity.v10.py`; both are unversioned. | Scorer provenance is not traceable. |
| X8 | Run 183 "tests the up trace" with a bar of 90 percent hits after 61 s | 81.9 percent hits after 61 s. | Bar failed; not yet reported. |
| X9 | Runs 164-167 "nothing applied" | 163-165 order rows lack the `applied` field (older row format); 166 has 42 rows, all `applied:false`; 167 logs `N5_REPLICA_CONTROL_SKIPPED`; the first `SEATED` receipt is run 168. | Agrees; detail added. |

## 7.7 Constraints, dependencies, gaps and open decisions

### 7.7.1 Architectural constraints in force

| Constraint | Origin | Consequence |
|---|---|---|
| No new native hooks or Deadworks patches without USER approval; native calls and raw `GameRules` or Director memory reads are USER-gated; schema-named field reads are allowed | 2026.11.28-12.52 ruling; n8 session | Replica can read but not intercept; the brain's own casting and buying decisions cannot be stopped while it is on (`ReplicaControl.cs:38-40`). Front drop and pick LOS reuse the existing `Trace.TraceShape` (`NativeFrontDrop.cs:6`, `NativePickLos.cs:8`). |
| No writes to the live install; isolated server only; live install checked by metadata | header rules of the native-bot effort; manifests (`liveUnchanged`) | Every run is on a separate 6883 server copy. |
| No hashing of game files; no fresh Ghidra import | USER ruling 2026.11.28-12.52 | Decode work proceeds on old maps and byte-pattern remaps. |
| No code copied from the decompile | same | Replica is a re-implementation; every constant is a re-statement. |
| Build pin 6882 / 6883 | `ValveNativeFields.cs:16` | 6890 work needs about 45 offsets re-found and Deadworks signatures re-tested. |
| Delegation requires Valve's AI on | `ReplicaSeating.cs:12` | The replica cannot be tested in independent control without a design change, and every control run is **DRIFT** under the 2026.11.30 ruling. |
| Every behaviour change behind a default-OFF flag, reviewed by n2 | ruling 2026.11.28-12.52; flag comments in `ReplicaControl.cs:21-36` | Runs differ by several flags; see [../reference/04_flags-and-modes.md](../reference/D38_04_flags-and-modes.md). |
| Agent scratch on disk, not RAM (`/tmp` is a RAM disk) | team memory note | Scorers and outputs live in `<scratch>`, outside git. |

### 7.7.2 Unresolved dependencies

1. **Deadworks** binding for `CCitadelPlayerBotNPCBrain.MoveTo`, `SetSchedule`, `Trace.TraceShape` and `Bots.SetAiEnabled`: written for 6882, untested on 6890 (report body v4 section 7a).
2. **Scoring scripts** in agent scratch, unversioned, with several near-duplicate versions (`identity.v1`-`v10`, `score_control.v1`-`v3`).
3. **Valve randomness:** the stand side draw is not stored, so rule (A) goal identity is impossible until the draw is injected or read.
4. **Valve-written inputs** that the replica still reads under control: `PendingAbility`, takeover, brain-disabled gate (`ReplicaControl.cs:119`).
5. **USER review** of the build-parity fallback ruling (runs 160 onward).

### 7.7.3 Implementation gaps (summary)

The replica covers the decision layer: ladder, scheduler, lane director, retreat, zipline, enemy choice, objectives, and unit-tested aim and gun models. It does not cover pathing, steering, final aim, firing in game, casting or buying (U1-U5, N5-N7). Under the design goal the execution side of these (pathing, steering, aim, fire, cast and purchase routines) may come from Valve's code invoked by our code; the decision side (when to fire, cast and buy) is not covered in game and is made today by the brain. In the feature matrix's own scoring, in-game proof is the dominant remaining share (83 percent of that stage), not code.

### 7.7.4 Outstanding design decisions

| Decision | Options on record | Owner |
|---|---|---|
| Stay on 6883 or move to 6890 | stay (all evidence is 6883); re-stock and re-find offsets | USER |
| Build-parity fallback | confirm or revoke n1's 05:48 ruling | USER |
| How rule (A) can ever pass | read or exactly reproduce lane nodes, safe-spot tests and fronts; read Valve's random draws; break the retention circularity | n1, n2, n8 |
| Whether the replica should ever control without Valve's AI | requires a brain-off execution route for movement and aim under control: Valve's execution code invoked by our code, or our own (Option B components exist); see [brain-off movement](D24_00a_brain-off-movement.md) and [brain-off aim, fire, abilities and purchases](D25_00b_brain-off-aim-fire-abilities-purchases.md). Under the 2026.11.30 ruling this is the route out of **DRIFT** | USER |
| Aim under REPLICA_CONTROL | today the brain decides aim (**DRIFT**); `N5_B_AIM` exists but seating refuses it | USER, n6 |
| Bars for control runs | MoveTo bar (25) under review; Resume, snap-null, hold bars | n2 |
| Replica-faithful versus "hold the pawn" deviation | held, not run | USER via n1 |
| Allowed network endpoints | runs 169 and 181 stopped by the guard on HTTPS endpoints | USER |
| Next build | 3bb9578 (same-goal no-resend) queued as 184; run 183 regressions not yet triaged | n1 |

## Questions for the brain-off chapter

1. Under a brain-off control mode, what carries Hold, Yield and the unhosted schedules (USE_ABILITY, DEFEND_BASE, zipline, idol) that today hand the bot to the brain? **UNKNOWN**.
2. Can the replica's Move goal be executed by Valve's navigator with the AI flag off, as the Option B line did for our utility goals (`brain.MoveTo` + `brain.ApplyMovement`)? Not run under replica control. **UNKNOWN**.
3. Can the replica's offline aim and gun models drive Valve's aim and fire execution with the brain off, or only our B-aim motor? **UNKNOWN**.
4. Which purchase and cast routes work with the brain off on 6883 (U5 notes no buy route without a Deadworks addition)? **UNKNOWN**.
5. With the brain off, can rule (A) still be scored? It needs a pure Valve game, which is benchmark use and stays permitted; whether the shadow instruments run unchanged beside a brain-off control run is **UNKNOWN**.

## 7.8 Sources read for this chapter

Source code: `S/FirstBot/ReplicaControl.cs`, `ValveReplicaFlag.cs`, `LeashAiGuard.cs`, `LeashingNativeController.Delegation.cs`, `ValveAimResearchAdapter.cs`, `NativeFrontDrop.cs`, `NativePickLos.cs`, `LeashingNativeController.BAim.cs`, `Decision/Motor/GoalDelegationAdapter.cs`, `Decision/Fixtures/LeashingFixture.cs`; `S/src/Utility/ValveReplica/ReplicaSeating.cs`, `ValveNativeFields.cs`.
Run evidence: `logs/run{107..183}-*-manifest.json`, `-steam.inf`, `-server.log`, `-evidence-completions.jsonl.diagnostics.log`, `-snapshots.jsonl`, `-demo.json`, `-comparison-exit.json`.
Scorers re-run: `<scratch>/n9/b/identity.v10.py` (154, 157, 161), `<scratch>/n9/b/score_control.py` (182, 183), `<scratch>/n7/jank5.py` (182, 183), `<scratch>/n2/fd183.py` (183).
Team documents: helpers 2026.11.30-11.08, 2026.11.30-11.09, command/2026.11.30-11.10 (body v4), 2026.11.28-12.52, 2026.11.28-07.15, 2026.11.30-05.48, 2026.11.27-22.54; mailbox `to-claude` 2026.11.30-11.11.54 and 11.22.x; git log of `bot/` for commit subjects.
Not done: no builds, no unit tests run, no demo played, no game launched.
