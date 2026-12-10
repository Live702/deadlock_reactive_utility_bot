**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-00.25
**Updated:** 2026.12.03-17.01
**Purpose:** Explain why custom execution was set aside, distinguish decision-making from execution, and compare the integration approaches actually explored.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor)
RM.prov.grounding: USER's rulings recorded in ci-fab-meta-return (2026-11-27), ci-option-b-homebrew-brain-mvp (2026-11-28), modular-bot-architecture (2026-11-26), the voice ruling relayed by n1 on 2026-12-01 at 23:10 and the USER rulings of 2026-11-30 recorded in the run ledger. Read by n4; details of the homebrew results belong to chapters 3 to 5.
```

## Recap

The project was trying to build a reactive utility bot: a bot that compares the actions available now and changes its choice as the situation changes. Movement and aiming are necessary to carry those decisions out, but developing them independently consumed substantial effort without producing consistently convincing play.

The custom movement could walk lanes and later participate in completed matches, yet still held position too long, jumped in place and struggled with traversal. The custom aim had problems that made its results difficult to rely on. **USER judged** the custom aim and movement results fairly bad. Those findings explain the decision to reuse working execution machinery while continuing to develop the decision layer. The [movement account](D04_2026-12-02-00-25_helper_ch04-homebrew-pathing-and-movement.md) and [aim account](D06_2026-12-02-00-25_helper_ch06-homebrew-aim.md) describe the separate attempts and their results.

A bot's **decision layer**, called its brain here, chooses what to do: where to go, whom to attack and when to buy or use an ability. **Execution code** carries out an intent: finding and following a route, moving the character, turning its view or operating its weapon.

A **native adapter** is our library loaded into the server process to expose selected compiled game functions through named calls. A **reconstruction** implements a function in our own code from a reading of Valve's compiled behavior. Its equivalence must be checked for the claimed scope. Neither term implies that the full bot is complete.

The reuse decision follow the project's modular architecture requirement and the recorded decision to set aside custom aim and movement as the primary route. They are supported by the retained code, run records and user judgments; this chapter reports no new game test. [Runs and learnings](.super/reference/D147_runs-and-learnings.md) supplies the significant configurations and outcomes.

**Evidence scope: SUPPORTED** by retained code readings and run reports. The linked run references identify the original measured results and their conditions.

# Why reuse Valve's execution code?

## Decision-making and execution are different responsibilities

Valve supplies both kinds of code. The aim was to reuse useful execution while retaining control of decisions. Reusing Valve's code does not require accepting every behavior of Valve's autonomous bot. The difficulty is finding an execution entry point that can run with the state it needs while avoiding unwanted decision-making around it.

Perception supplies observations to our decision layer; that layer chooses an intent; an execution adapter carries it out through movement and aim. Historical control builds also left Valve's own decision layer active, so both systems could affect behavior. The [diagram atlas](.super/reference/D144_diagrams.md) collects the architecture figures already shown beside the chapter explanations.

## The approaches that were tried

| Approach | What our code owned | What it taught us | Evidence |
|---|---|---|---|
| Custom movement and aim | Substantial parts of route following, recovery and aim, with engine or Deadworks helpers underneath | Completing a match was attainable, but believable and consistent execution remained weak. The available comparisons did not establish parity with Valve's execution. | SUPPORTED by retained code and reports |
| Delegation to Valve's bot | Goals and request timing; Valve's live bot carried them out | It reduced execution work and exposed interactions between our goals and Valve's own choices. Leaving those choices active conflicted with the intended control boundary. | SUPPORTED by retained code and reports |
| Standalone native adapter | A C++ library binding selected routines in the running game | It demonstrated calls into Valve's aim routine, but the movement route still depended on Valve's scheduling machinery. | SUPPORTED by retained code and reports |
| Faithful C++ reconstruction | Copies of selected Valve calculations, checked against the originals | It provided a path to owning the execution state and calculations. Offline agreement and partial in-game checks established progress, not a finished whole-brain replacement. | SUPPORTED by retained code and reports |

## What the design needs to preserve

The modular design keeps perception, decisions and execution separate. **Perception** is the information the bot can use about the game; an **adapter** translates an intent into calls for a particular execution backend. Changing an aim or movement adapter should leave the decision model understandable and independently testable.

The custom source remains useful to an attending developer as an experiment to inspect or extend. Its place in the package preserves the work and evidence; it is not a claim that another from-scratch controller will be quick to finish. The historical failures remain relevant when choosing where to spend further effort.

For the integration mechanisms and their limits, continue to [the exposed interfaces](D03_2026-12-02-00-30_helper_ch03-exposed-api-layer.md). The [handover state](D09_2026-12-01-18-24_helper_handover-state.md) distinguishes the branches and unfinished work.

## Navigation

1. [Previous: Aim: the different implementations and their results](D06_2026-12-02-00-25_helper_ch06-homebrew-aim.md)
2. [Contents](D00_00_README.md)
3. [Next: What reverse engineering gave us](D08_2026-12-02-00-25_helper_ch08-what-the-decompilation-gave-us.md)
