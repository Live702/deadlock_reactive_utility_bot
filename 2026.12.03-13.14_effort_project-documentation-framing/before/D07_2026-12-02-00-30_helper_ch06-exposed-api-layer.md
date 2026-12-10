**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.02-00.30
**Updated:** 2026.12.03-12.30
**Purpose:** Explain execution environments, interfaces and observed control paths while distinguishing the disabled AI switch from a stopped native brain.
**Audience:** The receiving developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n7 (Claude Sonnet 5.5, bound servitor) for n1
RM.prov.grounding: team interface chapter and API inventory (metadata and IL dump of the Deadworks DLLs, v0.6.5, build 6883); native-bridge studies and runs 184 to 187 results; handover state and run ledger of this package; USER rulings of 2026-11-30 13:58 and 14:16 and USER voice of 2026-12-01 23:10
```

# How our code reaches the game

Valve ships no bot API for the dedicated server, so everything our code does to a Valve bot goes through a layer someone built on top of the game. This page explains that layer: what it exposes, which calls the team used to steer Valve's movement and aim, and what the experiments did and did not establish. The finding to carry forward is that switching the bot AI off is not the same as stopping Valve's bot brain. Several results in this package depend on that distinction.

Our bot runs as an addition to the game server. **Deadworks** is the host that loads that addition and exposes calls and events from the game. Its managed API, an application programming interface used from C#, lets the addition observe the game and rewrite a bot's input commands. The later **native adapter** (also called the native bridge) is our own C++ library, loaded into the same server process to call selected Valve routines.

A **process** is the operating-system container in which the server runs; code loaded into it shares its memory. **Native code** is compiled machine code, while **managed code** runs under the .NET runtime and its memory rules. The two follow different object lifetime and layout rules even inside one process, so a call between them must follow an agreed convention for passing arguments and results. That is why the adapter needs a precise description of every Valve function it calls (see the terms after the table below).

The diagram shows these boundaries and the interfaces between them. It describes run 183 on build 6883, an older configuration; it is not a picture of the intended system.

![Historical containment and named interfaces for run 183](.super/system-docs-r2/docs-r2/diagrams/a-containment-interfaces.svg)

[Open the full-size containment diagram](.super/system-docs-r2/docs-r2/diagrams/a-containment-interfaces.svg). The [diagram atlas](.super/reference/D144_diagrams.md) separates this historical configuration from the intended architecture and later experiments.

## From a decision to character movement

The decision layer chooses an intent, such as moving to a lane point. The execution path then fills a **player input command**: view angles, forward and sideways movement values, and button states such as attack or jump. The game's normal movement and weapon code consumes those commands. The bot does not teleport to its goal and does not send keyboard presses.

Three responsibilities sit between the intent and the command, and they are separate. A **navigation mesh** describes the traversable parts of the map, and a path query returns a route through it. A **navigator** follows that route. A **movement routine** converts the desired direction into command values. None of these decides whether the bot should go to the goal in the first place.

Deadworks offers both low-level access (rewriting the command directly) and high-level orders (such as "move to this point"). A high-level order is convenient, but it can still enter Valve's own bot machinery and bring that machinery's decisions with it. The name of a call does not tell you which decisions or state it touches, which is why the experiments below are described by who chose behavior rather than by which function was called.

## What each interface provides

| Interface | What it gives our code | Important boundary |
|---|---|---|
| Plugin callbacks | Game-frame updates, input-command access and game events | A callback is a method Deadworks invokes when the event occurs; our code runs inside that call. |
| Input-command editing | View angles, movement values and button states for a bot | These are the controls the game consumes. Editing them does not itself compute a route or an aim. |
| Engine queries | Navigation-mesh queries and traces against world geometry | They supply information. Our code still decides what to do with it. |
| High-level bot orders | Move, stop, enemy and schedule requests | Some enter Valve's brain and can be changed by its own processing. A **schedule** is a named sequence of tasks the bot carries out. |
| Schema access | Named game fields with their types and locations | The schema is runtime metadata describing selected class layouts. |
| Raw field access | Values read at reverse-engineered byte offsets | An offset locates a field relative to an object pointer. The layout is specific to a game build and must be checked. |
| Native adapter calls | Selected internal Valve routines found in the running library | A call needs the right object state, function prototype and calling convention. A wrong binding can fault the server. |

A **function prototype** gives the argument and result types of a call, and its **calling convention** specifies how those values cross the call boundary. A **DLL** is a dynamically loaded library of compiled code; Valve's `server.dll` holds the game implementation, including the bot code. A **signature scan** locates a function by a byte pattern instead of a fixed address. It finds a function after loading, but it does not show that calling it is correct on a build nobody has checked.

The [API inventory](.super/system-docs-r2/docs-r2/reference/D36_02_api-inventory.md) is the lookup reference for individual calls.

## What the experiments established

Each configuration below differs in who decided behavior and in which part of Valve's brain was still running. The table gives the scope and the supporting numbers; the paragraphs after it explain what to take from them.

| Configuration | Who chose behavior? | What the evidence establishes | Evidence |
|---|---|---|---|
| Delegated control, runs 162 to 183 (build 6883; last completed run 183, commit `3f7f431`) | Our code supplied goals while Valve's brain stayed on | Move orders reached Valve's movement code, but Valve chose its own schedule again soon after each order, so there were two decision owners. This was not independent decision ownership. | SUPPORTED. In runs 170 and 172 Valve replaced our order about 47 ms after it was issued (team note in the control-run ledger, not recomputed here); the run-183 guard rows read the AI byte as on in 126 of 126. Sources: [run ledger](D10_2026-12-01-18-24_helper_run-ledger.md), [movement chapter 0a, section 2](.super/system-docs-r2/docs-r2/chapters/D24_00a_brain-off-movement.md). |
| Earlier AI-switch-off runs, 107 to 134 (build 6882) | Our code supplied aim and final input; Valve's pathing and schedule state were still involved | Runs 109, 125, 127, 130 and 133 ended normally. Valve's own fallback schedules appeared with the switch off, so the switch alone did not show the brain had stopped. | SUPPORTED. The run-109 readback logged 635 changes from the forced-move schedule to idle and 477 to a "move without goal" schedule, with no call from us. The AI guard read the switch off in every logged row. Source: [movement chapter 0a, sections 1 to 3](.super/system-docs-r2/docs-r2/chapters/D24_00a_brain-off-movement.md). |
| Run 184 native aim adapter (build 6883, commit `e6db99f`) | Our code selected a target and called Valve's aim routine; firing was off | The native binding ran: about 400,000 aim calls completed with no native fault, and the output yaw followed our target. Movement still used forced-move orders through Valve's scheduler. | SUPPORTED. 402,889 aim calls; yaw within 0.01° of the target at the 90th percentile; all 12 seats reached lane goals; the server ran at 0.50 of real time. Source: [runs 184 and 185 report](.super/system-docs-r2/native-bridge/D44_2026-11-30_runs-184-185-results.md). |
| Run 186 pure-Valve benchmark (build 6883, commit `bb8d7f0`) | Valve controlled its own bots; our code only observed | Valve's bots settled on the same aim height as the adapter's. The tracking comparison is not matched: Valve's bots fought while moving, the adapter's stood still with firing off. | SUPPORTED. Aim height 70.4 u for Valve against 70.5 u for the adapter, above the target's origin; Valve's median yaw error 2.2° with 15.9% of samples settled, against 97.5% settled for the adapter. Source: [run 186 report](.super/system-docs-r2/native-bridge/D42_2026-11-30_run-186-benchmark-aim.md). |
| C++ reconstruction checks, offline and run 187 (build 6883, commit `6b57a8a`) | Our copies were compared against selected Valve calculations | Large offline comparisons and one in-game observation run supported particular slices. They did not establish whole-brain or complete input equivalence. | SUPPORTED. Aim rebuild: 197,838 of 197,838 completed calls exact; three aim helpers equal over 2,022,420 cases; movement step functions 0 mismatches in 1,000,000 scenarios. Run 187: movement axes matched on 427,636 of 428,152 commands (99.88%); the script's combined axes-and-keys comparison reported about 15%, with its key mapping unverified. Sources: [run 187 report](.super/system-docs-r2/native-bridge/D43_2026-11-30_run-187-movement-compare.md), [aim reconstruction](.super/system-docs-r2/native-bridge/D45_aim-reconstruction-6883.md), [movement reconstruction](.super/system-docs-r2/native-bridge/D48_movement-reconstruction-6883.md). |

**SUPPORTED execution finding: AI-switch-off is not the same as brain-stopped.** The switch is one byte on the game rules. According to the decode, with it off the pawn's tick skips Valve's command builder and the schedule ladder falls back to idle. The brain, however, is its own game entity with its own think, and no decode shows that think gated on the switch. Whether it also keeps choosing enemies and gathering conditions was never observed (UNKNOWN). When a schedule fails, a second selector can still pick the "move without goal" schedule, and that is the one place where Valve's brain chose movement in the AI-off runs. So the AI-off runs, including the bridge run 184, do not demonstrate a fully stopped native brain. A claim of that kind needs evidence about the actual execution path, including task handling and fallback choices.

The native aim call also keeps its state in fields on a Valve brain object. That is a narrower dependency than running the whole decision loop, but it is still a dependency. Whether those fields stay correct when the native update is fully stopped was not established by the stationary test (UNKNOWN).

## Where the handover leaves the interfaces

![Historical direct calls and the separate C++ reconstruction target](diagrams/native-bridge-and-reconstruction.svg)

The diagram separates the earlier direct-call experiment from the reconstruction target. The bindings are tied to the server builds the team examined, so a game update means rechecking layouts and call paths. Purchase and ability-control routes were incomplete in the relevant configurations. Setting the navigator's goal directly, with the scheduling system removed, was studied and not demonstrated as a working movement path ([study](.super/system-docs-r2/native-bridge/D49_navigator-direct-6883.md)).

The selected direction was to own the relevant state and calculations in C++ and send character inputs through the adapter. That is different work from the earlier direct-call experiment, and it should not be credited with that experiment's results. The [handover state](D09_2026-12-01-18-24_helper_handover-state.md) and the [runs-and-learnings reference](.super/reference/D147_runs-and-learnings.md) identify the branches, observations and unresolved checks.

**Evidence scope: SUPPORTED** by retained code readings and run reports. The linked run references hold the original measurements and their conditions.

## Sources and further reading

This page synthesizes the retained interface inventory, the run 184 to 187 reports and the reconstruction reviews. It reports no new game test. The [historical architecture chapter](.super/system-docs-r2/docs-r2/chapters/D26_01_system-architecture.md) and the [brain-off interface study](.super/system-docs-r2/docs-r2/chapters/D25_00b_brain-off-aim-fire-abilities-purchases.md) keep the detailed call paths; read their shorthand against the execution distinction above.

## Navigation

1. [Previous: Why Valve's code is used](D06_2026-12-02-00-25_helper_ch06-why-valve-code.md)
2. [Contents](D00_00_README.md)
3. [Next: What reverse engineering gave us](D08_2026-12-02-00-25_helper_ch08-what-the-decompilation-gave-us.md)
