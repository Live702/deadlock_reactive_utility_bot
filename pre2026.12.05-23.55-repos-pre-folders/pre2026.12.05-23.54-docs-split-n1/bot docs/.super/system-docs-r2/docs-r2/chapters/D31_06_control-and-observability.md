**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-12.50
**Updated:** 2026.11.30-14.12
**Purpose:** States what game state the bot system can observe, modify and control, at what granularity, which component holds decision authority per mechanic in each operating mode, and what happens when Valve's native brain is enabled, partially disabled or disabled.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: docs agent E for n1
RM.prov.supersedes: docs/chapters/06_control-and-observability.md (2026.11.30 first edition)
RM.prov.grounding: frozen source 3f7f431 (FirstBot/, src/); run logs bot/logs for runs 7, 107-134, 162-183 (server.log, evidence-completions.jsonl, native-effective-environment.json); 2026.11.25-23.37_effort_native-bot-reuse research (native controls, ai-on settings, perception admission, jump levers, held input, amber hop, run56 hold intent, runs68-70 AP, purchase hook, engine lessons log); root helpers (valve-only baseline, feature matrix, rule-a-standing control runs 168-182); team mailbox archive (grep)
```

# 06 Control and observability

This chapter answers one question for every gameplay mechanic: who decides, who executes, and how fine a lever our code holds. It separates what a run showed from what the source or a binary decode supports, and from what is assumed.

It uses the vocabulary of [chapter 1, section 1.0](D26_01_system-architecture.md#10-valves-code-and-valves-brain). **Valve's brain** is the decision layer; **Valve's execution code** is the navigator, movement executor, aim, fire, cast and purchase routines. The design goal is that our engine decides, the brain is off, and Valve's execution code runs only when our code invokes it. A mechanic violates the goal when the brain is on and decides it, not when Valve's code executes it. Under USER's 2026.11.30 ruling, after the 2026.11.28 replica directive the brain is permitted only as a benchmark (pure-Valve reference games, shadow or observe comparison); the brain running and deciding for bots our code controls is **DRIFT**. Runs before the directive (runs 1 to 133) are labelled by era and not judged as drift. The lead chapters [brain-off movement](D24_00a_brain-off-movement.md) and [brain-off aim, fire, abilities and purchases](D25_00b_brain-off-aim-fire-abilities-purchases.md) cover how each execution piece can run with the brain off.

## Evidence legend

| Tag | Meaning |
|---|---|
| **DEMONSTRATED** | Observed in a game run. The run number and the log file or marker are cited. |
| **SUPPORTED** | Shown by source at `path:line` (relative to the frozen tree `.super/source-3f7f431`), by a binary decode recorded in a research file, or by a unit test. Not observed in a run. |
| **ASSUMED** | Stated by the team or implied by design, without source, decode or run evidence. |
| **UNKNOWN** | No evidence either way. |

Research files cited as `E/<name>:<line>` live in `2026.11.25-23.37_effort_native-bot-reuse/`. Run logs are in `bot/logs/`. A run named `runNNN` refers to the files `bot/logs/runNNN-*`.

## Terms

| Term | Meaning here |
|---|---|
| Native brain | Valve's C++ bot AI object per bot (`CCitadelPlayerBotNPCBrain`, a `CAI_BaseNPC`). It runs a schedule ladder (which activity to do), a navigator (path), a movement executor (turns the path into per-tick stick values and traversal buttons), enemy selection, aim and fire. In this documentation "the brain" means the decision parts (schedule ladder, enemy selection, its own choices to shoot, cast and buy); the navigator, movement executor and aim and fire routines are Valve's execution code. |
| Native AI flag | The single global value behind `Bots.AiEnabled` / `Bots.SetAiEnabled`. It is the game-rules bot-match byte, not a per-bot switch (E/2026.11.26-00.26_research_native-bot-controls-reviewed.md:68,89; SUPPORTED). |
| Usercmd | The per-tick input record a player or bot submits: `Forwardmove`, `Leftmove`, view angles, and three 64-bit button words (`Buttonstate1` held, `Buttonstate2` changed, `Buttonstate3` scroll). Our hook `OnProcessUsercmds` sees and can rewrite each bot's usercmds before the game consumes them (`FirstBot/FirstBot.cs:238-270`). |
| Pre-AbilityThink seam | The `OnAbilityAttempt` event, raised per bot before Valve's ability think. It exposes the raw held/changed/scroll masks and lets us `Block` or `Force` individual buttons (`FirstBot/FirstBot.cs:531-537`). |
| Leash | Our fixture of 6 or 12 owned Infernus bots driven by a persona utility policy (`N5_LEASHING_SLICE=1`). |
| Executor | Who turns our chosen goal into movement on a leash bot: `Ours` (our movement executor), `Valve` or `Delegation` (Valve's navigator, invoked by our `MoveTo`) (`FirstBot/Decision/Fixtures/LeashingFixture.cs:4`). |
| Replica | Our C# re-implementation of Valve's schedule ladder, scheduler and enemy pick (`src/Utility/ValveReplica`), built to the 2026.11.28 directive. In shadow it only logs (benchmark use of the brain); under REPLICA_CONTROL it decides for team 2 alongside the brain, which stays on. |
| DRIFT | Valve's brain running and deciding for bots our code controls, after the 2026.11.28 replica directive (USER ruling 2026.11.30). Benchmark use (pure-Valve reference game, shadow or observe comparison) is not drift. |
| Owned / registered | A bot our fixture added and `LeashingNativeController.Register` took on. Unowned bots (observe seats, team 3 under CONTROL) receive no commands. |

## Summary of findings

1. **Our code never writes native memory.** Every native field read is `Marshal.Read*` on a version-guarded offset (`FirstBot/NativeFieldReader.cs:5-7`, `src/Utility/ValveReplica/ValveNativeFields.cs:3-6`). All control goes through Deadworks calls, usercmd rewriting, the pre-AbilityThink button seam, two ConVars and the global AI flag. SUPPORTED (source scan: no `Marshal.Write`, no unsafe store, no detour in `FirstBot/` or `src/`).
2. **There is no per-bot "brain off" switch.** The AI flag and every `citadel_bot_brain_*` ConVar are global. The only per-bot partial disable that has run is button blocking at the pre-AbilityThink seam (Mantle during Hold). SUPPORTED by source; DEMONSTRATED for the Mantle block (runs 65, 67; see section D).
3. **With native AI ON (every mode since run 135, and runs 5 and 8-106), Valve's brain decides view, aim, fire, ability casts and item purchases for every bot and invokes its own execution code for them; Valve's navigator executes pathing, steering and traversal, toward our goal while our `MoveTo` is in force and toward the brain's own goal otherwise.** Our levers are goal points (`MoveTo`), enemy suggestions (`SetEnemy`), Stop requests, and button masks. This holds under REPLICA_CONTROL too: the source says so in `FirstBot/ReplicaControl.cs:7` ("Valve's own brain keeps running underneath and still owns path finding, steering, view, aim and fire"). Runs 5 and 8-106 are pre-directive and not judged. In REPLICA_CONTROL (runs 168-183) the brain decides for team-2 bots our code controls: **DRIFT**. REPLICA_CONTROL cannot be seated without it, because seating requires native AI on (`src/Utility/ValveReplica/ReplicaSeating.cs:12`).
4. **REPLICA_DISABLE_BUY and REPLICA_DISABLE_ABILITIES switch off only our code.** In run 183, with both set, the six team-2 bots still acquired items (53 inventory-acquisition rows, 24 distinct items) and delivered native ability-cast events. DEMONSTRATED (run183 evidence journal, `N5_NATIVE_ACTION_OBSERVED`, `N5_NATIVE_ABILITY_COUNTS`).
5. **Native AI fully OFF with our code driving did run: run 7 series and runs 107-134** (AI flag read false, guard passed). Our code decided; locomotion axes came from Valve's navigator invoked by our code as a library (`brain.MoveTo` + `brain.ApplyMovement`), and our code supplied goal, view, Attack and Reload. This is the split the design goal asks for in movement. No run had the native AI flag off with our own path follower producing the axes in the leash fixture; that is a fact about the execution route, not a defect. Details in section D.

## A. What we can observe, modify and control

### A.1 Observation (read)

| State item | Source (API or offset) | R/W | Read at | Evidence |
|---|---|---|---|---|
| Own pawn position, velocity, eye position and angles, health, max health, alive, on-ground | Deadworks `CCitadelPlayerPawn` properties | R | `FirstBot/LeashingNativeController.cs:193-195`; `FirstBot/LeashingNativeController.Delegation.cs:25-31` | DEMONSTRATED: every leash run writes them in `N5_DELEGATION_RECEIPT` / trace rows (e.g. run183). |
| Weapon range, bullet damage, cycle time | Schema `CCitadel_Ability_PrimaryWeapon.VData.m_mapWeaponInfos` | R | `FirstBot/LeashingNativeController.cs:197-200` | SUPPORTED. |
| Other entities: heroes, troopers, structures, camps, souls, breakables | `Entities`, `CBaseEntity.FromHandle`, inventories (`NativeCandidateInventory`, `StructureIdentityInventory`) | R | `FirstBot/FirstBot.cs:98-103,182`; `FirstBot/PolicyPerception.cs` | DEMONSTRATED (perception audit files of every leash run). Our own visibility rules sit on top (chapter [04](D29_04_our-implementation.md)). |
| Navigation mesh queries | `Nav.GetNearestPoint`, `Nav.GetRandomPoint`, `GlobalNav.FindPath` | R | `FirstBot/LeashingNativeController.cs:650-660`; `FirstBot/FirstBot.cs:108-119` | DEMONSTRATED (path rows, reason 110-113, in leash traces). |
| Native brain: current schedule name, current task index, `m_hEnemy` | `brain.Schedule`; schema `CAI_BaseNPC.m_Scheduler.m_ScheduleState.m_nCurTask`; `brain.Enemy` | R | `FirstBot/NativeBrainObserver.cs:614,759-761` | DEMONSTRATED: run183 `N5_REPLICA_CONTROL_STATE` rows carry `nativeSchedule` (e.g. `SCHED_FORCED_GO`). |
| Native goal slot (stand/defend point), pending ability, re-evaluate flag, last ability time, held and pressed button masks | Raw offsets brain +0x1714, +0x1890, +0x1898, +0x1880, +0x1730, +0x1738 | R | `src/Utility/ValveReplica/ValveNativeFields.cs:9-15`; `FirstBot/NativeFieldReader.cs:34-45` | SUPPORTED (static decode; reads refused unless `steam.inf` ServerVersion is 6882 or 6883, `ValveNativeFields.cs:16,202`). |
| Bot lane objective, working and assigned lane, last lane change, recent damage, next roll, unseen flags, orb target, takeover byte/time, gate fields | Raw offsets on `m_pBot` (pawn schema +0x1f00) +0x4988 to +0x4be0 | R | `src/Utility/ValveReplica/ValveNativeFields.cs:18-43`; `FirstBot/NativeFieldReader.cs:57-64` | SUPPORTED. The working-lane read feeds `N5_REPLICA_WORKING_LANE`. |
| Brain condition bits (see enemy, enemy LOS, occluded) | Schema `CAI_BaseNPC.m_Conditions`, 4 x u32 | R | `ValveNativeFields.cs:21-25`; `NativeFieldReader.cs:73` | SUPPORTED; bit positions marked "EXACT only after n9's check" in source. |
| Native enemy memory and seen list | `m_pEnemyServices` +0x50/+0x58/+0x60/+0x78/+0x7c; `m_pSenses` +0x100/+0x108/+0x118 | R | `ValveNativeFields.cs:28-46`; `NativeFieldReader.cs:82-106` | SUPPORTED, with plausibility checks that drop a whole read on failure. |
| Zipline ability state | Schema `CCitadel_Ability_ZipLine.m_flDamagedTime`, `m_eAttachState` | R | `ValveNativeFields.cs:154-155` | DEMONSTRATED: native riding observed in run 72 (E/2026.11.27-07.44_spec_zipline-native-ride-guard.md:21). |
| Bot ConVars (21 names, incl. `citadel_bot_brain_disable_*`, `force_schedule`, `bot_puppet`, `citadel_bot_shop`, `citadel_bot_use_ability`) | `ConVar.Find(name)` | R | `FirstBot/NativeResearchReadback.cs:10-31` | DEMONSTRATED: `N5_NATIVE_SETTINGS_READBACK` before/restored rows, run183 server.log. |
| Native AI flag | `Bots.AiEnabled` | R | `FirstBot/LeashAiGuard.cs:34` | DEMONSTRATED: `N5_LEASH_AI_GUARD` rows (run109: 224 rows, `aiByte:false`; run183: 126 rows, `aiByte:true`; 0 failures in both). |
| Inventory, ability upgrades, item ownership, wallet | `AbilityComponent.Abilities`, `UpgradeBits`, `IsItem`, `GetCurrency` | R | `FirstBot/LeashingNativeController.NativeAim.cs:317-332` | DEMONSTRATED (run183, 206 `N5_NATIVE_ACTION_OBSERVED` rows). Polling; not proof of who bought. |
| Combat and cast events: GunFired, BulletCreated/Hit, DamageTaken, AbilityCastStarted/PreExecuted/Executed | `OnModifierEvent` | R | `FirstBot/LeashingNativeController.NativeAim.cs:335-378` (this path runs only with native aim, `FirstBot/LeashingNativeController.cs:729`; other observers also log cast events in AI-off runs) | DEMONSTRATED (run183 `N5_NATIVE_ABILITY_COUNTS`; ability names often `UNKNOWN: native ability handle unresolved`). |
| Native usercmd content (axes, yaw, button words) | `CCitadelUserCmdPB` in `OnProcessUsercmds` | R | `FirstBot/ValveAimResearchAdapter.cs:80-121` | DEMONSTRATED with a caveat: in run 5.5b all 124,833 command receipts had no button block (E/2026.11.26-03.04_reference_engine-lessons-log.md, EL009). Button content of the PB form is therefore not a reliable observation channel. |
| Raw ability-think button masks | `AbilityAttemptEvent.HeldButtons/ChangedButtons/ScrollButtons` | R | `FirstBot/LeashingNativeController.HoldMantleBlock.cs:27`; `FirstBot/LeashingNativeController.OwnArrival.cs:57` | DEMONSTRATED: Mantle observed only in the scroll word in all 86 rise brackets of run 58 (E/2026.11.27-05.25_research_amber-hop-raw-mask-root-cause.md:25). |
| Game state, clock, winning team; native `m_eGameState`; idle-timer fields | `GameRules`; schema proxy; raw GameRules offsets | R | `FirstBot/RecordOnlyControl.cs:12-13`; `FirstBot/NativeBrainObserver.cs:357-365`; `ValveNativeFields.cs:37` | SUPPORTED; run 150 showed the Deadworks enum and Valve's state disagree (source comment `NativeBrainObserver.cs:358`). |
| Native purchase request and completion | `OnNativePurchase` (patched framework only) | R/W | `FirstBot/PurchasePortIntegration.Patched.cs:5-16` | Not compiled in any run (E/2026.11.27-04.10_research_native-purchase-hook-source-only.md:20-28). UNKNOWN at runtime. |

### A.2 Modification and control (write)

| Lever | API | Scope | Called at | Evidence of effect |
|---|---|---|---|---|
| Native AI on/off | `Bots.SetAiEnabled(bool)` | Global (all bots) | `FirstBot/FirstBot.LeashingFixture.cs:69`; `FirstBot/FirstBot.ObserveFixture.cs:71`; `FirstBot/LeashAiGuard.cs:32,54`; `FirstBot/FirstBot.cs:127,200,522` | DEMONSTRATED readback (guard rows). What the brain then does: section D. |
| `citadel_solo_bot_match`, `citadel_bot_brain_stop_shooting_los_time` | `ConVar.SetBool/SetFloat` | Global | `FirstBot/LeashAiGuard.cs:31,55` (AI-on leash only) | DEMONSTRATED: run183 guard rows `soloBotMatch:false`, `losGrace:0`. Setting LOS grace to 0 removes Valve's 0.5 s keep-firing grace; it does not enforce LOS (E/2026.11.26-01.15_research_ai-on-settings-preflight.md:30,47). |
| Spawn and lane | `Bots.Add(hero, team, position, difficulty, assignLane:false)`, `pawn.SetBotLane` | Per bot | `FirstBot/FirstBot.LeashingFixture.cs:75,80,88` | DEMONSTRATED (every fixture run, `leash-fixture-created`). |
| Movement goal | `brain.MoveTo(goal, run, tolerance)` | Per bot | `FirstBot/ValveAimResearchAdapter.cs:66-75`; `FirstBot/LeashingNativeController.cs:585` | DEMONSTRATED: run183 STATE rows show `nativeSchedule: SCHED_FORCED_GO` while a replica Move is applied. The receipt is "REQUESTED"; adherence is measured separately. |
| Stop / cancel | `brain.Stop()` | Per bot | `FirstBot/LeashingNativeController.StopSeam.cs:16` | DEMONSTRATED as weak: in run 56, 189 of 199 next-tick samples after Stop still had native horizontal intent, and Valve-executor seats under Hold were never stationary (E/2026.11.27-02.49_research_run56-hold-intent.md:19,57). |
| Enemy | `brain.SetEnemy(entity)` when it differs | Per bot, per frame and per usercmd | `FirstBot/ValveAimResearchAdapter.cs:19-60` | DEMONSTRATED as an assignment that is read back: run183 team-2 frames with a replica enemy showed `m_hEnemy` equal to it in 102,865 of 103,831 compared frames. Because we write it every frame, this is persistence across Valve's 0.2 s re-rank, not independent agreement. Clearing it every tick stopped Valve firing (run 6: 0 GunFired vs 402; EL006). |
| Schedule | `brain.SetSchedule(name)` | Per bot | `FirstBot/LeashingNativeController.Delegation.cs:60` (idle experiment); `FirstBot/LeashingNativeController.ZiplineTravel.cs:198` (zipline) | Idle-hold experiment was closed after a long-hold and damage regression (E/2026.11.26-04.04_spec_movement-adapter-acceptance-decision.md:48; run log not cited there). |
| Locomotion computed by Valve into our command | `brain.ApplyMovement(cmd, lookAt)` | Per bot | `FirstBot/LeashingNativeController.cs:591` (AI-off leash); `FirstBot/FirstBot.cs:294` (probe) | SUPPORTED; overwrites view and button masks, so it is used only on AI-off paths (E/...engine-lessons-log.md EL004:70-74). |
| Locomotion toward a point (Deadworks helper) | `Bots.SetMoveInput(cmd, pawn, target, lookAt, jump)` | Per bot | `FirstBot/LaningController.cs:109,392`; `FirstBot/FirstBot.cs:320` | Legacy lane fixture and movement probe only (AI off). |
| Usercmd axes, view, buttons | Field writes in `OnProcessUsercmds` | Per bot, per usercmd | `FirstBot/FirstBot.cs:247-262` (AI off: whole command); `FirstBot/ValveAimResearchAdapter.cs:80-111` (AI on: axes for executor Ours, buttons masked to Attack and Reload) | AI-on axes DEMONSTRATED for executor Ours (team 2 in runs 57-75). The AI-on button mask's effect is not established (E/...engine-lessons-log.md EL009, EL024). |
| Ability, level-up, Mantle, rune melee, mid-boss fire, zipline dismount buttons | `AbilityAttemptEvent.Block(mask)` / `.Force(mask)` | Per bot, per think | `FirstBot/LeashingNativeController.AbilityPort.cs:64-66`; `.HoldMantleBlock.cs:29`; `.AbilityLevelUp.cs:127-128`; `.Runes.cs:280-281`; `.MidBoss.cs:83`; `.ZiplineTravel.cs:232` | DEMONSTRATED for Mantle block (Hold hops 71/259 in run 57, 0/230 run 65, 0/304 run 67; E/2026.11.27-07.20_research_movement-adapter-noon-verdict.md:23-25). Ability port: see A.3 and section C. |
| Purchase | `Server.ExecuteCommandAsPlayer(slot,"buyitem X")`; `Server.ClientCommand(slot,"buyitem X")`; native hook `e.Block` / `e.ReplacementItem` | Per bot | `FirstBot/LeashingNativeController.Purchases.cs:119-131`; `.Purchases.NativeHook.cs:7-21` | `ExecuteCommandAsPlayer` route DEMONSTRATED failed: `buyitem` unregistered (E/2026.11.26-03.52_research_locket-normal-purchase-and-cast.md:20). Native hook never compiled. Client-command route: section C. |
| Server lifecycle | `Server.ExecuteCommand("quit")`, `Server.Kick`, SourceTV templates | Global | `FirstBot/FirstBot.cs:398,515`; `FirstBot/RecordOnlyControl.cs` | DEMONSTRATED (bounded runs end with `run-ended`). |
| Native memory | none | n/a | no write path in source | SUPPORTED. |

### A.3 What cannot be controlled with present levers

1. **The brain's buying and ability-point spending decisions (brain on).** No master switch is proven; `citadel_bot_shop=0` does not disable autonomous buying, only a nonzero value forces it (E/2026.11.26-01.15_research_ai-on-settings-preflight.md:20,28,55-62). Native AP spending ran ahead of our requests in runs 68 and 70 (at least 79 and 75 tiers autonomous; E/2026.11.27-07.21_research_native-versus-utility-ap-runs68-70.md:19,23). DEMONSTRATED.
2. **Valve's long-stuck teleport.** Fires after 30 s without 32 u progress; no lever disarms it (E/...engine-lessons-log.md EL028:394-402). SUPPORTED, never observed firing.
3. **Persistent hold under AI ON.** `Stop` is a request; the brain decides to resume its own schedule (run 56, run 58 `SCHED_BOT_PUSH_LANE` continued inside our Hold; E/2026.11.27-05.25_research_amber-hop-raw-mask-root-cause.md:29,37). DEMONSTRATED.
4. **Aim and fire under AI ON.** The brain decides them. No code path writes view angles or the Attack bit when native AI is on: `ComposeNative` creates neither (`FirstBot/ValveAimResearchAdapter.cs:77-79`) and `ApplyNativeInput` ends with "NO view write, ApplyMovement, custom aim or firing-proof veto" (`FirstBot/LeashingNativeController.NativeAim.cs:315`). SUPPORTED.

## B. Granularity of control per mechanic

"Finest lever" is the smallest unit our code can set. "Who drives it" is who actually decided and produced the value in the modes that ran. In the cells, "the brain" means Valve's brain decided; "invoked by us" means Valve's execution code ran on our code's request. Column 2 is brain off; columns 3 and 4 are brain on.

| Mechanic | Finest lever available | AI OFF (runs 7, 107-134) | AI ON, executor Ours | AI ON, executor Valve or Delegation (incl. REPLICA_CONTROL) |
|---|---|---|---|---|
| Movement destination | Goal point (`MoveTo`, or our stand) | Our utility picks the point; Valve's navigator, invoked by us, paths to it (`LeashingNativeController.cs:580-591`) | Our utility picks the point | Our utility (or replica) picks the point; the brain's schedule machinery accepts it as `SCHED_FORCED_GO`, and the brain may end it (`GoalDelegationAdapter.cs:180`) |
| Path to the destination | Path (our `GlobalNav.FindPath` legs) | Valve's navigator (`ApplyMovement`), invoked by us | Our path follower `Walk()` (`LeashingNativeController.cs:634-683`) | Valve's navigator, invoked by our `MoveTo` while it is in force and by the brain otherwise |
| Per-tick direction | `Forwardmove` / `Leftmove` per usercmd | Axes computed by Valve's navigator (invoked by us), written by us into the final command | Ours, projected onto Valve's current yaw (`ValveAimResearchAdapter.cs:97-107`) | Valve's movement executor (Delegation leaves the command untouched, `ValveAimResearchAdapter.cs:113-121`) |
| Jump and Mantle | Button bit per usercmd; Block/Force at the ability-think seam | Jump bit copied from `ApplyMovement` (Valve's code, invoked by us); Mantle only under plinth climb; our unstick may add Jump (`LeashingNativeController.cs:597-602`) | Valve's movement executor, but native buttons are masked to Attack and Reload in our final command (`ValveAimResearchAdapter.cs:89-94`); Mantle blockable per bot (J13) | Valve's movement executor |
| Zipline | Schedule (`SetSchedule`) or our ride command | Our trip under `N5_OWN_ZIPLINE` (`LeashingNativeController.cs:532-533`) | Native zipline task via `SetSchedule`, our request into the brain's schedule machinery (`ZiplineTravel.cs:198`); our adapter never exercised in runs 69, 72, 75 (E/2026.11.27-06.52_research_run69-native-zipline-not-evaluated.md) | The brain (replica Yields `SCHED_BOT_ZIPLINING`) |
| View / aim | View angles per usercmd | Ours (`CoupledMotor`, or B-aim under `N5_B_AIM`) (`LeashingNativeController.cs:544-596`) | The brain decides; Valve's aim code executes | The brain decides; Valve's aim code executes |
| Fire | Attack bit per usercmd, gated by our firing proof | Ours (`LeashingNativeController.cs:604-611`) | The brain decides; Valve's fire code executes | The brain decides; Valve's fire code executes |
| Enemy choice | Entity handle per frame (`SetEnemy`) | Our focus (no native enemy used) | Our focus suggested via `SetEnemy`; null lets the brain pick | Same; under CONTROL the replica's pick |
| Abilities | Button Block/Force at the ability-think seam | No ability code on the AI-off leash path (`PlanAbility` is called only in `ApplyNativeAim`, `NativeAim.cs:97`) | The brain; ours only with `N5_ABILITY_PORT=1` (blocks the brain's presses for that bot) | The brain; ours disabled by `REPLICA_DISABLE_ABILITIES` |
| Level-up | Button route via free cursor | none | The brain; ours with `N5_ABILITY_LEVELUP` (source: "UNPROVEN live") | The brain |
| Purchases | Console/client command per item; native hook | Our planner with `N5_BUY` / `N5_BUY_CLIENT_COMMAND` | The brain (always), ours additionally if enabled | The brain; ours disabled by `REPLICA_DISABLE_BUY` |
| Schedule (what activity) | Whole schedule (`SetSchedule`) or a goal that forces `SCHED_FORCED_GO` | Our utility activity; Valve ladder idle (decoded, see D) | Our utility activity for movement; the brain's ladder still runs and resumes | Utility or replica; the brain's ladder runs whenever no request is active |

## C. Decision authority by mode

### C.1 Mode definitions

| Mode | Switches | Native AI | Runs | Era | Brain use under the 2026.11.30 ruling |
|---|---|---|---|---|---|
| M1 Valve-only baseline | no owned fixture; observe fixture adds unowned bots | ON | baseline runs; REF 139-166 (see [05 Run register](../reference/D39_05_run-register.md)) | Baseline runs of every era; REF 139-166 post-directive | Benchmark (permitted): pure-Valve reference |
| M2a Leash, AI OFF | `N5_LEASHING_SLICE=1`, `N5_LEASH_NATIVE_AIM` not `1` | OFF, guarded | run 7 series; 107-134 | Pre-directive (run 7 series, 107-133); run 134 ran after the directive, which let it go ahead | Brain off: no brain use |
| M2b Leash, AI ON ("hybrid") | `N5_LEASHING_SLICE=1`, `N5_LEASH_NATIVE_AIM=1`; executors per team | ON, guarded | 5, 8-106 | Pre-directive (5, 8-106) | Brain on and deciding for owned bots; pre-directive, not judged as drift |
| M3 Observe / shadow | `N5_OBSERVE_FIXTURE=1`, `N5_NATIVE_BRAIN_OBSERVE=1`, `N5_VALVE_REPLICA=1` | ON | 146-166 | Post-directive (146-166) | Benchmark (permitted): shadow comparison. Runs 162-166 requested CONTROL but seated no bot, so the brain decided only for unowned bots |
| M4 REPLICA_CONTROL | M2b + `N5_VALVE_REPLICA=1`, `N7_VALVE_PICK_LOS=1`, `N5_REPLICA_CONTROL=1`; team 2 on Delegation; team 3 unowned native; in 167-183 also `REPLICA_DISABLE_BUY=1`, `REPLICA_DISABLE_ABILITIES=1` | ON for all 12 bots | seated in 168, 170, 172-177, 179, 180, 182, 183 | Post-directive (167-183) | **DRIFT** for team 2: the brain is on and decides for bots our code controls (seating requires native AI on, `ReplicaSeating.cs:12`; Yield and Hold hand decisions to the brain). Team 3 is the Valve reference (`ReplicaSeating.cs:3`): benchmark |

Run-to-mode mapping comes from `bot/logs/*-native-effective-environment.json` (runs up to 134) and the `N5_CONFIG_RECEIPT` line (runs 143-183). Within M2b the executors were: team 2 Ours / team 3 Valve in runs 5, 8-12, 52-58, 65, 67, 71, 74; team 2 Delegation / team 3 Valve in runs 13-40; both Valve in runs 59-106 (except those listed). Runs 162-166 had CONTROL requested and enabled but no leash fixture, so nothing was seated and CONTROL was not applied (`src/Utility/ValveReplica/ReplicaSeating.cs:2`; run 164-166 server logs have no `N5_REPLICA_CONTROL_SEATED`). Run 167 logged `N5_REPLICA_CONTROL_SKIPPED`.

### C.2 Authority matrix

Cell format: decides / executes. **V** = Valve's brain decides, or Valve's execution code runs invoked by the brain. **Vx** = Valve's execution code invoked by our code (our `MoveTo` in force, or our call to `ApplyMovement`). **U** = our utility policy (persona). **R** = replica. **M** = our motor or aim code. **-** = no one (mechanic not exercised). Tags apply to the cell. **DRIFT** marks a cell where the brain decides for a bot our code controls after the 2026.11.28 directive. The "Brain" and "Brain use" rows summarise each column.

| Mechanic | M1 Valve-only | M2a Leash AI OFF | M2b AI ON, Ours exec | M2b AI ON, Valve exec | M2b AI ON, Delegation | M3 Observe/shadow | M4 REPLICA_CONTROL (team 2) |
|---|---|---|---|---|---|---|---|
| Brain | on | off | on | on | on | on | on |
| Brain use (2026.11.30 ruling) | benchmark | none | pre-directive, not judged | pre-directive, not judged | pre-directive, not judged | benchmark | **DRIFT** |
| Schedule / activity | V / V (DEM) | U / U (SUP) | U / U for movement; V ladder still active (DEM run 58) | U / Vx through the brain's schedule machinery (DEM) | U / Vx through the brain's schedule machinery (DEM) | V / V, R logs only (DEM) | R / Vx on Move; V / V on Yield and Hold (**DRIFT**): of 1,916 team-2 selections, Move 632 (33%), Yield 1,155 (60%), Hold 129 (7%) (run183, DEM) |
| Movement goal point | V / V | U / Vx navigator (SUP) | U / M | U / Vx (DEM) | U / Vx (DEM) | V / V | R / Vx on Move frames; V alone on Yield and Hold frames (**DRIFT**) (DEM run183) |
| Path and steering | V / V | Vx (called by us) | M / M (DEM runs 57-75) | Vx while our `MoveTo` is in force, V otherwise | Vx while our `MoveTo` is in force, V otherwise | V / V | Vx on Move frames, V otherwise (**DRIFT** off Move) (SUP `ReplicaControl.cs:7`) |
| Per-tick axes | V | Vx-computed, M writes (SUP) | M (DEM) | as path | as path | V | as path |
| Jump / Mantle | V | Vx jump bit + M climb/unstick (SUP) | V, Mantle blockable by M (DEM runs 65, 67) | as path | as path | V | as path |
| Zipline | V (DEM run 72) | M under `N5_OWN_ZIPLINE` (SUP) | V via `SetSchedule` (SUP; adapter not exercised) | V | V | V | V (replica Yields) (**DRIFT**) |
| View / aim | V (DEM) | M (SUP; see D.3 for run results) | V (DEM) | V (DEM) | V (DEM) | V | V (**DRIFT**) (SUP `ReplicaControl.cs:7`) |
| Fire | V (DEM) | M (SUP; see D.3) | V (DEM) | V (DEM) | V (DEM) | V | V (**DRIFT**) |
| Enemy choice | V | U (focus) / M fires | U suggests via `SetEnemy`, null = V (DEM) | same (DEM) | same (DEM) | V; R logs | R suggests via `SetEnemy`, null = V (**DRIFT** where V picks) (DEM run183) |
| Abilities | V (DEM) | none (SUP) | V; U only with `N5_ABILITY_PORT` (SUP) | V | V | V | V (**DRIFT**) (DEM run183 cast events; ours disabled) |
| Level-up / AP spend | V (DEM runs 68, 70) | none | V; U attempts with `N5_ABILITY_LEVELUP` | V | V | V | V (**DRIFT**) |
| Purchases | V (DEM) | U if `N5_BUY*` (see D.3) | V (DEM), U additionally if enabled | V | V | V | V (**DRIFT**) (DEM run183 acquisitions; ours disabled) |

The M2a column is the arrangement the design goal asks for: our code decides every mechanic, and Valve's navigator executes locomotion only as **Vx**. The M4 column is the opposite case: the replica decides some goals, but the brain is on and decides everything marked **DRIFT**.

Run 183 wrote 2,246 `N5_REPLICA_CONTROL_ORDER` rows: 1,916 for team-2 Delegation actors (632 Move, 1,155 Yield, 129 Hold) and 330 computed-not-applied rows for the unowned team-3 reference bots. Team-2 frame totals at each actor-life's last selection (Delegation executor only): 138,907 frames with an applied Move, 86,526 Yield frames, 2,669 Hold frames of which 607 drifted more than 100 u (counted as the brain moving the bot), 280 frames within 100 u of the Move goal, 109 Move failures (108 adapter-declared refusals, 1 timeout), 3,096 native schedule changes while an order was held (`bot/logs/run183-CONTROL-6v6-3f7f431-6883-1x-evidence-completions.jsonl`, `N5_REPLICA_CONTROL_ORDER` totals). DEMONSTRATED. "Applied Move" means a `MoveTo` was in force; it does not mean the bot followed it: 280 of 138,907 such frames were within the arrival tolerance.

### C.3 Authority diagrams

![Mode 1: Valve-only baseline and observe fixture](../diagrams/e-authority-valve-only.svg)

![Mode 2a: leash with native AI off](../diagrams/e-authority-leash-ai-off.svg)

![Mode 2b: leash with native AI on, three executors](../diagrams/e-authority-leash-native-aim.svg)

![Mode 3: observe with replica shadow](../diagrams/e-authority-observe-shadow.svg)

![Mode 4: REPLICA_CONTROL](../diagrams/e-authority-replica-control.svg)

Read these diagrams with the C.2 matrix. In mode 2a the brain is off and our code calls Valve's navigator. In modes 2b and 4 the brain is on and decides every mechanic the matrix marks **V**; in mode 4 those decisions are **DRIFT**. Modes 1 and 3 are benchmark uses of the brain.

### C.4 Control states of a seated bot

A registered bot moves between host-side control states. These are our bookkeeping, not native states.

| State | Entered when | Who moves the bot | Source |
|---|---|---|---|
| Unowned / native | Added but not registered (observe seats, team 3 under CONTROL) | Valve's brain decides; Valve's execution code executes (benchmark use: observe seats and the team-3 reference) | `FirstBot/FirstBot.LeashingFixture.cs:77-84` |
| Owned, AI off | AI-off fixture, `SetAiEnabled(false)` | Our final usercmd; axes from Valve's navigator, invoked by our code (brain off) | `FirstBot/LeashingNativeController.cs:576-611` |
| Delegated | Utility stand or replica Move; `MoveTo` issued | Valve's navigator executes `SCHED_FORCED_GO` toward our goal, invoked by our code; the brain is on and may end it | `FirstBot/LeashingNativeController.Delegation.cs:43-55` |
| Yielded to Valve | No order yet, Hold/Yield order, invalid or stale intent, or the brain ended `FORCED_GO` | Valve's brain decides through its own schedule (**DRIFT** in post-directive control runs) | `FirstBot/ReplicaControl.cs:266-273`; `GoalDelegationAdapter.cs:82-86,180-187` |
| Held | Arrived within 50 u, or HoldOnly; up to 20 s | Nominally nobody; the brain moved held bots in 607 of 2,669 Hold frames (run183) (**DRIFT**) | `GoalDelegationAdapter.cs:18-22,121-130` |
| Refused | Three reasserts without progress (our adapter's verdict, not a Valve signal) | Valve's brain (**DRIFT** in post-directive control runs) | `GoalDelegationAdapter.cs:172-178` |
| Dead | Pawn not alive; runner yields; new life starts with no order | n/a | `FirstBot/LeashingNativeController.cs:497`; `FirstBot/ReplicaControl.cs:265` |
| Guard stopped | AI guard check fails | Server quits after restoring cvars | `FirstBot/LeashAiGuard.cs:42-46` |

![Control states of a seated bot](../diagrams/e-seated-bot-control-states.svg)

## D. Native brain enabled, partially disabled, disabled

### D.1 Every mechanism found or tried

| Mechanism | Scope | What it does | Used in code | Tried in a run | Result |
|---|---|---|---|---|---|
| `Bots.SetAiEnabled(false)` | Global | Clears the game-rules bot-match byte. Valve's `IsBotMatch` is true if this byte OR `citadel_solo_bot_match` is set, so both must be false (E/...native-bot-controls-reviewed.md:68,89) | `FirstBot.LeashingFixture.cs:69`, guard `LeashAiGuard.cs:35,42` requires byte and solo false | Yes: runs 7, 107-134 | DEMONSTRATED readback; behaviour in D.3 |
| `Bots.SetAiEnabled(true)` | Global | Turns Valve bots on (the default is off without a matchmaking lobby, source comment `FirstBot.ObserveFixture.cs:55-61`) | `LeashAiGuard.cs:32`, `FirstBot.ObserveFixture.cs:71` | Yes: all AI-on runs | DEMONSTRATED |
| `ValveBrainDisabledGate` | n/a (model) | Pure C# model of Valve's gate 0x841270 that decides whether the brain idles: IDLE if a slot-debug ConVar targets another slot, certain bot fields are set, a test ConVar is set, or none of IsBotMatch / game-mode test / 1v1 holds (`src/Utility/ValveReplica/ValveBrainDisabledGate.cs:1-45`) | Evaluated by the observer for the replica's rule 02 (`FirstBot/NativeBrainObserver.cs:342-355`) | It is not a lever; it predicts | SUPPORTED by decode. It predicts that AI off makes the native brain idle. That prediction was not checked by reading the native schedule in an AI-off run (the observer was not enabled in runs 107-134) |
| `LeashAiGuard` | Global check | Every 5 s verifies the expected AI state; AI-on research mode also requires `disable_movement=false`, `disable_attacks=false`, `disable_gun_attacks=0`, `force_schedule=-1`, `bot_puppet=0`; on failure invalidates evidence, restores cvars and quits (`FirstBot/LeashAiGuard.cs:13-47`) | yes | yes | DEMONSTRATED: 0 failed guard rows in runs 107, 109, 118, 125, 134, 183 |
| `citadel_bot_brain_disable_movement` | Global | Native movement-return guard; would also stop Valve-executor bots | Read only; guard requires false | Never set (forbidden by n2; E/...ai-on-settings-preflight.md:22,44) | SUPPORTED only |
| `citadel_bot_brain_disable_attacks`, `_disable_gun_attacks` | Global | Gun gate (int: <0 bypass, 0 follow, >0 block) and general attack gate | Read only; guard requires defaults | Never set | SUPPORTED only |
| `citadel_bot_brain_force_schedule` | Global | Development int; no name-to-index map known | Read only; guard requires -1 | Never set | SUPPORTED only |
| `bot_puppet`, `bot_mimic`, `citadel_bot_test_mode` and test cvars | Global | Debug controls; test cvars force behaviours when nonzero, 0 does not disable | Read only | Never set | SUPPORTED only |
| `citadel_bot_shop`, `citadel_bot_use_ability` | Global | Force when nonzero; 0 does not disable (E/...ai-on-settings-preflight.md:55-62) | Read only | Never set | SUPPORTED only |
| `citadel_bot_brain_stop_shooting_los_time=0` | Global | Removes the 0.5 s LOS grace on firing | `LeashAiGuard.cs:31` | Yes (AI-on leash and CONTROL) | DEMONSTRATED readback |
| `citadel_solo_bot_match=0` | Global | Second input to `IsBotMatch` | `LeashAiGuard.cs:31` | Yes | DEMONSTRATED readback |
| `brain.Stop()` | Per bot | Cancels the current order; Valve may pick another schedule | `StopSeam.cs:16`; Delegation Stop | Yes | DEMONSTRATED ineffective as a hold (run 56) |
| `brain.SetSchedule("SCHED_BOT_IDLE")` | Per bot | Asks Valve to idle | `Delegation.cs:59-60`, `N5_DELEGATION_HOLD_EXPERIMENT` | Experiment 13b | Closed after regression (E/...acceptance-decision.md:48) |
| Pre-AbilityThink `Block` | Per bot, per button | Clears chosen bits from all three button words before Valve's ability think | Mantle block, ability port, level-up, mid boss, rune melee | Mantle block yes | DEMONSTRATED for Mantle (runs 65, 67) |
| Native button mask in `ComposeNative` | Per bot | Keeps only Attack and Reload from the native command in executors Ours and Valve | `ValveAimResearchAdapter.cs:89-94,123-124` | Yes (runs with those executors) | Effect not established: native commands often carried no button block (EL009, EL024) |
| `REPLICA_DISABLE_BUY`, `REPLICA_DISABLE_ABILITIES` | Our code | Force our purchase and ability flags off (`ReplicaControl.cs:38-45`; `PurchasePortIntegration.cs:8-9`; `AbilityPort.cs:9`) | yes | Runs 167-183 | DEMONSTRATED: Valve's brain still decided to buy and cast (run183) |
| Native purchase hook | Per purchase | Block or substitute Valve's purchase for registered actors | `Purchases.NativeHook.cs` behind build define | Never compiled or run | UNKNOWN at runtime |
| Persona emergencies off under CONTROL | Our code | Curse-wave and tower-aggro escapes, utility cancels and threat override disabled for team 2 | `LeashingNativeController.cs:499-500`; `NativeAim.cs:100`; `Delegation.cs:27` | Runs 168-183 | SUPPORTED |

### D.2 Native brain enabled (AI ON)

What our code does: issues goals, enemy suggestions, Stop requests, optional button blocks, and (executor Ours) its own axes. What Valve's brain decides: everything else, including whenever no request is active; it invokes Valve's execution code for those decisions. In post-directive runs with owned bots this is **DRIFT**; the runs cited in items 1 and 2 are pre-directive.

1. The brain decides aim and fire, and Valve's aim and fire code executes them. Native lanes dealt 9,963, 15,618 and 9,618 damage in the movement-adapter comparison (E/...acceptance-decision.md:34-36). DEMONSTRATED.
2. The brain resumes its own schedule inside our holds (runs 56, 58). DEMONSTRATED.
3. The brain keeps our enemy assignment while we keep writing it (run183, 99.1% of compared frames). DEMONSTRATED. The team notes this agreement is circular as evidence of replica fidelity, because the comparison reads back the value we wrote (rule-A helper `:36`). Whether Valve's shots follow that enemy was not measured (E/2026.11.27-01.09_log_target-choice-prototype-ready-held.md:27). UNKNOWN.
4. Under CONTROL, a held Move rarely reaches its goal (280 of 138,907 applied-Move frames inside 100 u in run183) and the brain changed its own schedule 3,096 times while orders were held. DEMONSTRATED. This is the brain deciding for controlled bots in a post-directive run: **DRIFT**. The team's own scoring of runs 168-182 finds our Move order is the active native schedule (`SCHED_FORCED_GO` inside our Move) in 16-62% of team-2 frames, and Valve's own schedule runs the rest (`2026.11.30-11.08_helper_rule-a-standing-and-control-runs-168-182.md:49`). `framesControlled` counts frames with an applied order and overstates control; the team withdrew it as a control measure. Why goals are not reached is outside this chapter (see [05 Replica side by side](D30_05_replica-side-by-side.md)).

### D.3 Native brain disabled (AI OFF) with our code driving

Two run families had the native AI flag off while our code drove the bots.

| Run family | Configuration | Guard evidence | What our code decided and drove | What Valve's execution code did, invoked by our code (brain off) |
|---|---|---|---|---|
| Run 7 series (7, 7b, 7c, 7d) | Leash, AI off, first custom encoder, aim and fire | `N5_LEASH_AI_GUARD` `aiByte:false`, `soloBotMatch:false`, `passed:true` (run7 server.log, first guard row) | Goal, view, Attack | Locomotion through `MoveTo`/`ApplyMovement` (same code path) |
| Runs 107-134 ("B" build) | Leash, `N5_LEASH_NATIVE_AIM=0`, both teams executor Ours, `N5_ABILITY_PORT=1`; `N5_B_AIM=1` from 108, `N5_B_FIRE_ON_TARGET=1` from 115, `N5_OWN_UNSTICK` from 108, `N5_OWN_ZIPLINE` from 110; `N5_BUY=1` only in 110-112 | 5,006 guard rows across the run 107-134 server logs, all `aiByte:false`, `expectedAiByte:false`, `passed:true` (my spot checks: run107 98 rows, run109 224, run118 154, run125 276, run134 185, 0 failures) | Activity and goal point, enemy focus, view angles (`CoupledMotor` / B-aim), Attack and Reload, ability presses through the ability port, own zipline ride and unstick, Jump/Mantle for climbs | Path following, stick values and the Jump bit, computed by `brain.MoveTo` + `brain.ApplyMovement` called from our code (`FirstBot/LeashingNativeController.cs:578-593`) |

Evidence for each claim:

1. **The AI flag was off and stayed off.** DEMONSTRATED (guard rows above). The per-mechanic ConVars were not read back in these runs (guard fields `disableMovement`, `disableAttacks` are null), so their values are UNKNOWN; nothing in the code sets them.
2. **The native schedule ladder was idle.** SUPPORTED only, by the decoded gate (`ValveBrainDisabledGate.cs:2-9`: IDLE when IsBotMatch is false and no game-mode or 1v1 test holds). The observer was not enabled in runs 107-134, so no native schedule was read. No native purchase or native schedule was found in those runs; ability-cast events (run 126: 1,768 AbilityCastStarted, 3,520 AbilityExecuted) carry no ability name, and our ability port was on, so they cannot be attributed. UNKNOWN.
3. **Our view and fire produced play.** The team's demo summary reports three native match ends (run 125 at 22:20, run 127 at 21:26, run 130 at 19:36), aim within 30 degrees on 99.8% of samples in run 120, wave play 74-80% of laning time, and base defence answering 12 of 14 attacks in run 130 (`2026.11.28-07.15_helper_demo-one-pager-mvp.md:21-43`). These figures are DEMONSTRATED as reported by the team; this chapter did not recount them. The earlier run 7b showed no damage from our fire, with a known Attack-bit delivery defect (E/2026.11.26-03.04_reference_engine-lessons-log.md, EL018-H3:518-524).
4. **Gaps reported for the AI-off line:** heroes dealt 0 damage to shrines and Patron in run 130; plinth climbs were rare; zipline full rides were 0 in run 130; late-game face-tanking above the team's limit (`2026.11.28-07.15_helper_demo-one-pager-mvp.md:45-56`). No purchase route worked: `buyitem` was not a registered command (run 110) and the client-command route acquired 0 of 15 attempts in run 112 (`2026.11.28-03.55_user-thinking_ci-option-b-homebrew-brain-mvp.md:102-104`). DEMONSTRATED as reported.
5. **Why the line stopped.** On 2026.11.28 the user ruled that the Valve-brain replica supersedes other work (`2026.11.28-12.52_user-thinking_valve-brain-replica.md:22`); run 134 was stopped at game time 15:00 and B work was held (team mail `2026.11.28-13.30.47_claude-servitor-5_4113196.md`). DEMONSTRATED. Under USER's 2026.11.30 ruling, the directive permitted the brain only as a benchmark from then on; the AI-off line was the one configuration already running with the brain off by the AI flag.

### D.4 Partially disabled

No run disabled one native mechanic while leaving the others on through a native switch. The planned hybrid "movement off, native aim kept" (A2c) was never run; `disable_movement` was forbidden because it is global and may also stop the `ApplyMovement` path (E/2026.11.26-00.26_research_native-bot-controls-reviewed.md:91,169). SUPPORTED. The only partial disables that ran are per-bot button blocks at the pre-AbilityThink seam (Mantle during Hold, DEMONSTRATED) and the AI-on command mask (effect not established). The per-brain aim-disable flag at brain +0x17b8 exists but traversal also uses it, and no code touches it (E/2026.11.28-02.50_research_valve-bot-targeting-aim-fire-6882.md:153). SUPPORTED. Under the design goal a per-mechanic switch is useful only if it stops the brain's decision and leaves the execution code callable by us; the cited research says `disable_movement` may also stop the `ApplyMovement` execution path, and the +0x17b8 flag is shared with traversal execution. Whether any switch separates the two is **UNKNOWN**.

### D.5 Was the native brain ever fully disabled with our code driving?

**Partly.** The native AI flag was off, guarded and read back as off, with our code deciding every mechanic, in the run 7 series and in runs 107-134. DEMONSTRATED.

**No run had the native brain off with our code also producing the locomotion.** In every AI-off leash run, the per-tick movement axes and the Jump bit came from Valve's navigator and movement executor, invoked by our code through `brain.MoveTo` and `brain.ApplyMovement` (`FirstBot/LeashingNativeController.cs:578-593`). Under the design goal this is not a shortfall: our code decided and was the caller, and the brain was off by the AI flag. Whether `MoveTo` with AI off engaged any part of the brain's schedule machinery was not observed (section F, item 1). Our own path follower (`Walk()`, `LeashingNativeController.cs:634-683`) runs only on the AI-ON path with executor Ours. The team's own mail states the same: "'ours + AI off' IS the native mover as a library" (`command/mailbox/archive/2026.11.28-04.22.37_claude-command-2_2612462.md:11`). Our own locomotion with the AI flag off exists only in the legacy lane fixture and movement probe (`Bots.SetMoveInput`, `FirstBot/LaningController.cs:109,392`; `FirstBot/FirstBot.cs:320`), which predate the leash fixture.

**Since run 135 every run has had native AI ON for all bots**, including all REPLICA_CONTROL runs (run182 guard: 172 of 172 rows `aiByte:true`; run183: 126 of 126). In those runs Valve's brain decides aim, fire, casts and purchases for every bot and invokes its execution code for them; Valve's navigator paths and steers, toward our goal only while our `MoveTo` is in force. DEMONSTRATED. For Valve-only reference and shadow runs this is benchmarking. For team-2 bots under REPLICA_CONTROL (runs 168-183) it is **DRIFT**. Runs after 134 that this chapter does not map to a mode are not judged here.

**No run disabled a single native mechanic by ConVar.** Every `N5_NATIVE_SETTINGS_READBACK` row found reads `disable_movement=false` and `disable_attacks=false`. DEMONSTRATED for the runs that carry the readback (5-106, 167-183); UNKNOWN but unset by our code for 107-166.

## E. Where documents disagree with source or runs

| # | Document claim | What source or runs show | Status |
|---|---|---|---|
| 1 | Feature matrix: "movement goes through `GoalDelegationAdapter.cs` and `LeashingNativeController.Delegation.cs`, our homebrew pathing" (`2026.11.30-11.09_helper_feature-matrix-valve-bot-vs-replica.md:37`) and row 4.2 "no Valve code runs on team 2" (`:91`) | The adapter only issues `MoveTo`/`Stop`; "Valve's movement executor owns path finding, stick values/keys, view, traversal and recovery" (`FirstBot/Decision/Motor/GoalDelegationAdapter.cs:33-34`); `FirstBot/ReplicaControl.cs:7`; native AI ON, `SCHED_FORCED_GO` observed (run183) | Contradicted; not corrected in the matrix. The error is a misdescription of the execution route; under the design goal Valve's navigator executing our goals is acceptable. The real defect is native AI ON: the brain decides for team 2 (**DRIFT**) |
| 2 | Feature matrix: aim "goes through `ValveAimMotor.cs`, `LeashingNativeController.BAim.cs`, `NativeAim.cs`" (`:37`, row 3.3 `:87`) | B-aim runs only in the AI-off branch (`FirstBot/LeashingNativeController.cs:549-575`); under CONTROL the AI-on path writes no view and no Attack (`FirstBot/LeashingNativeController.NativeAim.cs:315`). Team mail correction: "in every control run, team 2 aims and shoots with Valve's native aim" (`2026.11.30-11.11.57_claude-command-2_1743658.md`) | Contradicted; corrected in mail only. The brain decides aim and fire for team 2 in every control run (**DRIFT**) |
| 3 | Feature matrix: "The replica drives our bots ... They reach goals" (`:23`) | Run183: 280 of 138,907 applied-Move frames within 100 u of the goal; the "steered" share in the matrix measures whose schedule is active, not steering (rule-A helper `2026.11.30-11.08_helper_rule-a-standing-and-control-runs-168-182.md:49-57`); n2: "arrival at the goal is NOT shown" | Overstated |
| 4 | Feature matrix rows 7.1 and 7.3: "no evidence" on casts and buys (`:97,99`) | Team-2 native casts and item acquisitions with `REPLICA_DISABLE_*` on: run182 (2,096 AbilityCastStarted, 49 acquisitions) and run183 (53 acquisition rows, 24 items) | Evidence exists; it shows Valve casting and buying |
| 5 | Run 168 report: "Move/Hold (replica drives) 3,602 (100%)"; run 165 `framesControlled` read as control | Withdrawn by the team: replica-steered share 19% in 168, 16-62% in 170-182 (`2026.11.30-07.58.24_claude-command-1_863.md:12`; `2026.11.30-06.47.38_claude-command-2`:21) | Corrected |
| 6 | Code-path guide title "How the replica controls the bots" (`2026.11.30-07.23_helper_replica-control-code-path-guide-53595ef-v2.md:91`) | Same guide `:113` says the goal is handed "to Valve's movement executor"; n2 later ruled the build "does not support 'replica controls the bots'" | Title overstates; body is accurate |
| 7 | Demo one-pager: "Our brain moves, aims and fires (Valve's brain off)" (`2026.11.28-07.15_helper_demo-one-pager-mvp.md:32`) | Aim and fire: ours. Moves: locomotion was Valve's `MoveTo`/`ApplyMovement` called by us (`FirstBot/LeashingNativeController.cs:578-593`) | Accurate on who decided (our brain; Valve's brain off by the AI flag). Imprecise on who executed locomotion: Valve's navigator, invoked by our code, which the design goal accepts. First edition called this "partly overstated"; no correction found |
| 8 | Run 5 called "lifelike" (team memory) | Run 5 was AI ON with Valve aim and fire (native-aim leash, run5 effective environment `N5_LEASH_NATIVE_AIM=1`): the brain decided aim and fire and Valve's code executed them | Credit belongs partly to Valve's aim. Run 5 is pre-directive and is not judged as drift |
| 9 | Acceptance decision: "Valve executor driven by our goals" (E/2026.11.26-04.04_spec_movement-adapter-acceptance-decision.md:22) | Run 56: Valve-executor seats under Hold were never stationary (E/2026.11.27-02.49_research_run56-hold-intent.md:19) | Overstated for Hold: with the brain on, the brain kept deciding to move during our Hold |
| 10 | AI-on preflight: final Attack-or-Reload mask "suppresses" other native channels (E/2026.11.26-01.15_research_ai-on-settings-preflight.md:27) | Native commands often carried no button block (EL009); snapshot echoed our own output (EL024) | Not established |
| 11 | Research summary (agent reading of the native-bot-reuse effort only): "no clean AI-off run exists" | That statement is true of the 2026.11.25-26 research files; runs 107-134 later ran AI off with guard proof | Superseded by later runs |

## F. Open gaps

1. **Native schedule during AI off.** Whether Valve's ladder idles with the AI flag off is decoded, not observed. A run with `N5_NATIVE_BRAIN_OBSERVE=1` and AI off would settle it.
2. **Who bought and who cast.** Inventory polling and cast events do not attribute the actor; under AI ON both natives and our ports can press. No buy-disable or cast-disable switch is proven; the native purchase hook was never compiled.
3. **Whether Valve's shots follow `SetEnemy`.** Assignment persistence is shown; fire-target agreement is not measured.
4. **`MoveTo` adoption latency and Stop-to-zero latency.** Not measured in the research files read.
5. **Native button mask effect under AI ON.** Not established because the command button block is often absent.
6. **Per-mechanic ConVar disables.** `disable_movement`, `disable_attacks`, `disable_gun_attacks` were never set; their per-mechanic effect on bots with AI ON is decoded only. They are global.
7. **Long-stuck teleport.** Decoded (30 s / 32 u); never observed; no lever disarms it.
8. **Run 183 totals.** Two lower-bound counts exist and differ: from the last `N5_REPLICA_CONTROL_ORDER` row per actor-life (this chapter: 138,907 applied-Move frames, 86,526 Yield) and from the last `N5_REPLICA_CONTROL_STATE` row (team mail scratch count: 142,361 controlled, 83,869 yielded). Neither includes frames after the last row of each life. Run 183 has not been scored by the team's steering-share method.
9. **Runs 169 and 181** have no seat receipt; run 181 was stopped by the network guard at 1.3 s per team mail.

## Questions for the brain-off chapter

1. With the AI flag off, does `brain.MoveTo` start the brain's forced-go schedule, and do any interrupts or re-selections follow? A run with `N5_NATIVE_BRAIN_OBSERVE=1` and AI off would show it (section F, item 1). **UNKNOWN**.
2. Is there a per-mechanic switch that stops the brain's decision but leaves the execution code callable by our code? `disable_movement` may also stop `ApplyMovement`; the +0x17b8 flag is shared with traversal. **UNKNOWN**.
3. With the brain off, can our code invoke Valve's aim and fire execution, or must our motor (`CoupledMotor`, B-aim) do it, as in runs 107-134? **UNKNOWN**.
4. With the brain off, which purchase route works? `ExecuteCommandAsPlayer` failed (`buyitem` unregistered, run 110) and the client-command route acquired 0 of 15 (run 112); the native purchase hook was never compiled. **UNKNOWN**.
5. With the brain off, do ability presses forced at the pre-AbilityThink seam cast reliably? Cast events in run 126 could not be attributed. **UNKNOWN**.
6. Can a brain-off seating mode for the replica exist, given that the current guard requires native AI on (`ReplicaSeating.cs:12`)? What would carry Hold and Yield without the brain? **UNKNOWN**.

## Related chapters

[01 System architecture](D26_01_system-architecture.md), [02 Valve native bot](D27_02_valve-native-bot.md), [03 Interfaces and interop](D28_03_interfaces-and-interop.md), [04 Our implementation](D29_04_our-implementation.md), [05 Replica side by side](D30_05_replica-side-by-side.md), [07 Status and evidence](D32_07_status-and-evidence.md), [brain-off movement](D24_00a_brain-off-movement.md), [brain-off aim, fire, abilities and purchases](D25_00b_brain-off-aim-fire-abilities-purchases.md), [API inventory](../reference/D36_02_api-inventory.md), [class inventory](../reference/D37_03_class-inventory.md), [flags and modes](../reference/D38_04_flags-and-modes.md), [run register](../reference/D39_05_run-register.md).
