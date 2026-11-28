# Valve replica: the schedule layer (N5_VALVE_REPLICA)

Owner: n6. Status: the engine and data are built and tested; the SelectSchedule ladder is EMPTY until n8's read lands.
Rule: re-implemented from the decompile DESCRIPTION; no decompiled code is copied. Every element below is either
DECODED (with its source), or UNKNOWN (an input, never a guess).

## 1. Vocabulary and task lists (DECODED, as data)

Source: n8's 6872 classification, `2026.11.25-23.37_effort_native-bot-reuse/binary/schedule-classification-6872-n8/
bot-schedule-registration-groups.json`: bot loader RVA 0x832360 (17 definitions); generic loader 0x6e3360 (FAIL, FORCED_GO).
Code: `src/Utility/ValveReplica/ValveSchedules.cs`. Pending: 6882 confirmation (n8 counts 16 SCHED_BOT_* names on 6882).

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

## 3. SelectSchedule (the ladder)

Code: `src/Utility/ValveReplica/ValveScheduleLadder.cs`. An ORDERED list of (rule -> schedule) rows; the first TRUE row
wins; a row whose inputs are unknown FAILS CLOSED (skipped, never taken, reported); an exhausted ladder returns
SCHED_WAIT_FOR_REEVALUATE. Inputs are plain facts (`ValveBrainFacts`) from admitted / public state.
UNKNOWN: the ORDER and THRESHOLDS (retreat, defend, push, idol, zipline) — n8's SelectSchedule read (DECODABLE, no import).
`ValveScheduleLadder.Decoded()` is EMPTY until then, so nothing undecoded can drive behaviour.

## 4. Related, already in our code (not rebuilt)

Target re-pick every 0.2 s and the enemy-choice dirty gate (n8 02:50) are in the B layer (7719f87); aim and fire (1f6aa88).

## 5. Tests (`tests/TargetChoice.Tests/ValveReplicaScheduleTests.cs`)

Task lists in order per schedule; Running holds and Complete advances; the last Complete re-selects; Failed -> FAIL ->
re-select; interrupts end only the schedules that list them; the ladder takes the first TRUE row and Unknown rows fail
closed; timed re-evaluation is a parameter, off by default; the decoded ladder is empty.
