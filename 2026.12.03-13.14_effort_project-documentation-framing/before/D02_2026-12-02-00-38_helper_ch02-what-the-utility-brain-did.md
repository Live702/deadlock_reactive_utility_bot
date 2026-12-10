**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-00.38
**Updated:** 2026.12.03-12.30
**Purpose:** Explain the reactive utility brain's implemented responsibilities, observed strengths and weaknesses, and material development learnings.
**Audience:** The receiving developer evaluating or extending the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: in-review
RM.prov.author: Original evidence synthesis by n9; revised for reader comprehension by Codex for n3; r3 tone-guide rewrite by n9.
RM.prov.grounding: Original n9 evidence synthesis; direct reading of 2026.11.26-18.13_research_utility-input-coverage-runs43-48.md and 2026.11.26-01.42_research_run6-combat-admission-diagnosis.md; packaged D03-D05, D23 run register and D67 modular architecture record; no new game measurement; run-48 human judgment from the unpackaged 2026.11.26-17.39_plan_modular-bot-implementation.md.
```


# What the reactive utility brain achieved

The reactive utility brain chose lane positions, targets and combat actions, and it drove bots through complete six-versus-six games once it was combined with movement and aim code. It did not reach the project's acceptance bar. An early hybrid that paired our decisions with Valve's aim was judged lifelike by USER, but later builds showed passive lane play, missed wave advances and movement that jumped in place or stood still. Nothing in the records shows a complete implementation of the intended meta, or a bot that plays better than Valve's.

Four terms carry the chapter. **Reactive utility** means scoring the available actions by how desirable each is in the current situation and acting on the best. The **meta** is the project's written model of intended play. The **decision layer** chooses an action, target or destination; the **execution layer** carries it out through movement, aiming and player inputs. A good choice only becomes good play if both layers work.

**Evidence basis.** The chapter is a **SUPPORTED** synthesis of code, retained reports and project records. Where a figure below was counted from game logs by a team script it is marked **TESTED**, and the chapter did not recompute it. **USER judged** marks a human assessment; **UNKNOWN** marks an outcome the records do not settle. Whether the bot met the full intended-meta acceptance bar is **UNKNOWN**.

## What it was built to do

The design kept what the bot wanted separate from how it moved and shot. The utility scored lane positions, enemies, structures and survival needs, and the movement and aim implementations turned its chosen intent into game behavior. Later work added wider map and objective behavior. [D01](D01_2026-12-02-00-25_helper_ch01-goal-and-reactive-utility.md) explains the intended model, and the [equations walkthrough](.super/reference/D146_reactive-utility-equations.md) shows the scoring versions with worked examples.

![Intended separation of perception, decision and execution](diagrams/intended-modular-architecture.svg)

The diagram shows the intended responsibilities. Historical builds crossed those boundaries in places, and the learnings below explain where. [Open the diagram](diagrams/intended-modular-architecture.svg) or browse the [diagram atlas](.super/reference/D144_diagrams.md).

## Where it got to

The table sets each responsibility against what the records establish and what stayed weak. The paragraph after it explains how to read the three kinds of evidence in it.

| Responsibility | What the records establish | What remained weak or unestablished | Evidence |
|---|---|---|---|
| Choose an activity and position | The utility produced action scores, selected destinations and sent movement requests. | Some decisions repeatedly selected the position the bot already held, so nothing useful happened. | SUPPORTED |
| Engage enemies | Combat candidates and firing paths existed; a hybrid using Valve's aim earned an early lifelike-play judgment (run 5, 2026-11-26). | The line-of-sight admission step sometimes left nearby enemies out of the comparison, so they were never scored (run-6 diagnosis; exact cause not established). | USER judged (run 5); TESTED (run-6 counts); cause UNKNOWN |
| Stay useful around the wave | Lane behavior and tower-pressure choices were implemented. | USER judged run 48 worse than run 36, citing missed wave advances and jumping in place. The source is a modular-implementation planning note not packaged here. | USER judged |
| Respond to danger | Retreat and recovery behaviors were present. | Some bots stayed in retreat-and-heal after recovering health instead of returning to play ([D03](D03_2026-12-02-00-25_helper_ch03a-homebrew-pathing-and-movement.md)). | SUPPORTED |
| Progress through a match | Five 6v6 integration games ended normally (runs 109, 125, 127, 130 and 133, 2026-11-28). | Those games kept Valve's path and scheduler machinery, so finishing a game did not show consistent traversal or useful hero damage on objectives. | TESTED (run register) |
| Support investigation | Logs recorded each decision's final activity scores and reasons across a large comparison set. | The inputs needed to reproduce a decision were not recorded (next section). | TESTED |

Code shows that a mechanism exists; a game log shows what happened in one configuration; a person's judgment shows what they thought of the play they watched. The [runs-and-learnings reference](.super/reference/D147_runs-and-learnings.md) keeps the configurations and source locations together.

## What the runs 43 to 48 logs recorded

The utility comparison runs of 2026-11-26 were numbered as one chain on build 6871. Their logs were later measured for how much of each decision's input they preserved. The table gives the runs; the paragraph after it gives the finding.

| Run | Candidate | Commit | Decisions logged | Trace rows lost |
|---|---|---|---:|---:|
| 43 | Bake-off candidate (a), run 36's code | 615372d | 14,124 | 1,363 |
| 44 | Candidate (b), plus the retreat fix | ec55d3c | 14,165 | 54 |
| 45 | Candidate (c), plus the less-cautious fix | 891a430 | 13,888 | 9,066 |
| 46 | Candidate (e), plus the tower push | d4a8a6c | 14,162 | 134 |
| 47 | The run-5.5 build | 824f8ac | 13,995 | 8 |
| 48 | Run 36's code; Amber on our walking and aggressive, Sapphire on Valve's walking and cautious | 60e202b | 14,167 | 0 |

**Table basis: SUPPORTED** for the run-to-candidate map (n1's naming map and the manifest commits); **TESTED** for the counts, from n5's measurement script on the run logs, not recomputed here. Run 47 shows zero in several coverage rows where the other runs have data; the measurement report calls that a recording limit, not a statement that the data did not exist.

Altogether the logs hold about 84,500 completed decisions. Each decision's three final activity scores, with their validity and reasons, survive at essentially every logged decision, which makes an after-the-fact check of the final scoring step possible. The inputs that produced those scores do not survive. No decision has a complete input record; the bot's own position was recorded at the same tick for roughly a third of decisions (under 5% in run 47) and its own health for about 2% (under 5% in run 47). The full target list, positional-scorer inputs, route state, hold history and live parameter state are absent in every run. Runs 43 to 47 also lost trace rows, so their percentages hold only for the rows that survived; run 48 lost none. Matching the recorded scores is therefore not proof that perception, target choice or positioning would recompute them. Souls, buying, abilities and camps are not inputs to this decision path.

## The development progression

Early experiments tested parts of the bot in small configurations, and the later baseline was **6v6 Infernus, primary fire only, no item purchases and no ability use**. Earlier tests are not evidence for that baseline.

The first hybrid combined our decisions and movement with Valve's aim and drew an encouraging judgment, yet later comparisons showed that changes could make the bot worse as well as better. A successor therefore needs the configuration that produced a result, not just the newest commit.

The 2026-11-28 integration put more of the input composition under our code and reached several normal game endings. Its AI settings were disabled, but Valve's scheduler, the component that runs sequences of tasks such as building and following a path, still advanced paths and could choose a fallback movement after a failure. Disabling the settings therefore did not show that Valve's brain had stopped.

Replica work was a different experiment: reconstructing Valve's decision logic and comparing it with the original. In **shadow mode** our copy computed decisions while Valve played; in **control mode** our code sent selected goals to a live Valve brain. Neither result shows that the reactive utility system had become a complete independent bot.

## The material learnings

### Observation and execution depended on each other

Changing the movement implementation sometimes changed the decisions. The architecture review found that scoring branched on the selected movement implementation and that some observations were gathered inside movement or aim adapters, the connecting code between the decision layer and an execution backend. Switching movement therefore also switched policy, and a test could not tell which change caused a difference.

The design direction was to gather observations in perception, expose progress and capability as shared values, and let scoring use them the same way for every backend. That lets a developer change movement without silently changing the policy under test. The [modular architecture record](.super/user-records/D67_2026-11-26-17-35_user-thinking_modular-bot-architecture.md) documents the finding, and [D03](D03_2026-12-02-00-25_helper_ch03a-homebrew-pathing-and-movement.md) explains the movement arrangements.

### A good scorer cannot choose a target it never receives

In the run-6 investigation, nearby enemy troopers (the nearest 163 and 483 units away in the two logs) appeared in raw game observations but not among the candidates admitted to the combat decision. A **candidate** is an action or target eligible for comparison. The failure was therefore upstream of choosing the highest score: the enemy never reached the comparison.

The record named visibility checks and query limits as plausible causes and did not establish one sufficient fix. The useful practice is to inspect whether a target was observed, admitted, scored and selected as four separate stages; tuning a weight cannot explain a target that never entered the selection. **SUPPORTED**, with the run-6 counts **TESTED**.

### A decision record needs its inputs

Runs 43 to 48 recorded final scores without the inputs behind them, so a reader could inspect the outcome of a decision but not how perception, target selection and parameter state produced it. A decision record is far more useful when it carries the candidate set, the observations and the active parameters beside the selected action. The [equations page](.super/reference/D146_reactive-utility-equations.md) separates worked calculations from recorded game evidence.

### Judge the behavior the project asked for

Removing a repeated hop or completing a test window is a useful engineering result that does not by itself show lifelike play. The intended result also needs sensible farming, fighting, wave play and game progression in the required configuration, and the records hold no completed acceptance judgment for that whole result (**UNKNOWN**).

The practical handover is working mechanisms, failed approaches, useful comparisons and unresolved behavior, which gives a developer several grounded places to continue. The [runs-and-learnings page](.super/reference/D147_runs-and-learnings.md) lists those starting points, and the movement and aim chapters explain what can be reused and what remains incomplete.

## Navigation

1. [Previous: From FAB meta to reactive utility](D01_2026-12-02-00-25_helper_ch01-goal-and-reactive-utility.md)
2. [Contents](D00_00_README.md)
3. [Next: Our own movement](D03_2026-12-02-00-25_helper_ch03a-homebrew-pathing-and-movement.md)
