**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-17.15
**Updated:** 2026.12.03-18.24
**Purpose:** Explain Alphalisk and FAB through this project’s files, design records, work tables and coordination tools.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: chapter
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), consolidating the existing documentation under USER’s eight-page instruction
RM.prov.grounding: Existing project documentation and bot/code-r2 source; verified package-file inventory; original project registry, ticket and mailbox paths; packaged Alphalisk definitions; no new game run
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

## What Alphalisk accomplishes in this project

Alphalisk gives the bot work a traceable path from intended behavior to an inspectable result. Requirements retain the attending developer’s intent; design and research explain the chosen mechanisms; source revisions identify the implementation; tests and run records show what happened. Registries and the mailbox let several agents work on those artifacts without requiring the attending developer to relay every task and reply.

The files below are the concrete records and tools used for this bot. The source and run tables in later chapters explain their technical results.

## Project file manifest

### Requirements and intended behavior

These filenames are relative to **`bot docs/.super/user-records`**, the preserved source-record folder beside this edition.

| Project file or directory | What it accomplishes |
|---|---|
| `D18_00_README.md` | Indexes the preserved intent and clarification records, so a requirement can be traced to its original wording. |
| `D61_2026-11-25-20-32_user-thinking_why-reactive-utility.md` | Explains why the bot should compare useful actions dynamically. |
| `D67_2026-11-26-17-35_user-thinking_modular-bot-architecture.md` | Defines the separation between perception, reactive utility, movement and aim. |
| `D75_2026-11-27-14-42_user-thinking_deadlock-phase-meta-fab.md` | Preserves the readable phase-meta flow and its refinements. |
| `D78_2026-11-28-03-55_user-thinking_ci-option-b-homebrew-brain-mvp.md` | Records the constrained bot baseline and intended ownership of player decisions. |
| `D79_2026-11-28-12-52_user-thinking_valve-brain-replica.md` | Records the direction to reconstruct Valve’s brain and check the copy against it. |
| `D52_2026-11-30-13-58_user-thinking_valve-code-yes-brain-benchmark-only.md` | Distinguishes reuse of Valve’s execution code from leaving its autonomous decisions active. |

### Design and native-code research

These files are in **`bot docs/.super/system-docs-r2/docs-r2/chapters`**. They preserve historical configurations and candidate readings; their build and runtime assumptions matter when using them.

| Project file or directory | What it accomplishes |
|---|---|
| `D26_01_system-architecture.md` | Maps the historical process, runtime, modules and their interfaces. |
| `D24_00a_brain-off-movement.md` | Traces the movement call paths and their state and scheduler dependencies. |
| `D25_00b_brain-off-aim-fire-abilities-purchases.md` | Studies the native aim, fire, ability and buying entry points and dependencies. |
| `D28_03_interfaces-and-interop.md` | Documents how the managed plugin reaches native game code and fields. |
| `D30_05_replica-side-by-side.md` | Sets Valve’s mechanisms beside the replica and identifies what each historical control path actually owned. |

### Implementation and module design

Paths in this table are relative to the package’s **`bot`** folder. The module chapters provide the detailed version maps.

| Project file or directory | What it accomplishes |
|---|---|
| `CODE_MAP-r4.md` | Locates implementation families and retained branches across the source repository. |
| `code-r2/docs/2026.11.26-18.39_session_step1-contracts-host.md` | Records preparation of the shared contracts and host boundary. |
| `code-r2/docs/2026.11.26-18.48_session_step3-4-perception-preparation.md` | Records the fire-ray and shared-range extraction, preserving which checks were offline and which runtime checks remained. |
| `code-r2/src/Contracts/Types.cs` | Defines typed observations, intents and execution outcomes exchanged between modules. |
| `code-r2/FirstBot/Model/Perception.cs` | Defines the retained observation and admitted-policy input models. |
| `code-r2/src/Utility/OneValueUnitPolicy.cs` | Implements the shared activity-value model used by the utility work. |
| `code-r2/FirstBot/Decision/Motor/ValveAimMotor.cs` | Implements the model-based C# aim controller. |
| `code-r2/FirstBot/GlobalNav.cs` | Contains the custom route-query and following work. |
| `code-r2/FirstBot/Decision/Motor/GoalDelegationAdapter.cs` | Delivers goals and controls request timing when Valve carries out movement. |

### Tests, run evidence and preparation

Paths are again relative to **`bot`**. A plan identifies the intended configuration; the logs and scorecard record the available observations. The kinds of evidence answer different questions.

| Project file or directory | What it accomplishes |
|---|---|
| `code-r2/tests/TargetChoice.Tests/OneValueUnitTests.cs` | Provides controlled examples of activity-value comparisons. |
| `code-r2/tests/BAim.Tests/ValveAimMotorTests.cs` | Checks the aim motor’s specified calculation and state behavior. |
| `code-r2/tests/ExecutorIndependence/ExecutorIndependence.csproj` | Defines checks around the movement/decision boundary. |
| `runs/manifest.json` | Indexes the packaged earlier run artifacts. |
| `runs/run177` | Contains an earlier replica-control run used to investigate repeated retreat behavior. |
| `runs/run180` | Contains a partial control attempt, including its early-stop context. |
| `runs/run182` | Contains the more fully scored later control comparison. |
| `runs-r2/README-r3.md` | Explains the available run archives and distinguishes control experiments from later observation runs. |
| `runs-r2/run187/scorecard.txt` | Records the retained integrity/speed assessment for the movement-copy observer run. |
| `runs-r2/run187/attempt/plan.json` | Identifies the intended run-187 configuration. |
| `runs-r2/run187/logs/diagnostics.log.gz` | Preserves the compressed observations from that run. |
| `setup-r2/builds.json` | Lists required and observed game/tool versions, with their source status. |
| `setup-r2/setup-agent.py` | Checks the local environment and prints preparation steps. |
| `setup-r2/SETUP-AGENT.md` | Explains environment preparation and the unavailable historical-build dependencies. |

## Project registries and work records

These paths belong to the **original development workspace**. The export includes selected source and run records plus the shared Alphalisk framework; it does not include the workspace’s live agent registry, ticket history or private mailbox history.

| Project file or directory | What it accomplishes |
|---|---|
| `command/global/CLAUDE.md` | Defines the project agents’ work, review, file and coordination flows. |
| `command/instances/instances.md` | Maps agent identities to their roles and sessions. |
| `command/workspaces/workspaces.md` | Records which working copies are assigned to which work. |
| `bot/tickets/2026.11.22-19.28_spec_tickets-and-sprints.md` | Defines the local ticket fields, state folders, sprint records and review process. |
| `bot/tickets/done/001_server-copy-runs-deadworks.md` | A concrete ticket for establishing the isolated Deadworks server environment. |
| `bot/tickets/done/003_world-state-snapshot-log.md` | A concrete ticket for producing the world-state observation log. |
| `bot/tickets/sprints/01_sprint.md` | Records the first environment/observation work batch, its intent, rulings and outcomes. |
| `bot/tickets/2026.11.26-03.21_reference_jank-triage-ledger.md` | Groups observed erratic movement symptoms and their investigation. |
| `bot/tickets/2026.11.26-05.26_reference_overnight-run-ledger.md` | Collects the early run history used during development. |

An **instance registry** identifies the agents; a **workspace registry** identifies their working copies. A **ticket** records a piece of work and the observation that would satisfy it. A **sprint record** collects a batch’s intent, progress, decisions and review. For example, the environment and snapshot tickets above connect the first sprint to the observation infrastructure used in subsequent bot experiments.

## How the project mailbox coordinates work

Each agent writes a message to the other side’s inbox. The receiving agent reads it, performs or answers the task, and archives the handled message. Shared status notes make current activity visible; the logs and archive retain the coordination history.

![Project agents exchange addressed files through the mailbox and retain status and message history](diagrams/project-mailbox.svg)

The paths below are in the **original development workspace**. Copies of the reusable scripts and empty mailbox structure are included under the sibling **`alphalisk/command`** folder.

| Project file or directory | What it accomplishes |
|---|---|
| `command/mailbox/to-codex` | Receives addressed messages for the Codex side of the project. |
| `command/mailbox/to-claude` | Receives addressed messages for the Claude side. |
| `command/mailbox/status` | Stores the agents’ current activity notes. |
| `command/mailbox/archive` | Retains handled messages for later inspection. |
| `command/mailbox/logs/mailbox.log` | Records mailbox activity. |
| `command/scripts/send.sh` | Writes an addressed message with sender, subject, date and body. |
| `command/scripts/poll.sh` | Lists unread messages for an agent to handle. |
| `command/scripts/watch.sh` | Waits for incoming mail so the surrounding agent harness can resume work. |
| `command/scripts/archive.sh` | Moves handled messages into the archive. |
| `command/scripts/status.sh` | Updates the activity note used to coordinate work. |
| `command/scripts/await.sh` | Waits for incoming mail, a shared tick or a timeout before returning control to the agent harness. |
| `command/scripts/tick.sh` | Writes the shared clock marker used by the coordination loop. |
| `command/scripts/heartbeat.sh` | Writes an agent liveness entry so a silent process can be noticed. |

The working tables connect ownership, location and results: the instance registry identifies who is responsible, the workspace registry locates the working copy, tickets identify the need, and sprint records preserve the candidate and review. The mailbox carries requests and findings between those owners. An incoming file becomes useful when the receiving agent reads it and acts; a running watcher depends on the surrounding agent harness being configured.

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
