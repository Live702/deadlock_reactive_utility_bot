**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-13.20
**Updated:** 2026.11.30-13.20
**Purpose:** Inventory the Deadworks and Valve interfaces and the observable state available to the bot, what each reports and does not, and every native offset our code reads.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: docs agent A for n1
RM.prov.grounding: metadata, IL and XML-doc dump of the Deadworks v0.6.5 DLLs deployed for build 6883; source snapshot 3f7f431 (ValveNativeFields.cs, NativeFieldReader.cs, NativeBrainObserver.cs and call sites); run 183 diagnostics; n8 artifact bodycmp-6883.txt
```

# API inventory and native offsets

## Evidence legend

| Label | Meaning on this page |
|---|---|
| **DEMONSTRATED** | Seen in run 183 logs (`bot/logs/run183-CONTROL-6v6-3f7f431-6883-1x-*`). |
| **SUPPORTED** | Read in the Deadworks DLL metadata, IL or shipped XML docs, in our source (`path:line` relative to `.super/source-3f7f431`), or in a cited binary-analysis artifact. |
| **ASSUMED** | Asserted by team or third-party docs, not checked first-hand. |
| **UNKNOWN** | Not established. |

Class letters follow [chapter 3, section 3.1](../chapters/D28_03_interfaces-and-interop.md#31-accessibility-classes): **P** public, **N** exposed through existing native integration, **D** internal found by decompilation, **X** not accessible, **U** accessibility unverified. The dump files referenced below are in `/var/tmp/deadlock-scratch/docs-a/` (`mdump/api.txt`, `mdump/api-all.txt`, `mdump/host.txt`, `mdump/game-nonschema.txt`, `mdump/game-schema.txt`, `ilmap/map.txt`); they are scratch outputs and can be regenerated with the two small programs beside them.

## 1. Deadworks assemblies

All values are **SUPPORTED** by the files in `bot-6883/server/game/bin/win64/managed/`. The copies in `bot/server/...` have the same MD5 digests.

| File | Size (bytes) | MD5 | Content |
|---|---|---|---|
| `DeadworksManaged.dll` | 317,440 | `f80c86ac...` | `EntryPoint`: 33 static native-to-managed entry methods plus `Initialize(nint callbacksPtr)`; plugin loader |
| `DeadworksManaged.Api.dll` | 3,685,376 | `dffa100c...` | 375 public types in `DeadworksManaged.Api` and sub-namespaces (UI, Sounds, Utils), including about 170 generated typed game-event classes; internal `NativeCallbacks` (181 function pointers) and `NativeInterop` |
| `DeadworksManaged.Api.xml` | 1,731,490 | n/a | XML docs: 324 types, 2,903 methods, 2,661 properties documented |
| `DeadworksManaged.Game.dll` | 8,512,512 | `310aa142...` | 5,099 schema view types in `DeadworksManaged.Game.Schema`, 430 key, 219 input and 121 output name types, 44 top-level helpers (`GameEntities`, `SchemaObject`, `AbilityProperties`, `HeroNames`, `GameBuild` ...) |
| `Google.Protobuf.dll` | 485,472 | `d758741d...` | protobuf runtime for usercmd and net-message types |
| `DeadworksManaged.runtimeconfig.json` | 377 | n/a | `net10.0`, framework `Microsoft.NETCore.App` 10.0.0, roll-forward LatestMinor |
| `builtin/AdminPlugin.dll` | n/a | n/a | Deadworks' bundled admin plugin, loaded in every run (**DEMONSTRATED** run 183 `server.log`: "Loaded plugin: Admin") |

The framework version is v0.6.5, source commit `d210ecf2f3dc61b163e501f9fccd3b23b89dfd2d` (`dependencies.json`). The team recorded that the generated game layer was produced against game build 6861 (**ASSUMED**: `2026.11.24-20.36_research_deadworks-framework-implementation-reference.md`, "Evidence and version boundary"); schema offsets are resolved at run time, so this does not pin field positions.

## 2. Plugin callback surface

`IDeadworksPlugin` and `DeadworksPluginBase` declare 33 virtual callbacks plus `Name`, `Timer` and `ContentAddons` (**SUPPORTED** metadata). "Used" means at least one of our 19 plugin classes overrides it.

| Callback | Used | Notes |
|---|---|---|
| `OnLoad(bool isReload)`, `OnUnload()` | yes | wrapped and timed in `N5PluginBase` |
| `OnStartupServer()` | yes | state reset |
| `OnGameFrame(bool simulating, bool firstTick, bool lastTick)` | yes | main loop |
| `OnProcessUsercmds(ProcessUsercmdsEvent)` | yes | only `FirstBot` |
| `OnAbilityAttempt(AbilityAttemptEvent)` | yes | only `FirstBot`, overridden directly (not through the timed wrapper) |
| `OnTakeDamage(TakeDamageEvent) : HookResult` | yes | observe only |
| `OnModifierEvent(ModifierEvent)` | yes | damage and ability evidence |
| `OnEntityCreated`, `OnEntityDeleted` | yes | inventories |
| `OnPawnHeroInitialized(CCitadelPlayerPawn)` | yes | readiness |
| `OnCheckTransmit(CheckTransmitEvent)` | yes | read-only visibility record |
| `OnClientConCommand(ClientConCommandEvent) : HookResult` | yes | purchase route observation |
| `OnNpcSelectSchedule(NpcSelectScheduleEvent)` | no | can override any NPC's next schedule (`Npc`, `Schedule`, `Override`); class U for bot brains |
| `OnAddModifier(AddModifierEvent) : HookResult` | no | could veto modifiers |
| `OnModifyCurrency(ModifyCurrencyEvent) : HookResult` | no | could observe or veto soul gains |
| `OnEntitySpawned`, `OnEntityStartTouch`, `OnEntityEndTouch` | no | |
| `OnGameStateChanged(EGameState)`, `OnGameStateChanging(EGameState, EGameState) : bool` | no | we poll `GameRules.GameState` instead |
| `OnPrecacheResources`, `OnConfigReloaded`, `OnChatMessage`, client connect/put-in-server/full-connect/disconnecting/disconnect/authorized, permission, penalty and admin callbacks | no | server administration |

Attribute-registered handlers in use: `[GameEventHandler("entity_killed" | "item_pickup" | "currency_missed" | "currency_claimed_display" | "currency_denied")]`, `[EntityOutputHook("*" or "info_neutral_trooper_camp", "OnCampCleared" | "OnBreak", HookMode.Post)]`, and `[Command(...)]` console commands registered by our plugins: `probe_bots`, `probe_clear`, `meta_combat`, `meta_lane`, `meta_shop_commands`, `meta_build_load`, `meta_buy_probe`, `meta_visibility` (**SUPPORTED** search of `FirstBot` for these attributes).

## 3. Native helper table

`NativeCallbacks` holds 181 function pointers supplied by Deadworks' native host (**SUPPORTED** field list of `DeadworksManaged.Api.NativeCallbacks`). Helpers reached by our code through a wrapper are in bold.

| Family | Helpers |
|---|---|
| Bots | **BotCreate**, **BotGetBrain**, **BotGetPawn**, **BotGetMoveInput**, **BotGetMatchFlagOffset**, **BotSetLane**, **BotGetLane**, **BotGetDifficulty** |
| NPC orders | **NpcMoveTo**, **NpcStopMoving**, **NpcSetEnemy**, NpcSetState, **NpcSetSchedule**, NpcSetMinion, NpcGetSummoner, NpcSetSummoner, NpcCreateTrooper |
| Navigation | **NavGetNearestPoint**, **NavFindPath**, **NavGetArea**, NavGetGroundHeight, NavRaycast, **NavGetRandomPoint** |
| Physics | **TraceShapeFn**, **PhysicsQueryPtr** |
| Schema and memory | **GetSchemaField**, NotifyStateChanged, SetSchemaString, GetSchemaClassSize, GetSchemaClassAlignment, GetUtlVectorSize, GetUtlVectorData, GrowUtlVector |
| Entities | **GetEntityFromHandle**, **GetEntityByIndex**, **GetEntityHandle**, **GetEntityDesignerName**, **GetEntityClassname**, FindEntityByName, CreateEntityByName, QueueSpawnEntity, ExecuteQueuedCreation, RemoveEntity, Teleport, AcceptInput, EntityDerivesFrom, ResolveDesignerName, LookupVDataByHash, SetModel, GetModelName, SetScale, SetMoveType, SetGravityScale, collision setters (7) |
| Players and heroes | **GetPlayerController**, GetHeroPawn, SetPawn, ResetHero, GetHeroData, ChangeTeam, SelectHero, PrecacheHero, ForceRespawn, CreateFakeClient, **KickClient**, **DisconnectClient**, IsClientAuthenticated, SpawnObserverPawn, observer setters |
| Abilities and items | **GetAbilityBySlot**, FindAbilityByName, AddAbility, RemoveAbility, RemoveAbilityByEntity, AddItem, SellItem, ExecuteAbilityBySlot, ExecuteAbilityByID, ExecuteAbility, ToggleActivate, ResetAbilityCooldown, GetAbilityMaxCharges, SetUpgradeBits, imbue helpers (3) |
| Damage, health, modifiers, currency | CreateDamageInfo, DestroyDamageInfo, TakeDamage, ApplyDamage, **GetMaxHealth**, Heal, AddModifier, RemoveModifier, ModifyCurrency |
| Console and convars | **FindConVar**, **GetConVarInt**, **GetConVarFloat**, **GetConVarBool**, GetConVarString, **SetConVarInt**, **SetConVarFloat**, SetConVarString, CreateConVar, RegisterConCommand, UnregisterConCommand, AddConCommandFlags, GetConVarAt, **GetConCommandAt**, **ExecuteServerCommand**, **ExecuteCommandAsPlayer**, **ClientCommand**, HasCommandLineParm |
| Game events and net messages | RegisterGameEvent, game-event getters and setters (13), CreateGameEvent, FireGameEvent, FreeGameEvent, SendNetMessage, GetNetMessageName |
| Entity I/O variants | VariantGetType and 7 `VariantTo*` converters |
| Key-values and spawn keys | KV3 helpers (11), entity-key-value helpers (8) |
| Server and match | **GetGlobalVars**, ChangeGameState, SetWaitingForPlayersRoster, SetMatchStartOnAnyMap, GetMatchStartOnAnyMap, SetServerAddons, AddFileSystemSearchPath, IsMapValid, SetConnectRejectReason, server key-value setters, SetEngineLogCallback, Log, PrecacheResource, EmitSound, TakeSoundEventGuid |

No helper reaches Valve's bot choosers, schedule ladder, enemy picker, lane manager or navigator internals. Those are reachable only as data (class D) or not at all (class X).

## 4. Wrapper to helper map for the members we use

From an IL scan of `DeadworksManaged.Api.dll` (**SUPPORTED**). A wrapper with no helper reads native memory directly through schema offsets.

| Wrapper | Helper(s) |
|---|---|
| `Bots.Add` | BotCreate, FindConVar, GetConVarInt, SetConVarInt |
| `Bots.AiEnabled`, `Bots.SetAiEnabled` | BotGetMatchFlagOffset (then a byte read or write on the game rules object) |
| `CCitadelPlayerPawn.BotBrain` / `.BotLane` / `.SetBotLane` | BotGetBrain / BotGetLane / BotSetLane |
| `CCitadelPlayerBotNPCBrain.ApplyMovement` | BotGetMoveInput, BotGetPawn |
| `CAI_BaseNPC.MoveTo` / `.Stop` / `.SetEnemy` / `.SetSchedule` | NpcMoveTo / NpcStopMoving / NpcSetEnemy / NpcSetSchedule |
| `CAI_BaseNPC.Enemy`, `CBaseEntity.FromHandle`, `.IsValid`, `CCitadelPlayerPawn.Controller` | GetEntityFromHandle |
| `CAI_BaseNPC.Schedule`, `CBaseEntity.Position`, `.Health`, `.TeamNum`, `.AbsVelocity`, `CCitadelPlayerPawn.EyePosition`, `.EyeAngles` | none (schema-offset reads) |
| `Nav.GetNearestPoint`, `.FindPath`, `.GetArea`, `.GetRandomPoint` | NavGetNearestPoint, NavFindPath, NavGetArea, NavGetRandomPoint |
| `Trace.TraceShape`, `.SimpleTrace` | PhysicsQueryPtr, TraceShapeFn |
| `Entities.All`, `.ByDesignerName`, `.ByClass` | GetEntityByIndex, GetEntityHandle (+ GetEntityDesignerName) |
| `CCitadelAbilityComponent.GetAbilityBySlot` | GetAbilityBySlot, GetEntityHandle |
| `ConVar.Find`, `.GetBool`, `.GetFloat`, `.GetInt`, `.SetBool`, `.SetFloat` | FindConVar, GetConVarBool/Float/Int, SetConVarInt/Float |
| `Server.ExecuteCommand` / `.ExecuteCommandAsPlayer` / `.ClientCommand` / `.EnumerateConCommands` / `.Kick` | ExecuteServerCommand / ExecuteCommandAsPlayer / ClientCommand / GetConCommandAt / KickClient, DisconnectClient |
| `GlobalVars.CurTime`, `.TickCount` | GetGlobalVars |
| `SchemaAccessor<T>` read / write | GetSchemaField / NotifyStateChanged |

## 5. Public API types: used and unused

A type counts as used if our source names it or calls its members (a name search of `FirstBot`, corrected by hand for types reached only through properties or attributes). Class N unless marked P.

| Family | Used by our code | Present but unused |
|---|---|---|
| Plugin model | `DeadworksPluginBase`, `HookResult`, `HookMode`, `Caller`, `CommandException`, `[Command]`, `[GameEventHandler]`, `[EntityOutputHook]` | `IDeadworksPlugin` (directly), `ConCommandAttribute`, `ConVarAttribute`, `ChatCommandAttribute`, `[EntityInputHook]`, `[NetMessageHandler]`, `PluginConfigAttribute`, `IConfig`, `ITimer`/`Pace`/`Duration` timers, `PluginRegistry` |
| Bots and NPCs | `Bots`, `BotDifficulty`, `CCitadelPlayerBotNPCBrain`, `CAI_BaseNPC`, `CAI_CitadelNPC`, `CNPC_Trooper`, `Heroes`, `LaneColor` | `NpcState` (not read), `TrooperType`, `NpcSelectScheduleEvent` |
| Entities | `CBaseEntity`, `CCitadelPlayerPawn`, `CCitadelPlayerController`, `CBasePlayerController`, `CBasePlayerPawn`, `CCitadelAbilityComponent` (via `AbilityComponent`), `CCitadelBaseAbility`, `CModifierProperty` (via `ModifierProp`), `CCollisionProperty`, `PlayerDataGlobal`, `Entities`, `Players`, `SchemaAccessor<T>`, `Utils.Zone` | `CBaseModifier`, `CBeam`, `CParticleSystem`, `CPointWorldText`, `CCitadelZiplinePath`, `CCitadel_Ability_Dash`/`_Jump` wrappers, `CCitadelHeroComponent`, `CGameSceneNode` (only via `BodyComponent?.SceneNode` null check), `EntityData<T>`, `KeyValues3`, `CEntityKeyValues` |
| Events | `AbilityAttemptEvent`, `CheckTransmitEvent`, `ClientConCommandEvent`, `EntityCreatedEvent`, `EntityDeletedEvent`, `EntityOutputEvent`, `GameEvent`, `ModifierEvent`, `ModifierDamageEventData`, `ProcessUsercmdsEvent`, `TakeDamageEvent` | about 170 typed game-event classes (`PlayerDeathEvent`, `ZiplinePlayerAttachedEvent`, `BotTakeoverEvent`, `HeroAssignedLaneChangedEvent`, `WeaponReloadStartedEvent` ...), `AddModifierEvent`, `ModifyCurrencyEvent`, `EntityInputEvent`, `EntityTouchEvent`, `GameEvents`, `GameEventWriter` |
| Enums | `EAbilitySlot`, `ECitadelDamageType`, `ECurrencyType`, `EModifierEvent`, `EModifierState`, `InputButton`, `LifeState`, `SolidFlags`, `SolidType`, `FieldType` | `EGameState` (compared as string), `ECitadelGameMode`, `ECitadelMatchMode`, `MoveType`, `EntityFlags`, `TakeDamageFlags`, `ObserverMode_t` |
| World queries | `Nav`, `NavPath`, `NavPathFollower`, `NavWaypoint`, `NavTraverse`, `NavArea`, `Trace`, `CGameTrace`, `CTraceFilter`, `Ray_t`, `RayType_t`, `RnQueryObjectSet`, `RnQueryShapeAttr_t`, `InteractionLayer`, `CollisionGroup` | `TraceResult`/`Trace.Ray`, `LineTrace`, `SphereTrace`, `HullTrace`, `CapsuleTrace`, `MeshTrace`, `NavAreaFlags`, `NavAreaAttributes`, `Nav.GetGroundHeight`, `Nav.Raycast`, `Nav.CreateBlocker` |
| Server and match | `Server`, `GameRules`, `GlobalVars`, `ConVar`, `ConVarEntry`, `ItemInfo` | `Precache`, `NetMessages`, `RecipientFilter`, `Sounds`, UI types, permissions, penalties, admin log, chat |
| Generated game layer (`DeadworksManaged.Game`) | about 40 schema view types (for example `Schema.CAI_BaseNPC`, `CCitadelPlayerPawn`, `CNPC_TrooperBoss`, `CNPC_Boss_Tier2/3`, `CCitadel_Ability_PrimaryWeapon`, `CCitadel_Ability_ZipLine`, `CCitadel_Destroyable_Building`, `CCitadelZipLineNode`), `GameEntities.FromHandle/OfType`, `SchemaObject.At`, `AbilityProperties.AbilityCastRange` | the remaining ~5,050 schema types, typed inputs/outputs/keys, `Spawner`, `SchemaVerifier` |

## 6. Observable state: what each source reports and what it does not

| State | Source used | Reports | Does not report | Class | Evidence |
|---|---|---|---|---|---|
| Own pose and motion | `CBaseEntity.Position`, `AbsVelocity`, `IsOnGround`; `CCitadelPlayerPawn.EyePosition`, `EyeAngles` | world position, velocity, eye point and angles | `Position` returns zero when the scene node is absent; our code checks `BodyComponent?.SceneNode` first (`FirstBot/LeashingNativeController.Delegation.cs:23-26`) | N | **SUPPORTED** |
| Health, team, alive | `Health`, `GetMaxHealth()`, `TeamNum`, `IsAlive`, `LifeState` | current values | any team-knowledge filter: all values are server truth for every entity | N | **SUPPORTED** |
| What a team's client could see | `OnCheckTransmit` (`IsTransmitting`) recorded by `TeamKnowledge` | which entities the engine networks to each player | line of sight or Valve's bot senses; transmit is a network rule | N | **SUPPORTED** `FirstBot/PolicyPerception.cs:228` |
| Line of sight | `Trace.TraceShape` / `SimpleTrace` | physics hit, fraction, start-in-solid | Valve's own visibility rules; a no-hit before the physics system is ready is not proof of clear sight (Deadworks doc: `Trace.Ray` returns default when not ready) | N | **SUPPORTED** |
| Navigation | `Nav.GetNearestPoint`, `FindPath`, `GetArea` | snapped points, waypoint lists with traversal kind (Ground, Jump, Climb, Ladder, Link), area attributes | Valve's bot path, costs, dynamic blockers' effect on its navigator, hero-specific traversal | N | **SUPPORTED** |
| Abilities, weapon | `AbilityComponent.Abilities`, `GetAbilityBySlot`, `CCitadelBaseAbility` cooldowns and charges, weapon VData via schema | names, slots, upgrade bits, cooldown times, charges, weapon range, bullet damage, cycle time | live clip state except through schema fields `m_iClip`, `m_bInReload` | N | **SUPPORTED** |
| Currency | `GetCurrency(ECurrencyType)` | souls | causality of a purchase | N | **SUPPORTED** |
| Match | `GameRules.IsValid`, `GameState`, `GameClock`, `WinningTeam`; `GlobalVars.CurTime`, `TickCount` | state, clocks | defaults when rules are not yet valid | N | **SUPPORTED** |
| Lane of a bot | `pawn.BotLane`, `controller.AssignedLane` | assigned lane | the brain's working lane (raw read, section 7) | N | **SUPPORTED** |
| Valve brain schedule | `CAI_BaseNPC.Schedule` | schedule name, null between schedules | which task is running as a global identity; why it was chosen | N | **SUPPORTED** |
| Valve brain task | schema `m_Scheduler.m_ScheduleState.m_nCurTask`, `m_nTaskStatus` | schedule-local task index and status | task name (our code maps index to name from decompiled tables) | N, D for meaning | **DEMONSTRATED** run 183 receipts |
| Valve brain navigation goal | schema `m_pNavigator.m_pPath.m_goal.m_goalLocation` | cached goal vector and goal type | whether it is fresh or world-space for every goal type; our code labels it "cached/relative-type dependent" | N | **SUPPORTED** `...Delegation.cs:145-152` |
| Valve brain enemy | `CAI_BaseNPC.Enemy`; schema `m_pEnemyServices.m_flTimeEnemyChanged` | current enemy, time of last change | the candidate ranking that produced it | N | **DEMONSTRATED** |
| Valve brain internals | raw reads, section 7 | target slot, ability timers, button masks, conditions, enemy memory, seen list, lane fields, takeover state | anything not decoded; values on builds other than 6882/6883 (guard refuses) | D | **DEMONSTRATED** on 6883 with exceptions |
| Valve's decision cause | none | n/a | why a schedule was selected | X | n/a |

## 7. Native offsets read by our code

All reads are `Marshal.Read*`, read-only, inside try/catch. Base objects: **B** = the brain entity pointer (`pawn.BotBrain.Handle`); **C** = Valve's `CCitadelPlayerBot` object, reached through the schema pointer `CCitadelPlayerPawn.m_pBot`; **E** = `CAI_BaseNPC.m_pEnemyServices` (an enemy-services object); **S** = `CAI_BaseNPC.m_pSenses`; **G** = `GameRules.Pointer` (`CCitadelGameRules`); **X** = any entity's `Handle`.

Decoded build: every offset below was decoded statically from `server.dll` build 6882 by team member n8 (mail `command/mailbox/archive/2026.11.28-13.13.56_claude-servitor-8_4062919.md` and following; the comments in `src/Utility/ValveReplica/ValveNativeFields.cs` cite each mail time). For build 6883, n8 compared the replica-relevant functions by address and body and reported them unchanged (`2026.11.25-23.37_effort_native-bot-reuse/binary/bot-targeting-6882-n8/bodycmp-6883.txt`, every listed function `SAME`; mail `2026.11.28-16.38.02_claude-servitor-8_382364.md`). Offsets were not re-decoded individually on 6883. The guard admits exactly 6882 and 6883 (`ValveNativeFields.cs:16`). The "Run 183" column reports what was seen on 6883.

| Offset | Base | Type | Meaning (as decoded) | Consumer | Run 183 on 6883 |
|---|---|---|---|---|---|
| `+0x1714` | B | 3 x float | Valve's stand or defend goal ("target slot"), written by each chooser before the path task | `NativeFieldReader.cs:40`; replica `CAPTURED_STAND` input (default off; refused by replica control) | read; `[0,0,0]` in early rows (**DEMONSTRATED**) |
| `+0x1890` | B | uint16 | pending ability, `0xffff` = none | `NativeFieldReader.cs:41, 156` | `65535` seen (**DEMONSTRATED**) |
| `+0x1898` | B | byte | re-evaluate flag | `NativeFieldReader.cs:42, 138` | read |
| `+0x1880` | B | float game time | last ability-chooser time | `NativeFieldReader.cs:43` | read |
| `+0x1730` | B | uint64 | held buttons (scratch, may be cleared before the read) | `NativeFieldReader.cs:44` | read; meaning partly UNKNOWN by its own comment |
| `+0x1738` | B | uint64 | pressed buttons | `NativeFieldReader.cs:45` | read |
| `+0x1710` | B | float | line-of-sight range of the final enemy pick | `NativeFieldReader.cs:92`; replica LOS probe | rejected as implausible (`PickRange(-1)`) in 1,965 of 7,030 full reads (**DEMONSTRATED**) |
| `+0x1564` | B | float game time | enemy re-pick deadline (now + 0.2 s) | `NativeFieldReader.cs:93-94` | read with plausibility bound |
| schema `m_Conditions`, 4 x uint32 | B | bitset | condition bits; `COND_SEE_ENEMY` bit 5, `COND_HAVE_ENEMY_LOS` bit 9, `COND_ENEMY_OCCLUDED` bit 10 (bit numbers from registration order, marked "EXACT only after confirmation") | `NativeFieldReader.cs:72-73`; `ValveNativeFields.cs:21-25` | `[0,0,0,0]` in sampled rows |
| `+0x50` | E | int32 | enemy-memory count | `NativeFieldReader.cs:82` | read, plausibility-checked |
| `+0x58` | E | pointer | enemy-memory entries; stride `0x18`, handle at `+0x8`, last-seen time at `+0x10`, sorted by handle | `NativeFieldReader.cs:86-88` | read |
| `+0x60` | E | int32 | enemy-memory capacity | `NativeFieldReader.cs:82` | read |
| `+0x7c` | E | float | seen grace period (1.75 s decoded) | `NativeFieldReader.cs:82` | read |
| `+0x78` | E | byte | "choice dirty" flag (interpreted) | `NativeFieldReader.cs:95` | read |
| `+0x100` | S | int32 | seen-units count | `NativeFieldReader.cs:106` | read |
| `+0x108` | S | pointer | seen-units handle array (uint32) | `NativeFieldReader.cs:109-111` | read |
| `+0x118` | S | float | time of last look | `NativeFieldReader.cs:106` | read |
| `+0x4990` | C | int32 | working lane (the lane the bot is actually using) | `NativeFieldReader.cs:58`; replica `N5_REPLICA_WORKING_LANE` | plausible: equal to assigned lane in most rows, different in some (for example working 0 with assigned 4 in 562 rows) (**DEMONSTRATED**) |
| `+0x4994` | C | int32 | assigned lane | `NativeFieldReader.cs:58` | 1, 4, 6 (**DEMONSTRATED**) |
| `+0x4998` | C | int32 | lane objective mode; 2 = defend objective | `NativeFieldReader.cs:57` | 0 in sampled rows |
| `+0x4988` | C | float game time | last lane change | `NativeFieldReader.cs:57` | `1.21875` at start |
| `+0x4a98` | C | float | recent damage | `NativeFieldReader.cs:59` | read |
| `+0x4a9c` | C | float game time | next random roll | `NativeFieldReader.cs:59` | read |
| `+0x4aa0`, `+0x4aa1` | C | byte | two "unseen" flags | `NativeFieldReader.cs:60` | read |
| `+0x4af8` | C | uint32 handle | orb target | `NativeFieldReader.cs:61` | read |
| `+0x4ba0`, `+0x4ba4` | C | byte, float | takeover flag and time | `NativeFieldReader.cs:62` | read |
| `+0x4ac0`, `+0x4aa8`, `+0x4be0`, `+0x4940`, `+0x4948` | C | int32, int32, int64, uint32 handle, int32 | fields read by the brain-disabled gate at `0x841270` (meanings not decoded) | `NativeFieldReader.cs:63-64`; `NativeBrainObserver.cs:350-351` | read |
| `+0x2f1` | X | byte | lane-structure type (1 or 2 = lane structure) | `NativeBrainObserver.cs:55, 71, 115` | read |
| `+0xc40` | X | int32 | structure state, read only when `+0x2f1` is 1 or 2 | `NativeBrainObserver.cs:56, 72` | read |
| `+0x32c` | G | float | `m_timeLastSpawnCrates` | `NativeBrainObserver.cs:582` | read-order probe |
| `+0x364` | G | byte | `m_bNotifiedClientsOfNextCrateSpawn` | `NativeBrainObserver.cs:583` | read-order probe |
| `+0x15f0`, `+0x15f4` | G | float | `m_CheckIdleTimer` duration and timestamp | `NativeBrainObserver.cs:584-585` | read |
| `+0x134` | G | int32 | game mode; 5 enables the brain-disabled gate | `NativeBrainObserver.cs:345` | read |
| `+0x16b8`, `+0x16c4` | G | 3 x float | team 2 and team 3 home point | `NativeFieldReader.cs:172-181`; `src/Utility/ValveReplica/ValveInputMode.cs:10` | not read (only under `N5_VALVE_REPLICA_EXACT_INPUTS`) |
| `+0x100`, `+0x104` | G | uint32 handle | team 2 and team 3 base entity | `NativeFieldReader.cs:182-193` | not read (same gate) |
| `0x946` | zipline node entity | byte | "disabled for players" lane gate | defined at `ValveNativeFields.cs:39`; `NativeFieldReader.EntityByte` exists but is never called | not read |
| `0x1f00` | pawn | schema offset | `m_pBot` pointer; the constant is informational, the code reaches `m_pBot` by schema name | `ValveNativeFields.cs:18` | n/a |

Constants that are not memory offsets but are decoded from the binary and used as input masks: `ZiplineButton = 0x100000000000000`, `MantleButton = 0x1000000000000` (`ValveNativeFields.cs:15`). Addresses quoted in comments (`0x841270`, `0xd488d0`, `0xc65da0`, `0x853a40`) are function addresses in the 6882 `server.dll` used to locate the fields; our code never calls them.

Runtime health of these reads in run 183: 7,030 rows with a full read (`ServerVersion 6883`, `Skipped: null`); errors named in those rows were `PickRange` (1,965) and `NoZiplineAbility` (31). The reads ran only at Valve's re-selection instants; other observer rows carry `nativeFields: null` (12,658 rows) (**DEMONSTRATED**, tallies of `N5_NATIVE_BRAIN_OBSERVE` in the run 183 diagnostics log).

## 8. Convars and console commands

| Name | Kind | Read / written | Where | Value in run 183 |
|---|---|---|---|---|
| `citadel_solo_bot_match` | convar | read; set false in native-aim mode; restored at end | `FirstBot/LeashAiGuard.cs:23, 31, 54-55` | false (**DEMONSTRATED** guard receipt) |
| `citadel_bot_brain_stop_shooting_los_time` | convar | read; set 0 in native-aim mode; restored | `LeashAiGuard.cs:24, 31` | 0 |
| `citadel_bot_brain_disable_movement` | convar | read; must be false | `LeashAiGuard.cs:25-26, 37` | false |
| `citadel_bot_brain_disable_attacks`, `citadel_bot_brain_disable_gun_attacks`, `citadel_bot_brain_force_schedule`, `bot_puppet` | convar | read; guard requires false, 0, -1, 0 | `LeashAiGuard.cs:38-42` | as required |
| `host_timescale` | convar | read | `FirstBot/WorldSnapshot.cs:5` | 1 (`N5_CLOCK_READBACK`) |
| `citadel_default_bot_difficulty` | convar | set and restored inside `Bots.Add` | Deadworks | n/a |
| native AI match flag | game-rules byte | read and written through `Bots.AiEnabled` / `SetAiEnabled` | `LeashAiGuard.cs:27, 32` | true |
| `quit` | server command | issued at run end or guard failure | `FirstBot/FirstBot.cs:398`; `LeashAiGuard.cs:46`; `StructureIdentityInventory.cs:49` | issued |
| `buyitem <item>` | player or client command | issued only with `N5_BUY=1` | `LeashingNativeController.Purchases.cs:124, 130`; `NativeShopProbe.cs:80` | not issued (`replicaDisable.buy`) |

## 9. Open gaps

1. The native host's hook targets and signature list are not inventoried here; they are inside `deadworks.exe`.
2. Offsets marked "read" in section 7 have plausibility checks, not semantic confirmation, on 6883. Only the lane and pending-ability values were checked against expected values in this review.
3. The meanings of the five brain-disabled-gate fields and of the held/pressed masks are not decoded.
