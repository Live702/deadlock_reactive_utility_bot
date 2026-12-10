**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-12.41
**Updated:** 2026.11.30-14.12
**Purpose:** Describe Valve's native Deadlock bot as the team reconstructed it, with the evidence level and source of every element and a plain list of what is missing.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: docs agent B for n1
RM.prov.supersedes: docs/chapters/02_valve-native-bot.md (2026.11.30 first edition)
RM.prov.grounding: n8 replica specs and REFERENCE.md (_scratch/valve-replica/), n8 6882 and 6883 function dumps and pairs (binary/bot-targeting-6882-n8/), tier2 6868 RTTI and static maps, n4 Ghidra exports and call-graph report, 6872 schedule classification, run 106 native schedule tally, run 100 and runs 168-182 helpers, frozen source 3f7f431 (src/Utility/ValveReplica); first-party spot checks of Select-864390.asm, Loader-832d00.asm, UpdateInputCommands-848440.asm, BestEnemy440-d47310.asm, bodycmp-6883.txt and the RTTI json files
```

# Chapter 2. Valve's native bot

This chapter describes the bot that Valve ships inside the Deadlock dedicated server (`server.dll`), as far as the team has reconstructed it. It is a description of Valve's code, not of ours. Where our replica under `src/Utility/ValveReplica` encodes a reading of Valve, the chapter says so and names the artifact behind the reading. How our code relates to it is in [04_our-implementation.md](D29_04_our-implementation.md) and [05_replica-side-by-side.md](D30_05_replica-side-by-side.md). Every address, offset, ConVar and string used here is tabulated in [../reference/06_native-symbol-map.md](../reference/D40_06_native-symbol-map.md).

The chapter uses the vocabulary of [chapter 1, section 1.0](D26_01_system-architecture.md#10-valves-code-and-valves-brain). **Valve's brain** is the decision layer: condition gathering, schedule selection, task sequencing, enemy choice, and its own decisions to move, shoot, cast and buy. **Valve's execution code** is the set of routines that carry a decision out: navigator and path following, movement keys, traversal, aim, fire, cast and purchase. The design goal is that our engine decides, the brain is off, and Valve's execution code is reused where it can run without the brain as caller. Each section below therefore says which layer an element belongs to. Valve's code does not always keep the two apart: some decisions live inside the motor, and some execution runs as tasks of the brain's schedules. Those entanglements are marked where they occur, because they are what a brain-off design has to cut. How each execution piece can run with the brain off is the subject of [brain-off movement](D24_00a_brain-off-movement.md) and [brain-off aim, fire, abilities and purchases](D25_00b_brain-off-aim-fire-abilities-purchases.md).

## Evidence legend

| Tag | Meaning in this chapter |
|---|---|
| **DEMONSTRATED** | Observed at runtime in a game the team ran. The run and the file are cited. Where the count was made by a teammate and not recomputed for this chapter, the text says "team-reported". |
| **SUPPORTED** | Read in a static artifact (disassembly listing, Ghidra export, RTTI or string dump, VData file) at a cited address, or encoded in the replica and unit-tested at a cited `file:line`. A replica test shows that our code matches our reading of Valve, never that Valve behaves that way. |
| **ASSUMED** | Asserted in a team document, but no artifact behind it was found. The document is cited. |
| **UNKNOWN** | Nobody has established it. |

"Spot-checked" means the claim was re-read for this chapter in the raw listing, not only in a team summary.

### Builds and address conventions

1. Deadlock server builds are named by their `steam.inf` version: 6868, 6871, 6872, 6875, 6877, 6880, 6882, 6883 and (installed, unstudied) 6890.
2. Addresses are RVAs (offsets from the loaded module base, preferred base `0x180000000`). Listings that print full virtual addresses (`0x18xxxxxxx`) are converted by subtracting the base.
3. The brain decode was done on **6882**. On **6883**, `pairs-6883.json` and `bodycmp-6883.txt` (in `2026.11.25-23.37_effort_native-bot-reuse/binary/bot-targeting-6882-n8/`) compare 59 key functions after masking addresses. The output lists 56 as SAME at the same RVA and 3 as UNRESOLVED (IsBotMatch, the home point, the difficulty constructor). **SUPPORTED, spot-checked.** n8's mail says the three leaf functions were compared directly and are also SAME, and that BestEnemy, the candidate builder and IsBotMatch moved by `+0x10` (`_scratch/n8-mail-6883.md`). No saved output of that direct comparison was found, so those three are **ASSUMED** SAME. Unless marked otherwise, an address below holds for both 6882 and 6883.
4. The earliest maps were made on **6868** (server.dll SHA-256 `d45cffb9…`). Addresses from them are marked "(6868)" and do not carry over: the same function sits at a different RVA on 6882.
5. Paths are relative to the project root. Replica citations are `path:line` relative to the frozen source at `2026.11.30-12.20_effort_bot-system-docs/.super/source-3f7f431/`.

## 1. How the reconstruction was done

| Method | Build | Who | What it covered | Artifacts |
|---|---|---|---|---|
| Custom PE reader (Python standard library) plus GNU objdump: sections, `.pdata` unwind chains, MSVC RTTI, RIP-relative string and ConVar references | 6868 | n8 | Class hierarchy, vtables, combat input path, difficulty field offsets, 19 brain ConVars | `2026.11.25-23.40_effort_native-bot-study/tier2-decompilation/` (`pe_static.py`, `pe-map.json`, `*-rtti.json`, `string-xrefs.json`, `cvar-xrefs.json`, `difficulty-fields.json`, `bot-region.asm`, `disassembly/`) |
| Ghidra 12.2 headless, bounded (no whole-program analysis, function bodies seeded from unwind data) | 6868 | **n4**, not n8 | First 3 functions (priority, aim, input orchestration), then 70 functions across think, sensing, enemy choice, scheduling, tasks, aim, gun and serialization. All exported instruction bytes match the DLL. | `2026.11.25-23.58_effort_modern-game-decompilation/analysis/` (`2026.11.26-00.21.02-native-pilot/exports-bounded/`, `2026.11.26-00.38.05-native-call-graph/`) |
| Call-graph walk with critical-edge byte checks | 6868 | n8 with n4 | Think and input roots, schedule and task dispatch, Deadworks seams | `2026.11.25-23.37_effort_native-bot-reuse/binary/2026.11.26-00.33_research_native-bot-call-graph.md`, `2026.11.25-23.37_effort_native-bot-reuse/binary/callgraph/` |
| Schedule and task registration classification | 6872 | n8 | All `SCHED_BOT_*` task lists and task handlers | `2026.11.25-23.37_effort_native-bot-reuse/binary/schedule-classification-6872-n8/` |
| Remap by masked instruction prefix, then paired objdump reads described in prose | 6875 to 6882 | n8 | Targeting, aim, fire, movement, ziplines, then the full decision layer (about 105 specs) | `2026.11.25-23.37_effort_native-bot-reuse/binary/bot-targeting-6882-n8/` (`asm/`, `map-*.json`), `_scratch/valve-replica/spec/`, `_scratch/valve-replica/work/` (159 labelled dumps), `_scratch/valve-replica/REFERENCE.md` |
| Whole-body comparison 6882 to 6883 | 6883 | n8 | 59 key functions, 16 schema offsets, 125 ConVar defaults, VData package | `2026.11.25-23.37_effort_native-bot-reuse/binary/bot-targeting-6882-n8/pairs-6883.json`, `bodycmp-6883.txt`; `_scratch/valve-replica/spec/2026.11.28-17.09_index_valve-6882-vs-6883-constants.md` |
| Runtime observation of Valve's own bots | 6868, 6880, 6882, 6883 | n2, n5, n7, n9 | Outcomes, schedule names, a few native fields read through pointers | see section 9 |

Three points matter for judging the evidence.

1. **Ghidra was used only on 6868 and only by n4.** The whole 6882 and 6883 brain decode (the SelectSchedule ladder, Director, retreat, lanes, abilities, shop) is n8 reading objdump listings and writing prose. No decompiler output exists for any of it. The 12:50 mail of 2026.11.28 says a fresh Ghidra import for the missing parts was USER-gated and not approved; the 11.03 inventory of 2026.11.30 still marks every row "static". **SUPPORTED** (`_scratch/valve-replica/spec/2026.11.30-11.03_spec_valve-side-inventory-for-feature-matrix.md`).
2. **The decode is overwhelmingly static and untested.** n8's own 11.03 inventory counts about 28 rows decoded, 8 partly and 4 not decoded, and states that rows with tested status are few. The team's coverage words ("DECODED", "CORE", "DATA") mean "a written description exists", not "checked against the running game".
3. **n8's summaries lag n8's later specs.** `REFERENCE.md` was last updated 2026.11.28-17.59. Several later specs correct it (flag F, the DEFEND_BASE census, the USE_ABILITY schedule, condition clearing). Section 10 lists the cases found.

## 2. Architecture

![Valve native bot classes and object links](../diagrams/b-native-classes.svg)

### 2.1 Three objects per bot

Each Valve bot is three linked objects.

| Object | What it is | Link | Evidence |
|---|---|---|---|
| `CCitadelPlayerPawn` | The hero pawn, the same class a human player controls | pawn schema field `m_pBot` at `+0x1f00` points to the bot object | **SUPPORTED** (schema offset; `_scratch/valve-replica/spec/2026.11.28-17.28_spec_valve-bot-object-not-controller.md`). Read at runtime by our observer (`src/Utility/ValveReplica/ValveNativeFields.cs:18`); the lane values read through it matched Valve's working lane on 2,276 of 2,276 rows in run 176, which confirms the pointer path (**DEMONSTRATED**, team-reported, `2026.11.30-11.08_helper_rule-a-standing-and-control-runs-168-182.md`). |
| `CCitadelPlayerBot` | A plain C++ object with no schema fields. Holds lane, difficulty, damage memory and takeover state. | `+0x18` pawn, `+0x4b90` brain, `+0x4b98` difficulty record | **SUPPORTED** (6868 constructor `0x7d1920`, tier2 `2026.11.25-23.50_research_native-brain-static-map-v2.md`; agrees with Deadworks' `kBotBrain` and `kBotDifficulty`) |
| `CCitadelPlayerBotNPCBrain` | A hidden server-side NPC entity (`npc_player_bot_brain`) that does the thinking | brain `+0x1868` pawn, `+0x1870` bot object | **SUPPORTED** (RTTI and constructor reads, tier2; 17.28 spec) |

The brain is a full Source 2 CAI NPC. Its RTTI chain is `CCitadelPlayerBotNPCBrain → CAI_CitadelNPC → CAI_BaseNPC → CBaseCombatCharacter → CBaseAnimGraph → CBaseModelEntity → CBaseEntity → CEntityInstance`. **SUPPORTED** (6868 RTTI, `tier2-decompilation/CAI_CitadelNPC-rtti.json` and the v2 static map). Everything the CAI framework does for any NPC (conditions, schedules, tasks, senses, enemy memory, navigator) is therefore available to the bot, and Valve's bot-specific code is a layer of overrides on top. On 6868 the brain's primary vtable has 553 slots; it overrides 44 inherited slots and adds 3. On 6882 it is at RVA `0x2b79ae0` with 554 slots. **SUPPORTED** (tier2 `verification.json`; 02.50 doc).

### 2.2 Two levels and a motor

1. **Team level: the Bot Director.** A global structure in `server.dll` `.data` at virtual address `0x183c9a590`, not an entity. `CCitadelGameRules::Think` drives `Director::Think` (`0x86cba0`), which runs one of seven sub-updates per call. It keeps, per team and lane, a lane front, a "pushed" flag F, a lane objective, an idol assignment and zipline values. **SUPPORTED** (`_scratch/valve-replica/spec/2026.11.28-13.38_spec_valve-bot-director.md`; REFERENCE §1 and §5). It runs only when `IsBotMatch` is true, which is the flag Deadworks' `Bots.SetAiEnabled` writes (GameRules `+0x470` on 6882). **SUPPORTED** (spec 2026.11.28-14.04; REFERENCE §9b).
2. **Bot level: the brain's CAI think.** Gathers conditions and senses, chooses an enemy, and when the current schedule has ended or been interrupted, runs the SelectSchedule ladder and starts the new schedule's tasks. **SUPPORTED** (section 3).
3. **Motor: the bot tick.** On each pawn simulation, `CCitadelPlayerBot`'s tick (`0x856d10`) runs `UpdateInputCommands` (`0x848440`), which decides combat actions, aim and movement keys, serializes them into a user command and posts it to the normal player input path. **SUPPORTED, spot-checked** (`2026.11.25-23.37_effort_native-bot-reuse/binary/bot-targeting-6882-n8/asm/UpdateInputCommands-848440.asm`: calls `0x854260`, `0x8705d0`, `0x854810`, vtable `+0xf38`, `0x8092c0`, `0x1beafa0`, `0x80ec20` in that order).

Levels 1 and 2 are the brain. Level 3, the motor, is mostly execution code (aim tracking, movement keys, command serialization), but it also holds decisions: the combat action ladder (section 6.4) and the ability chooser (section 6.6) decide what to do each update. A brain-off design keeps the motor's execution and replaces its decisions with ours.

**Valve's bot drives the pawn only through the user command: buttons, two movement axes and view angles.** The brain's decisions reach the pawn through that command, which the motor builds. It has no direct setters on the pawn, with one exception: the major-stuck escape teleports the pawn. **SUPPORTED** (REFERENCE §1 and §11; 04.16 doc).

### 2.3 Three passes per frame

| Pass | Entry | Writes | Layer | Evidence |
|---|---|---|---|---|
| P1 game rules | `CCitadelGameRules` vtable `+0x190` = `0xa6cca0` (6883) → Director::Think `0x86cba0` | fronts, flag F, lane objectives, idol map, game state | Brain (team-level decisions) | **SUPPORTED** (`_scratch/valve-replica/spec/2026.11.28-19.10_spec_valve-frame-order-and-input-writers.md`) |
| P2 brain entity think | CAI think → gather (senses, enemy memory, ChooseEnemy, condition updater) → scheduler maintenance → SelectSchedule when needed → task run | conditions, enemy, schedule, goal `+0x1714` | Brain; the task run also starts execution (path requests, the cast button write) | **SUPPORTED** (19.10 spec; 2026.11.30 specs 09.56, 10.00, 10.01, 10.29, 10.30) |
| P3 pawn simulation | pawn vtable `+0xb70` = `0x858330` → bot tick `0x856d10` → gate `0x841270` → `UpdateInputCommands` | ability choice, aim, movement keys, user command | Execution code, plus the motor's decisions (ability choice, combat action) | **SUPPORTED** (19.10 and 2026.11.30-07.00 specs) |

The bot tick does not call the brain think. The order of P1, P2 and P3 in a frame belongs to the engine, not `server.dll`. n8 interprets it as P1, then P2, then P3 (the usual Source convention). **UNKNOWN**: the order is not established, and neither is the brain's think rate (every frame or on an interval).

## 3. The think loop and the scheduler

![Valve native bot per-frame call graph](../diagrams/b-think-loop-callgraph.svg)

### 3.1 Terms

1. **Condition:** a named bit in a bitset on the NPC (for example `COND_SEE_ENEMY`, `COND_BOT_REEVALUATE`). Conditions are the inputs to interrupts.
2. **Schedule:** a named, ordered list of tasks plus an interrupt list of conditions (for example `SCHED_BOT_PUSH_LANE` = get a path to a location, then wait for movement).
3. **Task:** one step of a schedule. A task handler is called with phase 0 (start), phase 1 (run) or phase 2 (a transition call whose full meaning is not decoded). A task reports complete or failed.
4. **Interrupt:** a schedule ends early when a condition in its interrupt list is set.
5. **SelectSchedule:** the brain's override that picks the next schedule. In Valve's bot it is a fixed first-match ladder of 19 rules.

### 3.2 What happens on one brain think

The order below is read from 6883 listings in the 2026.11.30 specs 10.29 and 10.30 and from the 6868 Ghidra exports. Each step is **SUPPORTED** unless marked.

1. **Scheduler maintenance** (entry `0x6f97d0`, 6883). If a schedule is current and not finished, it runs the validity test `0x5feb80`.
2. **Validity test.** It reloads the schedule's interrupt mask into `m_CustomInterruptConditions` (`+0xcc4`), adds two more generic condition ids unless the schedule's flags exclude them, ANDs the current set `m_Conditions` (`+0xc58`) with the mask, and declares the schedule interrupted if any bit survives. There is no comparison with the previous think: the test is level-triggered. (spec 2026.11.30-10.00, which cites `0x5febc0`–`0x5ff333`)
3. **Reselect** when interrupted, finished, failed, or the state changed: end the current task, run the brain think `0x60fa60` (conditions refresh), call GetNewSchedule `0x5f8f00`, which calls SelectSchedule (brain vtable `+0xc48` = `0x864390`), then start the new schedule (`0x6f57f0`). (spec 2026.11.30-08.10 and 10.29)
4. **Conditions refresh** inside the brain think: merge `m_NonGatherConditions` (`+0xca0`) into `m_Conditions`, gather senses and run ChooseEnemy, then the condition updater (vtable `+0xc00` = `0x8256c0`). (specs 09.56, 10.00, 10.01, 10.29, 10.30)
5. **Schedule start** clears the bits of a per-class mask (`+0x80`) from `m_Conditions` and zeroes `m_NonGatherConditions`. (spec 10.00)
6. **Task run.** The current task's handler is found by name in the brain's task map (6868: dispatcher `60a330`, map builder slot 398 → `836df0`) and called with the phase. **SUPPORTED** (6868 call graph and Ghidra exports).

**Re-selection is event-driven, not timed.** A new schedule is chosen only when a schedule completes, a task fails, or an interrupt condition is set. Valve's bot therefore commits to a leg: a bot walking a 1300 u push leg does not retreat at 19% HP until the leg ends, a task fails, or something raises `COND_BOT_REEVALUATE`. **SUPPORTED** (`_scratch/valve-replica/spec/2026.11.28-13.29_spec_valve-reselection-cadence.md`). Runtime check: **UNKNOWN**; no measurement of Valve's re-selection cadence was found.

### 3.3 Conditions the bot uses

| Condition | Set when | Evidence |
|---|---|---|
| `COND_BOT_REEVALUATE` | brain flag `+0x1898` is set and the pawn is not dashing (modifier states 42, 47); the flag is then cleared | **SUPPORTED** (13.29 spec; updater `0x8256c0`) |
| `COND_ZIPLINE_USABLE` | `0x3bfbc0(pawn)` returns 0, read as "zipline ability cooldown is zero" | **SUPPORTED** for the call; the meaning of the return value is an inference (13.29 and 2026.11.30-09.54 specs) |
| `COND_SILENCED` | modifier state 17 | **SUPPORTED** (13.29) |
| `COND_HOLDING_IDOL` | modifier state 155 | **SUPPORTED** (13.29) |
| `COND_HEALTH_CRITICAL`, `COND_OBJECTIVE_LOST`, `COND_OUT_OF_AMMO` | no setter found; only their initializers and the schedule loader reference them | **SUPPORTED** absence by reference scan; a set-by-name path is not excluded (13.29; live-dead audit 14.47) |
| `COND_SEE_ENEMY` (bit 5), `COND_HAVE_ENEMY_LOS` (bit 9), `COND_ENEMY_OCCLUDED` (bit 10) | the CAI_CitadelNPC enemy gather, from the senses can-see test | **SUPPORTED** (bit numbers from registration order, `_scratch/valve-replica/spec/2026.11.28-17.51_spec_valve-cond-see-enemy-bit.md`). Runtime: the team reports 23,133 eligible rows on run 157 with 0 mismatches between the native bit and our derivation (**DEMONSTRATED**, team-reported in the feature matrix, row 3.1; log not re-read here). |

Who raises the reevaluate flag `+0x1898`: the ability chooser whenever it writes a pending ability, the roll and dash executor `0x81f230`, and the test schedules. **SUPPORTED** (13.29 spec; `2026.11.30-05.40_spec_valve-reevaluate-flag-writers-1898.md`).

**Condition persistence is not settled.** n8's 09.56 spec said conditions are rebuilt every think. The 10.00 spec corrects this: ClearConditions removes only the bits of a per-class mask (`+0x17c`), and the 10.30 spec reads that on the ordinary path ClearConditions is not called at all and the updater runs every think. Bits set outside the gather phase also land in `m_NonGatherConditions` and are merged back each think until a schedule start clears them. Which conditions are in the class masks `+0x80`, `+0xa4` and `+0x17c` is **UNKNOWN** (the masks are built at runtime; the initializer was not found).

### 3.4 Schedules and tasks

The table gives each schedule's ordered tasks and interrupt list. Task lists are **SUPPORTED** from the 6872 registration classification (`2026.11.25-23.37_effort_native-bot-reuse/binary/schedule-classification-6872-n8/schedule-definitions.json`), restated on 6882 by n8. Interrupt lists are from the 6882 loader `0x832d00`; the condition ids were **spot-checked** in `_scratch/valve-replica/work/Loader-832d00.asm`. Condition ids are given as the virtual addresses of the globals that hold them, as the listing prints them.

| Schedule | Tasks (handler, 6868 unless marked) | Interrupt condition ids in the 6882 loader |
|---|---|---|
| `SCHED_BOT_IDLE` | `TASK_WAIT` (duration not decoded) | REEVALUATE |
| `SCHED_WAIT_FOR_REEVALUATE` | `TASK_BOT_MOVE_WITHOUT_GOAL` | none |
| `SCHED_MOVE_WITHOUT_GOAL` | `TASK_BOT_MOVE_WITHOUT_GOAL` (`7aaf00`) | none |
| `SCHED_BOT_ATTACK_ENEMY` | `TASK_BOT_GET_PATH_TO_ENEMY` (`7aabd0`), `TASK_WAIT_FOR_MOVEMENT` (generic `5c43a0`) | REEVALUATE plus two generic CAI ids (`0x183bfeed4`, `0x183bfeef0`; the 6868 call graph names the list COND_LOST_ENEMY, COND_ENEMY_DEAD, COND_BOT_REEVALUATE) |
| `SCHED_BOT_USE_ABILITY` | `TASK_BOT_AIM_ABILITY` ("0.1"; 6883 handler `0x7d8b20`), `TASK_BOT_USE_ABILITY` ("0"; `0x7d8bb0`) | REEVALUATE |
| `SCHED_BOT_DEFEND_OBJECTIVE` | `TASK_BOT_GET_PATH_TO_TARGET` (`7aad50`), `TASK_WAIT_FOR_MOVEMENT` | REEVALUATE, OBJECTIVE_LOST (`0x183735c5c`, never set) |
| `SCHED_BOT_DEFEND_BASE` | `TASK_BOT_STOP_ZIPLINING`, `TASK_BOT_GET_PATH_TO_TARGET`, `TASK_WAIT_FOR_MOVEMENT` | REEVALUATE, OBJECTIVE_LOST |
| `SCHED_BOT_USE_ZIPLINE_FROM_BASE` | `TASK_BOT_GET_PATH_TO_LOCATION`, `TASK_BOT_WAIT_FOR_MOVEMENT_TO_USE_ZIPLINE`, `TASK_BOT_EXECUTE_ZIPLINE_ABILITY` | REEVALUATE, `0x183769d04` |
| `SCHED_BOT_ZIPLINING` | `TASK_BOT_WAIT_ZIPLINING_ATTACK` | REEVALUATE, `0x183769d04` |
| `SCHED_BOT_RETREAT_WALK` | `TASK_BOT_GET_PATH_TO_LOCATION` (`7aae40`), `TASK_BOT_WAIT_MOVEMENT_RETREAT` (`7aafa0`) | REEVALUATE, ZIPLINE_USABLE (`0x183735c4c`) |
| `SCHED_BOT_RETREAT_ZIPLINE` | as USE_ZIPLINE_FROM_BASE | REEVALUATE, `0x183769d04` |
| `SCHED_BOT_PUSH_LANE` | `TASK_BOT_GET_PATH_TO_LOCATION`, `TASK_WAIT_FOR_MOVEMENT` | REEVALUATE |
| `SCHED_BOT_RETRIEVE_IDOL` | `TASK_BOT_GET_PATH_TO_TARGET`, `TASK_WAIT_FOR_MOVEMENT`, `TASK_BOT_PICKUP_IDOL` | REEVALUATE, OBJECTIVE_LOST, HOLDING_IDOL (`0x183735c60`) |
| `SCHED_BOT_RETURN_IDOL` | `TASK_BOT_GET_PATH_TO_TARGET`, `TASK_WAIT_FOR_MOVEMENT` | REEVALUATE, `0x183735c50` (read as HEALTH_CRITICAL, never set) |
| `SCHED_BOT_TAKEOVER_SUPPORT_ALLY` | `TASK_BOT_GET_PATH_TO_TARGET`, `TASK_WAIT_FOR_MOVEMENT` | REEVALUATE |
| `SCHED_BOT_TEST_SCHEDULE`, `SCHED_BOT_TEST_IDLE` | test tasks | several, including `0x183769d04` and `0x183769d1c` |
| `SCHED_BOT_MOVE_TO_LOCATION` | declared, never registered by the loader | never selected |
| `SCHED_FORCED_GO` (generic CAI) | `TASK_GET_PATH_TO_LASTPOSITION`, `TASK_WAIT_FOR_MOVEMENT` | not decoded |

`0x183769d04` is in the lists of both zipline-riding schedules. n8's 2026.11.30-10.00 spec names it `COND_STUNNED`. n8's earlier 13:29 table, which the replica copies (`src/Utility/ValveReplica/ValveSchedules.cs:67-80`), leaves it out and lists only REEVALUATE for those schedules; it also leaves out the two generic ids on ATTACK_ENEMY. The id's name was not verified for this chapter. **SUPPORTED** for the ids in the lists; the name `COND_STUNNED` is n8's reading.

The 14 bot task handlers registered by the brain's task-map builder are bound by name (6868 `836df0`), not by a global numeric enum. **SUPPORTED** (6868 call-graph report, with assembly in `2026.11.25-23.37_effort_native-bot-reuse/binary/callgraph/180836df0.asm`).

### 3.5 The SelectSchedule ladder

![Valve schedule maintenance and SelectSchedule ladder](../diagrams/b-schedule-selection.svg)

SelectSchedule `0x864390` is a strict first-match ladder. The order below is **SUPPORTED, spot-checked**: the calls and schedule symbol loads in `_scratch/valve-replica/work/Select-864390.asm` appear in exactly this sequence. The rule bodies are n8's reads of the named predicates.

| # | Rule | Schedule | Live on 6882? (n8 audit) |
|---|---|---|---|
| 1 | test-mode ConVar ≥ 0 (ConVar name unresolved) | TEST_SCHEDULE or TEST_IDLE | dead in play (default below 0 per n8's audit) |
| 2 | gate `0x841270` true | IDLE | live, false in normal play |
| 3 | GameRules `m_eGameState` (`+0xfc`) == 6, pre-game wait | IDLE | live |
| 4 | pawn not alive | IDLE | live |
| 5 | reevaluate flag | WAIT_FOR_REEVALUATE | live |
| 6 | lane pre-pass `0x865b30` (side effect: lane and objective) | none | live |
| 7 | in fountain (state 52) and HP% < 90 | IDLE | live |
| 8 | RetreatChooser `0x81dc60` | IDLE, RETREAT_WALK or RETREAT_ZIPLINE | live |
| 9 | pending ability `+0x1890` set | USE_ABILITY | live |
| 10 | DefendBase `0x81c350` | DEFEND_BASE | live |
| 11 | riding a zipline (state 89) | ZIPLINING | live |
| 12 | ZipFromBase `0x81e3f0` | USE_ZIPLINE_FROM_BASE | live |
| 13 | ReturnIdol `0x81e200` | RETURN_IDOL | conditional on holding the idol |
| 14 | Takeover `0x81bd40` | TAKEOVER_SUPPORT_ALLY | dead for ordinary bots (disconnect takeover only) |
| 15 | AttackGate `0x81bad0` | ATTACK_ENEMY | **dead**: needs integer Priority ≥ 1, and Priority is always 0 with 6882 data |
| 16 | lane objective (`bot+0x4998`) == 2 and LaneGoal | DEFEND_OBJECTIVE | conditional |
| 17 | RetrieveIdol `0x81df20` | RETRIEVE_IDOL | conditional on a Director idol assignment |
| 18 | LaneGoal `0x81da20` | PUSH_LANE | live, the default activity |
| 19 | otherwise | MOVE_WITHOUT_GOAL | live (within 250 u of the stand) |

Sources: `_scratch/valve-replica/spec/2026.11.28-12.57_spec_valve-select-schedule-ladder.md`, `2026.11.28-14.47_index_valve-live-dead-audit.md`, REFERENCE §3.

Two consequences follow from the ladder as read. **There is no weighed fight-or-flee decision**: survival is a fixed HP threshold checked before anything else, and attack is reachable only when nothing above it fires. And because rule 15 is dead, **Valve's bots never run an attack schedule on 6882**: they fight from whatever schedule they are in, usually PUSH_LANE, because the combat action ladder in the motor runs every tick regardless of schedule (section 6.4). Both are **SUPPORTED** (static). Under the design goal this matters: the decision to shoot is made in the motor's combat ladder, not by SelectSchedule, so stopping schedule selection alone would not stop Valve's bot from deciding to fire. Whether the combat ladder runs when native AI is off is **UNKNOWN** here. The second consequence is consistent with runtime: in run 106 (6882, Valve brain on, our movement overlay on part of the time) the native schedule log has 0 `SCHED_BOT_ATTACK_ENEMY` and 0 `SCHED_BOT_DEFEND_OBJECTIVE` rows among 31,282 schedule rows. **DEMONSTRATED** (`2026.11.25-23.37_effort_native-bot-reuse/evidence/n7-brain-off-checklist/run106-native-schedule-tally.txt`, spot-checked; run folder `bot/demos/run106-FAB-safe-area-curse-plinth-6882-1x`). The same tally shows PUSH_LANE 6,335, MOVE_WITHOUT_GOAL 4,079, RETRIEVE_IDOL 270, RETURN_IDOL 212, USE_ABILITY 199, DEFEND_BASE 102, ZIPLINING 98, RETREAT_ZIPLINE 89, IDLE 38, USE_ZIPLINE_FROM_BASE 33, RETREAT_WALK 24 and WAIT_FOR_REEVALUATE 24. The 20,598 `SCHED_FORCED_GO` rows are our `MoveTo` orders running inside the brain's schedule machinery, not the brain's choice.

## 4. Classes, interfaces and data structures

### 4.1 Classes

| Class | Role | Vtable (build) | Evidence |
|---|---|---|---|
| `CCitadelPlayerBotNPCBrain` | the bot brain NPC | `0x2b52970`, 553 slots (6868); `0x2b79ae0`, 554 slots (6882) | **SUPPORTED** (RTTI) |
| `CAI_CitadelNPC` | Citadel NPC base | `0x2c22be8`, 550 slots (6868) | **SUPPORTED** (RTTI json) |
| `CAI_BaseNPC` | Source CAI base | `0x2b02548`, 501 slots (6868) | **SUPPORTED** (RTTI) |
| `CAI_CitadelPlayerBotMotor` | motor; slot 28 `0x8218b0` dispatches movement-plan states | `0x2b52878`, 30 slots (6868) | **SUPPORTED** (RTTI); which brain offset holds it is **UNKNOWN** |
| `CAI_CitadelPlayerBotNavigator` | bot navigator class | `0x2b52740`, 23 entries (6868) | **SUPPORTED** (RTTI json). Its methods were never identified, and whether it is the object at brain `+0xed0` is **UNKNOWN**. |
| `CCitadelPlayerBotNPCBrainVData` | brain data class (`npc_player_bot_brain` in `npc_units.vdata`) | `0x2b52708`, 6 slots (6868) | **SUPPORTED** |
| `CCitadelPlayerBot` | bot object | `0x2b52650`, 3 entries (6868) | **SUPPORTED** (RTTI json) |
| `CAI_CitadelSenses` | senses | `0x2c240e0` (6868) | **SUPPORTED** (6868 enemy-acquisition report) |
| `CAI_CitadelEnemyServices` | enemy memory | not recorded | named by n8 from strings; **SUPPORTED** for the layout (spec 2026.11.28-18.02), no RTTI address |
| `CBotDifficultyDefinition` | difficulty profile | none (data class) | **SUPPORTED** (schema header `tier1-api-research/evidence/CBotDifficultyDefinition.h`; loader and serializer reads) |
| Bot Director | team planner | global at `0x183c9a590` (6882) | **SUPPORTED** (Director spec) |

The schema declares `CCitadelPlayerBotNPCBrain` with no fields of its own (`tier1-api-research/evidence/CCitadelPlayerBotNPCBrain.h`). All of its bot-specific state (`+0x1564` to `+0x18a0`) is raw, unnamed memory. Names in this chapter for those offsets are the team's labels.

### 4.2 Brain fields

| Offset | Meaning | Evidence |
|---|---|---|
| `+0x320` | VData pointer (`npc_player_bot_brain`) | **SUPPORTED** (tier2; 02.50) |
| `+0xc50` | `m_pSenses` (schema) | **SUPPORTED** |
| `+0xc58` | `m_Conditions`, current condition set | **SUPPORTED** (schema; 10.01 spec) |
| `+0xc7c` | `m_PreviousConditionsAsync`, never read as found | **SUPPORTED** (10.01) |
| `+0xca0` | `m_NonGatherConditions` | **SUPPORTED** (10.01) |
| `+0xcc4` | `m_CustomInterruptConditions`, the schedule's interrupt mask | **SUPPORTED** (10.01) |
| `+0xce8`, `+0xd0c` | schedule-related and removal condition sets | **SUPPORTED** (10.01) |
| `+0xd40` | `m_pEnemyServices`, enemy memory | **SUPPORTED** (18.02) |
| `+0xe08` | `m_Scheduler` (schema); schedule state `+0x48`, current task `+0`, task status `+4` | **SUPPORTED** (`_scratch/n8-mail-6883.md`; 6868 call graph) |
| `+0xed0` | navigator object | **SUPPORTED** (2026.11.30-08.54 spec) |
| (VData) `+0xc78`–`+0xc88`, `+0xc8c`, `+0xc90`, `+0xcb4`, `+0xcb8`, `+0xcbc` | stuck constants; max path 1300; home and arrive radius 250; ability-aim window 0.5 s; attack leash 1200; defend-base radius 2000 | **SUPPORTED** for the values. REFERENCE §12.2 and the retreat spec call these brain offsets. The 02.50 doc and the 18.07 census spec read `+0xcb4` and `+0xcbc` through the brain's VData pointer, and brain `+0xc7c` and `+0xca0`–`+0xcc0` are schema condition sets, so these are VData offsets. Which object holds them is a labelling conflict in the team's documents. |
| `+0x1564` | enemy re-pick deadline (now + 0.2 s) | **SUPPORTED, spot-checked** (`asm/BestEnemy440-d47310.asm`, store at `0xd4735f` of the constant 0.2) |
| `+0x1710` | final-pick LOS range R = 0.5 × (weapon VData `+0x58` + `+0x5c`) | **SUPPORTED** (02.50; 18.05 spec) |
| `+0x1714` | goal point ("target slot"): the stand or defend point written by SelectSchedule | **SUPPORTED**; read at runtime by our observer (`ValveNativeFields.cs:9`) |
| `+0x1720` | retreat latch | **SUPPORTED** (`ValveScheduleLadder.cs:28` cites it; REFERENCE §3) |
| `+0x1724`, `+0x1728` | forward and side movement axes | **SUPPORTED** (04.16; 07.00 spec) |
| `+0x1730`, `+0x1738` | button masks: held and pressed | **SUPPORTED**; Deadworks agrees on both offsets (17.28 spec). Which word is "held" and which "pressed" is n8's reading. |
| `+0x1768` | time of the last clear LOS for the gun | **SUPPORTED** (02.50) |
| `+0x176c` | aim target handle | **SUPPORTED** (6868 Ghidra aim export; 02.50) |
| `+0x17a8`–`+0x17b0` | view angles | **SUPPORTED** |
| `+0x17b4` | tracked pitch | **SUPPORTED** (02.50) |
| `+0x17b8` | aim override flag (movement or zipline facing takes the view) | **SUPPORTED** |
| `+0x17c0` | the controller's user-command struct used for the post | **SUPPORTED** (07.00) |
| `+0x1868`, `+0x1870` | pawn, bot object | **SUPPORTED** |
| `+0x1880` | time of the last ability use | **SUPPORTED** (05.38 spec) |
| `+0x1890` | pending ability slot (word, `0xffff` = none) | **SUPPORTED** (05.38) |
| `+0x1892` | last used ability slot | **SUPPORTED** (05.38) |
| `+0x1898` | reevaluate flag (byte) | **SUPPORTED** (13.29; 05.40) |
| `+0xf74` | AIM_ABILITY wait deadline | **SUPPORTED** (09.19) |

### 4.3 Bot object fields (`CCitadelPlayerBot`, raw offsets)

| Offset | Meaning | Evidence |
|---|---|---|
| `+0x4988` | time of the last lane change | **SUPPORTED** (17.28) |
| `+0x498c` | lane re-choice timer | **SUPPORTED** (17.28) |
| `+0x4990` | working lane | **SUPPORTED**; runtime read matched Valve's lane on 2,276 of 2,276 rows (run 176, **DEMONSTRATED**, team-reported) |
| `+0x4994` | assigned lane (Deadworks `kBotAssignedLane`) | **SUPPORTED** |
| `+0x4998` | lane objective, 0 to 8 | **SUPPORTED** |
| `+0x49a8` | recent attackers (keyed by handle) | **SUPPORTED** (02.50) |
| `+0x4a70`–`+0x4a78` | damage memory vector | **SUPPORTED** (17.28) |
| `+0x4a98` | recent damage (decays) | **SUPPORTED** |
| `+0x4a9c` | next roll or sidestep time | **SUPPORTED** |
| `+0x4aa0`, `+0x4aa1` | unseen flags (regen assist, run-speed assist) | **SUPPORTED** |
| `+0x4ae8` | last shop think | **SUPPORTED** |
| `+0x4af0` | last passive-gold minute | **SUPPORTED** |
| `+0x4af8` | current soul-orb target handle | **SUPPORTED** |
| `+0x4b90`, `+0x4b98` | brain, difficulty record | **SUPPORTED** |
| `+0x4ba0`, `+0x4ba4` | takeover flag and time | **SUPPORTED** |
| `+0x4bb0`, `+0x4bd0`, `+0x4be0` | command provider inputs used when gate `0x841270` is true | **SUPPORTED** (07.00) |
| `+0x4be8` | copy of `los_check_interval` | **SUPPORTED**; its consumer is **UNKNOWN** |

### 4.4 Other structures

1. **Enemy memory** (`CAI_CitadelEnemyServices`, brain `+0xd40`): count `+0x50`, entries `+0x58`, capacity `+0x60`, "choice dirty" byte `+0x78`, seen grace `+0x7c` (1.75 s). Entries are 24 bytes: handle `+0x8`, last-seen time `+0x10`, sorted by handle. **SUPPORTED** (18.02 spec). The record schema `AI_EnemyInfo_t` adds last known and last seen locations and sighting times, whose readers were not found (17.57 spec).
2. **Senses** (brain `+0xc50`): seen-unit count `+0x100`, handle array `+0x108`, time of last look `+0x118`. **SUPPORTED** (6868 retention report; 19.09 n8 note cited at `ValveNativeFields.cs:44-46`).
3. **Difficulty record** (`CBotDifficultyDefinition`, `bot+0x4b98`): field offsets from the 6868 loader (`+0x14` hero priority multiplier, `+0x18` human multiplier, `+0x1c` last-hit threshold, `+0x20` last-hit distance multiplier, `+0x24` hero distance multiplier, `+0x28` engage distance, `+0x48` miss chance, `+0x4c` to `+0x5c` inaccuracy family, `+0x60` reload percent, `+0x88` max attacker memory). Defaults from the constructor `0x73c1c0` and names from the serializer `0x751ef0` on 6882. **SUPPORTED** (tier2 `difficulty-fields.json`; `_scratch/valve-replica/work/DiffCtor.txt`, `Ser-751ef0.asm`). The early docs said several defaults were unknown; the 12:58 mail of 2026.11.28 reports them found. The four authored profiles are easy, medium, hard and guided (`bot_difficulty.vdata`).
4. **Director tables**: per-team hash maps at Director `+0xa0` and `+0xf0` with 20-byte entries (lane key, position `+4`, validity `+0x10`); flag F at `+0x1e0`/`+0x230`; per-lane enemy counts at `+0x140`/`+0x190`; zipline values at `+0x280`/`+0x2d0`. **SUPPORTED** (REFERENCE §5.2 item 6; 20.31 index).
5. **Navigator request** (navigator `+0x4b8`): status getter (request vtable `+0x40` = `0x6cc8e0`) returns 0, 1, 2 or 3 from fields `+0x2ed`, `+0x2e4`, `+0x2ee`. **SUPPORTED** (08.54 spec). What sets `+0x2e4` non-zero, that is, what "arrived" means, is **UNKNOWN**.
6. **GameRules fields used**: game state `+0xfc`, IsBotMatch byte `+0x470` (was `+0x460` on 6868), base towers `m_hTowerAmber`/`m_hTowerSapphire` `+0x100`/`+0x104`, a home point `+0x16b8`/`+0x16c4` with no schema name, match start `+0xe8`. **SUPPORTED** (REFERENCE; 20.31 index).

## 5. Perception and game-state awareness

1. **Senses: a radial query with line of sight switched off.** `CAI_CitadelSenses::PerformSensing` (6868 `d42b40`, 6882 `0xd5eb70`) refreshes a handle list every 0.25 s by a radial unit query around the brain. The query's LOS-mode argument is 0, so the dispatcher accepts candidates without a trace. Category, team and modifier-state filters still apply. Radii come from brain VData `+0x324` and `+0x328` (`m_flSightRangePlayers` and `m_flSightRangeNPCs`, authored 1600). No view-cone test was found. **SUPPORTED** (6868: `2026.11.25-23.37_effort_native-bot-reuse/binary/2026.11.26-00.12_research_enemy-acquisition-retention-observables.md`, Ghidra exports `rva-00d42b40.c`, `rva-00c39800.c`). The practical meaning is that **the bot knows every eligible enemy within 1600 u through walls**. Runtime confirmation: **UNKNOWN** (no test of wall-hack acquisition was found).
2. **Memory.** Sensed units are inserted into the enemy memory with a last-seen time and kept for a 1.75 s grace after refresh stops. **SUPPORTED** (6868 `d46120`; 6882 cleanup `0xd62150`).
3. **Validity gates** on a remembered enemy (brain virtual `0xd56e70`): reject NoTarget, InvisibleToEnemy, IgnoredByNpcTargeting, Invulnerable unless targetable-while-invulnerable, asleep, Obscured unless the bot is also Obscured, dead, friendly, and lane structures in states 5 or 6. **SUPPORTED** (17.57 spec).
4. **Team vision is a separate system.** The minimap reveal rules (hero sight with range 2,500 u, an about 81° cone and a trace; NPC sensing; damage reveals) live in game code and were decoded on 6880. The bot's senses as read do not consult them. **SUPPORTED** (`2026.11.25-23.37_effort_native-bot-reuse/2026.11.27-18.56_research_team-vision-map-wide-6880.md`).
5. **Game state the brain reads directly**, much of it beyond what a human player could know (REFERENCE §15 tags these [ORACLE]):
   1. the DEFEND_BASE census of enemies near the base, with no visibility test;
   2. the Director's human-player lane tracker, which reads every human's true position (`0x84ed40`);
   3. the SafeSpot threat queries, which read true unit positions (types `0x12727` and `0x0c0c`, flags `0xc`);
   4. the idol assignment by player distance;
   5. game state, the match clock (`0xa1f910`), structure states and the base and home points.

   All **SUPPORTED** (REFERENCE §15 item 1.4; `_scratch/valve-replica/spec/2026.11.28-19.53_spec_valve-unit-query-masks.md`).
6. **Native assists, gated on IsBotMatch.** Valve's bots get extra help that is not decision logic, so not the brain: +236 u/s run speed while unseen (`0x826e40`), flat health regen 1, 2, 3 or 0 by difficulty and an out-of-sight regen while retreating (`0x826dc0`), and passive gold every game minute (`0x8731e0`, ConVar `citadel_bot_passive_gold_enabled` default 1). **SUPPORTED** (spec 2026.11.28-14.04; REFERENCE §9b). Runtime: **UNKNOWN**; no run isolated the assists' effect. As read, the assists and the Director (section 2.2) are gated on the same IsBotMatch byte that `Bots.SetAiEnabled` writes, so the switch that turns the brain off would also remove them; this is a static reading, not tested.

Gaps: whether the brain's Look runs once per think; whether bots are normally "in PVS" for the condition updater's branch (moot if the 10.30 reading holds); the meaning of the two entity flag bits in the validity test; the z-band test of unit queries. All **UNKNOWN** (20.31 index, section B).

## 6. Behaviour, targeting, aim, movement and abilities

### 6.1 Behavioural modelling and decision-making

This section is the brain. The decision model is the CAI schedule system plus the 19-rule ladder of section 3.5, the Director's lane planning (section 6.7) and the combat action ladder in the motor (section 6.4). There is no utility scoring, no blackboard and no planner beyond those. **SUPPORTED** (static; the whole of n8's decode). The commitment property (legs run to completion unless interrupted) is the main behavioural consequence. Valve's randomness enters at fixed draw points: stand side offset, SafeSpot samples, defend-base angle, attack-position jitter, item pick, ability pick, aim wander and per-shot error, stuck-recovery roll, roll after damage, and the Director's lane picks. These use the engine's `RandomFloat` and `RandomInt`. **SUPPORTED** (REFERENCE §14; 19.53 spec).

### 6.2 Target acquisition and selection

Enemy choice is a brain decision. Under the design goal our engine makes it; our code already pushes its choice with `SetEnemy` ([chapter 1, section 1.7.1](D26_01_system-architecture.md#171-functionality)).

| Step | Rule | Evidence |
|---|---|---|
| Cadence | ChooseEnemy (`0x5e7ba0`) runs in the gather. It re-picks when the current enemy is invalid, when the "choice dirty" flag is set, or when `now > +0x1564`. BestEnemy (slot 440, `0xd47310`) sets `+0x1564 = now + 0.2`. | **SUPPORTED, spot-checked** (0.2 s store) |
| Candidates | Every enemy-memory entry that passes the validity gates. **No LOS test.** | **SUPPORTED** (17.57) |
| Score | `(int) Priority(target)` through the slot 523 wrapper `0x828c90` → `0x828310`. The range factor contains `engage_last_hit_threshold`, whose default is 0, and the authored keys `last_hit_threshold` and `last_hit_distance` are not names the loader knows (no such string exists in the DLL), so they are ignored. Every live target therefore scores 0. | **SUPPORTED** (02.50; spec 2026.11.28-14.04; live-dead audit). Runtime: **UNKNOWN**. The 02.50 doc itself called this "the one claim most worth a runtime check"; none was found. |
| Order | priority descending (all 0), then squared distance ascending: **nearest first** | **SUPPORTED** |
| Final pick | slot 524 `0xd64670`: the first candidate in that order for which the LOS test (slot 518 `0xd532e0` → `0xd52fa0`) passes within R; otherwise the top candidate | **SUPPORTED** (02.50; 18.05) |
| LOS test | sphere sweep of radius 1.0 from eye + 24 × forward to the candidate's aim point, mask `0x1041`, collision group 3, ignoring the brain and the pawn; range capped by the 1600 u sight ranges | **SUPPORTED** (18.05; 18.09) |
| Switch | SetEnemy `0x618a10` whenever the pick differs. No hysteresis. | **SUPPORTED** |

The priority function's bonus terms (hero and human multipliers, last-hit bonus, focus spreading of −2b when another bot targets the same hero, +20b for objectives, recent-attacker memory) exist in code but cannot change the outcome while every score is 0. **SUPPORTED** (live-dead audit, pattern 1).

The 6868 baseline A run recorded 44 to 73 last hits per native bot (**DEMONSTRATED**, team-reported, `bot/logs/native-baseline-2026.11.26-00.10.18-final-comparison-report.json` as summarised in the 6868 call-graph report). The call-graph report took these counts as support for last-hit weighting. That reading is not justified: the same zero-factor gate was already flagged on 6868 (adversarial audit finding F3, `2026.11.25-23.58_effort_modern-game-decompilation/2026.11.26-00.19_review_native-static-map-adversarial-audit.md`), and nearest-first shooting of troopers also produces last hits.

### 6.3 Aiming

Aiming is execution code in the motor. Its input is the aim target, normally the current enemy, which is the brain's choice unless our code sets it.

| Element | Rule | Evidence |
|---|---|---|
| Aim target | `0x82d7a0`: usually the current enemy; on some schedules a soul orb (6868 `OrbTargetSubstitution` `0x7faa30`) | **SUPPORTED**; which schedules is not stated |
| Aim point | heroes: origin + f × (eye − origin) on z, f = 0.75, 0.5 when tiny, 0.25 when sliding; troopers and bosses with an aim attachment: the attachment; other NPCs: a blend of centre, origin and eye. **No velocity lead.** | **SUPPORTED** (02.50; 18.05; 18.33) |
| Pitch | moves toward the goal by at most `m_flTurnRate` (15) per update | **SUPPORTED** (6868 Ghidra `rva-0084c450.c`; 02.50) |
| Yaw | approaches the target's origin at 10 × turn rate × dt (`0x80e9f0`) | **SUPPORTED** (02.50). n4's review notes that the "150°/s" figure depends on separately mapped helper constants, not the export alone. |
| Wander | a random goal offset within ± `citadel_bot_brain_aim_inaccuracy` (default 0), redrawn only when the offset reaches the goal, approached at 0.01 | **SUPPORTED** (6868 Ghidra and n4 review) |
| Per-shot error | `0x82d050`, only on updates where Attack is set: amplitude `attack_enemies_inaccuracy` (easy 4, medium 3, hard 2.5, guided 2), ÷ 6 for non-players, × threat and distance scales; the same signed draw is added to pitch and yaw | **SUPPORTED** (6868 Ghidra `rva-008036d0.c` and n4 review; 02.50) |
| Deliberate misses | only against human heroes with no bot behind them: if `RandomFloat < attack_miss_chance`, up to four retries, widening each time the trace still hits | **SUPPORTED** |
| Ability aim | the aim update holds while `now − +0x1880 < m_flMinAbilityAimTime` (0.5 s) | **SUPPORTED** (02.50; constructor value from REFERENCE §12.2) |

Gaps: recoil and spread are weapon-side and were never read. n8's 11.03 inventory marks "final aim angle smoothing and recoil or spread path" as not decoded, while REFERENCE §8.2 calls the aim model decoded; both are n8's. The difference is that the tracking rules above are read, and anything downstream of the user command (weapon recoil, spread, server-side view handling) is not. Measured native yaw rates in baseline A had a p95 of 441 to 959°/s per bot, taken from quantized `EyeAngles` (**DEMONSTRATED**, team-reported, 6868 call-graph report). No study compares those rates with the static model.

### 6.4 Fire control and the combat action ladder

CombatDecision `0x854260` runs first in every `UpdateInputCommands`, before aim, so fire uses the previous update's angles. The first action that returns true wins the update: AbilityUse `0x853a40`, Parry `0x8551f0`, Melee `0x854ed0`, Reload `0x855cd0`, Roll `0x81f230`, then GunAttack `0x8558b0`, then other movement actions `0x855f80`. **SUPPORTED** (02.50; call order spot-checked).

The ladder is a decision layer inside the motor: each update it decides whether to cast, parry, melee, reload, roll or shoot. The gun gate also decides when to start and stop firing (reaction time, LOS hold, angle threshold). The button output (holding IN_ATTACK) is the execution piece. Under the design goal the decisions belong to our engine. Whether the gun gate and button output can be invoked without the ladder is **UNKNOWN** here.

| Element | Rule | Evidence |
|---|---|---|
| Gun gate | weapon present and not reloading, not disarmed, valid aim target; for a hero that just became the enemy, wait `citadel_bot_brain_enemy_reaction_time` (0.75 s); keep firing for `stop_shooting_los_time` (0.5 s) after the last clear LOS; fire only if dot(forward, direction) ≥ `aim_angle_attack` (0.9, about 25.8°) | **SUPPORTED** (6868 Ghidra gun export `rva-00830af0.c`; 02.50) |
| Output | hold IN_ATTACK (bit 1) in the held mask each tick the gate passes; add IN_ATTACK2 (`0x800`) when the target is beyond half the weapon range. No burst timer: rate of fire is the weapon's. | **SUPPORTED** |
| Reload | under 1% clip; under 100% with no enemy; with an enemy, under 50% and the enemy beyond 1200 u, or under 50% and the enemy gone for 0.5 s, or not shot for 0.75 s (`0x808180`, not decoded) | **SUPPORTED**; `reload_pct` has no reader here |
| Melee | tick-sliced by (tick + entity index) mod 30; light finish on a class-4 target in range when damage ≥ its HP; heavy within 300 u by chance, held 0.31 s | **SUPPORTED** (REFERENCE §9) |
| Parry | nearby melee-capable enemy heroes within 1.5 × melee range and a 25° or 30° angle; chance from profile fields | **SUPPORTED** in outline; marked CORE (helpers not decoded) |
| Roll after damage | recent damage ≥ 5% HP, `roll_after_damage`, 2 s since the last roll; chance 0.4 (× 1.6 when retreating). The combat site rolls when `rand > chance` read literally. | **SUPPORTED**; the comparison direction is flagged by n8 as needing a runtime check (**UNKNOWN**) |

Runtime: baseline A recorded 1,332 to 1,858 GunFired events and 11,470 to 21,136 damage dealt per native bot over 600 s on 6868 (**DEMONSTRATED**, team-reported). The observer captured no attack bits, so per-shot attribution to the gate above is **UNKNOWN**.

### 6.5 Movement and navigation

Items 1 and 2 are the brain: SelectSchedule decides the goal and the leg. Items 3 to 7 are execution code. As read, the execution is started and gated by the brain's schedule machinery: the path is requested by a schedule's first task, and the key derivation in item 3 runs only while the current task is a movement task. Whether the navigator and the key derivation can run for a goal our code supplies, without the brain selecting schedules, is **UNKNOWN** here; see [brain-off movement](D24_00a_brain-off-movement.md).

1. **Goal to path.** SelectSchedule writes the goal into `+0x1714`. The schedule's first task (`GET_PATH_TO_LOCATION`, `_TARGET` or `_ENEMY`) asks the navigator for a path; `WAIT_FOR_MOVEMENT` follows it. Paths are built at task start; a failed path fails the task and the schedule. No fixed re-path interval was found. **SUPPORTED** (04.16; 2026.11.30-07.00).
2. **Push-lane legs.** LaneGoal `0x81da20` takes the 2-D distance to the stand: beyond 1300 u the goal is a 1300 u leg toward it; from 250 u to 1300 u it is the stand; under 250 u there is no goal and the ladder falls to MOVE_WITHOUT_GOAL. **SUPPORTED** (REFERENCE §5.2 item 5).
3. **Keys from the path, every tick.** UpdateMovement `0x854810` runs only when the current task is one of nine movement tasks (`0x8411d0`). Direction comes from `0x82ab70`: toward the zipline node for the zipline task, the navigator's current path point (`+0xef8`) for path tasks, and a separate branch for MOVE_WITHOUT_GOAL. The flattened direction is projected on the view axes to give full-magnitude forward and side axes plus key bits Forward `0x8`, Back `0x10`, Left `0x200`, Right `0x400`. Movement does not turn the view; with a target, the bot strafes while looking at it. **SUPPORTED** (04.16; 07.00).
4. **Traversal.** On a path waypoint of nav type 1 (jump) or 3 (climb) above step height, the bot faces it and presses Mantle (bit 48). **Jump (`0x2`) is never pressed.** **SUPPORTED** (04.16). Runtime: stationary hops seen in runs 57 and 58 were attributed to this Mantle rule (**ASSUMED** link; the 04.16 doc states it, and no trace ties the hop to the native path).
5. **Stuck handling.** Inside the command builder: no horizontal progress beyond 32 u for 1.5 s (3 s airborne) triggers recovery, which probes four directions 400 u long and then either dashes forward (Forward + Innate1) or mantles, retrying every 0.3 s. After 30 s or more than 30 attempts, the pawn is teleported to a GameRules point (brain vtable slot 163). **SUPPORTED** (04.16; constructor constants).
6. **Navigator internals.** The navigator is the object at brain `+0xed0`; SetGoal (`0x697770`) creates a request object whose status getter is decoded. **The arrival test is not found**: the code that sets the request's completion word was not located, 2-D versus 3-D is undecided, and the tolerance base comes from a runtime table. The only decoded native radius is 48 u with no tolerance; VData `NavGoalTolerance` is 32 and the ConVar `citadel_bot_brain_move_goal_tolerance` default is 40. **SUPPORTED** for what is read; arrival semantics **UNKNOWN** (08.45, 08.52, 08.54 specs).
7. **Path search** itself (the nav mesh A* or equivalent) belongs to the CAI navigation layer and the nav mesh. It was never read. **UNKNOWN.**

Runtime facts about native movement:

1. Valve's bots walk lanes, reach towers and finish games: in run 100 (6880, 2x speed, our plugin inactive) they ended the game in 17:48 with the first Guardian down at 6:00 and the first Walker at 11:27, 7 team fights, 2.3 hero kills per team per minute, 17 to 19% of time near an enemy tower, and 9.0 heading reversals per bot per minute. **DEMONSTRATED**, team-reported (n9 analysis in `2026.11.27-20.12_helper_valve-only-baseline-findings.md`; run folder `bot/demos/run100-valve-only-baseline-6880-2x`). One run only.
2. When our code sends a MoveTo (which installs `SCHED_FORCED_GO`), Valve's brain, which was on, replaced it with its own schedule about 47 ms later in runs 170 and 172. This is the brain deciding over our order; the runs are post-directive, so the brain deciding for bots our code controlled is **DRIFT** under the 2026.11.30 ruling ([chapter 1, section 1.0](D26_01_system-architecture.md#10-valves-code-and-valves-brain)). **DEMONSTRATED**, team-reported (`2026.11.30-11.08_helper_rule-a-standing-and-control-runs-168-182.md`). The cause is a hypothesis: the goal sat above the nav mesh, the path task failed, and the ladder re-ran (2026.11.30-08.10 spec ranks this first and marks it unproven).

### 6.6 Ability execution

Valve's cast is split across both layers. The chooser (item 1) is a brain decision located in the motor. The schedule (item 2) is the brain's schedule machinery. The button write in `TASK_BOT_USE_ABILITY` is the execution piece, but as read it runs as a task of a brain schedule. A brain-off cast therefore needs that button write, or an analogue, invoked by our code; see [brain-off aim, fire, abilities and purchases](D25_00b_brain-off-aim-fire-abilities-purchases.md).

1. **Chooser** `0x853a40`, inside CombatDecision in the motor (P3). It runs only when nothing is pending, the `use_ability_cooldown` timer has elapsed (default 1 s; easy 10, medium 3, guided 20) and there is a live current enemy. For each ability in order it skips PREVENT_BOT_USAGE (behaviour bit 36), active abilities, training-only blocks and uncastable abilities, allows the ultimate only against a player enemy, and keeps the ability if 0.85 × its range exceeds the enemy distance (range = cast range, else half the projectile range, else 800). One candidate is chosen uniformly at random, written to `+0x1890`, and `+0x1898` is raised. **SUPPORTED** (spec 2026.11.28-13.12; REFERENCE §10).
2. **Schedule.** The raised flag interrupts the running schedule; rule 9 selects `SCHED_BOT_USE_ABILITY`. Its first task, `TASK_BOT_AIM_ABILITY`, is a 0.1 s timer with **no aiming in it**. The second, `TASK_BOT_USE_ABILITY` (`0x7d8bb0`), ORs the ability's input-button mask into `+0x1730` or `+0x1738`, copies the slot to `+0x1892`, stamps `+0x1880`, clears `+0x1890` and completes. The schedule does not wait for the cast, the cooldown or the animation. **SUPPORTED** (2026.11.30-09.19 spec, which corrects the 05.38 spec and REFERENCE's "aim, then cast").
3. **Infernus** (the only hero studied): Incendiary in window, Catalyst against heroes only, Flame Dash never (PREVENT_BOT_USAGE), Afterburn passive. **SUPPORTED** (13.12 spec).
4. Runtime: native bots entered USE_ABILITY 199 times in run 106. **DEMONSTRATED** (tally file). No run checked what was cast or where.

Gaps:

1. **Where the cast is aimed is UNKNOWN.** The schedule contains no aim; the aim update only holds the view for 0.5 s after a use. The plausible reading, that abilities fire along the normal aim at the current enemy, is an inference.
2. Other heroes' choosers are **contested**. REFERENCE §10 says there is no per-hero bot code; n8's 11.03 inventory marks "choosers for other heroes" as partly decoded. Neither cites a read of another hero.
3. `0x55d2e0`, `0x54b7f0` and `0x55d7b0`, the busy and castable tests, are not decoded.

### 6.7 Other mechanics

**Lanes and the Director.** The Director is the brain at team level (decisions). **SUPPORTED** throughout (specs 2026.11.28-13.38, 14.59, 20.13, 19.53; `ValveDirector.cs` comments) unless marked.

1. The **front** for each team and lane is geometric, not a trooper position. S is our outermost standing lane tower, else the base point. O is the first lane-path node at least the enemy tower's sight range beyond the enemy's outermost tower. With r = clamp(match minutes ÷ 8, 0, 1), the front moves from just behind S toward O over the 8-minute laning phase. It is then lifted 128 u and dropped to the ground by two 2000 u traces (`0xc66170` → `0xc65da0`, mask `0x3011`). The trace layer names behind `0x3011` are **UNKNOWN** (not in `server.dll`).
2. The bot's **stand** is the front pulled back toward our base by `safety_distance_behind_ally_creeps` (easy 5 m, medium 2 m, hard 0 m), plus a fresh uniform ±200 u side offset each call, passed through SafeSpot (1 to 3 random samples within 236 u, scored for danger).
3. **Flag F** ("pushed") selects the retreat threshold. **Its meaning is contested inside the team's own documents.** REFERENCE §5.1 says "we have a unit within 787 u of the enemy's lane front". n8's later 19.53 spec reads the query's type mask `0xc` as BOSS_FRIENDLY | BUILDING_FRIENDLY, so F means "one of our towers or bosses is within 787 u of the enemy's front". The replica carries both readings (`src/Utility/ValveReplica/ValveDirector.cs:142-166`). The later spec is the more specific read; neither has a runtime check.
4. **Objective planner** `0x817090`: defend_lane when F holds and the lane is outnumbered; attack_t1 when our side has no structures (which side `0x82a2f0` counts is **UNKNOWN**); further objectives 3 to 8 partly decoded. "Late game" uses `late_game_time_minutes` × 360 (18 → 108 minutes), which never fires; n8 reads the literal 360 as a Valve unit bug. **SUPPORTED** (literal read in three places).
5. **Lane assignment**: forced-lane ConVar, else training lane, else the lane manager `0x80bb00` (partly decoded), with a 40 s minimum between changes.

**Retreat.** A brain decision. ShouldRetreat `0x8075a0` is HP% < 20 when F is set, else < 15 (`low_health`, `low_health_pushed` constructor defaults; not authored on any difficulty). The chooser `0x81dc60` targets the team home point (`0xa1e8c0`, GameRules `+0x16b8`/`+0x16c4`): IDLE within 250 u, else RETREAT_WALK, upgraded to RETREAT_ZIPLINE when the zipline is usable, a node exists for the lane and the node projects onto the nav mesh within 10,000 u (`0x54de00`). There is no threat, enemy or ally term and no minimum hold. **SUPPORTED** (specs 2026.11.28-12.57, 2026.11.30-09.54). Runtime: on Valve's own team in runs 177 and 180, native RETREAT_WALK occurred only when the zipline was not usable, 56 of 56 and 12 of 12 times. **DEMONSTRATED**, team-reported (11.08 helper). Retreat-walk sidestep values are a data block that was not read (**UNKNOWN**, 2026.11.30-10.32 spec).

**Ziplines.** The mount, ride and detach mechanics below are execution; the choice to use a zipline is a brain schedule (section 3.5, rules 11 and 12). Mount by holding the Zipline key (bit 56) while facing the node chosen by the finder `0xc3f1b0` for the bot's lane and team; ride while modifier state 89 holds, attacking an enemy within about 1,181 u; there is no chosen dismount, the bot rides to the end; STOP_ZIPLINING (DEFEND_BASE only) presses Mantle. Any fresh Mantle or Zipline press while riding detaches. **SUPPORTED** (04.16; 13.47 and 2026.11.30 specs). n8 found **no zipline-specific loop stopper** (2026.11.30-10.29); whether Valve itself restarts RETREAT_WALK at think cadence when no node is found is **UNKNOWN** and has a stated test that has not been run.

**Defend base and idols.** DEFEND_BASE (`0x81c350`) counts threats within 2000 u (2-D) of our base with no visibility test, and admits k + 1 defenders for k threats, ranked by distance. The stand is 394 u from the nearest threat at a random angle. **SUPPORTED**. The census population is **contested**: REFERENCE §6.1 says "alive enemy units"; n8's later 18.07 spec (cited at `src/Utility/ValveReplica/ValveReplayHost.cs:94-97`) says enemy hero pawns only. Idols: RETRIEVE_IDOL follows a Director assignment (`0x872cb0`, care distance 4500 u); RETURN_IDOL goes to the nearest enabled return site. **SUPPORTED**.

**Shop.** The shop think decides what and when to buy (brain-layer decision); the `buyitem` command is the execution. The shop think `0x858a40` is gated by a spawned hero (pawn `+0x1370`) and a per-bot stagger; it picks one eligible item uniformly at random from type-5 items at or above a minimum tier, then decides whether to buy now. The purchase goes through `buyitem <name>` on the pawn's client-command path (`0x80f090`, BuyItem `0x809c40`). The sibling paths `0x859130` and `0x877d20` (read as in-order and guided purchasing) are not decoded. **SUPPORTED** for the outline (specs 2026.11.28-13.04, 17.04). Item-choice data (`purchase_upgrades_in_order`, `purchase_random_upgrades`) is DATA. Runtime native purchasing was not examined in the files read for this chapter (**UNKNOWN**).

**Soul orbs.** Profile fields exist (`attempt_orb_start_time` 180, `attempt_orb_range` 35, deny and secure percentages) and the bot object holds an orb target `+0x4af8` written by `0x823a00`. Their consumers are not decoded (DATA). **SUPPORTED** for the fields only.

**Not studied at all:** jungle camps, mantle and dash use beyond the REEVALUATE side effect, and hero-specific behaviour other than Infernus. **UNKNOWN.**

## 7. What is the bot's own code and what the engine provides

The column "Brain or execution" classifies the bot-layer part of each row. It is this chapter's reading of sections 3 to 6, not a separate decode.

| Capability | Inside the bot code (`server.dll` bot layer) | Brain or execution (bot-layer part) | Provided by other systems | Evidence of the boundary |
|---|---|---|---|---|
| Think scheduling | bot tick `0x856d10`; brain overrides (SelectSchedule, updater, task handlers) | Brain (overrides); the bot tick hosts the motor | engine entity think and simulation order; CAI think dispatch (6868 `5e0ce0`, `609ff0`) | **SUPPORTED**; the engine order is **UNKNOWN** |
| Conditions, schedules, tasks | the bot's 19-rule ladder, bot schedules, bot tasks, bot conditions | Brain; some tasks start execution (path requests, the cast button write) | the CAI scheduler, condition bitsets, validity test, task dispatcher, generic schedules (FORCED_GO, FAIL) and generic tasks (WAIT, WAIT_FOR_MOVEMENT) | **SUPPORTED** (6868 call graph; 2026.11.30 specs) |
| Perception | target priority, pick, enemy validity override | Brain (enemy choice) | CAI senses and enemy memory; the unit query system (`0xc6a620`); modifier states (`HasModifierState` `0xe3cbc0`); team vision (not used as read) | **SUPPORTED** |
| Line of sight and ground | which traces to run and with what mask | Execution support for both layers | the physics world shape trace (`0x1ca9800`/`0x1ca9830`), trace filters, collision layers | **SUPPORTED**; layer meanings **UNKNOWN** |
| Navigation | goal choice, leg length, key derivation, stuck evaluator and recovery | Goal choice and leg length: brain. Key derivation, stuck evaluator and recovery: execution | the CAI navigator and the nav mesh: path search, waypoint types, nearest-nav query (`0x54de00`, `0x26cc640`), arrival status | **SUPPORTED** for the split; navigator internals **UNKNOWN** |
| Aim and fire | aim point, tracking, error, gun and reload gates | Aim point, tracking, error: execution. Gun and reload gates: decisions inside the motor | weapon simulation, recoil, spread, projectile and hit resolution after the user command | **SUPPORTED** for the split |
| Movement physics | only axes and buttons | Execution | pawn movement, mantle, dash, zipline ability and attach states | **SUPPORTED** |
| Abilities | choice, timing, button mask | Choice and timing: brain-layer decisions (chooser in the motor, USE_ABILITY schedule). Button mask: execution | the ability system: cooldowns, castability (`0x55d7b0`), targeting type (vfunc `+0x950`), execution | **SUPPORTED** |
| Economy | when to buy and what | Brain-layer decision; the `buyitem` command is the execution route | the shop, `buyitem` command handling, soul economy; the passive gold assist is bot code | **SUPPORTED** |
| Game state | Director planning | Brain (team level) | GameRules (state, IsBotMatch, base and home points, match clock), entity system (handles, health `+0x2d0`, alive vfunc `+0x530`) | **SUPPORTED** |
| Data | the bot reads VData and ConVars | Both | KV3 VData loader (`bot_difficulty.vdata`, `npc_units.vdata`, `abilities.vdata`), ConVar system, engine RNG | **SUPPORTED** |
| Output | the user command built in `+0x1724`..`+0x17b0` | Execution | the controller's ProcessUsercmds path (6868 `1bc7be0`, hooked by Deadworks) | **SUPPORTED** (6868 signature match; the 6882 post call `0x1beafa0` spot-checked) |

The input path matters for interop, which [03_interfaces-and-interop.md](D28_03_interfaces-and-interop.md) covers: Valve's bot submits through the same native command entry that Deadworks hooks, and gate `0x841270` lets an external command provider (bot `+0x4be0`, setter `0x865df0`) replace the whole motor. **SUPPORTED** (07.00 spec; 6868 call graph). Replacing the motor would remove the motor's decisions and its execution code together; whether the brain's think (P2) still runs in that state is **UNKNOWN** here.

## 8. How the replica uses this reading

The replica re-describes the decode in C# without calling native code. It is our code reproducing the brain's decisions, which the 2026.11.28 replica directive required ([chapter 1, section 1.0](D26_01_system-architecture.md#10-valves-code-and-valves-brain)); after that directive, Valve's brain itself is permitted only as the benchmark the replica is compared against. For each element the replica comments cite n8's spec and the 6882 address: ladder `src/Utility/ValveReplica/ValveScheduleLadder.cs:2`, schedules and interrupts `ValveSchedules.cs:2-80`, targeting `ValveTargeting.cs:3`, aim `ValveAim.cs:3`, gun `ValveGun.cs:3`, retreat `ValveRetreat.cs:2`, Director `ValveDirector.cs:18-177`, abilities and shop `ValveShopAndAbilities.cs:2`, zipline tasks `ValveZiplineTasks.cs:4-111`, native fields `ValveNativeFields.cs:7-46`. Those are the team's readings. The feature matrix counts 1,865 passing offline test cases on the run-183 build (`2026.11.30-11.09_helper_feature-matrix-valve-bot-vs-replica.md`, item 4; not rerun here). The team's own identity test, rule (A), has not been met: scored runs 154 to 161 produced 0 valid rows (all rows "bar not evaluable"). **DEMONSTRATED**, team-reported (11.08 helper). So no replica element has yet been shown to match Valve at runtime. Details are in [05_replica-side-by-side.md](D30_05_replica-side-by-side.md) and [07_status-and-evidence.md](D32_07_status-and-evidence.md).

Places where the replica's encoding differs from the latest artifact:

1. Interrupt lists lack `0x183769d04` on the zipline schedules and the two generic ids on ATTACK_ENEMY (`ValveSchedules.cs:67-80`; section 3.4).
2. `ValveScheduleLadder.cs:12` still comments game state 6 as "post-game, inferred"; n8 corrected it to pre-game wait (REFERENCE §3, corrected 18:18).
3. `ValveSchedules.cs:4` cites the bot schedule loader as `0x832360`. That is its 6872 address; on 6882 it is `0x832d00`. Not an error, but the build is not stated.
4. `ValveShadow.cs:70` and the re-find spec call brain vtable `+0x1058` a "relationship" or "hostile" test; the 02.50 doc and REFERENCE §6.2 identify the same slot (523) as the priority wrapper `0x828c90`.

## 9. Runtime evidence about Valve's bot

| Run | Build | What was observed | Source | Limits | Era and brain use (2026.11.30 ruling) |
|---|---|---|---|---|---|
| Baseline A `native-baseline-2026.11.26-00.10.18` | 6868 | 6 Easy Infernus native bots, 600 s: movement across lanes; GunFired 1,332 to 1,858 per bot; damage 11,470 to 21,136; last hits 44 to 73; yaw p95 441 to 959°/s | `bot/logs/native-baseline-2026.11.26-00.10.18-final-comparison-report.json` via the 6868 call-graph report | no schedule, task or attack-bit capture; capture incomplete (10 sequence gaps) | Pre-directive; pure-Valve baseline |
| Run 100 | 6880, 2x | Valve-only game outcomes (section 6.5) | `2026.11.27-20.12_helper_valve-only-baseline-findings.md` | one run; n9's analysis, not recomputed | Pre-directive; pure-Valve game |
| Run 106 | 6882 | native schedule names and counts; ATTACK_ENEMY 0, DEFEND_OBJECTIVE 0 | `2026.11.25-23.37_effort_native-bot-reuse/evidence/n7-brain-off-checklist/run106-native-schedule-tally.txt` (spot-checked) | 66% of rows were our FORCED_GO overlay; hybrid run | Pre-directive; hybrid (brain on with our overlay), not judged |
| Run 176 | 6883 | bot `+0x4990` read equals Valve's working lane, 2,276 of 2,276 | 11.08 helper | confirms our read path, not a decode | Post-directive; configuration not stated in this chapter (**UNKNOWN** here; see [chapter 7](D32_07_status-and-evidence.md)) |
| Runs 170, 172 | 6883 | native overwrites our MoveTo after about 47 ms | 11.08 helper | cause not proven | Post-directive; brain on and overriding our `MoveTo` for bots our code controlled: **DRIFT** |
| Runs 177, 180 | 6883 | Valve team: RETREAT_WALK only when zipline not usable (56/56, 12/12) | 11.08 helper | team-reported | Post-directive; observation of Valve's own team. Configuration of our side not stated here (**UNKNOWN** here; see [chapter 7](D32_07_status-and-evidence.md)) |
| Run 157 | 6883 | `COND_SEE_ENEMY` bit agreement on 23,133 rows | feature matrix row 3.1 | agreement of one bit, not of the enemy choice | Post-directive; configuration not stated in this chapter (**UNKNOWN** here) |
| Runs 154 to 161 | 6883 | rule (A) not evaluable on any row | 11.08 helper | no identity result exists | Post-directive; scoring under the acceptance bar (rule A) is a benchmark use; the configuration of each run is not stated here |

Run 141 is named in REFERENCE §0 as the "reference run" for runtime agreement. No result from run 141 was found in the files read for this chapter.

## 10. Contradictions and corrections found

1. **Interrupt lists.** The replica and n8's 13:29 table give the zipline schedules only REEVALUATE. The 6882 loader listing also passes `0x183769d04` for USE_ZIPLINE_FROM_BASE, ZIPLINING and RETREAT_ZIPLINE, and two generic ids for ATTACK_ENEMY. Spot-checked in `_scratch/valve-replica/work/Loader-832d00.asm` lines 110-122, 253-263, 287-297 and 352-362. n8's 2026.11.30-10.00 spec already reports the zipline case.
2. **Flag F.** REFERENCE §5.1 and the replica's `F` method read "our unit near the enemy front"; n8's 19.53 spec reads "our tower or boss near the enemy front". Both are in the code.
3. **DEFEND_BASE census.** "Alive enemy units" (REFERENCE §6.1) against "enemy hero pawns only" (18.07 spec).
4. **USE_ABILITY.** REFERENCE §3 and §10 describe "aim, then cast"; the 09.19 spec shows the "aim" task is a 0.1 s timer with no aiming.
5. **Condition lifetime.** The 09.56 spec (rebuilt every think) is withdrawn by n8 in 10.00 and 10.30.
6. **Last-hit evidence.** The 6868 call-graph report treats baseline A last-hit counts as support for last-hit weighting; the gate reads as dead (section 6.2).
7. **Who decompiled.** The short account of this work is that the decompiler instance, n8, ran Ghidra on three functions. The artifacts show n4 ran Ghidra, first on 3 functions and then on 70, all on 6868. n8's work, including the entire 6882 and 6883 brain decode, is objdump-based.
8. **6883 equivalence.** The mail says all 59 functions are SAME; the saved comparison shows 56 SAME and 3 UNRESOLVED.
9. **Aim decoded or not.** REFERENCE §8.2 "DECODED" against the 11.03 inventory "final aim smoothing and recoil not decoded" (section 6.3).
10. **Other heroes' abilities.** "No per-hero bot code" (REFERENCE §10) against "partly decoded" (11.03 inventory).
11. **Navigator class.** The 6868 RTTI names `CAI_CitadelPlayerBotNavigator`, but no document ties it to the navigator object at brain `+0xed0`.
12. **Brain or VData offsets.** REFERENCE §12.2 lists `+0xc78` to `+0xcbc` (stuck constants, 1300, 250, 0.5, 1200, 2000) as brain offsets. The 02.50 doc and the 18.07 spec read `+0xcb4` and `+0xcbc` through the VData pointer, and the brain's own `+0xc7c` and `+0xca0` to `+0xcc0` are schema condition sets. The VData reading is the consistent one.

## 11. Gaps

Each item below is **UNKNOWN** unless stated.

**Think loop and scheduler**

1. The engine order of P1, P2 and P3 within a frame, and the brain's think rate.
2. Membership of conditions in the per-class masks `+0x80`, `+0xa4`, `+0x17c`, so which conditions persist across thinks.
3. The names of condition ids `0x183bfef18`, `0x183bfef1c` (added to every interrupt mask), `0x183769d04` and `0x183769d1c`.
4. The `TASK_WAIT` duration in SCHED_BOT_IDLE.
5. What ends `SCHED_FORCED_GO` within about 47 ms (hypothesis only).
6. Whether the second task of a schedule starts in the same think as the first completes.

**Perception and targeting**

1. Runtime confirmation that every target priority is 0 and target choice is nearest-first.
2. Runtime confirmation that acquisition ignores walls within 1600 u.
3. The `los_check_interval` consumer.

**Aim and fire**

1. Weapon recoil and spread, and any view processing after the user command.
2. The roll comparison direction at the combat site.
3. `0x808180` (not-shot helper) and `0x841040` (a threat-scale predicate).

**Movement**

1. The navigator's arrival test, its radius and its dimensionality.
2. The path search and any re-path cadence.
3. The recovery probe's scoring and the identity of Innate1 (read as dash).
4. The consumers of the jump and climb nav parameters.

**Abilities**

1. Where the cast is aimed.
2. Choosers for heroes other than Infernus.
3. The busy and castable tests.
4. Runtime evidence of what native bots cast.

**Other mechanics**

1. Lane manager objectives 5 to 8.
2. Which side the structure count `0x82a2f0` counts.
3. Zipline value writer `0x84f620`.
4. Retreat sidestep values.
5. The item buy-now flag at item `+0x78`.
6. The in-order and guided shop paths.
7. Soul-orb consumers.
8. Jungle camps, mantle and dash tech.
9. Collision-layer meanings of masks `0x3011` and `0x1041`.

**Evidence**

1. No decompiler output exists for 6882 or 6883.
2. No runtime study measured Valve's re-selection cadence, ability casts, aim error or assists.
3. Run 141's reference results were not found.
4. Build 6890, now installed, has not been read; n8 estimates about 45 constants to re-find (`_scratch/valve-replica/spec/2026.11.30-10.51_spec_native-offsets-refind-methods-for-new-build.md`).

## Questions for the brain-off chapter

1. Does the motor (P3: aim tracking, movement keys, gun output) run when native AI is off, or does the IsBotMatch gate or the brain's state stop it? **UNKNOWN**.
2. Can the navigator at brain `+0xed0` accept a goal and produce path points (`+0xef8`) without a brain schedule task requesting the path? **UNKNOWN**.
3. Can the key derivation `0x854810` run for a goal our code supplies, given that it is gated on the current task being one of nine movement tasks (`0x8411d0`)? **UNKNOWN**.
4. Can the gun gate and button output (`0x8558b0`) be used without the combat action ladder deciding? **UNKNOWN**.
5. Can the cast button write of `TASK_BOT_USE_ABILITY` (`0x7d8bb0`) be reproduced or invoked by our code outside the USE_ABILITY schedule? **UNKNOWN**.
6. Can the `buyitem <name>` client-command path be issued by our code for a bot with the brain off? **UNKNOWN** in this chapter.
7. With the external command provider at gate `0x841270` installed, does the brain's think still run and decide? **UNKNOWN**.
8. Turning the brain off through IsBotMatch would, as read, also stop the Director and the native assists. Is there a brain-off route that keeps IsBotMatch true? **UNKNOWN**.
