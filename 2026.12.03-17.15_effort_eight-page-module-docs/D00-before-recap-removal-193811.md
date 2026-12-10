**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-18.00
**Updated:** 2026.12.03-18.46
**Purpose:** Orient the attending developer and index the chapters, appendices and specifications.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: index
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), consolidating the existing documentation under USER’s eight-page instruction
RM.prov.grounding: Existing project documentation, retained bot/code-r2 source and source history; attending developer’s play review; no new game run
```

## Recap

**Evidence conventions.** TESTED identifies a measurement counted from a named game run by a team script. SUPPORTED identifies code, offline checks or retained reports. UNKNOWN identifies an unestablished result. The attending developer’s play observations are qualitative judgments. This edition reorganizes the existing evidence; it adds no game tests.

# Contents

This project develops a Deadlock bot that chooses useful actions as the game changes. Alphalisk organizes the development work; FAB makes the intended behavior readable before it becomes code.

The attending developer intentionally narrowed the later baseline to **6v6 Infernus: six bots per team, primary fire only, no item purchases and no ability use**. That scope keeps attention on movement, aiming and decision-making. Earlier experiments used smaller or different setups.

## Reading order

1. [Alphalisk and FAB](D01_alphalisk_and_fab.md)
2. [How our code reaches the game](D02_how_our_code_reaches_the_game.md)
3. [Perception, reactive utility and the meta](D03_perception_reactive_utility_and_meta.md)
4. [Aim controller: versions and results](D04_aim_controller.md)
5. [Movement controller: versions and results](D05_movement_controller.md)

**Appendices**

1. [Appendix: reuse philosophy](A1_reuse_philosophy.md)
2. [Appendix: decompilation](A2_decompilation.md)
3. [Appendix: Valve’s brain and the replica](A3_valve_brain.md)


## Supplemental references

1. [Full Deadlock bot Markdown manifest](reference/R1_deadlock_bot_markdown_manifest.md)
2. [FAB 1.1 specification](reference/R2_FAB_1_1.md)
3. [Alphalisk 4.1 specification](reference/R3_Alphalisk_4_1.md)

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

<!-- ASSISTANT-ONLY: This edition has Contents, five chapters and three appendices. Open the adjacent open-docs-r4 launchers, keep the viewer running, and use its printed localhost URL. Reader setup is in sibling docviewer/reader/README.md. Existing authoring guidance remains in the previous bot docs edition’s .super/reference/D152_documentation-tone-guide-r2.md; do not expose it as reader content. Launching the viewer does not authorize game tests or installations. -->

## Navigation

1. [Next: Alphalisk and FAB](D01_alphalisk_and_fab.md)
