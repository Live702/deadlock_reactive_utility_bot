**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-14.19
**Updated:** 2026.11.30-14.19
**Purpose:** State, for each movement piece, which Valve execution routine does the work, how our engine reaches it, whether Valve's brain stays off while it runs, and what has been shown with the AI flag off.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: docs agent G for n1
RM.prov.grounding: frozen source 3f7f431 (LeashingNativeController.cs, .OwnUnstick, .OwnZipline, .ZiplineTravel, .PlinthClimb, .StopSeam, .HoldDelivery, .NativeAim, NativeMovementOrder.cs, DirectionalInput.cs, UnstickPolicy.cs, ValveMovement.cs, ValveBrainDisabledGate.cs) and the same block at B-era commits bf0048b and 5512499; Deadworks source copies (evidence/deadworks NativeNpc.cpp, NativeBot.cpp, CAI_BaseNPC.cs, CCitadelPlayerBotNPCBrain.cs, Bots.cs, Hooks/NpcSchedule.cpp; _scratch/n8-native-purchase-framework NativeNav.cpp, Nav.cs); n8 decode (_scratch/valve-replica/spec 2026.11.30-07.00 to 09.05, REFERENCE.md, native-bot-reuse 2026.11.28-04.16 and binary/2026.11.26-03.23, 03.48, 03.58, 04.31, 05.03, 13.53); run logs 107-134 (server.log guard rows, leash-trace Parameter rows, diagnostics N5_ZIPLINE_NATIVE, N5_HOLD_DELIVERY, N5_OWN_UNSTICK, N5_OWN_ZIPLINE_*, N5_PLINTH_*, N5_DIRECTION_COMMAND, snapshots) via two delegated read-only passes with spot checks; team mail; USER directive 2026.11.28-12.52
```

# Chapter 0a. Movement with Valve's brain off

This chapter answers one question for every movement piece: can Valve's execution code do the work while Valve's brain stays off? It does not treat "Valve does the pathing" as a failure. Reusing Valve's navigation, steering and traversal code is the intended design. The test is narrower. A Valve routine is acceptable when our engine is its caller and calling it does not hand any decision back to Valve's brain.

## Terms and labels

**Valve's brain** means decision-making only: condition gathering, enemy selection, the SelectSchedule ladder, the failed-schedule selector, the Director, and the combat, aim and stuck-recovery choices inside `UpdateInputCommands`. **Valve's execution code** means everything else: the nav mesh path search, the navigator, the movement executor that turns a path into stick values and keys, pawn physics, and the ability system that executes Jump, Mantle, dash and zipline input. "Movement executor" means the code that turns a direction into per-tick input, whoever wrote it.

| Label | Meaning |
|---|---|
| **DEMONSTRATED** | Observed in a game run; the run and log are cited. "Team-reported" means a team member's count that this chapter did not recompute. |
| **SUPPORTED** | Read in our source at `path:line`, decoded from Valve's binary (artifact and address cited), or in Deadworks source. It shows what the code says, not that it works in a game. |
| **ASSUMED** | Stated or inferred without first-party evidence. |
| **UNKNOWN** | No evidence either way. |

Two further tags classify code paths, not evidence. **DRIFT** marks a code path written or run after the USER directive of 2026.11.28 about 12:52 (`2026.11.28-12.52_user-thinking_valve-brain-replica.md`) that drives a bot by invoking Valve's execution code through a running brain, for example `MoveTo` with native AI on. The USER has since ruled (2026.11.30) that any such use of the brain after that directive was drift, and that the brain was to be used only for benchmarking. **BENCHMARK** marks permitted brain use: pure-Valve reference games and shadow comparison.

Addresses are relative virtual addresses in `server.dll`. Where not stated otherwise they hold for both 6882 and 6883 (n8's whole-body comparisons: `2026.11.25-23.37_effort_native-bot-reuse/binary/bot-targeting-6882-n8/movebodies-6882.json`, `pairs-6883.json`). Source citations are relative to `.super/source-3f7f431/` unless a commit is named. Run logs are under `bot/logs/` with prefix `runNNN-B-6v6-<commit>-6882-1x-`.

## 1. What the AI flag switches off, and what it does not

`Bots.SetAiEnabled(false)` writes one byte on the game rules, the byte that `CCitadelGameRules::IsBotMatch` (`0xa37890`) reads together with ConVar `citadel_solo_bot_match` (`_scratch/valve-replica/REFERENCE.md` §9b; Deadworks `NativeBot.cpp:143-168`). **SUPPORTED.** Our AI-off path sets it and checks it every 5 s; the run stops if the check fails (`FirstBot/LeashAiGuard.cs:33-47`, `FirstBot/Decision/Motor/NativeMovementOrder.cs:33`). Every guard row in runs 107 to 134 read `aiByte:false`, `passed:true`, `soloBotMatch:false` (run 109: 224 rows; run 125: 276; run 133: 307; run 134: 185; no failures in any of the 28 runs). **DEMONSTRATED** (`-server.log`, tag `N5_LEASH_AI_GUARD`).

With that byte off, the decode says three things stop.

1. **The bot motor.** The pawn tick `0x856d10` calls gate `0x841270`. The gate returns true when none of IsBotMatch, the game-mode test or `citadel_one_on_one_match` holds (`src/Utility/ValveReplica/ValveBrainDisabledGate.cs:2-9`, from n8's 2026.11.28-18.14 decode). A true gate skips `UpdateInputCommands` `0x848440` entirely, so Valve's combat chooser, aim, movement, command builder, stuck evaluator `0x80e700`, recovery `0x86f910` and the 30 s teleport all stop (`_scratch/valve-replica/spec/2026.11.30-07.00_spec_valve-native-tick-movement-and-gate.md` §1, §3). **SUPPORTED.** n8 marks the runtime claim "supported, not tested" (mail `2026.11.28-04.24.49_claude-servitor-8_2619003.md`).
2. **SelectSchedule.** Rule 2 of the ladder `0x864390` returns the idle schedule whenever the same gate is true (`_scratch/valve-replica/spec/2026.11.30-07.52_spec_valve-forced-go-overwrite-native-reselect.md` §2). **SUPPORTED.**
3. **The Director.** `Director::Think` `0x86cba0` runs only when IsBotMatch is true. **SUPPORTED** (REFERENCE §9b).

**The brain entity still thinks.** The brain is its own CAI entity, and its think (conditions, ChooseEnemy, scheduler maintenance, task runner) is a separate pass that the pawn tick never calls (`_scratch/valve-replica/spec/2026.11.28-19.10_spec_valve-frame-order-and-input-writers.md`, lines 26-29). No decode shows that pass gated on IsBotMatch. At runtime the brain's schedule changed with the flag off, without any call from us: in run 109 our 1 Hz readback (`N5_ZIPLINE_NATIVE`, `schedule = pawn.BotBrain.Schedule`, `FirstBot/LeashingNativeController.ZiplineWitness.cs:42`) recorded 635 `SCHED_FORCED_GO → SCHED_BOT_IDLE` and 477 `SCHED_FORCED_GO → SCHED_MOVE_WITHOUT_GOAL` transitions. **DEMONSTRATED** (run 109 `-evidence-completions.jsonl.diagnostics.log`). Whether ChooseEnemy and condition gathering also run with the flag off was never observed. **UNKNOWN.**

**The consequence for the frame.** With the flag off, the brain's ordinary re-selection always lands on IDLE, which is harmless. But a second selector exists. When a schedule fails, the 6868 decode routes the choice through brain virtual slot 394 (`+0xc50`, `0x83ea70` on 6868), which returns `SCHED_MOVE_WITHOUT_GOAL` for every ordinary failed schedule (`2026.11.25-23.37_effort_native-bot-reuse/binary/2026.11.26-13.53_research_native-forced-go-failure-and-drift.md`). **SUPPORTED** on 6868; the 6882 and 6883 address and whether it tests the gate are **UNKNOWN**. Runs 107 to 134 show it firing with the flag off (section 3.2). This is the one place where Valve's brain chose movement in our AI-off runs.

## 2. The three movement wirings in the source, and which are drift

| Wiring | Where | AI flag | Runs | Classification |
|---|---|---|---|---|
| **AI-off leash ("Option B")**: our utility decides; `brain.MoveTo` sets a goal; `brain.ApplyMovement` turns Valve's path into axes each usercmd; our code writes the final usercmd | `FirstBot/LeashingNativeController.cs:576-612` (same block at bf0048b:466-480 and 5512499:576-593) | off | 7 series, 107-134 | Not drift. Runs 107-133 precede the directive; run 134 (13:14) was the staged demo the directive itself allowed to go ahead (`2026.11.28-12.52_user-thinking_valve-brain-replica.md`, "Unchanged"). This is the brain-free candidate, with the gaps in section 3. |
| **Native-aim modes** (executors Ours, Valve, Delegation): Valve's brain on; we send goals (`MoveTo`), Stops and button masks | `FirstBot/LeashingNativeController.NativeAim.cs:186-232`; `FirstBot/ValveAimResearchAdapter.cs:66-121` | on | 5, 8-106 | Pre-directive hybrids. Brain on throughout, so they fail the frame, but they are not drift by the USER's definition. |
| **REF observe and shadow**: pure Valve bots; the replica watches | `N5_NATIVE_BRAIN_OBSERVE`, `VALVE_REPLICA` | on | 142-161 | **BENCHMARK** (permitted). |
| **REPLICA_CONTROL**: native-aim wiring with executor Delegation; the replica's goal goes to `MoveTo`; the brain stays on | `FirstBot/LeashingNativeController.Delegation.cs:43-60`, `.NativeAim.cs:67, 117` | on (run 182: 172 of 172 guard rows `aiByte:true`; run 183: 126 of 126, per chapter 06) | 162-183 | **DRIFT.** This is the configuration of the newest build, 3f7f431 (run 183). |

In the drift wiring the brain stays in charge of execution. The gate is false, so `UpdateInputCommands` runs every tick and Valve's own motor computes steering, traversal, stuck recovery, aim and fire. Each `MoveTo` installs `SCHED_FORCED_GO`, and the brain re-selects its own schedule when that ends. In runs 170 and 172 it did so about 47 ms after each `MoveTo` (**DEMONSTRATED**, team-reported, `2026.11.30-11.08_helper_rule-a-standing-and-control-runs-168-182.md`). In run 183, team-2 frames split 43% replica-steered, 19% Valve inside our Move and 39% released to Valve (**DEMONSTRATED**, recomputed in the run register, `docs/reference/05_run-register.md` §2.2). The per-piece tables below therefore mark every piece DRIFT for the current wiring and name the brain-free route.

## 3. Piece by piece

Each piece has the same rows. "Brain re-engaged?" asks whether the call lets Valve's brain choose behaviour we did not request.

### 3.1 Path planning (goal to path)

| Item | Finding |
|---|---|
| Valve routine | `MoveTo` → `CAI_BaseNPC::ForceNpcGo` (`0x5f3c10` on 6883, unique Deadworks-signature match; 6868 `0x5ed9e0`) stores goal, tolerance and run flag, then installs `SCHED_FORCED_GO` directly through GetScheduleOfType and SchedulerSetSchedule. The brain's veto virtual returns false, so it is never refused. The schedule's first task `TASK_GET_PATH_TO_LASTPOSITION` (handler `0x610680`, 6883) asks the navigator (brain `+0xed0`) for a path on the next think. **SUPPORTED** (`_scratch/valve-replica/spec/2026.11.30-07.25_spec_valve-moveto-native-forced-go-schedule.md` §1-2; `07.52` §1; `binary/2026.11.26-05.03_research_stop-moveto-latency.md` §1). The nav mesh search below the navigator was never read. **UNKNOWN.** |
| C# path | `LeashingNativeController.cs:582-585` → `CAI_BaseNPC.MoveTo` → `NativeInterop.NpcMoveTo` → `NativeNpcMoveTo` (Deadworks `NativeNpc.cpp:60-63`) → ForceNpcGo. Re-issued only when the goal moves 150 u or more, the life or brain changes, or after 3 s without 100 u of progress more than 300 u from the goal (`FirstBot/Decision/Motor/NativeMovementOrder.cs:11-28`). |
| Preconditions | A valid brain object. A schedule slot on the brain's scheduler. The brain entity's think must run, because the path task runs in its task runner, not in `MoveTo`. Goals more than about 3000 u of path mostly fail (Deadworks `CAI_BaseNPC.cs:92-95`, documentation only). The AI flag does not need to be on. |
| Brain re-engaged? | **Partly.** Installing FORCED_GO bypasses SelectSchedule and the `OnNpcSelectSchedule` hook (Deadworks `Hooks/NpcSchedule.cpp:9-12`). **SUPPORTED.** FORCED_GO has no interrupt conditions, so gathered conditions cannot end it (`09.05` spec §1). **SUPPORTED.** When it ends, the brain re-selects. On completion the pick is IDLE (gate rule 2). On failure the pick was `SCHED_MOVE_WITHOUT_GOAL`, a Valve-chosen movement schedule, 15 to 477 times per run with the flag off (section 3.2). **DEMONSTRATED.** Side effects: the call stops the navigator's previous request and replaces the current task synchronously (`05.03` research §1-3). |
| Tested AI off | Runs 107-134: `MoveTo` issued on every goal change. Run 107 (full trace): 1,328 Goal and 64 Stall orders; median goal distance 479 u (Goal) and 1,959 u (Stall). Later runs keep 1 trace packet in 16: run 125 600 Goal and 1 Stall sampled; run 133 571 and 0. Call time p50 0.05 ms, worst 1.6 ms (run 131). Readback schedule was FORCED_GO on 56-61% of 1 Hz samples (runs 107, 109, 125, 130, 133). **DEMONSTRATED** (`-leash-trace.jsonl` Parameter rows, reasons 114 and 115; diagnostics `N5_ZIPLINE_NATIVE`). That the path was built is shown only indirectly, by the bots moving under FORCED_GO (section 3.2); no path receipt exists. Runs 1-2 (ticket 002, AI off): FORCED_GO then BOT_IDLE, arrival 11.8 to 47.4 u; one unexplained stall at 623 u (team mail `2026.11.25-01.04.02_codex-servitor-5_741769.md`, `2026.11.24-21.12.34_codex-servitor-5_294204.md`). **DEMONSTRATED**, team-reported. Run 4 (AI off): 5 of 6 bots stalled on goals 7,000 to 14,000 u away (mail `2026.11.26-00.42.09_codex-servitor-5_3441525.md`). **DEMONSTRATED**, team-reported. |
| Brain-free alternative | `Nav.FindPath` → Deadworks `NativeNav.cpp`, which runs `CNavPath::ComputePathPosToPos` with a `CAI_PathCost` "with no NPC involved" (`_scratch/n8-native-purchase-framework/deadworks/src/Core/NativeNav.cpp:14-15, 38-44`). **SUPPORTED** (Deadworks source copy; its match to the installed build is not checked). Wrapped as `FirstBot/GlobalNav.cs:24` and used by our ground-route executor `Walk()` with `ApprovedGroundMovement` (`LeashingNativeController.cs:634-683`). Status: ran with the AI flag off in runs 7, 7b, 7c and 7d; run 7d bots stood still for 288 to 418 s of about 480 s, causes mixed (mail `2026.11.26-05.04.21_codex-servitor-5_3985064.md`). **DEMONSTRATED**, team-reported. Today `Walk()` is called only from the AI-on native-aim path (`.NativeAim.cs:197`). The replica's `ValveNavigationUse` (`src/Utility/ValveReplica/ValveMovement.cs:154-184`) describes Valve's goal-to-path use but has no caller in the plugin. |
| Current wiring | **DRIFT** under REPLICA_CONTROL: the same `MoveTo` with the brain on, and Valve's own schedules (PUSH_LANE and others) also plan paths. |
| Unknowns and cheapest test | (1) Whether the 6883 failed-schedule selector tests the gate: a static read of brain vtable `+0xc50` on 6883 (n8, under an hour, no run). (2) Path built or not: log the navigator path serial and waypoint count (schema fields, already captured by Native B on 6868) for one AI-off smoke run. |

### 3.2 Path following and steering (path to direction)

| Item | Finding |
|---|---|
| Valve routine | UpdateMovement `0x854810`. It returns at once unless the current task is one of nine movement tasks (predicate `0x8411d0`, which includes `WAIT_FOR_MOVEMENT` and `MOVE_WITHOUT_GOAL` but not `GET_PATH_TO_LASTPOSITION`). Direction comes from `0x82ab70`: the navigator's current path point (motor services, brain `+0xef8`) for path tasks; the zipline node for the zipline task; for `MOVE_WITHOUT_GOAL`, the pawn's velocity, or away from the enemy, or straight ahead. **SUPPORTED** (`07.00` spec §2; `2026.11.28-04.16_research_valve-movement-zipline-aim-fire-6882.md` §(a); `binary/2026.11.26-03.48_research_native-movement-chain.md` §1). Arrival: FORCED_GO ends when the navigator reports done; the path goal radius is 48 u, or tolerance plus a vfunc value when a tolerance is sent (`08.39` spec §3). Deadworks says the bot stops about 50 u from the goal. Re-path cadence is **UNKNOWN**. |
| C# path | `LeashingNativeController.cs:591` → `CCitadelPlayerBotNPCBrain.ApplyMovement` → `NativeBotGetMoveInput` (Deadworks `NativeBot.cpp:68-105`). That function zeroes the brain's scratch axes and button masks, writes our look angles into the brain's view, calls UpdateMovement, and copies the result into the usercmd through `Bots.WriteMove` (`Bots.cs:76-89`). |
| Preconditions | Pawn present; `citadel_bot_brain_disable_movement` off; Innate1 not held; a movement task current, in practice FORCED_GO task 1 (`WAIT_FOR_MOVEMENT`). The first usercmd after `MoveTo` returns nothing, because task 0 is not a movement task (Deadworks `CCitadelPlayerBotNPCBrain.cs:42-44`; DEMONSTRATED in runs 1 and 2, `first-apply ... applied:false` in `run01-server.log`, `run02-server.log`). |
| Brain re-engaged? | **No, by itself.** ApplyMovement calls UpdateMovement only. It does not call SelectSchedule, the condition gatherer or the command builder, so stuck recovery and the teleport stay off. **SUPPORTED** (Deadworks source above; n8: "MoveTo only sets the navigator goal and schedule, which UpdateMovement then reads. It does not enter the input builder", mail `2026.11.28-04.24.49_claude-servitor-8_2619003.md`). **But it executes whatever task the brain holds.** When the brain has put itself in `MOVE_WITHOUT_GOAL`, the same call produces Valve's coast direction. Side effects: it overwrites the brain's view angles and scratch fields, and can set the face-override flag `+0x17b8`. |
| Tested AI off | The bots walked their lanes: total horizontal path 2.24 M u in run 109 (151,000 to 217,000 u per hero), 2.08 M in run 125, 1.77 M in run 130, 2.42 M in run 133; mean 130 to 172 u per alive second (snapshot steps at about 1 Hz). **DEMONSTRATED** (`-snapshots.jsonl`). Our own axis sources are short (unstick manoeuvres of 0.7 s, rare climbs), so this distance came mainly from ApplyMovement following FORCED_GO paths. **DEMONSTRATED** for the distance; the attribution is **ASSUMED** (no per-source axis log). Valve-chosen `MOVE_WITHOUT_GOAL` made up 2.7% (run 107), 12.7% (109), 4.0% (125), 3.7% (130) and 4.9% (133) of schedule samples, entered from FORCED_GO 15, 477, 249, 166 and 289 times. **DEMONSTRATED** (`N5_ZIPLINE_NATIVE`). Whether its coast axes reached our usercmds is **UNKNOWN**: our code zeroes axes only when no move is wanted (`LeashingNativeController.cs:592`). With our goal more than 1,000 u away, run 133 still sampled IDLE 904 times and MWG 795 times against FORCED_GO 3,438. Our re-issue rule does not react to the brain leaving FORCED_GO, so the bot can stand for up to 3 s before a Stall re-issue. **DEMONSTRATED** for the counts; the cause is **SUPPORTED** by `NativeMovementOrder.cs:13-27`. Team stuck metric (10 s or more, under 200 u travelled, no foe within 2,000 u): run 107 13% of bot time, 109 1.8%, 125 3.8%, 127 4.1%, 130 4.0%, 132 4.1% (n9 notes, `/var/tmp/deadlock-scratch/n9/b/`). **DEMONSTRATED**, team-reported. |
| Brain-free alternative | Deadworks `NavPathFollower` (managed: waypoint arrival on the ground plane, no re-path; `_scratch/n8-native-purchase-framework/managed/DeadworksManaged.Api/Nav.cs:46-60`) fed by `Nav.FindPath`, then our encoder. In code as `Walk()`; AI off only in the run 7 series (3.1). The replica's `ReplicaSteering` reproduces UpdateMovement's projection (`src/Utility/ValveReplica/ValveMovement.cs:36-66`): pure C#, unit-tested (25 test methods in `tests/TargetChoice.Tests/ReplicaMovementTests.cs`, not rerun here), **no caller** in the plugin. |
| Current wiring | **DRIFT**: under REPLICA_CONTROL, Valve's motor calls UpdateMovement from `UpdateInputCommands` every tick, so the brain, not our engine, is the caller. |
| Unknowns and cheapest test | Did MWG coasts move the bots? Join the existing `N5_DIRECTION_COMMAND` usercmd rows (`FirstBot/FirstBot.cs:264`) with `N5_ZIPLINE_NATIVE` schedule rows in runs 109 and 133: offline, no run. If they did, the fix is in our code: keep only ApplyMovement output while `brain.Schedule` reads `SCHED_FORCED_GO`, and re-issue `MoveTo` when it does not and the goal is beyond arrival. |

### 3.3 Locomotion input (direction to usercmd)

| Item | Finding |
|---|---|
| Valve routine | UpdateMovement's encoder: the flattened direction is projected on the flattened view axes at full magnitude (no slow-down, no deadzone); key bits Forward `0x8`, Back `0x10`, MoveLeft `0x200`, MoveRight `0x400`. Pawn movement then executes the usercmd exactly as for a human. **SUPPORTED** (`03.48` research §2; `04.16` research §(a)). |
| C# path | Our hook rewrites the command. It clears axes and buttons (`LeashingNativeController.cs:576`), takes ApplyMovement's axes, re-encodes them with `DirectionalInput.Encode` (0.01 deadzone, sign to key; `FirstBot/Decision/Motor/DirectionalInput.cs:10-16`, used at `LeashingNativeController.cs:600-601`), sets our own view (`:596`), and assembles every button itself (`:602-611`). |
| Preconditions | `OnProcessUsercmds` fires for the bot slot. With the gate true, the pawn tick posts a blank command and never asks the brain (Deadworks `NativeBot.cpp:14-18`). |
| Brain re-engaged? | **No.** The usercmd is ours; pawn movement is execution code. **SUPPORTED**; no Valve input reached the command in AI-off runs except through ApplyMovement (run 7b: "With AI OFF the native command starts blank", mail `2026.11.26-02.55.50_codex-servitor-6_4.md`). |
| Tested AI off | Runs 107-134 (distance in 3.2). Five native match ends: runs 109, 125, 127, 130, 133. **DEMONSTRATED** (run register). |
| Brain-free alternative | Already ours. `Bots.SetMoveInput` (Deadworks managed, no native call; `Bots.cs:53-69`) is the older equivalent used by the lane fixture (`FirstBot/LaningController.cs:109`). |
| Current wiring | **DRIFT**: under Delegation our hook leaves Valve's command untouched (`ValveAimResearchAdapter.cs:114-121`). |
| Unknowns and cheapest test | None material. |

### 3.4 Stop and hold

| Item | Finding |
|---|---|
| Valve routine | `brain.Stop` → navigator move-interface virtual StopMoving (slot 13 at interface `+0x48`; `0x692e60` on 6868; 6883 not decoded). It drops the navigator goal; the moving schedule fails, and the brain re-selects. **SUPPORTED** (Deadworks `NativeNpc.cpp:65-76`; `05.03` research §1). `SCHED_BOT_IDLE` is one `TASK_WAIT("2")`, outside the movement predicate, so UpdateMovement produces nothing under it (`binary/2026.11.26-04.31_research_native-idle-hold-entry-exit.md` §1). **SUPPORTED.** |
| C# path | When no move is wanted: `CancelNativeOrder` → `StopNative` → `brain.Stop()` (`LeashingNativeController.cs:590`; `.StopSeam.cs:16, 46-60`). The hold itself is input: axes and keys zeroed after ApplyMovement (`LeashingNativeController.cs:592`) and `ZeroHoldTranslation` (`:612`; `.HoldDelivery.cs:100-109`). |
| Preconditions | A valid brain. None for the input hold. |
| Brain re-engaged? | **The Stop call does; the hold does not.** A Stop fails FORCED_GO and the brain re-selects; hold readbacks show the first sample after our Stop as IDLE (run 133: 2,039 episodes), FORCED_GO (1,992) or MWG (50). **DEMONSTRATED** (`N5_HOLD_DELIVERY` rows, `NativeSchedule` field, read every 64 ticks). Because our code zeroes the axes during a hold, a Valve-chosen MWG during a hold has no output. **SUPPORTED** by `:592, :612`. |
| Tested AI off | Runs 107-134: hold episodes 1,999 (run 109) to 4,360 (run 125); Stop attempts 19 to 25 per actor, all returned. Run 118 held too long (20% of bot time stuck, "the hold freezes bots"); that is our hold policy, not Valve. **DEMONSTRATED** (diagnostics; n9 note `2026.11.28-08.12-run118-mvp-0-10.txt`, team-reported). |
| Brain-free alternative | The input hold alone. Dropping the `Stop` call and simply not calling ApplyMovement would avoid the failed-schedule selector altogether. Not tested. |
| Current wiring | **DRIFT**: Stop with the brain on (`StopSeam.cs`), and the `SetSchedule("SCHED_BOT_IDLE")` hold experiment (`Delegation.cs:60`, default off). |
| Unknowns and cheapest test | Whether skipping `Stop` and leaving FORCED_GO in place causes drift once we stop calling ApplyMovement: one AI-off smoke run with Stop disabled, counting MWG samples and position change during holds. |

### 3.5 Jump

| Item | Finding |
|---|---|
| Valve routine | None in movement. UpdateMovement never writes Jump (`0x2`); Valve traverses with Mantle. **SUPPORTED** (`binary/2026.11.26-03.23_research_native-jump-suppression.md`; `04.16` research). Deadworks calls the traversal press "the jump" (`NativeBot.cpp:62-67`); the emitted bit is Mantle. The jump itself is pawn physics. |
| C# path | ApplyMovement's Jump bit is copied through (`LeashingNativeController.cs:602`) but is always empty. Our Jump presses come from OwnUnstick (one per manoeuvre stage, `.OwnUnstick.cs:36-42`) and the plinth climbs (`.PlinthClimb.cs`). |
| Preconditions | Not on a zipline (`:542, :602`). |
| Brain re-engaged? | **No.** Input only. |
| Tested AI off | Run 109: 747 Jump rising edges in delivered commands, exactly the 747 unstick manoeuvre starts, so ApplyMovement contributed none; runs 125 and 130: 282 of 282 and 338 against 339. **DEMONSTRATED** (`N5_DIRECTION_COMMAND` held mask; `N5_OWN_UNSTICK`). |
| Brain-free alternative | Already ours. `NavPathFollower.ShouldJump` (Jump or Climb link rising more than 18 u within 160 u) is a managed alternative, used only by `Walk()`. |
| Current wiring | **DRIFT**: under Delegation the command keeps Valve's own presses. |
| Unknowns and cheapest test | None material. |

### 3.6 Mantle (traversal over ledges)

| Item | Finding |
|---|---|
| Valve routine | Suffix of UpdateMovement `0x854810`: on a path waypoint of nav type 1 (Jump) or 3 (Climb) above step height, face it and press Mantle (bit 48) when airborne, when the motor timer has elapsed, or when the Mantle ability (slot 10, readiness `0x80d290`) is usable. It can press with zero horizontal axes. **SUPPORTED** (`04.16` research; `03.48` research §5). |
| C# path | Same ApplyMovement call. Our composition kept only Jump until the plinth-climb flag; from `N5_PLINTH_CLIMB=1` (run 118) Mantle passes when our axes are non-zero (`LeashingNativeController.cs:602`). |
| Preconditions | A FORCED_GO path with a Jump or Climb waypoint ahead. |
| Brain re-engaged? | **No**, beyond what 3.2 says about the task the brain holds. |
| Tested AI off | Runs 107 and 109: 0 Mantle delivered (stripped). Runs 125, 130 and 133: 124, 179 and 314 Mantle edges, while our own Mantle sources fired 0 to 2 times per run. **DEMONSTRATED** for the counts (`N5_DIRECTION_COMMAND`); attribution to ApplyMovement is **ASSUMED** (no per-source log). Earlier AI-on runs 57 and 58 showed stationary Mantle hops, the zero-axes case (`2026.11.27-05.25_research_amber-hop-raw-mask-root-cause.md`). |
| Brain-free alternative | The replica's `ReplicaTraversal` (`ValveMovement.cs:68-89`), offline only. Our own plinth climb (`.PlinthClimb.cs`, `src/Utility/PlinthClimbPolicy.cs`): run 127, 1 attempt, not climbed; run 133, 1 attempt, climbed. **DEMONSTRATED** (`N5_PLINTH_CLIMB`). |
| Current wiring | **DRIFT** (Valve's motor presses Mantle under REPLICA_CONTROL). |
| Unknowns and cheapest test | Whether the passed-through Mantle edges helped or hopped in place: join Mantle edges with z gain and nav type, offline on runs 130 and 133. |

### 3.7 Dash

| Item | Finding |
|---|---|
| Valve routine | Valve dashes only in stuck recovery `0x86f910`: when the best of four 400 u probes scores 0.2 or more and a roll passes, it holds Forward plus Innate1 (read by name as dash). **SUPPORTED** (`04.16` research). Recovery sits inside the command builder `0x8092c0`, so it does not run with the gate true and no wrapper reaches it. **SUPPORTED.** Innate1's identity as dash is **ASSUMED** (by name). |
| C# path | Not reachable. Our dash is ours: dash-climb (`N5_PLINTH_DASH_CLIMB`, `.PlinthClimb.cs:15-16`, `src/Utility/DashClimbPolicy.cs`) presses Innate1, Jump and Mantle in our usercmd. |
| Brain re-engaged? | **No.** Input only. |
| Tested AI off | Run 127: 2 dash-climb attempts, 1 climbed, 1 aborted; run 133: 1 attempt, climbed; none in other runs. **DEMONSTRATED** (`N5_PLINTH_DASH_CLIMB`). |
| Current wiring | **DRIFT** (Valve's recovery dashes under REPLICA_CONTROL). |
| Unknowns and cheapest test | Probe scoring in `0x86f910` is not decoded; only needed if we copy the recovery. |

### 3.8 Ziplines (mount, ride, dismount)

| Item | Finding |
|---|---|
| Valve routine | Schedules `SCHED_BOT_USE_ZIPLINE_FROM_BASE` and `SCHED_BOT_RETREAT_ZIPLINE` (get path → `WAIT_FOR_MOVEMENT_TO_USE_ZIPLINE` `0x8566a0` → `EXECUTE_ZIPLINE_ABILITY` `0x81fb90`); ride `SCHED_BOT_ZIPLINING` (`WAIT_ZIPLINING_ATTACK` `0x856910`); `STOP_ZIPLINING` `0x7d9220` presses Mantle. The node finder is `0xc3f1b0` on 6883 (`0xc3f1a0` in the 6882 note). The ability system executes the input: hold Zipline (bit 56) at least 0.175 s to attach; ride while modifier state 89 holds; a fresh Mantle or Zipline press detaches (input handler `0x4999e0` → detach `0x3cf490`). **SUPPORTED** (`04.16` research §(b); chapter 02 §6.7). |
| C# path | With the brain on: `brain.SetSchedule(boarding schedule)` (`.ZiplineTravel.cs:197-198`, `src/Utility/ZiplineTravelPolicy.cs:35-39`) plus a forced Mantle at the ability-think seam. With the AI off: our usercmd only (`N5_OWN_ZIPLINE`, `.OwnZipline.cs:6-14, 40-72`; orphan drop `:79-128`). |
| Preconditions | Native route: the brain must run the zipline tasks and its motor; with the AI off, ApplyMovement does not run them (n8: "DesiredDir only steers to a node inside EXECUTE_ZIPLINE", mail `2026.11.28-04.30.12_claude-servitor-8_2634609.md`). Our route: the zipline ability ready, the bot within mount distance, facing the rope. |
| Brain re-engaged? | Native route: **yes**, it runs Valve schedules. Our route: **no**, input to the ability system. |
| Tested AI off | Our route only, from run 110. No board through about run 120. Run 124: attach sequence 0, 1, 2, 3 and a ride to the end of the line (mail `2026.11.28-09.38.29_claude-command-1_3486777.md`). n9 counts 2 rides in run 122 and 2 (28 s) in run 124, 0 in other runs. **DEMONSTRATED**, team-reported. Our own `N5_ZIPLINE_METRIC` rows report Mounted 0 in every run, which conflicts with those rides; the metric is suspect. Orphan Mantle drops: 1 press each in runs 125, 133 and 134; no receipt shows the attach state returning to 0. **DEMONSTRATED** for the presses, **UNKNOWN** for the detach. |
| Brain-free alternative | This is it (our usercmd). The replica's `ValveZiplineTasks` and `ValveZiplineFinder` (`src/Utility/ValveReplica/`) are offline only. |
| Current wiring | **DRIFT**: native zipline schedules with the brain on; run 177 produced a zipline retreat loop of 2,816 applied Retreat Moves (run register §2.2, team-reported). |
| Unknowns and cheapest test | Boarding rate is the gap, not the mechanism: the trip policy declined most routes (run 114: 7,656 `NoFasterSafeRoute`). A scripted smoke run that boards one bot at a known node would settle mount, ride and Mantle dismount in minutes. |

### 3.9 Unstick (stall detection and recovery)

| Item | Finding |
|---|---|
| Valve routine | Stuck evaluator `0x80e700` and recovery `0x86f910` inside the command builder `0x8092c0`: under 32 u horizontal progress for 1.5 s (3 s airborne) triggers four 400 u probes, then dash or Mantle, retried every 0.3 s; after 30 s or more than 30 attempts, a teleport (brain vtable slot 163). **SUPPORTED** (`04.16` research; `03.48` research §4). |
| C# path | Not reachable: no wrapper calls the builder, and with the gate true the builder does not run. **SUPPORTED.** n8: "With the AI off we also do NOT get Valve's stuck recovery" (mail `2026.11.28-04.24.49_claude-servitor-8_2619003.md`). The teleport was 0 in run 107 (n9, mail `2026.11.28-04.38.34_claude-servitor-9_2659048.md`). |
| Brain re-engaged? | Native route: unreachable with the AI off; with the brain on it is the brain's own choice. Our route: **no**. |
| Tested AI off | Our `OwnUnstick` (`N5_OWN_UNSTICK`, from run 108; `.OwnUnstick.cs:7-48`, `src/Utility/UnstickPolicy.cs`): stalled means under 100 u in 2 s toward a goal more than 120 u away; step 1 backs off and strafes left with a Jump, step 2 the same to the right, step 3 takes a 350 u nav-snapped detour. Step receipts against recoveries: run 109, 889 steps (496, 251, 142 by stage) and 408 recoveries; run 125, 306 and 165; run 130, 416 and 173; run 133, 502 and 259. **DEMONSTRATED** (`N5_OWN_UNSTICK`). The team stuck metric fell from 13% (run 107, before the flag) to 1.8 to 4.1% (runs 109-132), confounded by other changes. **DEMONSTRATED**, team-reported. |
| Brain-free alternative | Already ours. The replica's `ReplicaStuck` and recovery (`ValveMovement.cs:90-153`) copy Valve's rule without the teleport; offline only. |
| Current wiring | **DRIFT**: Valve's recovery and teleport are armed for every bot under REPLICA_CONTROL. |
| Unknowns and cheapest test | Recovery quality per stage: the receipts already hold stalled seconds and distance gained; an offline tally per stage needs no run. |

## 4. Summary

| Piece | Valve routine | C# path (AI off) | Brain-free? | Tested AI off? | Gap |
|---|---|---|---|---|---|
| Path planning | ForceNpcGo `0x5f3c10` (6883) → FORCED_GO → `GET_PATH_TO_LASTPOSITION` `0x610680` → navigator | `brain.MoveTo` (`LeashingNativeController.cs:585`) | **NO, partly**: on path failure Valve picks `MOVE_WITHOUT_GOAL` (DEMONSTRATED, runs 107-133) | Yes, 107-134 | Failed-selector gate unknown; the brain-free `Nav.FindPath` route is idle since the run 7 series |
| Path following, steering | UpdateMovement `0x854810`, direction `0x82ab70` | `brain.ApplyMovement` (`:591`) | **YES** for the call (SUPPORTED); it executes whatever task the brain holds, including MWG | Yes; 1.8-2.4 M u per run | MWG output not filtered; no re-issue when FORCED_GO ends early |
| Locomotion input | encoder in `0x854810`; pawn movement | our hook (`:576-611`), `DirectionalInput` | **YES** (SUPPORTED) | Yes; five match ends | None |
| Stop, hold | navigator StopMoving; `SCHED_BOT_IDLE` | `brain.Stop` (`StopSeam.cs:16`); axis zeroing (`:592, :612`) | Hold **YES**; Stop **NO, partly**: re-selection (DEMONSTRATED) | Yes; 2,000-4,400 holds per run | Stop could be dropped; untested |
| Jump | none (Valve never presses Jump) | our usercmd (unstick, climbs) | **YES** | Yes; 747 of 747 from unstick (run 109) | None |
| Mantle | traversal suffix of `0x854810` | ApplyMovement pass-through (`:602`, from run 118) | **YES** for the call | Partly; 124-314 edges per run, attribution ASSUMED | Effect of passed-through Mantle unmeasured |
| Dash | recovery `0x86f910` (Forward + Innate1) | not reachable; our dash-climb | Our route **YES** | 3 attempts, 2 climbed (runs 127, 133) | Innate1 = dash ASSUMED |
| Zipline | zipline schedules and tasks `0x8566a0`, `0x81fb90`, `0x856910`, `0x7d9220` | not reachable with AI off; our usercmd (`OwnZipline.cs`) | Our route **YES**; native route **NO** | Yes; 4 rides (runs 122, 124, team-reported) | Boarding rare; detach unconfirmed |
| Unstick | `0x80e700`, `0x86f910`, teleport | not reachable; `OwnUnstick` | Our route **YES** | Yes; 259-408 recoveries per run | Stage effectiveness not tallied |

The current wiring (REPLICA_CONTROL, run 183) is **DRIFT** for every row: Valve's brain is on and is the caller of every Valve routine above.

## 5. Diagram

![Our engine calling Valve's movement execution code, with Valve's brain boxed off; edges labelled proven, supported, assumed or unknown](../diagrams/g-brain-off-movement.svg)

Green edges are proven in runs 107-134. Blue edges are supported by source or decode. The orange dashed edge is assumed. Two facts in the diagram are proven but unexplained: the brain entity's think ran with the flag off, and on failure it chose `MOVE_WITHOUT_GOAL` despite the gate. The dotted red edge is the open question that matters most: whether that coast reached our usercmds.

## 6. What this means for the architecture

1. **The AI-off wiring of runs 107-134 is close to the target.** With the flag off, our engine made every decision, and Valve's execution code did the path planning, path following, traversal Mantle and the physics. Valve's stuck recovery, aim, fire, combat chooser and Director were off. **DEMONSTRATED** for the flag and the outcome; **SUPPORTED** for what stopped.
2. **One leak is shown at runtime.** When a `MoveTo` or `Stop` ends FORCED_GO by failure, Valve's brain chooses `SCHED_MOVE_WITHOUT_GOAL`, whose direction is the pawn's velocity or away from the enemy. With the flag off it was 2.7 to 12.7% of schedule samples. **DEMONSTRATED.** Whether it reached the usercmd is **UNKNOWN**, and one offline join settles it (3.2). Three remedies, all in our code: (a) accept ApplyMovement output only while the brain reads `SCHED_FORCED_GO`; (b) re-issue `MoveTo` whenever it does not and the goal is beyond arrival; (c) veto any brain pick other than IDLE through Deadworks `OnNpcSelectSchedule`, if that hook sees the failed-schedule path (**UNKNOWN**; the hook is unused and untested for hero brains).
3. **The brain's scheduler is used as a container, not as a decider.** `MoveTo` installs FORCED_GO directly and bypasses SelectSchedule. **SUPPORTED.** The brain's think must still run for the path task. A fully brain-free route exists in code (`Nav.FindPath`, `NavPathFollower`, our encoder) and ran with the flag off only in the run 7 series, where bots stood still for most of the run for mixed reasons. Replacing Valve's navigator is therefore a choice, not a requirement.
4. **Everything since run 162 is drift.** REPLICA_CONTROL runs the same Valve routines with the brain as their caller. The brain-free route for each piece is the AI-off wiring above plus our own unstick, zipline and climb code, all of which still exist in the source at 3f7f431 (`LeashingNativeController.cs:532-612`).

## 7. Corrections to earlier documents

| Earlier statement | Correction |
|---|---|
| `docs/chapters/03_interfaces-and-interop.md` row for `ApplyMovement`: "AI-off brain probe mode only (`FirstBot/FirstBot.cs:294`)" | It is also the locomotion source of the AI-off leash path, `LeashingNativeController.cs:591`, used in runs 7 and 107-134. SUPPORTED. |
| `docs/chapters/06_control-and-observability.md` D.3 item 2: native schedule in runs 107-134 "SUPPORTED only ... no native schedule was read" | Two readbacks exist in every B run (`N5_ZIPLINE_NATIVE`, `N5_HOLD_DELIVERY`). They show FORCED_GO, BOT_IDLE and MOVE_WITHOUT_GOAL, and no PUSH_LANE, ATTACK or other ladder schedule. DEMONSTRATED. |
| Deadworks comment, `NativeBot.cpp:62-67`: UpdateMovement presses "the jump" | The bit is Mantle (bit 48), not Jump. SUPPORTED (`03.23` research). |
| n1 ruling, 04:17 (`2026.11.28-03.55_user-thinking_ci-option-b-homebrew-brain-mvp.md:91`): the native mover "handles jump, mantle and stuck physics" with the AI off | With the AI off, Valve's stuck recovery does not run, and Mantle was stripped by our composition until run 118. SUPPORTED (decode, source). |
| Mail, 04:16 and 04:26: "schedules need the AI on"; SetSchedule "is useless with the AI off" | The scheduler runs with the flag off (FORCED_GO tasks run; schedule transitions observed). Only the ordinary re-selection is pinned to IDLE. DEMONSTRATED. `SetSchedule` itself was never run with the AI off. UNKNOWN. |
| n6 mail, run 107 "the first AI-off run" | Runs 1-4 and the run 7 series also ran with the AI off. |

## 8. Open questions, ranked by the decision they change

| # | Question | Why it matters | Cheapest settlement |
|---|---|---|---|
| 1 | Did Valve-chosen `MOVE_WITHOUT_GOAL` axes reach our usercmds? | Decides whether the AI-off wiring leaks brain-chosen movement | Offline join of `N5_DIRECTION_COMMAND` and `N5_ZIPLINE_NATIVE`, runs 109 and 133 |
| 2 | Does the 6883 failed-schedule selector (`+0xc50`) test the gate, and does `OnNpcSelectSchedule` see it? | Decides whether the leak can be closed natively or must be filtered | Static read on 6883 (n8); one smoke run logging hook calls for hero brains |
| 3 | Do ChooseEnemy and condition gathering run with the flag off? | Only matters if MWG output is kept (its fallback direction is "away from enemy") | Read the brain's enemy handle in one AI-off smoke run |
| 4 | Was the FORCED_GO path built, and when is it re-planned? | Needed to copy or replace the navigator | Log path serial and waypoint count after `MoveTo` in one AI-off smoke run |
| 5 | Can the input hold work without `brain.Stop`? | Removes the second trigger of re-selection | One AI-off smoke run with Stop disabled |
| 6 | Do zipline mount, ride and Mantle dismount work from our usercmd on demand? | Boarding was too rare to judge | Scripted single-bot board at a known node |
