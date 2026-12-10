from pathlib import Path
import subprocess,json,re,hashlib
out=Path('2026.11.25-23.40_effort_native-bot-study/tier1-api-research');r=out/'evidence'
stamp=subprocess.check_output(['date','+%Y.%m.%d-%H.%M'],text=True).strip()
d='https://github.com/Deadworks-net/deadworks/blob/d210ecf2f3dc61b163e501f9fccd3b23b89dfd2d/'
l='https://github.com/paralin/modlock/blob/4d1c31e031447a70b7cdd0708d22de6532b14d99/'
t='https://github.com/SteamTracking/GameTracking-Deadlock/blob/e835dad025d2d4ec7ef126aa13863d1df25d726d/'
def header(purpose,kind='research',pii=1,machine=1):return f'''**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{{username}}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** {stamp}
**Updated:** {stamp}
**Purpose:** {purpose}
**Audience:** n1, n2, n5, n8 and implementers assessing native bot reuse.
**PII Exposure:** {pii} (requested public upstream source attribution: paralin)
**Machine Exposure:** {machine} (scrubbed author root required by header)

```tags
RM.doc.kind: {kind}
RM.lifecycle.stage: research
RM.prov.author: from 2026.11.25-23.39_deadlock-bot-mod-v1_7_codex_servitor_native-api-researcher|
RM.prov.grounding: first-party source inspection; CRC-verified isolated 6868 VPK extraction; static binary name checks; historical raw runtime logs explicitly identified; no n7 runtime invocation
RM.prov.effort: 2026.11.25-23.40_effort_native-bot-study
RM.prov.supersedes: 2026.11.25-23.51_research_native-bot-controls.md (source snapshot retained)
```

'''
body='''# Native Deadlock bot controls: source inventory and build 6868 evidence

Valve's existing brain has usable integration candidates: per-brain enemy and schedule calls, a native schedule-selection hook, lane assignment, global combat/movement controls, and shared difficulty/brain data. **A separately callable native primary-weapon aim/fire controller has not been established.** `ApplyMovement(lookAt)` computes facing in managed code and calls the native movement routine; it does not recover native combat. The most direct next evidence is n5's separately labelled native baseline and A2 cells, using the already wrapped calls.

This study serves USER's CI: a bot that convincingly and appropriately emulates average humanlike behaviour while playing Deadlock, following the meta design document. Native skill parameters are candidates for SME tuning, rather than proof of believable play. Native resource bonuses and perception also need to be accounted for when attributing results.

## Evidence contract and versions

**E — established:** the symbol, type or call chain exists in the named source. **B — static build evidence:** the exact name or signature appears in the isolated build 6868 binary, or installed managed metadata confirms a member, or the local resource was decoded and compared. **R — observed runtime:** the cited raw log records that specific observation. **U — unverified:** binding, effect, persistence, timing or policy suitability has not been observed. **A — absent in the inspected interface:** a bounded negative, not proof that the engine lacks the behavior. An E/B item can still have U behavior. Every row in the inventories has E status; the B column concerns only string presence. None of the cvar/command rows below acquires R merely because its name was found in a DLL.

| Input | Pin or identity | Check performed by n7 |
| --- | --- | --- |
| Deadworks | v0.6.5, `d210ecf2f3dc61b163e501f9fccd3b23b89dfd2d`, matching `bot/dependencies.json` | Managed wrappers, native bridges, hook, schema and declarations read; four critical framework files remotely byte-matched at their pins across both frameworks |
| Modlock | `4d1c31e031447a70b7cdd0708d22de6532b14d99` | Protobuf, parsed-definition resolver/writer and Drive implementation read; not installed or run by this study |
| Tracking dump | `e835dad025d2d4ec7ef126aa13863d1df25d726d` | Pinned convars, commands, brain schema, client difficulty schema and resources retrieved; its steam.inf says 6868 |
| Isolated server | `bot/server/game/citadel/steam.inf`: ClientVersion/ServerVersion 6868, SourceRevision 11273873 | Read only; server.dll, 64,583,832 bytes, SHA256 `d45cffb92be550e2e11f75de93dc033df2c723c6870e911e076adec20b483940` |
| Local bot difficulty | `scripts/bots/bot_difficulty.vdata_c` from `pak01_292.vpk` | CRC verified, decoded with already present Source2Viewer-CLI; output byte-equal to tracking text, SHA256 `a473a5d3ef81b25e44b3a1eeef630db83efc9fdddc0f603f3b512902a19e8998` |

Historical observations are retained with exact raw lines in [runtime excerpts](evidence/historical-runtime-excerpts.json). Source bytes and hashes are retained in [tracking manifest](evidence/source-manifest.json), [framework manifest](evidence/framework-source-manifest.json), [VPK proof](evidence/local-vpk-proof.json) and [binary name proof](evidence/local-binary-name-proof.json). The initial server/CBotDifficultyDefinition.h request returned 404; the successful tracking schema is **client/CBotDifficultyDefinition.h**. The Deadworks generated class is available independently. This path distinction does not prove that its parser runs only on the client.

## Installed managed interface verification

A read-only ECMA335 metadata reader inspected the actual isolated installed DLLs using PEReader; it did not load the assemblies, native dependencies or engine, or invoke any method. [Metadata output](evidence/installed-api-metadata.json) and [reproducible reader](evidence/metadata-reader/Program.cs) retain public method signatures, inheritance, assembly identities and MVIDs.

| Installed assembly | SHA256 | Observed surface |
| --- | --- | --- |
| DeadworksManaged.Api.dll | `36b2187f1018c2e06699593ff2b2421b078c7943a20928a7e15a369618e473ca` | Public SetEnemy/SetSchedule/SetState/MoveTo on CAI_BaseNPC; ApplyMovement on the derived brain; BotBrain/SetBotLane/BotDifficulty on pawn; AI byte getter/setter; OnNpcSelectSchedule plugin hook |
| DeadworksManaged.Game.dll | `54348977003fad4436d905277114c69d320b4209b3153a06e17826279fbbd294` | Generated brain/difficulty schema types and typed field accessors |

Both assemblies advertise version 1.0.0.0; that version alone does not identify Deadworks release 0.6.5. The hash, dependency pin and exact installed methods are recorded separately. All curated methods enumerated in the next table have B managed-metadata availability as well as E source evidence. This still leaves native binding and behavior U unless a specific R receipt is cited.

## Object and ownership model

A bot has a hero pawn, its `CCitadelPlayerBot` object (`m_pBot`), and a hidden `npc_player_bot_brain` entity of class `CCitadelPlayerBotNPCBrain : CAI_CitadelNPC : CAI_BaseNPC`. The brain owns NPC navigation/scheduling; the pawn is the player-like body. Calling an NPC API on the hero pawn is not equivalent to calling it on `pawn.BotBrain`.

The tracking brain schema is three lines with no newly reflected members. The generated brain schema likewise adds no own runtime fields. This establishes an empty **derived reflected field list**, not an empty class, no private state, or no methods. Deadworks' native bridge uses private offsets for pawn, movement, held/pressed buttons, view angles, assigned lane and difficulty pointer; those are version-sensitive implementation details, not new schema members.

## Public Deadworks control and observation surfaces

| Surface and type | Actual path / scope | Established limitation and build status |
| --- | --- | --- |
| `Bots.Add(Heroes?, int, Vector3, BotDifficulty?=null, bool assignLane=true) -> CCitadelPlayerPawn?` | CreateBotByHeroName, optionally AssignBotLane; null signals failure. A requested difficulty temporarily changes `citadel_default_bot_difficulty`, then restores it. | E; prior 6868 logs show owned hero creation. Hero initialization is asynchronous. Selecting a difficulty is not a per-frame tactical order. |
| `pawn.BotBrain -> CCitadelPlayerBotNPCBrain?`; `brain.Pawn -> CCitadelPlayerPawn?`; `Bots.Brains` | Native pawn/bot/brain pointer traversal; typed entity enumeration. | E; existing brain movement logs provide limited R for the relationship, not combat. Resolve again after deletion/respawn. |
| `pawn.SetBotLane(LaneColor) -> bool`; `BotLane` | Calls `CCitadelPlayerBot::SetLane`, reads assigned lane. | E; raw 6868 fixture log records matching assignment reads. `Controller.AssignedLane` can differ. Does not pin native positioning or target selection. |
| `pawn.BotDifficulty -> BotDifficulty?` | Reads the attached `CBotDifficultyDefinition.difficulty`. | E; curated getter only, no public record setter/resolver found. Enum names Easy 1/Medium 2/Hard 3; VData also has Guided 5. |
| `Bots.SetAiEnabled(bool) -> bool`; `Bots.AiEnabled -> bool` | Writes/reads a bot-match byte on game rules. False return means no resolved flag/map. Global across bots. | E/R for previous false-write/readback only. **Does not set/read the cvar itself.** See enable conditions below. |
| `brain.SetEnemy(CBaseEntity?) -> void` | CAI_BaseNPC wrapper -> NativeNpcSetEnemy -> resolved CAI_BaseNPC::SetEnemy. Null clears. | E/B signature lead; U hero combat effect. Native thinking can reselect; same-team target is documented as dropped. Void return supplies no acknowledgement. |
| `brain.SetSchedule(string) -> bool` | Intern symbol -> class VetoSchedule -> GetScheduleOfType -> CAI_Scheduler::SetSchedule. | E/B signature lead; U execution. Unknown names can resolve to idle; true is not proof of requested combat. |
| `OnNpcSelectSchedule(NpcSelectScheduleEvent)`; `e.Npc`, `e.Schedule`, `e.Override` | Hook GetNewSchedule after native choice; replacement class-resolved. Last managed plugin to set Override wins. | E/B signature lead; U callback/override behavior on this hero brain. Direct ForceNpcGo/SetSchedule calls bypass the hook. |
| `brain.SetState(NpcState) -> void` | Resolved CAI_BaseNPC::SetState. | E/B signature lead; U isolated effect. Idle clears enemy and may become Alert. A raw state-field write skips this behavior. |
| `brain.MoveTo(Vector3, bool run=true, float tolerance=0) -> void` | ForceNpcGo native NPC order. | E; prior R for native path driving only. Documented forced order ignores enemies/damage until arrival/failure; can suppress combat. Native AI can discard it. |
| `brain.Stop(bool instant=false) -> void` | Navigator StopMoving via movement interface. | E; U bot behavior. Cancelling navigator goal can fail the current schedule and trigger replanning; it is not a permanent locomotion lease. |
| `brain.ApplyMovement(CCitadelUserCmdPB, Vector3? lookAt=null) -> bool` | Managed atan2 aim angles -> BotGetMoveInput -> native UpdateMovement -> ordinary movement/view/buttons. | E; prior R for route execution, U combat reuse. Returns false/no usercmd mutation with no movement output, including first command after goal. Does not call primary-weapon aim/fire. |
| `Bots.SetMoveInput(cmd,pawn,moveTo,lookAt=null,jump=false) -> void` | Managed geometry and WriteMove; no brain target or combat routine. | E; ordinary usercmd actuation. Stationary facing can be authored with moveTo=pawn.Position. No ballistic solver, native mouse behavior or reaction delay established. |
| `brain.Enemy`, `State`, `IdealState`, `Schedule`, `IsDormant` | Enemy services handle, state fields, scheduler translated name. | E; observation only. Selected enemy/schedule does not prove shots or damage. |
| `brain.SetMinion(bool)`, `SetSummoner(CBaseEntity?)`, `IsMinion`, `Summoner`, `OwningAbility`, `AbilityComponent` | Inherited CAI_CitadelNPC summon/ownership/ability surfaces. | E; available by inheritance, U meaning for player-bot brains. These are not demonstrated combat orders; altering allegiance/ownership is outside current probe scope. |
| `ConVar.Find(name)`, GetInt/GetFloat/GetBool/GetString, SetInt/SetFloat/SetBool/SetString/SetValue | Engine cvar handles; generated `GameConVar<T>` declares typed names. | E; Find-null/typed read required on target server. Typed declaration is not successful binding. Native setters can set protected cvars; current research authority still governs use. |
| `Server.ExecuteCommand(string[, Action<string> onOutput])`; `ExecuteCommandAsPlayer(int,string) -> bool` | Server console or player command context. | E; transport for console controls. Context, command registration and flags matter. The bool for player execution is not a combat-effect receipt. |
| `CBaseEntity.AcceptInput(string, CBaseEntity? activator=null, CBaseEntity? caller=null, string? value=null) -> void` | Generic entity-input dispatch inherited by the brain. | E transport; U bot-specific input names and effects. No named native attack/aim input contract found. |
| `Server.EnumerateConVars() -> List<ConVarEntry>`; `EnumerateConCommands() -> List<ConCommandEntry>` | One-time enumeration of registered names, current/default values, types, flags and cvar bounds. | E/B installed methods; provides a read-only availability query for n5 without executing bot commands. No live enumeration ran in n7. |
| `OnProcessUsercmds(ProcessUsercmdsEvent)` | Modify owned player's serialized input before original engine processing. | E; existing project uses this ordinary command path. Can override native output; hybrid experiments must record channel ownership and avoid overwriting native aim/attack while claiming to observe it. |

Pinned source anchors: [Bots.cs]({D}managed/DeadworksManaged.Api/Bots.cs), [pawn wrapper]({D}managed/DeadworksManaged.Api/Entities/CCitadelPlayerPawn.cs), [brain wrapper]({D}managed/DeadworksManaged.Api/Entities/CCitadelPlayerBotNPCBrain.cs), [NPC wrapper]({D}managed/DeadworksManaged.Api/Entities/CAI_BaseNPC.cs), [Citadel NPC wrapper]({D}managed/DeadworksManaged.Api/Entities/CAI_CitadelNPC.cs), [native bot bridge]({D}deadworks/src/Core/NativeBot.cpp), [native NPC bridge]({D}deadworks/src/Core/NativeNpc.cpp), [schedule hook]({D}deadworks/src/Core/Hooks/NpcSchedule.cpp), [event contract]({D}managed/DeadworksManaged.Api/Events/NpcSelectScheduleEvent.cs), [ConVar]({D}managed/DeadworksManaged.Api/ConVar.cs), [Server]({D}managed/DeadworksManaged.Api/Server.cs), [process-usercmd hook]({D}deadworks/src/Core/Hooks/ProcessUsercmds.cpp).

### Enable conditions and hybrid composition

NativeBot.cpp describes full native thinking when **either** `citadel_solo_bot_match` or the game-rules bot-match byte is true. `Bots.AiEnabled` reads only the latter. Thus `SetAiEnabled(false); AiEnabled == false` alone does not establish native AI off when the cvar is true. Prior raw ai-state logs must retain that limited meaning. A future probe records both values, native schedule/input evidence and exact restoration. Other engine-wide AI disable/step controls can also affect whether an enabled brain thinks. A direct check of this build's signature-matched IsBotMatch bytes recovers the game-rules byte displacement 0x460, matching the bridge mechanism; this is [static byte evidence](evidence/ai-enable-static-proof.json), not a live flag observation.

The candidate hybrid is native AI on plus `citadel_bot_brain_disable_movement=true`, custom movement only, native view/attack retained. It remains U: the cvar can also disable the same UpdateMovement routine used by ApplyMovement, and its readback alone does not prove a clean separation. Repeated MoveTo can instead force a noncombat schedule. Native aim writes and custom view/movement projection must be observed in their actual hook order, rather than assuming a native view survives a full usercmd rewrite.

`citadel_bot_brain_stop_shooting_los_time` defaults to 0.5 in the dump. Setting it to 0 is required by n2 for hybrid research cells, but does not prove current-frame policy LOS: brain sensing and LOS refresh intervals, native enemy memory and native own/team perception remain separate. The meta's admitted information model cannot be claimed for native combat without evidence or an independent current-frame fire gate.

## Difficulty, shared brain VData and schema state

The local difficulty resource is proven B. Its **loaded effective values and the consequences of editing it remain U**. Decoded text equality does not prove the loader accepts every key. In particular, `last_hit_threshold` and `last_hit_distance` occur in the profiles but are absent from the 70-field CBotDifficultyDefinition schema. The schema names `engage_last_hit_threshold` and `engage_distance_last_hit_mult` instead. Neither aliases nor ignored-key behavior have been established. Do not silently rename a VData key and call it tested.

Easy/medium/hard/guided have attack inaccuracy 4/3/2.5/2. Priority and engagement multipliers, orb timing/chances, parry/melee and reload values vary. They also give free gold, regeneration and anywhere purchasing. These benefits are part of stock difficulty, not solely combat skill. `free_gold_per_minute` is 20/35/40/20; `bonus_regen` is 1/2/3/0; all four set anywhere purchasing 1. No stock-difficulty-to-human-rank mapping is established.

The attached difficulty pointer can be obtained internally by Deadworks' native bridge, but public BotDifficulty exposes only its enum. The generated `Schema.CBotDifficultyDefinition` has typed setters and `SchemaObject.At<T>(pointer)` can bind a pointer, yet it does **not** find or validate that pointer, its lifetime or per-bot uniqueness. A convenient public difficulty-record resolver was not found at d210ecf. Exposing one would require additional integration work; no pointer writes were made here.

The 28 brain-specific VData members include min ability aim time, reload policy, path/jump/stuck settings, dash response and disengage/base-defense distances. The local npc_units brain entry also sets inherited sight ranges 1600 and turn rate 15. A shared brain entry affects a class resource, not one bot's target. The raw entry and complete declared member list are retained below; field names without metadata are not asserted algorithms.

Inherited reflected state offers further observation/mutation access: `CAI_BaseNPC.m_pEnemyServices -> CAI_EnemyServices.m_hEnemy/m_flTimeEnemyChanged`, `m_Scheduler -> CAI_Scheduler.m_ScheduleState/m_translatedSchedule/m_untranslatedSchedule`, NPC state/conditions, navigator, pathfinder, facing/motor services, and `m_pSenses`. Senses exposes sensitivity, flags, categories/interests and cached/audible events. These are E field surfaces with U safe intervention semantics; directly changing a handle, state or scheduler struct is not equivalent to the wrapped native call. This research made no raw memory or schema writes.

Sources: [difficulty VData]({T}game/citadel/pak01_dir/scripts/bots/bot_difficulty.vdata), [difficulty schema]({T}DumpSource2/schemas/client/CBotDifficultyDefinition.h), [generated difficulty class]({D}managed/DeadworksManaged.Game/Generated/Schema/Classes/CBotDifficultyDefinition.cs), [brain schema]({T}DumpSource2/schemas/server/CCitadelPlayerBotNPCBrain.h), [brain VData class]({D}managed/DeadworksManaged.Game/Generated/Schema/Classes/CCitadelPlayerBotNPCBrainVData.cs), [local decoded brain entry](evidence/local-6868-brain-entry.kv3.txt), [inherited state](evidence/deadworks/managed/DeadworksManaged.Game/Generated/Schema/Classes/CAI_BaseNPC.cs), [enemy services](evidence/deadworks/managed/DeadworksManaged.Game/Generated/Schema/Classes/CAI_EnemyServices.cs), [scheduler](evidence/deadworks/managed/DeadworksManaged.Game/Generated/Schema/Classes/CAI_Scheduler.cs), [senses](evidence/deadworks/managed/DeadworksManaged.Game/Generated/Schema/Classes/CAI_Senses.cs), [raw schema binding]({D}managed/DeadworksManaged.Game/Runtime/SchemaObject.cs#L59).

## Modlock surfaces at its pin

| Surface | What source establishes | Status and limit |
| --- | --- | --- |
| `Definition.FILE_BOT_DIFFICULTY` + enum entry + fields map | Manifest changes parsed difficulty entries; BotDifficultyDefinitions resolves native `bot-difficulty.records`/`.find`; Find uses easy 1 to distinguish unloaded data. | E; U for 6868 runtime. Source says records are shared by every bot with that difficulty, including existing bots. Entry uses enum name, e.g. k_ECitadelBotDifficulty_Hard, rather than assuming the label hard is accepted. |
| `Definition.FILE_NPC_UNITS`, entry `npc_player_bot_brain` | Resolve shared NPC subclass VData, including the bot brain, with schema-qualified paths. | E; U effect. Shared brain tuning rather than per-bot target/motor execution. |
| `Definition.fields: map<string,float>` | ChangeDefinition/FloatCount accepts float32 and supported range/level-float storage, resolves class.field paths, saves undo bytes. | E. Boolean/int fields are not accepted by this numeric setter. Do not encode all 70 fields as floats. copy_fields is a separate same-size copy operation, not a convenient arbitrary typed setter. |
| `Definition.copy_fields`, `text_fields`, undo | Same-size field copying and supported text writes; previous bytes can be restored. | E; U for useful brain changes. Restoring resource bytes does not promise reset of already cached per-bot decisions. |
| `Host.ServerCommand(ServerCommandRequest)` / generated console settings | Server console line can alter allowed native cvars, including protected variables; host filters some operations. | E; runtime availability still U. This transports existing console controls rather than adding bot-specific semantics. |
| `Host.AddBot(BotOptions) -> BotResponse`, RemoveBot | BotOptions has name, team, hero name/id, optional position. | E. No difficulty or native attack-target field in this BotOptions contract. |
| `Host.Drive(DriveRequest)` | Sticky view/axes/buttons user input on bot; press bits consumed once; absent command erases drive, returning control. | E; U for 6868. Manual input replaces brain driving; it does not invoke native target selection or aiming. |
| `Host.Steer(SteerRequest)`, MovePlayer, Teleport | Recording/pose playback and placement mechanisms, distinct from Drive. | E; not native tactical orders and not part of current probe authority. |
| ReadField/WriteField and generic entity I/O | Raw reflected-state/entity-input access. | E framework mechanisms; no documented per-brain primary-weapon attack/aim RPC or validated brain-specific input grammar found. |

Primary paths: [manifest.proto]({L}src/wasm/manifest.proto#L155), [difficulty lookup header]({L}include/modlock/gameinterop/bot_difficulty_definitions.h), [lookup implementation]({L}src/gameinterop/bot_difficulty_definitions.cc), [definition writer]({L}src/wasm/definition_changes.cc#L325), [Host contract]({L}src/wasm/wasm.proto), [BotOptions]({L}src/wasm/players/players.proto#L765), [Drive implementation]({L}src/wasm/hero_movement.cc#L240). The public manifest and lookup header were remotely byte-matched to the local pin. Modlock was not launched for these findings.

## Native implementation leads from Tier2, independently spot-checked

The sibling [Tier2 v2 map](../tier2-decompilation/2026.11.25-23.50_research_native-brain-static-map-v2.md) supplies actual static consumers under the same server.dll hash. These addresses identify implementation leads, **not** new public call signatures, validated external-call preconditions or runtime results.

| Analyst role | RVA | Evidence / interpretation |
| --- | --- | --- |
| Native input orchestration | 0x822580 | Profile strings anchor NPCBrainThink/UpdateInputCommands; one state-dependent branch sequences action, aim and movement helpers, then input serialization. |
| Candidate-priority evaluator | 0x7ff430; wrapper 0x7ffdb0 / brain slot 523 | Reads attached difficulty multipliers and threshold; not a Lua-style policy callback. |
| Native aim update | 0x84c450 | Calls target selection and difficulty perturbation, writes brain view angles. This is distinct from managed ApplyMovement lookAt. |
| Difficulty aim perturbation | 0x8036d0 | Reads accuracy/miss fields; n8 traces deliberate miss attempts in addition to drift. Exact predicates/masks remain partially unresolved. |
| Native gun decision | 0x830af0 | Contains attack gates, reaction/LOS/dot tests and attack-bit emission. |
| Input serialization | 0x7e0080 | Copies movement, view and button scratch state into the command path. External entry-point lifecycle remains U. |

n7 personally inspected [gun disassembly](../tier2-decompilation/disassembly/180830af0-full.asm): at RVA 0x830b21 the gun-disable int is read; the signed-negative jump at 0x830b26 skips the general attack-disable test, and the positive jump at 0x830b3b suppresses guns. Thus **disable_gun_attacks<0 bypasses the general disable_attacks gate for guns; 0 follows the general setting; positive disables guns**. This does not bypass the remaining weapon/target/reaction/LOS checks. At 0x830e86 an OR sets bit 1 in brain+0x1730. The native registration/name mapping is retained in n8's [cvar references](../tier2-decompilation/cvar-xrefs.json). Readback of both attack controls matters; treating the int as only bool would miss this branch.

n7 also checked target-evaluator instructions at 0x7ff578/0x7ff58f reading/comparing record+0x1c and at 0x7ff68a/0x7ff68f/0x7ff6a9 applying record+0x14/+0x18 weights, against n8's recovered difficulty map. The loader's long last-hit field names remain distinct from the short shipped KV keys. These static consumers strengthen the case that difficulty tuning reaches combat, while actual edited values and resulting behavior still require n5's runtime evidence. No raw address was called or patched.

## Console invocation and limits

`bot_command` is a **command**, developmentonly/gamedll/defensive. Dumped outer syntax is `<bot name> <command string...>` with all, east/west or bot-name selection. It does not document the inner bot-command grammar. No `attack <entity>` or `SetEnemy` payload is established here; do not invent one. `bot_command_target` addresses a reticle-selected bot and needs a suitable player context.

`bot_puppet` is a **cvar**, int default 0, replicated/cheat/release. Its help says player input is routed to bots while the player does nothing. `bot_puppet_target` is the separate reticle-selection command. `bot_mimic`, target selection and recording/playback are input reproduction controls, rather than a native combat API. Selector identity, ownership and invocation context remain U.

The `citadel_bot_brain_*` and safety-distance controls are global engine cvars, not per-brain settings. Dump flags distinguish gamedll/clientdll and developmentonly/cheat/release; developmentonly is not evidence the symbol is absent from a retail binary. All 19 brain names and both safety-distance names occur in the isolated server binary. This proves B name presence, not registration or successful mutation. The ally/enemy safety cvar help explicitly uses metres; do not apply their raw 5/10 defaults as Source units. Interaction with difficulty's separate ally-creep-distance field is unresolved.

`citadel_bot_brain_force_schedule` is int default -1. A string schedule name does not establish that integer mapping. n2 explicitly excluded it from probes. `citadel_bot_run_shooting_test` and mantle tests describe teleporting bots and are outside standing no-teleport authority; DPS test side effects remain unverified. They are inventoried as leads, not invoked.

Stock cfg files also contain `citadel_bot_attack_enemies 1`, but that exact cvar is absent from the pinned convar declarations/dump inspected here, despite its exact name occurring in the isolated DLL. A shipped cfg can contain a stale token; its presence does not establish a currently usable control. Spawn-practice cvars, `citadel_create_unit` and local-bot-match commands establish setup surfaces, not native target orders. Engine-wide `ai_disable`, `ai_setenabled`, `ai_step`, `ai_resume` can affect every NPC, and NPC route/debug commands act on selected hidden brain entities; no such command was executed in this study.

## What has actually been checked on 6868

| Requested check | Evidence now | Remaining observation |
| --- | --- | --- |
| Bot creation, assigned lane, global AI byte off/readback | Existing raw `bot/logs/leash-2026.11.25-23.17.44-server.log`: ai-state at line 3915, owned fixture/lane records in same log. Developer historical evidence only. | This does not read solo_bot_match; no native-combat claim. |
| Brain paths/ApplyMovement | Historical `bot/logs/run02-server.log` lines 3736/3774/3824/3891 show brain-mode creation, move request and increasing displacement/applied commands; its paired steam.inf says 6868. This establishes instrumented movement, not a current combat check. | No stationary native aim or autonomous combat result inferred. |
| Bot difficulty shipped data | n7 CRC extraction and byte equality, full local resource retained. | In-memory values, old-key interpretation, modified-resource loading and effects remain U. No edits performed. |
| Brain/safety cvars and bot_command/puppet | E declarations; B exact names; per-item table below. | n5 has a read-only availability-query request for its already authorized research run; live handles/values/flags and effects pending. |
| SetEnemy/SetSchedule | E managed/native chain; prior static-map signature locations under the same binary hash. | Installed public methods confirmed by metadata; no n7 native runtime call; A2 target persistence/aim/fire/damage pending n5. |
| Native-AI-on baseline and movement-disabled hybrid | Announced n5 ownership and n2 A/A2 conditions from mailbox at 23.39.05, 23.40.10 and 23.41.35. | No baseline result is promoted here before raw logs are available. |

Read-only local checking was performed by n7. Source inspection and artifact checking are developer verification, not independent acceptance. No server launch, runtime command, live-install write, firewall change, binary patch or difficulty edit was performed by n7. The assigned runtime portion is **not yet verified**; this report is useful source research and an explicit evidence gap, not completed native-combat validation.

## Runtime matrix already handed to the launch owner

Keep A an unmodified native baseline. A2a tests AI on plus a policy-admitted target via SetEnemy and the observed class attack schedule. A2b repeats with both AI enable inputs off to establish whether any brain execution survives. A2c tests AI on with native movement disabled, custom movement only and native view/attack preserved. n2 requires zero no-LOS persistence in hybrid cells and prohibits the numeric force-schedule and teleporting shooting test. These are existing command rulings, not launch authorization from n7.

Capture both enable inputs, every intervention's previous/requested/readback values, full actor/target handle generation, native Enemy/State/Schedule/task, actual view and attack input channels, own current target visibility, position/velocity and applied pairwise damage. Record plugin channel ownership so custom angles cannot masquerade as native aim. Test alternative visible targets to distinguish actual target steering from coincidental nearest-enemy selection. A successful call/readback without a target change, shot or damage is not an execution result. Restore exact previous global settings; shared data changes, if later authorized, need separate restoration/caching evidence.

## Historical community configuration

The original [community configuration post](https://davoonline.com/phpBB3/viewtopic.php?t=11674), dated 28 November 2024, is a firsthand published tuning recipe rather than a build 6868 contract. Of 19 selected bot-control names, 3 appear in the pinned current cvar dump and 4 occur as exact NUL-bounded names in the isolated DLL. The additional binary-only name is citadel_bot_attack_enemies. Older names for inaccuracy, last-hit thresholds, gold/regen, melee/parry and ability cadence are generally missing from the inspected current dump. Several corresponding concepts are now represented in difficulty schema data; that resemblance does not establish migration history or aliases. [Selected-name comparison](evidence/historical-community-comparison.json). The linked cfg retrieval returned 307; the configuration was not executed.

## Public documentation and bounded negative findings

Fresh searches covered the named Deadworks bot/NPC API pages, GitHub tracking dumps, official forum bot/API and bot_command queries, Valve Developer Community Deadlock entry, and Modlock source. Deadworks pages loaded; the Valve Developer Community entry returned 403 in the text client. Searches did not identify a Valve-authored Deadlock bot-programming SDK, developer contract, original hero bot source, or Dota-style bot Lua interface. This is a search result with access limits, not an assertion that none exists anywhere or a quote attributed to Valve.

The isolated VPK index has 158,599 entries; scripts/bots contains only bot_difficulty.vdata_c, and its single .lua file is scripts/vscripts/weapons/weapons.lua. This supports the bounded statement that this archive contains no Dota-style bot script files; it does not prove no external loader or scripting extension exists. [Index scope](evidence/local-script-scope.json).

Dota's documented GetBot/Action_AttackUnit/mode/ability overrides are an architectural precedent, not Deadlock evidence. The inheritance shown here is the Source NPC hierarchy; no ancestry relationship to Dota's bot Lua framework was established. The local Dota freshness research further warns that its published catalog is historical. Neither that reference nor empty reflected brain fields establish an absent native C++ implementation.

The independently existing earlier 23.37 effort has a [binary map](../../2026.11.25-23.37_effort_native-bot-reuse/2026.11.25-23.41_research_native-bot-binary-map.md) and [raw static map](../../2026.11.25-23.37_effort_native-bot-reuse/binary/static-native-map.json): SetEnemy, schedule methods, UpdateMovement and GetDesiredMoveDir have unique signature matches; SCHED_BOT_ATTACK_ENEMY and TASK_BOT_AIM_ABILITY are strings. Those are static leads, not native runtime traces or a recovered primary-fire routine. n8 owns deeper mapping in this effort. No raw call by RVA is proposed here.

Live documentation sources: [Bots](https://docs.deadworks.net/features/bots/), [brain](https://docs.deadworks.net/api-reference/entities/ccitadelplayerbotnpcbrain/), [NPCs](https://docs.deadworks.net/features/npcs/), [NPC API](https://docs.deadworks.net/api-reference/entities/cai_basenpc/). Their explanatory wording is corroborated or qualified by the pinned implementation above; the AI-enable description in particular must not be read as implementation equivalence.

## Complete bounded inventories

The cvar inventory contains all 104 names containing `bot` in the pinned dump, including unrelated substring matches such as nav bottleneck settings; the latter are explicitly incidental, not bot brain APIs. There are 67 names starting citadel_bot_, of which 19 are citadel_bot_brain_. A narrower count 67+4 bot_mimic/puppet family+default difficulty+solo match gives 73, explaining why a prior approximate 73 should not be treated as an exhaustive inventory. 89 of 104 exact names occur in isolated server.dll. The 46 selected commands comprise every bot-substring command plus explicit setup/NPC/AI controls; 41 names occur in the binary. All effects remain U unless a specific R record above says otherwise.

B below means only ASCII NUL-terminated symbol presence in that file. Source lines link to the immutable tracking pin. Types are taken from d210ecf GameConVar<T> declarations when present; unknown is an honest missing type, not an inferred numeric API. Defaults and help are source text, not live effective values.

'''.replace('{D}',d).replace('{L}',l).replace('{T}',t)
# Full inventories with exact source line citations. Repetition of status is expressed by shared contract.
cv=json.loads((r/'bot-convars.json').read_text())
for title,rows in [('Brain cvars',[x for x in cv if x['name'].startswith('citadel_bot_brain_')]),('Other bot-related cvars',[x for x in cv if not x['name'].startswith('citadel_bot_brain_')])]:
 body+=f'### {title}\n\n| Name | Type / dump default | Flags | B | Source description / limit | Source |\n| --- | --- | --- | --- | --- | --- |\n'
 for x in rows:
  help=x['help'].replace('|','\\|').replace('<','&lt;').replace('>','&gt;')
  if x['name'] in ['nav_gen_max_bottleneck_width','nav_gen_max_bottleneck_width_do_clip','citadel_show_playerintents_bothteams']:help='Incidental substring match; not established as a bot control.'
  body+=f"| `{x['name']}` | `{x['type']}` / `{x['default']}` | {x['flags']} | {'yes' if x['isolatedBinaryContainsName'] else 'no'} | {help} | [L{x['line']}]({t}DumpSource2/convars.txt#L{x['line']}) |\n"
 body+='\n'
body+='### Bot, setup and NPC commands\n\n| Name | Flags | B | Dumped contract / qualification | Source |\n| --- | --- | --- | --- | --- |\n'
for x in json.loads((r/'bot-commands.json').read_text()):
 help=x['help'].replace('|','\\|').replace('<','&lt;').replace('>','&gt;')
 body+=f"| `{x['name']}` | {x['flags']} | {'yes' if x['isolatedBinaryContainsName'] else 'no'} | {help} | [L{x['line']}]({t}DumpSource2/commands.txt#L{x['line']}) |\n"
body+='''
### All 70 CBotDifficultyDefinition fields

Every row is E in the schema and B as an installed managed accessor. Explicit matching profile overrides also have B resource evidence; changed-value behavior remains U. A dash in an entry means no override recorded in this file, rather than an assertion about the loaded value. Schema default means the initializer comment in the dump; undumped is not zero. The old KV last_hit_threshold and last_hit_distance are extra file keys and appear after this table.

| Field | Native type | Dumped schema default | Easy | Medium | Hard | Guided | Source |
| --- | --- | --- | --- | --- | --- | --- | --- |
'''
x=json.loads((r/'difficulty-fields.json').read_text())
for f in x['fields']:
 vals=[x['profileOverrides'][p].get(f['name'],'—').strip() for p in ['easy','medium','hard','guided']]
 body+=f"| `{f['name']}` | `{f['type']}` | {f['default'] if f['default'] is not None else 'undumped'} | {' | '.join(vals)} | [L{f['line']}]({t}DumpSource2/schemas/client/CBotDifficultyDefinition.h#L{f['line']}) |\n"
body+='\n| KV-only name absent from this schema | Easy | Medium | Hard | Guided | Status |\n| --- | --- | --- | --- | --- | --- |\n'
for name in x['unmatchedProfileKeys']:
 vals=[x['profileOverrides'][p].get(name,'—').strip() for p in ['easy','medium','hard','guided']]
 body+=f"| `{name}` | {' | '.join(vals)} | E/B text; U loader interpretation; no alias proved |\n"
body+='''
### All 28 brain-specific VData fields

All rows E in the pinned generated class, with U intervention semantics. This table records explicit local KV values only; a missing override leaves runtime initialization unresolved here. Sight ranges, turn rate and hull are inherited fields and are listed separately afterward. No undocumented semantics are inferred solely from these names.

| Field | Managed scalar type | Local KV override | Source |
| --- | --- | --- | --- |
'''
brain=json.loads((r/'brain-vdata-fields.json').read_text())
for f in brain['fields']:
 body+=f"| `{f['name']}` | `{f['type']}` | {f['localOverride'] or 'not explicit'} | [class]({d}managed/DeadworksManaged.Game/Generated/Schema/Classes/CCitadelPlayerBotNPCBrainVData.cs) |\n"
body+='\n| Inherited brain-entry setting | Local override | Status |\n| --- | --- | --- |\n'
for k in ['m_flSightRangePlayers','m_flSightRangeNPCs','m_flSightRange','m_flTurnRate','m_navHull']:
 body+=f"| `{k}` | {brain['entryOverrides'][k]} | E/B decoded local data; U loaded effect |\n"
body+='''
Machine-readable row sets are [cvars](evidence/bot-convars.json), [commands](evidence/bot-commands.json), [difficulty fields and profiles](evidence/difficulty-fields.json), and [brain fields](evidence/brain-vdata-fields.json). They preserve exact source help/values for review; the research judgment above is not generated from a count.

The open findings are native combat execution after SetEnemy/SetSchedule, per-channel ownership with movement disabled, actual loaded difficulty values/key aliases, bot_command inner grammar, private primary-fire target/aim entry points, and native perception equivalence to the admitted policy. These are the specific unresolved questions for n5/n8; no exhaustive recovery of every internal engine function is claimed.
'''
p=out/f'{stamp}_research_native-bot-controls.md';p.write_text(header('Map native bot steering and call surfaces with versioned sources and explicit build 6868 verification limits.')+body)
(out/'evidence'/'research-artifact.json').write_text(json.dumps({'file':p.name,'sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'created':stamp},indent=2))
print(p, p.stat().st_size, 'bytes')
