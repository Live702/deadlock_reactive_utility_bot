**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-19.41
**Updated:** 2026.12.03-21.00
**Purpose:** Introduce the bot project, its testing scope and the material available to the attending developer.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: overview
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex)
RM.prov.grounding: Existing project documentation, retained bot/code-r2 source and source history; attending developer’s play review; no new game run
```

# Overview

This project develops a Deadlock bot using reactive utility: it scores the actions available in the current game state and chooses what to do next. The intended behavior follows the project’s meta FAB document, a compact flow describing how the bot should play. Alphalisk organizes the development work; FAB makes the intended behavior readable before it becomes code.

The attending developer intentionally narrowed the later baseline to **6v6 Infernus: six bots per team, primary fire only, no item purchases and no ability use**. That scope keeps attention on movement, aiming and decision-making. Earlier experiments used smaller or different setups.

## How the parts fit together

Perception supplies information about the game. Reactive utility uses that information to choose an action. The aim and movement controllers turn the chosen action into character inputs. The module chapters explain the implementations tried, what worked and what still needs improvement.

The project explored our own controllers, reuse of Valve’s bot code through existing interfaces and native bindings, and faithful reconstructions based on decompilation. Each module’s version map distinguishes these implementations and connects them to the relevant runs.

## Planned bundle and quickstart

The documentation is intended to ship with **Alphalisk 4.1**, the development-agent framework; the documentation viewer and its optional {other-project} Reader extension; the bot source and available history; and the supporting setup, project records and selected run evidence. Alphalisk supplies the work and coordination conventions. The preserved project records supply the bot’s design intent and engineering findings.

A portable bundle can use this layout. It describes the intended arrangement; an existing export may have different folder names.

```text
deadlock-bot/
  docs/                 Contents, chapters, appendices and references
    .super/programs/    Setup and reproduction instructions for your LLM
  docviewer/            Viewer, local assets and optional reader extension
  alphalisk/            Framework instructions and coordination tools
  bot/
    code/               Source repository and retained history
    setup/              Environment checks and acquisition plan
    runs/               Selected run evidence and available recordings
  project-records/      Original bot research, intent and design records
```

Keep the viewer’s own files together and preserve relative paths inside the docs and Alphalisk folders. The viewer accepts the documentation folder explicitly, so the bundle can be moved or renamed. The programs below locate the supplied components and adapt their commands to the receiving machine.

## Ask your LLM to get started

To open the documentation, tell your LLM:

> Review the **open-project-documentation** program supplied with these docs. Locate the viewer and the current documentation edition in my extracted bundle, start the viewer, check navigation, and give me the URL.

To begin development, tell it:

> Review the **prepare-alphalisk-workspace** program. Set up a fresh workspace using the shipped framework and bot records, then read the chapter for the module I want to work on. Tell me which source revision and records you found.

The detailed instructions are `program` records for the LLM. They cover component discovery, commands, limits and completion checks:

| Program | Use it to |
|---|---|
| [open-project-documentation](.super/programs/2026-12-03-21-00_program_open-project-documentation.md) | Open the docs; assist with the optional reader when requested. |
| [prepare-alphalisk-workspace](.super/programs/2026-12-03-21-00_program_prepare-alphalisk-workspace.md) | Configure a working copy with framework instructions and project records. |
| [inspect-bot-reproduction](.super/programs/2026-12-03-21-00_program_inspect-bot-reproduction.md) | Check prerequisites for a selected historical run or module version. |

A **game build** is Valve’s compiled version; a **code revision** is a commit in our repository. Each module’s version map identifies which implementation to inspect, and its run table records what happened with that configuration. The reproduction program checks whether the corresponding artifacts are available on your machine.

## Navigation

1. [Contents](D00_00_README.md)
2. [Next: Alphalisk and FAB](D02_alphalisk_and_fab.md)
