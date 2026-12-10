**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-16.53
**Updated:** 2026.11.30-16.53
**Purpose:** State whether Valve's navigator can drive a bot hero's movement on build 6883 without passing through the bot brain's schedule machinery, and why not.
**Audience:** USER and the lead developer, deciding the movement route for the native bot.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: research
RM.lifecycle.stage: decision
RM.prov.author: n1 native-bridge agent
RM.prov.grounding: objdump disassembly of the 6883 server.dll scratch copy (/var/tmp/deadlock-scratch/aim6883/s6883.dll; read only, not hashed): UpdateMovement 0x854810, gate 0x8411d0, scheduler readers 0x6f3070 and 0x6f30e0, id registration code 0x88100-0x9c000; n3 checkpoint 2026.11.30-15.22_research_native-binding-checkpoint.md and its evidence folder 2026.11.30-15.13_effort_binding-checkpoint-n3 (MovementTaskGate, MoveDirection, GetPathToLastPosition, NavigatorUpdateCaller listings). Nothing run.
```

# Driving Valve's navigator without the brain's schedules (6883): blocked

## Verdict

**Blocker for USER.** On 6883, Valve's navigator cannot produce bot movement unless the bot brain's scheduler holds a schedule whose current task is a movement task. This was established statically and is **SUPPORTED** by the disassembly cited below; it has not been tested in a game.

The routine that turns the navigator's path into a bot hero's input is `UpdateMovement` (`0x854810`). Deadworks' `ApplyMovement` reaches it, and so does Valve's own bot motor. It returns without writing any movement unless the gate `0x8411d0` passes, and the gate reads only the brain's scheduler at `brain+0xe08`. Setting a goal with `CAI_Navigator::SetGoal` instead of `MoveTo` changes nothing about this gate. With no schedule installed, the scheduler reports `SCHED_NONE` / `TASK_INVALID`, the gate fails, and the bot stands still.

Making the gate pass requires putting a schedule into the brain's scheduler. That is the brain's schedule machinery, whether it comes through `MoveTo` (`ForceNpcGo` and `SCHED_FORCED_GO`) or through a direct write. The only route around the gate is to rebuild the step after it, converting a path direction into stick values ourselves. That is steering of our own, which is excluded. Step 3 (implementation) was therefore not started, and no code was changed.

## 1. The movement output routine and its gate

### 1.1 Early exits of `UpdateMovement` (`0x854810`)

The early exits are at `0x854820`-`0x8548cb`. Every failure jumps to `0x854eb6`, which only restores the stack and returns, so nothing is written to the movement output. **SUPPORTED.** The exits are, in order:

1. A ConVar byte at `[0x183c9a320]+0x58` is non-zero. This is probably `citadel_bot_brain_disable_movement` (**ASSUMED** by the chapter 0a precondition).
2. Brain scratch-button bit 44 (`0x100000000000`) is set in `+0x1730`.
3. Pawn virtual `+0x530` returns false.
4. **Gate `0x8411d0(brain)` returns false.**

Only after the gate passes does the routine call the direction helper `0x82ab70` and the encoder that follows, which writes the axes and keys.

The only direct caller of `0x854810` inside server.dll is `UpdateInputCommands` at `0x84851e`. Deadworks reaches it from outside server.dll through `NativeBotGetMoveInput` (`ApplyMovement`). **SUPPORTED** (rel32 call scan of `.text`).

### 1.2 What the gate checks (`0x8411d0`)

Let `S = brain+0xe08` be the scheduler component. The gate calls two readers, both **SUPPORTED** (`0x6f3070`, `0x6f30e0`):

| Reader | Reads | When `S+0x60` is null (no schedule) |
|---|---|---|
| `0x6f3070(S, &out, 0)` | current schedule id: `[[S+0x60]]` | id of `SCHED_NONE` (`[0x183c66820]`) |
| `0x6f30e0(S, &out)` | current task id: schedule's task array `[sched+0x08]`, stride `0x30`, index `S+0x48` (bounds-checked against `[sched+0x10]`), id = first qword of the task | id of `TASK_INVALID` (`[0x183c66d88]`) |

The gate returns true if the current task id equals one of nine task ids, or if the current schedule id equals `SCHED_BOT_TEST_SCHEDULE`. Otherwise it returns false.

I named each id global from the code that registers it at start-up. **SUPPORTED** where a string is interned and stored straight into the global (`0x88114`, `0x891b7`, `0x89ba2`, `0x97a44`). The bot task ids are registered from `{name, &id}` pairs in `0x99380`-`0x9c000`; their names are **SUPPORTED** by that pairing, which is consistent for every entry read.

| Compared at | Global | Name |
|---|---|---|
| `0x8411ff` | `0x183c99960` | `TASK_BOT_TEST_TASK` |
| `0x841208` | `0x183c99900` | `TASK_BOT_GET_PATH_TO_ENEMY` |
| `0x841211` | `0x183c99908` | `TASK_BOT_GET_PATH_TO_TARGET` |
| `0x84121a` | `0x183c99910` | `TASK_BOT_GET_PATH_TO_LOCATION` |
| `0x841223` | `0x183c66df0` | `TASK_WAIT_FOR_MOVEMENT` |
| `0x84122c` | `0x183c99920` | `TASK_BOT_WAIT_MOVEMENT_RETREAT` |
| `0x841235` | `0x183c99930` | `TASK_BOT_WAIT_FOR_MOVEMENT_TO_USE_ZIPLINE` |
| `0x84123e` | `0x183c99938` | `TASK_BOT_EXECUTE_ZIPLINE_ABILITY` |
| `0x841247` | `0x183c99918` | `TASK_BOT_MOVE_WITHOUT_GOAL` |
| `0x841250` (schedule id) | `0x183c9a408` | `SCHED_BOT_TEST_SCHEDULE` |

This is the same set chapter 0a describes as "nine movement tasks", now with names. `SCHED_FORCED_GO` passes because its second task is `TASK_WAIT_FOR_MOVEMENT`.

### 1.3 The minimum token, and what supplying it means

The minimum state that passes the gate:

1. `S+0x60` points to a registered schedule object.
2. `S+0x48` indexes a task in that schedule whose id is one of the nine above (for example `TASK_WAIT_FOR_MOVEMENT`), or the schedule itself is `SCHED_BOT_TEST_SCHEDULE`.

Supplying it means installing a schedule into the brain's scheduler. That remains true without calling `MoveTo`, for example by writing a schedule pointer and task index directly. Our call would not run brain code. But the brain entity's own think still runs with the AI flag off (chapter 0a section 1: schedule transitions observed in run 109 with no call from us). It would then run that schedule's tasks, complete or fail them, and re-select a schedule, which is the `SCHED_MOVE_WITHOUT_GOAL` leak. So the answer to "does supplying it mean running brain machinery" is yes: the token is schedule state the brain then executes.

## 2. Requested binding work (step 1), status

| Item | Finding | Status |
|---|---|---|
| `CAI_Navigator::SetGoal` | RVA `0x697770`; unique checked prologue; slot `+0x60` of the secondary interface vtable (`navigator+0x48`) on both `CAI_Navigator` and `CAI_CitadelPlayerBotNavigator` | **SUPPORTED** by n3 (binding-checks.json); not re-bound, because it cannot produce movement past the gate |
| `AI_NavGoal_t` constructor | `0x67d0d0`; 8 direct callers (`0x5f4b87`, `0x6107aa`, ...); object size unknown (accesses reach `+0x447`), paired destructor needed | **SUPPORTED** by n3 and the call scan; size and lifecycle **UNKNOWN** |
| Navigator of a bot brain | `brain+0xed0`: read by the FORCED_GO path task `0x610680` (`0x6108c2` and five more sites) and by the NPC movement virtual `0x60ffa0` (`0x61004f`), which calls `CAI_Navigator::Move` `0x6952f0` at `0x6100c2` | **SUPPORTED** statically; that the object is a `CAI_CitadelPlayerBotNavigator` at runtime is **UNKNOWN** (a vtable-pointer read in game would settle it) |
| Path advance | `0x60ffa0` is a virtual in at least 18 NPC vtables; it calls `Navigator::Move` | **SUPPORTED** as a call; whether it runs for the hero brain without a schedule is **UNKNOWN**; moot given section 1 |

## 3. Options for USER

None of these has been started.

1. **Accept a passive schedule token** (`SCHED_FORCED_GO` through `MoveTo`, as in runs 107-134 and 184). The brain's scheduler is then a container for our goal, with fixes a and b filtering what it chooses. This is the route USER has now ruled a violation.
2. **Write the token directly** instead of calling `MoveTo`. This is still the brain's schedule state, and the brain's think still executes it. It differs from option 1 only in who wrote the pointer.
3. **Reconstruct the step after the gate**: Valve's direction (`0x82ab70`, which itself branches on the current task) plus Valve's projection of that direction onto the view axes. This is the "faithful reconstruction with demonstrated equivalence" path n3 records as a separate USER possibility. Under the current rules it is steering of our own and excluded.
4. **Have the navigator move the hero directly.** No Valve routine found turns the navigator's path into hero input other than `UpdateMovement`. With the brain off the pawn tick posts a blank command (chapter 0a section 3.3; aim spec section 6).

## Reproduction

The scripts in `/var/tmp/deadlock-scratch/n1-navdirect/` only read the scratch copy:

| Script | Purpose |
|---|---|
| `xref.py` | RIP-relative references to a global |
| `callref.py` | `E8` call sites of a function |
| `str.py` | string at an RVA |

The function listings are `objdump -d -M intel --start-address=0x180854810 ...` reads of `s6883.dll` at the addresses above.
