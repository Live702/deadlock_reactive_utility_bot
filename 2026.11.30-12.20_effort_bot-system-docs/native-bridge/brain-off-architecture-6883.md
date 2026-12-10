**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-17.24
**Updated:** 2026.11.30-17.24
**Purpose:** Establish from the 6883 binary where Valve's bot brain thinks, what its scheduler does and who reads its state, and which architecture keeps Valve's execution code running with the brain fully off.
**Audience:** The lead developer and USER deciding the native bot architecture, and n1.
**PII Exposure:** 0
**Machine Exposure:** 2 (required Author root path with the user directory substituted; the scratch path `/var/tmp/deadlock-scratch/` needed to reproduce the reads)

```tags
RM.doc.kind: research
RM.lifecycle.stage: draft
RM.prov.author: brain-off study agent for n1
RM.prov.grounding: objdump disassembly and .pdata/.rdata reads of the 6883 server.dll scratch copy /var/tmp/deadlock-scratch/aim6883/s6883.dll (read only, not hashed, not loaded); a direct-call graph built from that disassembly; brain vtable 0x2b79ae0 slot reads; Deadworks source d210ecf (Hooks/NpcSchedule.cpp, config/deadworks_mem.jsonc) from the n4 source archive; sibling notes navigator-direct-6883.md, aim-routine-6883.md, 2026.11.30-15.22_research_native-binding-checkpoint.md and its evidence folder, 2026.11.30-16.57_research_scheduler-bypass-options.md, docs-r2 chapters 00a and 02, reference 06. Nothing run in a game.
```

# Brain off, execution on: Valve's think, scheduler and execution paths on 6883

## Answers in brief

1. **USER's test: the scheduler is coupled, not a separable library.** Its state is a separate component at `brain+0xe08`, but its only driver, MaintainSchedule `0x6f97d0`, has exactly one caller, RunAI `0x6175a0`. MaintainSchedule calls the brain's decision virtuals: condition gathering with ChooseEnemy, SelectSchedule, the failed-schedule selector and the schedule-change callbacks. Even the bare install primitive (StartSchedule `0x6f57f0`, reached by `SetSchedule` and `ForceNpcGo`/`MoveTo`) runs the condition refresh `0x60fa60` synchronously. A per-task call into Valve's task handlers is possible (dispatcher `0x610560`). The schedule runner as a whole cannot be called without running brain code. **SUPPORTED** (sections 1 and 2).
2. **Path following does not depend on the think.** Navigator::Move `0x6952f0` is reached from the brain entity's per-tick physics simulation, not from its think: engine simulation `0x181e3e380` → brain vtable slot 159 (`+0x4f8`) → thunk `0x857530` → `0x611bd0` → slot 486 (`+0xf30`) `0x60ffa0` → `0x6952f0`. No function in that direct-call chain writes or reads schedule state. **SUPPORTED** statically; runtime **UNKNOWN** (section 3).
3. **Narrowest brain-off hook: RunAI `0x6175a0`, per bot.** It has one caller (`0x610420` in PerformNPCThink `0x610220`), takes the NPC in `rcx`, and contains everything that decides: gather (`0x60fa60`), the class AI hook (slot 370) and MaintainSchedule. Skipping it for our brains stops every Valve schedule transition, including the `SCHED_MOVE_WITHOUT_GOAL` leak. It leaves think timing, physics simulation and the navigator running. The masked signature embeds field `+0xd32` and is unique in `.text`. **SUPPORTED** (section 3).
4. **Why the leak happened with the AI flag off.** The failed-schedule path is MaintainSchedule `0x6f9bd4` → GetFailSchedule `0x5f6740` → brain slot 394 (`+0xc50`) `0x863490`. That slot returns `SCHED_MOVE_WITHOUT_GOAL` (`0x183c9a390`) unconditionally, except for the test schedule, and never consults the brain-disabled gate. Only SelectSchedule (rule 2) does. Deadworks' `OnNpcSelectSchedule` hooks GetNewSchedule `0x5f8f00`, which the fail path bypasses. **SUPPORTED** (sections 1 and 8).
5. **Recommendation (judgment).** Suppress RunAI for our brains. Keep the AI flag off. Feed UpdateMovement through Deadworks `ApplyMovement`, with a constant movement-task token in the scheduler or a per-bot gate hook. Call AimUpdate as in the aim note. Set navigator goals ourselves. Nothing of Valve's execution code is reconstructed, and nothing of the brain runs. The cheapest decisive experiment is a one-match observation run (section 6).

## Evidence tags

| Tag | Meaning |
|---|---|
| **SUPPORTED** | Read at the cited address in the 6883 scratch copy for this document. A CANDIDATE reading until seen in game. |
| **ASSUMED** | From team notes, Source-engine convention or inference; not read here. |
| **UNKNOWN** | Not established. |

Addresses are RVAs (image base `0x180000000`); resolve by signature at run time. "Direct-call closure" means the functions reachable by `E8`/`E9` calls to a depth of 6 to 8, built from the full disassembly. Virtual calls are not in it; the ones that matter are resolved by reading brain vtable `0x2b79ae0` (the `CCitadelPlayerBotNPCBrain` vtable named in n3's `binding-checks.json`). Strings and condition ids are named from the code that registers them.

## 1. The brain's think

### 1.1 Entry and caller

| Step | Function | What it does | Status |
|---|---|---|---|
| NPC think function | `0x5e6f10` | Registered as the entity think through `lea` at `0x5f11d0`, `0x5f123c`, `0x60fb81`, `0x61b8ea`, `0x61b9bc`. Calls PerformNPCThink on the handles in `[npc+0xc30]` (count `+0xc28`), then on itself (`0x5e6fea`). | SUPPORTED |
| PerformNPCThink | `0x610220` | Profile string `CAI_BaseNPC::PerformNPCThink` (`0x6102c0`). Calls `0x180e4e190(npc, -1.0, 0)` first, then the skip predicate slot 376 (`+0xbc0`, `0x612400`). If it is false: RunAI, slot 371 (`0x6123c0`, sets a global byte) and `0x180e4e430(npc, [gpGlobals]+0x30)`. If it is true: `[npc+0xf00] = FLT_MAX`. Then slot 377 (`0x6123b0`, `ret`). | SUPPORTED; reading the two `0xe4e…` calls as next-think scheduling is ASSUMED |
| Skip predicate | `0x612400` | Tests the global debug-bits word `0x183bfefd8` (bit 0, bit 1), not a per-bot field. It is the `ai_disable`-style global (ASSUMED name) and is useless as a per-bot switch. | SUPPORTED |
| RunAI | `0x6175a0` | Sets `+0xd31/+0xd32/+0xd48` → slot `+0xf58` → if slot 378 (`+0xbd0`, `0x61ab20`, returns 0) is false: `0x5e49c0`, then `0x60fa60` (gather) when `+0xd31` is 0, then `0x69b790` and slot `+0xcb8` → slot 370 (`+0xb90`, `0x873760`: calls `0xd69ff0`, clears `+0x17b8`) → MaintainSchedule `0x6f97d0` (guarded by `+0xbd0` again) → `0x60bf90`. | SUPPORTED |

The pawn's bot tick `0x856d10` does not call any of these. The profile string `CCitadelPlayerBotNPCBrain::NPCBrainThink` sits at `0x8484bc` inside UpdateInputCommands `0x848440`, the motor that the brain-disabled gate skips. On 6883 the name "NPCBrainThink" therefore labels the motor, not the CAI think. **SUPPORTED.**

### 1.2 What the AI flag gates, and what it does not

The brain-disabled gate `0x841270` has exactly two direct callers: the bot tick (`0x85715b`) and SelectSchedule `0x864390` (`0x8643e4`, rule 2). Its ConVar `0x183c99fc0` is also read by SelectSchedule and by slot 372 `0x873780`. None of PerformNPCThink, RunAI, gather or MaintainSchedule calls the gate or reads that ConVar. `IsBotMatch` `0xa37890` has eight callers, none of them in the think or scheduler core. **SUPPORTED** (caller scans).

| Part of the think | Runs with the AI flag off? | Why |
|---|---|---|
| Condition gathering, ChooseEnemy, condition updater (`0x60fa60` → slot 384 `0x8256c0`) | **Yes** | No gate on the path |
| Slot 370 `0x873760` (clears aim suppression `+0x17b8`) | **Yes** | No gate |
| Interrupt test `0x5feb80`, task start `0x6f4440`, task run `0x610560` | **Yes** | No gate |
| Ordinary re-selection (GetNewSchedule → SelectSchedule) | **Yes**, but the result is pinned to IDLE | Rule 2 tests the gate |
| Failed-schedule re-selection (GetFailSchedule → slot 394) | **Yes**, and it picks MOVE_WITHOUT_GOAL | No gate (section 1.3) |
| Motor (UpdateInputCommands) | **No** | Bot tick gate |

This matches run 109 (schedule transitions with the flag off) and the 3-13% MOVE_WITHOUT_GOAL samples in runs 107-134 (chapter 00a).

### 1.3 Where the failed-schedule selector lives

MaintainSchedule computes `failed = HasCondition(COND_TASK_FAILED) && failCode != 0x20 && state == idealState` (`0x6f99a8`-`0x6f9a36`; fail-code compare at `0x6f9a14`, state compare at `0x6f9a24`). `COND_TASK_FAILED` is `0x183bfeef4` (registered with its string at `0x7cea6`), `COND_SCHEDULE_DONE` is `0x183bfeef8` (`0x7cca6`), and the fail code is the word at `S+0x58`. If `failed` is true it calls GetFailSchedule `0x5f6740` at `0x6f9bd4`. Otherwise it calls GetNewSchedule `0x5f8f00` at `0x6f9c81`. Both results go to StartSchedule at `0x6f9cd2`. **SUPPORTED.**

GetFailSchedule reads the current schedule id, the task id and `S+0x58`, then calls brain slot 394 (`mov r10,[rax+0xc50]` at `0x5f67a3`, `call r10`). For the bot brain that slot is `0x863490`:

```
0x8634a7  call 0x6f3070               ; current schedule id
0x8634b0  cmp  [rsp+0x30], SCHED_BOT_TEST_SCHEDULE
0x8634da  mov  byte [rdi+0x1898], 1   ; raise "reevaluate"
0x8634e1  mov  rax, [0x183c9a390]     ; SCHED_MOVE_WITHOUT_GOAL
```

`0x183c9a390` is named `SCHED_MOVE_WITHOUT_GOAL` by its registration (`0x97ac4` loads the string, `0x97ad1` stores the id). No gate is read. **SUPPORTED.** This is the 6883 location of the selector chapter 00a knew only on 6868, and it settles that chapter's open question 2.

## 2. Scheduler responsibilities and readers

### 2.1 State

`S = brain+0xe08`. Layout read from the readers `0x6f3070`/`0x6f30e0` and StartSchedule `0x6f57f0` (**SUPPORTED**):

| Field | Meaning |
|---|---|
| `S+0x38` | owner NPC (the brain) |
| `S+0x48` (int32) | current task index |
| `S+0x4c` (int32) | task status (0 = not started; MaintainSchedule starts the task when it is 0) |
| `S+0x50`, `S+0x54` | schedule start times |
| `S+0x58` (word) | task fail code |
| `S+0x5a`, `S+0x5b` | flags (`+0x5b` set forces the schedule to end on the next think) |
| `S+0x60` | current schedule object: `+0x00` id, `+0x08` task array (stride `0x30`, task id in the first qword), `+0x10` task count |
| `S+0x68` | previous id, reset to `SCHED_NONE` on start |
| `S+0x70`, `S+0x78` | stored name and id |
| `S+0xc0` (word) | "selecting" flag set around GetNewSchedule and GetFailSchedule |

With `S+0x60` null the readers return `SCHED_NONE` (`0x183c66820`) and `TASK_INVALID` (`0x183c66d88`).

### 2.2 What MaintainSchedule does each think

Read from `0x6f97d0`-`0x6fa122`. Each row is **SUPPORTED**.

| # | Step | Where |
|---|---|---|
| 0 | If the previous task reported status 3, advance it (`0x6fa480`) and handle `COND_SCHEDULE_DONE` | `0x6f9898`-`0x6f98c6` |
| 1 | Global debug bit 1 can skip the whole pass | `0x6f9909` |
| 2 | State-change flag: `brain+0xc40 != brain+0xc48` (NPC state vs ideal state) | `0x6f9927` |
| 3 | End at once if the task index has reached the task count (`0x6f9977`) or flag `S+0x5b` is set (`0x6f9979`); otherwise run the interrupt test `0x5feb80(brain, 1)`, level-triggered against the schedule's interrupt mask (chapter 02 §3.2) | `0x6f9989` |
| 4 | Valid and no state change: go to the task run (step 8); otherwise fall through to step 5 | `0x6f9990`, `0x6f9994` |
| 5 | Otherwise end the schedule: test `COND_SCHEDULE_DONE` and `COND_TASK_FAILED`, call slot `+0xc10` with the reason, end the current task (`0x610560`, phase 2), `0x60dc50`, slots `+0xcb0` and `+0xd60`, and refresh conditions (`0x60fa60`) if this think has not yet done so | `0x6f99a3`-`0x6f9afe` |
| 6 | Select: fail path GetFailSchedule, else GetNewSchedule (section 1.3); start the result | `0x6f9bd4`, `0x6f9c81`, `0x6f9cd2` |
| 7 | **No schedule at all (`S+0x60` null): GetNewSchedule and start** | `0x6f9d9c`-`0x6f9e71` |
| 8 | Task run: if status is 0, start the task (`0x6f4440`); if `COND_TASK_FAILED`, take the fail branch; otherwise run the handler through the dispatcher `0x610560(brain, taskEntry, 1)` | `0x6f9ef2`, `0x6f9f15`, `0x6f9fc9` |

Row 7 matters for every design. A brain whose think still runs never stays without a schedule: on the next think it selects one.

### 2.3 Every place a schedule is installed or cleared

| Path | Function | Callers | Status |
|---|---|---|---|
| Install primitive | StartSchedule `0x6f57f0` | MaintainSchedule (`0x6f9cd2`, `0x6f9e71`) and SetSchedule `0x6fd0e0` (`0x6fd1c7`) only | SUPPORTED |
| Direct install | CAI_Scheduler SetSchedule `0x6fd0e0` | ForceNpcGo `0x5f3c10` (`MoveTo`), console-command callback `0x5e5a30` (registered at `0x7f2b9`), `0x5cb2a0` (referenced by `lea` at `0x5cfddf`, `0x613ad0`; role UNKNOWN) | SUPPORTED |
| Clear | `0x6eefe0` (ends the task, nulls `S+0x60`) | `0x5e6000`, `0x60cb80`, `0x6168d0`, `0xd63a20` | SUPPORTED; roles UNKNOWN |

StartSchedule writes `S+0x60`, zeroes `S+0x48`/`S+0x4c`, and calls owner slots `+0xc20`, `+0xc28` and `+0xc30`. Unless the ConVar at `[0x183c66ab0]+0x58` is set, it then runs the condition refresh `0x60fa60` or `0x60fee0` when this think's gather flags (`+0xd31`, `+0xd32`, `+0xd48`) say gathering has not happened (`0x6f5966`-`0x6f59d2`). **SUPPORTED.** So every `MoveTo` can run the brain's condition gathering and ChooseEnemy synchronously. This affects the current wiring as well.

### 2.4 Readers of scheduler state outside the scheduler

Of the 30 callers of the schedule-id reader `0x6f3070` and the 31 callers of the task-id reader `0x6f30e0`, these are on the bot's execution paths. The rest are generic or other-class task handlers, the scheduler itself, and CAI_CitadelNPC code in `0xd5…`-`0xe0…`. **SUPPORTED.**

| Reader | Reads | Effect |
|---|---|---|
| Movement gate `0x8411d0` | task id in the nine-task set, or schedule `SCHED_BOT_TEST_SCHEDULE` | UpdateMovement returns with no output if false. Also called by the stuck evaluator `0x80e700`, which runs only inside the motor. |
| Direction helper `0x82ab70` | task id == `TASK_BOT_EXECUTE_ZIPLINE_ABILITY` (`0x183c99938`) → zipline node; task id == `TASK_BOT_MOVE_WITHOUT_GOAL` (`0x183c99918`) → velocity, away from enemy, or facing; **any other task, `TASK_INVALID` included → path direction** | Section 4 |
| Aim target source `0x82d7a0` | schedule id in `0x183c9a3c8`, `0x183c9a390` (MOVE_WITHOUT_GOAL), `0x183c9a3a0` → orb target | Aim note §2.3 |
| Aim admission `0x868b10` | schedule id `0x183c9a3b8` or `0x183c9a3c0` → veto | Aim note §2.3 |
| Fail selector `0x863490` | test schedule | Brain only |

No other reader was found on UpdateMovement's, AimUpdate's or the navigator's direct-call closures.

### 2.5 USER's test, answered

Treated as a library, the scheduler would have to be driven without the brain's think. MaintainSchedule is the only function that advances it, and it:

1. takes the scheduler (`rcx = S`) but immediately works through the owner (`S+0x38`), whose virtuals hold the brain's decisions (slots `+0xc10`, `+0xcb0`, `+0xd50`, `+0xd58`, `+0xd60`, `+0xcf8`, `+0xc98`, `+0xc48` via GetNewSchedule, `+0xc50` via GetFailSchedule);
2. calls the condition refresh `0x60fa60` (gather, ChooseEnemy, condition updater);
3. on any end or emptiness, selects the next schedule itself.

Its install primitive also gathers (section 2.3). **Verdict: coupled.** It fails USER's separable-library criterion. **SUPPORTED.**

Three leaf utilities can be called on their own: GetScheduleOfType `0x6f3ec0` (five functions, no brain virtuals in its direct closure), the task dispatcher `0x610560(npc, taskEntry*, phase)` (one virtual, slot 396 `0x82db30`, the task map), and the readers. The task handlers they reach are brain methods that read conditions and call TaskComplete/TaskFail. Calling them one at a time is "our runner calling Valve task code", not Valve's scheduler.

## 3. Stopping the brain for our bots

### 3.1 Hook candidates

| Candidate | Per bot? | Stops | Keeps | Verdict |
|---|---|---|---|---|
| **RunAI `0x6175a0`** | yes (`rcx` = NPC; compare with our brains) | gather and ChooseEnemy, slot 370, interrupts, task start and run, every Valve selection | think timing, `+0xf00` move-time bookkeeping, PhysicsSimulate and navigator | **Narrowest that stops all decisions** |
| PerformNPCThink `0x610220` | yes | the same, plus think re-arming (`0x180e4e430`) and its timing | | Broader: it may leave the brain never re-armed (ASSUMED), which makes hand-back to Valve (benchmark) harder |
| MaintainSchedule `0x6f97d0` | yes (`S+0x38`) | scheduler only | **gather and ChooseEnemy still run** | Insufficient for "fully off" |
| Skip predicate slot 376 / debug word `0x183bfefd8` | no (global) | all NPCs' thinks; bit 0 also stops Navigator::Move for every NPC (`0x60ffeb`) | | Rejected |
| `npc+0xbd0` slot 378 override | no (class vtable, shared with every bot brain) | | | Would need a per-object filter anyway |

**RunAI signature (6883)**, unique in `.text`, embeds `+0xd32`:
`48 89 5C 24 08 48 89 74 24 10 57 48 83 EC 50 33 F6 48 8B D9 89 35 ?? ?? ?? ?? 0F 31 48 C1 E2 20 48 0B C2 48 89 05 ?? ?? ?? ?? 0F B6 B9 32 0D 00 00`. Its only caller is `0x610420`. **SUPPORTED.**

What we must do ourselves once RunAI is skipped: clear `+0x17b8` every tick (slot 370 cleared it; aim note W1) and keep the enemy at `[+0xd40]+0x48` (ChooseEnemy will no longer overwrite it, which is what we want).

### 3.2 Path following, motor and aim run independently of the think

| Link | Address | Evidence |
|---|---|---|
| Engine entity simulation walks the move-parent chain and calls slot `+0x4f8` on each entity | `0x181e3e58b` in `0x181e3e380` | SUPPORTED |
| Brain slot 159 (`+0x4f8`, vtable entry `0x2b79fd8`) = thunk `0x857530` → `jmp 0x611bd0` | | SUPPORTED |
| `0x611bd0`: once per tick (`[this+0x370]` vs `gpGlobals+0x44`); skip if slot `+0xf40` (`0x61ab40`, returns 0); interval from `+0xf00`; if a navigator exists (`+0xed0`) and the interval is over 0.001: slot `+0xf30`; then slot `+0xf38` (`0x612210`) | `0x611bd0`-`0x611f04` | SUPPORTED. Reading it as PhysicsSimulate is ASSUMED from the tick guard and the caller. |
| Slot 486 `+0xf30` = `0x60ffa0`: slots `+0xf78` (`0x5fa8f0`) and `+0xf28` (`0x8414a0`) both return 0 for the bot brain; skip if global debug bit 0; `0x60bf90`; skip if the motor's movement object (`0x64fd40([brain+0xef8])`) says so; then **Navigator::Move `0x6952f0(nav, &ctx, interval, 0)`** | `0x60ffa0`-`0x6100f7` | SUPPORTED |
| Navigator::Move reads the owner's motor (`[owner+0xef8]` at `0x695403`), gets its movement object (`0x64fce0`) and calls its slot `+0xe0` with the path context | `0x695403`-`0x695456` | SUPPORTED |

No schedule writer (StartSchedule, SetSchedule, clear, TaskComplete, MaintainSchedule, GetNew/GetFail) is in the direct-call closure of `0x611bd0`, `0x60ffa0` or `0x6952f0`. The owner virtuals it dispatches resolve to trivial returns (`+0xcc8` `0x60dd40`, `+0xdf8` `0x60c340`, `+0xf28`, `+0xf40`, `+0xf78`) or to closures without scheduler access (`+0xf18` `0x60f650` → `0x1d81150` → slot 145 `0x61d9e0`; `+0xf38` `0x612210` → slot 345 `0x8486e0` = `jmp [+0x530]`). **SUPPORTED** statically.

What the think did do for movement, and must now come from us:

1. **Path request.** The goal-to-path step runs inside the task handler `TASK_GET_PATH_TO_LASTPOSITION` `0x610680`. It calls the navigator goal interface (`[nav+0x48]` slot `+0x60`) and fails the task when the result is 2 (`0x6112b0`-`0x6112c4`). With RunAI skipped, our code calls `CAI_Navigator::SetGoal` `0x697770` (n3 checkpoint; goal-object lifecycle still open) or calls that handler through the dispatcher.
2. **Arrival and failure.** `TASK_WAIT_FOR_MOVEMENT` completion is a run-phase handler in the think (ASSUMED from the CAI pattern; TaskComplete is not in the move path's closure). Our code must poll the navigator instead. The path object's status virtual (`[nav+0x98]` slot `+0x48`, compared with 1 at `0x695414`) is the candidate; its meaning is **UNKNOWN**.

**Runtime status: UNKNOWN.** Whether the engine simulates the brain entity every tick (it is a hidden entity parented to the pawn, per the aim note §2.1) has not been observed. Section 6 measures it.

## 4. Option: a per-bot hook on the movement gate `0x8411d0`

With the think suppressed, the hook only has to make `0x8411d0` return true for our brains. Everything after the gate then runs with no schedule installed:

1. **`0x82ab70` with no schedule.** The task id is `TASK_INVALID`, which matches neither the zipline nor the MOVE_WITHOUT_GOAL compare (`0x82aba1` `jne`, `0x82ac90` `je`). So the helper takes the path branch: `0x6514e0([brain+0xef8], 0)` finds the slot entry whose id list holds 0 and returns its vector at `+0x20` (`0x82ac92`-`0x82acc7`). This is the intended path direction. **SUPPORTED.** If no entry is found it dereferences null at `0x82acba` (`eax = 0`, then `[rax+0x20]`), exactly as Valve's own code would; guard it with the same read before calling (aim note C4 uses the same structure).
2. **The rest of UpdateMovement reads no schedule state.** Its direct closure reaches the scheduler only through the gate and `0x82ab70`. **SUPPORTED.** Its other inputs are the brain view angles `+0x17a8` (forward and right axes through `0x1825f38b0`), the brain origin, the pawn (vfuncs `+0x530`, `+0x648`; step height `0xb911a0`), the navigator's current waypoint (`0x5f8e80` returns `[brain+0xed0]+0x48`; slots `+0x20`, `+0xa0`, `+0xb8`), and the slot entry's Mantle timer `+0x2c`.
3. **Aim with no schedule.** The schedule id is `SCHED_NONE`: neither a veto nor an orb id, so only range and LOS decide admission.

The gate has a second caller, the stuck evaluator `0x80e700`. It runs only inside the motor, which the AI flag keeps off, but the hook should still filter on the brain object.

**Minimal hook set: two.** RunAI skip (section 3) plus the gate forced true, both only for our brains. The gate's prologue `40 53 48 83 EC 20 48 8D 99 08 0E 00 00` embeds `+0xe08` and has exactly one hit in `.text`, at `0x8411d0`. **SUPPORTED.**

**Movement output would be correct for ordinary path following, provided the `+0xef8` slot entry 0 direction is maintained by the motor without the think.** That writer was not traced. Navigator::Move hands the path to the motor's movement object (section 3.2), which makes it likely (ASSUMED), but it is the single decisive static **UNKNOWN** for this option and for section 7.

Side effects to keep in mind (all Valve behaviour, **SUPPORTED** at `0x854c58`-`0x854e78`): on a Jump or Climb waypoint above step height it sets `+0x17b8 = 1` (aim suppressed), writes yaw `+0x17ac` toward the waypoint, and may press Mantle (`+0x1738` bit 48). With slot 370 gone, our code must clear `+0x17b8` each tick or aim freezes. If `0x6514e0` fails on that branch, `rbx = 0` and `[rbx+0x2c]` faults at `0x854dd1`, unless pawn vfunc `+0x648` returns non-null.

## 5. Option: faithful reconstruction of the post-gate step

| Piece | Range | Instructions | Branches (targets) | Calls |
|---|---|---|---|---|
| UpdateMovement after the gate | `0x8548d1`-`0x854eb6` | 324 | 53 (31) | `0x82ab70`, normalize `0x1825f4da0`, sqrt `0x1828ffc88`, AngleVectors `0x1825f38b0`, `0x5f8e80` (navigator interface), path vfuncs `+0x20`/`+0xa0`/`+0xb8`, origin `0xe39490`, step height `0xb911a0`, yaw `0x181d3fbf0`, `0x6514e0`, pawn vfunc `+0x648`, timers `0x257500`/`0xa1deb0`, Mantle readiness `0x80d290` |
| `0x82ab70` | `0x82ab70`-`0x82adf6` | 154 | 18 (10) | task reader `0x6f30e0`, zipline finder `0xc3f1b0`, `0xc41720`, `0xc5a760`, origin `0xe39490`, velocity `0xe394f0`, GetEnemy `0x5f6000`, rotation `0xe38640`, `0x6514e0`, normalize `0x24d240` |

All counts **SUPPORTED** (scratch `um.asm` and `full.asm`).

**Inputs:** the direction (from `0x82ab70`), the brain view angles `+0x17a8`, the brain origin, the navigator waypoint, the pawn, the slot entry timer, `+0x17c8` bit 0 (skips the traversal suffix), and `+0x1730` bit 44 (early exit).
**Outputs:** forward `+0x1724`, side `+0x1728`, key bits `0x8/0x10/0x200/0x400` in `+0x1730`, Mantle bit 48 in `+0x1738`, `+0x17b8`, `+0x17ac`, the slot timer `+0x2c`, and `+0xd50`/`+0x1784..+0x178c` (origin cache, set before the gate).

The core is small: a 2-D normalize, two dot products with the flattened view axes, and sign-to-key. Every external call can remain Valve code. **Equivalence proof:** in one AI-off match, call Valve's UpdateMovement through `ApplyMovement` (gate satisfied as in section 4) and our reconstruction on the same brain in the same tick, before the usercmd is written. Snapshot the brain fields first and restore them between the two calls, because both write `+0x1724..+0x1738`, `+0x17ac`, `+0x17b8` and the slot timer. Compare per tick: axes within 1e-5, key and Mantle bits exactly. Report counts per branch (path, zipline, no-direction, Mantle) so equivalence is scoped to the branches exercised.

**Judgment:** under the recommended architecture the reconstruction buys nothing. The gate is the only obstacle, and the token or the gate hook removes it while Valve's own body runs. Keep reconstruction as the fallback if a future build inlines the gate.

## 6. Recommendation (judgment) and the decisive experiment

**Architecture: think off, execution on.**

1. Keep the AI flag off. The motor stays off, and SelectSchedule rule 2 no longer matters.
2. Hook RunAI `0x6175a0` and return immediately when `rcx` is one of our brains. Valve-controlled bots (benchmark) are untouched.
3. Movement: our decision → `CAI_Navigator::SetGoal` (n3 ABI; the goal-object lifecycle is the open binding item) → the engine's PhysicsSimulate advances the path → our tick calls `ApplyMovement` (UpdateMovement) for the axes. Satisfy the gate with a constant token (section 7) or with the section 4 gate hook. Do not call `MoveTo`, `SetSchedule` or `Stop`: each runs StartSchedule or a schedule failure, which runs brain gathering (section 2.3).
4. Aim: AimUpdate as in the aim note. Clear `+0x17b8` each tick; the enemy stays ours because ChooseEnemy no longer runs.
5. Arrival and failure: poll the navigator ourselves. Our engine decides what happens next.

This keeps all of Valve's execution code (navigator, motor, UpdateMovement with traversal Mantle, AimUpdate) and runs none of the brain.

**Cheapest decisive experiment: one AI-off match, two phases.** It is observation first; no new standing gate is proposed.

1. Install counting hooks, filtered per brain, on PerformNPCThink `0x610220`, RunAI `0x6175a0`, MaintainSchedule `0x6f97d0`, StartSchedule `0x6f57f0` (log `[[rdx]]` = schedule id and the return address), GetNewSchedule `0x5f8f00`, GetFailSchedule `0x5f6740`, clear `0x6eefe0`, `0x611bd0` and Navigator::Move `0x6952f0`. All patterns are unique (section 8 and the reproduction table).
2. **Phase A** (all bots, 60 s, current AI-off leash): baseline rates per brain per second. This confirms or refutes that RunAI and `0x611bd0` run every tick.
3. **Phase B** (one bot): issue one `MoveTo` to a goal about 1,500 u away. Once `S+0x48` reads 1 (WAIT_FOR_MOVEMENT, path built), switch RunAI skip on for that brain and keep calling `ApplyMovement` and AimUpdate.
4. **Pass:** for that brain, RunAI, MaintainSchedule, StartSchedule and the fail selector count 0 after the switch (the leak counter). `0x611bd0` and Navigator::Move keep counting about once per tick. Slot entry 0 `+0x20` keeps changing. The axes stay non-zero, and the bot reaches the goal within about 50 u.
5. **Fail modes and what each means:** no Navigator::Move calls → path advancement needs the think, so section 3.2 is wrong; Move runs but `+0x20` freezes → the direction writer is a task handler; StartSchedule fires → an external installer is active (the return address names it).

This one run settles the static UNKNOWNs in sections 3, 4 and 7 without first finishing the `SetGoal` binding.

## 7. Can SCUF own the scheduler? (USER's architecture question)

**Candidate:** the brain object kept as passive data, its think suppressed by one hook, and our own task runner writing only the fields Valve's execution code reads.

**Fields to write, and when.** All are **SUPPORTED** reads.

| Field | Value | When | Read by |
|---|---|---|---|
| `brain+0xe68` (`S+0x60`) | a registered schedule object whose task list contains `TASK_WAIT_FOR_MOVEMENT` (for example the `SCHED_FORCED_GO` object from GetScheduleOfType `0x6f3ec0`, or the pointer read from `S+0x60` after a benchmark `MoveTo`) | once per brain (re-assert each tick, in case one of the clear callers in section 2.3 nulls it) | gate `0x8411d0`, `0x82ab70`, aim `0x82d7a0`/`0x868b10` |
| `brain+0xe50` (`S+0x48`) | the index of that task (1 for FORCED_GO per chapter 00a, to be confirmed by reading the task array) | with the above | gate, `0x82ab70` |
| zipline mode only: `S+0x60`/`S+0x48` | a schedule and index whose task is `TASK_BOT_EXECUTE_ZIPLINE_ABILITY`; `brain+0x1720` byte for that branch | while boarding | `0x82ab70` zipline branch |
| `brain+0x17b8` | 0 | every tick (slot 370 no longer clears it) | AimUpdate, set by UpdateMovement |
| `brain+0x1730` bit 0, `+0x1880`, `+0x1892` | per aim note §4 | per tick | AimUpdate |
| `[brain+0xd40]+0x48` | our enemy handle | on target change | aim |
| navigator goal | `SetGoal` | on intent change | Navigator::Move |

The alternative to the first two rows is the section 4 gate hook. It writes no scheduler fields; the aim and direction readers behave correctly with `SCHED_NONE`/`TASK_INVALID`.

**Who drives path advancement:** the brain entity's per-tick simulation (`0x611bd0` → `0x60ffa0` → Navigator::Move), not the think (section 3.2). **SUPPORTED** statically. If the experiment shows otherwise, our tick can call `0x611bd0(brain)` itself. It has its own once-per-tick guard, so a duplicate call is harmless.

**What our runner must replace:** the path request (`SetGoal`), arrival and failure detection (navigator polling), and every "what next". None of these is execution code, so writing them ourselves is not homebrew steering.

**Risks:**

1. The motor direction entry may be written by a task handler. This is the decisive UNKNOWN; section 6 phase B measures it.
2. External schedule writers: the clear callers `0x5e6000`, `0x60cb80`, `0x6168d0`, `0xd63a20`, the console command, and Deadworks `SetSchedule`/`MoveTo`. Re-assert the token each tick and never call the installers.
3. The schedule object's lifetime: it is a class-registered object, ASSUMED valid for the map. Re-resolve after map change and respawn.
4. With RunAI skipped, the navigator still calls owner callbacks on arrival and failure (`+0xcc8`, `+0xdf8`, `+0xf18`); those inspected are inert.
5. Offsets move on updates: patterns embed `+0xd32` (RunAI), `+0xe08` (gate) and `+0x17b8` (aim).
6. The engine's simulation of the brain entity is unobserved.

**Verdict: FEASIBLE on the static evidence.** One decisive runtime UNKNOWN remains: whether the motor's direction entry stays live with the think suppressed. Section 6 settles it in one match.

## 8. Keeping Valve's task runner but taking all "what next" authority

### 8.1 (a) Deadworks `OnNpcSelectSchedule`

Deadworks d210ecf hooks `CAI_BaseNPC::GetNewSchedule` (`Hooks/NpcSchedule.cpp`; pattern `48 89 5C 24 ?? 56 57 41 56 48 83 EC ?? 83 B9` in `deadworks_mem.jsonc`). It calls the original, offers the chosen id to plugins, and replaces it through GetScheduleOfType. On 6883 that pattern has exactly one hit, `0x5f8f00`. **SUPPORTED.** Whether the installed Deadworks build is d210ecf is ASSUMED.

| Path | Through GetNewSchedule? | Seen by the hook? |
|---|---|---|
| (i) Normal selection after completion, interrupt or state change (`0x6f9c81`) | yes | **yes** |
| (i') Selection when no schedule is installed (`0x6f9e20`) | yes | **yes** |
| (ii) Failed-schedule selection (`0x6f9bd4` → GetFailSchedule → slot 394 → MOVE_WITHOUT_GOAL) | **no** | **no**. This is how MOVE_WITHOUT_GOAL reached the bots in runs 107-134 regardless of any selection hook. |
| (iii) Direct installs: SetSchedule from ForceNpcGo/`MoveTo`, the console command `0x5e5a30`, `0x5cb2a0` | no | **no** (Deadworks' own comment says so) |
| (iii') Clears (`0x6eefe0`) | no; the next think's empty-schedule selection is seen | indirectly |

Inside GetNewSchedule, slot `+0xca0` (`0x61aa30`: NPC state 5 or 6) diverts selection to slot `+0xca8` (`0x618080`) instead of SelectSchedule. The hook still sees it, because it wraps GetNewSchedule.

### 8.2 (b) Condition-based interrupts

Interrupts end a running schedule inside MaintainSchedule: the interrupt test `0x5feb80` (level-triggered against the schedule's interrupt mask), the `COND_SCHEDULE_DONE`/`COND_TASK_FAILED` tests, and the NPC-state change (`+0xc40 != +0xc48`). They are evaluated every think from conditions the brain gathers (ChooseEnemy and the updater, including `COND_BOT_REEVALUATE`, which slot 394 itself raises through `+0x1898`). **SUPPORTED.**

An override at selection controls **what** follows. Valve still controls **when** the current schedule ends. If the override reinstalls the same schedule, it restarts at task 0, re-requesting the path. Selection-only override is therefore **not enough** for full authority.

### 8.3 (c) Minimal interception set, and an experiment

1. **StartSchedule `0x6f57f0`** is the single choke point for every install: both MaintainSchedule sites and SetSchedule. Hook it per brain. A transition is ours only when our code set an authorization token for exactly that schedule immediately before calling. Anything else is a leak; substitute ours or keep the old one. Signature: `48 89 5C 24 18 56 57 41 56 48 83 EC 60 48 8B F1 49 8B D8 48 8B 49 38 4C 8B F2 4C 8B C2 49 8B F9 48 8B 56 60` (unique).
2. **Interrupt test `0x5feb80`**: force "still valid" for our brains, or use only schedules with empty interrupt masks. This owns **when**.
3. **Clear `0x6eefe0`**: count it, or block it, for our brains.
4. Count GetFailSchedule `0x5f6740` (`40 53 56 57 41 56 41 57 48 83 EC 40 49 8B F0 4C 8B FA 4C 8B F1 48 8D 54 24 78 45 33 C0 48 81 C1 08 0E 00 00`, unique) to label fail-path leaks.

**Leak counter:** StartSchedule entries per brain without our token, plus clears, labelled by return address (`0x6f9cd7` MaintainSchedule select, `0x6f9e76` empty-select, `0x6fd1cc` SetSchedule) and by whether GetFailSchedule ran in the same think.
**One-run design:** one AI-off match, 12 bots. The first 5 minutes are counting only, to measure the natural leak rate per path. Then substitution is on for half the bots. Pass means zero un-tokened installs that take effect, and zero restarts caused by interrupts, on the substituted half.

### 8.4 Verdict

**Technically feasible with three or four hooks, but it fails the frame.** Keeping Valve's task runner means keeping RunAI, and RunAI runs condition gathering and ChooseEnemy every think. Interrupts and task failures computed from those conditions decide when schedules end. This is the brain running with its outputs filtered, which USER ruled unacceptable for the scheduler. **SUPPORTED** for the mechanics; the rejection is judgment against USER's stated rule. Section 7 keeps the same execution code with none of the brain.

## Reproduction

All reads are of the scratch copy; nothing writes outside `/var/tmp/deadlock-scratch/brainoff6883/`.

| File | Purpose |
|---|---|
| `full.asm` | `objdump -d -M intel --no-show-raw-insn -j .text` of the scratch DLL (423 MB) |
| `cg.py`, `cg.pkl` | direct-call graph with per-function scheduler-offset accesses |
| `reach.py <rva>` | reachability of scheduler readers and writers from a root |
| `fn.py`, `vt.py`, `s2r.py` | containing function from `.pdata`; vtable slot read (`vt.py 0x2b79ae0 <offsets>`); string file offset to RVA |
| `autosig.py`, `sig.py` | shortest unique masked prologue; pattern uniqueness check |
| `um.asm`, `ms.asm`, `pnt.asm`, `runai.asm`, `npcai.asm` | UpdateMovement, MaintainSchedule, PerformNPCThink, RunAI and the PhysicsSimulate-type listings |

Not done here: the writer of the motor slot entry `+0x20`; the roles of `0x5cb2a0` and the four clear callers; the meaning of path-status slot `+0x48`; any runtime observation.
