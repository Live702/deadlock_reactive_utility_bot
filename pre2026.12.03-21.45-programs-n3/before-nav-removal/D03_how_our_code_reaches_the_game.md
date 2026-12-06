**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-17.15
**Updated:** 2026.12.03-21.47
**Purpose:** Explain how our code reaches the game within the eight-page module edition.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: chapter
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), consolidating the existing documentation under USER’s eight-page instruction
RM.prov.grounding: Existing project documentation, retained bot/code-r2 source and source history; attending developer’s play review; no new game run
```

## Recap

Alphalisk organizes development work; FAB expresses readable decision flows. The bot itself runs as a server plugin. The attending developer intentionally narrowed the later test baseline to 6v6 Infernus, primary fire only, with no purchases or ability use.

**Evidence conventions.** TESTED identifies a measurement counted from a named game run by a team script. SUPPORTED identifies code, offline checks or retained reports. UNKNOWN identifies an unestablished result. The attending developer’s play observations are qualitative judgments. This edition reorganizes the existing evidence; it adds no game tests.

# How our code reaches the game

**Deadworks** is the host that loads our plugin into the game server and exposes game events and calls to C#. The **standalone native adapter**, also called the SCUF API in project discussion, is our C++ library for calling selected compiled Valve routines.

An **API**, or application programming interface, is the set of named operations one piece of code exposes to another.

## Process and interfaces

The decision layer chooses an intent, such as moving to a lane point. The execution path eventually fills a **player input command**: view angles, forward and sideways movement, and button values such as attack or jump. The game's normal character-movement and weapon code consumes those commands. The bot is not teleporting to the goal or sending physical keyboard presses.

A **navigation mesh** describes traversable parts of the map. Path queries return a route through it. A **navigator** follows a route; a movement routine converts the desired direction into character inputs. Those responsibilities are different from deciding whether the bot should go there.

Deadworks provides both lower-level input access and higher-level orders. A high-level move order can be convenient while still entering Valve's own bot machinery. The call's name alone does not establish which decisions or state it invokes.

A **process** is the operating-system container in which the server runs. All loaded code shares its virtual address space. **Native code** is compiled machine code; **managed code** runs under .NET’s managed-memory rules. A C# loader can load and call a native C++ library in the same process. Their objects still have different layout and lifetime rules.

[![Historical containment and named interfaces, run 183 on build 6883](diagrams/historical-run183-containment-interfaces.svg)](diagrams/historical-run183-containment-interfaces.svg)

This figure describes the historical managed-plugin configuration. The later native adapter is an additional library in that same process. [Full-size figure](diagrams/historical-run183-containment-interfaces.svg).

## What each interface provides

A **function prototype** describes the argument and result types of a call; its **calling convention** specifies how those values cross the native call boundary. A **DLL** is a dynamically loaded library of compiled code. Valve's `server.dll` supplies game implementation, including bot code. A **signature scan** locates a function by a byte pattern rather than assuming a fixed address. It helps find a function after loading; it does not establish that the call is correct on an unverified build.

| Interface | What it gives our code | Important boundary |
|---|---|---|
| Plugin callbacks | Game-frame updates, input-command access and game events | A callback is a method Deadworks invokes when the event occurs. Our plugin executes in that call. |
| Input-command editing | View angles, movement axes and button values for a bot | These are the controls consumed by the game; editing them does not itself calculate a route or aim. |
| Engine queries | Navigation-mesh queries and traces against world geometry | Queries supply information. Our code must still choose what to do with it. |
| High-level bot orders | Move, stop, enemy and schedule requests | Some of these enter Valve's brain and can be changed by its own processing. A schedule is a sequence of tasks the bot executes. |
| Schema access | Named game fields and their types and locations | The schema is runtime metadata describing selected class layouts. |
| Raw field access | Values read at reverse-engineered byte offsets | An offset locates a field relative to an object pointer. The layout is build-specific and must be checked. |
| Native adapter calls | Selected internal Valve routines found in the running library | Calls require the right object state, function prototype and calling convention. Incorrect bindings can fault the server. |





## The two adapter locations

We considered a standalone native adapter and extending Deadworks’ native bindings. Both routes still need correct object layouts, call signatures and state. The standalone library kept our bot code separate and used Deadworks’ existing callbacks for loading and input delivery.

| Integration version | Relevant source revision | What crossed the interface |
|---|---|---|
| Managed C# control | `3f7f431`, historical control configuration | Goal orders through Deadworks; Valve carried out movement and aiming. |
| Native library skeleton | `7472b84` | C# loader, native entry points and bot ownership handoff. |
| Bound Valve aim | `d78d1bf`, later run revision `e6db99f` | Our target/state into Valve’s original calculation; accepted angles back into the command. |
| Reconstruction observation | `6b57a8a`, `n1/move-reconstruct` | Our copied calculation compared with Valve’s movement output. |

## Input ownership

A single character command can receive values from several places. A custom movement routine can write direction while native code still contributes a climb button. A high-level move order can also enter Valve’s decision machinery. Reliable control therefore requires knowing both who chooses the intent and who writes each command field.

The version maps in the following module chapters separate those arrangements. Their run tables retain the corresponding game observations.

## Run table

| Run | Interface configuration | Observed result |
|---|---|---|
| 183 | Managed replica control with native move orders and aim | Goals reached Valve’s bot machinery; native choices remained active. |
| 184 | Native aim adapter, AI settings disabled, firing off | Original aim routine executed without a native fault; movement still entered forced-move tasks. |
| 186 | Pure-Valve observation | Recorded Valve’s aim outputs for the aim-point comparison. |
| 187 | Movement-copy observer | Compared the copied movement axes while Valve controlled the bots. |

## Hooks

Copy a prompt into your LLM with this bundle available to it. Each one hooks a runbook in the `.super` folder, and pasting it authorizes what that runbook lists; the stop points are described on [D01](D01_overview.md#ask-your-llm-to-get-started).

**Build the plugin and the native bridge**

```text
Follow the runbook 2026.12.03-21.30_program_build-and-test-the-bot.md in the .super folder of these docs. Report the plugin build, the test counts beside the retained records, and whether the native bridge built.
```

**Show how the plugin loads**

```text
Follow the runbook 2026.12.03-21.30_program_run-a-match.md in the .super folder of these docs. Launch the isolated server for a short run and show me from the server log where the plugin loaded and how the bots were seated. Stop where the runbook says to stop.
```

**Reproduce the historical containment setup**

```text
Follow the runbook 2026.12.03-21.30_program_reproduce-a-historical-run.md in the .super folder of these docs. Use run 183, the run D03 describes. Give me the commit, configuration, game build and what stops an exact repeat.
```

**Find which interface a change touches**

```text
Using D03, tell me which interface or input path a change to [aim | movement | decisions] would touch, who owns the player input command in that path, and which files hold it. Then follow 2026.12.03-21.30_program_change-a-module.md up to scoping the change.
```

**Check the plugin on a new game build**

```text
Follow the runbook 2026.12.03-21.30_program_port-to-a-new-game-build.md in the .super folder of these docs. Read the build number my install is on and tell me which guarded parts refuse it.
```

## Navigation

1. [Previous: Alphalisk and FAB](D02_alphalisk_and_fab.md)
2. [Contents](D00_00_README.md)
3. [Next: Perception, reactive utility and the meta](D04_perception_reactive_utility_and_meta.md)
