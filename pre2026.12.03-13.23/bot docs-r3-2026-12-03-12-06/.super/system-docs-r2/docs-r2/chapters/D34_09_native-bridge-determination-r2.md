**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-15.02
**Updated:** 2026.11.30-15.02
**Purpose:** Determine the bridge from our native C++ bot to Valve's own aim and movement controllers, and plan a prototype that proves it, with no homebrew controller anywhere.
**Audience:** The lead developer deciding the implementation strategy.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: plan
RM.lifecycle.stage: draft
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: as 09_native-bridge-determination.md; USER voice 2026.11.30 about 15:00 excluding homebrew aim and movement controllers
RM.prov.supersedes: chapters/09_native-bridge-determination.md (same day)
```

# Native bridge, revision 2: Valve's controllers only

## What changed

The first version of this plan proposed our own steering and a port of our own aim code. USER excluded that, with reason: several overnight runs and four weeks of work failed to produce a working homebrew aim or movement controller. **No homebrew aim or movement controller appears in this plan, as a step, a fallback or a later stage.** An unresolved binding stays an unresolved dependency and goes to USER; it never becomes permission to write a controller.

## Determination (unchanged)

Build the native adapter: our own C++ DLL behind one execution interface of ours, loaded by a small C# loader, with Deadworks unchanged. Extend Deadworks only if a new hook is needed. The reasons are in [revision 1](D41_09_native-bridge-determination.md#determination).

## The controllers we bind, and what is known

| Controller | Valve routine | Reachable today? | What blocks brain-off use | Evidence |
|---|---|---|---|---|
| Path following and steering | The navigator's movement routine `UpdateMovement` (0x854810), reached through Deadworks `ApplyMovement` | Yes. `ApplyMovement` calls only `UpdateMovement`, not the schedule ladder | Nothing for execution. It ran with the AI flag off in runs 107-134, about two million units per game | **DEMONSTRATED** movement; brain-free call path **SUPPORTED** (00a) |
| Navigator goal | Today set through `MoveTo`, which goes ForceNpcGo (0x1805f3c10) then SCHED_FORCED_GO | Yes, but through the brain's scheduler | The scheduler chose its own coasting schedule in 3-13% of samples when the forced move failed | **DEMONSTRATED** leak (00a) |
| Aim | Valve's aim routine, inside the brain's per-tick command builder (`UpdateInputCommands` 0x848440) | No. Only the brain's tick calls it, and its output lands in a brain field | The state it reads when the brain is not ticking is **UNKNOWN** | **SUPPORTED** static reading (00b) |
| Fire, reload, ability buttons | The player input command, then the pawn's weapon and ability components | Yes, through `OnProcessUsercmds` and `AbilityComponent.ToggleActivate` | None for execution | **DEMONSTRATED** fire and reload, runs 107-134 (00b) |
| Purchase | Valve's shop routine | No working route with the AI off | Needs one binding | **DEMONSTRATED** failure, runs 110-112 (00b) |

## Prototype and validation plan

| Step | Work | Acceptance, read from the game | Estimate | Authority |
|---|---|---|---|---|
| 0 | Brain-off enforcement: a run aborts if native AI is on while our bot drives; intent line on every ticket; AI flag read back as the first line of each run report | Unit test pins the guard; a run with AI on refuses to start | 0.5 h | Code change on a branch |
| 1 | Skeleton: C++ DLL built with MSVC; C ABI init, frame and usercmd entry points; C# loader hands it Deadworks' functions as a pointer table | DLL loads on the isolated server, frame calls counted, clean unload, no crash in 10 minutes | 1.5-2 h | **Native code: USER's go** |
| 2 | Movement through Valve's navigator, brain off: our C++ chooses the goal; `MoveTo` and `ApplyMovement` through the table, with the three fixes named in 00a (accept output only in FORCED_GO, re-issue when the brain leaves it, veto other picks through `OnNpcSelectSchedule`) | AI flag false; trace shows our C++, then the adapter, then Valve's navigator; bots reach goals; leak rate measured | 2 h | As step 1 |
| 3 | Navigator goal without the scheduler: locate the navigator's own goal-setting routine on 6883 and bind it by signature, replacing `MoveTo` | Same acceptance as step 2, with the scheduler absent from the call path and a leak rate of zero | 2-3 h, can start with step 2 | **Calling Valve internals: USER's go** |
| 4 | Valve's aim, brain off: bind Valve's aim routine; supply our target and the state it reads; copy its output angles into the input command; fire through the input command | AI flag false; damage and hit rate; output angles compared with Valve's own aim on the same target in a pure-Valve benchmark game | 3-4 h | As step 3 |
| 5 | Purchase binding | Item appears in inventory with souls spent | 2 h | As step 3 |
| 6 | Ruling for USER: which bindings hold, which need a hook (then extend Deadworks), which are blocked | Written ruling | 0.5 h | USER |

Total about 12 to 14 hours of working time; about 6 to 7 hours elapsed with steps 2-3 and 4-5 run in parallel. Everything runs on the isolated 6883 server, behind flags that default off, with no live-install writes.

## The deciding unknown

Step 4 decides feasibility for aim: whether Valve's aim routine produces correct angles when the brain is not ticking and our code supplies its inputs. If it cannot, the result goes to USER as a blocker with the evidence. It does not turn into a homebrew aim controller.

## Decisions needed from USER

1. Go on our own native DLL in the server process (steps 1-2).
2. Go on calling Valve's internal functions by signature (steps 3-5). These are calls, not hooks.
3. Whether the paused team resumes for this work.
