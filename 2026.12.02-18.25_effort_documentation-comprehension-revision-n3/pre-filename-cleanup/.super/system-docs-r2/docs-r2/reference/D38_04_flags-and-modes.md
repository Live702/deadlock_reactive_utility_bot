**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-12.41
**Updated:** 2026.11.30-12.41
**Purpose:** Every environment variable and configuration switch the FirstBot source at 3f7f431 reads, with default, read site, effect and operating mode.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: docs agent E for n1
RM.prov.grounding: scripted scan of every GetEnvironmentVariable and EnvFloat call in FirstBot/ and src/ of the frozen source 3f7f431 (tests and *Checks excluded); FirstBot/FirstBot.csproj; FirstBot/ConfigReceipt.cs; src/Utility/ValveReplica/ReplicaBypassEnv.cs; run 183 N5_CONFIG_RECEIPT (bot/logs/run183-CONTROL-6v6-3f7f431-6883-1x-evidence-completions.jsonl)
```

# Flags and modes reference

All paths are relative to the frozen source tree `.super/source-3f7f431`. Line numbers are those of the read site. The companion chapter [06 Control and observability](../chapters/D31_06_control-and-observability.md) explains what each operating mode does to authority; this file is the lookup table.

## How switches are read

1. **Environment only.** No config file, command line or ConVar selects a mode. Every behaviour switch is a process environment variable read with `Environment.GetEnvironmentVariable`. Two float values go through the local wrapper `EnvFloat` (`FirstBot/LeashingNativeController.BAim.cs:18`). `ReplicaBypassEnv` takes the reader as a function argument (`src/Utility/ValveReplica/ReplicaBypassEnv.cs:16-23`). The scan found 216 distinct names: 214 `N5_*`/`N4_*`/`N7_*` names plus `REPLICA_DISABLE_BUY` and `REPLICA_DISABLE_ABILITIES`.
2. **Read once.** Almost all reads are `static readonly` fields, evaluated once per process. Changing a variable needs a server restart. A few reads are per call (for example `N5_LEASHING_SLICE` in `FirstBot/FirstBot.cs:95`, `N5_RUN_SECONDS` in `FirstBot/FirstBot.cs:377`), but nothing in the source sets them at runtime.
3. **Exact match.** 195 of the 242 read sites test `=="1"`. Any other value, including `true` or `yes`, is OFF. The inverted reads are listed with their own default.
4. **Receipt.** At plugin load `ConfigReceipt` prints build tip, every `N5_*` value present, and the in-process values of the CONTROL and replica switches (`FirstBot/ConfigReceipt.cs:13-31`). It does not list `N7_*` or `REPLICA_DISABLE_*` names in `allN5`; their effect shows in `inProcess.replicaControl` and `inProcess.replicaDisable`. The server console truncates the line at about 1,960 characters; the full receipt is in the evidence journal (`*-evidence-completions.jsonl`).
5. **Stale launcher keys.** The run 183 launcher set 13 `N5_*` names that 3f7f431 never reads: `N5_028_TROOPER`, `N5_BOUNDARY_CAPTURE`, `N5_ENDING_WAVE_PUSH`, `N5_LEASH_RUN_ID`, `N5_LEASH_TWELVE`, `N5_NATIVE_LANE_MARKERS`, `N5_NATIVE_MOVEMENT_CAPTURE`, `N5_PROTO`, `N5_RETREAT_LEG_SNAP`, `N5_TOWER_WAVE_PRESSURE`, `N5_TRADE_EXPOSURE_DISCOUNT`, `N5_TWELVE_BIRTHS_APPROVED`, `N5_TWELVE_VALIDATE_ONLY`. A receipt showing one of these as `1` says nothing about behaviour.

## Non-environment switches

| Switch | Kind | Where | Effect |
|---|---|---|---|
| `NativePurchasePatch=true` | MSBuild property, defines `N5_NATIVE_PURCHASE_PATCH` | `FirstBot/FirstBot.csproj:7` | Compiles `OnNativePurchase` / `OnNativePurchaseCompleted` (`FirstBot/PurchasePortIntegration.Patched.cs`, `FirstBot/LeashingNativeController.Purchases.NativeHook.cs`). Needs a patched Deadworks framework. Without it `PatchedApi=false` and `N5_NATIVE_PURCHASE_HOOK` can never take effect (`FirstBot/PurchasePortIntegration.cs:11-16`). |
| Persona JSON | Embedded resource | `FirstBot/FirstBot.csproj:12`, `config/personas/leash-aggressive.json`, `leash-cautious.json` | Target weights, utility profile, health, danger, position-net, hot-stove and motor profile per leash actor (`FirstBot/LeashingNativeController.cs:104-118`). Chosen by `N5_LEASH_TEAM2_PERSONA` / `N5_LEASH_TEAM3_PERSONA`. |
| Map and geometry JSON | Embedded resources | `FirstBot/FirstBot.csproj:13-20` | Lane geometry, ground fixture pins, movement proposal, hero weights, weak camps, native prices. Data, not switches. |
| `probe_bots both/path/brain` | Server console command | `FirstBot/FirstBot.cs:81-88` | Manual start of the same `TryAdd` path the autostart uses. |
| `probe_clear` | Server console command | `FirstBot/FirstBot.cs:505-526` | Kicks owned bots and restores the previous AI flag (or LeashAiGuard's saved cvars). |
| ConVar writes | Runtime, by our code | `FirstBot/LeashAiGuard.cs:31,55` | Only under `N5_LEASH_NATIVE_AIM=1`: `citadel_solo_bot_match=0`, `citadel_bot_brain_stop_shooting_los_time=0`, restored at cleanup. No other ConVar is written. Launch scripts set no bot-brain ConVar (`scripts/runtime-run.py` sets only recording/upload ConVars). |
| `Bots.SetAiEnabled` | Runtime, by our code | `FirstBot/FirstBot.cs:127,200,522`, `FirstBot/FirstBot.LeashingFixture.cs:69`, `FirstBot/FirstBot.ObserveFixture.cs:71`, `FirstBot/LeashAiGuard.cs:32,35,54` | Global native-AI flag. Set by the fixture, not by an environment variable directly; the fixture chosen decides the value (see the mode table). |
| `config/run*-additional-environment.json` | Launcher input files | `config/` | Per-run environment overlays used by the launcher; the plugin does not read them. |

## Operating modes

The modes are combinations of switches, not a single enum. The table gives the minimal combination; [chapter 06](../chapters/D31_06_control-and-observability.md#c-decision-authority-by-mode) gives the authority matrix for each.

| Mode | Required switches | Native AI flag | Owned bots | Runs (from run environment receipts) |
|---|---|---|---|---|
| Valve-only baseline / observe | `N5_OBSERVE_FIXTURE=1` (or no fixture at all) | ON (one `SetAiEnabled(true)` if off) | none | REF series 139-166 (139-142 by run name only; receipts from 143) |
| Observe + shadow replica | add `N5_NATIVE_BRAIN_OBSERVE=1`, `N5_VALVE_REPLICA=1` | ON | none | 146-166 |
| Leash, native AI OFF | `N5_LEASHING_SLICE=1`, `N5_LEASH_NATIVE_AIM` unset or not `1`, personas, trace file | OFF (`SetAiEnabled(false)`) | 6 or 12 | 7 series, 107-134 |
| Leash, native AI ON ("hybrid") | `N5_LEASHING_SLICE=1`, `N5_LEASH_NATIVE_AIM=1`, executors | ON | 6 or 12 | 5, 8-106 |
| REPLICA_CONTROL | leash + native aim + `N5_VALVE_REPLICA=1` + `N7_VALVE_PICK_LOS=1` + `N5_REPLICA_CONTROL=1` + trace file; team 2 executor unset or `delegation`; no bypass key | ON | 6 team-2 seats owned; 6 team-3 seats native | applied in 168, 170, 172-177, 179, 180, 182, 183; requested but not seated in 162-167 |
| Legacy lane fixture | `N5_LANE_AUTOSTART=1` without leash | OFF | 3 | early (run 6 era) |
| Movement probe | `N5_PROBE_AUTOSTART=1` alone, or `probe_bots` | OFF | 1-2 | early probes |

Exclusivity rules in source: the observe fixture refuses to run with leash, lane or probe fixtures (`FirstBot/FirstBot.ObserveFixture.cs:78-80`) and `TryAdd` refuses owned fixtures under observe (`FirstBot/FirstBot.cs:94`). The leash fixture takes precedence over the lane fixture (`FirstBot/FirstBot.cs:95-96`). REPLICA_CONTROL refuses to seat when any of `N5_RUNE_PLATFORM_ACCESS`, `N5_URN`, `N5_HOLD_DELIVERY`, `N5_PHASE_ZIPLINE` is `1` (`src/Utility/ValveReplica/ReplicaBypassEnv.cs:8-14`), and implies the leash autostart (`FirstBot/FirstBot.cs:405`).

Run-to-mode mapping is SUPPORTED by the per-run `*-native-effective-environment.json` files (runs up to 134) and by the `N5_CONFIG_RECEIPT` lines (runs 143-183) in `bot/logs`. Seating for CONTROL runs is DEMONSTRATED by `N5_REPLICA_CONTROL_SEATED delegation=6 expected=6` in each listed run's server log; run 167 logged `N5_REPLICA_CONTROL_SKIPPED`, runs 169 and 181 have no receipt in the server log.

## Switch tables

"Read at" lists up to three read sites. "Effect" is taken from the code at the read site; where the source has no comment, the effect is named by the symbol the value is stored in, and is not otherwise verified here. Leash flags marked "AI-on path" are read only inside `ApplyNativeAim` (`FirstBot/LeashingNativeController.NativeAim.cs:95-266`); "AI-off path" flags only inside the non-native branch of `Apply` (`FirstBot/LeashingNativeController.cs:502-632`).

## A. Mode selectors and fixtures

Mode: fixture selection. 15 switches.

| Name | Default | Read at | Effect |
|---|---|---|---|
| `N5_LEASHING_SLICE` | unset = OFF (only `1` enables) | `FirstBot/FirstBot.ObserveFixture.cs:78`<br>`FirstBot/FirstBot.cs:95`<br>`FirstBot/LeashingNativeController.cs:26` | Master switch of the leash fixture: `TryAdd` builds the 6- or 12-seat leash roster and `LeashingNativeController` registers actors and runs the utility policy. |
| `N5_LEASH_NATIVE_AIM` | unset = OFF (only `1` enables) | `FirstBot/LeashAiGuard.cs:8` | Chooses AI-ON ("native aim", hybrid) versus AI-OFF leash. `1`: `LeashAiGuard` calls `Bots.SetAiEnabled(true)`, sets `citadel_solo_bot_match=0`, `citadel_bot_brain_stop_shooting_los_time=0`, requires movement/attack cvars at defaults; Valve aims and fires. Unset: fixture calls `SetAiEnabled(false)`; guard requires AI byte and solo both false or quits the server. |
| `N5_LEASH_TEAM2_EXECUTOR` | `ours` (team 2); under CONTROL unset = `delegation` | `FirstBot/ConfigReceipt.cs:24`<br>`FirstBot/LeashingNativeController.cs:138`<br>`FirstBot/ReplicaControl.cs:230` | Movement executor for team 2: `ours` (our path, axes on native command), `valve` (`brain.MoveTo` goal), `delegation` (`GoalDelegationAdapter`). Delegation throws unless `N5_LEASH_NATIVE_AIM=1`. |
| `N5_LEASH_TEAM3_EXECUTOR` | `valve` | `FirstBot/LeashingNativeController.cs:138` | Movement executor for team 3, same values. Ignored for team 3 under CONTROL (team 3 is unregistered native). |
| `N5_LEASH_TEAM2_PERSONA` | none: REQUIRED (`leash-aggressive` or `leash-cautious`), else throw | `FirstBot/Decision/Fixtures/LeashingFixture.cs:35` | Embedded persona JSON for team 2 (weights, motor profile, health/danger profiles). |
| `N5_LEASH_TEAM3_PERSONA` | none: REQUIRED (`leash-aggressive` or `leash-cautious`), else throw | `FirstBot/Decision/Fixtures/LeashingFixture.cs:35` | Embedded persona JSON for team 3. |
| `N5_M1_SIX_V_SIX` | unset = OFF (only `1` enables) | `FirstBot/Decision/Fixtures/LeashingFixture.cs:32` | Leash roster becomes 12 seats (two per lane per team) instead of 6; scheduler budget 12. |
| `N5_PROBE_AUTOSTART` | unset = OFF (GuardianNavProbe treats unset as not `0`) | `FirstBot/FirstBot.ObserveFixture.cs:78`<br>`FirstBot/FirstBot.cs:405`<br>`FirstBot/FirstBot.cs:72` (+1) | Autostarts `TryAdd("both")` every 5 s up to 12 attempts. Without leash/lane flags this is the movement probe (AI off). REPLICA_CONTROL with leash also autostarts. |
| `N5_PROBE_LONG_ROUTE` | unset = OFF (only `1` enables) | `FirstBot/FirstBot.cs:104` | Movement probe picks 1800-3000 u routes with a turn or height change. |
| `N5_LANE_AUTOSTART` | unset = OFF | `FirstBot/FirstBot.ObserveFixture.cs:78`<br>`FirstBot/FirstBot.cs:96`<br>`FirstBot/LaningController.cs:534` | Legacy lane fixture (3 Infernus on lanes 1/4/6, AI off, `LaningController`/`CombatController` own `Bots.SetMoveInput`). Leash flag takes precedence. |
| `N5_OBSERVE_FIXTURE` | unset = OFF (only `1` enables) | `FirstBot/FirstBot.ObserveFixture.cs:18` | Observe fixture: adds 6v6 unowned bots, lane only, one `SetAiEnabled(true)`; refuses owned fixtures; probe/lane/leash `TryAdd` refused. |
| `N5_OBSERVE_FIXTURE_SEATS` | unset = full 12 seats (parser `ObserveFixtureSeats.Select`) | `FirstBot/FirstBot.ObserveFixture.cs:90` | Observe seat count 0/1/2/12. |
| `N5_OBSERVE_FIXTURE_LANE` | unset = none (used for 1-2 seats) | `FirstBot/FirstBot.ObserveFixture.cs:90` | Lane for 1- or 2-seat observe runs. |
| `N5_RUN_SECONDS` | unset = no bounded quit; values < 10 ignored | `FirstBot/FirstBot.cs:377` | Bounded run: after N seconds (or native game end with 12 seats) drains evidence and issues `quit`. |
| `N5_LEASH_TRACE_FILE` | none: REQUIRED when a leash actor registers (throws) | `FirstBot/LeashingNativeController.cs:136`<br>`FirstBot/ReplicaControl.cs:230` | Binary decision-trace path; also a REPLICA_CONTROL launch precondition. |

## B. Observe, shadow and REPLICA_CONTROL

Mode: observe / shadow / CONTROL. 19 switches.

| Name | Default | Read at | Effect |
|---|---|---|---|
| `N5_NATIVE_BRAIN_OBSERVE` | unset = OFF (only `1` enables) | `FirstBot/NativeBrainObserver.cs:19` | Per-bot read-only rows of Valve schedule, task, `m_hEnemy`, offset fields; hosts replica shadow when `N5_VALVE_REPLICA=1`. |
| `N5_NATIVE_OBSERVE_EXTRA` | unset = OFF (only `1` enables) | `FirstBot/NativeObserveExtras.cs:49` | Extra observe-only native reads in the observer rows. |
| `N5_VALVE_REPLICA` | unset = OFF (only `1` enables) | `FirstBot/ValveReplicaFlag.cs:7` | Turns on the replica of Valve's brain in SHADOW (log only). Prerequisite of REPLICA_CONTROL. |
| `N5_VALVE_REPLICA_EXACT_INPUTS` | unset = OFF (only `1` enables) | `FirstBot/ValveReplicaFlag.cs:9` | Replica uses Valve's captured values as inputs (EXACT). REPLICA_CONTROL refuses to run with it. |
| `N5_VALVE_REPLICA_CAPTURED_STAND` | unset = OFF (only `1` enables) | `FirstBot/ValveReplicaFlag.cs:11` | Replica stand input = Valve's captured +0x1714 goal. REPLICA_CONTROL refuses to run with it. |
| `N5_VALVE_REPLICA_NATIVE_FRONT_DROP` | unset = OFF (only `1` enables) | `FirstBot/ValveReplicaFlag.cs:13` | `NativeFrontDrop`: N5_VALVE_REPLICA_NATIVE_FRONT_DROP : the lane front is dropped to the floor as native does (z+128, trace from z+8 down 2000, a miss keeps the raised point) instead of tak... |
| `N5_VALVE_REPLICA_FRONT_DROP_UP_TRACE` | unset = OFF (only `1` enables) | `FirstBot/ValveReplicaFlag.cs:15` | `FrontDropUpTrace`: the native drop also traces UP 2000 and keeps the nearer hit. Needs NativeFrontDrop. Default OFF |
| `N7_VALVE_PICK_LOS` | unset = OFF (only `1` enables) | `FirstBot/NativePickLos.cs:19` | Replica's own LOS probe for enemy ranking (`NativePickLos`). REQUIRED by REPLICA_CONTROL. |
| `N7_VALVE_EXACT_LANE_PATHS` | unset = OFF (only `1` enables) | `FirstBot/NativeBrainObserver.cs:20` | Observer uses exact native lane path table for the replica. |
| `N4_SAMPLER_IDENTITY_CHECK` | unset = OFF (only `1` enables) | `FirstBot/NativeBrainObserver.cs:534` | `IdentityCheck`: N4_SAMPLER_IDENTITY_CHECK=1 (default OFF) also builds the OLD list (HostTroopers over the full TroopersAt census) every frame and compares it element by element with the ... |
| `N5_REPLICA_CONTROL` | unset = OFF (only `1` enables) | `FirstBot/ReplicaControl.cs:14` | Requests REPLICA_CONTROL: replica schedule/goal/enemy replace the utility for team-2 Delegation actors. Enabled only if `N5_VALVE_REPLICA=1`, `N7_VALVE_PICK_LOS=1`, and neither EXACT_INPUTS nor CAPTURED_STAND; the fixture further refuses unless leash, native aim, Delegation and a trace path are set and no bypass key is `1`. |
| `N5_REPLICA_ARRIVE_RELEASE` | unset = OFF (only `1` enables) | `FirstBot/ReplicaControl.cs:23` | `ArriveRelease`: The flags below are each default OFF, need control Enabled, and change one declared behaviour (none mirrors a Valve behaviour; each is a host choice). N5_REPLICA_ARRIVE_R... |
| `N5_REPLICA_ARRIVAL_COMPLETES` | unset = OFF (only `1` enables) | `FirstBot/ReplicaControl.cs:26` | `ArrivalCompletes`: N5_REPLICA_ARRIVAL_COMPLETES : the adapter's Arrived completes the replica's Move (and the remaining tasks of a two-task schedule such as PUSH_LANE), so OUR ladder resele... |
| `N5_REPLICA_WORKING_LANE` | unset = OFF (only `1` enables) | `FirstBot/ReplicaControl.cs:29` | `NativeLaneInput`: N5_REPLICA_WORKING_LANE : the stand's lane input is the observer's already-read, plausibility-checked working lane (the |
| `N5_REPLICA_YIELD_ENDS` | unset = OFF (only `1` enables) | `FirstBot/ReplicaControl.cs:31` | `YieldEnds`: N5_REPLICA_YIELD_ENDS : a Yield that has run its wait ends its whole (possibly multi-task) schedule, so the ladder reselects. See ValveScheduler.HostCompleteEndsSchedule |
| `N5_REPLICA_ASSUMED20_ZIPLINE` | unset = OFF (only `1` enables) | `FirstBot/ReplicaControl.cs:33` | `Assumed20Zipline`: n1 178 (1): the Assumed20 retreat keeps the zipline upgrade (no RETREAT_WALK/ZiplineUsable interrupt loop). Default OFF |
| `N5_REPLICA_GOAL_NAV_SNAP` | unset = OFF (only `1` enables) | `FirstBot/ReplicaControl.cs:36` | `GoalNavSnap`: N5_REPLICA_GOAL_NAV_SNAP, DIAGNOSTIC : snaps only the goal handed to RequestValveMove with the nav query FirstBot already uses (Nav.GetNearestPoint, 500 u, hull 0). Not a... |
| `REPLICA_DISABLE_BUY` | unset = OFF (only `1` enables) | `FirstBot/ReplicaControl.cs:43` | Turns OFF OUR purchase code (`N5_BUY`, `N5_BUY_INTERCEPT` forced off). Does NOT stop Valve's native buying (source comment `ReplicaControl.cs:38-40`). |
| `REPLICA_DISABLE_ABILITIES` | unset = OFF (only `1` enables) | `FirstBot/ReplicaControl.cs:44` | Turns OFF OUR ability code (`N5_ABILITY_PORT`, `N5_UTILITY_ABILITY_INTENT`, `N5_HOT_STOVE_DPS_RELEASE`, level-up). Does NOT stop Valve's native casts. |

## C. Native-interaction levers (aim, fire, buttons, movement seams, abilities, purchases)

Mode: leash (see effect for AI-on / AI-off path). 41 switches.

| Name | Default | Read at | Effect |
|---|---|---|---|
| `N5_B_AIM` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.BAim.cs:17` | AI-off path only: Valve-style aim model (`ValveAimMotor`) replaces the coupled motor's view and fire readiness. |
| `N5_B_AIM_ERROR_DEG` | 3 (degrees) | `FirstBot/LeashingNativeController.BAim.cs:20` | Head chance and shot error are unauthored Valve difficulty values ; overridable without a rebuild |
| `N5_B_AIM_HEAD` | 0 (head chance) | `FirstBot/LeashingNativeController.BAim.cs:20` | Head chance and shot error are unauthored Valve difficulty values ; overridable without a rebuild |
| `N5_B_FIRE_ON_TARGET` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.BAim.cs:10` | AI-off B-aim: fire only when the view ray is within the target radius. |
| `N5_OWN_RELOAD` | unset = OFF; B-aim owns reload unless `1` | `FirstBot/LeashingNativeController.BAim.cs:22`<br>`FirstBot/LeashingNativeController.OwnReload.cs:9` | Our reload policy presses Reload; otherwise B-aim path owns reload. |
| `N5_FIRE_SIGHT_REUSE` | unset = OFF (only `1` enables) | `FirstBot/LeashFiringAuthority.cs:14` | Enables `FireSightReuseEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_FIRE_THROUGH_ENEMY` | unset = OFF (only `1` enables) | `FirstBot/LeashFiringAuthority.cs:15` | Enables `FireThroughEnemyEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_ABILITY_PORT` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.AbilityPort.cs:9` | AI-on path: utility ability intent is pressed through the pre-AbilityThink button seam and Valve's own ability presses are BLOCKED for that bot. Forced off by `REPLICA_DISABLE_ABILITIES`. |
| `N5_ABILITY_LEVELUP` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.AbilityLevelUp.cs:13` | AI-on path: our level-up via input route (free-cursor + ability buttons); source says unproven live. |
| `N5_UTILITY_ABILITY_INTENT` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.SustainedFire.cs:27` | Ability use gated by utility opportunity. Forced off by `REPLICA_DISABLE_ABILITIES`. |
| `N5_HOT_STOVE_DPS_RELEASE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.HotStove.cs:11` | Hot-stove DPS release. Forced off by `REPLICA_DISABLE_ABILITIES`. |
| `N5_BUY` | unset = OFF (only `1` enables) | `FirstBot/PurchasePortIntegration.cs:9` | Our purchase planner offers BuyNextItem; issues `buyitem` via `ExecuteCommandAsPlayer` only if `buyitem` is a registered ConCommand. Forced off by `REPLICA_DISABLE_BUY`. |
| `N5_BUY_CLIENT_COMMAND` | unset = OFF (only `1` enables) | `FirstBot/PurchasePortIntegration.cs:22` | With `N5_BUY=1`: issues `buyitem` as a CLIENT command (`Server.ClientCommand`) when not registered. |
| `N5_BUY_INTERCEPT` | unset = OFF (only `1` enables) | `FirstBot/PurchasePortIntegration.cs:8` | Arms the native purchase intercept policy (needs patched framework). |
| `N5_NATIVE_PURCHASE_HOOK` | unset = OFF (only `1` enables) | `FirstBot/PurchasePortIntegration.cs:16` | With `N5_BUY_INTERCEPT=1` AND build define `N5_NATIVE_PURCHASE_PATCH`: `OnNativePurchase` can Block or substitute Valve's purchase for registered actors. |
| `N5_DELEGATION_HOLD_EXPERIMENT` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Delegation.cs:15` | Delegation hold issues `brain.SetSchedule("SCHED_BOT_IDLE")` (finite idle experiment). |
| `N5_OWN_ARRIVAL_INHIBIT` | unset = OFF | `FirstBot/FirstBot.cs:69`<br>`FirstBot/LeashingNativeController.NativeAim.cs:94` | AI-on, ours executor: stop translation on arrival; enables the stop seam. |
| `N5_OWN_NULL_LEG_DELEGATION` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.NullLegDelegation.cs:10` | AI-on, ours executor: when our route has no short leg, hand that move to `brain.MoveTo`. |
| `N5_HOLD_DELIVERY` | unset = OFF | `FirstBot/FirstBot.cs:69`<br>`FirstBot/LeashingNativeController.HoldDelivery.cs:11` | Hold frames zero our translation; enables stop seam. REPLICA_CONTROL refuses it (bypass key). |
| `N5_HOLD_MANTLE_BLOCK` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.HoldMantleBlock.cs:11` | Blocks the Mantle bit at the AbilityAttempt seam during our Hold (ours executor, inhibit on). |
| `N5_HOLD_RETASK_W1` | unset = OFF | `FirstBot/FirstBot.cs:69`<br>`FirstBot/LeashingNativeController.HoldDelivery.cs:13` | Enables `w1` (no source comment at the read site; behaviour named by symbol). |
| `N5_HOLD_PROGRESS` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.HoldProgress.cs:8` | Enables `HoldProgressEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_HOLD_PROGRESS_RECOVERY` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.HoldProgress.cs:9` | Enables `HoldProgressRecoveryEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_OWN_ZIPLINE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.OwnZipline.cs:21` | With `N5_PHASE_ZIPLINE=1`: our own zipline trip and ride command on the AI-off path. |
| `N5_OWN_ZIPLINE_LANING` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.OwnZipline.cs:26` | `OwnZiplineLaningEnabled`: N5_OWN_ZIPLINE_LANING=1: our trip may also be offered in LANING, for the long legs of LanePresence (back to our wave), Buy (to and from the shop) and RetreatHeal (home), ... |
| `N5_PHASE_ZIPLINE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.OwnZipline.cs:21`<br>`FirstBot/LeashingNativeController.ZiplineTravel.cs:17`<br>`FirstBot/LeashingNativeController.ZiplineWitness.cs:44` | Zipline travel option; native zipline schedule via `SetSchedule` unless own zipline. REPLICA_CONTROL refuses it (bypass key). |
| `N5_ZIPLINE_FRONT_SAFE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.ZiplineTravel.cs:25` | Enables `ZiplineFrontSafeEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_ZIPLINE_NATIVE_RIDE_GUARD` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.ZiplineTravel.cs:26` | Enables `ZiplineNativeRideGuardEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_ZIPLINE_NAV_GROUND` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.ZiplineTravel.cs:20` | Enables `ZiplineNavGroundEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_ZIPLINE_OPENING_FRONT` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.ZiplineTravel.cs:23` | `ZiplineOpeningFrontEnabled`: n1 08:4x ruling : before the first wave meets (game clock under 90 s, or our front still unknown) the lane's zipline-safety front is our own Guardian, so the base-to-lane... |
| `N5_ZIPLINE_TRIP_HOLD` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.ZiplineTravel.cs:18` | Enables `ZiplineTripHoldEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_PLINTH_CLIMB` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.PlinthClimb.cs:14` | Enables `PlinthClimbEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_PLINTH_DASH_CLIMB` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.PlinthClimb.cs:17` | `PlinthDashClimbEnabled`: R2b : dash-jump + air jump + mantle over the ~250 u plinth edge when no ramp route works. N5_PLINTH_DASH_CLIMB=1 (needs N5_PLINTH_CLIMB=1). Movement inputs only: dash (In... |
| `N5_OWN_UNSTICK` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.OwnUnstick.cs:14` | Enables `OwnUnstickEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_URN` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Urn.cs:18` | Urn activity; Valve's native idol schedule owns locomotion while active. REPLICA_CONTROL refuses it. |
| `N5_RUNE_PLATFORM_ACCESS` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.RunePlatform.cs:14` | Rune platform climb owned by native climb physics. REPLICA_CONTROL refuses it. |
| `N5_RUNE_TRUE_HOLD` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.RunePlatform.cs:13` | Enables `RuneTrueHoldEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_VALVE_ROUTE_GUARD` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.ValveRouteGuard.cs:11` | Valve-executor route guard: detours and suppresses repeated stall reissues. |
| `N5_CURSE_WAVE_EMERGENCY` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.CurseWave.cs:14` | Curse wave escape preempts every objective (`MoveTo` exit). Suppressed under REPLICA_CONTROL. |
| `N5_TOWER_AGGRO_ESCAPE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.TowerAggro.cs:10` | Instant step-out of tower fire (`MoveTo` exit). Suppressed under REPLICA_CONTROL. |
| `N5_STAND_SNAP_3D` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.SustainedFire.cs:174` | `StandSnap3DEnabled`: SnappedStandOutsideNativeDamageRange 28) or the Guardian height gate (StandBelowGuardianHeight 23). When the first snap fails, try bounded alternates: at the TOWER's heig... |

## D. Utility-policy features (leash persona/utility mode)

Mode: leash utility. 109 switches.

| Name | Default | Read at | Effect |
|---|---|---|---|
| `N5_ANTI_OSCILLATION` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.AntiOscillation.cs:10` | Enables `AntiOscillationEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_BASE_ASSAULT_ORDER` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.BaseAssault.cs:17` | Enables `BaseAssaultOrderEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_BASE_PEEL_HOLD` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.BaseUnderAttack.cs:23` | `PeelHoldEnabled`: N5_BASE_PEEL_HOLD : one held target per team episode, always offered, and lifted above every option except Survive at 1/8 and the instant safety exits (hot stove, structu... |
| `N5_BASE_UNDER_ATTACK` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.BaseUnderAttack.cs:16` | Enables `BaseUnderAttackEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_CAMP_APPROACH` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Camps.cs:17` | Enables `CampApproachEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_CAMP_APPROACH_COMMIT` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Camps.cs:32` | Enables `CampApproachCommitEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_CAMP_APPROACH_GUARD` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Camps.cs:19` | `CampApproachGuardEnabled`: n2 J14: no-progress abandon (6 s / 300 u, 30 s backoff) and a 2,500 u public-approach cap outside LANING |
| `N5_CAMP_APPROACH_NO_HOLD` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.CampNoHold.cs:13` | Enables `CampApproachNoHoldEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_CAMP_INSPECT_SWEEP` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Camps.cs:24` | `CampInspectSweepEnabled`: signal, and it gets the same 2 s selector grace as a committed farming camp. Default OFF. J14 under B : at the inspection point, face each authored spawn slot in turn (bo... |
| `N5_CAMP_ONE_VALUE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Camps.cs:34` | `CampOneValueEnabled`: F-b : the camp's income in the one value unit; needs N5_ONE_VALUE_UNIT. Default OFF |
| `N5_CAMP_VISIBLE_ATTACK` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Camps.cs:16` | Enables `CampVisibleAttackEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_CHASE_FLEEING` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.KillConfirmChase.cs:76` | Enables `ChaseFleeingEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_CHASE_LAST_SEEN` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.KillConfirmChase.cs:19` | Enables `ChaseLastSeenEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_CHASE_PURSUE_RETREAT` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.KillConfirmChase.cs:75` | Enables `ChasePursueRetreatEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_CHASE_TEAM_SIGHT` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.KillConfirmChase.cs:16` | Enables `ChaseTeamSightEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_CHOOSER_PRIORITY` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.ChooserPriority.cs:14` | Enables `ChooserPriorityEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_CURSE_SHRINE_TARGET` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.CurseWave.cs:25` | `CurseShrineTargetEnabled`: N5_CURSE_SHRINE_TARGET : the wave's centre is likely the Patron's networked m_vShrineAttackTargetPos (radius 79-472 u, height 400). When it reads finite and non-zero it i... |
| `N5_DANGER_OPTION_SPECIFIC` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.LaningPlay.cs:16` | Enables `DangerOptionSpecificEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_DANGER_REAL_THREAT` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.cs:25` | `DangerRealThreatEnabled`: n4: E escape credit scaled to real threat . Default OFF; OFF keeps the reviewed E credit |
| `N5_ENDING_BASE_ROUTE_LANE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.EndingTuning.cs:16` | Enables `EndingBaseRouteLaneEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_ENDING_CONTENT` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Ending.cs:13`<br>`FirstBot/NativeEndingObservation.cs:9` | Enables `EndingContentEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_ENDING_FINISH` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.EndingFinish.cs:7` | Enables `EndingFinishEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_ENDING_NARROW` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.BaseAssault.cs:310` | `EndingNarrowEnabled`: N5_ENDING_NARROW : phases may narrow options. In ENDING, while a base structure is attackable (a BaseAttack plan is offered on this plan), jungle camps, other waves and s... |
| `N5_ENDING_PER_SIDE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.PhaseGate.cs:190` | `EndingPerSideEnabled`: J20 per-side ENDING , default OFF. Public structure state per side and lane: a Walker death (public), and a T3 (base guardian) destroyed or SEEN at half HP or lower (Visi... |
| `N5_ENDING_STRUCTURE_VALUE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.BaseAssault.cs:306` | Enables `EndingStructureValueEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_ENDING_SUPPORT` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.EndingTuning.cs:17` | Enables `EndingSupportEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_ENDING_TUNING` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.EndingTuning.cs:15` | Enables `EndingTuningEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_ENDING_WAVE_ESCORT` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.BaseAssault.cs:141` | `EndingWaveEscortEnabled`: H8: ENDING wave escort candidate (N5_ENDING_WAVE_ESCORT, default OFF). Candidate set only; shared formula |
| `N5_ESCAPE_NO_PROGRESS` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.RetreatSafety.cs:96` | `EscapeNoProgressEnabled`: N5_ESCAPE_NO_PROGRESS : an escape goal that makes no progress for 2 s is retired for 10 s, so the scorer takes another reachable stand; with none left, Escape is unscored... |
| `N5_ESCAPE_REAL_STAND` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.RetreatSafety.cs:57` | Enables `EscapeRealStandEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_FIGHT_COMMIT` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.LaningPlay.cs:32` | Enables `FightCommitEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_FIGHT_FOCUS_FIRE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.LaningPlay.cs:27` | `FightFocusFireEnabled`: N5_FIGHT_RADIUS (run 111: all 212 FightWinnable winners targeted a hero absent from the bot's own sight; hero focus was 100% OutsideObserverRange, 0 hero hits). The lane ... |
| `N5_FIGHT_HOLD` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.LaningPlay.cs:206` | `FightHoldEnabled`: to a fight that is still offered (eligible: stay band and safety gates), it outranks every walk-away option, like the defence floor. Defence, other hero fights and REAL s... |
| `N5_FIGHT_JOIN_RADIUS` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Roaming.cs:29` | `FightJoinRadiusEnabled`: MVP audit , default OFF: (a) join fights only within 60 m; (b)/(c) after the lane Walker falls, the split push crashes the wave into the T3 base guardian |
| `N5_FIGHT_ONE_VALUE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.LaningPlay.cs:252` | Enables `FightOneValueEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_FIGHT_RADIUS` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.LaningPlay.cs:31` | Enables `FightRadiusEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_FIGHT_REAL_DEATH` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.LaningPlay.cs:251` | Enables `FightRealDeathEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_FIGHT_SPLIT_FIRE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.LaningPlay.cs:250` | `FightSplitFireEnabled`: P-a + P-b . N5_FIGHT_ONE_VALUE, needs N5_ONE_VALUE_UNIT. Default OFF. n2 |
| `N5_GUARDIAN_GOAL_GUARD` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.GuardianGoalGuard.cs:15` | Enables `GuardianGoalGuardEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_GUARDIAN_GUARD_STRICT` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.GuardianGoalGuard.cs:21` | `GuardianGuardStrictEnabled`: attack range. N5_GUARDIAN_GUARD_STRICT=1 : range = max(admitted, 1,300), and "tanked" is ONLY the one tank fact on the admitted structure (VisibleStructureTarget + Struct... |
| `N5_GUARDIAN_RAISED_STAND` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.GuardianStand.cs:17` | Enables `GuardianRaisedStandEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_HERO_ENCOUNTER_COST` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Roaming.cs:15` | Enables `HeroEncounterCostEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_HERO_FINISHER` | unset = OFF (only `1` enables) | `FirstBot/HeroFinisherAdmission.cs:4` | `Enabled`: P4 enables only the finisher; shared trade assessment does not enable tower policy |
| `N5_JUNGLE_ALL_CAMPS` | unset = OFF (only `1` enables) | `FirstBot/PhaseCampProducer.cs:22` | Enables `JungleAllCampsEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_JUNGLE_BOX_ROUTE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.ChooserPriority.cs:179` | `JungleBoxRouteEnabled`: R2 : boxes must be SEEN. Each plan offers at most 8 of the nearest breakable props within 2500 u to perception (raw distance only schedules the offer, existing soul-selec... |
| `N5_KILL_CONFIRM_CHASE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.KillConfirmChase.cs:17` | Enables `KillConfirmChaseEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_KILL_PREFERENCE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.KillPreference.cs:12` | Enables `KillPreferenceEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_LANE_EDGE_WAVE_LINE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.cs:28` | Enables `LaneEdgeWaveLineEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_LANE_TANKED_PUSH` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.cs:27` | Enables `LaneTankedPushEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_LANE_TOWER_EDGE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.cs:29` | Enables `LaneTowerEdgeEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_LANING_PLAY` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.LaningPlay.cs:17` | Enables `LaningPlayEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_LANING_PUSH_DOCTRINE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.LanePush.cs:7` | Enables `LaningPushDoctrineEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_MID_BOSS` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.MidBoss.cs:12` | Enables `MidBossOptionEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_MID_BOSS_UTILITY` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.MidBoss.cs:14` | `MidBossUtilityEnabled`: first-pass utility-chosen Mid Boss (remembered own-team sighting + bounded lift). Default OFF; needs N5_MID_BOSS |
| `N5_ONE_VALUE_UNIT` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.OneValue.cs:7` | Enables `OneValueUnitEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_OPEN_SET_GRACE_SECONDS` | unset = 0.5 s | `FirstBot/LeashingNativeController.OpenSetHold.cs:20` | `OpenSetGraceSeconds`: n1/ laning flips 4-7.7 per bot-minute, 25% just past the 0.5 s grace): the grace length is a flag, default 0.5 s, about 2 s for run 121. The dead-plan guards stay in forc... |
| `N5_OPEN_SET_HOLD` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.OpenSetHold.cs:16` | Enables `OpenSetHoldEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_OTHER_CAMP_APPROACH` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Camps.cs:38` | `OtherCampApproachEnabled`: FAB ROAMING 'farm the other safe camps': never offered in runs 81-91 (only visible-member attacks, which need the bot already at the camp). Default OFF; N5_OTHER_CAMP_APP... |
| `N5_PATRON_STAGING` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.BaseAssault.cs:236` | `PatronStagingEnabled`: n1 10:2x (run 125: closest hero to the Patron 2,254 u): the same two-stage approach for the Patron pit |
| `N5_PEEL_ORDER` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.LaningPlay.cs:115` | `PeelOrderEnabled`: (e) MVP audit : pick the defended structure by USER's peel order (base > Walker > T3 > Guardian). Default OFF |
| `N5_PHASE_GATE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.PhaseGate.cs:15` | `PhaseGateEnabled`: Perf: environment read once (no code sets it at runtime); was a P/Invoke + string per access, ~20-35 per plan |
| `N5_PHASE_ROAMING` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Roaming.cs:19` | Enables `RoamingOptionsEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_PHASE_RUNE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Runes.cs:17` | Enables `RuneOptionEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_PHASE_TRANSITION_FIX` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.PhaseGate.cs:13` | Enables `PhaseTransitionFixEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_PLINTH_ROUTE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.BaseAssault.cs:261` | Enables `PlinthRouteEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_PLINTH_STAGING` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.BaseAssault.cs:234` | Enables `PlinthStagingEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_POKE_BETWEEN_LASTHITS` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.ChooserPriority.cs:17` | `PokeBetweenLastHitsEnabled`: in lane, farm holds the target only while a trooper is in last-hit reach; otherwise a hero poke may win |
| `N5_PRESSURE_NEEDS_TARGET` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.cs:493` | Enables `PressureNeedsTargetEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_PRESSURE_REAL_PLAN` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.SustainedFire.cs:199` | `PressureRealPlanEnabled`: scale. Only the targeted plan can deliver damage (focus, stand inside the native limits, window on selection). One value: the targeted plan for tower T takes max(own, leg... |
| `N5_PROJECTED_TOWER_KILL` | unset = OFF (only `1` enables) | `FirstBot/Perception/Legacy/LegacyProjectedTowerKill.cs:8` | Enables `ProjectedTowerKillEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_PUSH_T3_AFTER_WALKER` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Roaming.cs:30` | Enables `PushT3AfterWalkerEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_RETREAT_ROUTE_SAFE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.RetreatSafety.cs:126` | `RetreatRouteSafeEnabled`: N5_RETREAT_ROUTE_SAFE : retreat never routes through, or lingers inside, an UNTANKED enemy tower's range |
| `N5_RETREAT_STRUCTURE_SAFE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.RetreatSafety.cs:10` | Enables `RetreatStructureSafeEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_ROAMING_PROGRESSION` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Progression.cs:9` | Enables `RoamingProgressionEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_ROAMING_RULE6_UNLOCK` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Roaming.cs:23` | `RoamingRule6UnlockEnabled`: Separate sub-flag (default OFF; USER ruling pending via n1): rule 6 unlocks rotation options from 15:00 in LANING |
| `N5_ROAMING_TUNING` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Roaming.cs:21` | `RoamingTuningEnabled`: n4 roaming tuning (default OFF): rule-6 score ramp, provable R2/R5, gank requirement, split-push geometry |
| `N5_RUNE_APPROACH` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Runes.cs:16` | Enables `RuneApproachEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_RUNE_COLLECTION_FIX` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Runes.cs:15` | Enables `RuneCollectionFixEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_SHRINE_FIRE_3D` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.BaseAssault.cs:233` | Enables `ShrineFire3DEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_SHRINE_PLINTH_3D` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.BaseAssault.cs:246` | Enables `ShrinePlinth3DEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_SIDE_CAMP` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Roaming.cs:18` | Enables `SideCampsEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_SIDE_CAMP_WAVE_EXCEPTION` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Roaming.cs:16` | Enables `SideCampWaveExceptionEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_SOUL_HINT` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Souls.cs:16` | Enables `SoulHintEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_SOUL_ORBS` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Souls.cs:15` | Enables `SoulOrbsEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_STRUCTURE_HP_SIGHT` | unset = OFF (only `1` enables) | `FirstBot/StructureHpSight.cs:11` | Enables `Enabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_SUSTAINED_SIGHT_PRIORITY` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.SustainedFire.cs:16` | Enables `SustainedSightPriorityEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_SUSTAINED_STRUCTURE_FIRE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.SustainedFire.cs:15` | Enables `SustainedStructureFireEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_SUSTAINED_WORKING_RANGE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.SustainedFire.cs:17` | Enables `SustainedWorkingRangeEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_SUSTAIN_TRADE_GATE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.TowerTrade.cs:15` | Enables `SustainTradeGateEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_SWITCH_COST` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.AntiOscillation.cs:64` | `SwitchCostEnabled`: P2 N5_SWITCH_COST (reworked per only between CatchOwnWave and Escape, a switch pays the incumbent value it forfeits while going and coming back, INSTEAD of the guard's re... |
| `N5_SWITCH_COST_PRICED` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.SwitchCost.cs:14` | Enables `SwitchCostPricedEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_TANKED_TOWER_NOT_DIVE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.TankedTower.cs:6` | Enables `TankedTowerNotDiveEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_TANK_INFERRED_FROM_WAVE` | unset = OFF (only `1` enables) | `FirstBot/PolicyPerception.cs:73` | Enables `TankInferredEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_TARGET_CHOICE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.TargetChoice.cs:13` | Enables `TargetChoiceEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_TARGET_CHOICE_LANE_OWNS` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.TargetChoice.cs:12` | Enables `TargetChoiceLaneOwnsEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_TARGET_KILL_VALUE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.TargetChoice.cs:15` | `TargetKillValueEnabled`: P1 : rank hero and trooper candidates by the shared kill value (TargetKillValue); default OFF |
| `N5_TARGET_SIGHT_HOLD` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.TargetChoice.cs:17` | `TargetSightHoldEnabled`: P2 : hold a lane pick through a sight gap of at most the native reveal 0.25 s (16 ticks); default OFF |
| `N5_TEAM_SIGHT_MEMORY` | unset = OFF (only `1` enables) | `FirstBot/TeamKnowledge.cs:44` | `TeamSightMemoryEnabled`: P2 N5_TEAM_SIGHT_MEMORY : positives only, per target per team, visibility only, <=16 ticks from observation |
| `N5_TOWER_EXCHANGE_PRICED` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.TankedTower.cs:8` | `TowerExchangePricedEnabled`: A : price the losing HP exchange at a tanked tower in the one unit instead of refusing it. Default OFF |
| `N5_TOWER_FIRE_IN_RANGE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.TowerWindow.cs:114` | `TowerFireInRangeEnabled`: N5_TOWER_FIRE_IN_RANGE (run 121: B fired 6 damage requests at the tower from about 1,200 u; the Guardian's native player-damage range is 944 u (900 cap), so none applied)... |
| `N5_TOWER_LIMIT_CONSTANTS` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.TowerDamageLimit.cs:11` | Enables `TowerLimitConstantsForced` (no source comment at the read site; behaviour named by symbol). |
| `N5_TOWER_REENTRY` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.AntiOscillation.cs:35` | `TowerReentryEnabled`: the narrowed hot-stove exemption is behind the real flag N5_TOWER_REENTRY (default OFF = b9515de behaviour) |
| `N5_TOWER_TRADE_FIX` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.TowerTrade.cs:16` | Enables `TowerTradeEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_TOWER_TRADE_GAME_BUILD` | unset = tower trade refuses (needs a positive build number) | `FirstBot/HeroHealthBinding.cs:13`<br>`FirstBot/LeashingNativeController.TowerTrade.cs:22` | No source comment at the read site. |
| `N5_TOWER_WINDOW_HOLD` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.TowerWindow.cs:85` | `TowerWindowHoldEnabled`: walk-away option (farm, waves, camps, zero-value moves), like the fight hold. Structure damage is band 7, above farm 8. Not overridden: defence, hero fights, a positive E... |
| `N5_WALKER_SLAM_AVOIDANCE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.CommonUtility.cs:11` | Enables `WalkerSlamAvoidanceEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_WALKER_SLAM_IDENTITY_FIX` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.WalkerDamageEvidence.cs:7` | Enables `WalkerSlamIdentityFixEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_WAVE_REACTIVE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.Roaming.cs:17` | Enables `WaveReactiveEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_WINDOW_NO_POKE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.TowerWindow.cs:137` | `WindowNoPokeEnabled`: damaging an enemy hero within 600 u of a Guardian pulls its aggro for 3 s). While a tower window is open, a hero fight / gank / join on a hero within that radius of the w... |

## E. Evidence, diagnostics and output files

Mode: any. 24 switches.

| Name | Default | Read at | Effect |
|---|---|---|---|
| `N5_ADMISSION_RECEIPT` | unset = OFF (only `1` enables) | `FirstBot/TeamKnowledge.cs:42` | Enables `AdmissionReceiptEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_COLLISION_DIAGNOSTIC` | unset = OFF | `FirstBot/LaningController.cs:509` | No source comment at the read site. |
| `N5_EVIDENCE_COMPLETIONS_FILE` | none: REQUIRED by the journal worker (throws) | `FirstBot/EvidenceJournalWorker.cs:62` | Enables `CompletionPath` (no source comment at the read site; behaviour named by symbol). |
| `N5_EVIDENCE_PRIORITY` | unset = OFF | `FirstBot/EvidenceJournalWorker.cs:16`<br>`FirstBot/LeashingNativeController.AbilityEvidence.cs:4`<br>`FirstBot/RecordOnlyControl.cs:11` | Priority evidence journal mode; ability events aggregated; game-state rows. |
| `N5_FLIP_TERMS` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.AntiOscillation.cs:66` | `FlipTermsEnabled`: P3 N5_FLIP_TERMS: at each flip, the per-option terms of the scored options (diagnostic only) |
| `N5_FRAME_COST_FILE` | none: REQUIRED by frame-cost writer (throws) | `FirstBot/PluginFrameCosts.cs:69` | Enables `path` (no source comment at the read site; behaviour named by symbol). |
| `N5_GUARDIAN_NAV_PROBE` | unset = OFF | `FirstBot/GuardianNavProbe.cs:34` | No source comment at the read site. |
| `N5_GUARDIAN_NAV_PROBE_FILE` | none: REQUIRED when probe on (throws) | `FirstBot/GuardianNavProbe.cs:37` | Enables `Journal` (no source comment at the read site; behaviour named by symbol). |
| `N5_LANE_DIAGNOSTIC` | unset = OFF | `FirstBot/GuardianNavProbe.cs:35`<br>`FirstBot/LaneRouteDiagnostic.cs:19` | No source comment at the read site. |
| `N5_LANE_DIAGNOSTIC_FILE` | none: REQUIRED when lane diagnostic on (throws) | `FirstBot/LaneRouteDiagnostic.cs:20` | Enables `path` (no source comment at the read site; behaviour named by symbol). |
| `N5_LANE_EVENT_FILE` | none: REQUIRED by lane fixture journal (throws) | `FirstBot/LaningController.cs:48` | No source comment at the read site. |
| `N5_NATIVE_BUILD_KV3` | unset = no native build source | `FirstBot/NativeShopProbe.cs:149` | Enables `source` (no source comment at the read site; behaviour named by symbol). |
| `N5_OUTCOME_DEMO` | unset = OFF (only `1` enables) | `FirstBot/RecordOnlyControl.cs:8` | Starts/stops SourceTV recording with fixed command templates (`RecordOnlyControl`). |
| `N5_OUTCOME_DEMO_LABEL` | unset = demo label derived by session | `FirstBot/RecordOnlyControl.cs:21` | No source comment at the read site. |
| `N5_PERF_PROFILE` | unset = OFF (only `1` enables) | `FirstBot/PerfStages.cs:7` | Enables `Enabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_POLICY_AUDIT_FILE` | none: REQUIRED by perception audit (throws) | `FirstBot/PolicyPerception.cs:212` | Enables `path` (no source comment at the read site; behaviour named by symbol). |
| `N5_RUN60_OBSERVATIONS` | unset = OFF (only `1` enables) | `FirstBot/WorldSnapshot.cs:57`<br>`FirstBot/WorldSnapshot.cs:90` | No source comment at the read site. |
| `N5_SAFE_AREA_EVIDENCE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.SafeArea.cs:7` | Enables `SafeAreaEvidenceEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_SNAPSHOT_FILE` | unset = no snapshot file | `FirstBot/WorldSnapshot.cs:23` | Enables `path` (no source comment at the read site; behaviour named by symbol). |
| `N5_TARGET_SOURCE_SHARE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.NativeAim.cs:39` | `TargetSourceShareEnabled`: P3 : who supplied the native enemy, counted per SetNativeEnemy call |
| `N5_TRACE_BUDGET_FOLLOWS_PLAN` | unset = OFF (only `1` enables) | `FirstBot/TeamKnowledge.cs:46` | Enables `TraceBudgetFollowsPlan` (no source comment at the read site; behaviour named by symbol). |
| `N5_WALKER_DAMAGE_EVIDENCE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.WalkerDamageEvidence.cs:8` | Enables `WalkerDamageEvidenceEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_ZIPLINE_METRICS` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.ZiplineMetrics.cs:10` | Enables `ZiplineMetricsEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_ZIPLINE_OBSERVE` | unset = OFF (only `1` enables) | `FirstBot/LeashingNativeController.ZiplineWitness.cs:10` | Enables `ZiplineObserveEnabled` (no source comment at the read site; behaviour named by symbol). |

## F. Legacy lane-fixture and developer switches

Mode: lane fixture / developer. 8 switches.

| Name | Default | Read at | Effect |
|---|---|---|---|
| `N5_ABILITY_FIXTURE` | unset = OFF (only `infernus` enables) | `FirstBot/CombatAbilities.cs:12` | Opt-in for a fixture; ordinary gun combat remains available without it |
| `N5_BOT_PHASE` | unset = `laning` | `FirstBot/SoulObserver.cs:20` | Enables `developerPhase` (no source comment at the read site; behaviour named by symbol). |
| `N5_DEV_FOV` | unset = code default | `FirstBot/DeveloperPerception.cs:14` | Enables `configured` (no source comment at the read site; behaviour named by symbol). |
| `N5_DEV_SOUL_SELECTOR` | unset = ON (only `off` disables) | `FirstBot/SoulSelector.cs:21` | No source comment at the read site. |
| `N5_DEV_VISIBILITY` | unset = ON (only `off` disables) | `FirstBot/DeveloperPerception.cs:10` | Enables `InitiallyEnabled` (no source comment at the read site; behaviour named by symbol). |
| `N5_ENGAGEMENT_QUANTILE` | unset = code default | `FirstBot/HeroWeightProfiles.cs:10` | Enables `configured` (no source comment at the read site; behaviour named by symbol). |
| `N5_LAST_GUARDIANS_STANDING` | unset = 1 | `FirstBot/ProactiveExitObserver.cs:25` | Enables `configured` (no source comment at the read site; behaviour named by symbol). |
| `N5_RIVER_Y` | unset = 0 | `FirstBot/FrontObserver.cs:15`<br>`FirstBot/FrontObserver.cs:51`<br>`FirstBot/LaningController.cs:132` (+1) | Enables `configured` (no source comment at the read site; behaviour named by symbol). |