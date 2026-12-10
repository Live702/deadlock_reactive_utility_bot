**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-17.15
**Updated:** 2026.12.03-18.38
**Purpose:** Explain Alphalisk and FAB, with a manifest of original Markdown records created for Deadlock bot engineering.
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

![Development connects intended behavior and observed problems to research, implementation, testing and the next change](diagrams/development-flow.svg)

A **research record** explains an investigation. A **user-thinking record** preserves intent or a clarification. A **run record** identifies one game experiment and its configuration. This documentation brings those records together around the modules an attending developer can inspect and continue.

## Deadlock bot Markdown manifest

These are original Alphalisk Markdown records created for the Deadlock bot’s engineering work. Paths are relative to the original development workspace unless a table names another folder.

### Intent and behavior

| Markdown record | What it records |
|---|---|
| `2026.11.24-18.48_user-thinking_deadlock-bot-project.md` | The bot’s intended player behavior and development approach. |
| `2026.11.25-20.32_user-thinking_why-reactive-utility.md` | Why the bot should compare useful actions dynamically. |
| `2026.11.26-17.35_user-thinking_modular-bot-architecture.md` | The perception, decision, movement and aim module boundaries. |
| `2026.11.27-14.42_user-thinking_deadlock-phase-meta-fab.md` | The phase-meta flow, including roaming, base defense and ending conditions. |
| `2026.11.28-03.55_user-thinking_ci-option-b-homebrew-brain-mvp.md` | The deliberately narrowed playable-bot baseline. |
| `2026.11.28-12.52_user-thinking_valve-brain-replica.md` | The direction to reconstruct Valve’s brain and verify the copy. |
| `2026.11.30-13.58_user-thinking_valve-code-yes-brain-benchmark-only.md` | The boundary between reusing execution code and retaining autonomous Valve decisions. |
| `2026.11.30-14.16_user-thinking_valve-adoptable-native-cpp.md` | The intended native C++ form of a bot Valve could adopt. |

### Architecture and implementation plans

| Markdown record | What it records |
|---|---|
| `2026.11.25-20.32_user-thinking_developing-architecture-and-strategy.md` | The approach to investigating and designing the whole bot. |
| `2026.11.26-17.39_plan_modular-bot-implementation.md` | The implementation plan for splitting the bot into modules. |
| `2026.11.26-17.40_plan_modular-bot-refactor.md` | The staged modular refactor and its validation steps. |
| `2026.11.26-17.48_plan_replay-harness-step-zero.md` | Capturing and replaying decision inputs before changing the implementation. |
| `2026.11.26-19.30_plan_golden-contracts-seam-migration.md` | Moving module boundaries onto shared contracts. |
| `2026.11.30-05.33_plan_replica-control-design.md` | The replica’s control design and its connection to native movement. |

### Perception and aim investigations

| Markdown record | What it records |
|---|---|
| `2026.11.24-20.07_research_deadworks-bot-interface-reference.md` | The bot controls and observations exposed through Deadworks. |
| `2026.11.26-01.35_research_custom-aim-sight-candidate.md` | The custom aim and firing-sight candidate. |
| `2026.11.26-01.42_research_run6-combat-admission-diagnosis.md` | Why observed enemies were missing from combat candidates. |
| `2026.11.26-01.44_research_shared-planning-firing-sight-ready.md` | Sharing sight information between planning and firing. |
| `2026.11.26-18.13_research_utility-input-coverage-runs43-48.md` | Which decision inputs were retained in the early utility comparisons. |

### Reactive utility design and bot-specific specifications

Folder: `2026.11.25-20.37_effort_reactive-utility-architecture`.

| Markdown record | What it records |
|---|---|
| `00_README.md` | Indexes the bot architecture effort’s research, environment, design and scenarios. |
| `architecture/2026.11.25-21.20_reference_reactive-utility-architecture-v2.md` | The revised reactive utility architecture. |
| `research/2026.11.25-20.45_research_r4-heuristics-to-utility-weights.md` | Translating intended play and heuristics into scoring considerations. |
| `research/2026.11.25-20.46_research_r1-utility-ai-practice.md` | Utility-AI techniques considered for this bot. |
| `research/2026.11.25-20.55_research_r2-behaviour-trees-and-hybrids.md` | Behavior trees and their possible relationship to the utility decision layer. |
| `environment/2026.11.25-20.47_reference_environment-capabilities.md` | The engine observations and execution capabilities available to the design. |
| `architecture/2026.11.26-04.46_spec_side-camp-utility-and-survival.md` | The bot’s side-camp opportunity and survival rules. |
| `architecture/2026.11.26-05.03_spec_rune-utility-and-zipline-travel.md` | Rune selection and zipline travel behavior. |
| `architecture/2026.11.26-05.08_spec_late-game-push-utility.md` | Late-game push and objective considerations. |

### Native execution investigations and test specifications

Folder: `2026.11.25-23.37_effort_native-bot-reuse`.

| Markdown record | What it records |
|---|---|
| `2026.11.26-00.04_plan_native-bot-investigation-v2.md` | The revised investigation into reusing Valve’s bot execution. |
| `2026.11.26-00.33_research_native-perception-admission-controls.md` | Native observation and target-admission controls. |
| `2026.11.26-04.04_spec_movement-adapter-acceptance-decision.md` | The movement adapter’s required behavior and comparison conditions. |
| `2026.11.26-04.23_spec_twelve-bot-fixture-engineering.md` | The twelve-bot test arrangement. |
| `2026.11.28-02.50_research_valve-bot-targeting-aim-fire-6882.md` | The build-6882 reading of targeting, aim and firing. |
| `2026.11.28-04.16_research_valve-movement-zipline-aim-fire-6882.md` | The build-6882 reading of movement, ziplines, aim and firing. |

### Decompilation investigation

Folder: `2026.11.25-23.58_effort_modern-game-decompilation`.

| Markdown record | What it records |
|---|---|
| `2026.11.26-00.05_plan_deadlock-native-brain-decompilation.md` | The investigation plan for recovering native bot behavior. |
| `2026.11.26-00.34_research_ghidra-native-three-function-results.md` | The selected-function Ghidra pilot findings. |

### Module implementation sessions

These records are retained in the package’s `bot/code-r2/docs` folder.

| Markdown record | What it records |
|---|---|
| `2026.11.26-18.39_session_step1-contracts-host.md` | The contracts and host-boundary implementation state. |
| `2026.11.26-18.48_session_step3-4-perception-preparation.md` | The fire-ray and shared-range extraction state and its checks. |

### Project work records

Paths are relative to the original development workspace.

| Markdown record | What it records |
|---|---|
| `2026.11.30-05.29_missive_n1_replica-control-push.md` | The project-specific assignment for replica control. |
| `bot/tickets/done/001_server-copy-runs-deadworks.md` | The isolated-server environment work item. |
| `bot/tickets/done/003_world-state-snapshot-log.md` | The world-state observation-log work item. |
| `bot/tickets/sprints/01_sprint.md` | The first environment and observation work batch, including its decisions and outcomes. |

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

## Navigation

1. [Contents](D00_00_README.md)
2. [Next: How our code reaches the game](D02_how_our_code_reaches_the_game.md)
