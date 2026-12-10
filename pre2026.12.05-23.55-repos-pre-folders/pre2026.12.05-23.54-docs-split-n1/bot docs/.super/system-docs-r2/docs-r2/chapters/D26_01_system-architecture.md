**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-12.47
**Updated:** 2026.11.30-14.12
**Purpose:** Describe the systems, processes, layers and boundaries of the Deadlock bot system as built at commit 3f7f431, and how they interoperate.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: docs agent A for n1
RM.prov.supersedes: docs/chapters/01_system-architecture.md (2026.11.30 first edition)
RM.prov.grounding: source snapshot 3f7f431 (FirstBot, src, scripts, csproj files); Deadworks v0.6.5 DLL metadata and XML docs dumped from bot-6883; run 183 logs, manifest and plan; bot-6883/prep swap tool; team research and mail where cited
```

# 1. System architecture

## Evidence legend

| Label | Meaning in this chapter |
|---|---|
| **DEMONSTRATED** | Seen in a game run. The run number and the log or file are cited. All runtime citations here are run 183 (`bot/logs/run183-CONTROL-6v6-3f7f431-6883-1x-*`), the newest run, built from commit `3f7f431`. |
| **SUPPORTED** | Read in our source at `path:line` (relative to the source snapshot `.super/source-3f7f431`), read in the Deadworks assembly metadata or XML documentation shipped with the server, or decoded from Valve's binary with a named artifact. Code that says something is not proof that it works in a game. |
| **ASSUMED** | Stated by team documents or by third-party documentation that this author could not check first-hand. The source of the assertion is cited. |
| **UNKNOWN** | No sufficient evidence was found. |

Paths outside the snapshot are given relative to the project root, for example `bot/logs/...` or `bot-6883/prep/...`. Related chapters: [Valve's native bot](D27_02_valve-native-bot.md), [interfaces and interop](D28_03_interfaces-and-interop.md), [our implementation](D29_04_our-implementation.md), [replica side by side](D30_05_replica-side-by-side.md), [control and observability](D31_06_control-and-observability.md), [status and evidence](D32_07_status-and-evidence.md); reference pages [API inventory](../reference/D36_02_api-inventory.md), [class inventory](../reference/D37_03_class-inventory.md), [flags and modes](../reference/D38_04_flags-and-modes.md), [run register](../reference/D39_05_run-register.md). The lead chapters on running Valve's execution code with the brain off are [brain-off movement](D24_00a_brain-off-movement.md) and [brain-off aim, fire, abilities and purchases](D25_00b_brain-off-aim-fire-abilities-purchases.md).

## 1.0 Valve's code and Valve's brain

This documentation separates two parts of Valve's native bot. They are treated differently by design.

**Valve's brain** is the decision layer. It gathers conditions, selects a schedule, sequences the schedule's tasks, chooses an enemy, and makes its own decisions to move, shoot, cast and buy. In the binary it is the hidden NPC `npc_player_bot_brain` and its scheduler, conditions, enemy memory and senses (1.4.1).

**Valve's execution code** is the set of routines that carry out a decision once made: the navigator and path following, steering and locomotion, jump, mantle and zipline traversal, view and aim, firing, ability casting and item purchase.

The design goal is to decouple movement and aim, and ability and purchase execution, from the brain. Our reactive utility engine decides. The brain is off. Valve's execution code is welcome as undifferentiated heavy lifting: our code may call a Valve routine, or decompile it and write analogous code, provided the brain is not the caller and the call does not re-engage the brain's decision-making.

Every statement in this documentation about who controls a bot therefore answers two questions. Who decides: our engine or Valve's brain? Who executes: our code, or a Valve routine, and in the second case, is that routine invoked by the brain or by our code? A mechanic is in violation of the design goal when the brain is on and decides, not when a Valve routine executes.

**The replica directive and the drift ruling.** On 2026.11.28, at about 12:52, USER directed the team to build a faithful replica of Valve's brain in our code, re-implemented from the decompile description, with a full implementation reference and tests; the acceptance bar (identical choices to Valve's brain under the same conditions) followed at about 16:51 (`2026.11.28-12.52_user-thinking_valve-brain-replica.md`, project root). On 2026.11.30 USER ruled: "any use of the brain post decompilation effort/direction to bring the implementation into our code was drift. the brain was only to be used for benchmarking post that directive". From the directive onward, Valve's brain is permitted only as a benchmark: in a pure-Valve reference game, or as the shadow or observe comparison of the replica against Valve. Valve's brain running and deciding for bots our code is meant to control, after the directive, is labelled **DRIFT** in this documentation, with its evidence. Runs before the directive (runs 1 to 133) are labelled by their own era and are not judged as drift under this ruling.

How each execution piece can run under our engine with the brain off is the subject of [brain-off movement](D24_00a_brain-off-movement.md) and [brain-off aim, fire, abilities and purchases](D25_00b_brain-off-aim-fire-abilities-purchases.md).

## 1.1 The system in one paragraph

Every bot in a run is a Valve hero bot. It is created by our C# code through Deadworks. With native AI on, Valve's native C++ bot brain inside the game server makes decisions for it; with native AI off, our code rewrites every input channel (1.6). Our code runs in the same Windows process as the game. It reads game state through the Deadworks managed API, reads some of Valve's private bot memory at hard-coded offsets, decides goals and targets, and pushes them into Valve's bot through a small number of native calls (`MoveTo`, `Stop`, `SetEnemy`, `SetSchedule`) or by rewriting the bot's input commands. In the configuration used by run 183, the brain was on for all twelve bots. For the six team-2 bots our code decided movement goals and enemy choices; Valve's navigator executed path following and steering for those goals, invoked through `MoveTo` and the brain's schedule machinery; and the brain itself decided view, aim, firing, ability casts and purchases, and could re-select its own schedule. The six team-3 bots were decided entirely by Valve's brain. A separate set of Python and PowerShell tools, run from WSL on the same machine, stages the game build, swaps it into a firewall-protected folder, launches the server, watches its network sockets and scores the journals it leaves behind.

## 1.2 Execution environments and processes

![Containment and interfaces: one process, one address space](../diagrams/a-containment-interfaces.svg)

The containment view shows where code runs: everything is in one process and one address space, and our assemblies run inside the .NET runtime that Deadworks' native host starts; we do not start a runtime of our own. The system-context view below shows who supplies each piece of code.

**Diagram convention (USER's arrow rule).** An arrow between boxes that are not nested must name the interface it crosses. An arrow that crosses a boundary with no interface is, in effect, hacking. Our raw `Marshal.Read*` offset reads of Valve's brain and bot objects are such crossings: they use pointers Deadworks returns, but the offsets are decoded from Valve's binary and no interface offers them (class D in [chapter 3, section 3.4.4](D28_03_interfaces-and-interop.md#344-raw-memory-reads-at-decoded-offsets-class-d)). The containment view draws them red and dashed.

![System context: processes, execution environments and boundaries](../diagrams/a-system-context.svg)

| Environment | What runs there | Started by | Evidence |
|---|---|---|---|
| Windows host, process `deadworks.exe` | The Source 2 engine DLLs, Valve's game module `citadel\bin\win64\server.dll` (which contains Valve's bot), Deadworks' native host, the .NET 10 runtime, Deadworks' managed assemblies and our plugins. One OS process. | The launcher, via `subprocess.Popen` of `bot/server/game/bin/win64/deadworks.exe` from WSL | **DEMONSTRATED** run 183: `server.log` line 45 echoes the argument list; lines 14-15 show the Deadworks log startup. Launcher call: `_scratch/n5-lr-ab-prep/scripts/runtime-settled.py:466` (**SUPPORTED**). |
| .NET runtime inside that process | `DeadworksManaged.dll` (entry point), `DeadworksManaged.Api.dll`, `DeadworksManaged.Game.dll`, `Google.Protobuf.dll`, the builtin `AdminPlugin.dll`, and our `FirstBot.dll` with `Bot.Contracts`, `Bot.Host`, `Bot.Perception`, `Bot.Utility` and two Microsoft dependency-injection DLLs | Deadworks' native host | **SUPPORTED**: `DeadworksManaged.runtimeconfig.json` targets `net10.0`; `DeadworksManaged.dll` exposes `EntryPoint.Initialize(nint callbacksPtr)` (metadata dump). **DEMONSTRATED**: run 183 `server.log` 3641 onward, `[PluginLoader] Loaded plugin:` lines for `Admin` and our plugin classes. |
| Game thread inside that process | Every Deadworks plugin callback (frame, usercmd, entity, damage, modifier, ability-attempt). Our decision code runs synchronously inside these callbacks. | Engine frame loop through Deadworks hooks | **ASSUMED**: Deadworks documents callbacks as engine-driven (`IDeadworksPlugin.OnGameFrame`: "Called every server frame", XML doc); our code is written for a single caller thread (`[ThreadStatic]` callback depth in `FirstBot/PluginFrameCosts.cs:11-12`), but no thread identity is logged. |
| Background thread "N5 bounded evidence writer" | Serializes and writes all journal records. Game callbacks only enqueue copied records. | `EvidenceJournalWorker.Attach` at plugin load | **SUPPORTED** `FirstBot/EvidenceJournalWorker.cs:64`, queue capacities 1,024 and 8,192 at `:13`. **DEMONSTRATED** run 183 `server.log` 44958: `N5_EVIDENCE_DRAIN {"written":258804,"dropped":0,...}`. This is the only thread our code creates (search of `FirstBot` and `src` for `new Thread`, `Task.Run`, thread-pool use). |
| WSL (Linux) on the same host | The run launcher, the fixed-path swap, report scripts, `dotnet build`, offline checks and tests | An operator or a team agent | **SUPPORTED** for the scripts; who invoked run 183 is **UNKNOWN** (no invocation record found). |
| Windows PowerShell, called from WSL | Firewall-rule assertion, socket/process observation, DNS resolution | The launcher through WSL interop (`powershell.exe -File ...`) | **SUPPORTED** `scripts/assert-runtime.ps1:10-34`, `scripts/observe-runtime.ps1:15`; run 183 used byte-identical copies from `bot-6875/prep/guards-6875/` (manifest `scripts` hashes). |
| Team agents (n1 to n9) | Process receipts that gate the swap and launch, mail notifications, external monitors | Outside the bot system | **DEMONSTRATED** receipts exist for run 183 in `_scratch/n5-run183/attempt-REF-6v6-2026.11.30-11.00.56/` (`rename-n1-process.json`, `launch-n1-process.json`). |

Nothing of ours runs as native code. Our code never loads its own native library, installs a hook or calls a native function by address. The only platform calls are `kernel32!GetThreadTimes`/`GetCurrentThread` and `libc!clock_gettime`, used to time the writer thread (`FirstBot/EvidenceJournalWorker.cs:46-49`). All access to the game passes through Deadworks or through `Marshal.Read*` on pointers that Deadworks returned (**SUPPORTED**, search of `FirstBot` and `src` for `DllImport`, `LibraryImport`, `delegate*`, `Marshal.Write*`, `Marshal.GetDelegateForFunctionPointer`).

## 1.3 Systems, assemblies and libraries

| Component | Kind | Version / build | Location at run time | Owner | Evidence |
|---|---|---|---|---|---|
| Deadlock dedicated server | Valve engine plus `server.dll` | Build 6883 (`steam.inf` ServerVersion=6883, VersionDate Nov 28 2026) | `bot-6883/server/...`, swapped to `bot/server/...` for the run | Valve | **DEMONSTRATED** run 183 diagnostics log line 42, `N5_VERSION_PROBE {"version":6883,...}`. |
| Valve native bot | C++ classes in `server.dll`: `CCitadelPlayerBot`, the brain `npc_player_bot_brain` (`CCitadelPlayerBotNPCBrain`, a `CAI_CitadelNPC`), `CAI_CitadelPlayerBotNavigator` | Same build | In process | Valve | **SUPPORTED** class names from RTTI artifacts `2026.11.25-23.37_effort_native-bot-reuse/binary/CCitadelPlayerBot-rtti.json`, `CAI_CitadelNPC-rtti.json`, `CAI_CitadelPlayerBotNavigator-rtti.json`, and the Deadworks wrapper `CCitadelPlayerBotNPCBrain` ("AI of a bot hero (npc_player_bot_brain), a hidden NPC", XML doc). See [chapter 2](D27_02_valve-native-bot.md). |
| Deadworks native host | Code in `deadworks.exe` that hosts .NET and hooks the engine | v0.6.5, source commit `d210ecf2` | `game/bin/win64/deadworks.exe` | Third party | **SUPPORTED** `dependencies.json` pins v0.6.5 and its download digest. Its internals are closed to this review; see 1.4.3. |
| `DeadworksManaged.dll` | Managed entry point: `EntryPoint` with 33 static entry methods called from native code | v0.6.5 | `game/bin/win64/managed/` | Third party | **SUPPORTED** metadata dump (scratch `/var/tmp/deadlock-scratch/docs-a/mdump/host.txt`). |
| `DeadworksManaged.Api.dll` | Curated API: plugin base class, wrappers for entities, bots, NPCs, navigation, traces, server, convars, events | v0.6.5; 375 public types | same | Third party | **SUPPORTED** metadata dump and XML docs. Full surface in [the API inventory](../reference/D36_02_api-inventory.md). |
| `DeadworksManaged.Game.dll` | Generated layer: 5,099 schema view types (`DeadworksManaged.Game.Schema`), entity input/output/key names, generated identifiers | v0.6.5 | same | Third party | **SUPPORTED** XML doc member counts. |
| `FirstBot.dll` | Our plugin assembly. 267 C# files, 22,167 lines. Holds 19 plugin classes, all engine-typed code, and the main controller. | Commit `3f7f431`, built clean | `managed/plugins/` | Us | **DEMONSTRATED** run 183 `server.log` 3641: `N5_CONFIG_RECEIPT {"buildTip":"3f7f4319af21...","buildDirty":"false","mvid":"bc27fa82-..."}`. |
| `Bot.Contracts` | Records and enums shared by the libraries (597 lines) | 0.1.0 | `managed/plugins/` | Us | **SUPPORTED** `src/Contracts/Contracts.csproj`. |
| `Bot.Host` | Dependency-injection registration and a four-method lifecycle pass-through (40 lines) | 0.1.0 | same | Us | **SUPPORTED** `src/Host/LegacyControllerHost.cs:7-40`. |
| `Bot.Perception` | Pure geometry and admission helpers (733 lines) | 0.1.0 | same | Us | **SUPPORTED** `src/Perception/`. |
| `Bot.Utility` | Policies (8,489 lines), including `ValveReplica` (4,398 lines), the C# replica of Valve's bot brain | 0.1.0 | same | Us | **SUPPORTED** `src/Utility/`. |
| `Bot.Diagnostics.Contracts` | 7 lines; not referenced by `FirstBot.csproj` and not in the run bundle | 0.1.0 | not deployed | Us | **SUPPORTED** `FirstBot/FirstBot.csproj:32`. |
| Run harness | Python launcher, swap tool, PowerShell guards | Untracked `_scratch` copies for run 183 | WSL and Windows | Us | See 1.8. |

None of the four `src/` libraries references Deadworks. Only `FirstBot.dll` does (**SUPPORTED**: the `src/*/*.csproj` files contain no Deadworks reference; `FirstBot/FirstBot.csproj:22-30` references `DeadworksManaged.Game`, `DeadworksManaged.Api` and `Google.Protobuf` from `$(DeadworksManagedDir)`, default `../server/game/bin/win64/managed`, with `Private=false` so they are not copied).

## 1.4 Boundaries

![Layers, boundaries and data ownership](../diagrams/a-layers-ownership.svg)

The system has four layers. Each boundary below states what crosses it and how strongly that is evidenced. [Chapter 3](D28_03_interfaces-and-interop.md) gives the call-level detail.

### 1.4.1 Source 2 engine and Valve's native bot

Valve's bot is not a separate program. It is a set of classes in `server.dll` that run inside the server's entity think. A bot hero is a fake client with a hero pawn; its brain is a hidden NPC entity of class `npc_player_bot_brain` that owns schedules, tasks, conditions, enemy memory, senses and a navigator (**SUPPORTED** by the Deadworks XML doc for `CCitadelPlayerBotNPCBrain` and by schema fields our code reads: `CAI_BaseNPC.m_Scheduler`, `m_pNavigator`, `m_pEnemyServices`, `m_pSenses`, `m_Conditions`, used at `FirstBot/LeashingNativeController.Delegation.cs:142-148` and `FirstBot/NativeFieldReader.cs:72-106`). The engine supplies navigation mesh queries, physics traces, the schema system and usercmd processing to both Valve's bot and Deadworks. With native AI on, the brain decides and produces the bot's input commands itself, invoking its own execution code (**ASSUMED**: Deadworks XML doc for `CCitadelPlayerBotNPCBrain`, "With [AI] on, the brain moves the hero itself"; team research `2026.11.25-23.37_effort_native-bot-reuse/binary/2026.11.26-03.48_research_native-movement-chain.md`). Valve's bot is described in [chapter 2](D27_02_valve-native-bot.md).

### 1.4.2 Valve's code and Deadworks' native integration

Deadworks' native host lives in `deadworks.exe`, which replaces the stock server launcher. It hosts the .NET runtime, hooks engine and game functions, and hands the managed side a table of 181 native helper function pointers (`NativeCallbacks`, received by `EntryPoint.Initialize(nint callbacksPtr)`). Those helpers include the bot and NPC operations our code uses: `BotCreate`, `BotGetBrain`, `BotGetMoveInput`, `BotGetMatchFlagOffset`, `BotSetLane`, `NpcMoveTo`, `NpcStopMoving`, `NpcSetEnemy`, `NpcSetSchedule`, and navigation and trace helpers (**SUPPORTED**: field names of `DeadworksManaged.Api.NativeCallbacks` and the function-pointer properties of `NativeInterop`, metadata dump). How the native host finds each Valve function in `server.dll` is not visible in the shipped binaries. Team notes say it resolves byte signatures that must be re-checked per game build (**ASSUMED**: mail `command/mailbox/archive/2026.11.28-16.38.02_claude-servitor-8_382364.md` line 23; research `2026.11.24-20.36_research_deadworks-framework-implementation-reference.md` section 5 cites the upstream `ProcessUsercmds.cpp` hook). This boundary is the most fragile one: a game update that moves a signature breaks the helper, and our code cannot detect that except through the failed effect.

### 1.4.3 Deadworks native and Deadworks managed

The boundary is a set of unmanaged calls in both directions (**SUPPORTED** by metadata):

1. Native to managed: 33 static `EntryPoint` methods taking raw pointers, for example `OnGameFrame(byte simulating, byte firstTick, byte lastTick)`, `OnProcessUsercmds(int playerSlot, byte* batchBytes, int batchLen, int numCmds, byte paused, float margin, byte* outBatchBytes, int* outBatchLen)`, `OnAbilityAttempt(..., ulong* outForcedButtons)`, `OnNpcSelectSchedule(void* npc, byte* chosenId)`. Usercmds cross as serialized protobuf bytes, which is why `Google.Protobuf.dll` ships with Deadworks.
2. Managed to native: the 181 `NativeCallbacks` function pointers. Each curated wrapper calls one or more of them. For example `CAI_BaseNPC.MoveTo` calls `NpcMoveTo`, `CCitadelPlayerPawn.BotBrain` calls `BotGetBrain`, and `Bots.AiEnabled` calls `BotGetMatchFlagOffset` (IL scan of `DeadworksManaged.Api.dll`, scratch `/var/tmp/deadlock-scratch/docs-a/ilmap/map.txt`).
3. Shared memory: schema views read and write entity memory directly at offsets resolved once by the `GetSchemaField` helper (`SchemaAccessor<T>`: "Resolves the field offset once on first access and caches it", XML doc).

### 1.4.4 Deadworks managed API and our C# code

Our assemblies are Deadworks plugins. Deadworks discovers each concrete `DeadworksPluginBase` subclass in `managed/plugins/FirstBot.dll` and calls its overridden callbacks. `FirstBot.dll` contains 19 plugin classes, all derived from our `N5PluginBase` (`FirstBot/N5PluginBase.cs:4`), which seals each callback it wraps and charges its wall time to a per-tick cost journal (`FirstBot/N5PluginBase.cs:6-82`). The classes are `FirstBot`, `NativeBrainObserver`, `WorldSnapshot`, `PolicyPerception`, `LaningController`, `CombatController`, `PhaseController`, `PhaseCampProducer`, `EngagementObserver`, `ReadinessObserver`, `RuneObserver`, `SoulObserver`, `StructureSafetyObserver`, `NativeShopProbe`, `PurchasePortIntegration`, `GuardianNavProbe`, `LaneRouteDiagnostic`, `FrameCostReporter` and `ConfigReceipt` (**SUPPORTED**, search for `: N5PluginBase`). Run 183's log shows the loader loading these classes from one DLL (**DEMONSTRATED** `server.log` lines after 3641).

Everything engine-typed stays in `FirstBot.dll`. The `src/` libraries receive plain values. The only seam between them that the source names as a host boundary is `Bot.Host.LegacyControllerHost`, which forwards `Pump`, `EndFrame`, `Finish` and `Reset` to `LeashingNativeController` and nothing else (`src/Host/LegacyControllerHost.cs:5-20`, comment: "Temporary step-1 boundary... engine-typed callbacks stay in FirstBot until their planned extraction").

### 1.4.5 Our C# code and the test, instrumentation and benchmarking systems

The game process and the harness share no code and no in-memory channel. They communicate through four things only: process environment variables set at launch (our source reads 214 distinct variable names, 211 of them `N5_*` or `N7_*`, almost all once at static initialization), console output (the launcher tees stdout to `-server.log`), journal files whose paths come from environment variables, and process exit. The harness also places the plugin DLLs before launch and observes sockets from outside. There is no live control channel into a running bot; plugin console commands such as `probe_bots` exist but the run launcher does not use them (**SUPPORTED** `FirstBot/FirstBot.cs:81-88`; launcher argv in run 183 manifest has no plugin commands).

## 1.5 How the parts interoperate at run time

### 1.5.1 Startup and bot creation

1. The launcher starts `deadworks.exe -dedicated -console -nomaster -insecure -allow_no_lobby_connect ... +map dl_midtown` with the `N5_*` environment (**DEMONSTRATED** run 183 `server.log` 45). No bot is added by command line or convar.
2. Deadworks loads plugins. `N5PluginBase.OnLoad` attaches the evidence writer thread before the plugin's own `OnLoadCore` runs (`FirstBot/N5PluginBase.cs:32-37`). `ConfigReceipt` prints the build tip and every `N5_*` value (`FirstBot/ConfigReceipt.cs:15-31`; **DEMONSTRATED** `server.log` 3641).
3. On each simulated frame `FirstBot.OnGameFrameCore` retries an autostart every 5 s, up to 12 attempts, until game rules are valid (`FirstBot/FirstBot.cs:405-411`). With `N5_LEASHING_SLICE=1` it builds the leash fixture: every bot is `Bots.Add(Heroes.Inferno, team, spawn, BotDifficulty.Easy, assignLane:false)`, followed by `SetBotLane` when the hero is initialized (`FirstBot/FirstBot.LeashingFixture.cs:75`, `FirstBot/FirstBot.cs:466-492`). With `N5_M1_SIX_V_SIX=1` that is twelve bots, two per lane per team (`FirstBot/Decision/Fixtures/LeashingFixture.cs:31-34`).
4. `LeashAiGuard.Verify` then fixes the global AI state. In native-aim mode (`N5_LEASH_NATIVE_AIM=1`) it records the old values, sets `citadel_solo_bot_match` false and `citadel_bot_brain_stop_shooting_los_time` 0, turns native AI on with `Bots.SetAiEnabled(true)`, and every 5 s re-checks six convars; any mismatch stops the run with `quit` (`FirstBot/LeashAiGuard.cs:13-48`). **DEMONSTRATED** run 183 `server.log` 3781: `N5_LEASH_AI_GUARD {"stage":"launch","aiByte":true,"soloBotMatch":false,...,"passed":true}`; 126 guard lines, none with `"passed":false`.
5. `LeashingNativeController.Register` creates an `Actor` per owned bot and fixes its movement executor for the life of the run (`FirstBot/LeashingNativeController.cs:131-141`). **DEMONSTRATED** run 183: six `N5_LEASH_REGISTER` lines, all team 2, all `"executor":"Delegation"`; `server.log` 4120 `N5_REPLICA_CONTROL_SEATED delegation=6 expected=6`.

### 1.5.2 Per-frame and per-command execution

Our decision cycle is split across two Deadworks callbacks.

| Callback | Called by | What our code does there | Evidence |
|---|---|---|---|
| `OnGameFrame(simulating, firstTick, lastTick)` | Every server frame, once per plugin | `FirstBot`: run-length stop check, AI-guard check, autostart, then `PlanCommandIntents`: `ControllerHost.Pump()` (plans at most one actor per tick through `WorkScheduler`, each actor re-marked every 0.2 s), then for each owned bot composes a scratch usercmd and stores a `ScalarCommandIntent` valid for ticks `t` to `t+2`, keyed by controller slot. Other plugins sample the world, write snapshots and observe Valve's brain. | **SUPPORTED** `FirstBot/FirstBot.cs:340-368, 370-456`; `FirstBot/LeashingNativeController.cs:169-186` |
| `OnProcessUsercmds(ProcessUsercmdsEvent)` | Each time the engine processes a player slot's batch of input commands | `FirstBot`: if the slot is owned, apply the stored intent to each command. In native-aim mode it calls `LeashingNativeController.ApplyNativeInput`, which pushes our enemy choice with `SetEnemy` and, for the Delegation executor, only observes the command. In AI-off mode it overwrites movement axes, view angles and button masks. | **SUPPORTED** `FirstBot/FirstBot.cs:238-270`; `FirstBot/LeashingNativeController.NativeAim.cs:267-316` |
| `OnAbilityAttempt(AbilityAttemptEvent)` | Each think tick before ability execution, per player | Force or block specific buttons for level-up, mantle, rune melee, mid-boss fire, ability and zipline ports | **SUPPORTED** `FirstBot/FirstBot.cs:531-537`; `e.Force`/`e.Block` at `FirstBot/LeashingNativeController.AbilityLevelUp.cs:127-128`, `...AbilityPort.cs:65-66`, `...ZiplineTravel.cs:232` |
| `OnModifierEvent`, `OnTakeDamage` | Engine modifier and damage events | Damage and kill evidence; never vetoes (returns `HookResult.Continue` in `N5PluginBase` default) | **SUPPORTED** `FirstBot/FirstBot.cs:504`, `FirstBot/N5PluginBase.cs:68-73` |
| `OnEntityCreated`, `OnEntityDeleted`, `OnPawnHeroInitialized`, `OnCheckTransmit`, `OnClientConCommand`, `[GameEventHandler]`, `[EntityOutputHook]` | Engine events | Identity inventories, readiness, team-visibility recording, purchase command observation, kill and camp evidence | **SUPPORTED** list in 1.4.4 and [chapter 3](D28_03_interfaces-and-interop.md) |

The relative order of `OnGameFrame` and `OnProcessUsercmds` within a tick is not stated anywhere our code can rely on. The code bridges it with a two-tick intent lifetime and records the lag (`maxInputLagTicks`) instead of assuming an order (`FirstBot/FirstBot.cs:261-263, 362-364`). The dispatch order between our 19 plugins in one frame is also **UNKNOWN**; run 183's loader lines show load order only.

The full round trip for the run-183 configuration is drawn below and tabulated in [chapter 3, section 3.5](D28_03_interfaces-and-interop.md#35-concrete-round-trip-in-the-run-183-configuration).

![Round trip in the Delegation configuration](../diagrams/a-roundtrip-delegation.svg)

In this configuration the brain is on. Our code decides the goal and the enemy; Valve's navigator executes the goal, invoked by our `MoveTo` through the brain's schedule machinery; the brain decides aim, fire, casts and purchases.

### 1.5.3 Shutdown

When game time reaches `N5_RUN_SECONDS`, or with `N5_M1_SIX_V_SIX=1` when the game state becomes post-game, `FirstBot` ends the cost window, flushes perception audits, calls `ControllerHost.Finish()`, drains the writer thread and issues `Server.ExecuteCommand("quit")` (`FirstBot/FirstBot.cs:376-399`). **DEMONSTRATED** run 183: `server.log` 44929 "Citadel: Bosses killed, triggering victory condition", then diagnostics line 254421 `N5_PROBE {"kind":"run-ended",...,"reason":"native-game-end","gameState":"PostGame","gameTime":622.6094}`; manifest `serverExit: 0`.

## 1.6 Control configurations

Who decides a bot's movement, aim and fire, and whose code executes them, depends on global native AI state and on a per-actor executor chosen at registration. Native AI on means the brain is on. The full matrix is in [chapter 6](D31_06_control-and-observability.md) and [flags and modes](../reference/D38_04_flags-and-modes.md). The architectural facts are these.

1. Native AI is one match-wide flag, not a per-bot switch. `Bots.SetAiEnabled` writes a byte on the game rules object at an offset supplied by Deadworks' native host (`BotGetMatchFlagOffset`), and the XML doc calls it "the same as `citadel_solo_bot_match`" (**SUPPORTED**). Mixing AI-on and AI-off bots in one match is therefore impossible through this API.
2. With AI off, our code decides and executes every input channel of an owned bot by rewriting its usercmds (`FirstBot/FirstBot.cs:247-269`). With AI on and native-aim mode, the brain is on: it decides view, aim and fire, and Valve's aim and fire code executes them, invoked by the brain. Our code may write movement axes (executor `Ours`), or issue `MoveTo` orders that Valve's navigator executes (executors `Valve` and `Delegation`); a `MoveTo` order enters the brain's schedule machinery as `SCHED_FORCED_GO`, and the brain stays free to re-select its own schedule. Our code always pushes its enemy choice (`FirstBot/LeashingNativeController.NativeAim.cs:58-93, 267-316`). `Delegation` is refused unless native-aim mode is on (`FirstBot/LeashingNativeController.cs:139`), so the executor that uses Valve's navigator is currently tied to brain-on operation.
3. With `N5_REPLICA_CONTROL=1`, the C# replica of Valve's brain (`src/Utility/ValveReplica`) decides schedule, goal and enemy for each team-2 bot, and the Delegation path delivers them in place of our utility policy (`FirstBot/ReplicaControl.cs:4-9`). The replica is our code, so in this configuration our code decides goal and enemy; the native brain is still on alongside it.

Run 183 used the third configuration for team 2. Its label reads `CONTROL`, its six team-2 actors registered as `Delegation`, and its diagnostics carry 2,246 `N5_REPLICA_CONTROL_ORDER` rows (**DEMONSTRATED**). The six team-3 bots were not registered with our controller, so Valve's brain decided everything for them under the same global AI settings (**DEMONSTRATED**: no team-3 `N5_LEASH_REGISTER` line).

Under Delegation the brain is on, and it shares the decision with our code. That is the violation of the design goal (1.0); the use of Valve's navigator to execute our goals is not. Run 183 is after the replica directive (1.0), and its team-2 bots are bots our code is meant to control, so Valve's brain running and deciding for them is **DRIFT** under USER's 2026.11.30 ruling (evidence: native AI on per `N5_LEASH_AI_GUARD` `"aiByte":true`, the brain's own schedules in the receipt tallies below, `N5_REPLICA_CONTROL=1` with six Delegation actors). The six team-3 bots are not bots our code was meant to control; the brain decided for them as Valve's own side, which the ruling does not label drift. Of 9,167 `N5_DELEGATION_RECEIPT` rows in run 183, the brain's schedule at receipt time was `SCHED_FORCED_GO` (the state our `MoveTo` puts it in) in 5,569, and one of Valve's own schedules in most of the rest (`SCHED_BOT_DEFEND_BASE` 1,982, `SCHED_MOVE_WITHOUT_GOAL` 963, `SCHED_BOT_PUSH_LANE` 315, zipline schedules 204). 626 move orders were re-issued because the forced goal had ended and the brain had re-selected on its own (reason `ForcedGoEndedNativeReselect`), and 108 were dropped as refused after three failed re-assertions (reason `NativeRefused`) (**DEMONSTRATED**, tallies over the run 183 diagnostics log). Deadworks documents why: with AI on the brain "may drop a MoveTo order for its own plans", and a `MoveTo` makes the NPC "ignore enemies and damage until it arrives or the path fails" (**SUPPORTED**, XML docs for `CCitadelPlayerBotNPCBrain` and `CAI_BaseNPC.MoveTo`). Both are effects on the brain's decisions: one drops our order, the other suppresses the brain's reaction to enemies while the order runs. Neither describes a defect in path following as such. Whether Valve's navigator can execute a goal without passing through the brain's schedule machinery is **UNKNOWN** here (see the questions at the end of this chapter).

## 1.7 Ownership

### 1.7.1 Functionality

Each row states who decides and who executes. The "Brain-on violation" column marks a row where Valve's brain decided in run 183, which violates the design goal (1.0). Run 183 is post-directive, so each "Yes" in that column is also **DRIFT** under the 2026.11.30 ruling (1.0). Use of Valve's execution code is not marked as a violation.

| Function | Run 183 (team 2, Delegation under replica control; brain on) | AI-off leash mode (brain off) | Brain-on violation in run 183 | Evidence |
|---|---|---|---|---|
| Choosing what to do (schedule or activity) | Decides: our replica (`ValveReplica` ladder and scheduler). The brain also selects its own schedules whenever our forced goal ends or is dropped (1.6). | Decides: our utility policy (`LeashingNativeController.Plan`, `Bot.Utility`) | Yes: brain re-selection (1.6) | **SUPPORTED** `FirstBot/ReplicaControl.cs:4-9`; **DEMONSTRATED** `N5_REPLICA_CONTROL_ORDER` rows |
| Choosing the movement goal | Decides: our replica. Delivered in legs of at most 1,000 units by `GoalDelegationAdapter` | Decides: our utility policy | No, while our order holds | **SUPPORTED** `FirstBot/Decision/Motor/GoalDelegationAdapter.cs:22, 188-195` |
| Path finding, steering, traversal, recovery | Executes: Valve's navigator, invoked by our `MoveTo` through the brain's schedule machinery (`SCHED_FORCED_GO`). The brain may drop the order for its own plans. | Executes: our own movement executor over `Nav.FindPath`, or Valve's path via `ApplyMovement` | Yes: the brain can drop our order (1.6); the navigator executing our goal is not a violation | **SUPPORTED** comment and code `GoalDelegationAdapter.cs:33-34`; `FirstBot/FirstBot.cs:284-336` |
| Enemy choice | Decides: ours, pushed each frame and each usercmd with `SetEnemy` when the brain's own choice differs; `null` lets the brain pick | Decides: ours | Partly: the brain makes its own choice, which we override, and decides alone when we push `null` | **SUPPORTED** `ValveAimResearchAdapter.cs:19-60`; **DEMONSTRATED** `N5_NATIVE_TARGET_RECEIPT` rows with `"SetEnemyIssued":true` (diagnostics line 18708) |
| View, aim, firing | Decides: Valve's brain. Executes: Valve's aim and fire code, invoked by the brain | Decides and executes: ours (`Motor`, optional Valve-style `BAim`) | Yes | **SUPPORTED** `LeashingNativeController.NativeAim.cs:315` comment "NO view write, ApplyMovement, custom aim..." |
| Ability casting and item purchase | Decides: Valve's brain. Executes: Valve's cast and purchase code, invoked by the brain (our ability planning and buying were switched off: `replicaDisable {buy:true, abilities:true}`) | Decides: ours where the ports are enabled. Execution route: **UNKNOWN** in this chapter (see [chapter 3](D28_03_interfaces-and-interop.md)) | Yes | **DEMONSTRATED** run 183 `N5_CONFIG_RECEIPT` `inProcess.replicaDisable` |
| Ability level-up and zipline/mantle buttons | Decides: ours where enabled, through `OnAbilityAttempt` force/block. Executes: game code acting on the forced or blocked button | Decides: ours | No where our port is enabled; where it is disabled, **UNKNOWN** in this chapter | **SUPPORTED** 1.5.2 |
| Match flow, waves, structures, scoring | Valve's game code (not the bot brain) | Valve's game code | n/a | n/a |
| Run start, stop, logging, safety checks | Our plugin (in process) and harness (out of process) | same | n/a | 1.5, 1.8 |

### 1.7.2 Data

| Data | Owner and writer | Readers | Evidence |
|---|---|---|---|
| World state: entities, positions, health, teams, game rules | Valve's game code | Deadworks wrappers and schema views; our perception | **SUPPORTED** |
| Valve brain state: schedule, task, conditions, enemy memory, senses, navigator path, target slot, lane fields | Valve's brain | Deadworks (`Schedule`, `Enemy`), our schema reads and raw offset reads, read-only | **SUPPORTED** `FirstBot/NativeFieldReader.cs:5-6` ("READ-ONLY... No writes") |
| Valve brain inputs we change | Our code, through `MoveTo`, `Stop`, `SetEnemy`, `SetSchedule`, `SetBotLane`, usercmd rewriting, ability-attempt force/block, and five convars | Valve's brain | **SUPPORTED** [chapter 3](D28_03_interfaces-and-interop.md) |
| Owned-bot table, per-slot intents | `FirstBot` plugin (`_owned`, `_inputs`) | `FirstBot` callbacks | `FirstBot/FirstBot.cs:46-48` |
| Per-actor decision state (activity, goals, commitments, delegation state, replica orders) | `LeashingNativeController.Actor`, `ReplicaControl.State` | Same controller | `FirstBot/LeashingNativeController.cs:31-60` |
| Shared bot ownership registry | `BotOwnership` (static) | All plugins | `FirstBot/BotOwnership.cs` |
| Configuration | Process environment at launch; embedded JSON resources in `FirstBot.dll`, `Bot.Perception.dll`, `Bot.Utility.dll` | Static initializers | `FirstBot/FirstBot.csproj:11-20`; `src/Perception/Perception.csproj`, `src/Utility/Utility.csproj` |
| Evidence journals and logs | Writer thread and stdout | Harness and scoring scripts | 1.2, 1.8 |

Static mutable state is the dominant pattern. `LeashingNativeController` is a static partial class spread over 73 files (8,800 lines) holding all actors; many plugins share static registries (`BotOwnership`, `NativeCandidateInventory`, `StructureIdentityInventory`). Plugin instances therefore do not isolate state, and a plugin reload resets state only where `OnStartupServer` or `Reset` clears it (**SUPPORTED** `FirstBot/FirstBot.cs:493-501`, `FirstBot/LeashingNativeController.cs:163-164`).

## 1.8 Testing, instrumentation and benchmarking systems

![Run harness as used for run 183](../diagrams/a-run-harness.svg)

### 1.8.1 Two launchers: the tracked one and the one actually used

The source snapshot contains a launcher: `scripts/run-headless.ps1` calls `wsl.exe` to run `scripts/run-headless.sh`, which requires committed scripts, builds `FirstBot.csproj`, and execs `scripts/runtime-run.py` (`scripts/run-headless.sh:12-24`, **SUPPORTED**). Run 183 did not use it. Its manifest lists `_scratch/n5-lr-ab-prep/scripts/runtime-settled.py` as the launcher, with hash `null`, and the run was driven by `_scratch/n5-lr-ab-prep/scripts/paired-runs.py --launch-plan` with plan `_scratch/n5-run183/attempt-REF-6v6-2026.11.30-11.00.56/plan.json` (**DEMONSTRATED**: run 183 manifest key `scripts`; plan `schema: n5-settled-held-run-v1`). `runtime-settled.py` is a fork of `runtime-run.py` with plan, profile, timescale and SourceTV handling added. Neither the fork nor `paired-runs.py` is in the source snapshot, so the harness that produced the newest evidence is not under version control in the bot repository.

### 1.8.2 Staging and the fixed-path swap

Windows firewall rules bind to one exact executable path. The team's standard is therefore that the server always runs from `bot\server\game\bin\win64\deadworks.exe`, which a user-created inbound block rule covers, and each new game build is staged in `bot-<build>\` and swapped in by directory rename for the duration of a run.

1. Staging copies the live Steam install with robocopy and overlays the frozen Deadworks files (`bot-6883/prep/stage-copy.py:15-18`; `staging-receipt.json` records `hashesComputed: false`).
2. `bot-6883/prep/fixed-server-swap-6883.py` takes an exclusive lock on `bot-swap.gate`, requires a process-absence proof no older than 5 s, renames `bot\server` to a parked name, renames `bot-6883\server` to `bot\server`, and journals every phase to `bot/swap-state.json` (`:169-175, 189-196, 241-274`). Restore reverses the renames in its exit handler (`:276-314`).
3. The tool has a per-file hash verification, but the 6883 profile does not use it. The latest transaction in `bot/swap-state.json` (6868 to 6883, profile `bot-6883/prep/swap-no-rehash-6883.json`) records `filesHashed: 0`, and the wrapper forces non-strict mode under a recorded user rule, "critical pins only; no whole-server hashing" (`_scratch/n5-lr-ab-prep/scripts/fixed_swap_profile.py:49-52`). Only directory identity and the `steam.inf` versions are checked. That the latest transaction is run 183's own is likely from timing but not proven (**UNKNOWN**).
4. Two extra gates wait for a team agent (n1) to drop a fresh process receipt before the rename and before launch (`fixed_swap_profile.py:23-40`).

At rest, `bot\server` holds build 6868 and an older plugin (`bot/server/game/citadel/steam.inf` ServerVersion=6868; `FirstBot.dll` dated 2026-11-26), so the folder's contents say nothing about the last run.

### 1.8.3 Plugin deployment and build identity

The build does not copy plugins. For run 183, `paired_profile.py:74-86` copied the nine files of `_scratch/n5c-run92-bundle/bundle-3f7f431-6883/` into `managed\plugins\`, backing up what was there. How that bundle directory was built was not found. The manifest's `pluginSHA256` is the plan's pinned value, not a fresh hash; the manifest says so itself (`hashProvenance`: "staging pins reused, no launch-time content re-hash"). The reliable build identity is in-process: `FirstBot.csproj` embeds `git rev-parse HEAD` and a dirty flag as assembly metadata (`FirstBot/FirstBot.csproj:34-43`), and `ConfigReceipt` prints them at load. For run 183 that receipt says commit `3f7f4319...`, clean (**DEMONSTRATED** `server.log` 3641). The receipt's `dll` field is empty because Deadworks loads plugins without a file location (`FirstBot/NativeFieldReader.cs:11`), so the receipt cannot tie the running code to a file on disk.

### 1.8.4 Guards and observers outside the process

Before launch the harness checks the firewall rule read-only (`scripts/assert-runtime.ps1`), the Steam TLS chain, DNS answers and Valve's announced address prefixes from RIPEstat, and records live-install metadata. During the run a reader thread tees stdout and watches for AI-guard receipts (stopping the run if none arrive for 35 s), and a polling loop runs PowerShell about once a second to list sockets and processes and stop the server on an endpoint-policy violation (`runtime-settled.py:468-527`). Run 183's manifest records observed poll gaps of 3.8 to 6.1 s, so short-lived connections can be missed (**DEMONSTRATED** manifest `pollObservedGapsMs`). These checks protect the host network; they do not measure bot behaviour.

### 1.8.5 Instrumentation inside the process

| Instrument | What it records | Where | Evidence |
|---|---|---|---|
| Console markers `N5_<TAG> {json}` | Configuration receipts, AI-guard checks, registrations, worker costs, drain summary | `-server.log` (via launcher tee) | **DEMONSTRATED** run 183, about 60 distinct tags |
| Evidence writer journals | Diagnostic rows (41 tags in run 183, for example `N5_NATIVE_BRAIN_OBSERVE` 73,579, `N5_TARGET_UTILITY` 53,199, `N5_DELEGATION_RECEIPT` 9,167), completion records, snapshots, perception audits | `-evidence-completions.jsonl`, `.diagnostics.log`, `-snapshots.jsonl`, `-perception-audit.jsonl` | **DEMONSTRATED** run 183; 258,804 records written, 0 dropped |
| Frame-cost journal | Wall time per plugin callback per tick, GC counts | `-frame-costs.jsonl` | **SUPPORTED** `FirstBot/PluginFrameCosts.cs:8-20`, `FirstBot/N5PluginBase.cs` |
| Decision trace | 256-byte binary rows per decision (`n5-decision256-v1`) | `-leash-trace.jsonl` | **SUPPORTED** `FirstBot/Decision/Trace/DecisionTrace.cs`; consumed by `scripts/leash-report.py:8-19` |
| SourceTV demo | Full match recording | `bot/demos/run183-.../recording.dem` (46.8 MB) | **DEMONSTRATED** file exists |

Run 183 produced 21 log files in `bot/logs`, about 1.3 GB in total, dominated by the completion journal (522 MB), the frame-cost journal (408 MB) and the diagnostics log (321 MB). Three journals whose paths were set were not produced (`-lane-diagnostic.jsonl`, `-lane-events.jsonl`, `-guardian-nav-probe.jsonl`).

### 1.8.6 Scoring and offline checks

Scoring happens after the run, from files. The tracked scripts in `scripts/` parse console markers and journals; for example `leash-report.py` decodes the binary decision rows, `run8-report.py` measures stall episodes and frame-cost gates (p95 at most 5 ms, maximum at most 15.6 ms), `check-snapshots.py` validates snapshot and cost envelopes, and `frame-cost-contributors.py` ranks callbacks in the p95 tail (**SUPPORTED**, details in [chapter 6](D31_06_control-and-observability.md)). Run 183 was scored by `_scratch/n5-lr-ab-prep/scripts/native-farming-evidence.py`, which is not in the snapshot, and its comparison gate was skipped for the reference configuration (`paired-runs.py:182-184`).

Offline, the repository has 40 C# test or tool projects: 24 console `*Checks` projects, 7 xunit projects and 8 console projects under `tests/`, and `ValveReplayTool`, plus Python tests. None references `FirstBot.csproj`. Projects that test `FirstBot` code compile its source files directly through `<Compile Include="../FirstBot/...">`, and the replica tests reference only `src/Utility` (**SUPPORTED**, csproj search). This means offline tests exercise the same source text but never the Deadworks boundary: anything that touches a native pointer, a schema view or a callback is either stubbed or untested offline. A team mail claims 1,865 passing tests for this commit (`_scratch/n5c-mail183.txt`); this was not re-run here (**ASSUMED**).

## 1.9 Where team documents and the source disagree

| Team statement | What the source and runs show | Evidence |
|---|---|---|
| The modular plan separates Perception, Utility, Movement and Aim modules behind a host that owns callbacks and final command composition, with "exactly one authority" writing each command channel (`2026.11.26-17.39_plan_modular-bot-implementation.md` lines 26, 104). | Only the first step exists. `Bot.Host` forwards four lifecycle calls; all callbacks, command composition, movement and aim remain in `FirstBot.dll`, mostly in the static `LeashingNativeController`. There are no Movement or Aim projects. Command composition is a fall-through chain inside `FirstBot.ComposeForFrame` (leash controller, then `LaningController`, then `CombatController`, then the probe), not a module contract (`FirstBot/FirstBot.cs:271-338`). In native-aim modes the input channels are split between writers in different callbacks: Valve's brain decides and composes the usercmd, `OnProcessUsercmds` may rewrite axes, and `OnAbilityAttempt` forces or blocks buttons (1.5.2). | **SUPPORTED** |
| "Core projects reference contracts, not Deadworks" (same plan, line 74). | True for `src/`. But the replica is fed from `FirstBot` through version-guarded raw offset reads and schema reads, so its live inputs depend on Valve's private layout. | **SUPPORTED** |
| The launcher in `scripts/` runs the series. | Run 183 used untracked `_scratch` scripts. | **DEMONSTRATED** run 183 manifest |
| Fixed-path swap includes "hash re-verification at `bot\`" (team memory note on the swap standard). | A later user rule narrowed verification to critical pins. The 6883 swap profile hashes no files, and run 183's plugin and staging hashes were reused from the plan rather than recomputed. | **SUPPORTED** `fixed_swap_profile.py:49-52`; **DEMONSTRATED** run 183 manifest `hashProvenance`; `bot/swap-state.json` |
| The run plan says `mode: "observe"` with executors valve/valve. | The plan's native flags overrode this; run 183 seated six team-2 Delegation actors under replica control. | **DEMONSTRATED** `N5_LEASH_REGISTER`, `N5_REPLICA_CONTROL_SEATED`; plan.json |
| The native field offsets apply to builds 6882 and 6883. | They were decoded from 6882. For 6883, n8 compared 59 functions by address and body and found the replica-relevant ones unchanged; individual offsets were not re-decoded on 6883. Run 183 read plausible values on 6883 (working and assigned lanes 1/4/6), but rejected the pick-range field as implausible (value -1) in 1,965 of 7,030 full reads. | **SUPPORTED** artifact `2026.11.25-23.37_effort_native-bot-reuse/binary/bot-targeting-6882-n8/bodycmp-6883.txt`; **DEMONSTRATED** run 183 `N5_NATIVE_BRAIN_OBSERVE` rows |

## 1.10 Open gaps

1. Deadworks' native host is closed to this review. Which engine functions it hooks and how it resolves them is **ASSUMED** from team notes on the upstream source, not first-party.
2. Thread identity of plugin callbacks, plugin dispatch order within a frame, and the order of frame and usercmd callbacks within a tick are **UNKNOWN**.
3. How the run-183 plugin bundle was built, and who invoked the launcher, are **UNKNOWN**.
4. The harness scripts that produced run 183 are untracked; their behaviour here is read from their current files, which may have changed since the run.
5. The per-file hash verification in the swap tool has not been exercised in the runs examined; whether it works is **UNKNOWN**.

## Questions for the brain-off chapter

1. Can Valve's navigator (`CAI_CitadelPlayerBotNavigator`, reached through the brain's `m_pNavigator`) execute a path for an owned bot when native AI is off? **UNKNOWN** in this chapter.
2. Does every route from our code to the navigator pass through the brain's schedule machinery (`MoveTo` puts the brain in `SCHED_FORCED_GO`), or is there a route that does not re-engage schedule selection? **UNKNOWN**.
3. Native AI is one match-wide flag (1.6). Is there a way to keep the brain from deciding for an owned bot without that flag, for example through the `OnNpcSelectSchedule(void* npc, byte* chosenId)` entry (1.4.3)? **UNKNOWN**.
4. Can Valve's aim, fire, cast and purchase routines be invoked by our code with the brain off, and what do they read (for example the enemy slot that `SetEnemy` writes)? **UNKNOWN**.
5. In AI-off mode, what is the execution route for our ability and purchase ports? **UNKNOWN** in this chapter.
