# Valve-brain replica: implementation reference (pure module, n4)

## One module (n2 13:02; owner n4)

Namespace `Bot.Utility.ValveReplica`, folder `src/Utility/ValveReplica/`. Docs in `docs/valve-replica/`. Tests in `tests/TargetChoice.Tests/`.

| File | Owner | Contents |
|---|---|---|
| ValveConstants.cs | n4 | ConVars, brain VData, combat order |
| ValveDifficulty.cs | n4 | difficulty profiles, authored values + constructor defaults; Unknowns null |
| ValveSchedules.cs | n4 (vocabulary) | ValveSchedule, ValveTask, task lists, native names, FromNative, run-106 tally. Defined ONCE here. |
| ValveTargeting.cs | n4 | priority, enemy chooser |
| ValveAim.cs | n4 | aim tracking, jitter, no-target, per-shot error, RNG interface |
| ValveGun.cs | n4 | gun gate, reload |
| ValveAbilityRule.cs | n4 | spec 7: the generic data-driven ability rule (8 ordered steps, range ladder, 0.85 window, T 9 aura), the Infernus kit as VData facts (Flame Dash bot-prevented) |
| ValveShopAndAbilities.cs | n4 | spec 6: shop stagger/filter/choice (LOG ONLY, no buy) and the ability chooser (slot only; the host casts via the existing usercmd path) |
| ValveScheduler.cs, ValveScheduleLadder.cs | n6 | the loop + the ladder; element 2 (n6 4c69ccb): ValveCondition defined once here, ValveConditions.Gather, event-driven re-selection, NO timer; n4: ValveReevaluateFlag, default interrupts = ValveSchedules.Interrupts | CAI scheduling loop, SelectSchedule ladder (consumes ValveSchedules) |
| ValveRetreat.cs | n6 | retreat trigger and chooser (spec 2, corrected 13:02: no hold) |
| ValveMovement.cs | n7 | movement executor (moved from src/Utility/Replica, namespace Bot.Replica) |
| ValveEngage.cs | n6 | spec 5 engage / under-fire; the ValveInfo fair-information tags (ValveFairInfo.Tags); the rule-10 DEFEND_BASE predicate |
| ValvePushLane.cs | n7 | PUSH_LANE stand, safe spot, lane goal (spec 3) |
| ValveObjectives.cs | n7 (RetrieveIdol: n4) | objective step bodies (spec 4); DEFEND_BASE tagged ValveInfo.Omniscient, DefendBaseFair = the TeamSight substitute (n4) |
| ValveUnits.cs | n4 | host unit facts (troopers: handle, team, lane, position, HP, dormant; SeenByTeam tag) for the candidate set (the DEFEND_BASE census is enemy HERO pawns only per n8 18:07 / 0x81c350: ValveUnits.DefendBaseCensus); live via NativeCandidateInventory, replay via snapshot trooperEntities |
| ValveRngStreams.cs | n4 | one IValveRandom per bot per subsystem, seeded from (match, bot, subsystem) |

New code goes in this folder and namespace; add a row here.


Re-implemented from n8's written descriptions only. No decompiled code was copied. Sources:
- `2026.11.25-23.37_effort_native-bot-reuse/2026.11.28-02.50_research_valve-bot-targeting-aim-fire-6882.md` (T)
- `2026.11.25-23.37_effort_native-bot-reuse/binary/2026.11.26-00.27_research_aim-difficulty-a2c.md` (A)
- n8 mail 2026.11.28-12.50 (schedule vocabulary, the run-106 tally) and `_scratch/n8-6882-vdata/scripts/bots/bot_difficulty.vdata` (D)

Every element is pinned by `tests/TargetChoice.Tests/ValveReplicaTests.cs`. Difficulty constructor defaults: n8 spec 3 (`_scratch/valve-replica/spec/2026.11.28-13.10_spec_valve-push-lane-stand.md`, constructor 0x73c1c0) and the retreat spec (low_health 20). Flag: N5_VALVE_REPLICA (default OFF). The host adapter and the SelectSchedule ladder belong to n6.

| Element | Source | Code | Test |
|---|---|---|---|
| ConVar defaults (reaction 0.75, LOS grace 0.5, aim dot 0.9, inaccuracy 0, speed 0.01, vertical offset 0) | A, T | `ValveConVars` | ConVarAndBrainDataDefaults |
| Brain VData (turn rate 15, lane 250/1300/32/1200, reload 0.5/1200/0.5/0.5/0.75, re-pick 0.2, seen grace 1.75) | T, A | `ValveBrainData` | ConVarAndBrainDataDefaults |
| Difficulty profiles, authored values; unauthored = null (Unknown); short versus long last-hit keys | D, T | `ValveDifficulty` | DifficultyAuthoredValuesAndUnknowns |
| Schedule vocabulary (n6 task lists; 17 SCHED_BOT_* names from 6872, 16 on 6882) and the run-106 tally, as DATA | n8 12:50, n6 | `ValveSchedule`, `ValveTask`, `ValveSchedules` | ScheduleVocabularyRoundTrips, ValveReplicaScheduleTests |
| Combat decision order (ability, parry, melee, reload, roll, gun) | T (c) | `ValveCombatOrder` | CombatOrderFirstActingStepWins |
| Priority: literal range gate, b=5 x mults, nearness, last hit +0.5b, lane/sentry/trooper +b, special +20b, attacker memory, focus spread -2b, objective +20b, global +10, int truncation | T (a) | `ValvePriority` | Priority* (4 tests) |
| Enemy choice: should-choose-new, 0.2 s deadline, sort, first LOS-within-R else top, change time only on change, R = 0.5(w58+w5c), 1.75 s retention | T (a) | `ValveEnemyChooser` | BestSorts..., ChooserCadence... |
| Aim point (0.75 / 0.5 / 0.25, plus vertical offset for players) | T (b) | `ValveAim.HeroAimPoint` | HeroAimPointFractions |
| Tracking: pitch +-R per update with no dt; yaw 10 R dt shortest arc toward the ORIGIN yaw | A, T | `ValveAim.Update` | PitchClamps..., YawApproaches..., YawFollowsOrigin... |
| Jitter quirk: steps only when goal equals offset | A | `ValveAim.StepJitter` | JitterQuirk... |
| No-target fallback: R per invocation, pitch to 0 | A | `ValveAim.NoTarget` | NoTargetFallback... |
| Per-shot error: /6 non-player, threat scale, strict distance step, one scalar on both axes, 1 or 4 attempts, additive bands, miss roll only on human heroes | A, T | `ValvePerturb` | Amplitude..., SameScalar..., ForcedMiss... |
| Gun gate: disable semantics, disarmed, weapon/reload, reaction (players, current enemy), LOS time written before later gates, grace with equality passing, dot 0.9, ATTACK2 above half range | T (c), A | `ValveGun` | GunGate..., DisableGunAttacks..., ForwardVector |
| Shop (spec 6 as updated 13:41): stagger (idx mod 32)/32 x 0.5, minimum tier (full: lowest owned, cap 4, +1), the 6-step filter order, a random pick, the buy-now verdict (logged only), sibling paths not decoded, never buys | spec 6 | `ValveShop` | ValveShopAbilityTests |
| Ability chooser (spec 6): pending 0xffff gate, cooldown + 0.5 s timer, live enemy, can-cast/range/target inputs, random pick, clear; profile 0.5/800/70/0.85 | spec 6 | `ValveAbilityChooser` | ValveShopAbilityTests |
| Reload ladder: empty <1%, idle top-off, far (<0.5 and >1200), gone (<0.5 and >0.5 s), not shooting; reload_pct NOT read | T (c) | `ValveReload` | ReloadLadder |

Unknowns, kept as inputs or null rather than guessed: engage_last_hit_threshold, attack_miss_chance and the four inaccuracy scale/distance fields (no constructor default found); F(bot,4); the lane flags; the pawn special state; vfuncs 0xcd8/0xc80; 0x808180; 0x841040; the threat predicates; the ChooseEnemy preconditions; m_flMinAbilityAimTime; the time base dt (read as frame time, giving 150 deg/s).

## SUBSTITUTES (n2 14:42, n1 14:5x)

| Valve input | Valve source | Replica substitute | Where |
|---|---|---|---|
| Retreat home point | GameRules +0x16b8 (team 2) / +0x16c4 (team 3) | centroid of the team's info_team_spawn entities (n8 spec 13; dl_midtown (-1280,-10016,1231) / (1280,10208,1218)) | ValveHomeSubstitute; live: Entities.ByDesignerName("info_team_spawn"); replay: the static centroids |
| Team base point | the entity in GameRules +0x100 | own Patron position, as is | same |

## NATIVE FIELDS (read-only, version-guarded; n8 16:41, n2 16:41 conditions)

| Field | Source tag | Logged on | Replica input |
|---|---|---|---|
| Valve's stand / defend goal | offset:+0x1714 (brain) | native re-selection rows (nativeFields) | ValveShadowObservation.Native.TargetSlot |
| pending ability slot | offset:+0x1890 (uint16, 0xffff none) | same | Native.PendingAbilitySet |
| reevaluate flag | offset:+0x1898 | same | Native.Reevaluate |
| ability chooser timer | offset:+0x1880 | same | Native.LastAbilityTime |
| held / pressed masks | offset:+0x1730 / +0x1738 (scratch: may read after reset) | same | Native.HeldMask / PressedMask |
| zipline damaged time / attach state | schema:CCitadel_Ability_ZipLine.m_flDamagedTime / m_eAttachState | same | Native.ZiplineUsable / ZiplineAttached |

Guard: game/citadel/steam.inf ServerVersion in {6882, 6883}, else nothing read and `skipped` names why. Failures give null plus an error name.

## INPUT MODE: N5_VALVE_REPLICA_EXACT_INPUTS (n1 12:59 rule (A))

| Input | FAIR (default) | EXACT (=1) |
|---|---|---|
| retreat home | info_team_spawn centroid | GameRules +0x16b8 / +0x16c4 (Vector3), via the existing GameRules.Pointer accessor |
| base point | own Patron | the entity in GameRules +0x100 / +0x104 (handle), its position |
| DEFEND_BASE census (live host) | omniscient (n6 host) | omniscient |
In EXACT a missing Valve value is null (with an error name in exactInputs.errors), never the substitute. Every row logs inputMode=EXACT/FAIR. The replay frames carry no captured GameRules values, so the OFFLINE replay is FAIR only.

