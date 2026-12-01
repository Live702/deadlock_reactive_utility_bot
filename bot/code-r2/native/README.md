# Native bot core

The bot core is plain C++20 in its own DLL, `botcore.dll`, loaded into the Deadlock dedicated server. It decides what each bot should do; Valve's own code does it. During development a small Deadworks plugin loads the DLL and supplies the game services it needs. In Valve's tree the same core would call the game directly and neither Deadworks nor the plugin would ship.

## Layering

```
bot core (BotCore, C++)                       decides: goals, targets, when to order, when to hold
  -> execution interface (IValveExecution)    the Valve routines the core may call, nothing else
     -> host table (HostTableExecution)       development implementation: C function pointers
        -> loader plugin (NativeBridgeHost)   [UnmanagedCallersOnly] C# wrappers over Deadworks
           -> Deadworks managed API            CAI_BaseNPC.MoveTo/SetEnemy, CCitadelPlayerBotNPCBrain.ApplyMovement, Nav.FindPath
              -> Valve server.dll              navigator, movement executor, pawn physics
     -> ValveAim (in the DLL)                 Valve's AimUpdate, resolved by signature, called directly
```

`native/botcore/src/execution.h` is the seam. The core includes only that header; it never sees the C ABI or Deadworks. An in-tree implementation of `IValveExecution` would call `CAI_BaseNPC`, `CCitadelPlayerBotNPCBrain` and the nav mesh directly, and the core would compile unchanged.

Movement uses Valve's navigator and movement executor. The core picks a goal and calls `MoveTo`; the navigator plans and follows the path; `ApplyMovement` turns the path into the usercmd's axes, view and traversal keys. Aim uses Valve's `AimUpdate` (below). The core contains no steering or aim math. Its one piece of geometry turns Valve's aim angles into a look point for `ApplyMovement`, so that the path is projected onto the view the usercmd will carry.

## The brain-off invariant

Valve's bot brain must be off whenever our bot drives. The brain runs when `CCitadelGameRules::IsBotMatch` is true, which reads the game-rules AI byte (Deadworks `Bots.AiEnabled`) or ConVar `citadel_solo_bot_match`. The loader reads both before every game frame and every usercmd it forwards (`FirstBot/NativeBridge/NativeBridgeGuard.cs`):

1. Both read false: the bridge drives.
2. Either reads true: the loader prints `N1_NATIVE_BRIDGE_ABORT {...}`, shuts the core down, unloads the DLL and stays inert for the rest of the session.
3. A readback is unavailable (no map yet): the bridge holds without driving and checks again next callback.

The loader never writes the AI flag. Every actuating host function (`move_to`, `stop`, `apply_movement`) also refuses unless the guard currently passes. Benchmarks of pure Valve bots are a separate mode with the bridge disabled.

With the flag off the brain entity still thinks. When a move order ends by failure it re-selects a schedule and can pick `SCHED_MOVE_WITHOUT_GOAL`, whose direction is Valve's choice (docs-r2 chapter 0a, section 3.2). The core closes that leak with two of the chapter's three named fixes: it runs `ApplyMovement` only while the brain holds `SCHED_FORCED_GO` and holds still otherwise (fix a), and it re-issues `MoveTo` every 0.5 s while the goal is unreached and the brain is not in `SCHED_FORCED_GO` (fix b). Fix c, vetoing the brain's schedule choice through `OnNpcSelectSchedule`, is not implemented.

## Seats

FirstBot's leash fixture still seats the bots and runs its own AI-off guard (`LeashAiGuard`). With `N1_NATIVE_BRIDGE=1` every seat belongs to the bridge, and FirstBot composes, orders, aims and writes input for none of them (`FirstBot/NativeBridge/NativeBridgeSeats.cs`, gates in `FirstBot.PlanCommandIntents`, `OnProcessUsercmdsCore` and `OnAbilityAttempt`). `N1_FIRSTBOT_YIELD=1` gives the same hand-over without loading the bridge.

## Valve's aim routine

With `N1_NATIVE_AIM=1` the core aims each owned bot with Valve's own `AimUpdate` (server.dll RVA `0x8705d0` on 6883 and 6882), following `2026.11.30-12.20_effort_bot-system-docs/native-bridge/aim-routine-6883.md` ("the spec"). The core chooses the target (the nearest living enemy hero within 3000 u) and the fire decision (always off in this skeleton); Valve computes the view.

1. **Binding.** At init the DLL scans the executable sections of the loaded `server.dll` for the spec's signature. It binds only if the signature matches exactly once and five instructions inside the matched body still use the fields the binding touches (`+0x1868`, `+0x176c`, `+0xef8`, `+0x17ac`, `+0x17a8`). Otherwise it prints `N1_NATIVE_AIM_ABORT {...}` and aim stays off; movement is unaffected. No address is a constant.
2. **Brain fields.** Every read and write of brain memory goes through `BrainAimFields` (`src/valve_aim.h`), whose named offsets each cite the instruction that uses them.
3. **Call sequence** (`ValveAim::Run`, spec section 4), once per bot per simulated tick on the game thread: check brain, pawn (and that it is the slot's pawn), VData and bot pointers; seed the aim state from the pawn's view once per life; `SetEnemy` through the host table and read the brain's enemy back; clear the suppression byte `+0x17b8`; set bit 0 of `+0x1730` from our fire decision; skip the call (keeping last tick's angles) if the no-target branch's path lookup would fail, the crash case C4; call; read `+0x17a8`/`+0x17ac`, rejecting non-finite values and clamping pitch to ±89; read `+0x176c` to see which entity Valve actually aimed at.
4. **Output ownership** (`src/aim_policy.h`). Valve's angles reach the usercmd only when the call completed, aimed at exactly our target (`+0x176c` equals it), the enemy was installed and read back as our target, and the angles are finite. Anything else (rejected, substituted, no target, a skipped call, a readback mismatch) holds the bot's current view, applies no new one, and records the reason. A held tick never reuses an earlier output.
5. **Fault latch.** The first access violation inside `AimUpdate` switches aim off for every bot for the rest of the session and prints one `N1_NATIVE_AIM_FAULT` row (slot, tick, exception code, instruction and data addresses, offset from the `AimUpdate` entry). The fault is caught rather than allowed to take the server down; this is a development safeguard, and the binding is never retried.

When the output is applied, the usercmd carries pitch and yaw from `AimUpdate`, roll 0. Each call can print one `N1_NATIVE_AIM` row (throttled; see Server log lines): running counts of attempts and completed calls, our target, the enemy read back, the suppression byte before clearing, the path-lookup result, whether the call ran or why it was skipped, the entity `AimUpdate` aimed at, the verdict (`accepted`, `rejected` when `+0x176c` is -1, `substituted` when Valve aimed at something else such as a soul orb, `no-target`), whether the output was applied or the hold reason, the output angles, and the geometry for an offline error metric (the bot's eye, the target's origin and eye, and the aimed entity's origin when it is not our target). Every 10 s of game time `N1_NATIVE_AIM_SUMMARY` totals attempts, completed calls, accepted-and-applied, rejected, substituted, no-target, other holds, path-lookup skips, other skips and faults, so a run shows whether the routine actually ran. These rows answer the spec's runtime unknowns A1 to A6.

## Our reconstruction of AimUpdate

`native/botcore/src/reconstructed_aim.{h,cpp}` is AimUpdate rewritten in C++ as a pure function over an explicit input record, with its five math helpers; `aim_native` reads the inputs from the game, `aim_capture` captures one call of Valve's routine and compares ours with it bit for bit. The reconstruction, its scope and the proof standard are in `2026.11.30-12.20_effort_bot-system-docs/native-bridge/aim-reconstruction-6883.md`. Three flags, all default off:

1. `N1_AIM_RECONSTRUCT_COMPARE=1` (needs `N1_NATIVE_AIM=1`): Valve's AimUpdate still drives the bridge's bots. Each call is captured (brain state before, every RandomFloat draw through the import slot, MXCSR, Valve's result, the world read right after) and ours runs on the captured copy.
2. `N1_AIM_RECONSTRUCT_DRIVE=1` (needs `N1_NATIVE_AIM=1`, excludes compare): ours runs in Valve's place on the bridge's own target and its angles drive the bot; Valve's AimUpdate is not called. Calls that reach the ability-aim hold or the per-shot error hold the view (outside the reconstructed slice). Use only after the comparison has shown equality.
3. `N1_AIM_RECONSTRUCT_OBSERVE=1` with `N1_NATIVE_BRIDGE` unset and `N1_NATIVE_BRIDGE_DLL` set: a pure-Valve run. The DLL loads to observe only, owns no seat, and patches AimUpdate's first 14 bytes to a wrapper that captures each of Valve's own calls around the unchanged routine; comparison and receipts run on the next game frame. The patch and the RandomFloat import-slot swap are undone at shutdown.

## ABI

The contract is `native/botcore/include/botcore_abi.h`, version 4, mirrored in `FirstBot/NativeBridge/BotcoreAbi.cs`. Struct sizes are pinned on both sides (`static_assert` in `exports.cpp`, `BotcoreAbi.ValidateLayout`). Any layout or meaning change needs a new `BOTCORE_ABI_VERSION`.

| Export | Purpose |
|---|---|
| `uint32_t botcore_get_abi_version(void)` | The DLL's ABI version; callable before init |
| `int32_t botcore_init(const BotcoreHostTable*, uint32_t abiVersion)` | Validates version, table size and every function pointer; copies the table |
| `void botcore_frame(const BotcoreFrame*)` | Once per game frame while the bridge drives |
| `int32_t botcore_usercmd(int32_t slot, BotcoreUsercmd*)` | Once per usercmd of an owned bot; nonzero means write the command back |
| `void botcore_shutdown(void)` | Stops outstanding move orders; idempotent |

The host table carries the configuration (movement flag, fixed goal or per-bot host goals, native-aim flag) and these services: `log`, `emit_receipt`, `get_owned_bots` (with each bot's lane and, in lane mode, its goal), `get_heroes`, `get_entity_position`, `find_path`, `move_to`, `stop`, `get_schedule`, `apply_movement`, `get_native_objects` (brain and pawn pointers for the aim binding), `set_enemy`. All calls happen on the game thread. No C++ exception crosses the boundary.

## Building and testing

The C++ build uses MSVC 14.51 from Visual Studio 18 Community (override the location with `BOTCORE_VS_DIR`).

```bash
native/botcore/build.sh          # from WSL; runs build.cmd through cmd.exe, which calls vcvars64.bat
```

```bat
native\botcore\build.cmd         :: from a Windows prompt
```

Both compile `build\botcore.dll` (`/std:c++20 /W4 /WX /MT`) and four test programs, then run them: `signature_scan_test.exe`, `valve_aim_test.exe` (the call sequence on a fake brain block, a real access violation, resolution on synthetic images), `bot_core_test.exe` (the core against a scripted execution: aim output ownership, fault latch, counters, per-bot goals) and `reconstructed_aim_test.exe` (the reconstruction on hand-built cases, the reader's layout, drive mode, comparison, serialization, receipts, the draw recorder). `reconstructed_aim_test.exe --valve-dll <server.dll> [calls] [helperCases]` also runs the offline benchmark against Valve's original instructions, and `--replay <capture>` replays a mismatch row. The tree must sit on a Windows drive so `cl.exe` can reach it. `valve_aim_test.exe` also takes `server.dll` file paths as arguments and resolves `AimUpdate` in each (files are only read):

```bash
native/botcore/build/valve_aim_test.exe "$(wslpath -w <copy of 6883 server.dll>)" "$(wslpath -w <copy of 6882 server.dll>)"
```

```bash
# Plugin, 0 errors and 0 warnings
dotnet build FirstBot -c Release -p:NuGetAudit=false -p:DeadworksManagedDir=<server>/game/bin/win64/managed
# Guard, settings and seat hand-over tests
dotnet test tests/NativeBridge.Tests -c Release -p:NuGetAudit=false
# ABI round trip against the built DLL (Windows dotnet, x64)
dotnet.exe build tests/NativeBridgeHarness -c Release
dotnet.exe tests/NativeBridgeHarness/bin/Release/net10.0/NativeBridgeHarness.dll <path to botcore.dll>
```

## Running

| Variable | Meaning |
|---|---|
| `N1_NATIVE_BRIDGE=1` | Enables the loader and the FirstBot seat hand-over. Default off. |
| `N1_NATIVE_BRIDGE_DLL` | Absolute Windows path of `botcore.dll`; keep it outside the server tree |
| `N1_NATIVE_BRIDGE_MOVE=1` | Moves every owned bot to a goal |
| `N1_NATIVE_BRIDGE_GOAL_MODE=lane` | Each bot's goal is the vertex of its own lane's centerline (`config/lane-selected.json`) nearest the midpoint between that lane's two guardians (`config/classifier-ground-reference-v3.json`), using the bot's `BotLane`. On dl_midtown the goals are about 1,800 to 2,500 u from every seat. Used only on the map the geometry names. Default `fixed`. |
| `N1_NATIVE_BRIDGE_GOAL=x,y,z` | The single goal for `fixed` mode, world units |
| `N1_NATIVE_AIM=1` | Aims owned bots with Valve's `AimUpdate`. Default off. |
| `N1_FIRSTBOT_YIELD=1` | FirstBot yields its seats without the bridge (bots stand idle) |
| `N1_AIM_RECONSTRUCT_COMPARE=1` | Compare our AimUpdate with Valve's on every call; Valve's drives. Needs `N1_NATIVE_AIM=1` |
| `N1_AIM_RECONSTRUCT_DRIVE=1` | Our AimUpdate drives; Valve's is not called. Needs `N1_NATIVE_AIM=1` |
| `N1_AIM_RECONSTRUCT_OBSERVE=1` | Pure-Valve run: compare each of Valve's own AimUpdate calls. Excludes `N1_NATIVE_BRIDGE=1`; needs `N1_NATIVE_BRIDGE_DLL` |

Server log lines:

| Tag | When |
|---|---|
| `N1_NATIVE_BRIDGE {"event":"load",...}` | Load receipt: DLL path, DLL and loader ABI versions, AI flag and `citadel_solo_bot_match` readback, guard verdict |
| `N1_NATIVE_BRIDGE {"event":"guard"/"owned"/"refused",...}` | Guard verdict changes, owned-slot changes, refusals |
| `N1_NATIVE_BRIDGE_ABORT {...}` | Valve's brain was on; the bridge stopped |
| `N1_NATIVE_BRIDGE_CORE {"level":...,"message":...}` | Core log: init, path receipts, orders, schedule transitions, heartbeat every 10 s, shutdown |
| `N1_NATIVE_MOVE {"event":"goal",...}` | Once per bot and goal: slot, lane, source (`fixed` or `host`) and goal (null when the bot has none) |
| `N1_NATIVE_MOVE {...}` | Per owned bot, on every change of state, schedule, executor result, non-zero axes or leak, and otherwise at most every 0.25 s of game time; `suppressed` counts the usercmds since the last row: schedule, whether the executor ran and produced non-zero axes, goal distance, and `leak` (goal unreached under a schedule we did not install) |
| `N1_NATIVE_AIM {...}` | `{"event":"bound",...}` once at init with the resolved RVA, then per bot on every change of verdict, skip, applied or target, and otherwise at most every 0.25 s of game time; `suppressed` counts the calls since the last row. Run 184 printed every call and ran at half speed. |
| `N1_NATIVE_AIM_SUMMARY {...}` | Every 10 s of game time while aim was bound: the aim totals |
| `N1_NATIVE_AIM_FAULT {...}` | The first fault inside `AimUpdate`; aim is off for the session after it |
| `N1_NATIVE_AIM_ABORT {...}` | `AimUpdate` was not bound: signature not found exactly once, or a field anchor moved |
| `N1_FIRSTBOT_YIELD {...}` | FirstBot's confirmation that it yields its seats |
| `N1_AIM_RECONSTRUCT {...}` | Compare and observe: one row per mismatch (at most 64 per 10 s, with the replayable `capture`), matches at most every 0.25 s per bot; the ten compared floats for Valve and ours, their differences, the aimed handles, Valve's draws, `step`, `exact` |
| `N1_AIM_RECONSTRUCT_SUMMARY {...}` | Every 10 s of game time: calls, exact, mismatches, failures, counts by step, max and p50/p90/p99 differences, draw and handle mismatches, non-default MXCSR, and running totals |
| `N1_AIM_RECONSTRUCT_FAILURE {...}`, `N1_AIM_RECONSTRUCT_ABORT {...}` | A call that could not be captured; the observe binding refused |
| `N1_AIM_RECONSTRUCT_OBSERVE {"event":...}` | Observe-mode load receipt and refusals |

## Not done yet

1. Firing. The core's fire decision is always off, so `AimUpdate`'s per-shot error path (Attack bit set) has not run, and no Attack button is pressed. Targets are the nearest enemy hero only; the ability-aim hold (`+0x1880`, `+0x1892`) is left to its stale values.
2. Fix c of the scheduler leak (`OnNpcSelectSchedule` veto) and any stop-without-`Stop` hold; the core still calls `Stop` at shutdown.
3. Goals beyond about 3000 u of path: `MoveTo` mostly fails there. The core logs a warning from its path receipt but does not split the trip into legs. Lane mode shortens the trip but does not remove the limit.
4. Anything beyond movement to one fixed goal: targets, fire, abilities, purchases, ziplines and unstick are not in the core.
5. An in-game run. Everything above is tested offline only; no part has run inside the server. The aim binding's runtime assumptions (spec section 4.1, A1 to A8) are open until then.
