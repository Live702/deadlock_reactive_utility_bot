**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-00.25
**Updated:** 2026.12.03-13.31
**Purpose:** Introduce FAB, display the project meta and its rationale, then explain its implementation as a reactive utility bot.
**Audience:** The receiving developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor)
RM.prov.grounding: FAB 1.1 specification; USER's user-thinking records of 2026-11-25 to 2026-11-28 (why-reactive-utility, developing-architecture-and-strategy, deadlock-meta via the phase meta FAB, modular-bot-architecture, ci-fab-meta-return, ci-option-b-homebrew-brain-mvp), the reactive-utility-architecture effort index, and the utility input coverage research of runs 43 to 48. Read by n4; not rechecked in game.
```

# The goal: from the FAB meta to a reactive utility bot

The goal is a Deadlock bot that plays like a believable person and follows the project's written model of good play. To understand the design, first learn how to read that model, then look at the model itself, then see how the bot turns it into decisions.

## 1. FAB: how to read the next section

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

If the route is safe, continue; otherwise reconsider. This small example illustrates the notation rather than adding a rule to the bot. The next section uses the same layout for the project's model of play.

The meta below first asks which phase the bot is in and where it is safe. It then lists the activities available in that situation. The activities under **ALWAYS**, the timed unlocks and the phase additions form a set of options to compare. Their printed order alone does not make the first activity the winner; explicit preferences, such as the wave default and Walker defense, inform the comparison.

The [FAB 1.1 specification](.super/reference/D142_fab-1-1-spec.md) is an optional language reference. The notation used in the flow below is explained here.

## 2. The meta: our starting model of play

The meta describes what the bot should consider during laning, roaming and ending. This is the compact tree from the [2026-11-27 phase-meta record](.super/user-records/D75_2026-11-27-14-42_user-thinking_deadlock-phase-meta-fab.md), reproduced here so the intended behavior can be read directly.

### Terms in the flow

A **lane** is a route through the map; a **wave** is a group of lane troopers. **Souls** are the resource used for purchases; denying souls prevents the opposing team from collecting them. A **camp** is a neutral-enemy group that can be killed for resources. **Ganking** means moving to help attack an enemy in another lane; **split pushing** means applying pressure on a different lane while attention is elsewhere.

The source's lane-defense sequence is **Guardian**, **Walker**, then **T3**, its shorthand for tier-three lane/base defenses. **Shrines** and the **Patron** are shared base objectives, with the Patron the final objective. **Mid Boss** is a neutral team objective, and the **Urn** is a carry-and-deliver objective. **Sinners** is a resource label preserved from the source whose exact object was not conclusively identified in that record.

```
Which phase am I in?
├─ two Walkers have fallen, or any T3 is at half health or lower → ENDING
├─ my lane is won or lost, the other lanes are roaming, or another Walker needs me → ROAMING
└─ otherwise → LANING

Where is safe?
├─ behind my wave, or near my teammates → SAFE
└─ near strong or unseen enemies → DANGEROUS

What do I do? (every moment: list my options, score them, do the best one)
├─ ALWAYS
│  ├─ get out of danger (low health, tower fire, Walker slam)
│  ├─ catch my wave if it is safe ← my default
│  ├─ take and deny souls
│  ├─ fight an enemy I can beat
│  ├─ hit the tower while my wave tanks it
│  └─ buy the next item, once my souls reach its cost (from 800)
├─ FROM 2 MINUTES
│  └─ take my side camp (the camp next to my lane)
├─ FROM 5 MINUTES
│  └─ take the rune
├─ ROAMING adds
│  ├─ catch other lanes' waves (still beats camps)
│  ├─ farm the other safe camps
│  ├─ take sinners, if my health is above what they would deal
│  ├─ defend a threatened Walker ← top priority
│  ├─ gank a lane
│  ├─ join useful fights
│  ├─ run the Urn
│  └─ split push
└─ ENDING adds
   ├─ mid boss
   ├─ push to the base, shrines and Patron
   └─ defend our base
```

### Why start with this model?

The model gives the bot a local rhythm during laning: stay useful around the wave, secure souls, find favorable fights and pressure the tower when the wave makes it safe. As the map opens up, it adds other lanes, team support and objectives. Base threats and opportunities then expand that set again. Farming, fighting and defending can compete within one decision process as the situation changes.

This is an opinionated starting point. It makes the desired behavior visible enough to discuss and test, while leaving the numerical tradeoffs to the utility model. Its phase thresholds, priorities and safety judgments need evaluation through observed play. The tree alone neither supplies scoring weights nor demonstrates that an implementation plays well.

### Refinements recorded with the tree

These times are elapsed **game-clock times within a match**. The later rulings open roaming options at 15 minutes, target a 40 percent roaming share at 17 minutes and call for map-wide selection by 23 minutes. These are intended behavioral milestones. Implementing agents translated timing requirements into code through candidate unlocks, weighting and other rules; the mechanism and outcome must be identified by version rather than inferred from the timer alone. Earlier implementations increased roaming scores over time or unlocked activities at a fixed time. A later progression instead promoted whole heroes into map-wide selection, widening their available options while leaving the shared comparison in place. The [equation reference](.super/reference/D146_reactive-utility-equations.md) retains the version-specific settings and calculations. Lane activities remain available during roaming: catching a wave or pushing a lane can be a map-wide choice rather than a return to the restricted laning posture.

The follow-ups also cover commitment to finishing an engaged camp, base defense, shrine and Patron attack order, and hazard avoidance. Those details and their evidence qualifications remain in the linked record. The compact tree above is its original overview; these later rulings belong to the model too. It records this project's intended play at that time and is a starting point for further development.

## 3. Reactive utility: turning the meta into decisions

Reactive utility compares the actions a bot could take now and updates that comparison as the game changes. An option is concrete: catch a particular wave, attack a particular enemy or defend a particular structure. Each option receives a score representing how desirable it is in the current situation. The bot chooses an option and keeps reconsidering as new information arrives.

For example, a wave may be the best available farm while the lane is safe. An approaching enemy can make that position dangerous; a threatened allied Walker can make rotating more valuable. A strong preference for farming remains a preference that can yield to the situation. This is the reason the project chose reactive utility ([the architectural rationale](.super/user-records/D61_2026-11-25-20-32_user-thinking_why-reactive-utility.md), SUPPORTED as a design requirement).

### Our strategy: one scoring model, a changing set of options

The project uses the meta to decide which actions and locations are available, and **one shared scoring model** to compare those candidates. LANING restricts that selection space to a local area and its permitted activities. ROAMING widens it. ENDING adds base objectives and defense while retaining earlier options. Distance, value and safety remain considerations throughout; the phase does not replace the scoring model with a separate behavior script.

The decision cycle has four parts:

1. **Observe.** Gather what a human player could know through team sight and public information: waves, enemies, allies, health and objectives.
2. **Build candidates.** Use the meta and the current situation to list relevant actions at specific locations or targets.
3. **Compare.** Score the candidates with the shared model, accounting for their value, travel and danger. The meta's stated preferences must be reflected in those comparisons.
4. **Act and reconsider.** Send the chosen intent to movement, aim and other execution modules. Revisit it as conditions change, while preserving enough state to continue useful work and avoid **oscillation**, repeated unnecessary switching between actions or positions.

![How candidates, scores, execution and new observations form the utility decision cycle](diagrams/reactive-utility-selection-cycle.svg)

The scoring changed during development. Early versions combined weighted estimates of position, health and opportunity with costs for danger, travel and switching actions. A later model compared activities using expected reward per time committed:

```
activity value = calibration × expected reward × expected share
                 / max(one second, travel time + action time)
```

The calibration puts values on a common scale. Expected share accounts for allies already collecting the same reward. Other enabled policies then adjust for health, danger and changing away from the current action. For example, an unattended distant wave can become more valuable than a nearby wave already shared with allies, while the nearby wave can still win when the bot has it to itself. These are the intended comparisons; the estimates and configuration determine the actual choice. The [equation reference](.super/reference/D146_reactive-utility-equations.md) preserves the full formulas, parameter values and worked calculations.

This separates the decision to go somewhere or engage a target from the machinery that moves and aims. It also makes the meta inspectable: a developer can ask whether an expected option was generated, why its score won or lost, and whether execution carried out the chosen action.

### What counts as success?

The later baseline was **6v6 Infernus: six bots on each team, primary fire only, no item purchases and no ability use**. It deliberately limited execution complexity so the team's attention could stay on convincing movement, aiming and decision-making. The meta includes broader desired behaviors such as buying; this restricted test baseline deliberately left them out. Earlier experiments used smaller or different configurations; they must be read as earlier tests rather than judged as though they all attempted this later baseline.

USER's acceptance bar for the full build was that the bot demonstrably follows the FAB meta, mixes farming and fighting with some jungle camps, plays with the wave through laning, and that the same bots end the game ([the acceptance record](.super/user-records/D69_2026-11-27-03-34_user-thinking_ci-fab-meta-return.md)). Custom buying and ability levelling were off that critical path. Lifelike play is judged by a person observing it; a mechanical check establishes only what it measures.

**Evidence labels for the development account below.** TESTED means counted from a named game run by a script the team ran. SUPPORTED means read in code or a record, decoded, offline tested, or taken from a team note and not recomputed here. UNKNOWN means no file establishes the claim. The model above describes intended behavior; the following sections distinguish it from the results actually recorded.

## 4. How the design was built

USER asked for architecture before polish: research the established approaches (utility AI, behaviour trees, state models), test them against the real environment (Deadworks C# plugins, what the server exposes, the frame budget, who owns input), write a reference architecture and implementation guide, break the meta into target behaviours, and prototype **broadly** across behaviour classes rather than perfect one script. The work lives in the `reactive-utility-architecture` effort, organised as research, environment, meta-breakdown, architecture, prototype and scenarios (SUPPORTED, effort index).

On 2026-11-26 USER, after watching runs 46 to 48, ruled the code must be modular. The shape (SUPPORTED, modular-bot-architecture):

1. **Perception** gathers everything the game exposes and everything movement and aim report back.
2. **The reactive utility** reads only perception, decides and issues commands. It must not care which backend executes them.
3. **Movement** and **aim** each own their glue to the utility, and each has swappable adapters: Valve's movement, our own movement, Valve's aim, our own aim.
4. The intended design versions modules and adapters separately, allowing backend changes to be investigated without rewriting the decision model. Game updates can also change perception and native object-layout bindings; the separation does not guarantee that every update affects only one adapter.

A material finding from the earlier tests was that decision scoring depended on which movement backend was active. That coupling made it difficult to tell whether a behavior changed because the decision improved or because execution changed. Separating perception, scoring and execution made those responsibilities independently inspectable and gave the movement and aim comparisons a clearer purpose.

![The intended separation of perception, decisions and execution adapters](diagrams/intended-modular-architecture.svg)

## 5. What the development established

The utility layer produced playable experiments and exposed useful scoring and execution problems. Some bots moved and fought convincingly enough to receive a positive human reaction; other configurations waited too long, missed wave advances or jumped in place. Those differences are important findings about specific configurations, rather than one overall pass or fail for every version.

The work also showed why decision evidence matters. Some early logs recorded final scores without enough of the perception and candidate inputs to replay how the bot reached them. That limits retrospective tuning: a score explains less when the developer cannot reconstruct which alternatives and observations produced it.

Later configurations completed full matches, but they still used native pathing and schedule machinery despite the disabled AI switch. A completed game therefore did not establish independent brain ownership or uniformly lifelike behavior. The [capability account](D02_2026-12-02-00-38_helper_ch02-what-the-utility-brain-did.md) and [runs-and-learnings reference](.super/reference/D147_runs-and-learnings.md) identify the useful starting points and the evidence behind each result.

## 6. What to take from this

1. The utility decision layer is the part we wrote and the part that carries the goal. The intended separation from movement and aim allows those backends to be swapped without changing the decision model; historical implementations did not consistently maintain it.
2. The meta tree and the one-formula rule are the contract. If you extend the bot, add options to the list and let the formula weigh them. Do not add scripts that fire at fixed times.
3. Ask for lifelike play to be judged by a person. Several of our self-made pass bars proved to be proxies.

## Navigation

1. [Contents](D00_00_README.md)
2. [Next: What the utility brain achieved before Valve code came in](D02_2026-12-02-00-38_helper_ch02-what-the-utility-brain-did.md)
