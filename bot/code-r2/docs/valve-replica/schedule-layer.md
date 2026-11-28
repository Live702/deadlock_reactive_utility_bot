# Valve replica: the schedule layer (N5_VALVE_REPLICA)

Owner: n6. Status: engine, data, the SelectSchedule ladder (spec 1) and the retreat chooser (spec 2) are built and tested.
Rule: re-implemented from the decompile DESCRIPTION; no decompiled code is copied. Every element below is either
DECODED (with its source), or UNKNOWN (an input, never a guess).

## 1. Vocabulary and task lists (DECODED, as data)

Source: n8's 6872 classification, `2026.11.25-23.37_effort_native-bot-reuse/binary/schedule-classification-6872-n8/
bot-schedule-registration-groups.json`: bot loader RVA 0x832360 (17 definitions); generic loader 0x6e3360 (FAIL, FORCED_GO).
Code: `src/Utility/ValveReplica/ValveSchedules.cs` (vocabulary and task data; owner n4). Pending: 6882 confirmation (n8 counts 16 SCHED_BOT_* names on 6882).

| Schedule | Ordered tasks |
|---|---|
| SCHED_BOT_IDLE | WAIT |
| SCHED_WAIT_FOR_REEVALUATE | BOT_MOVE_WITHOUT_GOAL |
| SCHED_MOVE_WITHOUT_GOAL | BOT_MOVE_WITHOUT_GOAL |
| SCHED_BOT_ATTACK_ENEMY | BOT_GET_PATH_TO_ENEMY > WAIT_FOR_MOVEMENT |
| SCHED_BOT_USE_ABILITY | BOT_AIM_ABILITY > BOT_USE_ABILITY |
| SCHED_BOT_DEFEND_OBJECTIVE | BOT_GET_PATH_TO_TARGET > WAIT_FOR_MOVEMENT |
| SCHED_BOT_DEFEND_BASE | BOT_STOP_ZIPLINING > BOT_GET_PATH_TO_TARGET > WAIT_FOR_MOVEMENT |
| SCHED_BOT_USE_ZIPLINE_FROM_BASE | BOT_GET_PATH_TO_LOCATION > BOT_WAIT_FOR_MOVEMENT_TO_USE_ZIPLINE > BOT_EXECUTE_ZIPLINE_ABILITY |
| SCHED_BOT_ZIPLINING | BOT_WAIT_ZIPLINING_ATTACK |
| SCHED_BOT_RETREAT_WALK | BOT_GET_PATH_TO_LOCATION > BOT_WAIT_MOVEMENT_RETREAT |
| SCHED_BOT_RETREAT_ZIPLINE | BOT_GET_PATH_TO_LOCATION > BOT_WAIT_FOR_MOVEMENT_TO_USE_ZIPLINE > BOT_EXECUTE_ZIPLINE_ABILITY |
| SCHED_BOT_PUSH_LANE | BOT_GET_PATH_TO_LOCATION > WAIT_FOR_MOVEMENT |
| SCHED_BOT_RETRIEVE_IDOL | BOT_GET_PATH_TO_TARGET > WAIT_FOR_MOVEMENT > BOT_PICKUP_IDOL |
| SCHED_BOT_RETURN_IDOL | BOT_GET_PATH_TO_TARGET > WAIT_FOR_MOVEMENT |
| SCHED_BOT_TAKEOVER_SUPPORT_ALLY | BOT_GET_PATH_TO_TARGET > WAIT_FOR_MOVEMENT |
| SCHED_BOT_TEST_SCHEDULE / TEST_IDLE | test-only |
| SCHED_FORCED_GO | GET_PATH_TO_LASTPOSITION > WAIT_FOR_MOVEMENT |
| SCHED_FAIL | (terminal failure; selects again on its next evaluation) |

Observed native mix (run 106 tally): FORCED_GO 20,598 (ours), PUSH_LANE 6,335, MOVE_WITHOUT_GOAL 4,079, RETRIEVE_IDOL 270,
RETURN_IDOL 212, USE_ABILITY 199, DEFEND_BASE 102, ZIPLINING 98, RETREAT_ZIPLINE 89, IDLE 38, USE_ZIPLINE_FROM_BASE 33,
WAIT_FOR_REEVALUATE 24, RETREAT_WALK 24.

## 2. The scheduling loop (public CAI semantics)

Code: `src/Utility/ValveReplica/ValveScheduler.cs`.
- Each tick the current task reports Running / Complete / Failed. Our executors (mover, B aim, fire) do the task WORK;
  the scheduler only sequences.
- Complete advances; completing the last task ends the schedule (Completed). Failed ends it (Failed) and enters SCHED_FAIL,
  which selects again on its next evaluation. An interrupt condition in the schedule's interrupt set ends it (Interrupted).
- Whenever a schedule ends, SelectSchedule (the ladder) picks the next.
- UNKNOWN, parameters: the per-schedule interrupt sets (n8: "partly described"); the re-evaluate cadence (off by default).

## 3. SelectSchedule (DECODED, spec 1: n8 12:57, 6882 0x864390)

Code: `src/Utility/ValveReplica/ValveScheduleLadder.cs` (`ValveScheduleLadder.Decoded()`). A strict first-match ladder;
an Unknown input FAILS CLOSED (row skipped, never taken, reported). In exact order:

| # | Rule | Schedule |
|---|---|---|
| 1 | test-mode ConVar >= 0 (name unresolved) | TEST_SCHEDULE if == 1, else TEST_IDLE |
| 2 | brain disabled (0x841270) | BOT_IDLE |
| 3 | game state == 6 (post-game, inferred) | BOT_IDLE |
| 4 | not alive | BOT_IDLE |
| 5 | reevaluate flag (brain +0x1898) | WAIT_FOR_REEVALUATE |
| 6 | pre-pass 0x865b30 (side effect, no return; not a selection row) | — |
| 7 | in fountain (modifier state 52) AND HP% < 90 | BOT_IDLE |
| 8 | retreat chooser (spec 2); sets the retreat latch | BOT_IDLE (home) / RETREAT_WALK / RETREAT_ZIPLINE |
| 9 | pending ability (brain +0x1890 != 0xffff) | USE_ABILITY |
| 10 | defend base (0x81c350, spec 4) | DEFEND_BASE |
| 11 | riding (modifier state 89, USING_ZIPLINE) | ZIPLINING |
| 12 | zipline from base (0x81e3f0, spec 4); clears the latch | USE_ZIPLINE_FROM_BASE |
| 13 | return idol (0x81e200, spec 4) | RETURN_IDOL |
| 14 | support ally (0x81bd40, spec 4) | TAKEOVER_SUPPORT_ALLY |
| 15 | attack (0x81bad0, spec 4) | ATTACK_ENEMY |
| 16 | lane mode (controller +0x4998) == 2 AND lane goal (0x81da20, spec 3) | DEFEND_OBJECTIVE |
| 17 | retrieve idol (0x81df20, spec 4) | RETRIEVE_IDOL |
| 18 | lane goal (spec 3) | PUSH_LANE |
| 19 | fallback | MOVE_WITHOUT_GOAL |

There is NO fight-or-flight weighing: survival (7, 8) is checked before every activity, and attack (15) is reached only
when nothing above fires. Rules 10, 12-18 are host facts until specs 3 and 4 land.
Unknowns: the ConVar names in 1 and 2; game state 6; the pre-pass content; lane mode 2; the re-selection cadence.

## 3b. Retreat (DECODED, spec 2: n8 12:57, 6882 ShouldRetreat 0x8075a0, RetreatChooser 0x81dc60)

Code: `src/Utility/ValveReplica/ValveRetreat.cs`.
- HP% = 100 x health / max health; retreat when HP% < threshold, STRICT.
- Threshold: lane flag F set -> low_health 20; F clear or the lane entry missing -> low_health_pushed 15
  (CBotDifficultyDefinition defaults; no 6882 difficulty authors either). F is not modelled yet -> 20 (n8's note), F Unknown.
- NO minimum hold (n8 13:02 correction: controller +0x4ba0 is a takeover state, not a retreat hold) and NO latch to
  full HP: the retreat lasts exactly while HP% < threshold.
- Takeover branch (spec 2 step 1.2): a takeover bot also heads home inside its takeover window. It is an Unknown row
  (`TakeoverInWindow`, null), never true for our bots.
- Target: the team retreat point; 2-D distance < 250 -> BOT_IDLE (home); else RETREAT_WALK, upgraded to RETREAT_ZIPLINE
  only when the zipline capability, a node from the node finder, AND the reachability test all hold.
- No threat, enemy, ally or damage-rate term. Valve retreats at 20 / 15%, not our 30% floor.
Unknowns: the meaning of F and its writer; the capability id; the reachability test.

## 3c. Fight and engage (spec 5, n8 13:03) and rules 10 / 15 (spec 4, n8 13:02)

Code: `src/Utility/ValveReplica/ValveEngage.cs`. Valve has NO fight scoring.
- UnderFire: recent damage > 10% of CURRENT health, or remembered damage from classes {5, 29, 31} > 5% of it.
- AttackPosition: class 8 (only with fight_midboss) +/-256, class 28 +/-128, class 31 +/-512 around E. Otherwise drop
  back to the lane stand (spec 3 StandPoint) when under fire, inside a tower's danger range x
  safety_distance_away_from_tower_range, or E fails the NPC test. Else stand at E - d x weapon range (no weapon: own
  position + 0.9 d), +/-200 u lateral (engage_player_side_dist), through SafeSpot. An unknown NPC test or threat
  direction fails closed (drop back).
- Rule 10 DEFEND_BASE: an alive enemy unit < 2000 u (2-D) from our base point; nearest is the target.
- Rule 15 ATTACK gate: the current enemy, alive; NPC test for non-players; phase test false; hostile; and declined
  when the enemy is > 1200 u from our lane front AND farther from our base than the front. Undecoded tests are null
  (Unknown, fail closed).
- Fair info (`ValveFairInfo.Tags`): every input is tagged with Valve's source and the replica's. Valve's rule 10 is
  OMNISCIENT (whole entity list); the replica counts only units our team sees (heroes, troopers, structures). Valve's
  read is kept behind `valveOmniscient: true` for comparison only. No replica input is omniscient.
Unknowns: the Classify names; the threat sampler and how d is formed; the tower-range helper; the damage-memory
writer and its decay; the NPC test; the weapon-range return; whether the tower scale is metres or a factor (n4's
difficulty comment says metres, spec 5 says "scale by").

## 4. Related, already in our code (not rebuilt)

Target re-pick every 0.2 s and the enemy-choice dirty gate (n8 02:50) are in the B layer (7719f87); aim and fire (1f6aa88).

## 5. Tests (`tests/TargetChoice.Tests/ValveReplicaScheduleTests.cs`)

Task lists in order per schedule; Running holds and Complete advances; the last Complete re-selects; Failed -> FAIL ->
re-select; interrupts end only the schedules that list them; the ladder takes the first TRUE row and Unknown rows fail
closed; timed re-evaluation is a parameter, off by default. ValveSelectScheduleLadderTests: one test per rule (1-19),
the order pins, fail-closed reporting, the latch. ValveRetreatTests: defaults, threshold by flag, strict comparison,
no hold and no latch, home radius, the three-condition zipline upgrade.
