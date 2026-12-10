**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-12.41
**Updated:** 2026.11.30-12.41
**Purpose:** Tabulate every native function, address, class, vtable, field offset, condition, ConVar, string and constant of Valve's bot that the team has identified, with build, meaning, how it was established, source artifact and confidence.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: docs agent B for n1
RM.prov.grounding: tier2 6868 RTTI json, pe-map and static maps; n4 Ghidra node index (6868); n8 remap files map-6868-to-6882.json, map-move-*.json, map-rope-*.json, pairs-6883.json, bodycmp-6883.txt, botcv-6882.txt; n8 replica specs, REFERENCE.md and work dumps; 6872 schedule classification; frozen source 3f7f431 (src/Utility/ValveReplica); first-party spot checks noted per row
```

# Native symbol map: Valve's Deadlock bot

This is the reference table behind [../chapters/02_valve-native-bot.md](../chapters/D27_02_valve-native-bot.md). It lists what the team has identified in `server.dll` and the data files. The chapter explains how the pieces fit; this file only says what each symbol is, where it was found, and how much to trust the label.

## How to read the tables

**Addresses** are RVAs (offset from the module base; preferred base `0x180000000`). Where a listing printed a full virtual address, the base has been subtracted. **They are build-specific**: never use them as constants against another build. Our code resolves native locations by pattern or schema name, not by these numbers.

**Build column.** "6882" means read on 6882. On 6883, 56 of 59 key functions compared SAME at the same RVA (`bodycmp-6883.txt`), so a 6882 address is also the 6883 address unless a separate 6883 value is given. The rows marked "6883" were read only on the 6883 copy (the 2026.11.30 specs); n8 states 6882 was not re-read for them. "6868" rows come from the first static maps and the Ghidra exports and do not carry over.

**How established.**

| Code | Meaning |
|---|---|
| RTTI | MSVC runtime type information and vtable recovery by the tier2 PE reader |
| STR | anchored by a string in the binary (Valve profiling scope, schedule or task name, ConVar name) |
| SCH | a schema field name and offset from the game's schema |
| OBJ | n8 objdump read of the listing, described in prose |
| GH | n4 bounded Ghidra export, bytes matched to the DLL |
| MAP | remapped from an older build by masked instruction prefix (single hit) |
| CMP | whole-body comparison 6882 to 6883 |
| RT | value read at runtime through a native pointer by our observer |
| VD | authored VData or ConVar default |

**Evidence tag**, as in chapter 2: **D** DEMONSTRATED (runtime), **S** SUPPORTED (static artifact or unit-tested replica), **A** ASSUMED (asserted, artifact not found), **U** UNKNOWN.

**Confidence in the label** (what the symbol is, not whether our code uses it correctly):

| Level | Meaning |
|---|---|
| **H** | spot-checked in the raw listing for this document, or anchored by Valve's own string or schema name, or byte-verified by Ghidra, or read at runtime with a plausible value |
| **M** | a named static read with the listing on disk, not re-checked here |
| **L** | the label is an inference, the team's documents disagree, or no listing was found |

**Artifact keys.** Paths are relative to the project root.

| Key | Path |
|---|---|
| T2 | `2026.11.25-23.40_effort_native-bot-study/tier2-decompilation/` |
| NBR | `2026.11.25-23.37_effort_native-bot-reuse/` |
| A82 | `NBR/binary/bot-targeting-6882-n8/asm/` (one listing per function) |
| MAP | `NBR/binary/bot-targeting-6882-n8/map-6868-to-6882.json`, `map-move-*.json`, `map-rope-6877-to-6882.json` |
| P83 | `NBR/binary/bot-targeting-6882-n8/pairs-6883.json`, `bodycmp-6883.txt` |
| CG | `NBR/binary/2026.11.26-00.33_research_native-bot-call-graph.md`, `NBR/binary/callgraph/` |
| ENQ | `NBR/binary/2026.11.26-00.12_research_enemy-acquisition-retention-observables.md` |
| GH | `2026.11.25-23.58_effort_modern-game-decompilation/analysis/2026.11.26-00.38.05-native-call-graph/` |
| TAF | `NBR/2026.11.28-02.50_research_valve-bot-targeting-aim-fire-6882.md` |
| MZ | `NBR/2026.11.28-04.16_research_valve-movement-zipline-aim-fire-6882.md` |
| SC72 | `NBR/binary/schedule-classification-6872-n8/` |
| REF | `_scratch/valve-replica/REFERENCE.md` |
| SP | `_scratch/valve-replica/spec/` (cited by date-time and theme, for example SP 11.30-10.00 interrupt test) |
| W | `_scratch/valve-replica/work/` (listings named `<label>-<rva>.asm`) |
| TV | `NBR/2026.11.27-18.56_research_team-vision-map-wide-6880.md` |
| M83 | `_scratch/n8-mail-6883.md` |
| VNF | `src/Utility/ValveReplica/ValveNativeFields.cs` in the frozen source `2026.11.30-12.20_effort_bot-system-docs/.super/source-3f7f431/` |

## 1. Classes, RTTI and vtables

| Name | Type descriptor / locator | Primary vtable | Build | Meaning | How | Source | Conf. |
|---|---|---|---|---|---|---|---|
| `CCitadelPlayerBotNPCBrain` | TD `0x3947948`, COL `0x32525f0` | `0x2b52970`, 553 slots; secondary tables at object `+0xbb0`, `+0x1130`, `+0x1138`, `+0x1140` (tables `0x2b53ac0`, `0x2b53ad0`, `0x2b53ae0`, `0x2b53af8`) | 6868 | bot brain NPC; overrides 44 inherited slots, adds slots 550-552 | RTTI | T2 `2026.11.25-23.50_research_native-brain-static-map-v2.md`, `verification.json` | H |
| `CCitadelPlayerBotNPCBrain` | | `0x2b79ae0`, 554 slots | 6882 | same class | RTTI, OBJ | TAF | M |
| `CAI_CitadelPlayerBotMotor` | TD `0x3947a90`, COL `0x3252c00` | `0x2b52878`, 30 slots | 6868 | motor; slot 27 `0x7e3ea0` returns true, slot 28 `0x8218b0` movement-plan dispatch (helpers `0x821af0`, `0x821f00`, `0x821c80`), slot 29 `0x857c80` no-op | RTTI, OBJ | T2 v2 map | H (class), M (slots) |
| `CAI_BaseNPC` | TD `0x38c4520`, COL `0x32404c0` | `0x2b02548`, 501 slots | 6868 | Source CAI base | RTTI | T2 v2 map | H |
| `CCitadelPlayerBotNPCBrainVData` | TD `0x3947a20`, COL `0x3252ab0` | `0x2b52708`, 6 slots | 6868 | brain VData class (`npc_player_bot_brain`) | RTTI | T2 v2 map | H |
| `CAI_CitadelNPC` | TD `0x38c1648`, COL `0x3279da0` | `0x2c22be8`, 550 entries | 6868 | Citadel NPC base | RTTI | T2 `CAI_CitadelNPC-rtti.json` (decimal VAs converted) | H |
| `CAI_CitadelPlayerBotNavigator` | TD `0x3947a58`, COL `0x3252b48` | `0x2b52740`, 23 entries (first `0x83e480`) | 6868 | bot navigator class; methods not identified; link to brain `+0xed0` not shown | RTTI | T2 `CAI_CitadelPlayerBotNavigator-rtti.json` | H (class), U (role) |
| `CCitadelPlayerBot` | TD `0x3946d38`, COL `0x3250550` | `0x2b52650`, 3 entries (`0x7d8ac0`, `0x7fb130`, `0x83e510`) | 6868 | bot object | RTTI | T2 `CCitadelPlayerBot-rtti.json` | H |
| `CAI_CitadelSenses` | | `0x2c240e0` | 6868 | senses; built by inherited factory slot 361 `0xd2f3f0` | RTTI, OBJ | ENQ | M |
| `CAI_CitadelEnemyServices` | not recorded | not recorded | 6882 | enemy memory at brain `+0xd40` | STR, OBJ | SP 11.28-18.02 enemy memory layout | M |
| `CBotDifficultyDefinition` | data class | none | all | difficulty profile | SCH | `2026.11.25-23.40_effort_native-bot-study/tier1-api-research/evidence/CBotDifficultyDefinition.h` | H |
| navigator object at brain `+0xed0` | | `0x2c4fb90`; subobject `+0x48` vtable `0x2c4fc50` | 6883 | created by brain vfunc `+0xb78` = `0xd4b200`, size `0x9c0`; class name not resolved | OBJ | SP 11.30-08.54 request status getter | M |
| navigator request object | | `0x2b3e9e8` | 6883 | made by `0x680aa0`, ctor `0x6a4cf0`, size `0x3e8` | OBJ | SP 11.30-08.54 | M |
| Bot Director | | global at `0x183c9a590` (VA, `.data`) | 6882 | team-level planner singleton; per-team tables at `+0xa0` / `+0xf0` | OBJ | REF §1, §5.2 | M |

## 2. Functions

Columns: name (team label unless Valve's own string is cited), RVA on 6882 (and 6883 if different), RVA on 6868 where mapped, meaning, how established, source, confidence.

### 2.1 Think, scheduler and conditions

| Name | 6882 / 6883 | 6868 | Meaning | How | Source | Conf. |
|---|---|---|---|---|---|---|
| bot tick (`CCitadelPlayerBot::PhysicsSimulate` per Deadworks and the 6868 profile string) | `0x856d10` | `0x831f50` | per-pawn bot tick; tests gate, runs `UpdateInputCommands` | STR (6868), OBJ, CMP | SP 11.28-19.10, 11.30-07.00; P83 `BotTick` SAME; GH node index | H |
| pawn simulation entry | `0x858330` (pawn vtable `+0xb70`) | | calls the bot tick | OBJ | SP 11.28-19.10 | M |
| `UpdateInputCommands` | `0x848440` | `0x822580` (6868 function holds both `CCitadelPlayerBotNPCBrain::NPCBrainThink` and `::UpdateInputCommands` profiling scopes) | motor: combat, aim, movement, nav bookkeeping, build, post, reset | STR (6868), MAP, OBJ, CMP | MAP; A82 `UpdateInputCommands-848440.asm` (call order spot-checked) | H |
| gate ("brain disabled") | `0x841270` | | true makes SelectSchedule return IDLE and skips the motor in favour of command providers | OBJ, CMP | SP 11.28-18.14 ladder gate; SP 11.30-07.00; A82 `SimpleGate-841270.asm` | M |
| command providers | `0x824e40`, `0x845c30`, `0x766650`, `0x8585b0`; setter `0x865df0` | | alternative usercmd sources when the gate is true | OBJ | SP 11.30-07.00 | M |
| PerformNPCThink (`CAI_BaseNPC::PerformNPCThink` profile string) | not mapped | `0x609ff0` | CAI think entry | STR, GH | CG; GH node index | H |
| scheduled NPC callback | not mapped | `0x5e0ce0` | iterates NPC handles, calls PerformNPCThink | GH | CG | M |
| NPC AI pass | not mapped | `0x611370` | gather then MaintainSchedule | GH | CG | M |
| brain think (conditions refresh) | `0x60fa60` (6883) | | merges `+0xca0` into `m_Conditions`, gathers, runs updater | OBJ | SP 11.30-09.56, 10.29, 10.30 | M |
| condition updater = GatherConditions | `0x8256c0` (brain vtable `+0xc00`) | `0x609830` generic gather; `0x7fc6e0` brain override; `0xd33610` Citadel gather | sets bot conditions each think | OBJ, GH, CMP | SP 11.28-13.29; P83 SAME; W `R2-8256c0.asm` | M |
| ClearConditions | `0x5e8a90` (brain vtable `+0xd38`) (6883) | | `c58 &= ~classMask[+0x17c]` | OBJ | SP 11.30-10.00 | M |
| set-difference helper | `0x5e0900` → `0x5cc600` (6883) | | `dst = a AND NOT b` | OBJ | SP 11.30-10.00 | M |
| ResetConditionsForNewSchedule | `0x615eb0` (6883) | | clears class mask `+0x80` bits, zeroes `+0xca0` | OBJ | SP 11.30-10.00, 10.01 | M |
| SetCondition | `0x618420` (6883) | | writes a condition bit | OBJ | SP 11.30-10.01 | M |
| HasCondition | `0x5fa6b0` (6883) | | tests a condition bit | OBJ | SP 11.30-08.10 | M |
| condition id registrar | `0x5dfb90` | | id = (class index << 16) or (base + symbol index) | OBJ | SP 11.28-17.51 | M |
| late condition registrar | `0x7fa800` (6883) | | appends a condition entry (used for COND_ZIPLINE_USABLE) | OBJ | SP 11.30-10.29 | M |
| scheduler maintain | `0x6f97d0` (6883) | `0x6f35a0` MaintainSchedule | per-think schedule maintenance | OBJ, GH | SP 11.30-08.10, 10.29; GH | M |
| validity / interrupt test | `0x5feb80` (6883); only caller `0x6f9989` | | reloads interrupt mask, ANDs with `m_Conditions`. 11.30-08.10 calls the same address "CollectConditions" | OBJ | SP 11.30-10.00 vs 08.10 | L (label disagreement) |
| GetNewSchedule | `0x5f8f00` (6883) | `0x5f2cd0` | calls SelectSchedule unless vfunc `+0xca0` is true | OBJ, GH | SP 11.30-08.10; GH | M |
| SelectSchedule | `0x864390` (brain vtable `+0xc48`) | `0x83f970` (brain slot 393) | 19-rule first-match ladder | OBJ, MAP (6875 `0x863b90`), CMP | W `Select-864390.asm` (order spot-checked); SP 11.28-12.57; P83 SAME | H |
| start / install schedule | `0x6f57f0` (6883) | `0x6ef5c0` | installs the chosen schedule | OBJ, GH | SP 11.30-08.10 | M |
| GetScheduleOfType | not mapped | `0x6edc90` | class schedule resolver | GH | CG | M |
| SetSchedule (scheduler) | not mapped | `0x6f6eb0` | direct schedule install (Deadworks `brain.SetSchedule`) | GH | CG | M |
| bot schedule loader | `0x832d00` | `0x80acb0`; `0x832360` on 6872; `0x832500` on 6875 | registers `SCHED_BOT_*` with task and interrupt lists | STR, OBJ, MAP, CMP | W `Loader-832d00.asm` (spot-checked); SC72 | H |
| generic schedule loader | not mapped | `0x6e3360` (6872) | registers FAIL, FORCED_GO and others | OBJ | SC72 `006e3360-base-schedule-loader.asm` | M |
| task dispatcher | not mapped | `0x60a330` | finds handler by task name, calls with phase 0, 1 or 2 | GH | CG | M |
| task start helper | not mapped | `0x6ee210` | starts a task (phase 0) | GH | CG | M |
| task map builder | `0x85c190`–`0x85c216` region (6883 registrar) | `0x836df0` (brain slot 398); `0x8040f0` map getter (slot 396) | binds bot task names to handlers | OBJ, GH | CG; SP 11.30-09.19 | M |
| TaskComplete | `0x61c0c0` (6883) | | marks the current task complete | OBJ | SP 11.30-05.38, 09.19 | M |
| task timer start / test | `0x61a330` / `0x5ff4a0` with compare `0x257500` (6883) | | `TASK_WAIT`-style deadline at brain `+0xf74` | OBJ | SP 11.30-09.19 | M |
| path result to TaskFail | callsite `0x6112c4` (6883) | | path result 2 fails the task with code 8 | OBJ | SP 11.30-08.10 | M |
| generic `TASK_WAIT_FOR_MOVEMENT` handler | not mapped | `0x5c43a0` | inherited wait-for-movement task | GH | CG | M |
| class schedule translation | not mapped | `0x5f7340` | translates schedule symbol per class | GH | GH node index | M |

### 2.2 Ladder predicates and lane planning

| Name | 6882 / 6883 | Meaning | How | Source | Conf. |
|---|---|---|---|---|---|
| lane pre-pass | `0x865b30` | ladder step 6: assigns lane and objective | OBJ, CMP | SP 11.28-13.38; P83 `PrePassLanes` SAME | M |
| RetreatChooser | `0x81dc60` | IDLE, RETREAT_WALK or RETREAT_ZIPLINE | OBJ, CMP | SP 11.28-12.57 retreat; W `RetreatA-81dc60.asm` | M |
| ShouldRetreat (gate A) | `0x8075a0` | HP% below 20 or 15 (flag F) | OBJ, CMP | SP 11.28-12.57; W `RetreatPred-8075a0.asm` | M |
| HP percent helper | `0x7a30f0` | 100 × health / max, used at rules 7 and 8 | OBJ | W `Val90-7a30f0.asm`; called from `Select-864390.asm` | M |
| DefendBase | `0x81c350` | DEFEND_BASE predicate and stand | OBJ, CMP | SP 11.28-13.02, 18.07 | M |
| player-slot iterator | `0x7d3a70` | DEFEND_BASE census walks player slots | OBJ | SP 11.28-18.07 (cited `ValveReplayHost.cs:95`) | M |
| ZipFromBase | `0x81e3f0` | USE_ZIPLINE_FROM_BASE predicate | OBJ, CMP | SP 11.28-18.19, 19.34 | M |
| ReturnIdol | `0x81e200` | RETURN_IDOL predicate | OBJ, CMP | SP 11.28-13.02 | M |
| Takeover | `0x81bd40` | TAKEOVER_SUPPORT_ALLY predicate | OBJ, CMP | SP 11.28-18.53 | M |
| AttackGate | `0x81bad0` | ATTACK_ENEMY predicate (dead on 6882) | OBJ, CMP | SP 11.28-13.02, live-dead audit | M |
| RetrieveIdol | `0x81df20` | RETRIEVE_IDOL predicate | OBJ, CMP | SP 11.28-13.02 | M |
| LaneGoal | `0x81da20` | PUSH_LANE goal: 1300 u legs, 250 u arrival | OBJ, CMP | SP 11.28-12.59 | M |
| StandPoint | `0x829e20` | front + random side offset ±200 u | OBJ, CMP | SP 11.28-12.59 | M |
| LaneFront (bot) | `0x826a20` | front pulled back by the safety distance | OBJ, CMP | SP 11.28-12.59 | M |
| SafeSpot | `0x823360` | 1-3 random samples scored for danger | OBJ, CMP | SP 11.28-19.51 | M |
| SafeSpot threat sampler | `0x80b9e0` | unit queries Q1 / Q2 | OBJ | SP 11.28-19.51, 19.53 | M |
| SafeSpot safety test | `0x80aff0`; front-missing fallback `0x80b240` | danger score | OBJ | SP 11.28-19.51; 20.31 index | M |
| AttackPosition | `0x827aa0` | ATTACK_ENEMY stand (dormant) | OBJ, CMP | SP 11.28-13.03 | M |
| UnderFire ("threatened") | `0x807b30` | recent damage > 0.1 × HP or remembered damage test | OBJ, CMP | SP 11.28-13.03; TAF | M |
| tower-range helper | `0x82dc40` | not decoded | OBJ | REF §6.3 | L |
| engage-radius conversion | `0x807b30` neighbourhood and `0x3d75e0` | metres to units (÷ 0.0254) | OBJ | SP 11.28-19.43; 11.30-06.24 | M |
| metres-to-units | `0x3d75e0` | x / 0.0254 | OBJ | SP 11.28-19.43 | M |
| Director::Think | `0x86cba0` | time-sliced team planner | OBJ, CMP | SP 11.28-13.38; W `DirThink-86cba0.asm` | M |
| GameRules::Think | `0xa6cca0` (vtable `+0x190`) (6883) | calls Director::Think at `0xa6d89a` | OBJ | SP 11.28-19.10 | M |
| front writer | `0x84d880` | lane fronts per team and lane | OBJ, CMP | SP 11.28-14.59, 20.13 | M |
| lane flag F | `0x84f340` | "pushed" flag; meaning contested (chapter 2, section 6.7) | OBJ, CMP | SP 11.28-14.56 (in REF), 19.53 correction | L (meaning) |
| objective planner | `0x817090` | per-lane objective | OBJ, CMP | SP 11.28-13.38 | M |
| defend-lane test D | `0x807740` | F and outnumbered | OBJ, CMP | REF §5.1 | M |
| structure S | `0x829470` | our outermost lane tower | OBJ, CMP | SP 11.28-14.59 | M |
| objective point O | `0x82e4e0` | enemy-side lane objective point | OBJ, CMP | SP 11.28-14.59 | M |
| lane structure count | `0x82a2f0` | counts live lane structures; which side is unknown | OBJ | REF §5.1 | L |
| match minutes | `0xa1f910` | minutes since live | OBJ, CMP | P83 `MatchMinutes` SAME | M |
| lane manager | `0x80bb00` | returns (lane, objective); objectives 5-8 partly decoded | OBJ, CMP | SP 11.28-17.11 | M |
| ChangeLane | `0x807260` | 40 s minimum between lane changes | OBJ | `src/Utility/ValveReplica/ValveDirector.cs:12` citing n8 | M |
| base-threat test | `0x807ad0` | always false (radius field never written) | OBJ | `ValveDirector.cs:177` citing n8 16:58 | M |
| pick-new-lane | `0x867ac0` | not decoded | OBJ | `ValveDirector.cs:118` | L |
| objective notify | `0x846280` | not decoded | OBJ | `ValveDirector.cs:132` | L |
| human-player lane tracker | `0x84ed40` | reads every human's position | OBJ | REF §15 | M |
| zipline value writer | `0x84f620` | Director zipline values; not decoded | OBJ | 20.31 index | L |
| idol assignment | `0x872cb0` | Director pawn-to-idol map | OBJ | SP 11.28-18.55, 19.41 | M |
| lane flow direction | `0x8a6590` | flow at the node nearest P0 | OBJ | `ValveDirector.cs:29` | M |
| lane team step | `0x8a89b0` | team 2 walks index − 1 | OBJ | `src/Utility/ValveReplica/ValveLaneNodes.cs:89` | M |
| lane segment length | `0x2608740` | adaptive cubic segment length | OBJ | SP 11.28-19.48 | M |
| lane node snap | `0x8a7d40` | snap a SafeSpot sample to a lane node | OBJ | `src/Utility/ValveReplica/ValvePushLane.cs:42` | M |
| fallback path window | `0x8a9da0` | 250-750 u fallback walker | OBJ | `ValvePushLane.cs:19` | M |
| nearest lane node | `0xc3f1a0` | lane node nearest the pawn for team and lane | OBJ | `ValvePushLane.cs:26`; MZ calls `0xc3f1a0` the zipline node finder | L (two meanings in team docs) |
| zipline node finder | `0xc3f1b0` | zipline node for lane and team (table `0x1837615d0`) | OBJ | SP 11.28-17.58, 11.30-10.29; `ValveZiplineFinder.cs:4` | M |
| node one step toward base | `0xc3e0b0` | lane path step | OBJ | `ValvePushLane.cs:27` | M |
| ground drop | wrapper `0xc66170` → `0xc65da0` | two 2000 u traces from z + 8, mask `0x3011` | OBJ | SP 11.30-10.09; `ValveGroundDrop.cs:3,14` (which also cites `0xc661b0`); `ValveDirector.cs:35` cites `0xc66160` | L (three addresses cited for the same drop) |
| base point | `0xa1e7f0` | team's base tower position | OBJ, CMP | 20.31 index | M |
| home point | `0xa1e8c0` | retreat target (GameRules `+0x16b8`/`+0x16c4`) | OBJ; CMP UNRESOLVED | SP 11.28-12.57; P83 | M |
| match-assigned lane | `0xa1bb00` | training-mode lane source | OBJ | `ValveDirector.cs:117` | M |
| training-mode test | `0xa378d0` | false in normal matches | OBJ | REF §15.3 | M |
| guided / tutorial-mode test | `0xa378e0` | GameRules `+0x134` == 5, a mode ConVar, or map "start" | OBJ | SP 11.28-17.04 | M |
| IsBotMatch (`CCitadelGameRules::IsBotMatch`) | `0xa37890` (6882), `0xa378a0` (6883) | `citadel_solo_bot_match` or GameRules byte `+0x470` | OBJ; 6868 `0xa27580` | SP 11.28-14.04; M83; CG | M (6883 move ASSUMED: compare UNRESOLVED in P83) |

### 2.3 Perception and targeting

| Name | 6882 / 6883 | 6868 | Meaning | How | Source | Conf. |
|---|---|---|---|---|---|---|
| `CAI_CitadelSenses::PerformSensing` | `0xd5eb70` | `0xd42b40` | sensing pass | STR, MAP, GH | MAP; ENQ | H |
| cached radial query | not mapped | `0xd3d0b0` | 0.25 s scan cache | GH | ENQ | M |
| spatial query | not mapped | `0xc45b60` (new unit-query path `0xc18610` → `0xc03fa0`) | radial unit query | GH | ENQ | M |
| LOS-mode dispatcher | not mapped | `0xc39800` (mode 0 returns at `0xc398d7` without a trace) | LOS disabled for sensing | GH | ENQ | H (Ghidra-exported) |
| eligibility helper | not mapped | `0xc3e5c0` | entity state and modifier filters | OBJ | ENQ | M |
| NPC record refresh | not mapped | `0xd3fa20` (slot 420) → `0xd4d920` (services slot 25) | inserts sensed handles into memory | GH | ENQ | M |
| enemy memory insert | `0xd69a30` | `0xd4d920` | insert or refresh record | MAP | MAP | M |
| candidate cleanup | `0xd62150` | `0xd46120` | 1.75 s grace prune | MAP, GH | MAP; TAF | M |
| `ChooseEnemy` (Valve profile string) | `0x5e7ba0` (re-select block `0x5e80cd`) | `0x5e1970` | enemy choice | STR, MAP | TAF; A82 `ChooseEnemy-5e7ba0.asm` | H |
| ShouldChooseNewEnemy (slot 439) | `0xd66090` | `0xd49fa0` | invalid, dirty or deadline passed | MAP | TAF | M |
| `BestEnemy` (Valve profile string; slot 440) | `0xd47310` (6882), `0xd47320` (6883) | `0xd2b430` | ranks candidates, sets deadline `+0x1564 = now + 0.2` | STR, OBJ, CMP | A82 `BestEnemy440-d47310.asm` (0.2 store spot-checked); P83 | H |
| candidate builder | `0xd51360` (6882), `0xd51370` (6883) | `0xd35440` | 16-byte records {entity, dist², int priority} | MAP, CMP | TAF; P83 | M |
| second candidate-list builder | `0xd935a0` | `0xd77450` | reads slot 523 the same way | MAP | live-dead audit; MAP | M |
| sort / comparator | `0xd43790` / `0xd45350` | candidate sort `0xd27a60` (no unique 6882 match) | priority descending, then distance | OBJ | TAF | M |
| pick-visible (slot 524, brain vtable `+0x1060`) | `0xd64670` | `0xd48580` | first candidate with LOS within R, else top | MAP | TAF; SP 11.28-17.57 | M |
| visibility-range getter (slot 517) | `0x8269a0` | | returns brain `+0x1710` | OBJ | TAF | M |
| LOS test (slot 518, vtable `+0x1030`) | `0xd532e0` → `0xd52fa0` | `0xd373c0` → `0xd37080` | sphere trace, mask `0x1041` | MAP, OBJ | TAF; SP 11.28-18.05 | M |
| priority wrapper (slot 523, vtable `+0x1058`) | `0x828c90` | `0x7ffdb0` | `cvttss2si(Priority)` | MAP, GH, CMP | TAF; GH; T2 v2 map | H (6868 slot read and Ghidra) |
| PriorityEvaluator | `0x828310` | `0x7ff430` | target priority; always 0 with 6882 data | MAP, GH, CMP | TAF; GH `rva-007ff430.c` | H (function), M (always-0 reading) |
| SetEnemy | `0x618a10` | `0x6127e0` | installs enemy, change time | MAP, GH | TAF; CG | H |
| enemy-services setter | not mapped | `0x62c4c0` | handle `+0x48`, change time `+0x4c` | GH | CG | M |
| GetEnemy | `0x5f6000` | `0x5efdd0` | current enemy | MAP | MAP | M |
| valid-enemy predicate (slot 437; virtual `0xda8`) | `0xd56e70` | `0xd3aee0` | candidate validity gates | MAP, OBJ | SP 11.28-17.57 | M |
| same-team (slot 521, vtable `+0x1048`) | `0x80d610` | `0x7e44c0` → `0x1d58880` | team comparison | MAP | ENQ; MAP | M |
| FVisible (slot 210) | `0xd4eac0` | `0xd32ba0` (two hits) | CAI visibility | OBJ | TAF | M |
| COND_SEE_ENEMY test | `0xd488d0` | | tests the seen list | OBJ | VNF line 44 comment | L |
| IsObjective | `0xc6f8e0` | | TROOPER_BOSS or classes 28-31 | OBJ | TAF; REF §6.2 | M |
| unit query | `0xc6a620` (dispatcher block `0xc6a66c`–`0xc6a69d`, 6883) | | (team, list, centre, radius, types, flags) | OBJ | SP 11.28-19.53 | M |
| `F(bot,4)` | `0x82c1b0` | | meaning unknown | OBJ | TAF | L |
| lane / zone lookups | `0x8076c0` | | meaning unknown | OBJ | TAF | L |
| threat-scale predicate | `0x841040` | | not decoded | OBJ | TAF | L |
| hero sight check (team vision) | `0x868850` (6880) | | minimap reveal by hero sight; spot loop `0x7cab50`; trace `0xc5dee0` | OBJ | TV | M |

### 2.4 Aim, fire and combat actions

| Name | 6882 / 6883 | 6868 | Meaning | How | Source | Conf. |
|---|---|---|---|---|---|---|
| CombatDecision | `0x854260` | `0x82f4a0` | first-true action ladder | MAP, GH, CMP | MAP; A82; P83 | H |
| ability chooser | `0x853a40` | `0x82ec80` | picks a pending ability | MAP, OBJ, CMP | SP 11.28-13.12 | M |
| Parry | `0x8551f0` | `0x830430` | parry roll | MAP, GH | MAP | M |
| Melee | `0x854ed0` | `0x830110` | light and heavy melee | MAP, GH | MAP | M |
| Reload | `0x855cd0` | `0x830f10` | reload gate; writes IN_RELOAD into `+0x1738` | MAP, GH | TAF | M |
| Roll / dash executor | `0x81f230` | | roll after damage; raises REEVALUATE | OBJ | SP 11.28-13.29; REF §9 | M |
| GunAttack | `0x8558b0` | `0x830af0` | fire gate; ORs IN_ATTACK into `+0x1730` | MAP, GH | TAF; GH `rva-00830af0.c` | H |
| other movement actions | `0x855f80` | `0x8311c0` | trailing action helper | MAP, GH | MAP | M |
| AimUpdate | `0x8705d0` | `0x84c450` | view tracking, wander, per-shot error call | MAP, GH, CMP | TAF; GH `rva-0084c450.c` | H |
| AimTargetSource | `0x82d7a0` | `0x803e20` | current enemy or soul orb | MAP, GH | TAF | M |
| aim-admission predicate | `0x868b10` | `0x844540` | admits the enemy as aim target | MAP | TAF; W names the same address `RetreatB-868b10.asm` | L (label conflict) |
| orb target | `0x823a00` | `0x7faa30` | soul-orb target; writes bot `+0x4af8` | MAP, GH | MAP; SP 11.28-17.28 | M |
| AimPerturb (per-shot error) | `0x82d050` | `0x8036d0` | difficulty error and deliberate misses | MAP, GH | TAF; GH `rva-008036d0.c` | H |
| hero aim point (pawn vtable `+0x610`) | `0x8088c0` | | origin + f × (eye − origin) | OBJ | TAF; SP 11.28-18.33 | M |
| NPC aim point | `0xd474c0` (via vfunc `+0x2c8`) | | NPC centre-based point | OBJ | TAF | M |
| base aim point | `0x1d66420` | | CAI default | OBJ | A82 `BaseAimPoint-1d66420.asm` | M |
| angle approach | `0x80e9f0` | `0x7e55d0` (yaw helper) | yaw approach at 10 × turn rate × dt | OBJ, GH | TAF; CG | M |
| EyePosition | `0xb91aa0` | | pawn eye | OBJ | TAF | M |
| gun LOS trace | `0xc5e490` | gun visibility root `0xc39e20` → `0xc39910` → `0xc39670` | refreshes last-clear-LOS time | OBJ, GH | TAF; CG | M |
| gun trace helpers | `0xc5df80`, `0xc5dce0` | `0xc39910`, `0xc39670` | visibility samples and trace | MAP | MAP | M |
| weapon range | `0x272d10` | | used for IN_ATTACK2 | OBJ | TAF | M |
| not-shot helper | `0x808180` | | "not shot for 0.75 s", not decoded | OBJ | TAF | L |
| enemy-change elapsed | not mapped | `0x804160` | reaction-time gate input | GH | CG | M |
| command builder ("Serialize") | `0x8092c0` (6875 `0x808b20`) | `0x7e0080` | copies axes, masks, view into the user command; runs stuck evaluator first | MAP, GH | MZ (corrects 6868 "fire/reload" label) | H |
| usercmd post | `0x1beafa0` (6882), `0x1beafd0` (6883) | `0x1bc7be0` `CBasePlayerController::ProcessUsercmds` (unique signature match) | submits the command | OBJ, GH | A82 `UpdateInputCommands-848440.asm` (spot-checked); SP 11.30-07.00; CG `process-usercmds-signature.json` | H (6882 call), M (identity on 6882) |
| scratch reset | `0x80ec20` | `0x7e5720` | zeroes axes and both masks after submit | MAP, GH | MZ | H |

### 2.5 Movement, navigation and stuck handling

| Name | 6882 / 6883 | 6868 | Meaning | How | Source | Conf. |
|---|---|---|---|---|---|---|
| UpdateMovement | `0x854810` (6875 `0x854010`) | `0x82fa50` | path point to axes and keys | MAP, GH, CMP | MZ; SP 11.30-07.00 | H |
| DesiredDir | `0x82ab70` | `0x801fb0` (Deadworks `GetDesiredMoveDir`) | direction by task | MAP | MZ | M |
| movement-task predicate | `0x8411d0` | `0x81a210` | current task is one of nine movement tasks | MAP | MZ; SP 11.30-07.00 | M |
| MantleReady | `0x80d290` | `0x7e4140` | Ability_Mantle (slot 10) usable | MAP | MZ | M |
| stuck evaluator | `0x80e700` (6875 `0x80df60`) | `0x7e4b70` | 32 u, 1.5 s / 3 s, 30 s major | MAP | MZ | M |
| stuck recovery | `0x86f910` (6875 `0x86f110`) | `0x84b890` | four 400 u probes, dash or mantle | MAP | MZ | M |
| busy predicate | `0x841690` | `0x81a6d0` | suppresses recovery | MAP | MZ | M |
| attempt prune | `0x8004a0` | `0x7d7b10` | drops recovery attempts older than 30 s | MAP | MZ | M |
| brain constructor | `0x7fb1e0` | `0x7d2040` | stuck constants, `+0x1890 = 0xffff`, VData constants | MAP, CMP | MZ; P83 SAME | M |
| bot constructor | not mapped | `0x7d1920` | stores pawn `+0x18`, brain `+0x4b90`, difficulty `+0x4b98` | OBJ | T2 v2 map | M |
| path task helper | not mapped | `0x848cc0` | path build for GET_PATH tasks; goal `0x7febc0` | GH | CG | M |
| navigation update (slot 487) | vtable `+0xf38` call in `0x848440` | `0x60bfe0` → `UpdateLastKnownNav` `0x1d72c80` | nav bookkeeping | GH, OBJ | CG; A82 | M |
| navigator factory (brain vfunc `+0xb78`) | `0xd4b200` (6883) | | creates the navigator at `+0xed0` | OBJ | SP 11.30-08.54 | M |
| navigator SetGoal | `0x697770` (subobject `+0x60`) (6883) | | creates a request | OBJ | SP 11.30-08.54 | M |
| request id getter / status getter | `0x6cb200` / `0x6cc8e0` (6883) | | status 0 to 3 | OBJ | SP 11.30-08.54 | M |
| task check on status | `0x5f3460` (6883) | | status 2 completes the task | OBJ | SP 11.30-08.54 | M |
| request end and owner cancel | `0x6dce40` / `0x6964d0` (6883) | | status 3 means owner-ended | OBJ | SP 11.30-08.54 | M |
| tolerance base (brain vfunc `+0xea0`) | `0x5f5fd0` (6883) | | from a runtime table at `0x183845f50` | OBJ | SP 11.30-08.54 | M |
| goal validation | `0x6cce50`–`0x6cd140` (6883) | | rejects bad goals; not an arrival test | OBJ | SP 11.30-08.52 | M |
| nearest-nav projection ("reachability") | `0x54de00` → nav query `0x26cc640` | | GetNearestNav, max 10,000 u; radius 16, mask `0x20000` at the zipline call | OBJ | SP 11.28-17.58; 20.31 index | M |
| arrival at task start | `0x809110` | | already within 100 u (3-D) | OBJ | `src/Utility/ValveReplica/ValveScheduler.cs:58` citing n8 | M |
| ForceNpcGo (Deadworks `brain.MoveTo`) | not mapped | `0x5ed9e0` (unique installed signature) | installs SCHED_FORCED_GO | OBJ | CG | H |
| SetState | not mapped | `0x613b80` | NPC state change; may clear enemy | OBJ | CG | M |
| SetLane | not mapped | `0x8431c0` | Deadworks `pawn.SetBotLane` | OBJ | CG | M |
| override calc movement task target (brain slot 543) | `0xd65770` (A82 `Slot543-d65770.asm`) | `0x7e1a50` (false path `0xd2c660`) | ConVar-selected direct vs intermediate target | OBJ | T2 v2 map | M |

### 2.6 Zipline and rope

| Name | 6882 | Older build | Meaning | How | Source | Conf. |
|---|---|---|---|---|---|---|
| `TASK_BOT_WAIT_FOR_MOVEMENT_TO_USE_ZIPLINE` handler | `0x8566a0` | 6875 `0x855ea0`; 6868 `0x7ab100` | face node, wait to board | MAP, STR | MZ; CG | M |
| `TASK_BOT_EXECUTE_ZIPLINE_ABILITY` handler | `0x81fb90` | 6875 `0x81f3f0`; 6868 `0x7ab110` | hold Zipline | MAP, STR | MZ | M |
| `TASK_BOT_WAIT_ZIPLINING_ATTACK` handler | `0x856910` (ride attack `0x856420`) | 6875 `0x856110`; 6868 `0x7ab120` | ride and shoot | MAP, STR | MZ | M |
| `TASK_BOT_STOP_ZIPLINING` handler | `0x7d9220` | 6875 `0x7d8a80` (two hits); 6868 `0x7ab070` | press Mantle while riding | OBJ, STR | MZ; P83 (prefix ambiguous, body SAME) | M |
| zipline usable / cooldown | `0x3bfbc0` | | 0 read as cooldown zero | OBJ, CMP | SP 11.28-13.29, 11.30-09.54 | M |
| can-board | `0x3bf8b0` | | mount distance and LOS (reading) | OBJ | `ValveZiplineTasks.cs:89` | L |
| attached-or-latched | `0x3bfc20` | | attach test | OBJ | `ValveZiplineTasks.cs:100` | L |
| zipline ability ready (vfunc 293) | `0x3c6930` | 6875 `0x3c6870` | slot 9 ability ready | MAP | MZ | M |
| zip input handler | `0x4999e0` | 6875 `0x499a10` | fresh Mantle or Zipline press detaches | MAP | MZ | M |
| detach | `0x3cf490` | 6875 `0x3cf3d0` | detach with flag 1 | MAP | MZ | M |
| hold gate | `0x4b7a60` | 6875 `0x4b7a90` | 0.175 s same-tick gate | MAP | MZ | M |
| zip cleanup | `0x4ba440` | 6875 `0x4ba470` | cleanup | MAP | MAP | L |
| button-pressed helper | `0x1120c80` | 6877 `0x1120690` | rope input | MAP | MAP | L |
| rope move, think, activate, endpoints, roof | `0x29cc20`, `0x2af530`, `0x2ab310`, `0x2451f0`, `0x28d330` | 6877 `0x29cbe0`, `0x2af4f0`, `0x2ab2d0`, `0x2451f0`, `0x28d2f0` | climb rope | MAP | MZ | M |

### 2.7 Abilities, shop, assists and other

| Name | 6882 / 6883 | Meaning | How | Source | Conf. |
|---|---|---|---|---|---|
| `PerformTaskBotUseAbility` (Valve string) | `0x7d8bb0` | USE_ABILITY handler: presses mask, clears `+0x1890` | STR, OBJ | SP 11.30-05.38, 09.19 | H |
| AIM_ABILITY handler | `0x7d8b20` (6883) | 0.1 s timer, no aiming | OBJ | SP 11.30-09.19 | M |
| ability lookup / button mask | `0x548180` / `0xbd1f10` | container lookup; mask by ability word `+0x644` | OBJ | SP 11.30-05.38 | M |
| castable / busy tests | `0x55d7b0` / `0x55d2e0`, `0x54b7f0` | not decoded | OBJ | `ValveAbilityRule.cs:2`; 20.31 index | L |
| other primary / enemy distance / pawn check | `0x553e60` / `0xc6c070` / `0xc5de70` | ability chooser helpers | OBJ | `ValveAbilityRule.cs:2` | L |
| game clock read | `0xa1deb0` | float game time | OBJ | SP 11.30-05.38 | M |
| shop think | `0x858a40` | gate, random pick, buy-now | OBJ, CMP | SP 11.28-13.04, 17.04; P83 SAME | M |
| shop sibling paths | `0x859130`, `0x877d20` | read as in-order and guided; not decoded | OBJ | `ValveShopAndAbilities.cs:2,45` | L |
| item resolve / eligibility / excluded / blocked | `0xfad9f0` / `0xc71da0` / `0x55d7a0` / `0x55d9f0` | item filters | OBJ | `ValveShopAndAbilities.cs:2` | M |
| buy-now predicates | `0xc6f0f0`, `0x864e30`, `0xc626c0`, `0x8650c0` | guided-only path and sell-then-buy chain; shuffles consume RandomInt | OBJ | SP 11.28-17.04 | M |
| inventory capacity | `0xc6da40` | capacity = value + 8 | OBJ | `ValveShopAndAbilities.cs:19` | L |
| guided-bot task system | `0x869790` | "buy_items" and similar strings | STR, OBJ | SP 11.28-17.04 | M |
| pawn ClientCommand / BuyItem | `0x80f090` / `0x809c40` | `buyitem` route | OBJ, CMP | P83 SAME; REF §13 | M |
| unseen run-speed assist | `0x826e40` (into pawn max speed `0xb8f130`) | +`bonus_run_speed` while unseen | OBJ, CMP | SP 11.28-14.04 | M |
| regen assist | `0x826dc0` (into regen stat `0xb8f950`) | flat and out-of-sight regen | OBJ, CMP | SP 11.28-14.04 | M |
| passive gold / bot think | `0x8731e0`; grant `0x82e980` | per-minute souls | OBJ, CMP | SP 11.28-14.04 | M |
| CBotDifficultyDefinition constructor | `0x73c1c0` (mid-function `0x73c2bd`) | defaults | OBJ; CMP UNRESOLVED | W `DiffCtor.txt`; 12.58 mail 2026.11.28 | M |
| difficulty serializer | `0x751ef0` | field names and offsets | OBJ, CMP | W `Ser-751ef0.asm` | M |
| difficulty loader root (6868) | `0x752fd0` (fragment `0x75316b`), accessor `0x754c58` | key to offset | OBJ | T2 v2 map, `difficulty-fields.json` | M |
| difficulty lookup (6868) | `0x74b1f0` | enum to record | OBJ | T2 v2 map | M |
| HasModifierState | `0xe3cbc0` | modifier state test | OBJ | SP 11.28-18.38 | M |
| distance metric | `0xe31b00` | 2-D or 3-D not stated | OBJ | `ValveReturnIdol.cs:4-6` | L |
| physics shape trace | `0x1ca9800`, `0x1ca9830` | sphere and ray traces; wrapper `0x4bb700` | OBJ | SP 11.28-18.05, 11.30-10.09 | M |
| collision layer helper | `0x29e4f0` | read for mask `0x1041` layers | OBJ | W `VPhysLayers-29e4f0.asm`; SP 11.28-18.09 | L |
| teleport (brain vtable slot 163) | not resolved | major-stuck escape | OBJ | MZ | M |
| reevaluate test-schedule writers | `0x863490`, `0x873780` | raise `+0x1898` in test schedules | OBJ | SP 11.28-13.29 | M |

## 3. Vtable slots and byte offsets

| Object | Slot (byte offset) | Target | Build | Meaning | Source | Conf. |
|---|---|---|---|---|---|---|
| brain | 163 | not resolved | 6882 | teleport | MZ | M |
| brain | 210 | `0xd4eac0` | 6882 | FVisible | TAF | M |
| brain | 361 | `0xd2f3f0` | 6868 | senses factory | ENQ | M |
| brain | 370 (`+0xb90`) | `0x84f6a0` | 6868 | class AI update hook; clears `+0x17b8` | CG | M |
| brain | 378 | `0x6148f0` | 6868 | MaintainSchedule guard | CG | M |
| brain | 393 (`+0xc48`) | `0x83f970` (6868), `0x864390` (6882) | both | SelectSchedule | CG; SP 11.30-08.10 | H |
| brain | 396 / 398 | `0x8040f0` / `0x836df0` | 6868 | task map / builder | CG | M |
| brain | 414 (`+0xcf0`) | `0x60a310` | 6868 | senses dispatch | ENQ | M |
| brain | 420 (`+0xd20`) | `0xd3fa20` | 6868 | record refresh | ENQ | M |
| brain | 430 | not given | 6868 | SetSchedule veto | CG | L |
| brain | 437 | `0xd56e70` | 6882 | valid enemy | TAF | M |
| brain | 439 / 440 | `0xd66090` / `0xd47310` | 6882 | should choose / BestEnemy | TAF | M / H |
| brain | 487 (`+0xf38`) | `0x60bfe0` (6868) | both | nav update | CG; A82 | M |
| brain | 517 / 518 (`+0x1030`) | `0x8269a0` / `0xd532e0` | 6882 | range getter / LOS test | TAF; SP 11.28-17.57 | M |
| brain | 521 (`+0x1048`) | `0x80d610` (6882), `0x7e44c0` (6868) | both | same-team test | ENQ; MAP | M |
| brain | 523 (`+0x1058`) | `0x828c90` (6882), `0x7ffdb0` (6868) | both | priority wrapper. `ValveShadow.cs:70` and the 11.30-10.51 re-find spec call `+0x1058` a "relationship" or "hostile" test | TAF; T2 `verification.json` | H (6868 slot), L (the "relationship" label) |
| brain | 524 (`+0x1060`) | `0xd64670` | 6882 | pick-visible | TAF | M |
| brain | 543 | `0x7e1a50` (6868) | 6868 | override calc movement task target | T2 v2 map | H |
| brain | `+0xb78` | `0xd4b200` | 6883 | navigator factory | SP 11.30-08.54 | M |
| brain | `+0xbe0` | `0x61a8f0` | 6883 | true unless NPC state is 5 or 6 | SP 11.30-10.30 | M |
| brain | `+0xbf8` | `0x868640` (returns 1) | 6883 | always true | SP 11.30-10.30 | M |
| brain | `+0xc00` / `+0xc08` / `+0xc10` | `0x8256c0` / `0x5f4e80` / selector call | 6883 | updater / gather / selector entry | SP 11.30-10.00, 10.29 | M |
| brain | `+0xca0`, `+0xcb0` | not resolved | 6883 | alternate-schedule predicate; default schedule installer | SP 11.30-08.10 | L |
| brain | `+0xd38` | `0x5e8a90` | 6883 | ClearConditions | SP 11.30-10.00 | M |
| brain | `+0xd58`, `+0xd80` | class word; `0xd47d50` | 6883 | interrupt class compatibility; extra interrupt ids | SP 11.30-10.00, 10.29 | L |
| brain | `+0xd68` | not resolved | 6883 | TaskFail | SP 11.30-08.10 | M |
| brain | `+0xea0` | `0x5f5fd0` | 6883 | tolerance base | SP 11.30-08.54 | M |
| brain | `+0xe90` | `0xd4f430` | 6883 | WAIT_FOR_MOVEMENT run body; not decoded | SP 11.30-08.10 | L |
| enemy services | `+0x108`, `+0x110`, `+0x118` | First, Next, Get | 6882 | iteration | SP 11.28-17.57 | M |
| enemy services | `+0xe8` | not resolved | 6882 | "choice dirty" test | TAF | M |
| senses | 22 (`+0xb0`) | `0xd42b40` (6868) | 6868 | PerformSensing | ENQ | H |
| pawn | `+0x530` | not resolved | all | alive | TAF | M |
| pawn | `+0x610` | `0x8088c0` | 6882 | aim point | TAF | M |
| pawn | `+0x648` | not resolved | 6882 | airborne | MZ | M |
| pawn | `+0xb70` | `0x858330` | 6883 | simulation, calls bot tick | SP 11.28-19.10 | M |
| pawn / target | `+0xc80`, `+0xcd8`, `+0x538` | not resolved | 6882 | "is bot", hero-pawn test, "is player" | TAF; REF §6.2 | L |
| ability | `+0x950`, `+0x960`, `+0x978`, `+0xa30`, `+0x988`/`+0x808`, `+0xbe8` | not resolved | 6882 | targeting type, state query, button word choice, flags, cast range, max clip | `ValveAbilityRule.cs:2`; SP 11.30-05.38; TAF | L |
| zipline ability | 293 | `0x3c6930` | 6882 | ready test | MZ | M |
| navigator request | `+0x28`, `+0x40`, `+0x88` | `0x6cb200`, `0x6cc8e0`, not resolved | 6883 | id, status, 1-vs-3 choice | SP 11.30-08.54 | M |
| GameRules | `+0x190` | `0xa6cca0` | 6883 | Think | SP 11.28-19.10 | M |
| GameRules | `+0x380` | not resolved | 6882 | minutes clock source | 20.31 index | L |

## 4. Field offsets

### 4.1 Brain (`CCitadelPlayerBotNPCBrain`)

| Offset | Type | Meaning | How | Source | Conf. |
|---|---|---|---|---|---|
| `+0x10` → `+0x38` | int | entity index used for the clock read | OBJ | SP 11.30-05.38 | L |
| `+0x320` | ptr | VData | OBJ | T2; TAF | M |
| `+0x368` bit 4 | flag | updater branch condition | OBJ | SP 11.30-10.30 | L |
| `+0x3ec` | handle | owner (the pawn) for the LOS filter | OBJ | SP 11.28-18.05 | M |
| `+0xb68` | int | hull table index | OBJ | SP 11.30-08.54 | M |
| `+0xc40`, `+0xc44`, `+0xc48` | int | NPC state fields | OBJ | SP 11.30-08.10, 10.30 | L |
| `+0xc50` | ptr | `m_pSenses` | SCH | VNF; ENQ | H |
| `+0xc58` | bitset | `m_Conditions` | SCH | SP 11.30-10.01; VNF | H |
| `+0xc78` | int | bitset class | OBJ | SP 11.28-17.51 | M |
| `+0xc7c` | bitset | `m_PreviousConditionsAsync` | SCH | SP 11.30-10.01 | H |
| `+0xca0` | bitset | `m_NonGatherConditions` | SCH | SP 11.30-10.01 | H |
| `+0xcc4` | bitset | `m_CustomInterruptConditions` | SCH | SP 11.30-10.01 | H |
| `+0xce4` | int | interrupt class word | OBJ | SP 11.30-10.00 | L |
| `+0xce8`, `+0xd0c` | bitset | `m_ScheduleRelatedConditions`, `m_ScheduleRelatedRemovalConditions` | SCH | SP 11.30-10.01 | H |
| `+0xd30`, `+0xd34` | byte | skip flag; `m_bGatheringScheduleRelatedConditions` | SCH (`+0xd34`), OBJ | SP 11.30-10.01, 10.29 | M |
| `+0xd40` | ptr | `m_pEnemyServices` | SCH | SP 11.28-18.02; VNF | H |
| `+0xd50` | flag | pawn position changed | OBJ | SP 11.30-07.00 | L |
| `+0xe08` | struct | `m_Scheduler` (`m_ScheduleState` `+0x48`, `m_nCurTask` `+0`, `m_nTaskStatus` `+4`) | SCH | M83 | H |
| `+0xe54` | int | task status flag (3 after owner end) | OBJ | SP 11.30-08.54 | L |
| `+0xe58` | float | schedule start time `m_flTimeStarted` | SCH | SP 11.28-19.10 | M |
| `+0xe68` | ptr | current schedule object (interrupt mask at `+0x18`–`+0x34`, flags `+0x14`) | OBJ | SP 11.30-10.00 | M |
| `+0xed0` | ptr | navigator | OBJ | SP 11.30-08.54 | M |
| `+0xef8` | ptr | navigator path; current node point at `+0x20` | OBJ | SP 11.30-07.00 | M |
| `+0xf74` | float | task timer deadline | OBJ | SP 11.30-09.19 | M |
| `+0x1564` | float | enemy re-pick deadline | OBJ, RT | A82 (spot-checked); VNF:43 | H |
| `+0x1710` | float | pick LOS range R | OBJ, RT | TAF; VNF:34 | M |
| `+0x1714` | Vector3 | goal (target slot) | OBJ, RT | VNF:9; REF §5.2 | M |
| `+0x1720` | byte | retreat latch | OBJ | `ValveScheduleLadder.cs:28` | M |
| `+0x1724`, `+0x1728`, `+0x172c` | float | movement axes | OBJ | MZ | M |
| `+0x1730`, `+0x1738` | uint64 | held, pressed button masks | OBJ, RT | MZ; VNF:13-14; Deadworks agrees | H |
| `+0x1740`/`+0x1744`, `+0x174c`/`+0x1750` | float | aim wander goal, current offset | OBJ, GH | TAF | M |
| `+0x1768` | float | last clear LOS time | OBJ, GH | TAF | M |
| `+0x176c` | handle | aim target | GH | T2 v2; TAF | H |
| `+0x1784` | Vector3 | recorded pawn position | OBJ | SP 11.30-07.00 | M |
| `+0x17a8`, `+0x17ac`, `+0x17b0` | float | view pitch, yaw, roll | GH, OBJ | T2 v2; Deadworks agrees on `+0x17a8` | H |
| `+0x17b4` | float | tracked pitch | OBJ | TAF | M |
| `+0x17b8` | byte | aim disabled or override | GH | GH aim export; MZ | M |
| `+0x17c0` | struct | controller user-command block for the post | OBJ | SP 11.30-07.00; CG | M |
| `+0x17c8` | flags | traversal suppression bit | OBJ | MZ | L |
| `+0x1868`, `+0x1870` | ptr | pawn, bot object | OBJ | T2 v2; SP 11.28-17.28 | H |
| `+0x1880` | float | last ability time | OBJ, RT | SP 11.30-05.38; VNF:12 | M |
| `+0x1890`, `+0x1892` | uint16 | pending, last ability slot | OBJ, RT | SP 11.30-05.38; VNF:10 | M |
| `+0x1898` | byte | reevaluate flag | OBJ, RT | SP 11.28-13.29; VNF:11 | M |

### 4.2 Bot object (`CCitadelPlayerBot`, no schema)

| Offset | Meaning | How | Source | Conf. |
|---|---|---|---|---|
| `+0x18` | pawn | OBJ | T2 v2 | M |
| `+0x4940`, `+0x4948`, `+0x4aa8`, `+0x4ac0`, `+0x4be0` | gate `0x841270` inputs (`+0x4940` a queue; `+0x4be0` the provider pointer) | OBJ, RT | VNF:40; SP 11.30-07.00 | M |
| `+0x4988` | last lane change time | OBJ, RT | SP 11.28-17.28; VNF:18 | M |
| `+0x498c` | lane re-choice timer | OBJ | SP 11.28-17.28 | M |
| `+0x4990` | working lane | OBJ, RT (matched 2,276 of 2,276 in run 176) | VNF:20 | H |
| `+0x4994` | assigned lane | OBJ, RT | VNF:20 | M |
| `+0x4998` | lane objective 0-8 | OBJ, RT | VNF:18 | M |
| `+0x49a8` | recent attackers | OBJ | TAF | M |
| `+0x4a70`–`+0x4a78` | damage memory vector | OBJ | SP 11.28-17.28 | M |
| `+0x4a98` | recent damage | OBJ, RT | VNF:20 | M |
| `+0x4a9c` | next roll / sidestep time | OBJ, RT | VNF:20 | M |
| `+0x4aa0`, `+0x4aa1` | unseen flags | OBJ, RT | VNF:20 | M |
| `+0x4ae8` | last shop think | OBJ | SP 11.28-17.28 | M |
| `+0x4af0` | last passive-gold minute | OBJ | SP 11.28-17.28 | M |
| `+0x4af8` | orb target handle | OBJ, RT | VNF:38 | M |
| `+0x4b90` | brain | OBJ; Deadworks `kBotBrain` | T2 v2; SP 11.28-17.28 | H |
| `+0x4b98` | difficulty record | OBJ; Deadworks `kBotDifficulty` | T2 v2 | H |
| `+0x4ba0`, `+0x4ba4` | takeover flag, time | OBJ, RT | VNF:27 | M |
| `+0x4bb0`, `+0x4bd0` | provider chain inputs | OBJ | SP 11.30-07.00 | M |
| `+0x4be8` | copy of `los_check_interval` | OBJ | SP 11.28-17.28 | M |

### 4.3 Enemy services, senses and memory records

| Structure | Offset | Meaning | How | Source | Conf. |
|---|---|---|---|---|---|
| enemy services | `+0x48`, `+0x4c` | enemy handle, `m_flTimeEnemyChanged` (6868) | GH | CG | M |
| enemy services | `+0x50`, `+0x58`, `+0x60` | count, entries, capacity | OBJ, RT | SP 11.28-18.02; VNF:33 | M |
| enemy services | `+0x78` | choice dirty | OBJ, RT | VNF:43 (INTERPRETED) | L |
| enemy services | `+0x7c` | seen grace 1.75 s (`m_flSeenGracePeriod`) | OBJ, RT | VNF:33 | M |
| memory entry (0x18) | `+0x8`, `+0x10` | handle, last seen | OBJ, RT | VNF:33 | M |
| `AI_EnemyInfo_t` | `+0x8`, `+0x18`, `+0x60`, `+0xa8`, `+0xac`, `+0xb0`, `+0xb4`/`+0xb5`, `+0xb8`/`+0xc8` | handle, last known and seen locations, last known time, valid time, eluding state, flags, memory data (sighting start, end, reacquisition, damage times) | SCH | SP 11.28-17.57 | H |
| senses | `+0x100`, `+0x108`, `+0x118` | seen count, handles, `m_flTimeLastLook` | OBJ, RT | VNF:46; ENQ | M |
| entity | `+0x2d0` | `m_iHealth` | SCH | T2 `verification.json` | H |
| entity | `+0x2f1` | type byte (1 or 2 = lane structure) | OBJ | SP 11.28-17.57; 20.31 index | L |
| entity | `+0x348` | team | SCH | M83 | H |
| entity | `+0x390` bit 15, `+0x3f0` bit 5 | validity flags | OBJ | SP 11.28-17.57 | L |
| entity | `+0xc40` | lane structure state (5, 6 rejected) | OBJ | SP 11.28-17.57 | L |
| entity | `+0xec4` | hero flag that zeroes priority | OBJ | TAF | L |
| modifier component | `+0x3eec`, `+0x3ef0`, `+0x3ef4`, `+0x3f4c` | enabled and predicted state masks | OBJ | SP 11.28-17.57, 18.38 | M |

### 4.4 Difficulty record (`CBotDifficultyDefinition`)

| Offset | Field | Default (6882 constructor) | Authored (easy / medium / hard / guided) | Source | Conf. |
|---|---|---|---|---|---|
| `+0x14` | `engage_priority_hero_mult` | 1 | 0.5 / 1 / 1 / 0.5 | T2 `difficulty-fields.json`; REF §12.1 | H (offset) |
| `+0x18` | `engage_priority_human_mult` | 1 | 0.5 / 1 / 1.25 / 0.5 | as above | H |
| `+0x1c` | `engage_last_hit_threshold` | 0 | not authored (short key `last_hit_threshold` ignored) | as above; live-dead audit | H (offset), M (default) |
| `+0x20` | `engage_distance_last_hit_mult` | 1 | not authored | as above | H |
| `+0x24` | `engage_distance_hero_mult` | 1 | 0.5 / 1 / 1.25 / 0.5 | as above | H |
| `+0x28` | `engage_distance` | 1000 | not authored | as above | H |
| `+0x48` | `attack_miss_chance` | not stated | not authored | T2 v2 | H (offset) |
| `+0x4c` | `attack_enemies_inaccuracy` | | 4 / 3 / 2.5 / 2 | T2 v2; TAF | H |
| `+0x50`, `+0x54`, `+0x58`, `+0x5c` | inaccuracy scale, distance, distance scale, threat scale | not all stated | not authored | T2 v2 | H (offsets) |
| `+0x60` | `reload_pct` | | 75 / 0 / 0 / 75 (no reader found) | MZ | M |
| `+0x88` | `max_attacker_memory` | 6 | 0 (easy, guided) | TAF; MZ | M |
| `+0xac` | `shoot_duration` | 0.75 | no reader in brain code | TAF; SP 11.28-14.04 | M |
| other fields | `low_health` 20, `low_health_pushed` 15, `use_ability_cooldown` 1 (10 / 3 / — / 20), `ability_min_cast_range` 800, `ability_window_size` 0.85, `safety_distance_behind_ally_creeps` 5 m (5 / 2 / 0 / 5), `safe_spot_*`, `bonus_run_speed` 6 m, `bonus_regen` (1 / 2 / 3 / 0), `free_gold_per_minute` (20 / 35 / 40 / 20), `free_gold_per_minute_scaled` (0 / 25 / 25 / 0), `attempt_orb_*`, `parry_*`, `heavy_melee_*`, `roll_*`, `visual_reaction_time` 0.75 (no reader) | | | REF §12.1; W `DiffCtor.txt`, `seroffs.txt`, `sernames.txt` | M |

### 4.5 Game rules, pawn, Director and zipline

| Owner | Offset | Meaning | How | Source | Conf. |
|---|---|---|---|---|---|
| GameRules | `+0xe8` | match start time used by the front's minutes | OBJ | REF §5.2 | M |
| GameRules | `+0xfc` | `m_eGameState` (6 = pre-game wait) | SCH | M83; REF §3 | H |
| GameRules | `+0x100`, `+0x104` | `m_hTowerAmber`, `m_hTowerSapphire` (base points) | SCH | 20.31 index | H |
| GameRules | `+0x134` | mode value (5 = guided) | OBJ | SP 11.28-17.04 | L |
| GameRules | `+0x32c`, `+0x364`, `+0x15f0`, `+0x15f4` | crate timers, `m_CheckIdleTimer` duration and timestamp | SCH | VNF:37 | M |
| GameRules | `+0x470` (6882); `+0x460` (6868) | IsBotMatch byte, written by Deadworks `Bots.SetAiEnabled` | OBJ | SP 11.28-14.04 | M |
| GameRules | `+0x16b8`, `+0x16c4` | team home points (no schema name) | OBJ | 20.31 index | M |
| pawn | `+0x10cc` | `m_tLastPlayerRevealTime` (6880) | SCH | TV | M |
| pawn | `+0x10e0` | ability container; also read as a "special state" in TAF | OBJ | SP 11.30-05.38; TAF | L (two readings) |
| pawn | `+0x1350`, `+0x1370` | `m_CCitadelHeroComponent`; spawned hero id (shop gate) | SCH | SP 11.28-17.04 | H |
| pawn | `+0x1f00` | `m_pBot` | SCH, RT | SP 11.28-17.28; VNF:18 | H |
| controller | `+0x99c` | `m_hHeroPawn` | SCH | `ValveReplayHost.cs:95` | M |
| controller | `+0x820` | `m_nAssignedLane` | SCH | M83 | H |
| Director | `+0x48` | base-threat radius (zeroed, never written) | OBJ | REF §5.1 | M |
| Director | `+0xa0`, `+0xf0` | team front tables (entries 20 bytes; storage `+0x30`, count `+0x28`, flags `+0x2c`) | OBJ | REF §5.2 | M |
| Director | `+0x140`, `+0x190` | per-lane enemy counts | OBJ | REF §5.1 | M |
| Director | `+0x1e0`, `+0x230` | flag F maps | OBJ | REF §5.1 | M |
| Director | `+0x280`, `+0x2d0` | zipline values | OBJ | 20.31 index | L |
| zipline ability | `m_flDamagedTime` `0x22fc`, `m_eAttachState` `0x2300`, `m_flCooldownEnd` `0x62c` | ride and cooldown state | SCH, RT | M83; VNF:154-155 | H |
| zipline node | `+0x946` | disabled for players | OBJ, RT | VNF:39 | M |
| weapon VData | `+0x58`, `+0x5c` | range terms for R | OBJ | TAF | M |
| weapon | `+0x1624`, `+0x15f8` | in-reload flag, clip | OBJ | TAF | M |
| brain VData | `+0x324`, `+0x328`, `+0x34c` | `m_flSightRangePlayers`, `m_flSightRangeNPCs` (1600), turn rate. M83 lists `m_flSightRangePlayers` `0x324` among schema offsets unchanged on 6883. | SCH, OBJ | SP 11.28-18.05; T2 v2; M83 | H (`+0x324`), M (others) |
| brain VData | `+0xc78`–`+0xc88` | stuck time 1.5, air time 3, major time 30, major attempts 30, stuck distance 32 | OBJ | REF §12.2 (labels them brain offsets); MZ | L (owning object) |
| brain VData | `+0xc8c`, `+0xc90` | MaxPathDistance 1300; home and arrive radius 250 | OBJ | REF §12.2; SP 11.28-12.57 (calls `+0xc90` a brain offset) | L (owning object) |
| brain VData | `+0xcb4`, `+0xcb8`, `+0xcbc` | `m_flMinAbilityAimTime` 0.5; attack leash 1200; defend-base radius 2000 | OBJ | TAF (`VData.m_flMinAbilityAimTime (+0xcb4)`); SP 11.28-18.07 (`VData +0xcbc`); REF §12.2 (calls them brain offsets, which would overlap the brain's schema set `+0xca0`–`+0xcc0`) | M (VData reading) |
| brain VData | `+0xb30` | LOS sphere radius, default 1.0 | OBJ | SP 11.28-18.05 | M |

## 5. Conditions, schedules and tasks

### 5.1 Condition ids

| Id storage (VA) | Name | Set by | Source | Conf. |
|---|---|---|---|---|
| `0x183735c48` | `COND_BOT_REEVALUATE` | updater from `+0x1898` | W `C1-98340.asm` (name string passed with this id, spot-checked) | H |
| `0x183735c4c` | `COND_ZIPLINE_USABLE` | updater from `0x3bfbc0` | SP 11.30-10.00, 10.29 | M |
| `0x183735c50` | read as `COND_HEALTH_CRITICAL` (RETURN_IDOL list) | no setter | loader listing; SP 11.28-13.29 | L |
| `0x183735c54` | read as `COND_OUT_OF_AMMO` (test schedule) | no setter | loader listing | L |
| `0x183735c5c` | read as `COND_OBJECTIVE_LOST` | no setter | loader listing (DEFEND_OBJECTIVE, DEFEND_BASE, RETRIEVE_IDOL, TEST_IDLE) | M |
| `0x183735c60` | read as `COND_HOLDING_IDOL` | modifier state 155 | loader listing (RETRIEVE_IDOL) | M |
| `0x183769d04` | n8 reads `COND_STUNNED` | not stated | SP 11.30-10.00; loader listing (zipline schedules, test schedule) | L |
| `0x183769d1c` | not named | | loader listing (test schedule) | U |
| `0x183bfeed4`, `0x183bfeef0` | generic CAI ids on ATTACK_ENEMY (6868 reading: LOST_ENEMY, ENEMY_DEAD) | CAI | loader listing; CG | L |
| `0x183bfeeb8` | none id | | SP 11.30-10.00 | M |
| `0x183bfeebc` | `COND_IN_PVS` (registered at `0x7ca55`) | CAI | SP 11.30-09.56, 10.29 | M |
| `0x183bfeef4`, `0x183bfeef8` | read as schedule-done / task-failed | CAI | SP 11.30-08.10 | L |
| `0x183bfef18`, `0x183bfef1c` | added to every interrupt mask unless flags `0x400`/`0x800`; read as damage conditions | CAI | SP 11.30-10.00 | L |
| class-0 bits 0-29 | `COND_NONE` 0, `COND_IN_PVS` 1, … `COND_SEE_ENEMY` 5, `COND_LOST_ENEMY` 7, `COND_HAVE_ENEMY_LOS` 9, `COND_ENEMY_OCCLUDED` 10, `COND_NEW_ENEMY` 11, `COND_ENEMY_DEAD` 14, `COND_TASK_FAILED` 15, `COND_SCHEDULE_DONE` 16, … `COND_MOVEMENT_NEEDS_REPATH` 29 | registration order from table `0x29cd090` | SP 11.28-17.51 (full table there) | M |

### 5.2 Schedule and task symbol storage (6882 VAs)

| Symbol | Storage | Conf. |
|---|---|---|
| `SCHED_BOT_IDLE` | `0x183c9a388` | H (spot-checked in loader and Select) |
| `SCHED_MOVE_WITHOUT_GOAL` | `0x183c9a390` | H |
| `SCHED_WAIT_FOR_REEVALUATE` | `0x183c9a398` | H |
| `SCHED_BOT_ATTACK_ENEMY` | `0x183c9a3a0` | H |
| `SCHED_BOT_USE_ABILITY` | `0x183c9a3a8` | H |
| `SCHED_BOT_DEFEND_OBJECTIVE` | `0x183c9a3b0` | H |
| `SCHED_BOT_RETREAT_WALK` | `0x183c9a3b8` | H |
| `SCHED_BOT_RETREAT_ZIPLINE` | `0x183c9a3c0` | H |
| `SCHED_BOT_PUSH_LANE` | `0x183c9a3c8` | H |
| `SCHED_BOT_ZIPLINING` | `0x183c9a3d0` | H |
| `SCHED_BOT_USE_ZIPLINE_FROM_BASE` | `0x183c9a3d8` | H |
| `SCHED_BOT_DEFEND_BASE` | `0x183c9a3e0` | H |
| `SCHED_BOT_RETRIEVE_IDOL` | `0x183c9a3f0` | H |
| `SCHED_BOT_RETURN_IDOL` | `0x183c9a3f8` | H |
| `SCHED_BOT_TAKEOVER_SUPPORT_ALLY` | `0x183c9a400` | H |
| `SCHED_BOT_TEST_SCHEDULE` | `0x183c9a408` | H |
| `SCHED_BOT_TEST_IDLE` | `0x183c9a410` | H |
| `SCHED_BOT_MOVE_TO_LOCATION` | initializer only, never registered | M (6872 census, SC72) |
| default schedule symbol | `0x183c66820` | M (SP 11.30-08.10) |
| `TASK_BOT_AIM_ABILITY` / `TASK_BOT_USE_ABILITY` id vars | `0x183c99948` / `0x183c99950` (6883) | M (SP 11.30-09.19) |
| movement task ids accepted by `0x8411d0` | `0x183c99960`, `0x183c99900`, `0x183c99908`, `0x183c99910`, `0x183c66df0`, `0x183c99920`, `0x183c99930`, `0x183c99938` (zipline), `0x183c99918` (MOVE_WITHOUT_GOAL) (6883) | M (SP 11.30-07.00) |
| `TASK_WAIT_FOR_MOVEMENT` name storage (6868) | `0x183c32b70`, initializer `0x89b30` | M (CG) |

Bot task handlers on 6868 (all **SUPPORTED** by the builder listing `binary/callgraph/180836df0.asm`, confidence M): GET_PATH_TO_ENEMY `0x7aabd0`, GET_PATH_TO_TARGET `0x7aad50`, GET_PATH_TO_LOCATION `0x7aae40`, MOVE_WITHOUT_GOAL `0x7aaf00`, WAIT_MOVEMENT_RETREAT `0x7aafa0`, STOP_ZIPLINING `0x7ab070`, WAIT_FOR_MOVEMENT_TO_USE_ZIPLINE `0x7ab100`, EXECUTE_ZIPLINE_ABILITY `0x7ab110`, WAIT_ZIPLINING_ATTACK `0x7ab120`, AIM_ABILITY `0x7aa970`, USE_ABILITY `0x7aaa00`, PICKUP_IDOL `0x7aab20`, TEST_TASK `0x7aab30`, TEST_END_SCHEDULE `0x7aab40`. On 6872 the same handlers sit at `0x7d81e0`–`0x7d8990` (SC72 file names).

## 6. Buttons and input bits

| Bit or mask | Name | Where | Source | Conf. |
|---|---|---|---|---|
| `0x1` | IN_ATTACK | gun, held mask | TAF; MZ | H (6868 Ghidra gun export ORs bit 1 at `0x830e86`) |
| `0x2` | Jump | never written by the bot | MZ | M |
| `0x8`, `0x10`, `0x200`, `0x400` | Forward, Back, MoveLeft, MoveRight | UpdateMovement | MZ; SP 11.30-07.00 | M |
| `0x800` | IN_ATTACK2 | gun beyond half range | MZ | M |
| `0x2000` | IN_RELOAD | reload, pressed mask | T2 v2 | M |
| `1 << 44` (`0x100000000000`) | Innate1 (read as dash) | stuck recovery; also blocks movement when held | MZ; SP 11.30-07.00; `ValveMovement.cs:23` | L (identity) |
| `1 << 48` (`0x1000000000000`) | Mantle | traversal, stuck recovery, STOP_ZIPLINING | MZ; VNF:15 | M |
| `1 << 56` (`0x100000000000000`) | Zipline | mount and hold | MZ; VNF:15 | M |
| modifier states used | 11 NoTarget, 14 Disarmed, 17 Silenced, 21 Invulnerable, 33 Obscured, 34 InvisibleToEnemy, 36 IgnoredByNpcTargeting, 37 NpcTargetableWhileInvulnerable, 40/41 Unkillable, 42/47 ground/air dash, 52 InFountain, 54 InFriendlyBase, 71 Sliding (`0x47`), 74 VisibleToEnemy, 81 IsAsleep, 89 UsingZipline, 155 HoldingIdol, 218 InvisibleOnMinimap, `0x124` ShrunkCharacter, `0x14` Stunned, `0x1f` CommandRestricted | various | REF; TAF; SP 11.28-17.57, 18.05; TV | M (numbers from the Deadworks enum and schema snapshots) |

## 7. ConVars

Defaults from n8's reader over the 6882 DLL (`NBR/binary/bot-targeting-6882-n8/botcv-6882.txt`, method VD/OBJ); 125 defaults identical on 6883 (SP 11.28-17.09). NOREG means the reader found no registration for that name. Confidence M unless stated.

| ConVar | Default (6882) | Consumer and meaning |
|---|---|---|
| `citadel_bot_brain_aim_angle_attack` | 0.9 | gun: minimum dot product (not degrees) |
| `citadel_bot_brain_aim_inaccuracy` | NOREG in this reader; REF gives 0 | aim wander amplitude |
| `citadel_bot_brain_aim_inaccuracy_speed` | 0.01 | wander approach speed |
| `citadel_bot_brain_aim_vertical_offset` | NOREG in this reader; REF gives 0 | vertical aim offset |
| `citadel_bot_brain_disable_attacks` | 0 | general attack gate |
| `citadel_bot_brain_disable_gun_attacks` | NOREG in this reader | signed gun override (negative bypasses general gate) per 6868 map |
| `citadel_bot_brain_disable_movement` | 0 | movement gate (ConVar byte at `0x183c9a320 +0x58`) |
| `citadel_bot_brain_draw_debug` | 0 | debug |
| `citadel_bot_brain_enemy_reaction_time` | 0.75 | gun: delay after enemy change for heroes |
| `citadel_bot_brain_force_schedule` | −1 (`0xffffffff`) | force a schedule (6868 slot 393 path) |
| `citadel_bot_brain_heavy_melee_distance` | 300 | melee |
| `citadel_bot_brain_infrequent_tick_rate` | 60 | consumer not identified (U) |
| `citadel_bot_brain_melee_heavy_hold_time` | 0.31 | melee |
| `citadel_bot_brain_melee_tick_frequency` | 30 | melee tick slicing |
| `citadel_bot_brain_move_goal_tolerance` | 40 | consumer not identified in the files read (U) |
| `citadel_bot_brain_move_max_fallback_path_length` | 1750 | consumer not identified (U) |
| `citadel_bot_brain_override_calc_movement_task_target` | 0 | brain slot 543 path |
| `citadel_bot_brain_parry_tick_frequency` | 20 | parry |
| `citadel_bot_brain_stop_shooting_los_time` | 0.5 | gun LOS grace |
| `citadel_bot_director_base_threat_distance` | 3000 | no reader found (dead) |
| `citadel_bot_director_debug_spew` | 0 | prints lane changes |
| `citadel_bot_director_draw_creep_line` | 0 | debug overlay |
| `citadel_bot_director_destroy_all_tier2` | 0 | debug |
| `citadel_bot_director_idol_care_distance` | 4500 | idol assignment |
| `citadel_bot_director_lane_min_duration` | 10 | lane assignment |
| `citadel_bot_director_late_game_time_minutes` | 18 | × 360 in code (never fires) |
| `citadel_bot_director_respawn_window` | 10 | lane presence |
| `citadel_bot_director_zipline_min` / `_stable` | 0.1 / 0.4 | Director zipline values |
| `citadel_bot_safety_distance_behind_ally_creeps` | 5 | front pull-back (raw units in the front formula) |
| `citadel_bot_safety_distance_behind_enemy_creeps` | 10 | |
| `citadel_bot_teamsense_pushed_range` | 20 (m = 787 u) | flag F radius |
| `citadel_bot_teamsense_homebase_range` | 75 | not traced |
| `citadel_bot_team_sensing_tick_interval` | 100 | not traced |
| `citadel_bot_passive_gold_enabled` | 1 | passive gold assist |
| `citadel_bot_use_ability_rate` / `_repeated` | 5 / 1 | not traced |
| `citadel_bot_takeover_ally_range` / `_time` | 30 / 30 | takeover bots |
| `citadel_bot_disconnect_takeover_enabled` | 0 | takeover |
| `citadel_bot_test_mode` | 0 | test |
| `citadel_bot_jump`, `_crouch`, `_parry`, `_zig_zag`, `_forward_back` | 0 | debug controls, not traced |
| `citadel_bot_drill_*` (13 names) | various | drill mode, not traced |
| `citadel_bot_override_spawn_time`, `_net_worth_max_spawn_time` | −1, 10000 | spawn, not traced |
| `citadel_solo_bot_match` | 0 (REF) | IsBotMatch |
| `citadel_trooper_laning_gold_rules_end_time` | 8 (REF) | front minutes divisor |
| `citadel_fow_player_range` | 2500 (6880) | team vision only (TV) |
| `citadel_default_reveal_duration` | 0.25 (6880) | team vision only (TV) |
| `bot_mimic_yaw_offset` | 180 | mimic |

The 6868 static map recorded 19 `citadel_bot_brain_*` registrations with consumers (`T2/cvar-xrefs.json`); the 2026.11.26 adversarial audit notes the extractor is heuristic and the count is not exhaustive.

## 8. Strings used as anchors

| String | Where | Build | Use | Source | Conf. |
|---|---|---|---|---|---|
| `CCitadelPlayerBotNPCBrain::NPCBrainThink`, `CCitadelPlayerBotNPCBrain::UpdateInputCommands` | both in `0x822580` | 6868 | anchor the motor | T2 v2 | H |
| `CCitadelPlayerBot::PhysicsSimulate` | `0x831f50` | 6868 | bot tick | T2 v2 | H |
| `CAI_BaseNPC::PerformNPCThink` | `0x609ff0` | 6868 | CAI think | CG | H |
| `CAI_CitadelSenses::PerformSensing` | `0xd42b40` | 6868 | senses | ENQ | H |
| `ChooseEnemy`, `BestEnemy` | profiling scopes | 6868, 6882 | enemy choice | TAF | H |
| `PerformTaskBotUseAbility` | `0x7d8bb0` | 6883 | ability task | SP 11.30-05.38 | H |
| `COND_BOT_REEVALUATE` | `0x182b71e30` (VA) | 6882 | condition name | W `C1-98340.asm` (spot-checked) | H |
| 16 `SCHED_BOT_*` names, `SCHED_WAIT_FOR_REEVALUATE`, `SCHED_MOVE_WITHOUT_GOAL` | section 5.2 | 6882 | schedule symbols | W `Loader-832d00.asm`, `Select-864390.asm` | H |
| 14 `TASK_BOT_*` names, `TASK_WAIT`, `TASK_WAIT_FOR_MOVEMENT` | registration | 6868, 6872 | task symbols | CG; SC72 | H |
| `engage_last_hit_threshold` (`0x182b2c610`), `engage_distance_last_hit_mult` (`0x182b2c630`) | standalone strings | 6868 | loader keys; the short keys `last_hit_threshold`, `last_hit_distance` have no occurrence | T2 `verification.json` | H |
| `"0.1"` (`0x182b7b4e0`), `"0"` (`0x182b268a8`) | AIM_ABILITY and USE_ABILITY task arguments | 6883 | task parameters | SP 11.30-09.19 | M |
| `buy_items`, `buy_mod_nag`, `N_tasks_left` | guided-bot task system `0x869790` | 6882 | guided purchasing | SP 11.28-17.04 | M |
| objective names (table `0x183735d00`): none, attack_t1, defend_lane, defend_zipline, defend_base, attack_t1, attack_t2, push_zipline, attack_lane | Director | 6882 | objective ids 0-8 | REF §5.1 | M |
| `LEVELMASK_BIT_0..15`, `FENTTABLE_*` | only layer-like strings in the DLL | 6883 | shows no collision-layer name table exists in `server.dll` | SP 11.30-10.09 | M |

## 9. Constants and data values

| Value | Meaning | Where | Source | Conf. |
|---|---|---|---|---|
| 0.2 s | enemy re-pick interval | literal in BestEnemy | A82 (spot-checked) | H |
| 1.75 s | memory seen grace | enemy services `+0x7c` | TAF; VNF | M |
| 0.25 s | senses scan cache | `0xd3d0b0` (6868) | ENQ | M |
| 1600 u | `m_flSightRangePlayers` / `m_flSightRangeNPCs` | brain VData | live-dead audit; SP 11.28-18.05 | M |
| 24 u, 1.0, 0.1 | LOS start offset, sphere radius, minimum radius | pick LOS trace | SP 11.28-18.05 | M |
| 0.75 / 0.5 / 0.25 | hero aim height fractions (normal, tiny, sliding) | aim point | TAF | M |
| 15 | `m_flTurnRate` | brain VData `+0x34c` | TAF | M |
| ÷ 6 | inaccuracy divisor for non-players | AimPerturb | TAF; GH | H |
| 4 | max deliberate-miss attempts | AimPerturb | TAF; adversarial audit F6 | H |
| 0.75 s, 0.5 s, 0.9 | reaction time, LOS grace, aim dot | gun | botcv-6882 | H |
| 1%, 100%, 50%, 1200 u, 0.5 s, 0.75 s | reload thresholds | Reload | TAF | M |
| 300 u, 0.31 s, mod 30 | heavy melee distance, hold, tick slicing | Melee | REF §9 | M |
| 0.4, 1.6, 2 s, 5% HP | roll chance, retreat scale, frequency, damage trigger | roll | REF §9 | M |
| 20% / 15% / 90% HP | retreat thresholds, fountain release | ShouldRetreat, ladder | REF §4 | M |
| 250 u | home radius, push arrival, MinLanePathDistance | VData `+0xc90` (see section 4.5) | REF | M |
| 1300 u | push leg length, MaxPathDistance | VData `+0xc8c` | REF | M |
| 2000 u, 394 u | defend-base radius, defend stand distance | VData `+0xcbc`; `enemy_hero_engage_distance` 10 m | REF §6.1; SP 11.28-18.07 | M |
| 1200 u | attack leash | VData `+0xcb8` | REF §6.2 | M |
| 787 u | flag F radius (20 m) | `teamsense_pushed_range` | REF §5.1 | M |
| 8 min | front laning phase | `citadel_trooper_laning_gold_rules_end_time` | REF §5.2 | M |
| 128 u, z + 8, 2000 u | front lift, trace start offset, trace length | ground drop | SP 11.30-10.09 | M |
| ±200 u | stand side offset | `engage_lane_side_dist` | REF §5.2 | M |
| 236 u, 276 u, 1-3 | SafeSpot target radius, safety radius, samples | profile | REF §5.2 | M |
| 511.8 u, 1614.2 u | SafeSpot query radii Q1, Q2 | `0x80b9e0` | SP 11.28-19.53 | M |
| `0x12727`, `0x0c0c`, flags `0xc` | unit-query type masks Q1, Q2 and flags | `0x80b9e0` | SP 11.28-19.53 | M |
| `0xc` (types) | flag F query: BOSS_FRIENDLY or BUILDING_FRIENDLY | `0x84f340` | SP 11.28-19.53 | M |
| `0x1041` | pick LOS trace mask | `0xd52fa0` | SP 11.28-18.05, 18.09 | M (layer names U) |
| `0x3011` | ground-drop trace mask | `0xc65da0` | SP 11.30-10.09 | M (layer names U) |
| `0x20000` | nearest-nav query mask at the zipline call | `0x54de00` | SP 11.30-10.29 | M |
| 10,000 u | nearest-nav max distance | `0x54de00` callers | SP 11.28-17.58 | M |
| 32 u, 1.5 s, 3 s, 30 s, 30 attempts | stuck distance, time, airborne time, major time, major attempts | brain constructor | MZ | M |
| 400 u, 0.2, 0.3, 0.3 s | recovery probe length, score threshold, random threshold, retry | `0x86f910` | MZ | M |
| 0.175 s | zipline hold gate | `m_flMinButtonHoldTimeToActivate` | MZ | M |
| 1181.1 u | "30 m" enemy clearance and ride-attack range (30 ÷ 0.0254) | `0x81e3f0`, `0x856a0a` | SP 11.28-19.43 | M |
| 48 u | the only decoded navigator arrival radius (no tolerance) | navigator | SP 11.30-08.45 | L |
| 32 | `NavGoalTolerance` | brain VData | MZ | M |
| 0.1 s | AIM_ABILITY wait | task argument | SP 11.30-09.19 | M |
| 0.85, 800, 70% | ability window, minimum cast range, friendly HP skip | ability chooser | REF §10 | M |
| 360 | literal multiplier on `late_game_time_minutes` | Director | REF §5.1 | M |
| 40 s | minimum time between lane changes | ChangeLane `0x807260` | REF §5.3 | M |
| `(entity index mod 32) ÷ 32 × 0.5 s` | shop stagger | shop think | REF §13 | M |
| +236 u/s | unseen run-speed assist (6 m default) | `0x826e40` | SP 11.28-14.04 | M |
| 39.3701 u per m | metres to units (÷ 0.0254) | `0x3d75e0` | SP 11.28-19.43 | M |
| JumpMaxRise 350, AirJumpMin 200, JumpMaxDrop 1024, JumpMaxDist 200, JumpMinDist 50, ClimbUpCost 32 + 0.5 per unit, FaceTargetDistance 1200 | authored nav parameters; consumers not decoded | `npc_player_bot_brain` | MZ | M |


## 10. Gaps in this map

1. No RTTI or vtable address was recorded for `CAI_CitadelEnemyServices`, and no 6882 or 6883 RTTI dump exists for any class except the brain's primary vtable.
2. The navigator class at brain `+0xed0` is not tied to `CAI_CitadelPlayerBotNavigator`; the motor's owning offset is not recorded.
3. Condition ids `0x183769d04`, `0x183769d1c`, `0x183bfef18`, `0x183bfef1c`, `0x183bfeed4`, `0x183bfeef0` have no verified names.
4. Collision-layer names for masks `0x1041`, `0x3011` and `0x20000` are not in `server.dll` and were never established.
5. Several labels conflict between team documents: `0x868b10` (aim admission or retreat helper), `0xc3f1a0` (nearest lane node or zipline node finder), the ground-drop entry (`0xc66160`, `0xc66170`, `0xc661b0`), `0x5feb80` (validity test or CollectConditions), brain vtable `+0x1058` (priority wrapper or relationship test), pawn `+0x10e0` (ability container or special state), and the owner of offsets `+0xc78` to `+0xcbc` (brain or brain VData).
6. The 6883 equality of IsBotMatch, the home point and the difficulty constructor is asserted in mail but UNRESOLVED in the saved comparison.
7. Build 6890 (installed) has not been mapped.

## Appendix A. Build 6868 functions with Ghidra pseudo-C exports (n4, 70 functions)

Source: `2026.11.25-23.58_effort_modern-game-decompilation/analysis/2026.11.26-00.38.05-native-call-graph/node-index.tsv`. Labels are n4's analyst purposes, not Valve names (except where Valve's profiling string gives the name). Bytes of every export matched the original DLL (n8 cross-check receipt, `binary/callgraph/n8-ghidra-crosscheck.json`). Establishment: decompile (bounded, analyst-seeded). Confidence of the label: M unless stated in the main tables.

| RVA (6868) | Analyst label | Pseudo-C file (relative to the node index folder) |
|---|---|---|
| `0x831f50` | PhysicsSimulate | `exports-reviewed/rva-00831f50.c` |
| `0x822580` | InputOrchestration | `exports-reviewed/rva-00822580.c` |
| `0x82f4a0` | CombatDecision | `exports-reviewed/rva-0082f4a0.c` |
| `0x84c450` | AimUpdate | `exports-reviewed/rva-0084c450.c` |
| `0x8036d0` | DifficultyAimError | `exports-reviewed/rva-008036d0.c` |
| `0x830af0` | GunGate | `exports-reviewed/rva-00830af0.c` |
| `0x7e0080` | SerializeInput | `exports-reviewed/rva-007e0080.c` |
| `0x7e5720` | ResetScratch | `exports-reviewed/rva-007e5720.c` |
| `0x609830` | GatherConditions | `exports-reviewed/rva-00609830.c` |
| `0x60a310` | InheritedSensesDispatch | `exports-reviewed/rva-0060a310.c` |
| `0xd42b40` | PerformSensing | `exports-reviewed/rva-00d42b40.c` |
| `0xd3d0b0` | CachedRadialQuery | `exports-reviewed/rva-00d3d0b0.c` |
| `0xc45b60` | SpatialQuery | `exports-reviewed/rva-00c45b60.c` |
| `0xc39800` | LOSModeDispatch | `exports-reviewed/rva-00c39800.c` |
| `0xd3fa20` | NPCRecordRefreshDispatch | `exports-reviewed/rva-00d3fa20.c` |
| `0xd4d920` | EnemyRecordRefresh | `exports-reviewed/rva-00d4d920.c` |
| `0xd46120` | EnemyRecordCleanup | `exports-reviewed/rva-00d46120.c` |
| `0x5e1970` | ChooseEnemy | `exports-reviewed/rva-005e1970.c` |
| `0xd49fa0` | EnemyDecision | `exports-reviewed/rva-00d49fa0.c` |
| `0xd2b430` | BestEnemy | `exports-reviewed/rva-00d2b430.c` |
| `0xd35440` | CandidateCollector | `exports-reviewed/rva-00d35440.c` |
| `0x7ffdb0` | IntegerPriorityWrapper | `exports-reviewed/rva-007ffdb0.c` |
| `0x7ff430` | TargetPriority | `exports-reviewed/rva-007ff430.c` |
| `0xd48580` | VisiblePreferenceSelector | `exports-reviewed/rva-00d48580.c` |
| `0x6127e0` | SetEnemy | `exports-reviewed/rva-006127e0.c` |
| `0x62c4c0` | EnemyServicesSetter | `exports-reviewed/rva-0062c4c0.c` |
| `0x5f2cd0` | GetNewSchedule | `exports-reviewed/rva-005f2cd0.c` |
| `0x6edc90` | GetScheduleOfType | `exports-reviewed/rva-006edc90.c` |
| `0x6f6eb0` | SetSchedule | `exports-reviewed/rva-006f6eb0.c` |
| `0x83f970` | BrainScheduleSelection | `exports-reviewed/rva-0083f970.c` |
| `0x80acb0` | BotScheduleDefinitions | `exports-reviewed/rva-0080acb0.c` |
| `0x7aabd0` | PathToEnemyTask | `exports-reviewed/rva-007aabd0.c` |
| `0x848cc0` | PathTaskHelper | `exports-reviewed/rva-00848cc0.c` |
| `0x82fa50` | MovementInput | `exports-reviewed/rva-0082fa50.c` |
| `0x803e20` | AimTargetSource | `exports-reviewed/rva-00803e20.c` |
| `0x844540` | AimEnemyPredicate | `exports-reviewed/rva-00844540.c` |
| `0x7faa30` | OrbTargetSubstitution | `exports-reviewed/rva-007faa30.c` |
| `0x804160` | EnemyChangeElapsed | `exports-reviewed/rva-00804160.c` |
| `0xc39e20` | GunVisibilityRoot | `exports-reviewed/rva-00c39e20.c` |
| `0xc39910` | VisibilitySamples | `exports-reviewed/rva-00c39910.c` |
| `0xc39670` | VisibilityTrace | `exports-reviewed/rva-00c39670.c` |
| `0x82ec80` | AbilityCandidate | `exports-reviewed/rva-0082ec80.c` |
| `0x830430` | ParryGate | `exports-reviewed/rva-00830430.c` |
| `0x830110` | MeleeGate | `exports-reviewed/rva-00830110.c` |
| `0x830f10` | ReloadGate | `exports-reviewed/rva-00830f10.c` |
| `0x8311c0` | CombatMovementAction | `exports-reviewed/rva-008311c0.c` |
| `0x5e0ce0` | NPCThinkVectorAndOwnerDispatch | `exports-reviewed/rva-005e0ce0.c` |
| `0x609ff0` | PerformNPCThink | `exports-reviewed/rva-00609ff0.c` |
| `0x611370` | NPCThinkGatherAndSchedule | `exports-reviewed/rva-00611370.c` |
| `0x7fc6e0` | BrainGatherConditionsOverride | `exports-reviewed/rva-007fc6e0.c` |
| `0xd33610` | CitadelGatherConditions | `exports-reviewed/rva-00d33610.c` |
| `0x6f35a0` | MaintainSchedule | `exports-reviewed/rva-006f35a0.c` |
| `0x6ee210` | StartTaskDispatch | `exports-reviewed/rva-006ee210.c` |
| `0x6ef5c0` | InstallNewSchedule | `exports-reviewed/rva-006ef5c0.c` |
| `0x609cb0` | AlternateGatherConditions | `exports-reviewed/rva-00609cb0.c` |
| `0x60bfe0` | InheritedSlot487 | `exports-reviewed/rva-0060bfe0.c` |
| `0x1d72c80` | UpdateLastKnownNav | `exports-reviewed/rva-01d72c80.c` |
| `0x60c190` | PostThinkFlagSetter | `exports-reviewed/rva-0060c190.c` |
| `0x81a2b0` | PhysicsInputPathPredicate | `exports-reviewed/rva-0081a2b0.c` |
| `0x84f6a0` | BrainNPCThinkVirtual370 | `exports-reviewed/rva-0084f6a0.c` |
| `0x6148f0` | ThinkScheduleSuppressionPredicate | `exports-reviewed/rva-006148f0.c` |
| `0x836df0` | TaskCallbackMapBuilderSlot398 | `exports-reviewed/rva-00836df0.c` |
| `0x8040f0` | TaskCallbackMap | `exports-reviewed/rva-008040f0.c` |
| `0x60a330` | TaskNameCallbackDispatcher | `exports-reviewed/rva-0060a330.c` |
| `0x7febc0` | PathEnemyGoalBuilder | `exports-reviewed/rva-007febc0.c` |
| `0x5c43a0` | GenericWaitForMovementTask | `exports-reviewed/rva-005c43a0.c` |
| `0x7aa970` | AimAbilityTask | `exports-reviewed/rva-007aa970.c` |
| `0x7aaa00` | UseAbilityTask | `exports-reviewed/rva-007aaa00.c` |
| `0x6edb10` | ScheduleLookup | `exports-reviewed/rva-006edb10.c` |
| `0x5f7340` | ClassScheduleTranslation | `exports-reviewed/rva-005f7340.c` |

## Appendix B. Build 6882 function dumps behind the targeting, aim, fire and movement decodes (n8, 59 files)

Source folder: `2026.11.25-23.37_effort_native-bot-reuse/binary/bot-targeting-6882-n8/asm/`. Each file is an objdump listing of one 6882 function, named `<label>-<rva>.asm`. Labels are n8's. Establishment: static read (objdump), remapped from 6868 by masked instruction prefix. Confidence of the label: M, except entries cross-checked in the main tables.

| Label | RVA (6882) |
|---|---|
| AbilityCandidates | `0x853a40` |
| AimAdmission | `0x868b10` |
| AimPerturb | `0x82d050` |
| AimTargetSource | `0x82d7a0` |
| AimUpdate | `0x8705d0` |
| AttemptPrune | `0x8004a0` |
| BaseAimPoint | `0x1d66420` |
| BestEnemy440 | `0xd47310` |
| BrainCtor | `0x7fb1e0` |
| CandidateBuilder | `0xd51360` |
| CandidateCleanup | `0xd62150` |
| ChooseEnemy | `0x5e7ba0` |
| CombatDecision | `0x854260` |
| Compare | `0xd45350` |
| DesiredDir | `0x82ab70` |
| EnemySvcInsert | `0xd69a30` |
| FVisible210 | `0xd4eac0` |
| GetEnemy | `0x5f6000` |
| GunAttack | `0x8558b0` |
| GunTraceB | `0xc5df80` |
| GunTraceC | `0xc5dce0` |
| MantleReady | `0x80d290` |
| Melee | `0x854ed0` |
| MoveAction | `0x855f80` |
| MoveTaskPred | `0x8411d0` |
| NPCAimPoint | `0xd474c0` |
| OrbTarget | `0x823a00` |
| OtherSelector | `0xd935a0` |
| Parry | `0x8551f0` |
| PawnAimPoint | `0x8088c0` |
| PerformSensing | `0xd5eb70` |
| PickVisible | `0xd64670` |
| PickVisible524 | `0xd64670` |
| PriorityEvaluator | `0x828310` |
| PriorityWrapper523 | `0x828c90` |
| Reload | `0x855cd0` |
| ReselectGate | `0xd66090` |
| SameTeam521 | `0x80d610` |
| ScratchReset | `0x80ec20` |
| Serialize | `0x8092c0` |
| SetEnemy | `0x618a10` |
| SimpleGate | `0x841270` |
| Slot518 | `0xd532e0` |
| Slot518Inner | `0xd52fa0` |
| Slot543 | `0xd65770` |
| Sort | `0xd43790` |
| StuckEval | `0x80e700` |
| StuckRecover | `0x86f910` |
| UpdateInputCommands | `0x848440` |
| UpdateMovement | `0x854810` |
| ValidEnemy | `0xd56e70` |
| ZipDetach | `0x3cf490` |
| ZipExecute | `0x81fb90` |
| ZipHoldGate | `0x4b7a60` |
| ZipInput | `0x4999e0` |
| ZipReady | `0x3c6930` |
| ZipRideAttack | `0x856910` |
| ZipStop | `0x7d9220` |
| ZipWaitMove | `0x8566a0` |

## Appendix C. Working dumps behind the replica specs (n8, `_scratch/valve-replica/work/`)

Each `.asm` file is an objdump listing named `<short label>-<rva>.asm`; `.c.txt` files are n8's hand notes, not decompiler output. Most are 6882 reads; specs dated 2026.11.30 read the bot-6883 copy, where 56 of 59 compared functions sit at the same RVA. Many short labels (A1, C3, J4 and so on) are only meaningful together with the spec that cites them; their meaning is not restated here. Establishment: static read. Confidence of meaning: L unless the function appears in the main tables.

| Short label | RVA |
|---|---|
| A1 | `0x73b4b0` |
| A2 | `0x73b7f0` |
| A3 | `0x73bb30` |
| A4 | `0xa17930` |
| A5 | `0xa6cc90` |
| ALP | `0x8b2b00` |
| AbilA | `0x7d8bb0` |
| AbilB | `0x853a40` |
| AtkPos | `0x827aa0` |
| Attack | `0x81bad0` |
| AttackPush | `0x82d7a0` |
| BCtl | `0x7faac0` |
| BP | `0x809110` |
| BP | `0xa1e7f0` |
| BZ | `0x1ccb2e0` |
| BestEnemy | `0xd47310` |
| BoundRad | `0x6aa880` |
| Buy1 | `0x858a40` |
| Buy2 | `0x859130` |
| Buy3 | `0x877d20` |
| C0 | `0x98500` |
| C1 | `0x98340` |
| C2 | `0x98420` |
| C3 | `0x985e0` |
| C4 | `0x986c0` |
| C5 | `0x987a0` |
| C6 | `0x98260` |
| C6 | `0xc6c880` |
| CB | `0x260af20` |
| CC | `0x55d7b0` |
| CL | `0x260aba0` |
| CS | `0x26090a0` |
| CT | `0x260ac10` |
| Combat | `0x854260` |
| Ctor | `0x7fb320` |
| DefBase | `0x81c350` |
| DirThink | `0x86cba0` |
| DirUpd | `0x7fedc0` |
| EP | `0x89ffe0` |
| EQ | `0xc6a620` |
| EQ2 | `0xc6a630` |
| EngDist | `0x807b30` |
| EvH | `0x851f30` |
| F2 | `0x8a6640` |
| F3 | `0x8a6850` |
| FG | `0x8731e0` |
| FW3 | `0x828310` |
| FW4 | `0x82e4e0` |
| FlagW | `0x82d050` |
| FlagW2 | `0x808180` |
| Front | `0x826a20` |
| FrontUpd | `0x84e3d0` |
| FrontW | `0x82fee0` |
| FrontW2 | `0x841040` |
| G | `0x26f9f0` |
| GF | `0xa1b7f0` |
| GF2 | `0xa1f910` |
| GP | `0x8a88a0` |
| GS | `0xa1bb00` |
| Gate | `0x841270` |
| GetIdol | `0x81df20` |
| H1 | `0x807260` |
| H2 | `0x807ad0` |
| H3 | `0x807740` |
| H4 | `0x8206e0` |
| H5 | `0x82bbd0` |
| H6 | `0x814790` |
| H7 | `0x8076c0` |
| HP | `0xa1e8c0` |
| HasState | `0xe3cbc0` |
| Init | `0x9e690` |
| J0 | `0x84e240` |
| J1 | `0x84d880` |
| J2 | `0x84f340` |
| J3 | `0x84ed40` |
| J4 | `0x84f620` |
| J5 | `0x817090` |
| J6 | `0x872cb0` |
| K1 | `0x797cf0` |
| K2 | `0x7a3690` |
| LN1 | `0x8a7d40` |
| LN2 | `0x8a7ef0` |
| LN3 | `0x8a89b0` |
| LN4 | `0x8a6590` |
| LN5 | `0x8a77d0` |
| LPA | `0x8d26b0` |
| Lane | `0x81da20` |
| LaneUpd | `0x80bb00` |
| Loader | `0x832d00` |
| M1 | `0xa38880` |
| MelMem | `0x825210` |
| Melee | `0x854ed0` |
| NB | `0xc6a620` |
| NF | `0xc3f1a0` |
| NQ | `0x26cc640` |
| NS | `0xc3e0b0` |
| NV | `0x8fd680` |
| OS | `0xd935a0` |
| Orb | `0x823a00` |
| P1 | `0xa378d0` |
| P1s | `0xc6f0f0` |
| P2 | `0xa37890` |
| P2s | `0x864e30` |
| P3 | `0xa37870` |
| P3s | `0xc626c0` |
| P4s | `0x8650c0` |
| PW | `0x828c90` |
| Parry | `0x8551f0` |
| Pick | `0xc74fd0` |
| Pick | `0xd64670` |
| PickTest | `0xd532e0` |
| Pre | `0x865b30` |
| R1 | `0x81f230` |
| R2 | `0x8256c0` |
| R82 | `0x82d930` |
| RG | `0xb8f950` |
| RQ | `0x54de00` |
| RS1 | `0xb8f130` |
| RS2 | `0xb8f200` |
| RS3 | `0xb902f0` |
| RangeTrace | `0xd52fa0` |
| Regen | `0x826dc0` |
| RetIdol | `0x81e200` |
| RetreatA | `0x81dc60` |
| RetreatB | `0x868b10` |
| RetreatPred | `0x8075a0` |
| RollX | `0x7d9150` |
| Run | `0x826e40` |
| S829 | `0x829470` |
| SG | `0x86c8d0` |
| SL | `0x2608740` |
| SafeChk | `0x80aff0` |
| Select | `0x864390` |
| Ser | `0x751ef0` |
| Snap | `0x823360` |
| Stand | `0x829e20` |
| T1 | `0x82bbd0` |
| T2 | `0x83cf80` |
| T253 | `0x253330` |
| T257 | `0x257500` |
| T3 | `0x820a60` |
| T4 | `0x814790` |
| TDE | `0xa1deb0` |
| TQ | `0x1e71a70` |
| Takeover | `0x81bd40` |
| TeamFront | `0x82a2f0` |
| Tick | `0x856d10` |
| VPhysLayers | `0x29e4f0` |
| Val90 | `0x7a30f0` |
| WI | `0x869790` |
| X | `0x98500` |
| X | `0x98880` |
| X8 | `0x8d8640` |
| ZA | `0x3bfc20` |
| ZB | `0x3bf8b0` |
| ZN | `0xc3f1b0` |
| ZU | `0x3bfbc0` |
| ZX | `0xc41720` |
| ZipBase | `0x81e3f0` |

Count: 159 labelled dumps.
