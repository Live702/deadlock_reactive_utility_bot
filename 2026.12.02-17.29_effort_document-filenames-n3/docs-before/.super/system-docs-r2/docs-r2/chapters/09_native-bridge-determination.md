**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-14.54
**Updated:** 2026.11.30-14.54
**Purpose:** Determine whether a native adapter or an extension of Deadworks is the better bridge from our C++ bot to Valve's execution code, and plan a prototype that validates it.
**Audience:** The lead developer deciding the implementation strategy.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: plan
RM.lifecycle.stage: draft
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: objdump export tables of bot-6883 server.dll, engine2.dll, navsystem.dll, schemasystem.dll; 2026.11.24-20.36_research_deadworks-framework-implementation-reference.md (Deadworks v0.6.5 source at d210ecf); chapters 00a, 00b, 01, 03 and reference/02 of this edition; local toolchain check 2026.11.30 14:55
```

# Native bridge: determination and prototype plan

## The question

Our bot is to be native C++ that decides everything, with Valve's brain off, and that calls Valve's execution code: navigation, the player input command, the pawn's weapon and ability components. Two ways were proposed to bridge from our C++ to Valve's compiled code.

1. **A native adapter.** Our own C++ DLL, loaded into the server process, that binds to Valve's compiled code and gives our bot an API of our own.
2. **Extending Deadworks.** Adding native bindings to Deadworks' own native host, which means forking and rebuilding it.

## Facts that decide it

| Fact | Evidence |
|---|---|
| Valve's DLLs export almost nothing. `server.dll`, `engine2.dll`, `navsystem.dll` and `schemasystem.dll` each export `CreateInterface` and `InstallSchemaBindings` plus resource metadata; `engine2.dll` also exports `Source2Main`. Every bot routine is internal. | **SUPPORTED**: `objdump -p` export tables, build 6883 |
| So any bridge to a bot routine uses the same four techniques whichever host does it: published interfaces through `CreateInterface`, schema fields, virtual functions through RTTI vtables, and signature scans for internal functions. | **SUPPORTED** by the export tables; Deadworks uses the last three (chapter 3) |
| Deadworks already exposes most of the execution layer a brain-off bot needs: navigation path queries (`Nav.FindPath`, `GetArea`, `GetGroundHeight`, `Raycast`), rewriting the bot's input command (`OnProcessUsercmds`), ability activation (`AbilityComponent.ToggleActivate`), entity and schema reads, traces, console variables. | **SUPPORTED**: Deadworks source at v0.6.5 (research reference lines 109-169); reference/02 |
| What Deadworks does not expose, and the brain-off design needs: a working purchase call, and Valve's aim calculation, which sits inside the brain's tick. | **SUPPORTED**: chapter 00b |
| Deadworks is open source (GitHub, v0.6.5, commit d210ecf) and builds with Visual Studio 2026 C++, the .NET 10 SDK and protobuf 3.21.8. Its license was not checked. | **SUPPORTED** (research reference line 273); license **UNKNOWN** |
| A C++ toolchain is installed on this machine: Visual Studio 18 Community with MSVC 14.51 and `vcvars64.bat`. | **SUPPORTED**: local check 14:55 |

## Determination

**Build the native adapter, our own DLL. Do not fork Deadworks now.**

1. **Separation for Valve.** Our bot calls one C++ interface of our own, the execution interface. In development, the adapter implements it. In Valve's tree, the same interface would be implemented by direct calls, and neither Deadworks nor the adapter ships. A fork would tie our work to a third-party host that Valve would never take.
2. **Most of the bridge already exists.** Deadworks already exposes navigation, the input command, abilities and entity state. The adapter can use those through a small table of function pointers that our C# loader hands it at start-up, with no change to Deadworks. Only the missing pieces, purchasing and possibly Valve's aim calculation, need bindings of our own.
3. **Smaller blast radius.** The adapter changes nothing in `deadworks.exe`, which sits at the protected fixed path and is covered by the firewall rule. A fork means rebuilding that executable and merging every upstream Deadworks update ourselves.
4. **The binding work is the same either way.** With nothing exported, a new binding is a signature scan or a vtable lookup in both routes, and both need a per-build check.

**When to switch to extending Deadworks:** only if the bot needs a new *hook*, meaning Valve's code calling ours at a point Deadworks does not already intercept. Deadworks already has the detour machinery for that, and a small, focused change offered upstream would then be better than a second hooking layer of our own.

**Caveat.** The aim calculation can be bridged only by calling an internal brain function with the brain off. Whether that works depends on state the brain normally maintains, which is **UNKNOWN**. The fallback is our decompiled analogue, `ValveAimMotor`, ported to C++ and proven equivalent against a pure-Valve benchmark.

## Where each piece sits on the containment diagram

| Piece | Region | Interface on every crossing |
|---|---|---|
| Bot core: decisions, our brain | Native, our DLL | Calls only our execution interface |
| Adapter: implements the execution interface | Native, our DLL | Function pointers from the C# loader, for what Deadworks exposes; own signature-resolved bindings for purchasing and, if proven, aim |
| C# loader plugin, about 100 lines | Managed, our assembly | `NativeLibrary.Load`; forwards `OnGameFrame` and `OnProcessUsercmds` to exported C entry points; passes the function-pointer table at start-up |
| Deadworks | Native host and managed API | Unchanged |
| Valve's brain | server.dll | **No arrow.** Off, run only as a benchmark. Our raw reads of its private fields are retired. |

## Prototype and validation plan

Each step has one acceptance test, read from the game, not from our own logs alone. Estimates are working time for one instance.

| Step | Work | Acceptance | Estimate | Authority |
|---|---|---|---|---|
| 0 | Brain-off enforcement: invert the seating guard so a run aborts if native AI is on while our bot drives; the intent line on every ticket; the native AI flag read back as the first line of every run report | Unit test pins the guard; a run with AI on refuses to start | 0.5 h | Code change on the branch |
| 1 | Skeleton: C++ DLL built with MSVC from WSL; C ABI `botcore_init`, `botcore_frame`, `botcore_usercmd`; C# loader passes the function-pointer table | On the isolated server: DLL loads, frame calls counted, unload clean, no crash in 10 minutes | 1.5-2 h | **Native code: USER's go** |
| 2 | Movement with the brain off: C++ picks a goal, gets a path from `Nav.FindPath` through the table, steers by writing movement keys into the input command | AI flag read back false; a call-path trace shows C++ to adapter to Nav; bots reach goals | 2 h | As step 1 |
| 3 | Aim and fire with the brain off: port `ValveAimMotor` to C++; C++ chooses the target; writes view angles and attack into the input command | AI flag false; damage dealt and hit rate; aim compared with a pure-Valve reference game on the same build | 2 h, parallel with step 2 | As step 1 |
| 4 | One own binding: resolve one internal function on 6883 by signature (the purchase routine, or Valve's aim calculation) and call it in isolation | Item appears in inventory, or the angle matches Valve's in the benchmark; a per-build check script confirms the signature | 2-3 h | **Calling Valve internals: USER's go** |
| 5 | Decision point: adapter enough, or a hook needed and Deadworks extended | Written ruling for USER | 0.5 h | USER |

Total about 8 to 10 hours of working time, about 5 to 6 hours elapsed with steps 2 and 3 in parallel. Every step runs on the isolated 6883 server, behind a flag, default off; nothing writes to the live install.

## Decisions needed from USER

1. Go on native code: our own DLL loaded into the server process (steps 1 to 3).
2. Go on calling Valve's internal functions by signature (step 4). This is a call, not a hook.
3. Whether the paused team resumes for this work.
