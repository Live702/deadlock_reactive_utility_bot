**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-17.15
**Updated:** 2026.12.03-21.02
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

![The general Alphalisk design flow: problems are scoped, built, tested in a session with USER, reviewed against the session records, and the findings guide the next change](diagrams/development-flow-general.svg)

A **research record** explains an investigation. A **user-thinking record** preserves intent or a clarification. A **run record** identifies one game experiment and its configuration. This documentation brings those records together around the modules an attending developer can inspect and continue.

## Bot behavior refinement flow

The general flow above describes how Alphalisk organizes any change. The bot work applied it in a specific loop. A problem is traced to a gap in decision scoring, in aim and movement, or in how our code reaches the game. A coordinating agent scopes the change and an implementing agent builds it. The build is then tested in a match, and the match is judged against the intended behavior.

![The bot behavior refinement flow: a match is recorded as a replay, the developer reviews it by scrubbing, fast-forwarding and rewinding, and a reviewer checks the change against the replay and run records](diagrams/bot-behavior-refinement-flow.svg)

The developer reviews the match from a **replay** rather than playing it live. A replay is a recording of the match that can be scrubbed to any moment, fast-forwarded and rewound, so a short problem can be inspected closely and a long uneventful stretch skipped. Because nobody has to watch live, the match itself can run at 2× or 4× speed, which shortens each pass around the loop. The developer notes problems at timestamps, and those notes sit beside the replay and the run records so the reviewer can check the change against all three.

The project used replay review in its later work. The run 88 replay review is the clearest example: it showed a bot moving toward a camp and back, and its linked review separated the causes and requested fixes, described in the [utility chapter](D04_perception_reactive_utility_and_meta.md). Running matches faster than real time is the intended practice. This edition did not measure how faster running changes bot behavior or server timing, which is UNKNOWN; run 184 recorded a server running at half speed for a different reason.

## Record types used in this project

The original bot records and the supplied setup programs use the types below. Each example is a file from this project. In timestamped filenames, the type follows the timestamp; tickets and sprint records use their own filenames.

| Type | Project use | Example file |
|---|---|---|
| `user-thinking` | The attending developer’s intended behavior and design clarifications. | <code>2026.11.24-18.34_user-thinking_deadlock-bot-project.md</code> |
| `research` | Investigations of game behavior, interfaces and controller performance. | <code>2026.11.24-19.02_research_dota-bot-scripting-reference.md</code> |
| `reference` | Technical designs and lookup information used during implementation. | <code>2026.11.26-17.39_reference_csharp-modular-design.md</code> |
| `plan` | Implementation steps and the checks intended to verify them. | <code>2026.11.26-17.39_plan_modular-bot-implementation.md</code> |
| `spec` | Precise behavior, module contracts and interfaces. | <code>architecture/2026.11.26-04.46_spec_side-camp-utility-and-survival.md</code> |
| `helper` | Working notes, checklists and supporting lookups. | <code>2026.11.24-18.46_helper_deadlock-bot-glossary.md</code> |
| `env` | Tooling and runtime configuration recorded during the project. | <code>2026.11.26-00.27_env_native-tracing-tools.md</code> |
| `session` | Implementation state and the information needed to resume it. | <code>2026.11.26-18.39_session_step1-contracts-host.md</code> |
| `program` | Reusable setup and reproduction procedures for the attending developer’s LLM. | <code>2026-12-03-21-00_program_open-project-documentation.md</code> |
| `index` | An entry point to the records for a particular effort. | <code>00_README.md</code> |
| `missive` | A project assignment or technical instruction exchanged between agents. | <code>2026.11.30-05.29_missive_n1_replica-control-push.md</code> |
| `ticket` | One implementation or investigation task and its status. | <code>doing/028_integrated-combat-farm-loop.md</code> |
| `sprint` | A group of project tasks, its goals and progress. | <code>sprints/01_sprint.md</code> |

The full file-by-file inventory, including less common record labels, is in [R1](reference/R1_deadlock_bot_markdown_manifest.md).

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
