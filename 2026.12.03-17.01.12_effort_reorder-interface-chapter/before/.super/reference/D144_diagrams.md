**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-18.30
**Updated:** 2026.12.03-16.48
**Purpose:** Explain the bot's responsibilities, execution paths and evidence through scoped diagrams.
**Audience:** Developers learning or continuing the bot project.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root path)

```tags
RM.doc.kind: reference
RM.lifecycle.stage: draft
RM.prov.author: documentation-diagrams helper for n3 (Codex)
RM.prov.grounding: D01, D03, D05, D07, D08, D09; D67 modular architecture and D75 phase meta; historical run-183 containment SVG retained unchanged.
```

## Recap

The bot has two different responsibilities: decide what to do, then carry out that decision through movement, aiming and player inputs. These diagrams explain that separation, the historical paths through Valve's code, and what the comparison tests established. **Intended** identifies the architecture requested for the project; **historical** identifies an arrangement used or studied in the named development stage.

# Diagrams: decisions, execution and evidence

Select an image to open the original vector diagram for zooming. Arrows name the information or call being passed. Boxes group the responsibilities named in each figure; only the historical containment figure represents process and runtime containment.

## 1. Intended modular architecture

**Perception** is the layer that gathers game facts for a decision. **Reactive utility** compares available actions according to their current desirability. An **execution adapter** translates a selected goal or target into the calls and inputs that make a character act.

[![Intended architecture separates perception, decisions and movement or aim execution](../../diagrams/intended-modular-architecture.svg)](../../diagrams/intended-modular-architecture.svg)

The utility layer should reach the same preference from the same facts regardless of which movement or aim adapter is selected. Keeping that responsibility separate lets a developer investigate a poor decision without simultaneously replacing the machinery that walks or turns the character. This is the [modular architecture requirement](../user-records/D67_2026-11-26-17-35_user-thinking_modular-bot-architecture.md), explained in [D01](../../D01_2026-12-02-00-25_helper_ch01-goal-and-reactive-utility.md); the figure is an intended responsibility map, rather than a claim that every historical build maintained that boundary.

## 2. From the meta to a decision

The **meta** is the project's written model of intended play. A **candidate** is a concrete action with a location or target, such as catching a particular wave. The phase and current situation determine which candidates are available; the shared utility model compares their value, travel and danger.

[![Meta and perceived situation feed candidates, scoring, execution and reconsideration](../../diagrams/reactive-utility-selection-cycle.svg)](../../diagrams/reactive-utility-selection-cycle.svg)

The cycle can retain useful state while responding to changed conditions. **Oscillation** means repeated unnecessary switching between actions; the bot needs enough continuity to execute a useful decision as well as enough reactivity to leave a bad one. The [phase-meta record](../user-records/D75_2026-11-27-14-42_user-thinking_deadlock-phase-meta-fab.md) supplies the intended candidate model. The actual formulas and tuning are implementation-specific, as explained in [D01](../../D01_2026-12-02-00-25_helper_ch01-goal-and-reactive-utility.md).

## 3. Historical movement paths

A **path query** asks the engine for a route. A **waypoint** is a point along that route. A **navigator** follows a path, while movement inputs ultimately tell the game character which direction to move. A **scheduler** advances the bot's current sequence of tasks.

[![Comparison of our route follower and delegated Valve movement, both ending in player inputs](../../diagrams/historical-movement-paths.svg)](../../diagrams/historical-movement-paths.svg)

In the route-following path, our code chose waypoints and used Deadworks' input helper; the helper's internals were outside the source reading recorded for this package. In the delegated path, `MoveTo` entered Valve's scheduler before its navigator produced movement. That scheduler dependency is the reason a move order could not be treated as a call to an independent movement library. [D03](../../D03_2026-12-02-00-25_helper_ch03a-homebrew-pathing-and-movement.md) and [D07](../../D07_2026-12-02-00-30_helper_ch06-exposed-api-layer.md) describe the configurations and their evidence.

## 4. Calling Valve's calculation versus reconstructing it

A **native adapter** is our C++ library that exposes a named interface to compiled game routines. **Reconstruction** means implementing a copy of a routine from the analyzed binary; the copy remains a candidate until the relevant equivalence checks establish its behavior. A **player input command** contains view angles, movement axes and button bits that the normal engine code consumes.

[![Historical native bridge and separate reconstructed-C++ target](../../diagrams/native-bridge-and-reconstruction.svg)](../../diagrams/native-bridge-and-reconstruction.svg)

Run 184 called Valve's aim calculation and used its output. The AI settings were off, but movement still entered the brain's scheduler; the settings alone did not establish that the brain's per-tick execution had stopped. The reconstruction target instead puts the calculation and its state in our C++ code, with Valve's originals serving as comparison references. The package contains partial tests of reconstructed routines; it does not establish a complete equivalent brain running that way. See [D05](../../D05_2026-12-02-00-25_helper_ch05-homebrew-aim.md), [D07](../../D07_2026-12-02-00-30_helper_ch06-exposed-api-layer.md) and the [handover state](../../D09_2026-12-01-18-24_helper_handover-state.md).

## 5. Reading the evidence

An **offline comparison** supplies test inputs to the original and reconstructed calculations outside a full match. A **live observation** records what those calculations or the bots produce while the game runs. A **matched comparison** uses sufficiently comparable conditions for the performance question being asked.

[![Evidence stages from interpreting a binary to matched in-game behavior](../../diagrams/reconstruction-evidence-stages.svg)](../../diagrams/reconstruction-evidence-stages.svg)

An exact calculation match in supplied cases is valuable evidence about that calculation. Movement axes alone leave other command fields unmeasured, and bots standing still without firing do not provide the same aim workload as bots moving and fighting. [D08](../../D08_2026-12-02-00-25_helper_ch08-what-the-decompilation-gave-us.md) explains how the binary analysis was performed; [D09](../../D09_2026-12-01-18-24_helper_handover-state.md) identifies the separated branches and remaining gaps.

## 6. Historical containment and interfaces: run 183, build 6883

This is the supplied detailed containment diagram, preserved unchanged. **Native code** executes as machine instructions; **managed code** executes under the .NET runtime, which also manages its object heap. A **DLL** is a compiled library loaded into the process. An **interface** is the named mechanism one component uses to call or exchange information with another.

[![Historical run-183 containment and interfaces diagram](../../diagrams/historical-run183-containment-interfaces.svg)](../../diagrams/historical-run183-containment-interfaces.svg)

The figure shows one server process, the native game libraries, the Deadworks host, the hosted .NET runtime and our C# plugin assemblies. The red paths highlight access to brain state and the move-order route into the scheduler. It describes the older control configuration, which kept Valve's decision machinery in the execution path; it is not a picture of the later reconstructed-C++ target.

A shared virtual address space does not itself prove that every memory access is valid: page protection, object lifetime and layout still matter. The software and call boundaries in the diagram explain the integration mechanisms; they should not be read as operating-system isolation boundaries.

## Further historical diagrams

The [original system-diagram index](../system-docs-r2/docs-r2/chapters/D33_08_diagram-index.md) links the detailed historical class, callback, scheduler, perception and test diagrams. Read their scope as the older system documentation, rather than as proof of a completed current bot.

[Contents](../../D00_00_README.md)
