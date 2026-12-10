**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.02-00.25
**Updated:** 2026.12.03-17.01
**Purpose:** Explain the reverse-engineering methods, useful findings, build scope and evidence boundaries without treating candidate readings as completed equivalence.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n8 (Claude, bound servitor, native decompiler) for n1; revision 2 after n3 independent check; n2 re-review pending
RM.prov.grounding: n8's decode specs and index files of 2026-11-28 to 2026-12-01; the modern-game-decompilation effort (Ghidra pilot results and n4's adversarial audit); the native-bot-study tier plan; static reading only, no game run by n8
```

## Recap

For this project, a reconstructed routine remains a **candidate** until its equivalence is checked for the scope being claimed. A readable interpretation, an offline comparison and a result observed in a game are different kinds of evidence. The work produced useful interpretations and checked slices, alongside substantial unfinished areas.

**Evidence scope: SUPPORTED** by retained code readings and run reports. The linked run references identify the original measured results and their conditions.

# What reverse engineering gave us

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

The [diagram atlas](.super/reference/D144_diagrams.md) shows how code reading, offline comparison and in-game observation support different conclusions. The [worked utility equations](.super/reference/D146_reactive-utility-equations.md) describe our own implemented decision model separately from these candidate readings of Valve's model.

![How code reading, offline comparisons and live tests establish different scopes of evidence](diagrams/reconstruction-evidence-stages.svg)

## What the comparisons established

**SUPPORTED by retained comparison reports:** selected C++ aim and movement calculations were compared with Valve's compiled routines on large offline test sets. Completed aim cases agreed bit for bit under the checked setup; the movement helpers also showed extensive agreement. Some exceptional paths were excluded or produced faults, so these findings apply to the completed, exercised slices rather than every possible behavior of the full bot.

**SUPPORTED here from the run report:** a later in-game movement observation compared the movement axes, meaning the forward and sideways command values. Agreement was very high, with a small mismatch set still present. That comparison did not include complete equivalence of every button, random draw, state transition or full match outcome.

These checks are useful because an attending developer can build on a narrowly identified agreement instead of relying only on plausible prose. The [runs-and-learnings reference](.super/reference/D147_runs-and-learnings.md) locates the comparisons and their conditions. The [handover state](D09_2026-12-01-18-24_helper_handover-state.md) identifies the corresponding source branches and held work.

## Continuing the work

Choose one routine and define its inputs, state changes and outputs. Match its context to Valve's original before comparing results, including time and random values where they affect behavior. Record the exceptional cases and the exact scope of agreement. Keep a candidate label wherever the comparison has not established the claimed behavior.

This package supplies the team's source implementations and behavioral documentation. It omits game binaries, raw disassembly and machine-code signatures from the developer handover. Acquiring an appropriate game build and validating the integration are separate setup steps described with the code package.

## Navigation

1. [Previous: Why reuse Valve's execution code?](D07_2026-12-02-00-25_helper_ch07-why-valve-code.md)
2. [Contents](D00_00_README.md)
