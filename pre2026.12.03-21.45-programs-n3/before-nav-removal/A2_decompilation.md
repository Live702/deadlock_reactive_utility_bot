**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-17.15
**Updated:** 2026.12.03-21.47
**Purpose:** Explain appendix: decompilation within the eight-page module edition.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: appendix
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), consolidating the existing documentation under USER’s eight-page instruction
RM.prov.grounding: Existing project documentation, retained bot/code-r2 source and source history; attending developer’s play review; no new game run
```

## Recap

Valve supplies compiled libraries. A direct adapter calls their existing routines; a reconstruction performs a copied calculation in our own code. Comparisons apply to the inputs, state and cases actually checked.

**Evidence conventions.** TESTED identifies a measurement counted from a named game run by a team script. SUPPORTED identifies code, offline checks or retained reports. UNKNOWN identifies an unestablished result. The attending developer’s play observations are qualitative judgments. This edition reorganizes the existing evidence; it adds no game tests.

# Appendix: decompilation

Valve distributes the game as compiled code. **Reverse engineering** examines that code and its behavior to understand the implementation. **Disassembly** displays machine instructions; **decompilation** attempts to reconstruct higher-level code from them. Neither process automatically recovers the original source or establishes that a reconstruction behaves identically.

## Why the work mattered

The utility decision layer needed working execution underneath it. After custom aim and movement remained weak, the team examined which Valve routines might supply that execution, what state they require and which decisions they make themselves. The same analysis later supported attempts to reconstruct Valve behavior in our own code.

The important distinction is between understanding a behavior and knowing how to call it independently. The direct aim call, for example, reads state from Valve's brain object and writes output angles back to that object. Our adapter supplies a target and selected control fields, then copies accepted angles into the character's input command. Some state is normally maintained by Valve's update loop. The stationary experiment did not establish whether all of it stays valid when that loop is fully stopped.

## Three sources of information

The **schema** is metadata exposed by the engine about class layouts. **Runtime type information** supplies some native class identities. A **virtual-function table** is an object's table of callable methods. Those sources help locate the program's structure; many internal function names in the notes are labels assigned by the team.

| Source | What it reveals | What still needs checking |
|---|---|---|
| Runtime schema | Names, types and locations of selected game-object fields | Which fields are relevant to a behavior and how their values change |
| Compiled-code reading | Branches, calculations, calls and accesses to private state | Inferred types, layouts, helper behavior and the interpretation of the whole routine |
| Runtime observation and comparison | Values and behavior in a running game, or outputs under controlled inputs | Whether the observed cases cover the claim and whether the comparison uses equivalent conditions |

## Methods and build scope

The earlier pilot used Ghidra, a reverse-engineering tool, on build 6868. It examined selected targeting, aim and input-command functions. A second reading agreed on the decoded instruction bytes for those bodies. That established consistent decoding of those bodies, while their behavioral interpretation still required checking.

The later 6882 and 6883 analyses were largely hand readings of disassembly. They must not be described as a completed Ghidra decompilation of those builds. Whole-module analysis, complete type recovery and all behavior dependencies were not established.

A **build** identifies a particular compiled game version. Addresses and field layouts can change between builds. Historical fixed-offset readers checked an allowed-build list; the later native adapter located selected functions through signature scans, meaning searches for identifying byte patterns. These are different binding strategies, each requiring validation.

## Useful findings and their limits

| Area | Useful understanding gained | Limit relevant to further work |
|---|---|---|
| Decision scheduling | The order of several native choices and some interruption conditions | The replica did not establish matching decisions across the required comparisons. |
| Lane behavior | How lane-front position, safety offsets and lateral spread affect where a bot stands | Some helper conditions and early-match behavior remained incompletely understood. |
| Aim and target admission | Aim-error sampling, angle calculations and conditions that reject a target | Native state, random draws and moving-combat behavior need appropriately matched checks. |
| Movement | How path direction becomes movement inputs, plus some traversal and recovery behavior | Native scheduling and state dependencies complicated independent reuse. |
| Buying and abilities | Parts of the general selection and command routes | Several availability tests, settings and consumers were unresolved. |
| Difficulty settings | Fields affecting reaction, sensing and aim | Finding a field does not identify the effective live profile for every bot. |

The [diagram atlas](D03_how_our_code_reaches_the_game.md#process-and-interfaces) shows how code reading, offline comparison and in-game observation support different conclusions. The [worked utility equations](D04_perception_reactive_utility_and_meta.md#how-the-utility-equations-work) describe our own implemented decision model separately from these candidate readings of Valve's model.

[![How code reading, offline comparisons and live tests establish different scopes of evidence](diagrams/reconstruction-evidence-stages.svg)](diagrams/reconstruction-evidence-stages.svg)

## What the comparisons established

**SUPPORTED by retained comparison reports:** selected C++ aim and movement calculations were compared with Valve's compiled routines on large offline test sets. Completed aim cases agreed bit for bit under the checked setup; the movement helpers also showed extensive agreement. Some exceptional paths were excluded or produced faults, so these findings apply to the completed, exercised slices rather than every possible behavior of the full bot.

**SUPPORTED here from the run report:** a later in-game movement observation compared the movement axes, meaning the forward and sideways command values. Agreement was very high, with a small mismatch set still present. That comparison did not include complete equivalence of every button, random draw, state transition or full match outcome.

The checks identify calculations an attending developer can inspect and continue. The tables below give their source versions and comparison scope.

## Continuing the work

Choose one routine and define its inputs, state changes and outputs. Match its context to Valve's original before comparing results, including time and random values where they affect behavior. Record the exceptional cases and the exact scope of agreement. Keep a candidate label wherever the comparison has not established the claimed behavior.

This package supplies the team's source implementations and behavioral documentation. It omits game binaries, raw disassembly and machine-code signatures from the project documentation. Acquiring an appropriate game build and validating the integration are separate setup steps described with the code package.



## Reconstruction version map

| Work | Build or source version | Established scope |
|---|---|---|
| Ghidra pilot | Game build 6868 | Selected function bodies decoded; agreement on instruction bytes did not establish complete behavior. |
| Manual disassembly readings | Builds 6882 and 6883 | Candidate function logic, layouts and dependencies. |
| Direct native adapter | `e6db99f`, native-bridge branch | Callable original aim routine and command delivery in the tested setup. |
| Aim reconstruction | `n1/aim-reconstruct`, `eac6877` | Selected helpers and completed offline update cases. |
| Movement reconstruction | `6b57a8a`, `n1/move-reconstruct` | Offline calculation checks and live forward/sideways comparison. |

## Comparison table

| Comparison | Retained result | Scope that remains open |
|---|---|---|
| Three aim helpers | 2,022,420 checked cases equal bit for bit | Complete stateful aim and exceptional paths. |
| Copied aim update | 197,838 completed calls equal | Cases excluded or faulted; moving and firing gameplay. |
| Run 187 movement | 99.88 percent matching axes | Remaining axis mismatches, buttons, state transitions and complete behavior. |

The originals and copies need the same inputs and state, including time and random values. A comparison can change those values simply by calling a function twice. A useful check therefore isolates or replays the relevant context rather than assuming two consecutive calls experienced the same world.

## Hooks

Copy a prompt into your LLM with this bundle available to it. Each one hooks a runbook in the `.super` folder, and pasting it authorizes what that runbook lists; the stop points are described on [D01](D01_overview.md#ask-your-llm-to-get-started).

**Set up the decompilation tools**

```text
Follow the runbook 2026.12.03-21.30_program_set-up-everything.md in the .super folder of these docs. Then check that objdump and the other tools A2 names are installed, and tell me what is missing.
```

**Re-derive a function on a new build**

```text
Follow the runbook 2026.12.03-21.30_program_port-to-a-new-game-build.md in the .super folder of these docs. Do it for the aim routine first, and keep every disassembly and dump outside the repository.
```

**Build the native tests**

```text
Follow the runbook 2026.12.03-21.30_program_build-and-test-the-bot.md in the .super folder of these docs. Include the native bridge and report the printed totals.
```

**Read a decoded routine**

```text
Using A2 and A3, explain how the routine at the center of [aim | movement | schedule] was decoded, what is established and what is still UNKNOWN.
```

## Navigation

1. [Previous: Appendix: reuse philosophy](A1_reuse_philosophy.md)
2. [Contents](D00_00_README.md)
3. [Next: Appendix: Valve’s brain and the replica](A3_valve_brain.md)
