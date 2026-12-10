**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.03-12.06
**Updated:** 2026.12.03-13.14
**Purpose:** Index and introduce deadlock bot: project documentation.
**Audience:** The receiving developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root path)

```tags
RM.doc.kind: index
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), preparing the index header
RM.prov.grounding: Retained index body; metadata header added on 2026.12.03-12.06 under USER's visible-header instruction.
```

# Deadlock bot: project documentation

This project explored a **reactive utility AI** for Deadlock. In plain terms, the bot lists what it could do right now (catch a wave, fight an enemy, take a camp, defend a structure), gives each option a score from one shared formula, does the best one and repeats as the game changes. A written model of intended play, the meta, decides which options are open at each stage of a match. This documentation supplies the source experiments, what they taught us and the evidence needed to continue.

**The bot is unfinished.** Our own aim and movement stayed inconsistent. We also tried to copy Valve's decision rules exactly and could not show that the copy agreed with the original. Some historical control builds still let Valve's own decisions run alongside ours, so a completed game from those builds does not show that our code alone played it. The [project state](D09_2026-12-01-18-24_helper_handover-state.md) explains these limits and points to the separate source branches.

## Start here

[The goal and decision model](D01_2026-12-02-00-25_helper_ch01-goal-and-reactive-utility.md) introduces FAB, a compact notation for readable decision flows, shows the meta flow and explains how reactive utility implements it. For a visual route into the system, open the [diagram atlas](.super/reference/D144_diagrams.md).

The later test baseline was **6v6 Infernus: six bots per team, primary fire only, no item purchases and no ability use**. Earlier experiments used smaller or different setups; the chapters distinguish that progression.

| If you want to... | Open |
|---|---|
| Understand the goal and the model of play | [Chapter 1](D01_2026-12-02-00-25_helper_ch01-goal-and-reactive-utility.md) |
| See what the utility brain achieved and where it was weak | [Chapter 2](D02_2026-12-02-00-38_helper_ch02-what-the-utility-brain-did.md) |
| Know what to build on and what not to trust | [Project state](D09_2026-12-01-18-24_helper_handover-state.md) |
| Find the significant runs and why they mattered | [Runs and learnings](.super/reference/D147_runs-and-learnings.md) |
| Look up an exact run, commit or setting | [Run ledger](D10_2026-12-01-18-24_helper_run-ledger.md) |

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
5. [Alphalisk and how this project is organized](.super/reference/D145_alphalisk-and-handover.md)
6. [FAB reading guide](.super/reference/D141_fab-reading-guide.md)
7. [FAB 1.1 specification](.super/reference/D142_fab-1-1-spec.md)

## Source versions and evidence

1. [Project state and unfinished capabilities](D09_2026-12-01-18-24_helper_handover-state.md)
2. [Detailed later-run ledger](D10_2026-12-01-18-24_helper_run-ledger.md)
3. [Build facts and migration scope](.super/reference/D11_2026-12-01-18-24_helper_build-facts-6883-live-moving.md)
4. [Preserved user requirements and rationale](.super/user-records/D18_00_README.md)
5. [Historical technical-documentation index](.super/system-docs-r2/docs-r2/D16_00_README.md)
6. [Historical integration studies](.super/system-docs-r2/native-bridge/D17_00_README.md)

**Evidence labels.** The chapters mark claims about results with four labels, and keep intended behavior, implementation and observed outcomes distinct.

| Label | Meaning |
|---|---|
| TESTED | A result counted from a named game run by a script the team ran. |
| SUPPORTED | Read in code or a retained report, decoded, checked offline, or taken from a team note and not recomputed in that chapter. |
| UNKNOWN | The records do not establish the claim. |
| USER judged | A human observation by USER, kept separate from any rating an agent produced. |

## Open and read

On Windows, double-click `open-docs.cmd` in the project folder. On Linux, macOS or Windows Subsystem for Linux, run `sh open-docs.sh` from that folder. Open the local address printed by the viewer and keep its terminal open.

The optional {other-project} Reader extension is included in the sibling `docviewer/reader` folder. It can use a suitable offline Windows voice; its optional Kokoro voice needs additional local setup.

## Reading and authoring tools

1. [Load {other-project} Reader in Edge and configure reading](.super/reference/D151_reading-with-other-project-reader.md)
2. [Coding-assistant quick start and setup guidance](.super/reference/D149_llm-quick-start.md)
3. [Documentation tone and comprehension guide](.super/reference/D152_documentation-tone-guide-r2.md)
4. [Earlier tone guide, retained as a source](.super/reference/D150_prior-tone-guide.md)

## What is delivered

The project folder contains `bot docs`, `bot`, and the viewer launchers. Its sibling `docviewer` supplies the viewer and reader, and `alphalisk` supplies the development framework. Source branches and selected run archives are in `bot`; its code map identifies the relevant versions. Game binaries, raw disassembly and the team's private coordination records are omitted.

## Licenses

The documentation viewer is MIT-licensed. The framework and reader retain their own license files and third-party notices in their delivered folders. These notices do not relicense separately obtained game software or voice models.
