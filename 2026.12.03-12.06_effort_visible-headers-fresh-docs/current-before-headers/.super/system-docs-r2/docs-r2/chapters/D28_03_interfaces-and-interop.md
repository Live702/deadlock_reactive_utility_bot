**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-13.05
**Updated:** 2026.11.30-14.12
**Purpose:** Define the interfaces Valve and Deadworks expose, show exactly how native functionality becomes reachable from our C# code, and classify every interface the bot uses by accessibility and evidence.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: docs agent A for n1
RM.prov.supersedes: docs/chapters/03_interfaces-and-interop.md (2026.11.30 first edition)
RM.prov.grounding: metadata and IL dump of DeadworksManaged.dll, .Api.dll, .Game.dll v0.6.5 (identical in bot/ and bot-6883/); their XML docs; source snapshot 3f7f431; run 183 logs; n8 binary artifacts under 2026.11.25-23.37_effort_native-bot-reuse/binary
```

# 3. Interfaces and interop

## Evidence legend

| Label | Meaning in this chapter |
|---|---|
| **DEMONSTRATED** | Seen in a game run; run number and log line cited. Runtime citations are run 183 unless stated: `bot/logs/run183-CONTROL-6v6-3f7f431-6883-1x-*`. |
| **SUPPORTED** | Read in our source (`path:line` relative to `.super/source-3f7f431`), read in Deadworks assembly metadata, IL or shipped XML documentation, or decoded from Valve's binary with a cited artifact. |
| **ASSUMED** | Stated by team or third-party documentation without first-party evidence available here. Source cited. |
| **UNKNOWN** | No sufficient evidence. |

Each link in a call path is also marked **proven** (its existence is SUPPORTED or DEMONSTRATED first-hand) or **assumed**.

The Deadworks facts in this chapter come from a metadata and IL dump of the DLLs actually deployed for build 6883 (`bot-6883/server/game/bin/win64/managed/`, byte-identical to those in `bot/server/...`), made with a small reader in `/var/tmp/deadlock-scratch/docs-a/`. The dump outputs are `mdump/api.txt` (public API), `mdump/api-all.txt` (including internal types), `mdump/host.txt` (entry points) and `ilmap/map.txt` (which wrapper calls which native helper). The full surface is listed in the [API inventory](../reference/D36_02_api-inventory.md).

This chapter uses the vocabulary of [chapter 1, section 1.0](D26_01_system-architecture.md#10-valves-code-and-valves-brain). For each interface the question is which layer of Valve's bot it reaches: the brain (the decision layer: conditions, schedule selection, tasks, enemy choice, its own move, shoot, cast and buy decisions), or execution code (navigator, movement keys, aim, fire, cast, purchase), and whether a call re-engages the brain. Use of Valve's execution code is the goal; a call that leaves the brain deciding is the problem. The lead chapters [brain-off movement](D24_00a_brain-off-movement.md) and [brain-off aim, fire, abilities and purchases](D25_00b_brain-off-aim-fire-abilities-purchases.md) take each execution route in turn.

## 3.1 Accessibility classes

Every interface in this chapter is placed in one of five classes.

| Class | Meaning | Typical stability risk |
|---|---|---|
| **P: public** | Offered by Valve or Deadworks for outside use and documented as such: console commands, convars, named game events, entity inputs and outputs, the Deadworks managed API. | Changes are visible in release notes or the generated API. |
| **N: exposed through existing native integration** | Reachable only because Deadworks' native host already hooks or wraps a Valve function: plugin callbacks, `Bots`, `CAI_BaseNPC` orders, navigation and trace helpers, schema views. | Breaks when a game update moves a function Deadworks resolves by signature. |
| **D: internal, found by decompilation** | Valve-private data or behaviour located by reading `server.dll`: raw field offsets, the meaning of brain fields, schedule semantics. Our code reads such data through pointers Deadworks returns. | Breaks silently on any layout change; guarded only by our version check. |
| **X: not accessible** | Exists in Valve's code but cannot be reached from our code without new native work (a new hook, a call by address, or a Deadworks patch). | n/a |
| **U: accessibility unverified** | Offered by an interface, but whether it has the needed effect on Valve's bot has not been shown. | n/a |

## 3.2 What Valve exposes

Valve ships no bot API for the dedicated server. What it offers publicly is the standard Source 2 server surface.

| Surface | Examples relevant to bots | Class | How our code reaches it | Evidence |
|---|---|---|---|---|
| Console commands | `quit`; `buyitem <item>` as a client command | P | `Server.ExecuteCommand`, `Server.ExecuteCommandAsPlayer`, `Server.ClientCommand` | **SUPPORTED** `FirstBot/FirstBot.cs:398`; `FirstBot/LeashingNativeController.Purchases.cs:124, 130` |
| Convars | `citadel_solo_bot_match`, `citadel_bot_brain_stop_shooting_los_time`, `citadel_bot_brain_disable_movement`, `citadel_bot_brain_disable_attacks`, `citadel_bot_brain_disable_gun_attacks`, `citadel_bot_brain_force_schedule`, `bot_puppet`, `host_timescale`, `citadel_default_bot_difficulty` | P | `ConVar.Find(name)` then `Get*`/`Set*` | **SUPPORTED** `FirstBot/LeashAiGuard.cs:23-39`; **DEMONSTRATED** run 183 `server.log` 3781 (values read back) |
| Named game events | `entity_killed`, `item_pickup`, `currency_missed`, `currency_claimed_display`, `currency_denied` | P | `[GameEventHandler("name")]` methods | **SUPPORTED** `FirstBot/FirstBot.cs:78, 502`; `FirstBot/RuneObserver.cs:87`; `FirstBot/SoulObserver.cs:97, 107` |
| Entity outputs | `OnCampCleared`, `OnBreak` | P | `[EntityOutputHook(class, output, HookMode.Post)]` | **SUPPORTED** `FirstBot/CombatController.cs:249, 258`; `FirstBot/PhaseCampProducer.cs:106` |
| Schema system (runtime reflection of class layouts) | Field names such as `CAI_BaseNPC.m_pEnemyServices` | P (engine facility) used through N | Deadworks `GetSchemaField` helper and generated views | **SUPPORTED** 3.4.3 |
| Launch options | `-dedicated -nomaster -allow_no_lobby_connect +map dl_midtown` | P | Launcher argv | **DEMONSTRATED** run 183 `server.log` 45 |
| Bot classes and functions in `server.dll` | `CCitadelPlayerBot`, the brain and its scheduler, choosers, navigator | D or X | Only through Deadworks helpers (N) or raw reads (D) | [chapter 2](D27_02_valve-native-bot.md) |

Bot-specific convars control Valve's bot globally, not per bot. None of them selects a bot's goal or target. Some switch parts of the brain's behaviour off (`citadel_bot_brain_disable_movement`, `_disable_attacks`, `_disable_gun_attacks`); whether each disables a decision, its execution, or both is **UNKNOWN** in this chapter.

## 3.3 What Deadworks exposes

### 3.3.1 Plugin lifecycle and callbacks

A plugin derives from `DeadworksPluginBase` (or implements `IDeadworksPlugin`) and overrides virtual methods. Deadworks v0.6.5 defines 33 of them. The table lists those our code overrides; the rest are in the [API inventory](../reference/D36_02_api-inventory.md#2-plugin-callback-surface).

| Callback (signature) | Native entry point that feeds it | Return effect | Our overrides | Class |
|---|---|---|---|---|
| `void OnLoad(bool isReload)` | plugin loader | none | 11 classes; `N5PluginBase` attaches the writer thread first (`FirstBot/N5PluginBase.cs:32-37`) | P |
| `void OnUnload()` | plugin loader | none | flush and drain (`FirstBot/N5PluginBase.cs:75-82`) | P |
| `void OnStartupServer()` | `EntryPoint.OnStartupServer(byte* mapNamePtr)` | none | state reset in 14 classes | N |
| `void OnGameFrame(bool simulating, bool firstTick, bool lastTick)` | `EntryPoint.OnGameFrame(byte, byte, byte)` | none | main planning loop (`FirstBot/FirstBot.cs:370`) and 15 other classes | N |
| `void OnProcessUsercmds(ProcessUsercmdsEvent e)` | `EntryPoint.OnProcessUsercmds(int playerSlot, byte* batchBytes, int batchLen, int numCmds, byte paused, float margin, byte* outBatchBytes, int* outBatchLen)` | edited commands are returned through the out buffer | `FirstBot/FirstBot.cs:238` | N |
| `void OnAbilityAttempt(AbilityAttemptEvent e)` | `EntryPoint.OnAbilityAttempt(int playerSlot, void* pawn, ulong held, ulong changed, ulong scroll, ulong* outForcedButtons)` | `Block(button)` and `Force(button)` change what the ability system sees this think | `FirstBot/FirstBot.cs:531` | N |
| `HookResult OnTakeDamage(TakeDamageEvent e)` | `EntryPoint.OnTakeDamageOld(void* entity, void* info, void* result)` | `HookResult` can veto; we always continue | `CombatController`, `StructureSafetyObserver` | N |
| `void OnModifierEvent(ModifierEvent e)` | `EntryPoint.OnModifierEvent(uint, void* caster, void* target, void* castEntity, void* eventData)` | none | damage and kill evidence (`FirstBot/FirstBot.cs:504` and 4 others) | N |
| `void OnEntityCreated/OnEntityDeleted(...)` | `EntryPoint.OnEntityCreated/OnEntityDeleted(void* entity)` | none | identity inventories | N |
| `void OnPawnHeroInitialized(CCitadelPlayerPawn pawn)` | `EntryPoint.OnPawnHeroInitialized(void* pawn)` | none | readiness and lane assignment (`FirstBot/FirstBot.cs:466`) | N |
| `void OnCheckTransmit(CheckTransmitEvent e)` | `EntryPoint.OnCheckTransmit(int playerSlot, void* transmitBits)` | `Hide(entity)` can suppress networking; we only read | `FirstBot/PolicyPerception.cs:228` (records what each team's client would receive) | N |
| `HookResult OnClientConCommand(ClientConCommandEvent e)` | `EntryPoint.OnClientConCommand(void* controller, byte* cmd, int argc, byte** argv)` | can veto; we continue | `FirstBot/PurchasePortIntegration.cs:89` | N |

`OnNpcSelectSchedule(NpcSelectScheduleEvent e)` is exposed (fed by `EntryPoint.OnNpcSelectSchedule(void* npc, byte* chosenId)`, returns a replacement schedule name through `e.Override`). It is the only Deadworks interface that can replace the brain's schedule choice at the moment the brain makes it. Our code does not override it (**SUPPORTED**, search of `FirstBot` and `src`). Whether it fires for hero-bot brains as well as troopers is **UNKNOWN** (class U).

### 3.3.2 Curated services and wrappers used for bot control

Signatures are as dumped from `DeadworksManaged.Api.dll`. "Native helper" is the `NativeCallbacks` function pointer the wrapper calls, from the IL scan.

The "Layer" column says which part of Valve's bot a member reaches. It is read from the Deadworks XML doc quoted in the same row.

| Member | Signature | Native helper(s) | What it does (Deadworks XML doc) | Our call sites | Class | Layer |
|---|---|---|---|---|---|---|
| `Bots.Add` | `static CCitadelPlayerPawn Add(Heroes? hero, int team, Vector3 position, BotDifficulty? difficulty = null, bool assignLane = true)` | `BotCreate`, `FindConVar`, `GetConVarInt`, `SetConVarInt` | "Adds a bot hero, like citadel_create_unit... joins as a fake client named BotN". Temporarily sets the difficulty convar. | `FirstBot/FirstBot.LeashingFixture.cs:75`; `FirstBot/FirstBot.cs:146, 206` | N | bot creation |
| `Bots.AiEnabled` | `static bool AiEnabled { get; }` | `BotGetMatchFlagOffset` | "Whether bot heroes play on their own... Same as citadel_solo_bot_match." | 36 sites, for example `FirstBot/LeashAiGuard.cs:27` | N | brain on/off state (match-wide) |
| `Bots.SetAiEnabled` | `static bool SetAiEnabled(bool enabled)` | `BotGetMatchFlagOffset` | "Turns the bot AI on or off for every bot." | `FirstBot/LeashAiGuard.cs:32` | N | brain on/off switch (match-wide) |
| `Bots.SetMoveInput` | `static void SetMoveInput(CCitadelUserCmdPB usercmd, CCitadelPlayerPawn pawn, Vector3 moveTo, Vector3? lookAt = null, bool jump = false)` | none (pure managed) | "Fills in a usercmd that moves a bot hero towards a point. Call ... while [AI] is off." | AI-off paths, for example `FirstBot/FirstBot.cs:280, 320` | N | none of Valve's bot; managed helper for our own movement executor, brain off |
| `CCitadelPlayerPawn.BotBrain` | `CCitadelPlayerBotNPCBrain BotBrain { get; }` | `BotGetBrain` | "The bot's brain, or null if this hero isn't a bot's." | 39 sites | N | handle to the brain object |
| `CCitadelPlayerPawn.SetBotLane` | `bool SetBotLane(LaneColor lane)` | `BotSetLane` | "Sets the lane the bot pushes while [AI] is on." | `FirstBot/FirstBot.cs:486` | N | brain input (lane the brain pushes, AI on) |
| `CCitadelPlayerPawn.BotLane` | `LaneColor BotLane { get; }` | `BotGetLane` | lane readback | `FirstBot/FirstBot.cs:487` | N | brain state, read |
| `CAI_BaseNPC.MoveTo` | `void MoveTo(Vector3 goal, bool run = true, float tolerance = 0)` | `NpcMoveTo` | "Sends the NPC to a point, like npc_go. The NPC ignores enemies and damage until it arrives or the path fails, then resumes its own AI. Most orders over 3000 units of path fail." | `FirstBot/ValveAimResearchAdapter.cs:73` | N | execution (navigation to our goal) entered through the brain's schedule machinery; brain resumes its own AI after |
| `CAI_BaseNPC.Stop` | `void Stop(bool instant = false)` | `NpcStopMoving` | "Drops the current move order, like npc_stop_moving." | `FirstBot/LeashingNativeController.StopSeam.cs:16` | N | execution (drops a move order) |
| `CAI_BaseNPC.SetEnemy` | `void SetEnemy(CBaseEntity enemy)` | `NpcSetEnemy` | "Sets the NPC's enemy... The AI re-picks its enemy every think and may switch to a closer one." | `FirstBot/ValveAimResearchAdapter.cs:41` | N, effect U | brain state (enemy); the brain re-picks while on |
| `CAI_BaseNPC.SetSchedule` | `bool SetSchedule(string name)` | `NpcSetSchedule` | "Starts a schedule... Returns false if the NPC refuses it." | `FirstBot/LeashingNativeController.Delegation.cs:60` (hold experiment, default off); `...ZiplineTravel.cs:198` | N | brain schedule machinery |
| `CAI_BaseNPC.Schedule` | `string Schedule { get; }` | none (schema read) | "Running schedule... Null between schedules." | `FirstBot/LeashingNativeController.Delegation.cs:141` | N | brain state, read |
| `CAI_BaseNPC.Enemy` | `CBaseEntity Enemy { get; }` | `GetEntityFromHandle` | "Entity the NPC is fighting, or null." | `FirstBot/ValveAimResearchAdapter.cs:34, 44` | N | brain state, read |
| `CCitadelPlayerBotNPCBrain.ApplyMovement` | `bool ApplyMovement(CCitadelUserCmdPB usercmd, Vector3? lookAt = null)` | `BotGetMoveInput`, `BotGetPawn` | "Fills in a usercmd that walks the bot along its brain's path... with [AI] off, after MoveTo." | AI-off `brain` probe mode only (`FirstBot/FirstBot.cs:294`) | N | execution (path following along the brain's path) with AI off, after `MoveTo`; the documented brain-off route to Valve's path |
| `Nav.GetNearestPoint` | `static Vector3? GetNearestPoint(Vector3 position, float maxDistance = 10000, int hull = 0)` | `NavGetNearestPoint` | snap to nav mesh | 69 sites | N | engine nav mesh, not the bot |
| `Nav.FindPath` | `static NavPath FindPath(Vector3 start, Vector3 goal, int hull = 0, bool allowPartial = false, bool simplify = true)` | `NavFindPath` | path on Valve's nav mesh | `FirstBot/GlobalNav.cs:24` (wrapped as `GlobalNav.FindPath`, called from `FirstBot/FirstBot.cs:119`, `FirstBot/CombatController.cs:84` and others) | N | engine nav mesh, not the bot navigator |
| `Nav.GetArea`, `Nav.GetRandomPoint` | see inventory | `NavGetArea`, `NavGetRandomPoint` | area attributes, random reachable point | `FirstBot/FirstBot.cs:110` and others | N | engine nav mesh |
| `Trace.TraceShape` | `static void TraceShape(Vector3 start, Vector3 end, Ray_t ray, CTraceFilter filter, ref CGameTrace trace)` | `PhysicsQueryPtr`, `TraceShapeFn` | physics query | `FirstBot/NativePickLos.cs:97`; `FirstBot/NativeFrontDrop.cs` | N | engine physics |
| `Trace.SimpleTrace` | see inventory | same | line trace with layers | `FirstBot/NativePlanningSight.cs:21` | N | engine physics |
| `GameRules.Pointer` | `static nint Pointer { get; }` | resolved by native host | "Raw pointer to the CCitadelGameRules instance." | `FirstBot/NativeFieldReader.cs:163-189` | N (pointer), D (what we read at it) | game state |
| `NativeEntity.Handle` | `nint Handle { get; }` | n/a | "Raw pointer to the native object." | `FirstBot/NativeFieldReader.cs:38-145`; `FirstBot/NativeBrainObserver.cs:55-115` | N (pointer), D (offsets) | raw pointer (brain fields read through it) |
| `CBaseEntity.Schema` (extension) | returns a generated `Schema.*` view | `GetSchemaField` | typed field access | brain and pawn schema reads, 3.4.3 | N | schema fields (brain state read through it) |

### 3.3.3 Data models

The managed model is a thin wrapper over native objects. `NativeEntity` holds a raw pointer; `CBaseEntity` adds an entity handle and re-resolves the pointer on access ("Subclasses that use handle-based identity override this to re-resolve each access", XML doc). `CCitadelPlayerPawn` (the hero body), `CCitadelPlayerController` (the participant), `CCitadelPlayerBotNPCBrain` (the hidden brain NPC) and `CCitadelAbilityComponent` are separate objects linked by handles. Input commands are protobuf messages (`CCitadelUserCmdPB` with `Base: CBaseUserCmdPB` holding `Forwardmove`, `Leftmove`, `Viewangles`, `ButtonsPb.Buttonstate1..3`). The generated `DeadworksManaged.Game.Schema` namespace mirrors Valve's schema classes (5,099 types). Our code identifies bots by pawn entity handle and keys usercmd intents by controller slot (`FirstBot/FirstBot.cs:46-48, 364`).

## 3.4 How native functionality becomes reachable from C#

Nine mechanisms carry information across the native boundary. The first three are Deadworks' own machinery; the rest are how our code uses them.

### 3.4.1 Native-to-managed callbacks (class N)

Deadworks' native host calls 33 static methods on `DeadworksManaged.EntryPoint` with raw pointers. `EntryPoint.Initialize(nint callbacksPtr)` receives the helper table at start-up. The loader then dispatches each entry point to every plugin's matching virtual method (**SUPPORTED** metadata of `DeadworksManaged.dll`). Which Valve function each entry point is hooked onto is not visible in the managed binaries (**ASSUMED**: team research `2026.11.24-20.36_research_deadworks-framework-implementation-reference.md`, section 5, cites the upstream `deadworks/src/Core/Hooks/ProcessUsercmds.cpp`).

### 3.4.2 Managed-to-native helper calls (class N)

`DeadworksManaged.Api.NativeCallbacks` is a struct of 181 function pointers; `NativeInterop` exposes them as unmanaged `delegate*` properties, for example `delegate*<void*, float*, byte, float, void> NpcMoveTo` and `delegate*<void*, void*, void> NpcSetEnemy`. Every curated wrapper that does more than read memory calls one of these (**SUPPORTED** metadata and IL scan; full list in the [API inventory](../reference/D36_02_api-inventory.md#3-native-helper-table)). Our code never calls `NativeInterop` directly.

### 3.4.3 Schema field access (class N, data often D)

`SchemaAccessor<T>` asks the native helper `GetSchemaField` for a class and field name, caches the returned offset, and then reads or writes `T` at entity pointer plus offset. Writes call `NotifyStateChanged` (IL scan: `SchemaAccessor.Resolve -> GetSchemaField`, `SchemaAccessor.Set -> NotifyStateChanged`). Generated views in `DeadworksManaged.Game.Schema` do the same with typed members, and Deadworks documents that they "throw `SchemaFieldMissingException` for removed/renamed fields" (**ASSUMED**, team research section 2 citing the upstream README).

Schema access is how our code reads Valve's brain without raw offsets where Valve's schema names the field:

| Read | Code | Purpose |
|---|---|---|
| `Schema.CAI_BaseNPC.m_Scheduler.m_ScheduleState.m_nCurTask`, `.m_nTaskStatus` | `FirstBot/LeashingNativeController.Delegation.cs:144` | task index and status after a `MoveTo` |
| `Schema.CAI_BaseNPC.m_pNavigator.m_pPath.m_goal.m_goalLocation.m_vWorldSpacePos`, `.m_Type` | `...Delegation.cs:145-150` | the navigator's cached goal |
| `Schema.CAI_BaseNPC.m_pEnemyServices.m_flTimeEnemyChanged` | `FirstBot/ValveAimResearchAdapter.cs:31, 49` | when Valve last changed enemy |
| `Schema.CAI_BaseNPC.m_Conditions` (address only), `m_pEnemyServices`, `m_pSenses` (pointers only) | `FirstBot/NativeFieldReader.cs:72, 80, 104` | base pointers for raw reads (3.4.4) |
| `Schema.CCitadelPlayerPawn.m_pBot` (pointer only) | `FirstBot/NativeFieldReader.cs:54` | base pointer of Valve's `CCitadelPlayerBot` object |
| `Schema.CCitadel_Ability_ZipLine.m_flDamagedTime`, `m_eAttachState` | `FirstBot/NativeFieldReader.cs:121-122` | zipline usability |
| Weapon VData `m_mapWeaponInfos[...].m_flRange`, `m_flBulletDamage`, `m_flCycleTime` | `FirstBot/LeashingNativeController.cs:195-197` | weapon range and damage |

**DEMONSTRATED**: run 183 delegation receipts carry schedule, task index and navigator goal values read this way (diagnostics line 225: `"Schedule":"SCHED_FORCED_GO","TaskIndex":0,...,"GoalX":-8156.25`).

### 3.4.4 Raw memory reads at decoded offsets (class D)

Where Valve's schema does not name a field, our code reads it with `Marshal.ReadByte/ReadInt16/ReadInt32/ReadInt64/ReadIntPtr` at a constant offset from a pointer Deadworks returned. The offsets were decoded by a team member (n8) from `server.dll` build 6882 by static disassembly and are listed in `src/Utility/ValveReplica/ValveNativeFields.cs:7-47`. Four rules are coded around them (`ValveNativeFields.cs:3-6`, `FirstBot/NativeFieldReader.cs:5-6`):

1. Version guard: `game/citadel/steam.inf` ServerVersion must be 6882 or 6883, else nothing is read and the reason is logged (`ValveNativeFields.cs:16, 162-202`). **DEMONSTRATED** run 183 `N5_VERSION_PROBE {"version":6883,"refusal":null}`.
2. Pointer validity and exceptions turn into `null` plus a named error.
3. Each value is tagged with its source (`offset:+0x...` or `schema:...`).
4. Read-only. No `Marshal.Write*` exists in our source.

A plausibility check then drops values that look like a wrong-object read (`ValveNativeFields.cs:49-74`; `FirstBot/NativeFieldReader.cs:126-128`). The full offset table, with meaning and consumer, is in the [API inventory, section 7](../reference/D36_02_api-inventory.md#7-native-offsets-read-by-our-code).

Two raw reads in `NativeBrainObserver` do not use the shared constants: entity byte `+0x2f1` (lane-structure type) and int `+0xc40` (structure state) on arbitrary entities (`FirstBot/NativeBrainObserver.cs:55-56, 71-72, 115`). `ResolveOne` checks the version guard first; `ResolveMemory` runs only on fields that passed it; the lambda in `PickLosFor` (`:115`) reads `+0x2f1` without its own guard and relies on its caller having checked `NativeFieldReader.Refusal` (`:807`).

**DEMONSTRATED** run 183: 7,030 `N5_NATIVE_BRAIN_OBSERVE` rows carried a full native-field read on build 6883 (only at Valve's re-selection instants; the other 12,658 rows with the key carry `null`). Lane fields read back as consistent lane numbers (for example working lane 1 with assigned lane 1 in 1,816 rows), pending ability as `0xffff` (none). The pick-range field (`brain+0x1710`) was rejected as implausible (value `-1`) in 1,965 of those 7,030 rows, so at least that offset's meaning is not confirmed on 6883.

### 3.4.5 Native orders through curated NPC methods (class N)

`MoveTo`, `Stop`, `SetEnemy` and `SetSchedule` change the brain's state through Deadworks helpers. These are the only writes into Valve's bot apart from input commands and convars. `MoveTo` is the route by which our code invokes Valve's navigator; it enters the brain's schedule machinery as a forced-go order. Their semantic effects, as Deadworks documents them, matter for who decides: `MoveTo` behaves like the `npc_go` debug command and makes the brain ignore enemies until arrival or path failure; with AI on, the brain may drop the order for its own plans; `SetEnemy` can be undone by the brain's next enemy re-pick. In each case the problem is the brain deciding over our order while it is on, not the navigator executing it. These semantics are **SUPPORTED** only as Deadworks documentation; their effect on our bots is measured in 3.5.

### 3.4.6 Input command rewriting (class N)

`OnProcessUsercmds` gives a plugin the parsed protobuf commands for one player slot and sends edits back through the entry point's output buffer (**SUPPORTED** `EntryPoint.OnProcessUsercmds` signature). Our code rewrites axes, view angles and the three button masks in AI-off mode (`FirstBot/FirstBot.cs:247-269`), masks buttons to attack and reload for the `Ours` and `Valve` executors in native-aim mode (`FirstBot/ValveAimResearchAdapter.cs:80-111, 123-124`), and leaves the command untouched for `Delegation` (`FirstBot/ValveAimResearchAdapter.cs:114-121`). With `Delegation` the command that reaches the game is therefore the one Valve's bot built: the brain's decisions plus Valve's execution of our goal.

### 3.4.7 Ability-attempt button force and block (class N)

`OnAbilityAttempt` runs before ability execution with the held, changed and scroll masks and an output for forced buttons. `AbilityAttemptEvent.Block(button)` and `Force(button)` change what the ability system acts on that think. Our code uses it for level-up presses, mantle blocking, rune melee, mid-boss fire, ability ports and zipline dismounts (**SUPPORTED** call sites in [chapter 1, 1.5.2](D26_01_system-architecture.md#152-per-frame-and-per-command-execution)).

### 3.4.8 Console commands, convars, game events and entity outputs (class P)

Covered in 3.2. Console commands run through the native helpers `ExecuteServerCommand`, `ExecuteCommandAsPlayer` and `ClientCommand`; convars through `FindConVar`, `GetConVar*` and `SetConVar*` (IL scan).

### 3.4.9 Navigation and physics queries (class N)

`Nav.*` and `Trace.*` call Valve's nav mesh and physics query system through helpers (`NavGetNearestPoint`, `NavFindPath`, `TraceShapeFn` with `PhysicsQueryPtr`). They answer geometric questions but do not use Valve's bot navigator or the brain; our own movement executor and the replica's line-of-sight probe are built on them (`FirstBot/GlobalNav.cs`, `FirstBot/NativePickLos.cs:8-20`).

## 3.5 Concrete round trip in the run-183 configuration

The diagram shows one frame and one usercmd batch for one team-2 bot, with native AI on, native-aim mode and the Delegation executor under replica control.

![Round trip in the Delegation configuration](../diagrams/a-roundtrip-delegation.svg)

In this configuration the brain is on. Our code decides the goal and the enemy; Valve's navigator executes the goal, invoked by our `MoveTo` through the brain's schedule machinery; the brain decides aim, fire, casts and purchases. Run 183 is post-directive, so the brain deciding for these team-2 bots is **DRIFT** ([chapter 1, section 1.0](D26_01_system-architecture.md#10-valves-code-and-valves-brain)).

| Step | From | To | Link | Status |
|---|---|---|---|---|
| 1 | Valve server frame | Deadworks frame hook | native hook in `deadworks.exe` | assumed (closed binary); effect **DEMONSTRATED** (per-frame rows exist) |
| 2 | frame hook | `EntryPoint.OnGameFrame(byte, byte, byte)` | unmanaged call into the CLR | proven (**SUPPORTED** entry-point metadata) |
| 3 | loader dispatch | `N5PluginBase.OnGameFrame` then `FirstBot.OnGameFrameCore` | virtual call | proven (`FirstBot/N5PluginBase.cs:25-30`; `FirstBot/FirstBot.cs:370`) |
| 4 | `OnGameFrameCore` | `PlanCommandIntents`, `ControllerHost.Pump()` to `LeashingNativeController.Pump/Plan` | managed call | proven (`FirstBot/FirstBot.cs:340-368`; `FirstBot/LeashingNativeController.cs:169-186`) |
| 5 | `ComposeForFrame` | `LeashingNativeController.Apply` then `ApplyNativeAim` | managed call | proven (`FirstBot/FirstBot.cs:274-275`; `FirstBot/LeashingNativeController.cs:494-501`) |
| 6 | `ApplyNativeAim` | `ApplyDelegatedMovement`, which runs `GoalDelegationAdapter.Update` | managed call; replica order replaces utility intent when control is on | proven (`FirstBot/LeashingNativeController.NativeAim.cs:117, 172-175`; `FirstBot/LeashingNativeController.Delegation.cs:36-37`) |
| 7 | adapter decides `MoveTo` | `ValveAimResearchAdapter.RequestValveMove` | managed call | proven (`FirstBot/LeashingNativeController.Delegation.cs:43-54`) |
| 8 | `RequestValveMove` | `CAI_BaseNPC.MoveTo(goal, run: true, tolerance)` | Deadworks wrapper | proven (`FirstBot/ValveAimResearchAdapter.cs:73`) |
| 9 | `MoveTo` | `NativeInterop.NpcMoveTo` | function pointer | proven (IL scan) |
| 10 | `NpcMoveTo` | Valve brain's schedule machinery: new forced-go navigation order, executed by Valve's navigator | Valve internal | assumed mechanism ("like npc_go", XML doc); outcome **DEMONSTRATED**: the same-frame readback shows `SCHED_FORCED_GO` task 0 (diagnostics line 225) |
| 11-12 | `ReadDelegationState` | brain schema views (`m_Scheduler`, `m_pNavigator`) | schema read | proven; **DEMONSTRATED** 9,167 `N5_DELEGATION_RECEIPT` rows |
| 13 | Valve usercmd processing for the bot slot | Deadworks usercmd hook | native hook | assumed; effect **DEMONSTRATED** (3,652 sampled `N5_NATIVE_COMMAND_RECEIPT` rows) |
| 14 | hook | `EntryPoint.OnProcessUsercmds` with protobuf bytes | unmanaged call, protobuf parse | proven signature; parse **SUPPORTED** by `ProcessUsercmdsEvent.Usercmds : List<CCitadelUserCmdPB>` |
| 15 | dispatch | `FirstBot.OnProcessUsercmdsCore` then `ApplyNativeInput` | managed call | proven (`FirstBot/FirstBot.cs:238-246`) |
| 16 | `ApplyNativeInput` | `SetNativeEnemy` then `ValveAimResearchAdapter.TickTarget` | managed call | proven (`FirstBot/LeashingNativeController.NativeAim.cs:58-93, 275`) |
| 17a | `TickTarget` | `CAI_BaseNPC.SetEnemy` then `NpcSetEnemy` | wrapper and function pointer, issued only when Valve's enemy differs from ours | proven (`FirstBot/ValveAimResearchAdapter.cs:38-43`, IL scan); immediate readback **DEMONSTRATED** (diagnostics line 18708: `"EnemyBefore":1351847001,"EnemyAfter":461015781,"SetEnemyIssued":true`) |
| 17b | `ApplyNativeInput` | `ObserveCommand` | read only; the command goes back unchanged | proven (`FirstBot/ValveAimResearchAdapter.cs:114-121`) |

How often the brain, while on, overrides these requests is a measured quantity, not a property of the interface. In run 183 the brain was in `SCHED_FORCED_GO` at 5,569 of 9,167 delegation receipts and in one of its own schedules at most of the rest; 626 move orders were re-issued after the brain had re-selected on its own and 108 were abandoned as refused (**DEMONSTRATED**, tallies of `N5_DELEGATION_RECEIPT`). Whether a pushed enemy survives Valve's next re-pick is only partly measured: the receipt sampler records disagreements before and after each push but not across Valve's think (**SUPPORTED** `FirstBot/LeashingNativeController.NativeAim.cs:83-91`).

## 3.6 Interfaces our code uses, classified

| Interface | Direction | Class | Status in our use | Layer reached |
|---|---|---|---|---|
| Plugin callbacks listed in 3.3.1 | native to C# | N | **DEMONSTRATED** run 183 | engine and game events into our code |
| `Bots.Add`, `SetBotLane`, `BotBrain`, `BotLane` | C# to native | N | **DEMONSTRATED** (12 bots seated, lanes read back) | bot creation; brain input (lane) |
| `Bots.AiEnabled`, `SetAiEnabled` | C# to native | N | **DEMONSTRATED** (guard receipts) | brain on/off switch (match-wide) |
| `CAI_BaseNPC.MoveTo`, `Stop` | C# to native | N | **DEMONSTRATED** (receipts), adherence partial | execution (navigator) through the brain's schedule machinery |
| `CAI_BaseNPC.SetEnemy`, `Enemy` | C# to native | N, effect U | immediate effect **DEMONSTRATED**; persistence UNKNOWN | brain state (enemy); the brain re-picks while on |
| `CAI_BaseNPC.SetSchedule` | C# to native | N, effect U | only behind default-off flags; not exercised in run 183 (`N5_DELEGATION_HOLD_EXPERIMENT` default off, `FirstBot/LeashingNativeController.Delegation.cs:15`) | brain schedule machinery |
| `CCitadelPlayerBotNPCBrain.ApplyMovement` | C# to native | N | AI-off probe only; not used in run 183 | execution (path following) with AI off |
| `Bots.SetMoveInput` | managed helper | N | AI-off modes only | our own movement executor; no Valve bot layer |
| Usercmd rewrite (`OnProcessUsercmds`) | both | N | **DEMONSTRATED** observation; rewriting not used by Delegation | execution channel (the user command) |
| `OnAbilityAttempt` force/block | both | N | **SUPPORTED**; run 183 disabled our ability and buy ports (`replicaDisable`) | execution channel (ability buttons) |
| Schema views of the brain, pawn, abilities, structures, troopers | native memory to C# | N (fields named by Valve's schema) | **DEMONSTRATED** | brain and game state, read |
| Raw offsets of 3.4.4 and the inventory | native memory to C# | D | **DEMONSTRATED** on 6883, with the pick-range exception | brain state, read |
| `GameRules.Pointer` plus offsets (`+0x32c`, `+0x364`, `+0x15f0`, `+0x15f4`, `+0x134`, home `+0x16b8/+0x16c4`, base handles `+0x100/+0x104`) | native memory to C# | D | **SUPPORTED** (`FirstBot/NativeBrainObserver.cs:345, 577-590, 881`); home and base reads only under `N5_VALVE_REPLICA_EXACT_INPUTS`, which replica control refuses (`FirstBot/ReplicaControl.cs:17-19`) | game state, read |
| `Nav.*`, `Trace.*` | C# to native | N | **DEMONSTRATED** (snap diagnostics `N5_REPLICA_NAV_SNAP`, 1,745 rows) | engine nav mesh and physics, not the bot |
| `ConVar.Find/Get/Set` on seven bot convars and `host_timescale` | C# to native | P | **DEMONSTRATED** | brain-wide switches (convars) and engine |
| `Server.ExecuteCommand("quit")` | C# to engine | P | **DEMONSTRATED** (run end) | engine |
| `Server.ExecuteCommandAsPlayer(slot, "buyitem ...")`, `Server.ClientCommand` | C# to engine | P | default off; not exercised in run 183 | execution (purchase command), not the brain |
| `[GameEventHandler]`, `[EntityOutputHook]` | engine to C# | P | **SUPPORTED** | engine events |
| `OnCheckTransmit` read of per-client visibility | engine to C# | N | **SUPPORTED** | engine networking, read |
| `OnNativePurchase`, `OnNativePurchaseCompleted` | engine to C# | X in the deployed framework | compiled only with `N5_NATIVE_PURCHASE_PATCH`, against a patched Deadworks; absent from the deployed v0.6.5 API (no such member in `DeadworksManaged.Api.xml`) (`FirstBot/PurchasePortIntegration.Patched.cs:1-17`) | engine purchase events |

## 3.7 Not accessible, unused and unverified levers

| Capability | Class | Why it matters | Evidence |
|---|---|---|---|
| Per-bot AI on/off | X | The AI flag is match-wide, so a run cannot mix fully owned brain-off bots and bots decided by Valve's brain. | **SUPPORTED** `Bots.SetAiEnabled` doc and IL (`BotGetMatchFlagOffset`) |
| Calling Valve's choosers (lane goal, safe spot, enemy pick, ability chooser) as functions | X | The choosers are brain decisions. Under the design goal our engine makes these decisions, so they are not needed as callable functions; the replica re-implements them to the 2026.11.28 directive, and its fidelity is a replay question, not an interface one. | **SUPPORTED**: no helper in `NativeCallbacks` targets them; addresses exist only in n8's artifacts |
| Writing brain fields (target slot `+0x1714`, lane fields, retention deadline) | X by policy, technically possible | A raw write could steer Valve's choosers directly but would bypass Valve's invariants. The team rule forbids writes. | **SUPPORTED** `FirstBot/NativeFieldReader.cs:5-6` |
| Global task identity of the running task | X | The schema exposes a schedule-local task index only, so "is the bot following our move" is inferred, not read. | **SUPPORTED** `FirstBot/LeashingNativeController.Delegation.cs:157` |
| Replacing the brain's schedule choice at selection time (`OnNpcSelectSchedule`) | U | The one exposed lever that could make Valve's schedule tasks execute our decisions without `MoveTo`'s enemy-ignoring side effect. It keeps the brain's schedule machinery running, so whether conditions, interrupts and the motor's own decisions stay engaged is **UNKNOWN**. Unused, and its behaviour for hero-bot brains is untested. | **SUPPORTED** API; use **UNKNOWN** |
| `brain.SetSchedule("SCHED_BOT_IDLE")` as a hold | U | Coded as an opt-in experiment only. | **SUPPORTED** `...Delegation.cs:59-60` |
| Native purchase interception | X (stock v0.6.5) | Needs a framework patch that is not deployed. | 3.6 |
| Long-stuck timers and teleport recovery inside the brain | X / UNKNOWN | Receipts state the exposure is not captured. | **SUPPORTED** `...Delegation.cs:92` |

## 3.8 Open gaps

1. The native side of Deadworks (hook targets, signature resolution) is closed here; every "native hook" link is assumed.
2. Offsets were decoded on 6882 and admitted for 6883 on the strength of a function-body comparison, not per-offset re-decoding. The pick-range rejection rate in run 183 shows at least one read is not understood on 6883.
3. `SetEnemy` persistence across Valve's re-pick and `MoveTo` adherence over time are measured only through sampled receipts.
4. `OnNpcSelectSchedule` behaviour for bot brains is untested.

## Questions for the brain-off chapter

1. With native AI off, does `MoveTo` followed by `ApplyMovement` (the documented AI-off route, used only by our `brain` probe mode) give Valve's path following without any brain decision-making, or does `MoveTo` still run the brain's schedule machinery? **UNKNOWN**.
2. Is there any Deadworks helper, other than `NpcMoveTo` and `BotGetMoveInput`, that reaches Valve's execution routines (aim, gun, cast) directly? This chapter lists none; whether the 181-entry helper table holds one is not checked here (**UNKNOWN**; see the [API inventory](../reference/D36_02_api-inventory.md#3-native-helper-table)).
3. What does each of `citadel_bot_brain_disable_movement`, `_disable_attacks` and `_disable_gun_attacks` switch off: the decision, its execution, or both? **UNKNOWN**.
4. Does `OnNpcSelectSchedule` fire for hero-bot brains, and if it does, does overriding every choice leave any brain decision (interrupts, the combat ladder) active? **UNKNOWN**.
5. Can `Server.ExecuteCommandAsPlayer(slot, "buyitem ...")` buy for a bot with native AI off? **UNKNOWN**; it was not exercised in run 183.
