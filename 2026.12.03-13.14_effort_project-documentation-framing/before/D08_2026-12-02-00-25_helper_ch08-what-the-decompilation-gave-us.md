**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.02-00.25
**Updated:** 2026.12.03-12.31
**Purpose:** Explain the reverse-engineering methods, useful findings, build scope and evidence boundaries without treating candidate readings as completed equivalence.
**Audience:** The receiving developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n8 (Claude, bound servitor, native decompiler) for n1; revision 2 after n3 independent check; n2 re-review pending
RM.prov.grounding: n8's decode specs and index files of 2026-11-28 to 2026-12-01; the modern-game-decompilation effort (Ghidra pilot results and n4's adversarial audit); the native-bot-study tier plan; static reading only, no game run by n8
```

# What reverse engineering gave us

Valve distributes the game as compiled code. **Reverse engineering** examines that code and its behavior to understand the implementation. **Disassembly** displays the machine instructions; **decompilation** attempts to reconstruct higher-level code from them. Neither process recovers the original source, and neither shows that a reconstruction behaves identically to the original.

For this project, a reconstructed routine stays a **candidate** until its equivalence has been checked for the scope being claimed. A readable interpretation, an offline comparison and a result observed in a running game are three different kinds of evidence, and this page keeps them apart. The work produced useful interpretations and some checked slices, alongside large areas that remain unfinished.

## Why the work mattered

The utility decision layer needs working execution underneath it: something that aims, fires, steers and buys. Our own aim and movement had stayed weak, so the team examined which of Valve's routines could supply that execution. The plan was that our layer decides where to go and what to do, and Valve's code does the shooting. That raised three practical questions: what does Valve's bot do, which settings and state feed it, and which entry points can be steered without breaking it.

The distinction that matters most is between understanding a behavior and knowing how to call it on its own. Finding an aim calculation does not show that the state around it exists without the brain's update running. The [interface chapter](D07_2026-12-02-00-30_helper_ch06-exposed-api-layer.md) explains that dependency. The same analysis later supported the attempt to reconstruct Valve's decisions in our own code.

## Three sources of information

The **schema** is metadata the engine exposes about class layouts. **Runtime type information** identifies some native classes by name. A **virtual-function table** is an object's table of callable methods. Together these locate the program's structure; the names of internal functions in the team's notes are labels the team assigned.

| Source | What it reveals | What still needs checking |
|---|---|---|
| Runtime schema | Names, types and locations of selected game-object fields | Which fields matter for a behavior and how their values change |
| Compiled-code reading | Branches, calculations, calls and accesses to private state | Inferred types, layouts, helper behavior and the meaning of the whole routine |
| Runtime observation and comparison | Values and behavior in a running game, or outputs under controlled inputs | Whether the observed cases cover the claim and use equivalent conditions |

## Methods and build scope

Two separate pieces of work are easy to confuse, because they used different builds and different methods. A **build** identifies one compiled game version; addresses and field layouts can change between builds.

| | Ghidra pilot | Hand-read disassembly and replica specs |
|---|---|---|
| Build | 6868 | 6882, then 6883 |
| Method | Class and table mapping, then the Ghidra decompiler on three functions: target priority, the aim update and input-command orchestration | Disassembly read function by function |
| What a second reader checked | All decoded instruction addresses and bytes for those three bodies agreed with the disassembly | Specs are single-author static readings |
| Evidence label | SUPPORTED | SUPPORTED as static readings; candidate unless a spec names a game run |

The pilot's agreement shows that the three bodies were decoded consistently on 6868. It does not show that the behavior was interpreted correctly, and it says nothing about 6882 or 6883. The later analyses must not be described as a completed Ghidra decompilation of those builds: whole-module analysis was not finished, no debug-symbol file was found, and complete type recovery was not established.

Names deserve a precise statement. Class names came from runtime type information and field names from the schema. Function and local names in the decompiler output are the team's labels. Other sources of original names, such as profiler or runtime metadata, may exist; the retained records read for this page do not establish them (UNKNOWN).

Binding to a build works differently in the two code paths. The older C# reader hard-codes about 45 offsets guarded by an allowed-build list (6882 and 6883) and performs no signature scan. The native adapter locates selected functions by signature, meaning a search for an identifying pattern in the code, with a per-build check. Each strategy requires its own validation after a game update; a written list of 24 re-find items gives a method for each offset.

## What the reading decoded

A coverage index written on 2026-11-28 counted 33 elements of Valve's bot behavior: 19 decoded with constants, 11 decoded in core with some helpers unread, 1 with constants but no located consumer, and 2 not replicable. These counts are static and are **SUPPORTED** by the specs; none is a game measurement. Several decoded mechanisms matter because of what they imply for reuse:

- **Schedule choice.** Valve's brain picks what a bot does next from an ordered ladder of 19 rules (retreat, heal at the fountain, push a lane, attack, defend the base, zipline and others), and revisits the choice on a decoded cadence with decoded interruptions. Reproducing the choice means reproducing the order and the revisit rule, not only the individual rules.
- **Lane position.** A bot stands relative to a "front" point that blends from our own structure toward the lane objective over roughly the first eight minutes, plus a safety offset and lateral spread. The consequence is that early-match positions depend on elapsed match time through a blend, not a fixed rule.
- **Target priority.** The score has conditional zero paths and an integer conversion before the final choice. A smooth distance-weighted score would erase those predicates and change which target wins.
- **Aim error.** One sampled value is added to both pitch and yaw, so the two axes are correlated; the error is not independent noise per axis. A redraw happens only when three goal and current value pairs compare equal, so the error is not a continuously advancing random walk.
- **Movement.** The executor turns a path into steering, traversal, stuck detection and recovery. Its stuck teleport cannot be replicated from outside, so the executor can only report it.

## What stayed unknown

| Area | Not established |
|---|---|
| Frame order | Which order the brain and other entities run within a frame; this is engine runtime behavior, not visible in the static code |
| Random draws | The draws behind stand side, ability pick and recovery angle cannot be replayed from static reading; only their outputs can be read |
| Lane and director | Some lane-manager choices, director table values and the early-match lane front |
| Abilities and shop | Several availability tests, buy-now flags and loaded settings whose consumers were not located |
| Live profile | Which difficulty profile a given bot actually owns, and when it reloads |
| Carry-over | Which 6868 pilot results hold unchanged on 6882 and 6883 beyond what the specs re-read |
| Shared ownership | Whether our code and Valve's can safely share movement and combat; only runs can show it |

The index dates from 2026-11-28, and later readings closed some items, so a given row may be narrower today than written. The individual decode specs are not included in this package; the [Valve native bot chapter](.super/system-docs-r2/docs-r2/chapters/D27_02_valve-native-bot.md) of the system documentation describes the same behavior with its evidence labels.

## What the comparisons established

**SUPPORTED by retained comparison reports:** selected C++ aim and movement calculations were compared with Valve's compiled routines on large offline test sets. Completed aim cases agreed bit for bit under the checked setup, and the movement helpers also showed extensive agreement. Some exceptional paths were excluded or produced faults, so these findings apply to the completed, exercised slices rather than every behavior of the full bot.

**SUPPORTED here from the run report:** a later in-game movement observation compared the movement axes, meaning the forward and sideways command values. Agreement was very high, with a small mismatch set still present. That comparison did not cover every button, random draw, state transition or full match outcome.

A receiving developer can build on a narrowly identified agreement instead of plausible prose. The [diagram atlas](.super/reference/D144_diagrams.md) shows how code reading, offline comparison and in-game observation support different conclusions, and the [worked utility equations](.super/reference/D146_reactive-utility-equations.md) describe our own implemented decision model separately from these readings of Valve's. The [runs-and-learnings reference](.super/reference/D147_runs-and-learnings.md) locates the comparisons and their conditions, and the [handover state](D09_2026-12-01-18-24_helper_handover-state.md) identifies the source branches and held work.

![How code reading, offline comparisons and live tests establish different scopes of evidence](diagrams/reconstruction-evidence-stages.svg)

**Evidence scope: SUPPORTED** by retained code readings and run reports. The linked run references identify the original measured results and their conditions.

## Continuing the work

Choose one routine and define its inputs, state changes and outputs. Match its context to Valve's original before comparing results, including time and random values where they affect behavior. Record the exceptional cases and the exact scope of agreement, and keep a candidate label wherever the comparison has not established the claimed behavior. After any game update, re-find the addresses first.

This package supplies the team's source implementations and behavioral documentation. It omits game binaries, raw disassembly and machine-code signatures. Acquiring an appropriate game build and validating the integration are separate setup steps described with the code package.

## Navigation

1. [Previous: The exposed interfaces](D07_2026-12-02-00-30_helper_ch06-exposed-api-layer.md)
2. [Contents](D00_00_README.md)
