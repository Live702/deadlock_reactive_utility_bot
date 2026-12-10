**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-17.42
**Updated:** 2026.12.03-16.28
**Purpose:** Explain FAB's purpose, design choices and reading rules before the Deadlock meta is introduced.
**Audience:** Developers reading the bot's meta and decision architecture.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed Author root path)

```tags
RM.doc.kind: reference
RM.lifecycle.stage: draft
RM.prov.author: n3 (Codex)
RM.prov.grounding: FAB 1.1 specification, especially sections 1 to 10; USER's documentation instructions of 2026.12.02.
```

## Recap

FAB expresses a decision flow as a compact tree of ordinary English. Its design starts with a reader who has never seen the notation: that reader should be able to follow the questions and consequences without learning a programming language first. The layout exposes the structure of the decision instead of leaving the reader to infer it from prose.

# FAB: a reading guide

## Purpose and design

Its guiding division is: **arrows carry control, EBNF carries data shape, and English carries everything else**. EBNF is a notation for describing the allowed structure of data. You do not need it to read the Deadlock phase meta, which uses English and tree branches.

FAB 1.1 describes the notation actually used in the project's source framework. Its emphasis is on a flow a reader can follow: visible branches, explicit destinations and ordinary language for the judgment inside each step. A readable flow still needs sound subject matter and evaluation in use; correct notation alone does not establish a correct strategy.

## Read the tree

Start at the heading. Indentation groups children under their parent. `├─` starts a branch with more branches after it, and `└─` starts the last branch. `│` continues the visual guide down the page.

Under a question, the branches are alternative answers. Take the answer that fits. Under a list, apply the relevant entries. A list can contain conditions, so reading the list does not mean doing every activity regardless of circumstances. `→` means proceed to the step or result on its right.

For example:

```
Is my route safe?
├─ YES → CONTINUE
└─ NO → RECONSIDER
```

This example asks one question and gives two possible results. It teaches the notation; it is not a bot implementation or a new rule for deciding safety.

## Choices, lists and control

The phase meta contains several separate questions. First determine the phase; then assess safety; then consider the options in the activity list. The **ALWAYS** section, timed unlocks and applicable phase additions together describe the available activities. Reactive utility compares those activities. Their order on the page does not by itself specify a score.

In procedural FAB, an arrow can also point to a named stage or run another flow. A block placed further down a page is reached when the flow explicitly sends control there. Headings and references provide context; they do not silently add execution steps.

| Form | Meaning |
|---|---|
| `→ STAGE` | Continue at the named stage. |
| `→ run X FLOW` | Run that flow and return with its outcome. |
| `→ follow caller RESULT` | Return the named outcome to the caller. |
| `→ RETURN` | Finish this unit and return to its caller; with no caller, finish this walk. |
| `→ STOP` | End the whole walk and pause until instructed otherwise. |
| `→ go back to STAGE` | Resume at the named stage. |
| `(loop back to "question")` | Repeat from the explicitly named question. |

These additional forms appear in the full specification. The phase-meta overview needs only the tree, English conditions and arrows.

## Why use it for this bot?

The meta has to be understandable to the person directing the bot and to the developer implementing it. The tree puts phase changes, safety and available activities in one place, so both can discuss the same intended behavior. The implementation can then be examined against that visible model: which candidates are available, how they are compared, and what the bot actually does.

A clear tree makes those questions easier to ask. Tests and human observation establish whether the bot's answers match the intended play.

## Read next

Return to [D01: the meta and reactive utility](../../D01_2026-12-02-00-25_helper_ch01-goal-and-reactive-utility.md#2-the-meta-our-starting-model-of-play), or open the [complete FAB 1.1 specification](D142_fab-1-1-spec.md).

[Contents](../../D00_00_README.md)
