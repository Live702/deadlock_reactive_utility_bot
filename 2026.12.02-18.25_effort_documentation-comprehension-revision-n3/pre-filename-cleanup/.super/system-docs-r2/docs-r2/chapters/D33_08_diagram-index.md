**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-12.59
**Updated:** 2026.11.30-14.24
**Purpose:** List every diagram in the documentation by kind, with the chapter that explains it.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: index
RM.lifecycle.stage: draft
RM.prov.author: n1 (Claude, Opus original)
RM.prov.grounding: the 31 rendered diagrams in diagrams/ and the chapters that embed them
```

# Diagram index

Every diagram is drawn from Graphviz source kept in `diagrams/src/`, so it can be corrected and re-rendered. Dashed edges marked UNKNOWN are links nobody has established. Each diagram is explained in the chapter named beside it; read it there, where the evidence labels for its edges are given.

## a. System context and components

| Diagram | Shows | Explained in |
|---|---|---|
| [Containment and interfaces](../diagrams/a-containment-interfaces.svg) | One process and address space; boxes by execution environment and memory owner; every crossing named, raw reads marked | [Index](../D16_00_README.md), [Chapter 1](D26_01_system-architecture.md) |
| [System context](../diagrams/a-system-context.svg) | The game server process, Valve's native bot, Deadworks, our plugin and the test harness | [Chapter 1](D26_01_system-architecture.md) |
| [Layers and data ownership](../diagrams/a-layers-ownership.svg) | The four boundaries and who owns each function and piece of data | [Chapter 1](D26_01_system-architecture.md) |
| [Assemblies](../diagrams/c-assemblies.svg) | Our projects and their references | [Chapter 4](D29_04_our-implementation.md) |
| [Run harness](../diagrams/a-run-harness.svg) | Build, swap, launch and capture | [Chapter 1](D26_01_system-architecture.md) |

## b. UML class diagrams

| Diagram | Shows | Explained in |
|---|---|---|
| [Valve's native bot classes](../diagrams/b-native-classes.svg) | CCitadelPlayerBot, the brain, the navigator and their known fields | [Chapter 2](D27_02_valve-native-bot.md) |
| [Plugin core](../diagrams/c-plugin-core.svg) | The FirstBot plugin classes and composition root | [Chapter 4](D29_04_our-implementation.md) |
| [LeashingNativeController](../diagrams/c-leash-controller.svg) | The 73-file controller and its collaborators | [Chapter 4](D29_04_our-implementation.md) |
| [Perception](../diagrams/c-perception.svg) | The perception library | [Chapter 4](D29_04_our-implementation.md) |
| [Contracts](../diagrams/c-contracts.svg) | The declared module interfaces, none of which is implemented | [Chapter 4](D29_04_our-implementation.md) |
| [Replica host](../diagrams/c-replica-host.svg) | The ValveReplica classes that run inside the plugin | [Chapter 4](D29_04_our-implementation.md) |

## c. UML communication diagrams

| Diagram | Shows | Explained in |
|---|---|---|
| [One replica-control frame](../diagrams/d-replica-control-communication.svg) | Numbered calls and exchanged objects from observation to Valve's movement executor | [Chapter 5](D30_05_replica-side-by-side.md) |

## d. Sequence diagrams

| Diagram | Shows | Explained in |
|---|---|---|
| [Replica-control sequence](../diagrams/d-replica-control-sequence.svg) | The same frame over time, across plugin, replica and Valve lifelines | [Chapter 5](D30_05_replica-side-by-side.md) |
| [Native round trip](../diagrams/a-roundtrip-delegation.svg) | Native callback into C#, the decision, and the call back into native code | [Chapter 3](D28_03_interfaces-and-interop.md) |

## e. Data flow diagrams

| Diagram | Shows | Explained in |
|---|---|---|
| [Control mode data flow](../diagrams/c-dataflow-control.svg) | Game state in, replica decision, actions out, in REPLICA_CONTROL | [Chapter 4](D29_04_our-implementation.md) |
| [AI-off leash mode data flow](../diagrams/c-dataflow-leash-aioff.svg) | The same for the older homebrew brain with Valve's AI off | [Chapter 4](D29_04_our-implementation.md) |
| [Test and benchmark pipeline](../diagrams/f-test-pipeline.svg) | Build to swap to launch to capture to score to report | [Chapter 7](D32_07_status-and-evidence.md) |

## f. Call graphs

| Diagram | Shows | Explained in |
|---|---|---|
| [Valve think loop](../diagrams/b-think-loop-callgraph.svg) | Valve's per-think calls as far as decoded | [Chapter 2](D27_02_valve-native-bot.md) |
| [Plugin callbacks](../diagrams/c-callgraph-callbacks.svg) | The Deadworks callbacks our plugin implements | [Chapter 4](D29_04_our-implementation.md) |
| [Game frame](../diagrams/c-callgraph-gameframe.svg) | Calls made from the per-frame entry point | [Chapter 4](D29_04_our-implementation.md) |
| [Brain observer](../diagrams/c-callgraph-observer.svg) | Calls made by the native brain observer | [Chapter 4](D29_04_our-implementation.md) |

## g. State and behaviour transitions

| Diagram | Shows | Explained in |
|---|---|---|
| [Valve schedule selection](../diagrams/b-schedule-selection.svg) | How Valve's brain picks and interrupts schedules | [Chapter 2](D27_02_valve-native-bot.md) |
| [Replica scheduler states](../diagrams/d-replica-scheduler-state.svg) | The replica scheduler's states and transitions | [Chapter 5](D30_05_replica-side-by-side.md) |
| [Seated bot control states](../diagrams/e-seated-bot-control-states.svg) | Owned, delegated, yielded, held and refused | [Chapter 6](D31_06_control-and-observability.md) |

## h. Valve beside our implementation, and authority

| Diagram | Shows | Explained in |
|---|---|---|
| [Movement with the brain off](../diagrams/g-brain-off-movement.svg) | Our engine calling Valve's movement execution code, brain boxed off | [00a](D24_00a_brain-off-movement.md) |
| [Combat, casting and buying with the brain off](../diagrams/h-brain-off-execution.svg) | Our engine on the player input path into Valve's execution code, brain boxed off | [00b](D25_00b_brain-off-aim-fire-abilities-purchases.md) |
| [Valve and replica in parallel](../diagrams/d-valve-vs-replica-parallel.svg) | Valve's think loop beside the replica's, with correspondence edges | [Chapter 5](D30_05_replica-side-by-side.md) |
| [Authority: Valve only](../diagrams/e-authority-valve-only.svg) | Who decides and executes each mechanic | [Chapter 6](D31_06_control-and-observability.md) |
| [Authority: leash, AI off](../diagrams/e-authority-leash-ai-off.svg) | The same, homebrew brain with Valve's AI off | [Chapter 6](D31_06_control-and-observability.md) |
| [Authority: leash, native aim](../diagrams/e-authority-leash-native-aim.svg) | The same, homebrew brain with Valve aiming | [Chapter 6](D31_06_control-and-observability.md) |
| [Authority: observe and shadow](../diagrams/e-authority-observe-shadow.svg) | The same, replica running beside Valve without control | [Chapter 6](D31_06_control-and-observability.md) |
| [Authority: replica control](../diagrams/e-authority-replica-control.svg) | The same, REPLICA_CONTROL | [Chapter 6](D31_06_control-and-observability.md) |
| [Parity versus control](../diagrams/f-parity-vs-control.svg) | What has been shown for behavioural parity and for operational control | [Chapter 7](D32_07_status-and-evidence.md) |
| [Capability status](../diagrams/f-capability-status.svg) | Each capability's status and evidence level | [Chapter 7](D32_07_status-and-evidence.md) |
