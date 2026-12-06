**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-17.15
**Updated:** 2026.12.03-21.47
**Purpose:** Explain appendix: reuse philosophy within the eight-page module edition.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: appendix
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), consolidating the existing documentation under USER’s eight-page instruction
RM.prov.grounding: Existing project documentation, retained bot/code-r2 source and source history; attending developer’s play review; no new game run
```

## Recap

The project’s goal is reactive utility behavior following the written meta. Custom aim and movement produced useful experiments but inconsistent play. A direct native call and a reconstruction are different ways of reusing Valve’s implementation.

**Evidence conventions.** TESTED identifies a measurement counted from a named game run by a team script. SUPPORTED identifies code, offline checks or retained reports. UNKNOWN identifies an unestablished result. The attending developer’s play observations are qualitative judgments. This edition reorganizes the existing evidence; it adds no game tests.

# Appendix: reuse philosophy

The project’s goal is a reactive utility bot following the written meta. Movement and aiming are necessary to carry its decisions out. Building custom controllers consumed substantial effort and still produced unreliable execution, so the primary path shifted toward Valve’s existing implementation and faithful reconstruction.

## Why reuse became the primary path

Custom movement could walk lanes but also stalled, held too long and struggled with traversal. Custom aim ran into visibility, state and input-delivery problems. The attending developer judged the overall results poor, while an early hybrid using Valve’s aim produced the first lifelike-play judgment.

Those outcomes made execution reuse a practical way to focus effort on the decision system. The custom code remains useful for inspection and experimentation, with its limitations recorded alongside it.

## What reuse means here

| Approach | What is reused | Responsibility in our code |
|---|---|---|
| Engine services | Route queries, collision traces and normal character/weapon simulation. | Choose the intent and interpret the results. |
| Direct native routine | Valve’s compiled calculation called through an adapter. | Supply valid context, control the allowed inputs and consume the result. |
| Faithful reconstruction | A calculation copied from the binary reading and checked against the original. | Own the calculation and its state, plus its integration and comparisons. |
| Delegating to the live bot | Valve’s decision and execution machinery together. | Send goals or requests while Valve continues making choices. |

The selected reconstruction direction puts the relevant state and calculations in our C++ code, then sends character inputs through the adapter. Valve’s originals serve as comparison references. This follows the distinction between faithfully reconstructing a known implementation and inventing another controller from scratch.

## The intended module boundary

[![Perception, decisions and execution adapters as separate responsibilities](diagrams/intended-modular-architecture.svg)](diagrams/intended-modular-architecture.svg)

Perception reports what is observed and what execution can currently do. Reactive utility compares the available actions. Movement and aim carry out the chosen intent and report progress or outcomes. This boundary allows an execution implementation to be investigated without silently changing the decision model.

## Source versions and current state

| Workstream | Retained source | Where it stands |
|---|---|---|
| Reactive utility, custom execution and contracts | `bot/code-r2`, legacy `FirstBot` paths and `src/Contracts`, `src/Perception`, `src/Utility` | Promising behaviors alongside substantial macro, farming, tuning and execution gaps. |
| Decision replica/control | Representative control revisions `40a1370` and `3f7f431` | Mixed ownership with Valve; exact decision equivalence unfinished. |
| Direct native adapter | `n1/native-bridge-3f7f431`, retained head `bb8d7f0`; run 184 at `e6db99f` | Original aim binding exercised; movement still used Valve tasks. |
| Aim reconstruction | `n1/aim-reconstruct`, `eac6877` | Selected offline comparisons completed; copied aim did not drive a team through a match. |
| Movement reconstruction | `n1/move-reconstruct`, retained head `ab79a34`; run 187 at `6b57a8a` | Copied axes observed against Valve, with mismatches and other command fields still to resolve. |

A branch head may include work added after the cited run. Use the run’s code revision when reproducing its configuration, and the branch’s later revisions when inspecting the subsequent candidate work.

## Continuing from the useful pieces

Start with the behavior or module being investigated. Its version map locates the source, and its run table identifies an informative configuration. A calculation comparison needs matched inputs and state; a play-quality comparison needs the intended heroes, controls and workload. Keep those two questions separate when assessing progress.

The overall bot remains unfinished. The retained code and observations make the useful pieces, failed approaches and next uncertainties available to the attending developer without restarting the earlier investigations from nothing.

## Hooks

Copy a prompt into your LLM with this bundle available to it. Each one hooks a runbook in the `.super` folder, and pasting it authorizes what that runbook lists; the stop points are described on [D01](D01_overview.md#ask-your-llm-to-get-started).

**Apply the reuse rule to a change**

```text
Follow the runbook 2026.12.03-21.30_program_change-a-module.md in the .super folder of these docs. I want to change [module]. Before writing new code, check D03 and the code map for an existing interface or Valve routine that already does it, and tell me what you found.
```

**See reuse working**

```text
Follow the runbook 2026.12.03-21.30_program_reproduce-a-historical-run.md in the .super folder of these docs. Use run 187, which observes Valve's own bots, and show how it reuses Valve's behavior instead of rewriting it.
```

**Check reuse against a new build**

```text
Follow the runbook 2026.12.03-21.30_program_port-to-a-new-game-build.md in the .super folder of these docs. Tell me which parts of the bot reuse Valve's code by address or layout and would break on a new build.
```

## Navigation

1. [Previous: Movement controller: versions and results](D06_movement_controller.md)
2. [Contents](D00_00_README.md)
3. [Next: Appendix: decompilation](A2_decompilation.md)
