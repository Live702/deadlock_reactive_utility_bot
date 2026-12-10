**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.02-00.30
**Updated:** 2026.12.03-17.01
**Purpose:** Explain execution environments, interfaces and observed control paths while distinguishing the disabled AI switch from a stopped native brain.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n7 (Claude Sonnet 5.5, bound servitor) for n1
RM.prov.grounding: team interface chapter and API inventory (metadata and IL dump of the Deadworks DLLs, v0.6.5, build 6883); native-bridge studies and runs 184 to 187 results; handover state and run ledger of this package; USER rulings of 2026-11-30 13:58 and 14:16 and USER voice of 2026-12-01 23:10
```

## Recap

The decision layer chooses what to do; movement and aim execute the intent through character inputs. Deadworks exposes game calls to our plugin. A native adapter is our library for calling selected compiled Valve routines. Historical movement paths also used Valve’s task runner, even with its AI settings disabled.

**Evidence scope: SUPPORTED** by retained code readings and run reports. The linked run references identify the original measured results and their conditions.

# How our code reaches the game

Our bot runs as an addition to the game server. **Deadworks** is the host that loads that addition and exposes calls and events from the game. Its managed API, an application programming interface used from C#, lets the plugin observe the game and alter a bot's input commands. The later **standalone native adapter** is our own C++ library, loaded into the same server process to call selected Valve routines.

A **process** is the operating-system container in which the server executes. Code loaded in this process shares its virtual address space. **Native code** is compiled machine code; **managed code** runs under the .NET runtime and its managed-memory rules. Native and managed objects have different lifetime and layout rules even when they occupy the same process. Calls between their code follow an explicitly matched convention for passing arguments and results.

The historical containment diagram shows these boundaries and the specific interfaces between them. It describes run 183 on build 6883; it is not a diagram of the completed intended system.

![Historical containment and named interfaces for run 183](.super/system-docs-r2/docs-r2/diagrams/a-containment-interfaces.svg)

[Open the full-size containment diagram](.super/system-docs-r2/docs-r2/diagrams/a-containment-interfaces.svg). The [diagram atlas](.super/reference/D144_diagrams.md) separates this historical configuration from the intended architecture and later experiments.

## From a decision to character movement

The decision layer chooses an intent, such as moving to a lane point. The execution path eventually fills a **player input command**: view angles, forward and sideways movement, and button values such as attack or jump. The game's normal character-movement and weapon code consumes those commands. The bot is not teleporting to the goal or sending physical keyboard presses.

A **navigation mesh** describes traversable parts of the map. Path queries return a route through it. A **navigator** follows a route; a movement routine converts the desired direction into character inputs. Those responsibilities are different from deciding whether the bot should go there.

Deadworks provides both lower-level input access and higher-level orders. A high-level move order can be convenient while still entering Valve's own bot machinery. The call's name alone does not establish which decisions or state it invokes.

## What each interface provides

| Interface | What it gives our code | Important boundary |
|---|---|---|
| Plugin callbacks | Game-frame updates, input-command access and game events | A callback is a method Deadworks invokes when the event occurs. Our plugin executes in that call. |
| Input-command editing | View angles, movement axes and button values for a bot | These are the controls consumed by the game; editing them does not itself calculate a route or aim. |
| Engine queries | Navigation-mesh queries and traces against world geometry | Queries supply information. Our code must still choose what to do with it. |
| High-level bot orders | Move, stop, enemy and schedule requests | Some of these enter Valve's brain and can be changed by its own processing. A schedule is a sequence of tasks the bot executes. |
| Schema access | Named game fields and their types and locations | The schema is runtime metadata describing selected class layouts. |
| Raw field access | Values read at reverse-engineered byte offsets | An offset locates a field relative to an object pointer. The layout is build-specific and must be checked. |
| Native adapter calls | Selected internal Valve routines found in the running library | Calls require the right object state, function prototype and calling convention. Incorrect bindings can fault the server. |

A **function prototype** describes the argument and result types of a call; its **calling convention** specifies how those values cross the native call boundary. A **DLL** is a dynamically loaded library of compiled code. Valve's `server.dll` supplies game implementation, including bot code. A **signature scan** locates a function by a byte pattern rather than assuming a fixed address. It helps find a function after loading; it does not establish that the call is correct on an unverified build.

The detailed [API inventory](.super/system-docs-r2/docs-r2/reference/D36_02_api-inventory.md) supports lookup. The table above supplies the relationships needed to understand the main control paths.

## What the experiments actually established

| Configuration | Who chose behavior? | What the evidence establishes | Evidence |
|---|---|---|---|
| Historical delegated-control builds | Our code supplied goals while Valve's live bot brain remained active | Orders reached Valve's movement machinery, but native choices could override them. This was not independent decision ownership. | SUPPORTED here from source readings and run reports |
| Earlier AI-switch-off runs | Our code supplied substantial aim and input behavior, with native pathing and schedule state still involved | Several matches ended. Native fallback schedules were observed, so a disabled AI switch was insufficient evidence that the whole brain had stopped. | SUPPORTED here from source readings and run reports |
| Run 184 native aim adapter | Our code selected a target and called Valve's aim routine; firing was disabled | The native binding executed successfully and produced admitted-target outputs. Movement still used forced-move schedules. | SUPPORTED here from source readings and run reports |
| Run 186 pure-Valve benchmark | Valve controlled its own bots; our code observed | It supported agreement about the aim point. Moving, firing benchmark bots were not a matched tracking comparison with stationary non-firing adapter bots. | SUPPORTED here from source readings and run reports |
| C++ reconstruction checks | Our copies were compared with selected Valve calculations | Extensive offline comparisons and a movement-axis observation run supported particular slices. They did not establish whole-brain or complete input equivalence. | SUPPORTED here from source readings and run reports |

**SUPPORTED execution finding: AI-switch-off is not the same as brain-stopped.** The switch suppresses parts of autonomous selection, while the brain's update and scheduling machinery can still run. Run 184 therefore does not demonstrate a fully stopped native brain. Any such claim needs evidence about the actual execution path, including task handling and fallback choices.

The native aim call also uses fields on a Valve brain object for state. It is a narrower dependency than running the whole decision loop, but still a dependency. Whether those fields remain correct with the native update fully stopped was not established by the stationary test.

## Where the handover leaves the interfaces

![Historical direct calls and the separate C++ reconstruction target](diagrams/native-bridge-and-reconstruction.svg)

The bindings are tied to the server builds examined by the team. Updating a game build requires checking layouts and call paths again. Purchase and ability-control routes were incomplete in the relevant configurations. Direct navigator goal-setting with the scheduling system removed was studied, not demonstrated as a completed movement path.

The selected reconstruction direction was to own the relevant state and calculations in C++ and send character inputs through the adapter. That work must be distinguished from the earlier direct-call experiment. The [handover state](D09_2026-12-01-18-24_helper_handover-state.md) and [runs-and-learnings reference](.super/reference/D147_runs-and-learnings.md) identify the branches, observations and unresolved checks.

## Sources and further reading

This synthesis uses the retained interface inventory, run 184–187 reports and reconstruction reviews. The [historical architecture chapter](.super/system-docs-r2/docs-r2/chapters/D26_01_system-architecture.md) and [brain-off interface study](.super/system-docs-r2/docs-r2/chapters/D25_00b_brain-off-aim-fire-abilities-purchases.md) retain the detailed call paths; interpret their shorthand against the execution distinction above.

## Navigation

1. [Previous: What the utility brain achieved and what remained weak](D02_2026-12-02-00-38_helper_ch02-what-the-utility-brain-did.md)
2. [Contents](D00_00_README.md)
3. [Next: Custom movement: responsibilities, attempts and learnings](D04_2026-12-02-00-25_helper_ch04-homebrew-pathing-and-movement.md)
