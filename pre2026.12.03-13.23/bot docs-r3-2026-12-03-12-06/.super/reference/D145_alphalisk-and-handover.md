**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-18.39
**Updated:** 2026.12.03-13.14
**Purpose:** Explain Alphalisk, the development roles and how requirements, research, implementation and evidence are organized for development.
**Audience:** The receiving developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root path)

```tags
RM.doc.kind: reference
RM.lifecycle.stage: draft
RM.prov.author: n3 (Codex)
RM.prov.grounding: Packaged Alphalisk framework, documentation layout, project source records and USER's 2026.12.02 instructions.
```

# Alphalisk and the project’s organization

**Alphalisk** is the instruction and working framework used to organize the development agents. It describes how work is scoped, how intent is recorded, how research and tests support decisions, and how another agent can resume from preserved records. It is supporting development infrastructure; it is not the bot's reactive utility algorithm or a game runtime dependency.

The project package contains both the bot work and a separate copy of that framework. Understanding the distinction helps a receiving developer find useful evidence without treating every development note as an instruction to execute.

## How the work was organized

A coordinating agent interpreted the requested outcome, divided work and integrated results. Implementing agents investigated or built particular pieces, such as movement, aim or native-code analysis. An independent reviewer checked whether the implementation and evidence actually supported the claim. Several agents could work in parallel, but the receiving developer should evaluate the delivered code and evidence rather than infer quality from the number of agents involved.

The framework encourages a chain from intent to an inspectable result:

```
User intent and observed problems
├─ recorded requirements and clarifications
├─ research into available mechanisms
└─ a scoped design and implementation
   ├─ code and configuration for a particular revision
   ├─ tests and game observations
   └─ findings, limitations and the next decision
```

A **research record** explains an investigation and its support. A **user-thinking record** preserves the user's intent, rationale or clarification. A **run record** identifies one game experiment and its settings or results. A **synthesis** brings those sources together to explain what a developer needs to understand. The chapters in the main reading sequence are syntheses.

## What each part of the project package contains

| Location | What it is for | How to use it |
|---|---|---|
| `bot docs` | The human-facing chapters and references | Start with the goal, then follow the subject you need. The diagram atlas gives a visual route into the system. |
| `bot docs/.super/reference` | Focused explanations, calculations, diagrams and supporting lookup pages | Inspect a particular mechanism, comparison or finding in more detail. |
| `bot docs/.super/user-records` | Preserved user requirements and clarifications | Resolve why a behavior or boundary was requested and distinguish it from an implementing agent's interpretation. |
| `bot docs/.super/system-docs-r2` | Older architecture and native-code studies | Use as historical source material; check each page's build and configuration before applying it. |
| `bot docs/.super/pre...` | Superseded document copies | Historical comparison only. These are not the primary reading route. |
| `bot/code-r2` | Git repository containing the implementation branches | Use the code map to select the relevant branch and commit rather than assuming one head contains every result. |
| `bot/runs` and `bot/runs-r2` | Packaged run evidence | Read the revised run-package README and manifests to see which runs are actually included. |
| `bot/setup-r2` | Environment and build preparation references | Follow when deliberately preparing an experiment; it is separate from opening the docs. |
| Sibling `docviewer` | Portable documentation viewer and optional reader extension | Open the chapters, diagrams and local references. |
| Sibling `alphalisk` | The development instruction framework | Inspect or adapt the development process when desired. It is not required to understand the bot's decision equations. |

Some detailed studies refer to private work files or game binaries that are not included. A source reference establishes where a claim came from; it does not imply that every underlying private artifact is shipped.

## Reading the records without losing the main explanation

The source records capture what was known, intended or inferred at a particular stage. Later findings can correct an earlier interpretation. For example, a record saying the AI switch was off does not by itself establish that Valve's entire bot update stopped running; later execution-path analysis found native scheduler involvement.

The current chapters bring those distinctions into one explanation. The [runs-and-learnings page](D147_runs-and-learnings.md) identifies significant experiments and their implications. The [detailed ledger](../../D10_2026-12-01-18-24_helper_run-ledger.md) supports precise lookup. The [project state](../../D09_2026-12-01-18-24_helper_handover-state.md) states the unfinished capabilities up front.

The evidence labels are used consistently: **TESTED** identifies team-measured game results, **SUPPORTED** identifies code, offline checks or retained reports not recomputed in the chapter, and **UNKNOWN** identifies a gap. **USER judged** identifies a human assessment. The [tone guide](D152_documentation-tone-guide-r2.md) explains how those facts should be presented readably.

## Document numbers and source metadata

The `D` prefix identifies a document: D01 is the project introduction, for example. The remainder of a filename may carry a source date and descriptive theme. Numbers stay stable when the title is clarified, so a discussion can point to a page without reciting its full filename.

A metadata header records purpose, audience, authorship and grounding. It helps an assisting agent or an auditor trace a statement. The header is always visible as a compact block at the top of the page, before the title. You can read it for dates and provenance or pass straight to the explanation below it; nothing is collapsed or hidden. Source-line numbers refer to the underlying file, header included.

The [coding-assistant quick start](D149_llm-quick-start.md) contains agent-oriented opening and installation guidance. A human reader can stay with [Contents](../../D00_00_README.md), the chapters and the diagrams.

## Continuing the work

Choose the behavior or result you need, follow its source and evidence links, then select the associated code revision. Keep a proposed improvement separate from what the existing tests establish. When you produce a new result, preserve its configuration and observations so another developer can understand the finding without reconstructing an agent conversation.

[Contents](../../D00_00_README.md)
