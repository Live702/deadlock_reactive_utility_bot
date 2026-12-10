**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-17.15
**Updated:** 2026.12.03-21.00
**Purpose:** Explain Alphalisk and FAB, the project record types, and ten engineering records to begin with.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: chapter
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), consolidating the existing documentation under USER’s eight-page instruction
RM.prov.grounding: Original Deadlock bot intent, research, design, plan, specification and work records; their file paths verified; existing FAB explanation retained.
```

## Recap

This project develops a Deadlock bot that chooses useful actions as the game changes. Alphalisk organizes the development work; FAB makes the intended behavior readable before it becomes code.

The attending developer intentionally narrowed the later baseline to **6v6 Infernus: six bots per team, primary fire only, no item purchases and no ability use**. That scope keeps attention on movement, aiming and decision-making. Earlier experiments used smaller or different setups.

**Evidence conventions.** TESTED identifies a measurement counted from a named game run by a team script. SUPPORTED identifies code, offline checks or retained reports. UNKNOWN identifies an unestablished result. The attending developer’s play observations are qualitative judgments. This edition reorganizes the existing evidence; it adds no game tests.

# Alphalisk and FAB


## Alphalisk: organizing work and evidence

**Alphalisk** is the instruction and working framework used to organize the development agents. It describes how work is scoped, how intent is recorded, how research and tests support decisions, and how another agent can resume from preserved records.

A coordinating agent divided the requested work and integrated the results. Implementing agents investigated or built particular modules. A reviewer checked whether the implementation and evidence supported the finding. The useful output is the code, its configuration and what was learned from it.

![The Alphalisk development loop: problems are scoped, implemented, tested in a game run, reviewed against the run records, and the findings guide the next change](diagrams/development-loop.svg)

A **research record** explains an investigation. A **user-thinking record** preserves intent or a clarification. A **run record** identifies one game experiment and its configuration. This documentation brings those records together around the modules an attending developer can inspect and continue.

## Record types

Alphalisk gives each record a role. In many original filenames, the word after the timestamp names that role; indexes, tickets and sprint records also have their own formats.

| Type | What it records |
|---|---|
| `user-thinking` | The attending developer’s intent, rationale or clarification. |
| `research` | An investigation, its sources and its findings. |
| `reference` | A technical design or lookup record used during the work. |
| `plan` | The proposed implementation sequence and checks. |
| `spec` | A precise behavior or interface to implement and check. |
| `session` | Implementation state and what is needed to resume it. |
| `program` | A reusable tool or procedure, with usage steps, capabilities and limits. |
| `index` | Where the related records for an effort can be found. |
| `missive` | A project-specific assignment or technical message. |
| Ticket | One work item, its need and its status. |
| Sprint record | A batch’s intent, decisions, progress and review. |

## Ten project files to start with

These original records give the attending developer the intent, architecture and most consequential implementation findings. Paths are relative to the original development workspace.

| File | Start here for |
|---|---|
| `2026.11.25-20.32_user-thinking_why-reactive-utility.md` | Why reactive utility was chosen. |
| `2026.11.27-14.42_user-thinking_deadlock-phase-meta-fab.md` | The intended game flow and phase behavior. |
| `2026.11.26-17.35_user-thinking_modular-bot-architecture.md` | The boundaries between perception, decisions, movement and aim. |
| `2026.11.25-20.37_effort_reactive-utility-architecture/architecture/2026.11.25-21.20_reference_reactive-utility-architecture-v2.md` | The concrete reactive utility architecture. |
| `2026.11.26-17.40_plan_modular-bot-refactor.md` | The staged plan for moving onto those module boundaries. |
| `2026.11.26-01.42_research_run6-combat-admission-diagnosis.md` | Why nearby enemies were missing from combat candidates. |
| `2026.11.26-18.13_research_utility-input-coverage-runs43-48.md` | Which decision inputs were available for replay and tuning. |
| `2026.11.25-23.37_effort_native-bot-reuse/2026.11.28-04.16_research_valve-movement-zipline-aim-fire-6882.md` | The native movement and aim mechanisms investigated for reuse. |
| `2026.11.28-12.52_user-thinking_valve-brain-replica.md` | The intended faithful reconstruction and comparison work. |
| `2026.11.30-13.58_user-thinking_valve-code-yes-brain-benchmark-only.md` | The intended boundary between Valve execution and autonomous decisions. |

The [full project-record manifest](reference/R1_deadlock_bot_markdown_manifest.md) lists the remaining bot-specific Markdown records and their purposes.

The framework’s complete specification can be viewed [here](reference/R3_Alphalisk_4_1.md).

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

The FAB language reference can be viewed [here](reference/R2_FAB_1_1.md).

## Navigation

1. [Previous: Overview](D01_overview.md)
2. [Contents](D00_00_README.md)
3. [Next: How our code reaches the game](D03_how_our_code_reaches_the_game.md)
