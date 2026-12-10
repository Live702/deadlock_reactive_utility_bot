**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-12.45
**Updated:** 2026.11.30-14.12
**Purpose:** Describe our C# implementation as the source at commit 3f7f431 actually builds it: assemblies, classes, gating, the per-frame path from game state to native action, and which functions are ours, replicated, delegated to Valve or provided by Deadworks.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: docs agent C for n1
RM.prov.supersedes: docs/chapters/04_our-implementation.md (2026.11.30 first edition)
RM.prov.grounding: frozen source .super/source-3f7f431 (FirstBot, src, tests, *Checks, csproj files), run 183 plan.json, N5_CONFIG_RECEIPT and diagnostics/server logs of run 183; team docs 2026.11.26-17.39 plan and reference, 2026.11.30-05.33 plan, 2026.11.30-07.23 code-path guide v2, 2026.11.30-11.08 runs report, 2026.11.30-11.09 feature matrix, source docs/2026.11.26-04.44 and 18.39
```

# Our implementation

## Evidence labels

| Label | Meaning in this chapter |
|---|---|
| **DEMONSTRATED** | Observed in a game run. Run 183 is the run cited; its files are `bot/logs/run183-CONTROL-6v6-3f7f431-6883-1x-*` under the workspace root, named below by suffix (`server.log`, `diagnostics.log`). Row counts were taken by this author from those files. |
| **SUPPORTED** | Read in the source at `path:line` (relative to the 3f7f431 source root), or covered by a named offline test. It shows what the code says, not that it works in a game. |
| **ASSUMED** | Asserted in team documents without evidence this author could find. |
| **UNKNOWN** | No evidence either way. |

Terms in `code font` are identifiers. Project terms (leash, persona, seat, executor, receipt and others) are defined at first use and collected in the [glossary](../reference/D35_01_glossary.md). Every production type is listed in the [class inventory](../reference/D37_03_class-inventory.md). Environment switches are listed in [flags and modes](../reference/D38_04_flags-and-modes.md).

This chapter uses the vocabulary of [chapter 1, section 1.0](D26_01_system-architecture.md#10-valves-code-and-valves-brain): **Valve's brain** is Valve's decision layer; **Valve's execution code** is the navigator, movement, aim, fire, cast and purchase routines. The design goal is that our engine decides, the brain is off, and Valve's execution code is used where our code, not the brain, invokes it. After the 2026.11.28 replica directive, the brain running and deciding for bots our code controls is **DRIFT**; the brain as a benchmark is permitted (same section). How each execution piece can run with the brain off is the subject of [brain-off movement](D24_00a_brain-off-movement.md) and [brain-off aim, fire, abilities and purchases](D25_00b_brain-off-aim-fire-abilities-purchases.md).

## 1. The short version

1. Our code is one Deadworks plugin assembly, `FirstBot.dll` (267 files, 22.2k lines), plus four small libraries under `src/`. Deadworks is the third-party framework that hosts .NET inside the Deadlock dedicated server and exposes engine and bot-brain functions to C#. **SUPPORTED** (`FirstBot/FirstBot.csproj`, `src/*/*.csproj`).
2. `FirstBot.dll` contains **19 separate Deadworks plugin classes**, not one. Each receives its own engine callbacks. The bot is driven by two of them, `FirstBot` and `NativeBrainObserver`. Their relative call order inside a frame is not set by our code. **SUPPORTED** (19 classes derive from `N5PluginBase`, `FirstBot/N5PluginBase.cs:4`); load order **DEMONSTRATED** (run 183 `server.log`, `[PluginLoader] Loaded plugin:` lines); per-frame dispatch order **UNKNOWN**.
3. Almost all bot behaviour lives in one static partial class, `LeashingNativeController`: **73 files, 8,800 lines**, with **147 distinct environment variables** read directly in those files. The name comes from "leashing", the team's term for keeping a bot tethered to its lane (section 6). **SUPPORTED**.
4. Behaviour is selected at process start by environment variables. Production code reads **214 distinct variable names**. With none set, the leash controller, the replica and every fixture are off, and no bot is created unless an operator types the `probe_bots` console command. **SUPPORTED** (`LeashingNativeController.cs:26`, `FirstBot.cs:405`).
5. The modular architecture of the team's design documents exists only as declarations. `Bot.Contracts` declares 27 module interfaces (`IPerceptionSession`, `IBotBrain`, `IMovementAdapter`, `IAimAdapter` and their factories). **None has an implementation or a call site** in production or test code. `Bot.Host` forwards exactly four calls (`Pump`, `EndFrame`, `Finish`, `Reset`) to the static controller. **SUPPORTED** (`src/Contracts/Types.cs:198-271`, `src/Host/LegacyControllerHost.cs:7-20`; grep over `FirstBot`, `src`, `tests`).
6. In the run-183 configuration (the newest run, called CONTROL by the team), the replica of Valve's brain chooses a schedule and a goal for each team-2 bot. Our code then turns that into at most three native requests: `brain.MoveTo(goal)`, `brain.Stop()` and `brain.SetEnemy(enemy)`. **Valve's brain is on for every bot.** For team 2, Valve's navigator executes path finding and steering toward our goals, invoked by our `MoveTo` through the brain's schedule machinery, and the brain itself decides view, aim, firing, abilities and buying. Run 183 is post-directive, so the brain deciding for team 2 is **DRIFT**. Team 3 is decided entirely by Valve's brain, apart from one global ConVar our guard changes (section 3). **SUPPORTED** (`FirstBot/ReplicaControl.cs:4-11`, `LeashingNativeController.Delegation.cs:54,57`, `ValveAimResearchAdapter.cs:41,73`); **DEMONSTRATED** (run 183 `diagnostics.log`: `N5_REPLICA_CONTROL_SEATED` with `"nativeAi":"ON for everyone"`, six actors on `Delegation`).
7. By order count in run 183, 1,155 of 1,916 applied replica orders (60%) were **Yield** and 129 (7%) were **Hold**, both of which hand the decision back to Valve's brain (**DRIFT**: the brain decides for a controlled bot); 632 (33%) were **Move**. Order counts are not time shares. **DEMONSTRATED** (run 183 `diagnostics.log`, `N5_REPLICA_CONTROL_ORDER` rows, `applied` and `action` fields).
8. Under CONTROL, our own utility policy (the persona planner) still runs in full for every team-2 bot, about five times a second, and its output is then discarded at the command seam. **SUPPORTED** (`LeashingNativeController.cs:169-186`, `LeashingNativeController.NativeAim.cs:116-118`); **DEMONSTRATED** (run 183: 17,733 `N5_UTILITY_WINNER` rows and 53,199 `N5_TARGET_UTILITY` rows, exactly three per plan).

## 2. Projects and assemblies

![Assemblies and compile-time references](../diagrams/c-assemblies.svg)

| Project (assembly) | Path | Files / lines | References | Role |
|---|---|---|---|---|
| FirstBot (`FirstBot.dll`) | `FirstBot/` | 267 / 22,167 | DeadworksManaged.Api, DeadworksManaged.Game, Google.Protobuf (from the Deadworks managed directory, `Private=false`); Host, Perception, Utility | All engine-facing code: plugins, fixtures, perception, decision, execution, evidence. Embeds persona and map JSON as resources (`FirstBot.csproj:12-20`). |
| Bot.Host | `src/Host/` | 1 / 40 | Contracts; Microsoft.Extensions.DependencyInjection | A dependency-injection seam that forwards four lifecycle calls. Comment at `LegacyControllerHost.cs:5`: "Temporary step-1 boundary." |
| Bot.Contracts | `src/Contracts/` | 18 / 597 | none | Identifiers, data records and interfaces. Some records are used by FirstBot and Utility (for example `BotId`, `PhaseGateObservation`, `TowerTradeDecision`); the module interfaces are not. |
| Bot.Diagnostics.Contracts | `src/Diagnostics.Contracts/` | 1 / 7 | Contracts | Three research types. Referenced only by `tests/Step1.Tests`; FirstBot does not reference it. |
| Bot.Perception | `src/Perception/` | 18 / 733 | Contracts | Pure geometry, memory and forecast helpers (ranges, tower damage limits, structure-health memory, sustained-fire geometry). No game references. |
| Bot.Utility | `src/Utility/` | 122 / 8,489 | Contracts | Our policies (71 files at the top level) and `ValveReplica/` (51 files, 4,398 lines), the C# replica of Valve's bot brain. No game references; `TreatWarningsAsErrors` is on. |

**SUPPORTED** for every row (csproj files; counts by this author with `find` and `wc`).

Two build details matter for evaluation. The plugin stamps the git commit it was built from into assembly metadata (`FirstBot.csproj` target `N5BuildTip`), and `ConfigReceipt` logs it at load; run 183 logged `"buildTip":"3f7f4319af..."` and `"buildDirty":"false"` (**DEMONSTRATED**, run 183 `diagnostics.log` first row). A native purchase hook is compiled only when MSBuild property `NativePurchasePatch=true` defines `N5_NATIVE_PURCHASE_PATCH` (`FirstBot.csproj:7`, `LeashingNativeController.Purchases.NativeHook.cs:1`, `PurchasePortIntegration.Patched.cs:1`); whether the run-183 binary was built with it is **UNKNOWN**, and the matching runtime switch `N5_NATIVE_PURCHASE_HOOK` was `0`.

### Namespaces

FirstBot puts its plugin classes, `LeashingNativeController` and the `Native*` readers in the global namespace, and its decision and model code in `MetaBot.*` namespaces. The libraries use `Bot.*`.

| Namespace | Where | Content |
|---|---|---|
| (global) | `FirstBot/*.cs` | Plugins, `LeashingNativeController`, native readers and adapters, evidence services. |
| `MetaBot` | `FirstBot/ReplicaControl.cs`, `ValveReplicaFlag.cs` | Replica control host side and flags. |
| `MetaBot.Model` | `FirstBot/Model/` (67 files) | Small records and rules: perception records, lane geometry, samplers, budgets. |
| `MetaBot.Decision.*` | `FirstBot/Decision/` | `Activities` (activity runner, leash activities), `Selection` (utility selector), `Positioning`, `Motor` (aim motors, delegation adapter), `Parameters`, `Scheduling`, `Trace`, `Travel`, `Assessments`, `Fixtures`. |
| `MetaBot.Perception.Legacy`, `MetaBot.Movement.Legacy` | `FirstBot/Perception/Legacy/`, `FirstBot/Movement/Legacy/` | Code extracted from the controller during the team's "step 2 to 4" refactor; used only by `LeashingNativeController` and by each other. |
| `Bot.Contracts`, `Bot.Host`, `Bot.Perception`, `Bot.Utility`, `Bot.Utility.ValveReplica` | `src/` | Libraries described above. |

## 3. The plugin layer

![FirstBot plugin core](../diagrams/c-plugin-core.svg)

Deadworks loads every class in the assembly that derives from its `DeadworksPluginBase` and calls its virtual methods from the engine thread: `OnGameFrame`, `OnProcessUsercmds` (each bot's input command before the engine applies it), `OnModifierEvent` (damage and ability events), `OnAbilityAttempt`, `OnCheckTransmit`, entity lifecycle events, and attributed console commands and game events. This is **DEADWORKS-PROVIDED**.

Our abstract base `N5PluginBase` (`FirstBot/N5PluginBase.cs:4-83`) seals every override it uses and wraps it in `PluginFrameCosts.Measure`, so each callback's wall time is charged to the plugin. It also attaches the evidence writer on load and drains it on unload (`:35`, `:81`). `OnGameFrame` returns early after the measurement window ends (`:27`). **SUPPORTED**.

| Plugin class | File | What it does | Gate | Run 183 |
|---|---|---|---|---|
| `FirstBot` | `FirstBot.cs` and three partial files | Fixtures (adds bots), per-frame composition of commands, usercmd hook, entity and damage forwarding, autostart and shutdown. The only plugin that writes commands. | always loaded; actions gated by flags | active (**DEMONSTRATED**: 3,773 `N5_PROBE` rows) |
| `NativeBrainObserver` | `NativeBrainObserver.cs` | Reads Valve's brain state every frame, runs the replica think, and under CONTROL selects replica orders. | `N5_NATIVE_BRAIN_OBSERVE` | active (73,579 `N5_NATIVE_BRAIN_OBSERVE` rows) |
| `PolicyPerception` | `PolicyPerception.cs` | Owns the perception boundary (section 7); its own callbacks only flush audits and record network-transmission diagnostics. | always | active |
| `WorldSnapshot` | `WorldSnapshot.cs` | Full-server diagnostic snapshot stream; explicitly "not a team-visible policy input" (`:10`). | needs `N5_SNAPSHOT_FILE` | active (15,786 `N5_STRUCTURE_STATE`, 7,464 `N5_WAVE`) |
| `CombatController` | `CombatController.cs` | Opt-in ordinary-input combat probe (console `meta_combat`); also logs native ability events. | console opt-in | logging only (14,315 `N5_COMBAT` rows, kind `native-ability-event`) |
| `LaningController` | `LaningController.cs` | AI-off lane fixture controller with its own path follower; also maintains the structure and candidate identity indexes on entity create and delete (`:540-541`). | `N5_LANE_AUTOSTART` for control | index upkeep only |
| `PhaseController`, `PhaseCampProducer` | | Phase bookkeeping from public objective deaths; weak-camp rosters; forwards damage to the controller. | various | passive |
| `EngagementObserver`, `ReadinessObserver`, `RuneObserver`, `SoulObserver`, `StructureSafetyObserver` | | Diagnostic observers; some publish facts other code reads (for example `StructureSafetyObserver.RuntimeGuardianRange`). | various | passive |
| `GuardianNavProbe`, `LaneRouteDiagnostic`, `NativeShopProbe` | | One-off read-only probes. | flags | off or idle |
| `PurchasePortIntegration` | | Our purchase port (console command route and optional native hook). | `N5_BUY`, `N5_BUY_INTERCEPT`; forced off by `REPLICA_DISABLE_BUY` | off |
| `ConfigReceipt` | `ConfigReceipt.cs` | Logs build tip and every effective `N5_*` value at load. | always | active (1 row) |
| `FrameCostReporter` | `PluginFrameCosts.cs:104` | Flushes per-tick callback costs. | needs `N5_FRAME_COST_FILE` | active |

**SUPPORTED** for roles (source files); run-183 activity is **DEMONSTRATED** by the row counts given, from run 183 `diagnostics.log`.

Run 183 loaded these plugins in this order: Admin (Deadworks' own), CombatController, ConfigReceipt, EngagementObserver, FirstBot, GuardianNavProbe, LaneRouteDiagnostic, LaningController, NativeBrainObserver, NativeShopProbe, PhaseCampProducer, PhaseController, FrameCostReporter, PolicyPerception, PurchasePortIntegration, ReadinessObserver, RuneObserver, SoulObserver, StructureSafetyObserver, WorldSnapshot (**DEMONSTRATED**, run 183 `server.log`). If Deadworks dispatches `OnGameFrame` in load order, `FirstBot` composes commands before `NativeBrainObserver` selects replica orders in the same frame, so a new order would first be applied one frame later. Nothing in our source fixes or measures that order; it is **UNKNOWN**.

### Composition root

`FirstBot`'s constructor builds a `ServiceProvider` with `AddBotHost(new ExistingController())` and resolves `LegacyControllerHost` (`FirstBot.Composition.cs:7-11`). `ExistingController` implements `ILegacyControllerLifecycle` by calling the static `LeashingNativeController.Pump/EndFrame/Finish/Reset` (`:13-19`). `LegacyControllerHost` forwards the same four calls (`src/Host/LegacyControllerHost.cs:14-20`). This seam adds a container and two forwarding hops; it decouples nothing, because every other call into the controller (`Register`, `Apply`, `ApplyNativeInput`, `Damage`, `Deleted`, seven ability-attempt ports, two game-event handlers) is a direct static call from `FirstBot` (`FirstBot.cs:79,244,275,461,503,504,533,536`). The team's own session note says the interfaces "are declarations only" (`docs/2026.11.26-18.39_session_step1-contracts-host.md`). **SUPPORTED**.

![Bot.Contracts module interfaces](../diagrams/c-contracts.svg)

### Shared static services

| Service | File | Role | Category |
|---|---|---|---|
| `BotOwnership` | `BotOwnership.cs` | The set of bot handles we created ("owned"), with initialization state; removal cascades to seven other static stores (`:13`). | INFRASTRUCTURE |
| `LeashAiGuard` | `LeashAiGuard.cs` | Checks native AI and brain ConVars every 5 s of wall time; on a mismatch invalidates evidence, restores settings and quits the server (`:13-48`). In native-aim mode it **writes two global ConVars**: `citadel_solo_bot_match=false` and `citadel_bot_brain_stop_shooting_los_time=0` (`:31`), restored at shutdown (`:49-60`). | INFRASTRUCTURE |
| `EvidenceJournalWorker` | `EvidenceJournalWorker.cs` | Bounded queues drained by one background thread to the completions file and `.diagnostics.log`; callbacks never block on disk (`:10-66`). | DIAGNOSTIC |
| `PluginFrameCosts`, `PerfStages`, `ObserverProfile` | | Callback, planning-stage and observer timing. | DIAGNOSTIC |
| `NativeCandidateInventory`, `StructureIdentityInventory` | | Identity-only indexes of entities by category, maintained from entity create and delete events. | INFRASTRUCTURE |
| `GlobalNav` | `GlobalNav.cs` | Budgeted wrapper over Deadworks `Nav.FindPath`. | DEADWORKS-PROVIDED (path search) |

The ConVar write in `LeashAiGuard` deserves attention. It is global, so it also changes the "untouched" Valve reference team. Run 183 started with `PreviousLos 0.5` and ran with `losGrace 0` in all 126 guard rows (**DEMONSTRATED**, run 183 `server.log`, `N5_LEASH_RESEARCH_INITIAL` and `N5_LEASH_AI_GUARD`). What the 0.5 s grace does inside Valve's brain was not traced for this page (**UNKNOWN**).

## 4. Operating modes and how they are gated

Every switch is a `static readonly` field initialised from `Environment.GetEnvironmentVariable` when its class is first touched, almost always compared with `"1"`. Nothing re-reads them at run time. The full table is in [flags and modes](../reference/D38_04_flags-and-modes.md); the modes that matter for the architecture are these.

| Mode | Main switches | Brain | Who decides | Who executes movement | Who decides and executes aim and fire | Brain use after the directive |
|---|---|---|---|---|---|---|
| Flags off | none | n/a | nobody; no bot is added | none | none | n/a |
| Movement probe | console `probe_bots path\|brain\|both` | **UNKNOWN** here | fixed random goal | our `NavPathFollower` + `Bots.SetMoveInput`, or Valve's navigator invoked by our `brain.MoveTo` + `ApplyMovement` (`FirstBot.cs:284-336`) | none | n/a |
| Lane fixture | `N5_LANE_AUTOSTART=1` | off | `LaningController` / `CombatController` | ours (AI off) | ours | none |
| Leash, AI off | `N5_LEASHING_SLICE=1` | off | our persona utility | Valve's navigator, invoked by our code through `brain.MoveTo` + `brain.ApplyMovement`, with AI off (`LeashingNativeController.cs:577-593`) | decides and executes: ours (`CoupledMotor`, or `ValveAimMotor` with `N5_B_AIM=1`, gated by our per-shot perception proof) | none |
| Leash, native aim ("F17 research exception") | `+ N5_LEASH_NATIVE_AIM=1`, `N5_LEASH_TEAM2/3_EXECUTOR` | on | our persona utility (goals, optional enemy); the brain decides the rest | per team: `ours` (our path follower, axes injected into the brain's command), `valve` (goal handed to Valve's navigator through `MoveTo`), `delegation` (goal handed to `MoveTo` through `GoalDelegationAdapter`) | decides: Valve's brain; executes: Valve's aim and fire code, invoked by the brain | **DRIFT** for owned bots when run after the directive |
| Observe fixture | `N5_OBSERVE_FIXTURE=1` | on | Valve's brain; our replica runs as a shadow and is only logged | Valve's navigator, invoked by the brain | Valve's brain and its execution code | benchmark (permitted) |
| Replica CONTROL (run 183) | `+ N5_REPLICA_CONTROL=1`, `N5_VALVE_REPLICA=1`, `N7_VALVE_PICK_LOS=1`, `N5_NATIVE_BRAIN_OBSERVE=1`, team 2 `delegation` | on (seating requires it) | replica of Valve's brain for team 2 (schedule, goal, enemy), which is our code; Valve's brain on Hold, Yield and re-selection, and for team 3 | Valve's navigator, invoked by our `MoveTo` with the replica goal on Move orders | decides: Valve's brain; executes: Valve's aim and fire code, invoked by the brain | **DRIFT** for team 2 |

**SUPPORTED** (`FirstBot.cs:90-162,165-221`, `FirstBot.LeashingFixture.cs:45-109`, `FirstBot.ObserveFixture.cs:6-36`, `ReplicaControl.cs:12-20`, `LeashingNativeController.cs:138-139`).

Two gating facts surprise readers. First, the AI-off leash mode does not use our own path follower: its locomotion is Valve's navigator, invoked by our code through the Deadworks bindings with the brain off, and our code decides everything and executes view and attack buttons. This is the split the design goal asks for in movement; whether `MoveTo` with AI off re-engages any brain decision-making is **UNKNOWN** (see the questions at the end of this chapter). Our own follower (`Walk`, `LeashingNativeController.cs:634-683`) is reached only from the native-aim path with the `ours` executor (`LeashingNativeController.NativeAim.cs:194-197`). **SUPPORTED**. Second, the CONTROL launch guard refuses to seat team 2 unless native aim is on (`src/Utility/ValveReplica/ReplicaSeating.cs:9`, with the native-aim condition at `:12`: "native AI stays ON; Delegation requires it"; called from `ReplicaControl.cs:229-230`), so in every CONTROL run the brain is on and decides aim and fire. **SUPPORTED**. Every CONTROL run is post-directive, so this coupling makes every CONTROL run **DRIFT** for team 2.

### Run 183's configuration

Run 183's effective non-zero switches, from its `N5_CONFIG_RECEIPT` (**DEMONSTRATED**, run 183 `diagnostics.log` row 1) and its plan file (`_scratch/n5-run183/attempt-REF-6v6-2026.11.30-11.00.56/plan.json`):

| Group | Switches set |
|---|---|
| Fixture | `N5_LEASHING_SLICE=1`, `N5_M1_SIX_V_SIX=1` (12 seats), `N5_PROBE_AUTOSTART=1`, `N5_LEASH_TEAM2_EXECUTOR=delegation`, `N5_LEASH_TEAM3_EXECUTOR=valve`, personas `leash-aggressive` / `leash-cautious`, `N5_RUN_SECONDS=3000` |
| Native aim | `N5_LEASH_NATIVE_AIM=1` |
| Replica | `N5_NATIVE_BRAIN_OBSERVE=1`, `N5_VALVE_REPLICA=1`, `N5_REPLICA_CONTROL=1`, `N7_VALVE_PICK_LOS=1`, `N5_REPLICA_GOAL_NAV_SNAP=1`, `N5_REPLICA_ARRIVAL_COMPLETES=1`, `N5_REPLICA_WORKING_LANE=1`, `N5_REPLICA_YIELD_ENDS=1`, `N5_REPLICA_ASSUMED20_ZIPLINE=1`, `N5_VALVE_REPLICA_NATIVE_FRONT_DROP=1`, `N5_VALVE_REPLICA_FRONT_DROP_UP_TRACE=1` |
| Kill switches | `REPLICA_DISABLE_BUY=1`, `REPLICA_DISABLE_ABILITIES=1` |
| Evidence only | `N5_EVIDENCE_PRIORITY`, `N5_ADMISSION_RECEIPT`, `N5_WALKER_DAMAGE_EVIDENCE`, `N5_ZIPLINE_OBSERVE`, `N5_ZIPLINE_METRICS`, `N5_NATIVE_OBSERVE_EXTRA`, `N5_NATIVE_LANE_MARKERS`, `N5_PERF_PROFILE`, `N5_RUN60_OBSERVATIONS`, `N5_OUTCOME_DEMO` (=1), file paths |

The plan sets 186 variables; 151 of them are `0`, including every persona feature flag (phase gate, roaming, camps, runes, ending content, tower trade, target choice, hold delivery, our own zipline, unstick, reload and aim).

## 5. Where functionality comes from

The category **DELEGATED** in this table means "executed by Valve's code". It does not by itself say who decides. Each DELEGATED row therefore states whether our code invokes the Valve routine (the arrangement the design goal welcomes) or whether Valve's brain decides and invokes it (a violation, and **DRIFT** in post-directive control runs).

| Function | Category | Where | Evidence |
|---|---|---|---|
| Hosting .NET in the server, plugin callbacks, entity wrappers, typed schema views, traces, nav queries, bot creation, ConVars, usercmd protobufs | DEADWORKS-PROVIDED | `DeadworksManaged.Api`, `DeadworksManaged.Game` | SUPPORTED (references in `FirstBot.csproj`) |
| Bindings into Valve's brain: `MoveTo`, `Stop`, `SetEnemy`, `SetSchedule`, `ApplyMovement`, `Schedule`, `Enemy` | DEADWORKS-PROVIDED access to DELEGATED behaviour | used at `ValveAimResearchAdapter.cs:41,73`, `StopSeam.cs:16`, `Delegation.cs:60`, `LeashingNativeController.cs:585,591` | SUPPORTED |
| Path finding, steering, traversal, stuck recovery in every mode with native aim, and locomotion in the AI-off leash mode | DELEGATED execution: Valve's navigator, invoked by our code via `MoveTo` / `ApplyMovement`. With native aim the brain is on, so the order passes through its schedule machinery and the brain may override it; in the AI-off leash mode the brain is off | Valve navigator via `MoveTo` / `ApplyMovement` | SUPPORTED |
| Aim, firing, ability casting, item buying, ability level-up in native-aim and CONTROL modes | DELEGATED decision and execution: Valve's brain decides and invokes its own execution code (brain on; **DRIFT** in post-directive control runs) | Valve brain; our ports are off (`REPLICA_DISABLE_*`, flags `0`) | SUPPORTED; DEMONSTRATED that abilities fired (548 `N5_NATIVE_ABILITY_COUNTS` rows) |
| Fixtures (seat planning, bot creation, lane assignment), AI guard, evidence journal, decision trace, config receipt | INFRASTRUCTURE / DIAGNOSTIC (ours) | `FirstBot.*`, `LeashAiGuard`, `EvidenceJournalWorker`, `Decision/Trace` | SUPPORTED |
| Per-bot perception with observer range, FOV, LOS traces, field admission | INDEPENDENT | `PolicyPerception`, `TeamKnowledge`, `DeveloperPerception`, `Model/Perception.cs` | SUPPORTED |
| Persona utility: candidate targets, threat fields, position scoring, three leash activities, phase content, and the 71 policy files of `Bot.Utility` | INDEPENDENT | `LeashingNativeController.*`, `Decision/*`, `src/Utility/*.cs`, `src/Perception/*` | SUPPORTED |
| Our aim motors | INDEPENDENT (`CoupledMotor`) and REPLICATED from a written decode (`ValveAimMotor`) | `Decision/Motor/` | SUPPORTED; not used in run 183 |
| Movement request cadence (legs, arrival, stall retry, reassert) on top of Valve's `MoveTo` | INDEPENDENT logic around DELEGATED execution (our code invokes Valve's navigator) | `Decision/Motor/GoalDelegationAdapter.cs` | SUPPORTED |
| Schedule selection ladder, scheduler, director front, push-lane stand, retreat, zipline gate, enemy pick and retention | REPLICATED | `src/Utility/ValveReplica/*`, hosted by `NativeBrainObserver` and `ReplicaControl` | SUPPORTED; in-game behaviour is the subject of [chapter 5](D30_05_replica-side-by-side.md) and [chapter 7](D32_07_status-and-evidence.md) |
| Replica aim model (`ValveAim`), gun and reload (`ValveGun`, `ValveReload`), shop and ability choosers (`ValveShop`, `ValveAbilityChooser`), enemy chooser (`ValveEnemyChooser`), steering and traversal (`ReplicaSteering`, `ReplicaTraversal`), zipline tasks (`ValveZiplineTasks`) | REPLICATED, **not wired** | `src/Utility/ValveReplica/` | SUPPORTED: no FirstBot file references these types; only tests do |
| Raw native field reads (brain words, enemy memory, game rules) at decoded offsets, version-guarded to builds 6882 and 6883 | INDEPENDENT code over REPLICATED knowledge | `NativeFieldReader.cs`, `src/Utility/ValveReplica/ValveNativeFields.cs` | SUPPORTED; build guard DEMONSTRATED (run 183 `N5_VERSION_PROBE` `"allowed":[6882,6883]`) |

## 6. LeashingNativeController

![LeashingNativeController and collaborators](../diagrams/c-leash-controller.svg)

### What it is

`LeashingNativeController` is an `internal static partial class` (`LeashingNativeController.cs:22`). Its state is a set of static dictionaries: `Actors` (one `Actor` per owned bot, `:120`), `Controllers` (controller handle to team, lane and life), a `WorkScheduler` and a `DecisionTraceWriter` (`:129-130`). The nested `Actor` class (`:31-119`) holds about 150 fields: persona JSON, the `LeashScene` (what the activity sees), the `Belief` store, option arrays, the activity runner, the delegation adapter, aim motors, hot-stove state, hold, zipline, rune and many per-feature counters. Every partial file adds fields and static methods to the same class, so any feature can read and write any other feature's state. There is no interface between features. **SUPPORTED**.

"Leash" is the team's word for the scope of this slice: keep a bot near its lane and behind its wave front, pressure structures when safe, and retreat to heal (`Decision/Activities/LeashingActivities.cs:143-147`, `LeashingScope`). A **persona** is an embedded JSON profile (`config/personas/leash-*.json`, two exist: aggressive and cautious) that sets standoff distance, target weights, health and danger profiles, hot-stove thresholds and motor parameters. Each team gets one persona (`Decision/Fixtures/LeashingFixture.cs:35-41`). A **seat** is one fixture slot: team, lane, ordinal (`LeashingSeat`, `Decision/Fixtures/LeashingFixture.cs:6-21`); with `N5_M1_SIX_V_SIX=1` there are two seats per lane per team, 12 in total. An **executor** is the movement mechanism chosen per team: `Ours`, `Valve` or `Delegation` (`LeashMovementExecutor`, same file `:4`). **SUPPORTED**.

### Lifecycle

1. `Register` (`LeashingNativeController.cs:131-155`) creates an `Actor` the first time `FirstBot.ComposeForFrame` passes an owned pawn with an intended lane (`FirstBot.cs:275`, just before `Apply`). It loads the persona resource, resolves the executor (with CONTROL, team 2's comes from `ReplicaSeating.Team2Executor`, `:138`), refuses `Delegation` without native aim (`:139`) and logs `N5_PERSONA_LOADED` and `N5_LEASH_REGISTER`. Run 183 registered six actors, all team 2 with executor `Delegation` (**DEMONSTRATED**, 6 `N5_PERSONA_LOADED` rows, 6 `N5_LEASH_REGISTER` lines). Team-3 seats were added natively and never registered (`FirstBot.LeashingFixture.cs:77-84`).
2. `Pump` (`:169-186`) runs once per tick: marks each actor dirty every 0.2 s and lets `WorkScheduler.TryRun` hand out one actor per tick to `Plan`. In AI-off mode, if native AI is found on, all activities are yielded instead (`:172`).
3. `Plan` (`:204-425`) is the decision step (section 8).
4. `Apply` (`:494-632`) runs per bot per frame from `FirstBot.ComposeForFrame` and executes the current decision (section 9).
5. `ApplyNativeInput` (`LeashingNativeController.NativeAim.cs:267-316`) runs inside the usercmd hook in native-aim mode.
6. `Damage` (`:723-749`) receives modifier events; `Deleted` and `Reset` clean up; `Finish` (`:722`) writes summaries at shutdown.

### Size and gating, by area

The 73 partial files group into nine areas. "Run 183" says whether the area's code did any work in run 183, judged from its switches and from rows in run 183 `diagnostics.log`.

| Area | Partial files (suffix after `LeashingNativeController.`) | Example switches | Run 183 |
|---|---|---|---|
| Core loop and trace | `cs` (750 lines) | `N5_LEASHING_SLICE`, executors, `N5_LEASH_TRACE_FILE`, `N5_LANE_TOWER_EDGE`, `N5_PRESSURE_NEEDS_TARGET` | live |
| Native-aim execution and executors | `NativeAim`, `Delegation`, `StopSeam`, `NullLegDelegation`, `ValveRouteGuard`, `OwnArrival`, `HoldDelivery`, `HoldMantleBlock`, `HoldProgress` | `N5_LEASH_NATIVE_AIM`, `N5_HOLD_DELIVERY`, `N5_OWN_ARRIVAL_INHIBIT`, `N5_OWN_NULL_LEG_DELEGATION`, `N5_VALVE_ROUTE_GUARD` | `NativeAim`, `Delegation`, `StopSeam` live (9,167 `N5_DELEGATION_RECEIPT`); rest off |
| Own execution on the AI-off path, and emergencies | `BAim`, `OwnReload`, `OwnUnstick`, `OwnZipline`, `PlinthClimb`, `GuardianGoalGuard`, `CurseWave`, `TowerAggro` | `N5_B_AIM`, `N5_OWN_*`, `N5_PLINTH_CLIMB`, `N5_CURSE_WAVE_EMERGENCY`, `N5_TOWER_AGGRO_ESCAPE` | off (emergencies are also skipped under CONTROL, `:499-500`) |
| Common utility and positioning | `CommonUtility`, `PositionValue`, `Structures`, `StructureReentry`, `HotStove`, `RetreatSafety`, `GuardianStand`, `SafeArea`, `Bearing`, `LaneEdge`, `LanePush`, `TankedTower`, `TowerWindow` | `N5_HOT_STOVE_DPS_RELEASE`, `N5_RETREAT_*`, `N5_ESCAPE_*`, `N5_GUARDIAN_RAISED_STAND`, `N5_TANKED_TOWER_NOT_DIVE` | `CommonUtility`, `PositionValue`, `Structures`, `HotStove`, `Bearing` live inside `Plan` (5,912 `N5_POSITION_VALUE`, 18,334 `N5_ADMITTED_BEARING`); hot-stove cancellation suppressed under CONTROL |
| Selection adjustments | `AntiOscillation`, `KillPreference`, `SwitchCost`, `OpenSetHold`, `OneValue`, `OneValueEngagements`, `UtilityWinner`, `ChooserPriority` | `N5_ANTI_OSCILLATION`, `N5_KILL_PREFERENCE`, `N5_SWITCH_COST*`, `N5_OPEN_SET_HOLD`, `N5_ONE_VALUE_UNIT`, `N5_CHOOSER_PRIORITY` | only the `UtilityWinner` diagnostic (17,733 rows) |
| Targeting and fights | `TargetChoice`, `KillConfirmChase`, `HeroFinisher`, `LaningPlay`, `SustainedFire`, `TowerTrade`, `TowerDamageLimit`, `TowerDamageRange` | `N5_TARGET_CHOICE`, `N5_CHASE_*`, `N5_FIGHT_*`, `N5_LANING_PLAY`, `N5_SUSTAINED_*`, `N5_TOWER_TRADE_FIX` | off |
| Phase content (roam, camps, runes, souls, urn, mid boss, ending, base, zipline travel) | `PhaseGate`, `Roaming`, `Progression`, `Camps`, `CampNoHold`, `Runes`, `RunePlatform`, `RunePickupTelemetry`, `Souls`, `Urn`, `MidBoss`, `Ending`, `EndingFinish`, `EndingTuning`, `BaseAssault`, `BaseUnderAttack`, `ZiplineTravel` | `N5_PHASE_GATE` and 52 more | off (with `N5_PHASE_GATE=0` only the three legacy options are scored) |
| Abilities and purchases | `AbilityPort`, `AbilityLevelUp`, `Purchases`, `Purchases.NativeHook` | `N5_ABILITY_PORT`, `N5_ABILITY_LEVELUP`, `N5_BUY*`, `REPLICA_DISABLE_*` | off |
| Evidence only | `AbilityEvidence`, `AdmissionReceipt`, `WalkerDamageEvidence`, `ZiplineWitness`, `ZiplineMetrics` | `N5_EVIDENCE_PRIORITY`, `N5_ADMISSION_RECEIPT`, `N5_WALKER_DAMAGE_EVIDENCE`, `N5_ZIPLINE_OBSERVE`, `N5_ZIPLINE_METRICS` | live (548 `N5_NATIVE_ABILITY_COUNTS`, 578 `N5_WALKER_DAMAGE_COVERAGE`, 3,607 `N5_ZIPLINE_NATIVE`) |

Area membership and switches are **SUPPORTED** (each file's `GetEnvironmentVariable` reads); run-183 activity is **DEMONSTRATED** where a row count is given and **SUPPORTED** (switch value `0`) otherwise.

Gating is entangled. Three examples: `HotStoveDpsReleaseEnabled` also requires `!ReplicaDisable.Abilities` (`LeashingNativeController.HotStove.cs:11`), so the abilities kill switch changes hot-stove behaviour; `TradeCaptureEnabled` is true when either `N5_TOWER_TRADE_FIX` or the hero-finisher flag is on (`TowerTrade.cs:17`); and the order of score adjustments before selection is itself load-bearing, as comments at `LeashingNativeController.cs:393-400` record (for example "LAST score adjustment before Select (run 116: 0 lifts when applied before anti-oscillation)"). The number of reachable flag combinations is not bounded by any test. **SUPPORTED**.

## 7. How our code observes the game

![Perception layer](../diagrams/c-perception.svg)

There are two separate observation paths, with different rules.

**Our policy perception (fair-play model).** `PolicyPerception.Capture` (`PolicyPerception.cs:90`) is documented as "the only native-entity -> policy entry point" (`:8`). For one owned bot and a candidate list it builds a `PolicyFrame` (`Model/Perception.cs:119`): self, plus each candidate as an `ObservedEntity` whose fields are kept only if admitted. Admission goes through `TeamKnowledge.Observe` / `ObserveAction` and their common `Check` (`TeamKnowledge.cs:109-146`): an observer range of 2,500 units (`:62`), a configurable field of view (`DeveloperPerception`, `N5_DEV_FOV`), a per-actor line-of-sight trace budget, and a maximum native age of 0.25 s. The line-of-sight test is an engine trace through Deadworks (`DeveloperPerception.ObserveFrom` to `NativePlanningSight.Observe`, `DeveloperPerception.cs:26-36`). `PolicyFields.Scope` strips non-admitted fields (`Model/PolicyFields.cs:12`). Candidates come from identity indexes (`NativeCandidateInventory.For`), filtered to own team, structures, or within 2,500 units (`LeashingNativeController.cs:209-210`). `Belief.Capture` copies the frame into `Estimate` values carrying source, age and spread, behind a lease that expires on the next rebuild (`Decision/Belief.cs:11-51`). Firing uses a fresh, separate proof each frame: `PolicyPerception.CaptureFiring` returns a `FiringLease` (`PolicyPerception.cs:173`, `Decision/Motor/CoupledMotor.cs:71`). **SUPPORTED**; this path ran in run 183 (29 `N5_PERCEPTION_CAPTURE_COST` lines in `server.log`, **DEMONSTRATED**).

**The observer and replica inputs (not fair-play).** `NativeBrainObserver` reads Valve's brain directly: schedule name, task index and status, enemy, through the Deadworks schema views (`NativeBrainObserver.cs:759-765`), and many more fields by raw `Marshal.Read*` at offsets decoded from Valve's binary (`NativeFieldReader.cs`; `NativeBrainObserver.cs:55-56` is an example at `+0x2f1` and `+0xc40`). It builds unit lists of all live troopers and heroes on the map (`:539-551`), not limited to what the bot could see. The replica also uses its own line-of-sight probe (`NativePickLos`, `N7_VALVE_PICK_LOS`) and a ground-drop trace (`NativeFrontDrop`). Under CONTROL, `ReplicaControl.cs:8-9` states rule C4: "nothing Valve's brain WROTE ... feeds an order", and lists the brain reads that still do (`ValveBrainInputsStillRead`, `:119`). **SUPPORTED**.

`WorldSnapshot`, `SoulObserver` and similar observers read the full server state for evidence only; they are documented as not policy inputs (`WorldSnapshot.cs:10`, `SoulObserver.cs:7`). That they are never read by policy code was not verified call by call (**UNKNOWN** beyond the comments).

## 8. How our code decides

### Persona utility (`Plan`)

`Plan(actor, pawn)` (`LeashingNativeController.cs:204-425`) runs at most once per tick for one actor, about every 0.2 s per actor:

1. `Own` refreshes self state, binds weapon range and damage from the weapon's VData once, and updates the hot-stove view (`:187-203`). "Hot stove" is a damage-rate trigger: if applied damage over a short window passes a fraction of max health, the bot treats its current spot as hot and prefers escape points (`Decision/Positioning/HotStove.cs`, thresholds validated at `:10`).
2. Candidate gathering and sorting (`:207-233`), then `PolicyPerception.Capture` and `Belief.Capture` (`:234-235`).
3. Lane facts: the grounded own-wave front along the lane, own and enemy guardian positions (`:236-242`). In Deadlock a Guardian is the first tower in a lane, a Walker the second, a Patron the base core; these are game structures, not code.
4. Combatants and targets: each admitted hero, trooper or structure becomes a `Combatant` with prior DPS and range, and enemies in range become `LeashTarget`s (`:252-278`).
5. Threat field at self (`Fields.At`, `:281`), lane reference point behind the front (`:283-314`), eight position proposals plus escape proposals (`:315-316`).
6. `PreparePoints` snaps proposals to the navmesh with `Nav.GetNearestPoint` and scores structure danger (`:426-450`); `ChoosePoint` picks a lane point, a tower point and a retreat point with `PositionalScorer` (`:451-492`).
7. Three options are scored, one per activity: LanePresence, PressureStructure, RetreatHeal (`:329-390`), each from position value, target opportunity, health and threat terms (`LeashActivityScoring.Score`).
8. Flag-gated phase offers and score adjustments (`:392-400`), then `UtilitySelector.Select` (`:401`).
9. The winner is committed: either a phase plan (`:405-409`) or one of the three activities through `ActivityRunner.Select` (`:422`); a decision trace and receipts are written (`:424`).

The activity itself is thin: `LanePresence`, `PressureStructure` and `RetreatHeal` all delegate to `LeashExecutionPort.Tick`, which turns the scene's chosen point and target into a `LeashCommand` (stand point, face point, target, move and fire requests) each frame (`Decision/Activities/LeashingActivities.cs:88-147`). **SUPPORTED**.

All of this is **INDEPENDENT** work. Its quality in game is outside this chapter; see [chapter 7](D32_07_status-and-evidence.md).

### Replica of Valve's brain

![Replica host and pure library](../diagrams/c-replica-host.svg)

The replica's decision runs inside `NativeBrainObserver.Observe`, not inside `LeashingNativeController`:

1. Every frame, for every owned bot and every observe or reference seat, the observer reads Valve's state, captures the replica's input state (`CaptureC`), steps the replica's own enemy choice (`ReplicaControl.StepEnemy`, `ReplicaControl.cs:130-143`) and tallies control statistics (`Tally`, `:86-116`) (`NativeBrainObserver.cs:752-793`).
2. `ReplicaControl.Due` asks the replica's own `ValveScheduler` whether the current schedule would end on this frame (`ReplicaControl.cs:155-164`). Valve's CAI reselects only when a schedule ends, by completion, failure or an interrupt; the replica copies that (`src/Utility/ValveReplica/ValveScheduler.cs:2-14`).
3. On an emitted row or a due frame, `ValveHostedThink.Think` hosts the director facts (lane front, push-lane goal, defend-base dispatch, lane flags) through `ValveReplayHost` and evaluates the ladder through `ValveShadow` (`NativeBrainObserver.cs:865`, `ValveHostedThink.cs:26-45`).
4. If due, `ReplicaControl.Select` ticks the scheduler, which reselects through `ValveScheduleLadder` (rules 01 to 18 as decoded; rule 06 is the director pre-pass), and maps the new schedule with `ValveControlPlan.Plan` to one order: **Move** with a goal (PUSH_LANE or RETREAT_WALK with a hosted goal), **Hold** (idle, wait, fail) or **Yield** (anything the replica does not host). Hold and Yield issue no move, so Valve's brain, which is on, decides for the bot until the next order (section 1, item 7). It stores the order and writes `N5_REPLICA_CONTROL_ORDER` (`ReplicaControl.cs:192-212`; `src/Utility/ValveReplica/ValveControlPlan.cs:19-37`).

Several declared host assumptions shape these orders and are not Valve behaviour: Hold and Yield re-check after 2.0 s, a Move times out after 120 s, retreat home is a substitute point, and the re-evaluate flag is declared false (`ReplicaControl.cs:48-57`). **SUPPORTED**.

## 9. How decisions become actions

### Native-aim path, as in run 183

`Apply` checks the two emergencies (skipped under CONTROL, `LeashingNativeController.cs:499-500`) and, with native aim on, calls `ApplyNativeAim` (`:501`). In order (`LeashingNativeController.NativeAim.cs:95-266`):

1. Ability, level-up, rune-melee and mid-boss planners run and return early when their switches are off (`:97-98`).
2. Utility and hot-stove cancellations are skipped under CONTROL (`:100`, `:109`).
3. `SetNativeEnemy` (`:58-92`) picks the enemy to impose. Without CONTROL it is our focus (or a rune or soul orb). Under CONTROL on a Delegation actor it is the replica's enemy, or none (`:67-72`). With a choice, `ValveAimResearchAdapter.TickTarget` reads Valve's current enemy and calls `brain.SetEnemy` only when they differ (`ValveAimResearchAdapter.cs:19-60`, call at `:41`). With no choice, nothing is written and Valve's brain picks ("native free"). Run 183 wrote 10,221 `N5_NATIVE_TARGET_RECEIPT` rows (**DEMONSTRATED**).
4. `ActivityRunner.Tick` produces the persona's `LeashCommand`; under CONTROL it is replaced by `ReplicaControl.Command` (Move: stand = replica goal, move requested; Hold or Yield: no stand, no move) or by `NoOrderCommand` before the first order of a life (`:116-118`; `ReplicaControl.cs:266-273`).
5. Rune-platform, urn, hold and zipline-travel interceptions are checked (`:127-171`); all are off in run 183.
6. For a Delegation actor, `ApplyDelegatedMovement` (`LeashingNativeController.Delegation.cs:17-106`) asks `GoalDelegationAdapter.Update` for an action. A `MoveTo` order goes through `ReplicaGoalSnap.Resolve` (navmesh snap of the goal when `N5_REPLICA_GOAL_NAV_SNAP=1`) and `ValveAimResearchAdapter.RequestValveMove`, which calls `brain.MoveTo(goal, run, tolerance)` (`:51-54`; `ValveAimResearchAdapter.cs:66-75`). A `Stop` order calls `brain.Stop()` through `CancelNativeOrder` (`:56-58`; `StopSeam.cs:16,46-48`). The adapter's `Arrived` and `NativeRefused` outcomes are fed back to the replica (`:38-39`). In run 183 the six actors issued between 328 and 804 `MoveTo` and between 48 and 106 Stop requests each, 31.7 to 77.7 `MoveTo` per minute (**DEMONSTRATED**, `N5_MOVE_REQUEST_SUMMARY` rows).
7. For the `ours` and `valve` executors (not used in run 183), `:177-265` either runs our own path follower and injects axes into Valve's command, or hands the goal to `MoveTo` with debounce.

In the usercmd hook, `ApplyNativeInput` (`:267-316`) repeats `SetNativeEnemy` in the "command" phase (`:275`) and, for Delegation, only observes the command (`ValveAimResearchAdapter.ObserveCommand`, `:114-121`), writing nothing to it. The comment at `:315` states it: no view write, no `ApplyMovement`, no custom aim, no firing veto. **SUPPORTED**.

### AI-off path (leash without native aim)

![AI-off leash data flow](../diagrams/c-dataflow-leash-aioff.svg)

`Apply` (`LeashingNativeController.cs:502-631`) takes a fresh firing proof for the focus, ticks the activity, optionally routes through our own zipline trip and hold delivery, computes view and fire readiness with `CoupledMotor` (or `ValveAimMotor` when `N5_B_AIM=1`), then asks Valve's navigator to move (`brain.MoveTo`, `:585`) and to fill locomotion axes (`brain.ApplyMovement`, `:591`). Here our code is the caller of Valve's execution code and native AI is off. It then overwrites view angles with ours (`:596`), adds optional climb and unstick inputs, and sets Attack only when the fresh intent, the firing proof and the motor's readiness agree (`:603-611`). `FirstBot` stores the result as a `ScalarCommandIntent` valid for two ticks (`FirstBot.cs:362-364`) and writes it into the bot's real usercmd in `OnProcessUsercmdsCore` (`FirstBot.cs:247-269`). **SUPPORTED**. No run of this mode was examined for this page.

### Who controls each channel in run 183

Each cell says who decides and who executes. **DRIFT** marks team-2 channels where Valve's brain decided for a bot our code controls (run 183 is post-directive). Team 3 is Valve's side and is not labelled drift.

| Channel | Team 2 (seated on Delegation) | Team 3 (reference) | Evidence |
|---|---|---|---|
| Schedule selection | Decides: the replica (our code) on Move orders; Valve's brain otherwise. The brain's scheduler keeps running. A `MoveTo` puts the brain into a forced-go schedule (`SCHED_FORCED_GO`, seen in delegation receipts), which the brain can end by re-selecting; the adapter then re-sends the goal (`DelegationReason.ForcedGoEndedNativeReselect`, the team's "reason 17"). The replica runs its own parallel schedule. **DRIFT** (brain re-selection) | Valve's brain | SUPPORTED (`ReplicaControl.cs:6-7`; `Delegation.cs:33`; `GoalDelegationAdapter.cs:6`) |
| Goal point | Decides: replica goal on Move; Valve's brain's own goal on Hold, Yield and before the first order (**DRIFT**) | Valve's brain | SUPPORTED; order mix DEMONSTRATED (section 1, item 7) |
| Path finding and steering | Executes: Valve's navigator, invoked by our `MoveTo` on Move orders and by the brain otherwise | Valve's navigator, invoked by the brain | SUPPORTED |
| Enemy | Decides: replica pick via `SetEnemy` when it differs, else Valve's brain (**DRIFT** where the brain picks) | Valve's brain | SUPPORTED |
| View, aim, firing, reload | Decides: Valve's brain (**DRIFT**). Executes: Valve's aim and fire code, invoked by the brain | Valve's brain and its execution code | SUPPORTED (`NativeAim.cs:315`) |
| Abilities, level-up, buying | Decides: Valve's brain, our ports off (**DRIFT**). Executes: Valve's cast and purchase code, invoked by the brain | Valve's brain and its execution code | SUPPORTED; ability events DEMONSTRATED |
| Global brain ConVars | `stop_shooting_los_time` set to 0 by our guard | same (global) | DEMONSTRATED (section 3) |

## 10. The complete per-frame trace

![Call graph from the per-frame entry](../diagrams/c-callgraph-gameframe.svg)

The hops below follow one game frame in the run-183 configuration. Each is **SUPPORTED** by the cited line.

| # | Hop | Location |
|---|---|---|
| 1 | Deadworks calls `OnGameFrame` on each plugin; `N5PluginBase` measures and forwards | `N5PluginBase.cs:25-30` |
| 2 | `FirstBot.OnGameFrameCore`: recording control, run-length stop, AI guard every 5 s | `FirstBot.cs:370-403` |
| 3 | Autostart adds the 12-seat fixture once (team 3 natively, team 2 owned) | `FirstBot.cs:405-411`; `FirstBot.LeashingFixture.cs:45-109` |
| 4 | `PlanCommandIntents` | `FirstBot.cs:340` |
| 5 | `ControllerHost.Pump` to `LeashingNativeController.Pump` to `Plan` for one actor | `FirstBot.cs:343`; `src/Host/LegacyControllerHost.cs:16`; `FirstBot.Composition.cs:15`; `LeashingNativeController.cs:169-186` |
| 6 | Perception capture and belief inside `Plan` | `LeashingNativeController.cs:234-235`; `PolicyPerception.cs:90` |
| 7 | Scoring, selection, activity commit | `LeashingNativeController.cs:281-424` |
| 8 | `ReplicaControl.CheckSeating` (once per run writes `N5_REPLICA_CONTROL_SEATED`) | `FirstBot.cs:344`; `ReplicaControl.cs:234-254` |
| 9 | For each owned, ready pawn: `ComposeForFrame` to `LeashingNativeController.Apply` | `FirstBot.cs:346-360,271-275`; `LeashingNativeController.cs:494` |
| 10 | `ApplyNativeAim`: `SetNativeEnemy` to `brain.SetEnemy` when needed | `NativeAim.cs:116,58-92`; `ValveAimResearchAdapter.cs:41` |
| 11 | Persona command replaced by the replica order | `NativeAim.cs:117-118`; `ReplicaControl.cs:266-273` |
| 12 | `ApplyDelegatedMovement`: `GoalDelegationAdapter.Update`, then `brain.MoveTo` or `brain.Stop` | `NativeAim.cs:172-175`; `Delegation.cs:36-58`; `ValveAimResearchAdapter.cs:73`; `StopSeam.cs:16` |
| 13 | A `ScalarCommandIntent` is stored per controller slot | `FirstBot.cs:362-364` |
| 14 | `ControllerHost.EndFrame` flushes the decision trace | `FirstBot.cs:367`; `LeashingNativeController.cs:721` |
| 15 | (separate plugin) `NativeBrainObserver.OnGameFrameCore` observes each bot; on a due frame the replica selects the next order | `NativeBrainObserver.cs:505-528,752-866`; `ReplicaControl.cs:192-212` |
| 16 | (usercmd hook) `ApplyNativeInput`: `SetNativeEnemy` again; command observed, not changed | `FirstBot.cs:238-245`; `NativeAim.cs:267-316` |
| 17 | (modifier events) damage feeds hot stove, structure memory and the parameter budget | `FirstBot.cs:504`; `LeashingNativeController.cs:723-749` |

![Observer call graph](../diagrams/c-callgraph-observer.svg)

![Other callbacks](../diagrams/c-callgraph-callbacks.svg)

![Run-183 data flow](../diagrams/c-dataflow-control.svg)

The two halves of CONTROL meet only through `ReplicaControl`'s static `State` dictionary: the observer writes `Order` in step 15, and the controller reads it with `TryOrder` in steps 10 and 11. There is no queue, revision check or frame stamp on the order itself; the controller stamps the actor, tick and epoch when it builds the command (`ReplicaControl.cs:262-273`).

## 11. Tests and what they reach

No test project references `FirstBot.csproj`, and no test loads `FirstBot.dll`, because it needs the Deadworks runtime. Tests reach FirstBot code in two ways: by linking individual `.cs` files that compile without Deadworks (for example `GoalDelegationAdapter.cs`, `ValveAimMotor.cs`, `HoldDeliveryState.cs`, the `Decision/**` and `Model/*` trees), and by reading FirstBot source files as text and asserting on their content. About 50 of the 166 files in `tests/TargetChoice.Tests` call `File.ReadAllText` or `ReadAllLines`, and `FirstBot.cs`, `FirstBot.LeashingFixture.cs`, `FirstBot.ObserveFixture.cs`, `NativeBrainObserver.cs` and `ValveReplicaFlag.cs` are among the paths read. A third route is a generated extract: a script copies exact production methods into `Subject.Generated.cs` and compiles them against stubs (`tests/Replay`, `tests/ExecutorIndependence`, `tests/PerceptionParity`, `tests/CombinedHoldArrival`). Source-text tests confirm that a line exists, not that it runs, and they go stale silently: `tests/Step2.Tests` asserts that `LeashingNativeController.cs` contains `RefreshStructureHazards(a,frame,pawn,CaptureMovementRoute(a));`, but at 3f7f431 line 250 reads `RefreshStructureHazards(a,frame,pawn);`, so that test cannot pass as written. The pure libraries (`Bot.Utility`, `Bot.Perception`) are referenced as projects and tested as code. **SUPPORTED** (csproj `Include` items and test sources). The team reports 1,865 passing test cases on 3f7f431 (**ASSUMED** here: the count is from team mail; no test was run for this page). The [class inventory](../reference/D37_03_class-inventory.md) lists every test project.

## 12. Where team documents and the source disagree

| Team statement | Source at 3f7f431 | Label |
|---|---|---|
| Feature matrix, section 2: movement executes through `GoalDelegationAdapter.cs` and `LeashingNativeController.Delegation.cs`, "our homebrew pathing". Row 4.2: "our homebrew nav / pathing stands in ... no Valve code runs on team 2". | The Delegation executor hands goals to Valve's `brain.MoveTo`; Valve's navigator finds paths and steers. `ReplicaControl.cs:6-7`: "Valve's own brain keeps running underneath and still owns path finding, steering, view, aim and fire." The movement-delegation reference says the same: "Valve's movement executor driven by our utility's goals, not a reimplementation" (`docs/2026.11.26-04.44_reference_movement-goal-delegation.md`). Run 183 logged `"nativeAi":"ON for everyone"`. The contradiction is a misdescription of the execution route. Under the design goal, Valve's navigator executing our goals is acceptable. The real defect is that the brain is running underneath: it decides view, aim, fire, abilities and buying, and re-selects its own schedules over our orders (**DRIFT**, post-directive). | Matrix claim contradicted: SUPPORTED and DEMONSTRATED |
| Feature matrix, section 2: aim goes through `ValveAimMotor.cs`, `BAim.cs`, `NativeAim.cs`. | `ValveAimMotor` runs only on the AI-off path with `N5_B_AIM=1`. `NativeAim.cs` does not aim; it sets the enemy and observes the command (`:315`), so in native-aim modes the brain decides aim and fire. The replica's own aim model `ValveAim` is not called by FirstBot at all. | SUPPORTED |
| Modular plan (2026.11.26-17.39): Perception, Reactive Utility, Movement and Aim modules behind contracts, with Valve and homebrew backends and a Deadworks engine project. | Only `Bot.Contracts`, `Bot.Perception`, `Bot.Utility` and a four-call `Bot.Host` exist. No Movement, Aim, backend or engine project exists. The 27 module interfaces have no implementations. The live control flow is the static controller. | SUPPORTED |
| Modular plan, code-read table: net-value positioning is enabled only for Delegation. | Now enabled for every executor whenever own pose is known (`LeashingNativeController.PositionValue.cs:10`). The plan's table is stale. | SUPPORTED |
| Run reports describe team 3 as Valve's untouched reference. | Team 3's bots are unowned and receive no commands, but our guard changes the global `citadel_bot_brain_stop_shooting_los_time` from 0.5 to 0 for the whole server in native-aim runs. | SUPPORTED and DEMONSTRATED (run 183) |
| Code-path guide v2 (written at 53595ef) cites line numbers such as `ReplicaControl.cs:194`, `:197`, `NativeBrainObserver.cs:789`. | Many have moved at 3f7f431 (for example `SeatingRefusal` is now `ReplicaControl.cs:229`, `CheckSeating` `:234`); the described logic is still present. | SUPPORTED |

## 13. Open questions

1. Deadworks' per-frame dispatch order between `FirstBot` and `NativeBrainObserver`, and therefore the latency from a replica selection to its first `MoveTo`. **UNKNOWN**.
2. What `brain.MoveTo` does to Valve's schedule (the team's own note says the native behind it is not decoded; 2026.11.30-07.23 guide, "Not yet proven"). **UNKNOWN**.
3. Whether any diagnostic observer's full-state data reaches policy code. Comments say no; not verified call by call. **UNKNOWN**.
4. The effect on Valve's bots of the global LOS-grace ConVar change. **UNKNOWN**.
5. Whether the run-183 binary was built with `N5_NATIVE_PURCHASE_PATCH`. **UNKNOWN** (not material with buying disabled).
6. Which test projects the team runs before a launch. The reported 1,865 cases cannot include a passing `Step2.Tests` (see section 11). **UNKNOWN**.

## Questions for the brain-off chapter

1. With native AI off, does `brain.MoveTo` followed by `brain.ApplyMovement` (the AI-off leash path, `LeashingNativeController.cs:585, 591`) run any brain decision-making, such as the forced-go schedule's interrupts or a re-selection? **UNKNOWN**; no run of this mode was examined for this page.
2. Can Delegation's request cadence (`GoalDelegationAdapter`: legs, arrival, stall retry, reassert) run on the AI-off path, given that `Register` refuses `Delegation` without native aim (`LeashingNativeController.cs:139`)? The refusal is **SUPPORTED**; whether it reflects a technical need or a policy choice is **UNKNOWN**.
3. Under CONTROL, what would Hold and Yield do with the brain off? Today they hand the bot to the brain; a brain-off equivalent for "idle", "wait" and unhosted schedules is **UNKNOWN**.
4. The replica's aim, gun, reload, ability and shop models (`ValveAim`, `ValveGun`, `ValveReload`, `ValveAbilityChooser`, `ValveShop`) are not wired. Which Valve or Deadworks execution route would carry their decisions with the brain off? **UNKNOWN** in this chapter.
5. With `REPLICA_DISABLE_BUY` and `REPLICA_DISABLE_ABILITIES` off and the brain off, do our ability and purchase ports execute through `OnAbilityAttempt` force and `buyitem` alone? **UNKNOWN**.
