**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-00.38
**Updated:** 2026.12.03-13.31
**Purpose:** Explain the reactive utility brain's implemented responsibilities, observed strengths and weaknesses, and material development learnings.
**Audience:** The receiving developer evaluating or extending the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: in-review
RM.prov.author: Original evidence synthesis by n9; revised for reader comprehension by Codex for n3.
RM.prov.grounding: Original n9 evidence synthesis; direct reading of 2026.11.26-18.13_research_utility-input-coverage-runs43-48.md and 2026.11.26-01.42_research_run6-combat-admission-diagnosis.md; packaged D03-D05, D23 run register and D67 modular architecture record; no new game measurement; run-48 human judgment from the unpackaged 2026.11.26-17.39_plan_modular-bot-implementation.md.
```


# What the reactive utility brain achieved

The reactive utility work produced a bot that could choose destinations and combat actions, combine those choices with movement and aim, and eventually participate in full games. An encouraging early qualitative result was a hybrid using Valve's aim that a team record says the user found lifelike. Later tests still showed passive lane play, missed opportunities and movement that could jump or stand still instead of progressing. The records do not establish a complete implementation of the intended meta or a generally stronger bot than Valve's.

**Reactive utility** means comparing available actions by how desirable they are in the current situation. The **meta** is the project's written model of intended play. The **decision layer** chooses an action, target or destination; the **execution layer** carries it out through movement, aiming and player inputs. A useful action must pass through both layers before it becomes useful play.

**Evidence basis.** This is a **SUPPORTED** synthesis of code, inherited measurements and project records. It does not add a new **TESTED** game result. **USER judged** identifies a human assessment; **UNKNOWN** identifies an unestablished outcome. The full intended-meta acceptance result remains **UNKNOWN**.

## What it was built to do

The design separated what the bot wanted from how it moved and shot. The utility could consider lane positions, enemies, structures and survival needs; movement and aim implementations translated its chosen intent into game behavior. Later development also attempted wider map and objective behavior. Early scores combined position, opportunity and health with penalties for danger and changing actions. Later scores compared expected reward per travel-and-action time, accounting for allies sharing the reward. This allowed a distant unattended wave to beat a nearby crowded one. The [equation reference](.super/reference/D146_reactive-utility-equations.md) retains the full calculations and tuning examples.

![Intended separation of perception, decision and execution](diagrams/intended-modular-architecture.svg)

The diagram describes the intended module responsibilities. Particular historical implementations still crossed those boundaries, as the findings below explain. [Full-size diagram](diagrams/intended-modular-architecture.svg).

**Table basis: SUPPORTED**, synthesized from the code and inherited run reports, with the human judgment identified separately.

| Responsibility | What the records establish | What remained weak or unestablished |
|---|---|---|
| Choose an activity and position | The implemented utility produced action scores, selected destinations and sent movement requests. | Some decisions repeatedly selected a position already held, producing little useful progress. |
| Engage enemies | Combat candidates and firing paths existed. A hybrid with Valve aim produced the early lifelike-play judgment. | The custom visibility checks sometimes excluded nearby enemies, so they never reached the comparison the bot needed to make. |
| Stay useful around the wave | Lane behavior and tower-pressure choices were implemented. | The user judged run 48 worse than run 36, citing missed wave advances and jumping in place (**USER judged**, recorded in the modular implementation plan, an unpackaged team planning note). |
| Respond to danger | Retreat and recovery behaviors were present. | Some bots stayed in retreat-and-heal after recovering health instead of returning to useful play. |
| Progress through a match | Five later 6v6 integration games ended normally. | Those games retained Valve path and scheduler machinery; completing a game did not demonstrate consistent traversal or useful hero damage on objectives. |
| Support investigation | Logs recorded final activity scores and reasons across a substantial comparison set. | The full inputs needed to reproduce those decisions were missing. |

These are different kinds of evidence. Code establishes an implemented mechanism; game observations establish a result in a particular configuration; a person's assessment establishes their judgment of the play they saw. The [runs-and-learnings reference](.super/reference/D147_runs-and-learnings.md) keeps the relevant configurations and source locations together.

## The development progression

Early experiments tested parts of the bot in smaller configurations. The later baseline was **6v6 Infernus, primary fire only, no item purchases and no ability use**. Earlier tests are not automatically evidence for that complete baseline.

The early hybrid combined our decisions and movement work with Valve's aim. Its lifelike-play judgment was encouraging, but later comparisons showed that changes could make the bot worse as well as better. A successor therefore needs the configuration that produced a result, not merely the newest commit.

**Native code** executes as machine instructions; in this historical path the native implementation came from Valve. The game's **AI switches** enable or disable parts of bot behavior. The November 28 integration placed more of the input composition under our code and reached several normal game endings. Its AI settings were disabled, yet Valve's task machinery still built and advanced paths. A **scheduler** is the component that runs those task sequences; it could still choose fallback movement after a failure. The disabled settings therefore did not establish that Valve's entire brain had stopped.

Later replica work was a different experiment: reconstructing Valve's decision logic and comparing the copy with the original. In **shadow mode**, the copy computed decisions while Valve played the game. In later **control mode**, our code sent selected goals to an active Valve brain. Those results must not be read as proof that the reactive utility system had become a complete independent bot.

## The material learnings

### Keep observation separate from execution

Changing the movement implementation sometimes changed the decisions themselves. The architecture review found that scoring branched on the selected implementation and that some observations were gathered inside movement or aim adapters. An **adapter** is the connecting code between the decision layer and a particular execution implementation.

The resulting design direction was to collect observations in perception, expose progress and capability through shared values, and let utility scoring use those values consistently. That would let a developer change movement without silently changing the policy being tested. The [modular architecture record](.super/user-records/D67_2026-11-26-17-35_user-thinking_modular-bot-architecture.md) documents the finding and intended separation; [D03](D03_2026-12-02-00-25_helper_ch03a-homebrew-pathing-and-movement.md) explains the movement arrangements.

### A good scorer cannot select a target it never receives

In the run-6 investigation, nearby enemy troopers appeared in raw game observations but were absent from the candidates admitted to the combat decision. A **candidate** is an action or target eligible for comparison. The problem was therefore upstream of simply choosing the highest score.

The record identified visibility checks and query limits as plausible causes, but did not establish one sufficient fix. The useful development distinction is to inspect whether a target was observed, admitted, scored and selected as separate stages. Tuning a weight alone would not explain a target that never entered the selection.

### Record the inputs needed to explain a decision

The runs 43–48 comparison recorded final activity scores, but no complete set of inputs for reproducing a decision. That allowed inspection of the final comparison while leaving uncertainty about how perception, target selection and parameter state produced it.

A decision record becomes much more useful when it includes the candidate set, observations and active parameters together with the selected action. A winning score alone is not enough to reconstruct the whole decision. The [equations page](.super/reference/D146_reactive-utility-equations.md) distinguishes worked calculations from recorded game evidence.

### Judge the behavior the project actually asked for

A narrow engineering result—such as removing a repeated hop or completing a test window—can be useful without establishing lifelike play. The intended result also requires sensible farming, fighting, wave play and game progression, assessed in the required configuration. The records contain no completed acceptance judgment covering that whole result.

The practical handover is therefore a set of working mechanisms, failed approaches, useful comparisons and unresolved behaviors. It gives a developer several grounded places to continue. The [runs-and-learnings page](.super/reference/D147_runs-and-learnings.md) identifies those starting points, while the movement and aim chapters explain what can be reused and what remains incomplete.

## Navigation

1. [Previous: From FAB meta to reactive utility](D01_2026-12-02-00-25_helper_ch01-goal-and-reactive-utility.md)
2. [Contents](D00_00_README.md)
3. [Next: Our own movement](D03_2026-12-02-00-25_helper_ch03a-homebrew-pathing-and-movement.md)
