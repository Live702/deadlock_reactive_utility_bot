**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-17.15
**Updated:** 2026.12.04-15.43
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

**Alphalisk** is the instruction and working framework used to coordinate the development agents. It connects the attending developer’s intent, the work assigned to each agent, the checks performed and the findings used to choose the next change.

### Our workspace and instances

An **instance** is an agent conversation with a durable identity that can be resumed. A **workspace** is the named set of instances working together on an effort, with a coordinating driver and a shared mailbox. The project used that arrangement to keep conversation, implementation, research and review moving together.

<span id="fig-1"></span>

**fig.1 — The Deadlock bot workspace**

[![The Deadlock bot workspace team map: USER, conversation front N3, coordinator N1, reviewer N2, measurement agent N9 and implementation and research instances N4 to N8](diagrams/historical-workspace-team-map.svg)](diagrams/historical-workspace-team-map.svg)

This map records the team arrangement on **27 November 2026**. N3 handled conversation with the attending developer; N1 coordinated the work; N2 reviewed candidates and evidence; N9 measured the results. N4–N8 implemented and researched the bot. The dashed links identify earlier agents retained for advice. It explains the project’s working arrangement at that stage; instance availability is checked separately when resuming work.

The workspace is recorded through three complementary mechanisms:

| Mechanism | What it provides |
|---|---|
| `instances.md` | Each instance’s stable number, conversation identity and information needed to resume it. |
| `workspaces.md` | The coordinating driver, member instance numbers and shared mailbox location. |
| `command/mailbox/` and its scripts | Assignments, technical questions, findings and review reports exchanged between agents. |

The **front man** handles the developer’s conversation while ARCH coordinates ongoing work. Separate, visible instances let the developer follow each role and choose the model used for it.

An agent uses those records to find its role and collaborators, then follows the project’s intent, specifications and current work records. Messages carry coordination; the design and work records preserve the information needed to continue the project.

### A connected development process

The attending developer and the agent fleet refine the conception through discussion, existing knowledge and research when needed. **Tasking follows ideation:** the developer asks ARCH to draft a commander’s intent (CI), a statement of the user’s target goal and intended outcome—where the work must lead. The developer reviews, directly edits or requests revisions to the CI, then approves it before implementation begins. ARCH plans from that approved CI and the shared knowledge. A **chug** is the period for which the attending developer sets the agents to work. **Sprints** organize batches of tickets and can continue across chugs; their state persists when work is interrupted. Agents test and review their work, then surface a candidate when it is ready for user review.

### Record types used in this flow

These labels identify the project records that carry the work between people, instances and sessions. They are separate from tickets, sprints, code and executable checks.

| Type | What it contributes |
|---|---|
| `usercontent`, `baf`, `user-thinking` | Supplied material, preserved dialogue and the attending developer’s reasoning. |
| `research` | Investigations that inform the design and the next change. |
| `spec` | Formal definitions of behavior, interfaces and conventions. |
| `helper` | Design references, implementation guidance and working context. Older files use `reference` for this role. |
| `plan` | The proposed implementation approach and its checks. |
| `session` | Findings and state needed to resume work. |
| `missive` | Agent correspondence carrying questions, assignments and findings. |
| `edex` | An index explaining what each entry contributes, including the bundle’s hook map. |
| `program` | The LLM runbooks included with this bundle. |

### Development flow

<span id="fig-2"></span>

**fig.2 — Alphalisk ideation, approval and development**

[![Alphalisk development flow, based on N2’s diagram: dialogue, persistent knowledge, ARCH planning, chugs and developer review](diagrams/alphalisk-flow-cut-12.svg)](diagrams/alphalisk-flow-cut-12.svg)

### Applying the flow to the bot

The following diagram updates the attending developer’s original bot-development loop. Diagnosis branches into scoring, behavior rules, movement and aim, or game integration. A correction becomes a testable candidate; testing then produces both human observations and recorded evidence for the next diagnosis.

<span id="fig-3"></span>

**fig.3 — The bot development and testing loop**

[![The updated bot development loop: root-cause analysis branches into scoring, behavior, controllers and integration, converges on implementation and a custom match, then splits into user testing and diagnostic capture before evidence review feeds the next correction](diagrams/bot-behavior-refinement-flow.svg)](diagrams/bot-behavior-refinement-flow.svg)

The attending developer reviews live play or a **replay**, a recording that can be scrubbed, fast-forwarded and rewound. The developer’s judgment identifies what useful, believable behavior should look like. Game-state logs, reactive utility calculations and scores, configuration and recordings help the agents investigate what produced that behavior. Independent review checks the proposed explanation and the candidate’s evidence.

The dashed voice-annotation component preserves the original goal: a voice agent informed by match state that links spoken concerns to the relevant moment. The project record demonstrates voice/chat direction, replay review and diagnostic logging; automatic voice-to-game-state annotation remains a target workflow. Human observations and recorded evidence can already inform the next change through the retained project records.

### Work tracking and evidence

Tickets and sprints have their own work-tracking formats:

| Work record | What it carries |
|---|---|
| Ticket | One checkable need, its owner and progress. Its status folder identifies where the work stands. |
| Sprint record | The agreed batch of work, the developer’s go, assignments, decisions, progress and review outcomes. |

Run diagnostics, replay files and code revisions are evidence artifacts. The Markdown records explain their context and link them to the investigation or decision they support. [R1](reference/R1_deadlock_bot_markdown_manifest.md) provides the file-by-file inventory.

## Ten project files to start with

These original records give the attending developer the intent, architecture and most consequential implementation findings. They are named records from the original development workspace and are not included here as files; [R1](reference/R1_deadlock_bot_markdown_manifest.md) gives the purpose of each.

| File | Start here for |
|---|---|
| `2026.11.25-20.32_user-thinking_why-reactive-utility.md` | Why reactive utility was chosen. |
| `2026.11.27-14.42_user-thinking_deadlock-phase-meta-fab.md` | The intended game flow and phase behavior. |
| `2026.11.26-17.35_user-thinking_modular-bot-architecture.md` | The boundaries between perception, decisions, movement and aim. |
| `2026.11.25-21.20_reference_reactive-utility-architecture-v2.md` | The concrete reactive utility architecture. |
| `2026.11.26-17.40_plan_modular-bot-refactor.md` | The staged plan for moving onto those module boundaries. |
| `2026.11.26-01.42_research_run6-combat-admission-diagnosis.md` | Why nearby enemies were missing from combat candidates. |
| `2026.11.26-18.13_research_utility-input-coverage-runs43-48.md` | Which decision inputs were available for replay and tuning. |
| `2026.11.28-04.16_research_valve-movement-zipline-aim-fire-6882.md` | The native movement and aim mechanisms investigated for reuse. |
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

## Hooks

Copy a prompt into your LLM with this bundle available to it. Each one hooks a runbook in the `.super` folder, and pasting it authorizes what that runbook lists; the stop points are described on [D01](D01_overview.md#ask-your-llm-to-get-started).

**Set up a workspace that follows Alphalisk**

```text
Follow the runbook 2026.12.03-21.30_program_change-a-module.md in the .super folder of these docs. Do only its framework and workspace steps: locate the shipped Alphalisk, create a fresh workspace with the code clone, register me as an instance, and stop before any code change. Show me the registered instance and the workspace file.
```

**Turn a problem into tickets**

```text
Follow the runbook 2026.12.03-21.30_program_review-a-match-replay.md in the .super folder of these docs. I will give you my notes from a match. Build the notes table and write one ticket per finding in the format of the Alphalisk tickets specification.
```

**Write a FAB flow**

```text
Read the FAB 1.1 specification (R2 in these docs) and write a FAB flow for [describe the behavior]. Check it against the eleven checks in section 11 of the specification and tell me which pass, which warn and what a cold reader might misread.
```

**Explain how a change moves through the loop**

```text
Using the design, implementation and testing flow on D02 and the ten starting records, explain how a change to [module] would travel from my observation to the next change: who scopes it, what records are written, how it is tested and how it is reviewed.
```
