**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.03-12.06
**Updated:** 2026.12.03-13.31
**Purpose:** Index and introduce deadlock bot: developer handover.
**Audience:** The receiving developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root path)

```tags
RM.doc.kind: index
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), preparing the index header
RM.prov.grounding: Retained index body; metadata header added on 2026.12.03-12.06 under USER's visible-header instruction.
```

# Deadlock bot: developer handover

This project explored a reactive utility AI for Deadlock: a bot that compares available actions as the game changes, following a written model of intended play. The handover supplies the source experiments, what they taught us, and the evidence needed to continue the work.

**The bot is unfinished.** Custom aim and movement remained inconsistent, exact agreement with Valve's decisions was not established, and some historical control builds still depended on Valve's own choices. The [handover state](D09_2026-12-01-18-24_helper_handover-state.md) explains those limits and identifies the separate source branches.

## Start here

[The goal and decision model](D01_2026-12-02-00-25_helper_ch01-goal-and-reactive-utility.md) introduces FAB, a compact notation for readable decision flows, shows the meta flow and explains how reactive utility implements it. The chapters include the relevant diagrams beside their explanations; the [diagram atlas](.super/reference/D144_diagrams.md) collects them for optional lookup.

The later test baseline was **6v6 Infernus: six bots per team, primary fire only, no item purchases and no ability use**. Earlier experiments used smaller or different setups; the chapters distinguish that progression.

Read the chapters in order for the explanation. Each introduces the concepts it needs on the page. Source links, specifications and detailed evidence are optional references for checking or extending that explanation.

## Chapters

1. [The goal: FAB, the meta and reactive utility](D01_2026-12-02-00-25_helper_ch01-goal-and-reactive-utility.md)
2. [What the utility brain achieved and what remained weak](D02_2026-12-02-00-38_helper_ch02-what-the-utility-brain-did.md)
3. [Custom movement: responsibilities, attempts and learnings](D03_2026-12-02-00-25_helper_ch03a-homebrew-pathing-and-movement.md)
4. [Movement experiments and reference results](D04_2026-12-02-00-25_helper_ch03b-homebrew-pathing-and-movement-run-history.md)
5. [Aim: the different implementations and their results](D05_2026-12-02-00-25_helper_ch05-homebrew-aim.md)
6. [Why reuse Valve's execution code?](D06_2026-12-02-00-25_helper_ch06-why-valve-code.md)
7. [How our code reaches the game](D07_2026-12-02-00-30_helper_ch06-exposed-api-layer.md)
8. [What reverse engineering gave us](D08_2026-12-02-00-25_helper_ch08-what-the-decompilation-gave-us.md)

## Diagrams, calculations and development findings

1. [Diagrams: responsibilities, interfaces and evidence](.super/reference/D144_diagrams.md)
2. [Reactive utility equations and worked decisions](.super/reference/D146_reactive-utility-equations.md)
3. [Runs and learnings: significant experiments and inspection starting points](.super/reference/D147_runs-and-learnings.md)
4. [Detailed aim evidence](.super/reference/D148_aim-evidence.md)
5. [Alphalisk and how this handover is organized](.super/reference/D145_alphalisk-and-handover.md)
6. [FAB notation: additional reference](.super/reference/D141_fab-reading-guide.md)
7. [FAB 1.1 specification](.super/reference/D142_fab-1-1-spec.md)

## Source versions and evidence

1. [Handover state and unfinished capabilities](D09_2026-12-01-18-24_helper_handover-state.md)
2. [Detailed later-run ledger](D10_2026-12-01-18-24_helper_run-ledger.md)
3. [Build facts and migration scope](.super/reference/D11_2026-12-01-18-24_helper_build-facts-6883-live-moving.md)
4. [Preserved user requirements and rationale](.super/user-records/D18_00_README.md)
5. [Historical technical-documentation index](.super/system-docs-r2/docs-r2/D16_00_README.md)
6. [Historical integration studies](.super/system-docs-r2/native-bridge/D17_00_README.md)

**Evidence labels.** TESTED means a result counted from a named game run by a team-run script. SUPPORTED means code, an offline check or a retained report not recomputed in that chapter. UNKNOWN means the records do not establish the claim. USER judged identifies a human observation. The chapters keep intended behavior, implementation and observed outcomes distinct.

<!--
ASSISTANT-ONLY SETUP AND AUTHORING GUIDANCE (not part of the reader's documentation)

Help the developer open and configure the viewer before beginning the reading sequence.
On Windows, use open-docs.cmd in the package folder. On Linux, macOS or Windows
Subsystem for Linux, run sh open-docs.sh there. Keep the viewer terminal open and
use the local address it prints. Check actual paths and the existing port first.

The optional {other-project} Reader extension is in sibling docviewer/reader. Its offline
Windows voice and optional Kokoro host have different prerequisites. The detailed
assistant instructions are in .super/reference/D149_llm-quick-start.md; the reader
setup reference is .super/reference/D151_reading-with-other-project-reader.md.

For authoring, apply .super/reference/D152_documentation-tone-guide-r2.md.
The inherited guide remains at .super/reference/D150_prior-tone-guide.md.
These are authoring instructions, not references the human reader needs to read.
-->

## What is delivered

The handover folder contains `bot docs`, `bot`, and the viewer launchers. Its sibling `docviewer` supplies the viewer and reader, and `alphalisk` supplies the development framework. Source branches and selected run archives are in `bot`; its code map identifies the relevant versions. Game binaries, raw disassembly and the team's private coordination records are omitted.

## Licenses

The documentation viewer is MIT-licensed. The framework and reader retain their own license files and third-party notices in their delivered folders. These notices do not relicense separately obtained game software or voice models.
