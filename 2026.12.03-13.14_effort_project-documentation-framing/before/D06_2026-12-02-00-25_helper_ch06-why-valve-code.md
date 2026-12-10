**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-00.25
**Updated:** 2026.12.03-12.14
**Purpose:** Explain why custom execution was set aside, distinguish decision-making from execution, and compare the integration approaches actually explored.
**Audience:** The receiving developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor); r3 tone-guide rewrite and Evidence column restored by n9
RM.prov.grounding: USER's rulings recorded in ci-fab-meta-return (2026-11-27), ci-option-b-homebrew-brain-mvp (2026-11-28), modular-bot-architecture (2026-11-26), the voice ruling relayed by n1 on 2026-12-01 at 23:10 and the USER rulings of 2026-11-30 recorded in the run ledger. Read by n4; details of the homebrew results belong to chapters 3 to 5.
```

# Why reuse Valve's execution code?

The project set out to build a reactive utility bot: one that scores the actions open to it now and changes its choice as the situation changes. Moving and aiming are needed to carry those choices out, and the team first tried to write both itself. That work got bots walking lanes and finishing complete matches, but it never produced play that looked right. **USER judged** the custom aim and movement tests fairly bad, and the team judged that finishing them ourselves would take too long (USER's voice ruling of 2026-12-01 23:10, relayed to the team). The decision to reuse Valve's working execution machinery, and keep developing the decision layer ourselves, follows from that judgment and from what the tests showed.

The two earlier accounts hold the detail: the [movement account](D03_2026-12-02-00-25_helper_ch03a-homebrew-pathing-and-movement.md) and the [aim account](D05_2026-12-02-00-25_helper_ch05-homebrew-aim.md). This page explains the reasoning and compares the four integration approaches the team actually tried.

**Evidence basis.** Labels follow the [Contents](D00_00_README.md) scheme: **TESTED** is a result counted from a game run by a team script, **SUPPORTED** rests on code, offline checks or retained reports not recomputed here, **UNKNOWN** is not settled by the records, and **USER judged** is a human observation. This page reports no new game test.

## Decision-making and execution are different jobs

A bot's **decision layer**, its brain in this package, chooses what to do: where to go, whom to attack, when to buy or use an ability. **Execution code** carries a choice out: finding and following a route, moving the character, turning the view and operating the weapon. A decision is only as good as the execution beneath it, which is why weak movement and aim made a sound decision layer look poor.

Valve ships both kinds of code. The plan was to reuse the execution and keep control of the decisions. That is harder than it sounds, because Valve's execution routines were written to run inside Valve's own autonomous brain. The difficulty is finding an entry point that works with the state it needs while the surrounding decision-making stays out of the way. The [diagram atlas](.super/reference/D144_diagrams.md) shows the intended separation next to the historical arrangements; a historical control build left Valve's live brain running, which is not the intended independent decision layer.

## What each approach taught us

A **native adapter** is our library loaded into the server process to expose selected compiled game routines as named calls. A **reconstruction** reimplements a routine in our own code from a reading of Valve's compiled behavior, so its equivalence has to be checked for the scope claimed. **Delegation** means our code sends a goal and Valve's movement machinery follows it. None of the terms means the full bot is complete.

| Approach | What our code owned | What it taught us | Evidence |
|---|---|---|---|
| Custom movement and aim | Route following, recovery and aim, with engine or Deadworks helpers underneath | Finishing a match was attainable, but believable and consistent execution was not. Our bots stood still for about half or more of eight-minute windows in runs 11 and 12, while Valve-controlled bots recorded none. Aim played five complete 6v6 matches (runs 109, 125, 127, 130, 133); its accuracy against Valve's was never measured. | Runs 11, 12: SUPPORTED (D04). Five matches: TESTED (D05). Aim accuracy and movement parity: UNKNOWN |
| Delegation to Valve's bot | Goals and the timing of requests; Valve's live bot carried them out | Delegation cut execution work and exposed how our goals interact with Valve's own choices: in run 170 Valve overwrote our Move about 47 ms after each MoveTo. Leaving Valve's choices live conflicted with the intended boundary between our brain and its execution. | Run 170: SUPPORTED. Control runs 162 to 183, last completed run 183 (front-drop check failed its bar): TESTED, in the [run ledger](D10_2026-12-01-18-24_helper_run-ledger.md) |
| Standalone native adapter | A C++ library binding selected routines in the running game | It called Valve's aim routine 402,889 times in run 184 without a fault, and the yaw pointed at our target within 0.01 degrees (90th percentile). Movement still depended on Valve's scheduler, and the AI switches being disabled did not show the brain update had stopped. | Run 184: SUPPORTED (team note, not recomputed) |
| Faithful C++ reconstruction | Copies of selected Valve calculations, checked against the originals | It gave a path to owning the execution state and calculations. Movement axes matched Valve's on 427,636 of 428,152 commands (99.88%) in run 187, axes only, and aim helpers agreed bit for bit on checked offline cases. It did not aim or move a team through a match. | Run 187 and offline aim checks: SUPPORTED |

The table shows a pattern. Each step reduced how much execution we had to invent, and each step also raised the question of how much of Valve's brain was still running underneath. The standalone adapter and the reconstruction narrowed that question without closing it, so their results establish progress and not a finished replacement.

## What the design needs to keep

The modular design keeps perception, decisions and execution apart. **Perception** is the information the bot may use about the game, and an **adapter** translates an intent into calls for one execution backend. With that separation a developer can swap an aim or movement backend without silently changing the decision model under test, which was the dependency the earlier utility work lacked ([D02](D02_2026-12-02-00-38_helper_ch02-what-the-utility-brain-did.md)).

The custom source stays useful as an experiment to inspect or extend. It is retained as work and evidence and is not a claim that another from-scratch controller would be quick to finish; the historical failures are relevant to deciding where to spend further effort. Run 5 (2026-11-26), which paired our decisions and movement with Valve's aim, is the first build USER judged lifelike (**USER judged**); no build using our own aim earned that judgment.

The reuse decision has two recorded rulings behind it: on 2026-11-28 USER directed a faithful replica of Valve's brain ([D79](.super/user-records/D79_2026-11-28-12-52_user-thinking_valve-brain-replica.md)), and on 2026-11-30 USER ruled that Valve's execution code is wanted while its autonomous brain is kept for benchmarking ([D52](.super/user-records/D52_2026-11-30-13-58_user-thinking_valve-code-yes-brain-benchmark-only.md)). For the mechanisms by which our code reaches the game, continue to [the exposed interfaces](D07_2026-12-02-00-30_helper_ch06-exposed-api-layer.md); the [handover state](D09_2026-12-01-18-24_helper_handover-state.md) separates the branches and unfinished work. [Runs and learnings](.super/reference/D147_runs-and-learnings.md) lists the significant configurations and outcomes.

## Navigation

1. [Previous: Our own aim](D05_2026-12-02-00-25_helper_ch05-homebrew-aim.md)
2. [Contents](D00_00_README.md)
3. [Next: The exposed interfaces](D07_2026-12-02-00-30_helper_ch06-exposed-api-layer.md)
