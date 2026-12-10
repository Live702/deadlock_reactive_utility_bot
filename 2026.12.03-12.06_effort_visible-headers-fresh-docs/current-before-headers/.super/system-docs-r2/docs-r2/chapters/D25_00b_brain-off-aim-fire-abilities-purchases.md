**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-14.08
**Updated:** 2026.11.30-14.20
**Purpose:** State, for aim, fire, reload, ability casting, ability level-up and item purchase, how each Valve execution piece can run under our engine with Valve's brain off, what was tested, and where current code drifts onto the brain.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: docs agent H for n1
RM.prov.grounding: frozen source 3f7f431 (FirstBot.cs, LeashingNativeController.cs/.BAim/.NativeAim/.OwnReload/.AbilityPort/.AbilityLevelUp/.Purchases/.Purchases.NativeHook, LeashAiGuard, AbilityButtonAdapter, AbilityLevelUpInputRoute, PurchasePortIntegration, ValveAimResearchAdapter, Decision/Motor/ValveAimMotor, src/Utility/ValveReplica/ValveGun, ValveAim, ValveShopAndAbilities, ValveAbilityRule, ValveBrainDisabledGate, tests/BAim.Tests); bot commit e1fb462 (Locket cast); docs-r2 chapters 01, 02, 03, 06 and reference 02, 06; native-bot-reuse effort and valve-replica specs as summarised by a research fork; run logs 107-134 and 182-183 as summarised by a log fork; USER files 2026.11.27-03.48, 2026.11.27-13.18, 2026.11.28-03.55, 2026.11.28-12.52, 2026.11.30-13.58; demo one-pager 2026.11.28-07.15
```

# Brain-off aim, fire, abilities and purchases

## Evidence legend

| Label | Meaning |
|---|---|
| **DEMONSTRATED** | Seen in a game run. The run and its log are cited. |
| **SUPPORTED** | Shown by source (`path:line` in the frozen source `S` = `.super/source-3f7f431/`), a static decode artifact with its address, or a unit test. Not seen live. |
| **ASSUMED** | Asserted by the team or inferred here, with no artifact that shows it. |
| **UNKNOWN** | Not established either way. |
| **DRIFT** | After the replica directive (2026.11.28, about 12:52), a code path in which Valve's brain decides for, or invokes execution for, bots our engine is meant to control. Benchmark use of the brain (pure-Valve reference games, the replica's shadow or observe comparison) is permitted and is not drift. |

Addresses are RVAs in `server.dll`. "6882" addresses also hold on 6883 unless a 6883 value is given ([native symbol map](../reference/D40_06_native-symbol-map.md), "Build column"). Artifact keys (NBR, A82, SP, REF, TAF) are those of the symbol map.

## Summary

1. **Turning the AI flag off removes Valve's whole per-tick motor, not only the schedule ladder.** The bot tick `0x856d10` tests the brain-disabled gate `0x841270` and, when the gate says idle, skips `UpdateInputCommands` `0x848440`. That one function holds CombatDecision (ability chooser, parry, melee, reload, roll, gun), AimUpdate, movement keys, the command builder and the usercmd post. SUPPORTED (static, 6883; spec 2026.11.30-07.00 §1, §3; `_scratch/valve-replica/work/Tick-856d10.asm`). No AI-off run recorded native state, so it is not DEMONSTRATED.
2. **Valve's gun, reload, aim and ability-choice routines are decisions, and they are reachable only through the brain.** Each has one caller chain, tick → `0x848440` → `0x854260` → leaf (SUPPORTED, whole-text call scan, spec 2026.11.28-19.10). No Deadworks wrapper reaches them. Their output is a bit in a brain field (`+0x1730`, `+0x1738`) or a view angle in the brain (`+0x17a8`/`+0x17ac`) that only the brain's own command builder copies out. Calling them would not execute anything on its own. Their logic is reusable as a decompiled analogue; the execution they feed is not theirs.
3. **The real execution layer is the player input path, and it runs with the brain off.** View angles, Attack, Reload, ability and item buttons in the usercmd are consumed by the pawn, weapon and ability code that serves human players. Our code writes them through Deadworks `OnProcessUsercmds` and `OnAbilityAttempt`. Aim, fire and reload ran this way with the AI flag off in runs 108-134, and seven of those matches ended in a native victory (DEMONSTRATED, guard rows `aiByte:false` in all 28 runs; §1.4). This route is brain-free by construction: no brain routine is on the call path.
4. **Ability casting, level-up and buying have no working brain-free route in the current code.** Our ability planner and level-up planner are called only from the AI-on branch (`S/FirstBot/LeashingNativeController.NativeAim.cs:97-98`). Buying has no route that works on 6882 with the AI off: `buyitem` is not a registered command (run 110) and `Server.ClientCommand` dispatched but bought nothing (run 112: 18 attempts, 0 acquired, 0 souls spent). Every AI-on route that did cast or buy did so because the brain decided.
5. **The brain bought, levelled and cast on its own while our switches said "off".** In runs 182 and 183 (AI on, config receipt `"replicaDisable":{"buy":true,"abilities":true}`), team-2 bots cast (2,096 and 1,831 AbilityCastStarted), acquired items (49 rows over 25 distinct items; 53 rows over 24 items) and, in run 183, upgraded abilities (53 rows), with no purchase, ability-port or level-up row from our code. Those switches turn off only our ports (`S/FirstBot/ReplicaControl.cs:41-44`). DEMONSTRATED. The implication is direct: with the AI on, no switch we have stops the brain choosing casts and items. The prescribed item order and "active casts off, passives kept" can only be ours with the brain off.

![Brain-off execution: our engine drives Valve's execution code through player input; Valve's brain is boxed off](../diagrams/h-brain-off-execution.svg)

## 1. What "brain off" means at the binary level

### 1.1 The switch

`Bots.SetAiEnabled(bool)` writes one game-rules byte (`+0x470` on 6882 and 6883) through the Deadworks offset `BotGetMatchFlagOffset`. Valve's `IsBotMatch` (6882 `0xa37890`, 6883 `0xa378a0`) is true when that byte is set or when `citadel_solo_bot_match` is set. SUPPORTED (REF §9b lines 400-403; n8 mail 2026.11.28-14.27). Our guard therefore requires both to be false (`S/FirstBot/LeashAiGuard.cs:150,157`). The flag is match-wide; there is no per-bot brain switch ([chapter 6](D31_06_control-and-observability.md), D.4).

### 1.2 What the switch stops, as decoded

| Valve code | Gate | Effect with the AI flag off | Evidence |
|---|---|---|---|
| Schedule ladder `SelectSchedule` `0x864390` | rule 2, gate `0x841270` | returns IDLE | SUPPORTED (spec 2026.11.28-18.14; model `S/src/Utility/ValveReplica/ValveBrainDisabledGate.cs:2-9`) |
| Bot tick `0x856d10` → `UpdateInputCommands` `0x848440` | same gate, tested at `0x85715b` | skipped: no CombatDecision `0x854260`, no AimUpdate `0x8705d0`, no UpdateMovement, no command builder `0x8092c0`, no usercmd post `0x1beafa0` | SUPPORTED, 6883, "supported, not tested" (spec 2026.11.30-07.00; n8 mail 2026.11.28-04.24) |
| Bot think and passive gold `0x8731e0` | `IsBotMatch` | returns early | SUPPORTED (W `FG-8731e0.asm:12-14`) |
| Director `0x86cba0`, bot assists | `IsBotMatch` | off | SUPPORTED (REF §9b) |
| Shop think `0x858a40` | caller on 6882 not found | UNKNOWN on 6882. On 6871 its caller is brain maintenance `0x853870`; n8 asserts it does not run with the AI off | SUPPORTED for 6871 (Ghidra); ASSUMED for 6882 (mail 2026.11.28-05.47) |
| Ability-point maintenance (6875 `0x853a60`, choosers `0x86e710`, `0x8749b0`) | not decoded | UNKNOWN whether it runs with the AI off | SUPPORTED as a routine (2026.11.28-00.18 delta doc); gating not found |

What still runs with the flag off: the pawn's own usercmd processing, weapon and ability code, and anything Deadworks calls directly. Deadworks `brain.ApplyMovement` (native `NativeBotGetMoveInput`) calls UpdateMovement `0x854810` directly, outside `0x848440`, and does not call AimUpdate (SUPPORTED, readable-native-button-mask research; n8 mail 2026.11.28-04.24 §4). That is the one existing precedent of a Valve motor routine invoked by our code while the brain is off; it belongs to [brain-off movement](D24_00a_brain-off-movement.md).

### 1.3 The two control routes in the code

| Route | When | Who decides | Who executes | Code |
|---|---|---|---|---|
| **Player-input route** | `N5_LEASH_NATIVE_AIM` unset; guard forces AI off | Our utility engine | Valve's player-side pawn, weapon and ability code, fed by our usercmd | `S/FirstBot/FirstBot.cs:340-368` plans one intent per bot per frame; `:247-269` writes forward/left, view angles and `Buttonstate1-3` into every usercmd of the slot; `S/FirstBot/LeashingNativeController.cs:494-632` composes it |
| **Brain-invocation route** | `N5_LEASH_NATIVE_AIM=1`; guard forces AI on (`LeashAiGuard.cs:136-148`) | Valve's brain, steered by `SetEnemy` and `MoveTo` | Valve's motor, from the brain's own decisions | `S/FirstBot/LeashingNativeController.cs:501` → `LeashingNativeController.NativeAim.cs:95-...`; `ApplyNativeInput` writes no view and no Attack (`NativeAim.cs:315`) |

The second route is the one used by every run since 135, including all REPLICA_CONTROL runs ([chapter 6](D31_06_control-and-observability.md), D.5). After the directive it is **DRIFT** wherever it serves bots our engine is meant to control. Its use in pure-Valve reference games and in the replica's shadow comparison is benchmark use and permitted.

### 1.4 Runs with the AI flag off

Runs 107-134 (build 6882, "Option B") are 28 runs on the player-input route. Every `N5_LEASH_AI_GUARD` row in all 28 server logs reads `aiByte:false`, `expectedAiByte:false`, `passed:true`; none reads true (from 26 rows in run 108 to 367 in run 132; 5,006 in total per [chapter 6](D31_06_control-and-observability.md) D.3). Run 108 also logs `N5_PROBE {"kind":"ai-state",...,"requested":false,"result":true,"observed":false}`. DEMONSTRATED (`bot/logs/run1NN-*-server.log`, one per run).

Every manifest carries `N5_LEASH_NATIVE_AIM=0`, `N5_OWN_RELOAD=1`, `N5_ABILITY_PORT=1`, `N5_ABILITY_LEVELUP=1` and `N5_NATIVE_PURCHASE_HOOK=0`. `N5_B_AIM=1` is set from run 108, `N5_B_FIRE_ON_TARGET=1` from 115, `N5_BUY=1` only in 110-112, and `N5_BUY_CLIENT_COMMAND=1` only in 112.

Seven matches ended natively. Each server log below contains "Citadel: Bosses killed, triggering victory condition" and "Shutting down match - game over". DEMONSTRATED.

| Run | Duration (s) | Winner (team index) |
|---|---|---|
| 109 | 1,109 | 1 |
| 116 | 1,620 | 0 |
| 125 | 1,340 | 1 |
| 127 | 1,286 | 0 |
| 130 | 1,176 | 0 |
| 132 | 1,821 | 1 |
| 133 | 1,518 | 0 |

The demo one-pager lists three of these (125, 127, 130; `2026.11.28-07.15_helper_demo-one-pager-mvp.md:19`) and the run register omits 116 and 132; the logs show seven. Runs 107 and 108 were short and exited without an end; run 134, the staged demo after the directive, still ran AI off and was stopped. [Chapter 1](D26_01_system-architecture.md) (1.0) labels runs 1-133 by their own era rather than as drift; run 134 ran with the brain off, so none of this family is drift.

No AI-off run had the native brain observer on, so no native schedule, pending ability or brain view was read during them (DEMONSTRATED absence, [chapter 6](D31_06_control-and-observability.md) D.3 item 2).

## 2. Per piece

Each subsection answers the same seven questions: (1) Valve routine, (2) how our C# reaches it, (3) preconditions, (4) whether calling it re-engages the brain, (5) what was tested AI-off versus AI-on, (6) the brain-free alternative, (7) unknowns and the cheapest experiment. A **Drift** line states whether the current post-directive code relies on the brain.

### 2.1 Target selection support

| Question | Answer |
|---|---|
| 1. Valve routine | Enemy choice is brain: `ChooseEnemy` `0x5e7ba0` (profile string; re-select block `0x5e80cd`), `BestEnemy` `0xd47310` (6883 `0xd47320`, re-pick deadline `+0x1564 = now + 0.2`), reached from `PerformGatherConditions` `0x60fa60` in the brain think. Installing an enemy: `SetEnemy` `0x618a10`; enemy-services setter 6883 `0x6326f0`. SUPPORTED (symbol map 2.3, H confidence; spec 2026.11.30-05.58 §1). |
| 2. C# path | `CAI_BaseNPC.SetEnemy` → Deadworks `NpcSetEnemy` → native, called by `ValveAimResearchAdapter.TickTarget` only when Valve's enemy differs from ours (`S/FirstBot/ValveAimResearchAdapter.cs:38-43`), from `SetNativeEnemy` (`S/FirstBot/LeashingNativeController.NativeAim.cs:58-92`). On the player-input route there is no native call: our utility picks the focus and `BAimRerankGate` re-ranks when the focus dies or is unseen past 0.5 s (`S/FirstBot/LeashingNativeController.BAim.cs:52-61`). |
| 3. Preconditions | A valid brain object with enemy services (`ValveAimResearchAdapter.cs:27-33`). For `SetEnemy` to have any effect on aim or fire, the AI flag must be on, because only the motor reads the enemy (§1.2). |
| 4. Re-engages the brain? | `SetEnemy` is an input to the brain, not an execution routine. With the AI on the brain's own `ChooseEnemy` re-picks every 0.2 s and can overwrite it ("assignment, not persistence", preflight 2026.11.26-01.15). SUPPORTED. With the AI off it drives nothing: SUPPORTED by inference from §1.2. |
| 5. Tested | AI off: our focus chose targets in runs 108-134 (DEMONSTRATED, `N5_B_RERANK` and `N5_B_AIM` receipts carry our `focus`). AI on: in run 183 all 4,313 `N5_NATIVE_TARGET_RECEIPT` rows read `"status":"no-choice -> native free"`, so the brain chose every enemy for the controlled bots (DEMONSTRATED); run 105 (pre-directive) shows the same for all 76,653 rows. Aim-adapter bakeoff, 46 chosen receipts with 0 post-set mismatches, but only 10 of 12,314 GunFired events while our choice was installed (DEMONSTRATED, NBR `binary/aim-adapter-bakeoff-n8/2026.11.26-16.44_research_full-run-aim-adapter-proof.md`). Whether the brain's shots follow `SetEnemy` is not measured ([chapter 6](D31_06_control-and-observability.md) F.3). |
| 6. Brain-free alternative | Our own target choice feeding our own aim (the B-aim path). Running; DEMONSTRATED AI-off. |
| 7. Unknowns | None blocks brain-off use. `SetEnemy` persistence under AI on matters only for benchmarks. |

**Drift.** Post-directive, `SetNativeEnemy` installs the replica's or our enemy into Valve's brain so that the brain aims and fires (`NativeAim.cs:66-71`; a null choice lets "Valve pick natively", `NativeAim.cs:69,75-81`). This is **DRIFT**: the brain is the caller of aim and fire. In run 183 it went further: no enemy was installed at all, so the brain also chose the targets. The brain-free route is the AI-off focus already used in runs 108-134.

### 2.2 View and aim

| Question | Answer |
|---|---|
| 1. Valve routine | `AimUpdate` `0x8705d0` (6868 `0x84c450`, Ghidra-exported), with aim-target source `0x82d7a0`, per-shot error `0x82d050`, hero aim point pawn vfunc `+0x610` → `0x8088c0`, angle approach `0x80e9f0`. It writes the brain's tracked angles `+0x17a8`/`+0x17ac`, which the command builder `0x8092c0` copies into the usercmd. SUPPORTED (symbol map 2.4; TAF §b). The engine-side consumer of the view is the pawn's usercmd processing, which serves every player. |
| 2. C# path | `AimUpdate`: **not reachable** (one caller, `0x848440`; no wrapper). View execution: our pitch and yaw are written into each usercmd in `OnProcessUsercmds` (`S/FirstBot/FirstBot.cs:258-261`), composed at `S/FirstBot/LeashingNativeController.cs:548-575,596`. |
| 3. Preconditions | For our view: a controlled bot slot with a fresh intent (`FirstBot.cs:250-251`). No brain state is needed. For `AimUpdate`: the AI on and a current enemy. |
| 4. Re-engages the brain? | Our view write: no; the brain is not on the path. Calling `AimUpdate` directly, if a binding existed: it reads the brain's enemy, difficulty record and tracked angles and writes brain fields, so it would act on brain state without the ladder. Whether that re-engages decision code is UNKNOWN; it would not move the view by itself, because its output reaches the game only through the skipped command builder. |
| 5. Tested | AI off: B-aim (`N5_B_AIM=1`) from run 108. Run 120: 0.2% of aim samples beyond 30° (DEMONSTRATED as reported, demo one-pager). Run 118 found aim at the floor (615 samples pitched 30-87° down) and run 109 found pitch creep to -89° from view punch; both were fixed before run 120 (`LeashingNativeController.cs:556-559`; `S/FirstBot/Decision/Motor/ValveAimMotor.cs:45-47`). AI on: the brain's own aim drove every native-aim and REPLICA_CONTROL run. |
| 6. Brain-free alternative | `ValveAimMotor` is a **decompiled analogue** of AimUpdate plus the gun cone and reload ladder, re-implemented from n8's description with Valve 6882 defaults (turn rate 15, yaw × 10, reaction 0.75 s, shot error 3°, no lead, cone 0.9) and one stated divergence (per-shot error re-rolled only once the view settles) (`ValveAimMotor.cs:3-22`). It ran in game on the AI-off route. A second analogue, `S/src/Utility/ValveReplica/ValveAim.cs` (93 lines), is part of the replica and is never called in game. |
| 7. Unknowns | Aim parity with Valve: `N5_B_AIM_PARITY` receipts exist from run 109 on (`BAim.cs:62-96`), but no comparison against a pure-Valve benchmark game is recorded here. Shot error and head chance are unauthored Valve values (`BAim.cs:19-20`). Cheapest experiment: one pure-Valve benchmark game and one AI-off game on the same build, comparing the parity histograms (turn rate, settle time, hits per fire tick). |

**Drift.** On the AI-on route the brain aims (`ApplyNativeInput` writes no view, `NativeAim.cs:315`). Post-directive use for controlled bots is **DRIFT**. The brain-free route is `ValveAimMotor` on the player-input route, DEMONSTRATED AI-off.

### 2.3 Fire

| Question | Answer |
|---|---|
| 1. Valve routine | Decision: `GunAttack` `0x8558b0` (6868 `0x830af0`, Ghidra-exported): weapon present and not reloading, not disarmed, valid target, 0.75 s reaction after a hero enemy change, 0.5 s LOS hold, dot ≥ 0.9; then it ORs `IN_ATTACK 0x1` into `+0x1730` and `IN_ATTACK2 0x800` beyond half range. SUPPORTED. Execution: the pawn and primary-weapon code reading `IN_ATTACK` from the usercmd button state (`CUserCmd +0x70`, masks `+0x78/+0x80/+0x88`). SUPPORTED (NBR `binary/2026.11.26-02.53` engine-button-representation research). |
| 2. C# path | `GunAttack`: **not reachable**. Execution: the Attack bit in `Buttonstate1/2` (`S/FirstBot/LeashingNativeController.cs:607-611`), copied into the native masks by Deadworks' ProcessUsercmds handler (`FirstBot.cs:255-257`). Our gate is the firing proof plus the B-aim reaction and cone (`LeashingNativeController.cs:604-607`). |
| 3. Preconditions | A fresh intent; the first callback consuming it owns the fire bit (`FirstBot.cs:256`). The weapon's own state (clip, reload) applies as for a human. |
| 4. Re-engages the brain? | No. The bit takes the human input path. Side effect: Deadworks replaces the whole button triple, not one bit, so our command must carry every button we want held (SUPPORTED, same research). |
| 5. Tested | AI off: run 107 delivered 0 Attack bits in 180,477 commands because the filter kept Attack only on the decision tick; fixed and unit-tested (`S/tests/BAim.Tests/FireBitDeliveryTests.cs:3-17`). Run 108 confirms delivery three ways (DEMONSTRATED, `bot/logs/run108-*-evidence-completions.jsonl.diagnostics.log`): 720 `N5_B_AIM` samples, 58 with `fire:true` (9 on heroes); the clip falls (26, 23); 578 damage-hook rows with `"ability":"citadel_ability_primary_weapon","damageType":"Bullet"` and 64 `native-applied-damage` rows on troopers. Median `errorDeg` on fire samples is about 0.07° (run 108) and -0.02° (run 109), p90 about 0.45°. Fire-true samples (about one per bot per second, so samples, not shots): run 109 822, 125 1,353 (468 on heroes), 132 1,450 (582 on heroes), and 1,032 to 1,301 in runs 114, 116, 120, 123, 127, 130 and 133 (the runs tallied). Run 109: 97% of our bullet damage requests went to the world entity; the aim point was then moved from origin to body centre (`BAim.cs:105`, `LeashingNativeController.cs:516-520`). The seven native match ends in §1.4 were played with this fire. AI on: brain fire in all native-aim runs. |
| 6. Brain-free alternative | Running: our gate plus the button. A decompiled analogue of `GunAttack` exists twice: inside `ValveAimMotor` (fire cone and reaction, used in game) and as `S/src/Utility/ValveReplica/ValveGun.cs` (`ValveGun.Decide`, never called in game). |
| 7. Unknowns | Hit quality against Valve's: the parity receipt counts primary-weapon damage requests, not applied damage (`BAim.cs:63-65`). Cheapest experiment: as in 2.2. |

**Drift.** Same as aim: on the AI-on route the brain fires. Post-directive use for controlled bots is **DRIFT**. Brain-free route DEMONSTRATED.

### 2.4 Reload

| Question | Answer |
|---|---|
| 1. Valve routine | Decision: `Reload` gate `0x855cd0` (6868 `0x830f10`), writes `IN_RELOAD 0x2000` into `+0x1738`: below 1% clip; below 100% with no enemy; with an enemy, below 50% and the enemy beyond 1200 u, or gone 0.5 s, or not shot for 0.75 s. SUPPORTED, M confidence (REF §9). Execution: the weapon's reload on the Reload button. |
| 2. C# path | `Reload` gate: **not reachable**. Execution: the Reload bit from `OwnReload` (`S/FirstBot/LeashingNativeController.OwnReload.cs:14-43`, `N5_OWN_RELOAD`) or from `BAimReload` (`BAim.cs:23-48`); one owner at a time (`BAim.cs:21-22`). |
| 3. Preconditions | Primary weapon readable (`m_iClip`, `m_bInReload`, VData `m_iClipSize`). |
| 4. Re-engages the brain? | No. |
| 5. Tested | AI off: `N5_OWN_RELOAD` was added because "with the AI OFF nobody presses Reload" (`OwnReload.cs:4-6`); it was on in all 28 runs. `N5_OWN_RELOAD` press counts are above zero in every run from 108 (summed per-life maxima: 50 in run 108, 197 in 109, 330 in 132), and `inReloadTicks` reaches 64 in every run from 108, so the weapon was observed reloading. DEMONSTRATED. AI on: brain reload. |
| 6. Brain-free alternative | Running. `ValveAimMotor.Reload` is the decompiled analogue of `0x855cd0`; `S/src/Utility/ValveReplica/ValveGun.cs` `ValveReload.Decide` is the replica copy, never called in game. |
| 7. Unknowns | `reload_pct` has no decoded reader; "not shot for 0.75 s" (`0x808180`) is not decoded. Neither blocks brain-off use. |

**Drift.** Brain reload on the AI-on route; post-directive use for controlled bots is **DRIFT**.

### 2.5 Ability cast, including targeting

| Question | Answer |
|---|---|
| 1. Valve routine | Decision (brain): chooser `0x853a40` inside CombatDecision picks a castable ability at random and writes pending `+0x1890`, raising `+0x1898`; ladder rule 9 selects `SCHED_BOT_USE_ABILITY`; `TASK_BOT_AIM_ABILITY` (6883 `0x7d8b20`) is a 0.1 s wait with no aiming; `TASK_BOT_USE_ABILITY` / `PerformTaskBotUseAbility` `0x7d8bb0` looks up the ability's button mask (`0x548180`, `0xbd1f10`), ORs it into `+0x1730` or `+0x1738` and clears `+0x1890`. SUPPORTED (specs 2026.11.30-05.38, 09.19; symbol map 2.7). Execution: the ability system acting on the button bits during the pawn's AbilityThink. Targeting is the current view; there is no separate targeting call. SUPPORTED (09.19 spec). A second execution entry exists in Deadworks: `AbilityComponent.ExecuteAbilityBySlot` → `ExecuteAbility` (6871 `0x5A75D0` → `0x5A6B10`; validation at ability vfunc `+0xA20`; 6882 address not found). SUPPORTED (NBR locket research 16.33). |
| 2. C# path | Button route: Deadworks `OnAbilityAttempt` (native pre-AbilityThink hook with held, changed and scroll masks and a forced-buttons output) → `ApplyAbilityPort` (`S/FirstBot/FirstBot.cs:533`; `S/FirstBot/LeashingNativeController.AbilityPort.cs:54-68`) → `Block`/`Force` of Ability1-4 (bits 33-36, `S/FirstBot/AbilityButtonAdapter.cs:7-23`). The intent comes from `PlanAbility` (`AbilityPort.cs:23-51`), which is called **only** from `ApplyNativeAim` (`NativeAim.cs:97`), the AI-on route. `ExecuteAbilityBySlot`: not used by our code (no call in `S`). Legacy fixture: `CombatAbilities.Input` (Infernus, `N5_ABILITY_FIXTURE`) ORs an ability button into the old combat controller's command (`S/FirstBot/CombatAbilities.cs:9-36`; `CombatController.cs:177`), not the leash path. |
| 3. Preconditions | Ability unlocked, off cooldown, not channelling, charges left (`AbilityPort.cs:30-31`); the view on the target for aimed abilities. The `OnAbilityAttempt` hook fires for our seated bots on either route. |
| 4. Re-engages the brain? | Our forced button: no; the ability system consumes it like a player's press. The adapter was designed as a man-in-the-middle that lets through the brain's own presses when our policy approves them (`AbilityButtonAdapter.cs:2-4`); that pass-through mode needs the brain on and the brain choosing. `ExecuteAbilityBySlot`: not brain-called; whether it repeats every input-eligibility check is not proven (NBR 16.33). |
| 5. Tested | AI off (runs 107-134, `N5_ABILITY_PORT=1`): because `PlanAbility` never ran on the AI-off route, the port held no intent and no approval, so `Compose` returned `block = Ability1-4` on every attempt and forced nothing (`AbilityButtonAdapter.cs:19-21`; same wiring at B-era commit `1444742`, `NativeAim.cs:89-90`). SUPPORTED: our code cast no signature ability in those runs, and any native press would have been blocked. Consistent with this, no `N5_ABILITY_PORT` row (emitted only by `PlanAbility`, `AbilityPort.cs:43-50`) appears in any of the 28 run logs (DEMONSTRATED absence). Native ability events still occur with `"ability":null`: run 108 has 49 AbilityCastStarted and 98 AbilityExecuted, run 126 1,768 and 3,520, run 132 15,806 and 31,320. Who caused them, and whether they are weapon, melee or movement abilities, is UNKNOWN. AI on, pre-directive: run 105 (brain choosing targets) logged 135 port requests, 135 forced presses and 72 brain presses passed (lower bound from per-life counters); casts there are a mix of ours and the brain's. AI on, post-directive: runs 182 and 183, with `"replicaDisable":{"abilities":true}` and no `N5_ABILITY_PORT` row from our code, logged 2,096 and 1,831 AbilityCastStarted, 3,547 and 3,140 AbilityExecuted (`N5_NATIVE_ABILITY_COUNTS` final totals, names unresolved). DEMONSTRATED. That is the brain deciding to cast. |
| 6. Brain-free alternative | Our utility's `AbilityIntent` forced through `OnAbilityAttempt`, or written as an ability bit into our usercmd. Status: built, unit-tested (`S/tests/TargetChoice.Tests/AbilityPortTests.cs`), but **not wired** to the AI-off route. The fix is to call `PlanAbility` from `LeashingNativeController.Apply` on the AI-off route. Under the stated requirement (actives off, passives kept; `2026.11.27-13.18_user-thinking_active-casts-off-passives-retained.md`, stage proposed) the AI-off route already meets "actives off": with the brain off nothing presses, and the port blocks Ability1-4. The decompiled chooser (`ValveAbilityChooser`, `ValveAbilityRule` in `S/src/Utility/ValveReplica/ValveShopAndAbilities.cs:56-90`, `ValveAbilityRule.cs`) is replica only and never called in game. |
| 7. Unknowns | (a) Whether a forced press from `OnAbilityAttempt` casts on an AI-off bot: SUPPORTED by the hook's contract; DEMONSTRATED only for blocking (Mantle during Hold). Cheapest experiment: one AI-off bot with `PlanAbility` wired and one ability allowed, counting `AbilityCastStarted` with ability names (`N5_EVIDENCE_PRIORITY=1`, `LeashingNativeController.AbilityEvidence.cs`). (b) The attribution of run 126's unnamed casts: the same named-cast receipt answers it. |

**Drift.** Post-directive, every observed cast by team-2 bots came from the brain (runs 182, 183): **DRIFT**. The port's pass-through of brain presses is drift by design. The brain-free route is our intent forced at `OnAbilityAttempt` with the AI off; it exists but is not wired.

### 2.6 Ability level-up

| Question | Answer |
|---|---|
| 1. Valve routine | Decision (brain): AP maintenance (6875 `0x853a60`, reads `spend_random_ap +0xc8`, then choosers `0x86e710` and `0x8749b0`, both shuffling). Execution: TrainOrUpgrade (6875 `0x8747e0`, 6877 `0x874e60`), training through `0x86f860` and upgrading through `0x7ff330`, which checks and debits AP. Bodies unchanged through 6882; 6882 addresses not found. SUPPORTED (NBR 2026.11.28-00.18 delta research). Player route into it: free-cursor mode plus a fresh ability press → AbilityThink → `0xb87650` → `0xb7e740` → TrainOrUpgrade (6875). SUPPORTED (NBR 2026.11.27-05.45 research). |
| 2. C# path | `PlanLevelUp` (`S/FirstBot/LeashingNativeController.AbilityLevelUp.cs:27-81`) arms an attempt; `ApplyLevelUpCursor` sets `UsingFreeCursor` on the usercmd (`:109-114`); `ApplyLevelUpButtons` forces the press at `OnAbilityAttempt` (`:116-129`). `PlanLevelUp` is called only from `NativeAim.cs:98`, and `ApplyLevelUpCursor` only from the AI-on branch of `OnProcessUsercmdsCore` (`FirstBot.cs:242-245`). So on the AI-off route it is **not reachable as wired**. The console route `upgrade_ability` is dead (unregistered; `AbilityLevelUp.cs:10`). |
| 3. Preconditions | Unspent AP (currency 1), a trained slot, and no hero fight, retreat or hot stove while the free cursor is held (`AbilityLevelUpInputRoute.cs:8-9,30`). |
| 4. Re-engages the brain? | The input route: no; it is the player's upgrade path. Unknown whether the brain's AP maintenance runs independently of the AI flag; if it does, it would level abilities by brain decision even with the AI off. |
| 5. Tested | AI off: not tested. `N5_ABILITY_LEVELUP=1` was set in all 28 runs, but no `N5_ABILITY_LEVELUP` row appears in any of them (the planner never ran on that route), and no level-up evidence of any kind was found (DEMONSTRATED absence of receipts; whether AP was spent by anything is UNKNOWN). AI on, pre-directive: runs 68 and 70 logged 38 and 29 confirmations, but native AP spending ran at the same time, so they are not causal (NBR 2026.11.27-07.21 research); run 105 logged 32 submitted and 32 confirmed through `"route":"input: UsingFreeCursor + forced ability press"`, with the same confound. AI on, post-directive: run 183, with our level-up off, has 53 rows of hero-ability upgrade changes after 5 s (for example `ability_afterburn` to 3 upgrades and `ability_incendiary_projectile` to 3 at about 66.7 s game time). DEMONSTRATED: the brain levelled the abilities. |
| 6. Brain-free alternative | The input route above, moved onto the AI-off route. Status: static-supported, live-unproven (`AbilityLevelUp.cs:11-12`). |
| 7. Unknowns | (a) Whether native AP maintenance is gated by `IsBotMatch`. (b) Whether the free-cursor route upgrades on a fake client. Cheapest experiment for both: one AI-off run, level-up wired, recording AP and `UpgradeBits` per slot for every bot; a bot with level-up disabled is the control (its AP should stay unspent if maintenance is gated). |

**Drift.** With the AI on, AP spending by the brain confounds every level-up; in run 183 the brain did all of the levelling. Post-directive this is **DRIFT** for controlled bots. The requirement to keep passives (Afterburn first, `AbilityLevelUp.cs:77` order "3(Afterburn),1,2,4") needs the AI-off input route.

### 2.7 Item purchase

| Question | Answer |
|---|---|
| 1. Valve routine | Decision (brain): shop think `0x858a40` (siblings `0x859130`, `0x877d20`, read as in-order and guided): gated by a spawned hero (pawn `+0x1370`) and a per-bot stagger, picks one eligible item uniformly at random, decides buy-now. SUPPORTED (specs 2026.11.28-13.04, 17.04). Execution: it formats `buyitem %s` (sites `0x858ff8`, `0x8592aa`, `0x877e40`) and calls pawn vtable slot 391, the pawn client-command parser `0x80f090`, which calls `CCitadelPlayerPawn::BuyItem` `0x809c40` (mode 7); eligibility `0xc71da0`. SUPPORTED (NBR `buy-6882-n8/xref.json`; n8 mail 2026.11.28-05.47). Shop admission: `allow_purchasing_anywhere` (1 in all bot profiles) admits before the shop-zone bit is checked (6871 `0xA04820`; SUPPORTED). |
| 2. C# path | Three routes, none working on 6882 with the AI off. (a) `Server.ExecuteCommandAsPlayer(slot, "buyitem X")` (`S/FirstBot/LeashingNativeController.Purchases.cs:121-125`): only when `buyitem` is a registered command; on 6882 it is not (`PurchasePortIntegration.cs:29`). (b) `Server.ClientCommand(slot, "buyitem X")` (`Purchases.cs:126-132`, `N5_BUY_CLIENT_COMMAND`). (c) The native purchase hook (`Purchases.NativeHook.cs`, `PurchasePortIntegration.Patched.cs`), compiled only with `N5_NATIVE_PURCHASE_PATCH` against a patched Deadworks that is not deployed. The parser `0x80f090` and `BuyItem` are **not reachable**. |
| 3. Preconditions | Pawn joined to its controller, alive, enough souls, item eligible; our policy also requires the native in-shop bit before approving (`Purchases.cs:56-60,98-110`). |
| 4. Re-engages the brain? | The parser and `BuyItem` are player-side executors; calling them does not involve the brain (SUPPORTED). Route (c) intercepts and substitutes **brain-originated** buys: it fires only when the brain's shop think buys, so it needs the brain on and deciding when to buy (NBR 2026.11.27-04.10 research; `Purchases.NativeHook.cs:7-21`). |
| 5. Tested | AI off, runs 110 and 111 (`N5_BUY=1`): `N5_PURCHASE_PORT` reads `"status":"NativePurchaseRouteUnavailable"` and every `N5_PURCHASE_OPTION` row `"NativePurchaseRouteUnavailable;ValveBuyingUnchanged"`; nothing bought. Run 112 (`N5_BUY_CLIENT_COMMAND=1`): 18 `N5_PURCHASE_RECEIPT` rows, all for `upgrade_improved_spirit` (item 3 of the build), each `Dispatched:true, NativeReturned:true, Acquired:false, Reason:"NoMatchedAcquisitionNoAdvance"`; the 16 matching outcome rows read `inShop:true, acquired:false, soulsSpent:0`, wallet 822 before and after. DEMONSTRATED (`bot/logs/run110-*`, `run111-*`, `run112-*` diagnostics). The team's summary of run 112 reads "SEEN 0; 15 of 15 attempts not acquired" and concludes `Server.ClientCommand` is a no-op on a fake client (`2026.11.28-03.55_user-thinking_ci-option-b-homebrew-brain-mvp.md:102-104`); the counts differ from the log tally but the outcome agrees. Runs 113-134 played on starting items with buying off (demo one-pager, "Off for the demo" item 1). AI on, post-directive: runs 182 and 183, with `"replicaDisable":{"buy":true}` in the config receipt and no `N5_PURCHASE_RECEIPT` row from our code, logged 49 item acquisitions over 25 distinct items (game time 66.7-669.7 s) and 53 over 24 items (62.8-620.8 s), all `"policyInput":false`, for example `{"gameTime":62.77,"name":"upgrade_health","isItem":true,"policyInput":false}` (`N5_NATIVE_ACTION_OBSERVED`). DEMONSTRATED. That is the brain deciding to buy, and its picks (for example `medic_bullets`, `rapid_rounds`, `grit`) are not the prescribed build. |
| 6. Brain-free alternative | Our `PurchasePolicy` over the prescribed 19-item build (`Purchases.cs:18`; `2026.11.27-03.48_user-thinking_prescribed-item-build.md`) feeding the player-side parser. It needs one USER-gated Deadworks addition: either a working client-command dispatch for fake clients (`ISource2GameClients::ClientCommand`), or a binding that calls pawn slot 391 with `buyitem <name>`. Status: policy, phase option and receipts built and unit-tested (`S/tests/PurchasePort/Program.cs`); the native route is missing. The decompiled `ValveShop.Choose` (`S/src/Utility/ValveReplica/ValveShopAndAbilities.cs:12-55`) is a replica of the brain's random choice, logs only, is never called in game, and is not the requirement (the requirement is a prescribed order). |
| 7. Unknowns | (a) The 6882 caller of the shop think, and so whether it can run with the AI off. (b) The remaining checks of `0xc71da0` (funds, zone, capacity). (c) Whether a slot-391 call on a fake client debits souls and adds the item. Cheapest experiment: after USER approves the Deadworks addition, one AI-off run with one bot buying item 1 of the build, joined by the existing `N5_PURCHASE_RECEIPT` (wallet and inventory before and after). The AI-off control in the same run answers (a): no other item should appear. |

**Drift.** Every observed purchase since run 135 was the brain's choice: **DRIFT** for controlled bots. The native-hook design is drift by construction, because it substitutes items inside a brain-initiated buy. The brain-free route needs the Deadworks addition.

### 2.8 Item sell and activation

| Question | Answer |
|---|---|
| 1. Valve routine | Sell: `sellitem` (and `buyactiveitem`, `quickbuy`/`autobuy`) in the same parser `0x80f090`; the brain's sell-then-buy chain is read at `0x864e30`/`0x8650c0` (inference). SUPPORTED (xref.json). Activation: item buttons Item1-4 (`0x2000000000`, `0x4000000000`, `0x8000000000`, `0x10000000000`) in the usercmd, or `ExecuteAbilityBySlot`. SUPPORTED (NBR 05.45 and 16.33 research). |
| 2. C# path | Sell: not reachable. Activation: an own Locket press as an item button in our AI-off usercmd exists at bot commit `e1fb462` (`FirstBot/LeashingNativeController.LocketCast.cs`, `N5_LOCKET_CAST`, "No ExecuteAbility"), which is not in the frozen source `3f7f431`. |
| 3. Preconditions | An owned item, which requires a working purchase route. |
| 4. Re-engages the brain? | Item button: no. Sell through the parser: no, if a binding existed. |
| 5. Tested | Never on the AI-off route: no AI-off bot owned a bought item. AI on: run 183 has 4 `"change":"removed from inventory"` rows (for example at 275 s and 336 s); they may be brain sales, unconfirmed (UNKNOWN). |
| 6. Brain-free alternative | Item button on the player-input route (built at `e1fb462`, unmerged). |
| 7. Unknowns | Everything downstream of buying. No requirement names active items ("No ... item-activation scope was specified", 2026.11.27-13.18). |

**Drift.** None observed specifically for sell or activation; any brain item use in runs 182-183 falls under the 2.5 and 2.7 drift.

## 3. What runs 182-183 imply

Runs 182 and 183 (build 6883, `N5_LEASH_NATIVE_AIM=1`, CONTROL) ran the brain-invocation route with our buy and ability ports turned off: the `N5_CONFIG_RECEIPT` line reads `"replicaDisable":{"buy":true,"abilities":true}`, and `N5_BUY`, `N5_ABILITY_PORT`, `N5_ABILITY_LEVELUP`, `N5_B_AIM` and `N5_UTILITY_ABILITY_INTENT` are 0. Those flags gate our ports only (`S/FirstBot/ReplicaControl.cs:41-44`; consumers `AbilityPort.cs:9`, `AbilityLevelUp.cs:13`, `SustainedFire.cs:27`, `HotStove.cs:11`, `PurchasePortIntegration.cs:8-9`). Neither log has a purchase, ability-port or level-up row from our code. The brain still did all of this for the same six bots. DEMONSTRATED (`bot/logs/run182-CONTROL-6v6-40a1370-6883-1x-*`, `run183-CONTROL-6v6-3f7f431-6883-1x-*`).

| Run | Item acquisitions (distinct items) | Ability upgrade rows | AbilityCastStarted | AbilityExecuted | Enemy chosen by |
|---|---|---|---|---|---|
| 182 | 49 (25) | not tallied | 2,096 | 3,547 | not tallied |
| 183 | 53 (24) | 53 (Afterburn, Incendiary, Flame Dash among them) | 1,831 | 3,140 | the brain: 4,313 of 4,313 target receipts "native free" |

Three conclusions follow.

1. With the AI on there is no switch in our code that stops the brain casting or buying. The global ConVars `citadel_bot_use_ability`, `citadel_bot_use_item_ability` and `citadel_bot_shop` are test-forcing controls; a zero value does not prove autonomy off (SUPPORTED, NBR AI-on preflight research). No run set `citadel_bot_brain_disable_attacks` or `disable_gun_attacks` ([chapter 6](D31_06_control-and-observability.md) D.5).
2. The two requirements, a prescribed purchase order and active casts off with passives kept, cannot hold while the brain runs: the brain buys random eligible items, casts random eligible abilities and spends ability points by its own choice (in run 183 it upgraded Flame Dash, an active ability the requirement would leave unused).
3. Buying and casting become ours only on the player-input route with the AI off, which already holds aim, fire and reload. The work left is wiring (casts, level-up) and one Deadworks addition (buying), not new native research.

## 4. Summary table

| Piece | Valve routine | C# path today | Brain-free? | Tested AI-off? | Gap |
|---|---|---|---|---|---|
| Target selection support | `ChooseEnemy` `0x5e7ba0`, `BestEnemy` `0xd47310`, `SetEnemy` `0x618a10` (all brain) | AI off: our focus (`BAim.cs:52-61`). AI on: `SetEnemy` via `ValveAimResearchAdapter.cs:41`, or no enemy at all (run 183: brain chose all 4,313) | YES on the AI-off route (DEMONSTRATED runs 108-134). AI-on path NO: it steers or defers to the brain (DRIFT post-directive) | Yes, runs 108-134 | None for brain-off use |
| View / aim | `AimUpdate` `0x8705d0` (motor decision; not reachable). Execution: pawn usercmd view | Our view in usercmd (`FirstBot.cs:258-261`), `ValveAimMotor` analogue | YES (DEMONSTRATED runs 108-134, guard `aiByte:false`) | Yes; run 120 0.2% beyond 30°; 7 native match ends | Parity vs Valve not benchmarked |
| Fire | `GunAttack` `0x8558b0` (decision; not reachable). Execution: weapon on `IN_ATTACK 0x1` | Attack bit (`LeashingNativeController.cs:607-611`) | YES (DEMONSTRATED run 108: fire samples, clip drop, bullet damage; run 107 defect fixed, `FireBitDeliveryTests.cs`) | Yes, runs 108-134 | Applied-damage parity unmeasured |
| Reload | `Reload` `0x855cd0` (decision; not reachable). Execution: weapon on `IN_RELOAD 0x2000` | `OwnReload.cs:14-43` or `BAim.cs:23-48` | YES (DEMONSTRATED: presses in every run from 108, weapon seen reloading) | Yes, runs 108-134 | None material |
| Ability cast | chooser `0x853a40`, `SCHED_BOT_USE_ABILITY`, `0x7d8bb0` (brain). Execution: ability think on Ability1-4 bits; `ExecuteAbilityBySlot` | `OnAbilityAttempt` port (`AbilityPort.cs:54-68`); planner only on AI-on route (`NativeAim.cs:97`) | YES by route (SUPPORTED: hook contract); not wired on the AI-off route | No: 0 port rows in 28 runs, port blocked Ability1-4 (SUPPORTED). AI-on runs 182-183: brain cast 2,096 / 1,831 times (DRIFT) | Wire `PlanAbility` into AI-off `Apply`; named-cast receipt |
| Ability level-up | AP maintenance 6875 `0x853a60` (brain); TrainOrUpgrade 6875 `0x8747e0` (execution) | Free cursor + forced press, AI-on route only (`FirstBot.cs:244`, `NativeAim.cs:98`) | YES by route (SUPPORTED, static; AI-on run 105 32 confirmations, confounded); UNKNOWN whether brain AP maintenance runs AI-off | No: 0 level-up rows in 28 runs. AI-on run 183: brain levelled 53 times (DRIFT) | Wire onto AI-off route; test AP gating |
| Item purchase | shop think `0x858a40` (brain); parser `0x80f090` → `BuyItem` `0x809c40` (execution) | ExecuteCommandAsPlayer (fails, unregistered), ClientCommand (no effect), native hook (not deployed; needs brain) | NO route today; parser itself brain-free (SUPPORTED) | Yes: runs 110-111 route unavailable; run 112 18 dispatched, 0 acquired. AI-on runs 182-183: brain bought 49 / 53 (DRIFT) | USER-gated Deadworks addition (fake-client ClientCommand or slot-391 binding) |
| Item sell / activate | parser `sellitem`; item buttons Item1-4 | Locket item-button cast at `e1fb462` (unmerged) | YES by route (SUPPORTED) | No (nothing owned) | Depends on purchase |

## 5. Open gaps and cheapest experiments

1. **Native state during AI off.** The motor skip (§1.2) is decoded, not observed. One AI-off run with `N5_NATIVE_BRAIN_OBSERVE=1` reading schedule, pending ability `+0x1890` and AP per bot settles it, and also settles 2.6 (a).
2. **Ability cast on the AI-off route.** Wire `PlanAbility`; one short run with named cast receipts.
3. **Level-up on the AI-off route.** Wire `PlanLevelUp` and `ApplyLevelUpCursor` into the AI-off branch; same run as item 1.
4. **Buying.** USER decision on the Deadworks addition (demo one-pager item 1; `2026.11.28-03.55_user-thinking_ci-option-b-homebrew-brain-mvp.md:104-108`); then one AI-off run buying item 1 of the build.
5. **Aim and fire parity.** One pure-Valve benchmark game against an AI-off game, same build, comparing `N5_B_AIM_PARITY` histograms. Benchmark use of the brain; permitted.
6. **6882 addresses not found:** shop-think caller, AP maintenance, TrainOrUpgrade, `ExecuteAbility`. None is needed for the player-input route.

## Related chapters

[01 System architecture](D26_01_system-architecture.md) (section 1.0, drift ruling), [02 Valve native bot](D27_02_valve-native-bot.md) (6.3-6.7), [03 Interfaces and interop](D28_03_interfaces-and-interop.md), [06 Control and observability](D31_06_control-and-observability.md) (D.3-D.5), [brain-off movement](D24_00a_brain-off-movement.md), [native symbol map](../reference/D40_06_native-symbol-map.md).
