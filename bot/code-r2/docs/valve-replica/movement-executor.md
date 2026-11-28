# Replica movement executor: implementation reference

Source: n8, `2026.11.25-23.37_effort_native-bot-reuse/2026.11.28-04.16_research_valve-movement-zipline-aim-fire-6882.md`, section (a), 6882. Re-implemented from the prose; no code copied.

Code: `src/Utility/Replica/ReplicaMovement.cs` (namespace `Bot.Replica`). Tests: `tests/TargetChoice.Tests/ReplicaMovementTests.cs`. It is pure, and the host wiring comes later behind `N5_REPLICA_MOVEMENT` (default OFF).

| Element (n8 doc) | Replica | Tests |
|---|---|---|
| Per-tick order: combat, aim, movement, nav, builder (stuck, then recovery), submit, reset | `ReplicaCommand.Fresh` each tick. Recovery is applied last and overwrites view, axes and buttons. | `TheScratchStartsZeroedEveryTick`, `RecoveryIsTheLastWriterAndOverridesAimAndMovement` |
| DesiredDir by task (path, zipline node, MOVE_WITHOUT_GOAL velocity, else toward the enemy, else forward) | `ReplicaSteering.DesiredDirection` | `DesiredDirectionByTaskKind` |
| Early outs: movement disabled, Innate1 held, dead, task not in the movement set, zero direction | `ReplicaSteering.Apply` | `EarlyOuts_*`, `AZeroDirectionWritesNothing` |
| Flatten, then project on the flattened view at full magnitude: no slow-down, no deadzone. Keys Forward 0x8, Back 0x10, MoveLeft 0x200, MoveRight 0x400. The view is not turned by movement. | `ReplicaSteering.Apply` | `AxesAreFullMagnitude…`, `NoDeadzone…`, `AxesAreTravelProjected…` (4 cases), `TheViewIsNotTurnedByMovement`, `VerticalTravelIsFlattenedAway` |
| Traversal: a Jump or Climb waypoint above step height means face it, then press Mantle (bit 48) if airborne, the motor timer has elapsed, or Mantle is usable. Never an ordinary Jump. It can fire with zero axes. The state low bit is an early out. | `ReplicaTraversal` | 4 tests |
| Stuck: horizontal progress over 32 u resets the timers; vertical does not count. Recover after more than 1.5 s on the ground or 3 s in the air. Busy, disallowed, stunned or restricted suppresses it. A major escape fires after 30 s or more than 30 attempts in 30 s, checked before the suppressions, and never while holding the Idol. | `ReplicaStuck.Evaluate` | 6 tests |
| Recovery: 4 probes 400 u long at yaw0 + 90k; the view goes to the best yaw at pitch 0. A best score of 0.2 or more with a random draw of 0.3 or more dashes (axes (1,0); clear Back, Left, Right and Mantle; hold Forward and Innate1; next try after 1.5 s). Otherwise it presses Mantle and retries in 0.3 s. Attempts older than 30 s are pruned. | `ReplicaStuck.Recover` | 4 tests |
| Constants: Stuck 32 / 1.5 / 3 / 30 / 30; nav VData (JumpMaxRise 350, MaxPathDistance 1,300, MinLanePathDistance 250, NavGoalTolerance 32, FaceTargetDistance 1,200, …) | `ReplicaMovementConstants` | `ConstantsMatchTheDecodedValues` |

**Deliberate departures**, each forced by a standing rule:
- Valve's major escape is a teleport. The replica only reports `MajorEscape`, because we have no setters; the host abandons the goal and re-paths.
- yaw0, both random draws and the probe scores come from the host. The probe scoring is Unknown in n8's doc.

**Unknown, so carried as parameters:**
- the probe scoring;
- the re-path cadence;
- the consumers of the jump and climb VData;
- the units of `BrainTurnRate` (15).

**Pending n8:** the PUSH_LANE stand point and the objective choice. I'll implement them from n8's description when it lands, and not before.
