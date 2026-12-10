**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-12.24
**Updated:** 2026.11.30-12.24
**Purpose:** Say what the Deadlock bot system is, give the reading order of its technical documentation, and define the evidence labels used throughout.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: index
RM.lifecycle.stage: draft
RM.prov.author: n1 (Claude, Opus original)
RM.prov.grounding: the chapters and reference pages listed below; source snapshot at commit 3f7f431
```

# Deadlock bot system: technical documentation

The Deadlock bot system is a set of bots for Valve's game Deadlock, running on an isolated dedicated server. Three pieces of software share each bot. Valve's own native bot, written in C++, ships inside the game server. Deadworks is a modding framework that hosts .NET code inside that server. Our C# code, the FirstBot plugin and its libraries, runs inside Deadworks. It reads the game and Valve's bot, makes its own decisions or replicates Valve's, and hands actions back to the game.

This documentation describes the system as it actually is at source commit `3f7f431`, the build used for run 183, the newest run. It is not a design document. Where team reports and the source disagree, the source wins and the disagreement is stated.

## Evidence labels

Every material claim carries one of four labels.

| Label | Meaning |
|---|---|
| **DEMONSTRATED** | Observed in a game run. The run number and log are cited. |
| **SUPPORTED** | Read in our source at a file and line, decoded from Valve's binary with a cited artifact and address, or passed by a unit test. It shows the code says so, not that it works in a game. |
| **ASSUMED** | Stated in team documents without first-party evidence the documentation could find. |
| **UNKNOWN** | No evidence either way. |

Source paths are relative to the repository root at `3f7f431`. A frozen copy of that source sits beside this folder in `.super/source-3f7f431/`.

## What the documentation found

These are the findings that most affect the architecture. Each is set out with its evidence in the chapter linked.

1. **Valve's brain still makes or executes most decisions in every control run.** In REPLICA_CONTROL, Valve's native AI stays on for all twelve bots. Valve plans paths, steers, aims, fires, casts and buys. The replica chooses the schedule, the goal point for lane pushes and retreats, and the enemy when it has one, and hands these to Valve through `MoveTo`, `Stop` and `SetEnemy`. DEMONSTRATED in run 183. See [chapter 6](chapters/06_control-and-observability.md) and [chapter 5](chapters/05_replica-side-by-side.md).
2. **Most of the replica never runs in the game.** Its aim, gun, reload, shop, ability, enemy-chooser, steering, traversal and zipline classes are compiled and unit-tested but have no caller in the plugin. SUPPORTED by source. See [chapter 4](chapters/04_our-implementation.md).
3. **The buy and ability kill switches only switch off our code.** With both on in run 183, the controlled bots still acquired items and cast abilities through Valve's own brain. DEMONSTRATED. See [chapter 5](chapters/05_replica-side-by-side.md).
4. **Our code has driven bots with Valve's AI off only with the older homebrew brain.** In runs 107 to 134 our code decided, aimed and fired with the AI flag off, and five matches ended naturally. Step-by-step movement still came from Valve's navigator, which our code called. The replica has never driven a bot with Valve's AI off. See [chapter 6](chapters/06_control-and-observability.md) and [chapter 7](chapters/07_status-and-evidence.md).
5. **There is no per-bot or per-mechanic switch for Valve's brain.** The AI flag and the bot-brain console variables are global, and our code never writes native memory. Deadworks exposes a schedule-selection hook, `OnNpcSelectSchedule`, that could replace Valve's choice at the moment it is made; it is unused and untested for bots. See [chapter 3](chapters/03_interfaces-and-interop.md).
6. **The Valve decode on builds 6882 and 6883 is static reading of disassembly, almost none of it checked at runtime.** Ghidra was used only on build 6868. See [chapter 2](chapters/02_valve-native-bot.md).
7. **The modular architecture exists only as declarations.** The 27 module interfaces have no implementation. Behaviour lives in one static controller of 73 files and about 8,800 lines, and no test loads the plugin. See [chapter 4](chapters/04_our-implementation.md).
8. **Rule (A) parity stands at zero valid rows, and run 183 fails its own control bars.** See [chapter 7](chapters/07_status-and-evidence.md).

Team documents that claim otherwise, including the 11.09 feature matrix's "homebrew pathing" and "no Valve code runs on team 2", are contradicted by the source and by run 183. Each chapter ends with a table of such disagreements.

## Chapters

Read in order. Each chapter goes one level deeper than the one before.

1. [System architecture](chapters/01_system-architecture.md). Every system, layer and boundary, and who owns which function and data.
2. [Valve's native bot](chapters/02_valve-native-bot.md). Valve's C++ bot as reconstructed by decompilation, and where the reconstruction stops.
3. [Interfaces and interoperability](chapters/03_interfaces-and-interop.md). How native C++ becomes reachable from C#, and which links are proven.
4. [Our implementation](chapters/04_our-implementation.md). Our classes and how a game state becomes a decision and then an action.
5. [Valve and the replica, side by side](chapters/05_replica-side-by-side.md). Each Valve mechanism beside our replica of it, and a traced control frame.
6. [Control and observability](chapters/06_control-and-observability.md). What can be observed and controlled, at what granularity, and who decides in each mode.
7. [Status and evidence](chapters/07_status-and-evidence.md). What works, what is partial, what is unproven, and the evidence for each.
8. [Diagram index](chapters/08_diagram-index.md). Every diagram, by kind.

## Reference pages

1. [Glossary](reference/01_glossary.md). Every project term, defined.
2. [API and observable-state inventory](reference/02_api-inventory.md). Exposed APIs, native offsets and what each reports.
3. [Class inventory](reference/03_class-inventory.md). Every production class, its role and its category.
4. [Flags and modes](reference/04_flags-and-modes.md). Every environment switch and operating mode.
5. [Run register](reference/05_run-register.md). Runs, builds, modes and outcomes.
6. [Native symbol map](reference/06_native-symbol-map.md). Every identified native function, field and address.
