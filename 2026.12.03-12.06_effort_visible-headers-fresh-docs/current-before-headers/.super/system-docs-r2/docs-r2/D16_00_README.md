**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-12.24
**Updated:** 2026.11.30-14.24
**Purpose:** Say what the Deadlock bot system is, give the reading order of its technical documentation, and define the evidence labels used throughout.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: index
RM.lifecycle.stage: draft
RM.prov.author: n1 (Claude, Opus original)
RM.prov.grounding: the chapters and reference pages listed below; source snapshot at commit 3f7f431; USER rulings 2026.11.30-13.58 and 2026.11.30-14.16 (root user-thinking files)
RM.prov.supersedes: docs/00_README.md (2026.11.30 first edition)
```

# Deadlock bot system: technical documentation

The Deadlock bot system is a set of bots for Valve's game Deadlock, running on an isolated dedicated server. Three pieces of software share each bot. Valve's own native bot, written in C++, ships inside the game server. Deadworks is a modding framework that hosts .NET code inside that server. Our C# code, the FirstBot plugin and its libraries, runs inside Deadworks. It reads the game and Valve's bot, makes its own decisions or replicates Valve's, and hands actions back to the game.

This documentation describes the system as it actually is at source commit `3f7f431`, the build used for run 183, the newest run. It is not a design document. Where team reports and the source disagree, the source wins and the disagreement is stated.

## The frame: Valve's code and Valve's brain

Valve's server code has two layers that this documentation keeps apart.

**Valve's brain** is the decision layer: gathering conditions, selecting schedules, sequencing tasks, choosing enemies, and deciding on its own to move, shoot, cast or buy.

**Valve's execution code** is everything the brain calls to act: the navigation mesh and path queries, the pawn's movement, the player input command (view angles, attack, reload, ability buttons, movement keys), and the weapon, ability and shop components.

The design goal is to use Valve's execution code and to keep Valve's brain off. Our own decision engine decides and calls the execution code, either from C# through bindings or from native C++ added beside Valve's DLLs. The preferred end state is native C++ written the way Valve writes it, so Valve could adopt it with little vetting. After the replica directive of 2026.11.28, Valve's brain may run only as a benchmark: pure-Valve reference games and the shadow comparison. Any other use since then is labelled DRIFT. The rulings are recorded at the project root in `2026.11.30-13.58_user-thinking_valve-code-yes-brain-benchmark-only.md` and `2026.11.30-14.16_user-thinking_valve-adoptable-native-cpp.md`.

![Containment and interfaces: one process, one address space](diagrams/a-containment-interfaces.svg)

The diagram above is the map for everything that follows. Boxes show where code runs and which memory manager owns which objects. Every arrow between boxes that are not nested names the interface it crosses. An arrow with no interface is effectively hacking: the red dashed arrows are our raw reads of Valve's private memory at fixed offsets.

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

1. **Our current control mode connects at the wrong layer.** REPLICA_CONTROL, the mode of runs 168 to 183, keeps Valve's brain running and steers it with `MoveTo`, `SetEnemy` and `SetSchedule`. Those calls enter the brain's own schedule system, and the brain overwrites them. In run 183 the brain chose every enemy and bought, levelled and cast on its own. This is DRIFT under the 2026.11.28 directive. See [chapter 6](chapters/D31_06_control-and-observability.md) and [chapter 7](chapters/D32_07_status-and-evidence.md).
2. **The layer below the brain is the player input path, and it already works with the brain off.** Each tick Valve's bot decides, then a command builder writes an ordinary player input command. In runs 107 to 134 the AI flag was off, our engine decided, and our code wrote aim, fire and reload into that command; seven matches ended naturally. DEMONSTRATED. See [00b](chapters/D25_00b_brain-off-aim-fire-abilities-purchases.md).
3. **Movement with the brain off works through Valve's navigator, with one leak.** In those runs our engine called `MoveTo` and `ApplyMovement` and the bots covered about two million units per game. `ApplyMovement` itself is brain-free, but `MoveTo` still runs through the brain's scheduler: when our forced move failed, the scheduler picked its own coasting schedule in 3 to 13 percent of samples. DEMONSTRATED. Three fixes in our code are named. See [00a](chapters/D24_00a_brain-off-movement.md).
4. **Valve's aim, fire, reload and ability-choice routines are reachable only from the brain's tick.** They cannot be called on their own today. They can be kept by a native hook that calls them with our inputs, which needs USER's approval for native code, or by our decompiled analogues. One of those, `ValveAimMotor`, has run in a game. SUPPORTED by static decode. See [00b](chapters/D25_00b_brain-off-aim-fire-abilities-purchases.md).
5. **Casting, level-up and buying have no working brain-free route yet.** Our cast and level-up planning runs only on the AI-on branch, and every buy attempted with the AI off failed. Buying needs one Deadworks addition, which waits on USER. See [00b](chapters/D25_00b_brain-off-aim-fire-abilities-purchases.md).
6. **Most of the replica never runs in the game.** Its aim, gun, reload, shop, ability, steering, traversal and zipline classes are compiled and unit-tested but have no caller in the plugin. These are the decompiled analogues a brain-off design would use. See [chapter 4](chapters/D29_04_our-implementation.md).
7. **The Valve decode on builds 6882 and 6883 is static reading of disassembly**, almost none of it checked at runtime, and Ghidra was used only on build 6868. See [chapter 2](chapters/D27_02_valve-native-bot.md).
8. **The modular architecture exists only as declarations**, and no test loads the plugin. See [chapter 4](chapters/D29_04_our-implementation.md).

## Chapters

Start with the two brain-off chapters; they answer the design question directly. The numbered chapters then go one level deeper each.

1. [Movement with the brain off](chapters/D24_00a_brain-off-movement.md). Path planning, steering, locomotion, stop, jump, mantle, dash, zipline and unstick: the Valve routine, our path to it, and whether it runs without the brain.
2. [Aim, fire, abilities and purchases with the brain off](chapters/D25_00b_brain-off-aim-fire-abilities-purchases.md). The same for combat, casting, level-up and buying.
3. [System architecture](chapters/D26_01_system-architecture.md). Every system, layer and boundary, and who owns which function and data.
4. [Valve's native bot](chapters/D27_02_valve-native-bot.md). Valve's C++ bot as reconstructed by decompilation, separated into brain and execution code.
5. [Interfaces and interoperability](chapters/D28_03_interfaces-and-interop.md). How native C++ becomes reachable from C#, and which links are proven.
6. [Our implementation](chapters/D29_04_our-implementation.md). Our classes and how a game state becomes a decision and then an action.
7. [Valve and the replica, side by side](chapters/D30_05_replica-side-by-side.md). Each Valve mechanism beside our replica of it, and a traced control frame.
8. [Control and observability](chapters/D31_06_control-and-observability.md). Who decides and who executes each mechanic, in each mode.
9. [Status and evidence](chapters/D32_07_status-and-evidence.md). What works, what is partial, what is unproven, and what is drift.
10. [Diagram index](chapters/D33_08_diagram-index.md). Every diagram, by kind.
11. [Native bridge, revision 2: Valve's controllers only](chapters/D34_09_native-bridge-determination-r2.md). The bridge to Valve's aim and movement controllers and the prototype that proves it. Supersedes [revision 1](chapters/D41_09_native-bridge-determination.md).

## Reference pages

1. [Glossary](reference/D35_01_glossary.md). Every project term, defined.
2. [API and observable-state inventory](reference/D36_02_api-inventory.md). Exposed APIs, native offsets and what each reports.
3. [Class inventory](reference/D37_03_class-inventory.md). Every production class, its role and its category.
4. [Flags and modes](reference/D38_04_flags-and-modes.md). Every environment switch and operating mode.
5. [Run register](reference/D39_05_run-register.md). Runs, builds, modes and outcomes.
6. [Native symbol map](reference/D40_06_native-symbol-map.md). Every identified native function, field and address.

## Earlier proposal

1. [Native bridge, revision 1](chapters/D41_09_native-bridge-determination.md). Superseded proposal, retained as historical context; use revision 2 in the chapter sequence.

[Handover contents](../../../D00_00_README.md)
