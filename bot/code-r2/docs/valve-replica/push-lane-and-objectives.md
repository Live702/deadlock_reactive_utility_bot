# ValveReplica: PUSH_LANE stand (spec 3) and objective choice (spec 4)

Source: n8, `_scratch/valve-replica/spec/2026.11.28-12.59_spec_valve-push-lane-stand.md` and `2026.11.28-13.02_spec_valve-objective-choice.md`, 6882. Re-implemented from the prose; no code copied.

Code: `src/Utility/ValveReplica/ValvePushLane.cs` and `ValveObjectives.cs`, namespace `Bot.Utility.ValveReplica`. Tests: `tests/TargetChoice.Tests/ValveLaneObjectiveTests.cs`. Every random draw goes through the seeded `IValveRandom`, one per bot per n2, so a seed replays a game exactly.

| Spec element | Code | Tests |
|---|---|---|
| LaneFront: the nearest lane node, stepped toward base if it lies beyond us. dir = toward the node, else toward base. P = own front + dir × safety (5/2/0/5 m × 39.3701). No front means false. | `ValveLaneFront.TryGet` | 3 tests (4 difficulty cases) |
| StandPoint: lane = normalise(Q − P) in 3-D; side = (lane.y, −lane.x, 0); r = U[−200, 200], drawn fresh each call; S = P + side × r, then SafeSpot. Fallback: the lane path point, else the enemy base. | `ValveStandPoint.Choose` | 4 tests, including the seed replay |
| SafeSpot: 1-3 samples within 236 u; safety radius 276 u; the first safe and reachable sample, else S | `ValveSafeSpot.Pick` | 3 tests |
| LaneGoal: 2-D distance d > 1,300 gives a 1,300 u leg (3-D step) through SafeSpot; d ≥ 250 pushes to G; d < 250 is Arrived, and the ladder falls through to MOVE_WITHOUT_GOAL | `ValveLaneGoal.Evaluate` | 5 tests |
| DEFEND_BASE: the nearest live enemy inside 2,000 u (2-D) of our base, then a random angle at a host-supplied radius, then SafeSpot | `ValveObjectives.DefendBase` | 2 tests |
| USE_ZIPLINE_FROM_BASE: in base, not ShouldRetreat, no live enemy within 30 m (1,181 u), and a reachable lane zip node | `ZiplineFromBase` | 1 test (7 cases) |
| RETURN_IDOL: holding the idol, then the nearest reachable return site | `ReturnIdol` | 1 test |
| TAKEOVER_SUPPORT_ALLY: never for our bots | `TakeoverSupportAlly` | 1 test |
| ATTACK_ENEMY gate: alive; NPC valid; phase false; hostile. Leash: decline if the enemy is more than 1,200 u (2-D) from our valid front **and** farther from our base than the front is. The target is the host's attack position. | `AttackGate` | 2 tests |
| DEFEND_OBJECTIVE: lane mode 2 plus a LaneGoal target | `DefendObjective` | 1 test |
| RETRIEVE_IDOL: out of scope | `RetrieveIdol` | 1 test |

**Inferences, marked in the code:**
- Front-table writer: SUPERSEDED. The front is the Director's geometric point (spec 9, `ValveDirectorFront`), not a trooper position.
- SafeSpot sampling: a uniform angle and a uniform radius.
- The zipline enemy distance is taken as 3-D metres.
- The defend-base ranking is nearest, per n8's replica rule.

**Unknown, so host-supplied:**
- the safety test;
- reachability;
- the fallback walker's acceptance rule;
- the defend-base radius (`0x82d930`);
- the attack position (`0x827aa0`, n8's next read);
- the game-phase test;
- lane mode;
- the re-plan cadence.

## n8 13:13 answers to n7 (`_scratch/n8-mail-n7answers.md`, part B), folded in

| Answer | Code | Test (`ValveNavigationUseTests`) |
|---|---|---|
| B.1 The front is the front table (now written by `ValveDirectorFront`, spec 9; the trooper stand-in is superseded). The pullback is 197 / 79 / 0 / 197 u. | `ValveLaneFront` (unchanged) | `SafetyPullbackInUnits` |
| B.1 The stand is recomputed at every reselection; the only hysteresis is d < 250. | `ValveLaneGoal` (unchanged) | `EachReselectionRecomputesTheStandWithAFreshSideOffset` |
| B.1 / B.3 NavGoalTolerance 32 is the follower's arrival, separate from 250 | `ValveNavigationUse.Follow` | `TheFollowerArrivesInside32uNot250u` |
| B.2 The lane writer is not decoded: keep the host's lane. The lane knobs are data. | `ValveLaneAssignment` | `TheLaneIsTheHostsAndTheLaneKnobsAreData` |
| B.2 PUSH_LANE yields only by ladder order. There is no roaming schedule, and MOVE_TO_LOCATION is never selected. | `ValveLaneAssignment.NeverSelected`; n6's ladder | `PushLaneYieldsOnlyToRulesAboveIt`, `NoLadderRuleSelectsMoveToLocation…` |
| B.3 The chooser fills the target slot. The first (path) task builds a fresh path at every start; then the follow task. | `ValveNavigationUse.Fill` / `StartPathTask` | `APathTaskBuildsAFreshPath…`, `PushLaneAndDefendTasksAre…` |
| B.3 A failed path task leads to SCHED_FAIL, then a reselect | `StartPathTask` returns Failed; `ValveScheduler` | `NoSlotOrNoPathFailsTheTask`, `AFailedPathTaskSendsTheSchedulerToFail…` |
| B.3 The 1,300 u cap truncates only inside LaneGoal | `ValveNavigationUse` (no cap) | `OnlyLaneGoalTruncatesAt1300…` |

**Inference:** the follower's arrival metric is taken as 2-D.

**Still Unknown:**
- the reselection cadence (interrupt conditions);
- the lane writer;
- what sets lane mode 2.
