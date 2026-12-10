**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-19.41
**Updated:** 2026.12.03-19.41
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

## Where the material lives

| Location | Purpose |
|---|---|
| The chapters and appendices | The system explanation, module version maps, calculations and run tables. |
| `reference` | The full project-record manifest and complete FAB and Alphalisk specifications. |
| Sibling `bot/code-r2` | The implementation repository, including historical branches and revisions. |
| Sibling `bot/runs` and `bot/runs-r2` | Selected run evidence and available recordings. |
| Sibling `bot/setup-r2` | Environment preparation for reproducing an experiment. |
| The shared `docviewer` and `alphalisk` folders | The viewer, reader extension and development framework. |

A **game build** is Valve’s compiled version; a **code revision** is a commit in our repository. Each module’s version map identifies which implementation to inspect, and its run table records what happened with that configuration. Source history is retained more broadly than game recordings; not every early run’s media is in the package.

## Navigation

1. [Contents](D00_00_README.md)
2. [Next: Alphalisk and FAB](D01_alphalisk_and_fab.md)
