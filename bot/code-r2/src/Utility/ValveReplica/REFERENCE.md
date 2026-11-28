# Valve-brain replica: implementation reference (pure module, n4)

Re-implemented from n8's written descriptions only. No decompiled code was copied. Sources:
- `2026.11.25-23.37_effort_native-bot-reuse/2026.11.28-02.50_research_valve-bot-targeting-aim-fire-6882.md` (T)
- `2026.11.25-23.37_effort_native-bot-reuse/binary/2026.11.26-00.27_research_aim-difficulty-a2c.md` (A)
- n8 mail 2026.11.28-12.50 (schedule vocabulary, the run-106 tally) and `_scratch/n8-6882-vdata/scripts/bots/bot_difficulty.vdata` (D)

Every element is pinned by `tests/TargetChoice.Tests/ValveReplicaTests.cs`. Flag: N5_VALVE_REPLICA (default OFF). The host adapter and the SelectSchedule ladder belong to n6.

| Element | Source | Code | Test |
|---|---|---|---|
| ConVar defaults (reaction 0.75, LOS grace 0.5, aim dot 0.9, inaccuracy 0, speed 0.01, vertical offset 0) | A, T | `ValveConVars` | ConVarAndBrainDataDefaults |
| Brain VData (turn rate 15, lane 250/1300/32/1200, reload 0.5/1200/0.5/0.5/0.75, re-pick 0.2, seen grace 1.75) | T, A | `ValveBrainData` | ConVarAndBrainDataDefaults |
| Difficulty profiles, authored values; unauthored = null (Unknown); short versus long last-hit keys | D, T | `ValveDifficulty` | DifficultyAuthoredValuesAndUnknowns |
| Schedule vocabulary (17 names from 6872; 16 on 6882) and the run-106 tally, as DATA | n8 12:50 | `ValveSchedule`, `ValveSchedules` | ScheduleVocabularyRoundTrips |
| Combat decision order (ability, parry, melee, reload, roll, gun) | T (c) | `ValveCombatOrder` | CombatOrderFirstActingStepWins |
| Priority: literal range gate, b=5 x mults, nearness, last hit +0.5b, lane/sentry/trooper +b, special +20b, attacker memory, focus spread -2b, objective +20b, global +10, int truncation | T (a) | `ValvePriority` | Priority* (4 tests) |
| Enemy choice: should-choose-new, 0.2 s deadline, sort, first LOS-within-R else top, change time only on change, R = 0.5(w58+w5c), 1.75 s retention | T (a) | `ValveEnemyChooser` | BestSorts..., ChooserCadence... |
| Aim point (0.75 / 0.5 / 0.25, plus vertical offset for players) | T (b) | `ValveAim.HeroAimPoint` | HeroAimPointFractions |
| Tracking: pitch +-R per update with no dt; yaw 10 R dt shortest arc toward the ORIGIN yaw | A, T | `ValveAim.Update` | PitchClamps..., YawApproaches..., YawFollowsOrigin... |
| Jitter quirk: steps only when goal equals offset | A | `ValveAim.StepJitter` | JitterQuirk... |
| No-target fallback: R per invocation, pitch to 0 | A | `ValveAim.NoTarget` | NoTargetFallback... |
| Per-shot error: /6 non-player, threat scale, strict distance step, one scalar on both axes, 1 or 4 attempts, additive bands, miss roll only on human heroes | A, T | `ValvePerturb` | Amplitude..., SameScalar..., ForcedMiss... |
| Gun gate: disable semantics, disarmed, weapon/reload, reaction (players, current enemy), LOS time written before later gates, grace with equality passing, dot 0.9, ATTACK2 above half range | T (c), A | `ValveGun` | GunGate..., DisableGunAttacks..., ForwardVector |
| Reload ladder: empty <1%, idle top-off, far (<0.5 and >1200), gone (<0.5 and >0.5 s), not shooting; reload_pct NOT read | T (c) | `ValveReload` | ReloadLadder |

Unknowns, kept as inputs or null rather than guessed: the unauthored difficulty defaults; F(bot,4); the lane flags; the pawn special state; vfuncs 0xcd8/0xc80; 0x808180; 0x841040; the threat predicates; the ChooseEnemy preconditions; m_flMinAbilityAimTime; the time base dt (read as frame time, giving 150 deg/s).
