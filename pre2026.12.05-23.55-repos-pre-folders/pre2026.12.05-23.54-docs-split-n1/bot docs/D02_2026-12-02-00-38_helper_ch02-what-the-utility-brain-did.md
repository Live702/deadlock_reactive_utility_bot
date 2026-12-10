**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-00.38
**Updated:** 2026.12.03-17.01
**Purpose:** Explain how the reactive utility bot behaved in play, its promising behaviors and remaining gaps, and which historical runs are worth reviewing.
**Audience:** The attending developer evaluating or extending the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: in-review
RM.prov.author: n3 (Codex), revising the earlier n9 synthesis with the attending developer.
RM.prov.grounding: Attending developer’s qualitative play review in the 2026-12-03 conversation; earlier D02 synthesis; packaged D04–D06, D23 run register, D67 modular architecture record, D146 equations and D147 run findings. No new game test.
```


## Recap

Our **reactive utility brain** repeatedly compared available actions, such as farming a wave, fighting an enemy or retreating. Each choice received a score based on its expected benefit and costs. Movement and aim then carried out the selected action.

The attending developer intentionally narrowed the later test baseline to **6v6 Infernus: six bots per team, primary fire only, no item purchases and no ability use**. Earlier experiments used smaller or different setups.

# Reactive utility in play: strengths and gaps

The bot showed promising wave play, tower diving and some team fighting. Map-wide priorities, danger tuning and useful farming remained weak, while pathing problems and Valve’s own bot decisions limited the result.

## How the bot chose an action

The bot observed the game, built a list of relevant actions and compared their scores. As health, enemies and opportunities changed, it reconsidered what to do. Early scoring combined position, opportunity and health with costs for danger and changing actions. Later versions compared expected reward against travel and action time, including how many allies would share that reward.

For example, a nearby wave could become less attractive when several allies were already farming it. An unattended wave farther away could then be worth the journey. The [equation reference](.super/reference/D146_reactive-utility-equations.md) contains the implemented formulas, worked examples and tuning changes.

![The intended cycle from observation through scoring and execution](diagrams/reactive-utility-selection-cycle.svg)

## Strengths and promising behaviors

- **Playing with the wave.** A wave is the group of allied troopers advancing along a lane. Bots played alongside it and reset their position when it died, showing a recognizable response to the changing lane situation.
- **Emergent tower diving.** Bots sometimes committed to attacking an enemy beneath a defensive tower. These dives emerged during play and were an interesting behavior to investigate further.
- **Engaging a side camp.** Bots successfully drew the attention and attacks of a nearby neutral-enemy camp, although they did not successfully clear it.
- **Some team fighting.** Limited fighting alongside teammates was observed. This gave the work a starting point for coordinated combat, while sustained useful participation remained weak.

## Weaknesses and gaps

**Map-wide priorities were unreliable.** Bots sometimes failed to defend the base and wandered during teamfights. These were problems with choosing and committing to useful work at the scale of the match.

**The scoring weights still needed tuning.** A weight controls how strongly a consideration affects an action’s score. Bots sometimes stood under tower fire and absorbed damage—often called *facetanking*—rather than responding sensibly to the danger. The observed play showed that the balance between opportunity and risk still needed work.

**There was little, if any, useful farming.** Following a wave or engaging a camp did not consistently turn into collecting resources. The side-camp attempt illustrates the gap: starting the encounter worked, but finishing it did not.

## Pathing and control held back the result

A useful choice still needed dependable execution. **Pathing** finds and follows a route to a destination. Stalls, repeated holding and difficulty traversing the map could prevent a bot from carrying out its chosen activity.

Valve’s own bot machinery also remained involved in several configurations. Our code could choose a goal while Valve’s brain continued running its movement tasks and sometimes made fallback choices. Even with the AI settings disabled, those task sequences still ran. The two systems could interfere with one another.

This made decision quality and execution quality separate development problems. A bot that chose an unhelpful fight needed its priorities or scoring changed. A bot that chose a useful destination but could not reach it needed movement fixed. Both problems appeared in the work, and the movement and aim chapters describe those execution attempts.

## Runs and builds worth reviewing

A **run** is one recorded game experiment. The **game build** identifies Valve’s version; the **code revision** identifies our implementation. These examples provide useful starting points for reviewing the behavior and its development.

| Run | Game build | Code revision | Why review it? |
|---|---|---|---|
| **5** | 6868 | `b3db599` | The early hybrid combined our utility and movement with Valve’s aim. The attending developer described it as the first lifelike build. Start here for the early promising behavior. |
| **36** | 6868 | `615372d` | A useful comparison point: the attending developer later preferred its play to run 48. Our goals were carried out through Valve’s movement. |
| **48** | 6871 | — | The comparison exposed missed wave advances and jumping in place. Review alongside run 36 to examine the regression. |
| **105** | 6880 | `c65205a` | A live demonstration of the shared-value utility model using Valve execution. Useful for inspecting that scoring generation; the server stopped with an error before game end. |
| **133** | 6882 | `5512499` | A later complete 6v6 game with our aim and input composition, still using Valve’s path and task machinery. Useful for inspecting the more integrated system. |

The package retains source history, but not every early run’s logs or recording. The [runs-and-learnings reference](.super/reference/D147_runs-and-learnings.md) and [run register](.super/D23_2026-12-01-18-24_helper_run-register-detail.md) provide the broader lookup information.

## Sources

The play observations in this chapter reflect the attending developer’s qualitative review. Scoring descriptions and run configurations come from the retained code and project records. The [equation reference](.super/reference/D146_reactive-utility-equations.md) supplies calculation detail; the [movement](D04_2026-12-02-00-25_helper_ch04-homebrew-pathing-and-movement.md) and [aim](D06_2026-12-02-00-25_helper_ch06-homebrew-aim.md) chapters explain their implementations and results.

## Navigation

1. [Previous: The goal: FAB, the meta and reactive utility](D01_2026-12-02-00-25_helper_ch01-goal-and-reactive-utility.md)
2. [Contents](D00_00_README.md)
3. [Next: How our code reaches the game](D03_2026-12-02-00-30_helper_ch03-exposed-api-layer.md)
