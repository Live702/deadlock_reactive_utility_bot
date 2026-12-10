**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-17.15
**Updated:** 2026.12.03-17.23
**Purpose:** Explain alphalisk and fab within the eight-page module edition.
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

# Alphalisk and FAB

This project develops a Deadlock bot that chooses useful actions as the game changes. Alphalisk organizes the development work; FAB makes the intended behavior readable before it becomes code.

The attending developer intentionally narrowed the later baseline to **6v6 Infernus: six bots per team, primary fire only, no item purchases and no ability use**. That scope keeps attention on movement, aiming and decision-making. Earlier experiments used smaller or different setups.

## Reading order

1. [Alphalisk and FAB](D01_00_README.md)
2. [How our code reaches the game](D02_how_our_code_reaches_the_game.md)
3. [Perception, reactive utility and the meta](D03_perception_reactive_utility_and_meta.md)
4. [Aim controller: versions and results](D04_aim_controller.md)
5. [Movement controller: versions and results](D05_movement_controller.md)
6. [Appendix: decompilation](D06_appendix_decompilation.md)
7. [Appendix: Valve’s brain and the replica](D07_appendix_valve_brain.md)
8. [Appendix: reuse philosophy](D08_appendix_reuse_philosophy.md)

## Alphalisk: organizing work and evidence

**Alphalisk** is the instruction and working framework used to organize the development agents. It describes how work is scoped, how intent is recorded, how research and tests support decisions, and how another agent can resume from preserved records.

A coordinating agent divided the requested work and integrated the results. Implementing agents investigated or built particular modules. A reviewer checked whether the implementation and evidence supported the finding. The useful output is the code, its configuration and what was learned from it.

```
Intended behavior and observed problems
    → requirements and research
    → scoped implementation and configuration
    → tests and play observations
    → findings that guide the next change
```

A **research record** explains an investigation. A **user-thinking record** preserves intent or a clarification. A **run record** identifies one game experiment and its configuration. This documentation brings those records together around the modules an attending developer can inspect and continue.

The framework’s complete specification can be viewed [here](specs/D102_Alphalisk_4_1.md).

## Reading FAB

FAB is a compact notation for readable decision flows. It puts questions, choices and consequences together in a tree, so a person or an agent can follow the decision without reconstructing it from separate paragraphs. Ordinary English supplies the meaning; the layout supplies the structure.

Read from the heading downward. Under a question, follow the answer that fits. Under a list, consider the entries whose conditions apply. Indentation groups the lines belonging to each answer or item.

| Mark | How to read it |
|---|---|
| `├─` | A branch, with another branch following it. |
| `└─` | The last branch in this group. |
| `│` | A visual guide connecting the branches. |
| `→` | Continue to the instruction or result on the right. |

For example:

```
Is my route safe?
├─ YES → CONTINUE
└─ NO → RECONSIDER
```

If the route is safe, continue; otherwise reconsider. The same layout expresses the project’s model of play in the decision chapter.



A question’s branches are alternative answers. A list groups applicable activities; its printed order does not supply their utility scores. An arrow names the next instruction or result. The bot’s full meta flow appears in the perception and decision chapter.

The FAB language reference can be viewed [here](specs/D101_FAB_1_1.md).

## Where the material lives

| Location | Purpose |
|---|---|
| This edition’s eight pages | The system explanation, module version maps, calculations and run tables. |
| `specs` | The complete FAB and Alphalisk specifications. |
| Sibling `bot/code-r2` | The implementation repository, including historical branches and revisions. |
| Sibling `bot/runs` and `bot/runs-r2` | Selected run evidence and available recordings. |
| Sibling `bot/setup-r2` | Environment preparation for reproducing an experiment. |
| The shared `docviewer` and `alphalisk` folders | The viewer, reader extension and development framework. |

A **game build** is Valve’s compiled version; a **code revision** is a commit in our repository. Each module’s version map identifies which implementation to inspect, and its run table records what happened with that configuration. Source history is retained more broadly than game recordings; not every early run’s media is in the package.

<!-- ASSISTANT-ONLY: This is a fresh eight-page edition. Open the adjacent open-docs-r4 launchers, keep the viewer running, and use its printed localhost URL. Reader setup is in sibling docviewer/reader/README.md. Existing authoring guidance remains in the previous bot docs edition’s .super/reference/D152_documentation-tone-guide-r2.md; do not expose it as reader content. Launching the viewer does not authorize game tests or installations. -->

## Navigation

1. [Contents](D01_00_README.md)
2. [Next: How our code reaches the game](D02_how_our_code_reaches_the_game.md)
