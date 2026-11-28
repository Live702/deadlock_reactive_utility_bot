# ValveReplica: zipline use in schedules, and the stuck-to-repath bridge

Sources: n8's 04.16 doc section (b) and mails 04:30 / 04:37 (`_scratch/n8-mail-r4.md`, `n8-mail-r4b.md`). The 6882 bodies are the same as on 6875. Re-implemented from the prose; no code copied.

Code: `src/Utility/ValveReplica/ValveZiplineTasks.cs`. Tests: `tests/TargetChoice.Tests/ValveZiplineTaskTests.cs`.

| Element | Code | Test |
|---|---|---|
| Zipline is bit 56 and Mantle bit 48; mounting uses the Zipline key, not Use | `ReplicaKeys.Zipline`, `ValveZiplineData` | `ZiplineIsBit56AndMantleBit48` |
| Hold gate: a plain Zipline press passes at once (NoDelay). Zipline + Mantle on the same tick waits more than 0.175 s. A release resets it. | `ValveZiplineHoldGate` | 3 tests |
| Edge trap: a press counts as fresh only on the not-held to held transition | `ValveKeyEdges.Fresh` | `AHeldKeyIsFreshOnlyOnItsFirstTick` |
| WAIT_FOR_MOVEMENT_TO_USE_ZIPLINE: face the BOARD node and set the view override | `FaceNode` | `BoardingFacesTheNodeAndAimYields` |
| EXECUTE_ZIPLINE_ABILITY: ability ready + node admitted, then hold Zipline | `Execute` | 1 test |
| Riding = state 89 OR attach state 3 | `Riding` | 3 cases |
| While riding, keep shooting; strip traversal and stuck Mantle; keep Zipline held and never re-press it | `RideGuard` | 2 tests |
| STOP_ZIPLINING (spec 10): Mantle in the PRESSED mask every riding tick (Running); Complete when off the line | `StopZiplining` | 1 test |
| Spec 10 statuses. WAIT_TO_USE: riding = Complete; no node = Fail(1); face; no ability = Fail(30); ready + can board = Complete; else the follower. EXECUTE: cooldown = Fail(30); attached = Complete; no node = Fail(1); riding = Running; ready = hold Zipline (Running); else Fail(30). RIDE: off the line = Complete; attack within 1,181 u. There is no chosen dismount. | `ValveZiplineTaskStatus` | 5 tests |
| Schedules: get path, wait to use, execute; ZIPLINING is WAIT_ZIPLINING_ATTACK; DEFEND_BASE starts with STOP_ZIPLINING | `ValveSchedules` (n4) | 1 test |
| Authored directions (lanes 4 and 6 run Amber to Sapphire; lane 1 reversed), as data only | `AuthoredDirectionAmberToSapphire` | 1 test |
| **Departure (row 26):** MajorEscape fails the task, then SCHED_FAIL, then a reselect and a fresh path. This replaces Valve's teleport. | `ValveStuckTaskBridge` | 1 test, through `ValveScheduler` |

**Pending n8:**
- the exact tests in 0x3bf8b0, 0x3bfbc0 and 0x3bfc20, and the name of fail code 30;
- whether TASK_WAIT_FOR_MOVEMENT fails on no progress;
- `0x81f230`;
- the source of FORCED_GO's last position;
- the ride direction;
- the detach-lock default;
- the second stage of zipline-from-base;
- RETREAT_ZIPLINE reachability;
- `0x3bfbc0`.

The interrupt sets (ZIPLINE_USABLE on RETREAT_WALK, and so on) are n6's `ValveScheduler` row 2.
