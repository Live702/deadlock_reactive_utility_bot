# Native bot core

The bot core is plain C++20 in its own DLL, `botcore.dll`, loaded into the Deadlock dedicated server. It decides what each bot should do; Valve's own code does it. During development a small Deadworks plugin loads the DLL and supplies the game services it needs. In Valve's tree the same core would call the game directly and neither Deadworks nor the plugin would ship.

## Layering

```
bot core (BotCore, C++)                       decides: goals, when to order, when to hold
  -> execution interface (IValveExecution)    the Valve routines the core may call, nothing else
     -> host table (HostTableExecution)       development implementation: C function pointers
        -> loader plugin (NativeBridgeHost)   [UnmanagedCallersOnly] C# wrappers over Deadworks
           -> Deadworks managed API            CAI_BaseNPC.MoveTo, CCitadelPlayerBotNPCBrain.ApplyMovement, Nav.FindPath
              -> Valve server.dll              navigator, movement executor, pawn physics
```

`native/botcore/src/execution.h` is the seam. The core includes only that header; it never sees the C ABI or Deadworks. An in-tree implementation of `IValveExecution` would call `CAI_BaseNPC`, `CCitadelPlayerBotNPCBrain` and the nav mesh directly, and the core would compile unchanged.

Movement uses Valve's navigator and movement executor. The core picks a goal and calls `MoveTo`; the navigator plans and follows the path; `ApplyMovement` turns the path into the usercmd's axes, view and traversal keys. The core contains no steering or aim math.

## The brain-off invariant

Valve's bot brain must be off whenever our bot drives. The brain runs when `CCitadelGameRules::IsBotMatch` is true, which reads the game-rules AI byte (Deadworks `Bots.AiEnabled`) or ConVar `citadel_solo_bot_match`. The loader reads both before every game frame and every usercmd it forwards (`FirstBot/NativeBridge/NativeBridgeGuard.cs`):

1. Both read false: the bridge drives.
2. Either reads true: the loader prints `N1_NATIVE_BRIDGE_ABORT {...}`, shuts the core down, unloads the DLL and stays inert for the rest of the session.
3. A readback is unavailable (no map yet): the bridge holds without driving and checks again next callback.

The loader never writes the AI flag. Every actuating host function (`move_to`, `stop`, `apply_movement`) also refuses unless the guard currently passes. Benchmarks of pure Valve bots are a separate mode with the bridge disabled.

With the flag off the brain entity still thinks. When a move order ends by failure it re-selects a schedule and can pick `SCHED_MOVE_WITHOUT_GOAL`, whose direction is Valve's choice (docs-r2 chapter 0a, section 3.2). The core closes that leak with two of the chapter's three named fixes: it runs `ApplyMovement` only while the brain holds `SCHED_FORCED_GO` and holds still otherwise (fix a), and it re-issues `MoveTo` every 0.5 s while the goal is unreached and the brain is not in `SCHED_FORCED_GO` (fix b). Fix c, vetoing the brain's schedule choice through `OnNpcSelectSchedule`, is not implemented.

## Seats

FirstBot's leash fixture still seats the bots and runs its own AI-off guard (`LeashAiGuard`). With `N1_NATIVE_BRIDGE=1` every seat belongs to the bridge, and FirstBot composes, orders, aims and writes input for none of them (`FirstBot/NativeBridge/NativeBridgeSeats.cs`, gates in `FirstBot.PlanCommandIntents`, `OnProcessUsercmdsCore` and `OnAbilityAttempt`). `N1_FIRSTBOT_YIELD=1` gives the same hand-over without loading the bridge.

## ABI

The contract is `native/botcore/include/botcore_abi.h`, version 1, mirrored in `FirstBot/NativeBridge/BotcoreAbi.cs`. Struct sizes are pinned on both sides (`static_assert` in `exports.cpp`, `BotcoreAbi.ValidateLayout`). Any layout or meaning change needs a new `BOTCORE_ABI_VERSION`.

| Export | Purpose |
|---|---|
| `uint32_t botcore_get_abi_version(void)` | The DLL's ABI version; callable before init |
| `int32_t botcore_init(const BotcoreHostTable*, uint32_t abiVersion)` | Validates version, table size and every function pointer; copies the table |
| `void botcore_frame(const BotcoreFrame*)` | Once per game frame while the bridge drives |
| `int32_t botcore_usercmd(int32_t slot, BotcoreUsercmd*)` | Once per usercmd of an owned bot; nonzero means write the command back |
| `void botcore_shutdown(void)` | Stops outstanding move orders; idempotent |

The host table carries the configuration (test-goal flag and goal) and these services: `log`, `emit_receipt`, `get_owned_bots`, `find_path`, `move_to`, `stop`, `get_schedule`, `apply_movement`. All calls happen on the game thread. No C++ exception crosses the boundary.

## Building and testing

The C++ build uses MSVC 14.51 from Visual Studio 18 Community (override the location with `BOTCORE_VS_DIR`).

```bash
native/botcore/build.sh          # from WSL; runs build.cmd through cmd.exe, which calls vcvars64.bat
```

```bat
native\botcore\build.cmd         :: from a Windows prompt
```

Both compile `build\botcore.dll` (`/std:c++20 /W4 /WX /MT`) and `build\signature_scan_test.exe`, then run the scanner tests. The tree must sit on a Windows drive so `cl.exe` can reach it.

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
| `N1_NATIVE_BRIDGE_MOVE=1` | Sends every owned bot to the test goal |
| `N1_NATIVE_BRIDGE_GOAL=x,y,z` | The test goal, world units |
| `N1_FIRSTBOT_YIELD=1` | FirstBot yields its seats without the bridge (bots stand idle) |

Server log lines:

| Tag | When |
|---|---|
| `N1_NATIVE_BRIDGE {"event":"load",...}` | Load receipt: DLL path, DLL and loader ABI versions, AI flag and `citadel_solo_bot_match` readback, guard verdict |
| `N1_NATIVE_BRIDGE {"event":"guard"/"owned"/"refused",...}` | Guard verdict changes, owned-slot changes, refusals |
| `N1_NATIVE_BRIDGE_ABORT {...}` | Valve's brain was on; the bridge stopped |
| `N1_NATIVE_BRIDGE_CORE {"level":...,"message":...}` | Core log: init, path receipts, orders, schedule transitions, heartbeat every 10 s, shutdown |
| `N1_NATIVE_MOVE {...}` | One per usercmd of an owned bot: schedule, whether the executor ran and produced non-zero axes, goal distance, and `leak` (goal unreached under a schedule we did not install) |
| `N1_FIRSTBOT_YIELD {...}` | FirstBot's confirmation that it yields its seats |

## Not done yet

1. The binding to Valve's aim routine. `src/signature_scan.h` (pattern parsing, unique-match search over a module's executable sections) is in place for it.
2. Fix c of the scheduler leak (`OnNpcSelectSchedule` veto) and any stop-without-`Stop` hold; the core still calls `Stop` at shutdown.
3. Goals beyond about 3000 u of path: `MoveTo` mostly fails there. The core logs a warning from its path receipt but does not split the trip into legs.
4. Anything beyond movement to one fixed goal: targets, fire, abilities, purchases, ziplines and unstick are not in the core.
5. An in-game run. Everything above is tested offline only; no part has run inside the server.
