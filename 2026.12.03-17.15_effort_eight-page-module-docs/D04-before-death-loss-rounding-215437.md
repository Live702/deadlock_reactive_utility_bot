**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-17.15
**Updated:** 2026.12.03-21.51
**Purpose:** Explain perception, reactive utility and the meta within the eight-page module edition.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: chapter
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), consolidating the existing documentation under USER’s eight-page instruction
RM.prov.grounding: Existing project documentation, retained bot/code-r2 source and source history; attending developer’s play review; no new game run
```

## Recap

FAB uses English, indentation and arrows to express the intended flow. Deadworks supplies game observations and character-input access. The decision layer chooses an action; movement and aim execute it. The later baseline is 6v6 Infernus, primary fire only, without purchases or abilities.

**Evidence conventions.** TESTED identifies a measurement counted from a named game run by a team script. SUPPORTED identifies code, offline checks or retained reports. UNKNOWN identifies an unestablished result. The attending developer’s play observations are qualitative judgments. This edition reorganizes the existing evidence; it adds no game tests.

# Perception, reactive utility and the meta

**Perception** gathers the observations a decision can use. **Reactive utility** compares the available actions by how desirable they are now. The **meta** is the written model of intended play: which activities should be considered and what good play should look like.

## Perception module

The decision layer needs more than a list of objects. It needs to know which observations belong to the bot’s allowed view of the game, whether a target is visible, whether it is within range, and whether a shot can reach it.

The retained model distinguishes a raw diagnostic snapshot from a policy input. `WorldSnapshot` records broad server state for investigation. `PolicyFrame` carries the admitted observations used by the decision layer. An **admitted** observation has passed the checks required for that use; merely appearing in a server snapshot does not make an enemy available for targeting.

Diagnostics also recorded reactive utility calculations, candidate scores and the selected action. The captured detail varied by build and enabled settings.

[![Game observations feed perception and reactive utility; diagnostic logs capture server snapshots, utility calculations and scores, and execution results](diagrams/perception-inputs.svg)](diagrams/perception-inputs.svg)

The modular contracts also carry observations about the bot itself, public map geometry, range and route assessments, and movement, aim and combat outcomes. The shared `ObservationSnapshot` groups those messages; some historical code still used the legacy model alongside these contracts.

A **trace** is an engine query along a line through collision geometry. The extracted fire-ray service checks a shot in the current engine tick, caches an identical same-tick query and consumes an explicit query budget. When the budget is unavailable, it reports unknown rather than inventing a clear shot. The range service gives planning and aim the same distance predicate.

Some observation freshness remained incomplete. The retained health sample records when our code read the value, while the age of the engine’s producing sample remains unknown. The read timestamp and the producer’s update time describe different things.

These details mattered in play: nearby troopers could appear in raw observations but never become combat candidates. No scoring weight could select an enemy missing from that candidate list.

## The meta flow

The attending developer created the FAB flow below as an **ad hoc starting point for how the bot should move through a game**. It brings their initial model of useful play into one readable outline: recognize the match phase, assess where it is safe, and consider the activities that make sense in that situation. This project calls that model the **meta**.

Writing the model in FAB made it possible to discuss the intended behavior before translating it into candidate actions and utility scores. It gave implementation and play testing a shared starting point, with its priorities and assumptions available for refinement as the bot developed.

### Game terms in the flow

A **lane** is a route through the map; a **wave** is a group of lane troopers. **Souls** are the resource used for purchases; denying souls prevents the opposing team from collecting them. A **camp** is a neutral-enemy group that can be killed for resources. **Ganking** means engaging an enemy who is unaware of your presence or is not expecting your participation in the fight; **split pushing** means applying pressure on a different lane while attention is elsewhere.

The source's lane-defense sequence is **Guardian**, **Walker**, then **T3**, its shorthand for tier-three lane/base defenses. **Shrines** and the **Patron** are shared base objectives, with the Patron the final objective. **Mid Boss** is a neutral team objective, and the **Urn** is a carry-and-deliver objective. **Sinners** is a resource label preserved from the source whose exact object was not conclusively identified in that record.

Read the outline as three connected questions: which phase am I in, where is safe, and which actions should I consider now?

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

Later refinements broadened roaming as the match progressed, while keeping lane activities available. Several approaches were tried to implement that progression; the [equation reference](D04_perception_reactive_utility_and_meta.md#calculation-reference) records the timing rules and scoring changes.

Later refinements also addressed finishing an engaged camp, defending the base, attacking shrines before the Patron and avoiding hazards. The compact tree preserves the original overview; subsequent implementations attempted these refinements as well.

## Reactive utility: choosing an action

Reactive utility compares the actions a bot could take now and updates that comparison as the game changes. An option is concrete: catch a particular wave, attack a particular enemy or defend a particular structure. Each option receives a score representing how desirable it is in the current situation. The bot chooses an option and keeps reconsidering as new information arrives.

For example, a wave may be the best available farm while the lane is safe. An approaching enemy can make that position dangerous; a threatened allied Walker can make rotating more valuable. A strong preference for farming remains a preference that can yield to the situation. This is the reason the project chose reactive utility (the architectural rationale, SUPPORTED as a design requirement).

### Our strategy: one scoring model, a changing set of options

The project uses the meta to decide which actions and locations are available, and **one shared scoring model** to compare those candidates. LANING restricts that selection space to a local area and its permitted activities. ROAMING widens it. ENDING adds base objectives and defense while retaining earlier options. Distance, value and safety remain considerations throughout; the phase does not replace the scoring model with a separate behavior script.

The decision cycle has four parts:

1. **Observe.** Gather what a human player could know through team sight and public information: waves, enemies, allies, health and objectives.
2. **Build candidates.** Use the meta and the current situation to list relevant actions at specific locations or targets.
3. **Compare.** Score the candidates with the shared model, accounting for their value, travel and danger. The meta's stated preferences must be reflected in those comparisons.
4. **Act and reconsider.** Send the chosen intent to movement, aim and other execution modules. Revisit it as conditions change, while preserving enough state to continue useful work and avoid **oscillation**, repeated unnecessary switching between actions or positions.

[![How candidates, scores, execution and new observations form the utility decision cycle](diagrams/reactive-utility-selection-cycle.svg)](diagrams/reactive-utility-selection-cycle.svg)

The scoring changed during development. Early versions combined weighted estimates of position, health and opportunity with costs for danger, travel and switching actions. A later model compared activities using expected reward per time committed:

```
activity value = calibration × expected reward × expected share
                 / max(one second, travel time + action time)
```

The calibration puts values on a common scale. Expected share accounts for allies already collecting the same reward. Other enabled policies then adjust for health, danger and changing away from the current action. For example, an unattended distant wave can become more valuable than a nearby wave already shared with allies, while the nearby wave can still win when the bot has it to itself. These are the intended comparisons; the estimates and configuration determine the actual choice. The [equation reference](D04_perception_reactive_utility_and_meta.md#calculation-reference) preserves the full formulas, parameter values and worked calculations.

This separates the decision to go somewhere or engage a target from the machinery that moves and aims. It also makes the meta inspectable: a developer can ask whether an expected option was generated, why its score won or lost, and whether execution carried out the chosen action.



## Three worked decisions

The examples below use the implemented scoring functions and inputs from their retained source tests. They show how the comparisons produce useful choices in a game situation. The related play observations explain why those comparisons mattered. The numbers are controlled examples, rather than recovered decisions from a particular moment in a match.

Each example compares eligible actions, with other adjustments held equal. The larger final score wins. Displayed results are rounded; calculations use the unrounded values.

### 1. Stay with a wave when alone; rotate when it is crowded

**Situation.** Our wave is immediately available. An unattended wave in another lane is twenty seconds away. The route is assumed safe. Should the bot stay or rotate?

The implemented wave model estimates 200 souls and fifteen seconds to clear a wave. It multiplies the reward by the bot’s expected share, then divides by travel plus clear time:

```
wave value = 1.05 × 200 × share / (travel seconds + 15)
```

The factor 1.05 calibrates an unshared local wave to a score of 14. The code’s share table gives this bot a share of 1 when alone and 0.36 when two allies are already collecting that wave.

| Candidate | Substitution | Score |
|---|---|---:|
| Own wave, alone | `1.05 × 200 × 1 / (0 + 15)` | 14 |
| Own wave, two allies already there | `1.05 × 200 × 0.36 / (0 + 15)` | 5.04 |
| Other wave, unattended | `1.05 × 200 × 1 / (20 + 15)` | 6 |

**Decision.** Stay when alone: 14 beats 6. Rotate when two allies already cover the local wave: 6 beats 5.04.

**Why this is useful in play.** The same rule preserves the useful default of playing with the wave and allows the bot to collect otherwise unattended resources. The decision changes because the local wave is shared, without requiring a separate “always rotate” instruction. A dangerous route or different travel estimate can change that result.

**Connection to the project.** Playing with the wave and resetting when it died were promising observed behaviors. The sharing comparison addressed the separate problem of an own-wave preference that could dominate even when allies already covered it. `OneValueUnitTests.TravelCostsTimeNotALogPenalty` verifies both orderings. Resource collection remained weak in play, so the successful comparison still needed reliable execution and farming.

### 2. Farm instead of chasing a healthy enemy; fight when a finish is plausible

**Situation.** At five game minutes, our full-health bot and one full-health ally can attack one enemy. They each deal an estimated 52 health per second. Our bot has 1,000 health, expects 50 incoming damage per second and needs one second to reach the fight. The alternative is an immediately available wave shared with one ally.

The shared wave scores `1.05 × 200 × 0.54 / 15 = 7.56`. For the fight, the model combines the possible reward, the chance of finishing while the enemy remains in contact, incoming damage and death risk. Its contact estimate is three seconds. These estimates describe the implemented model, not measured probabilities of winning a real fight.

First consider the enemy at half health: 500 of an assumed maximum of 1,000. The two friendly health fractions sum to 2; the enemy’s is 0.5.

| Calculation step | Substitution | Result |
|---|---|---:|
| Modeled chance of winning | `2² / (2² + 0.5²)` | 0.941176 |
| Time needed to finish | `500 / (52 + 52)` | 4.807692 seconds |
| Gain before contact adjustment | `1.05 × 450 × 0.575 × 0.941176 / (1 + 4.807692)` | 44.028827 |
| Contact factor | `min(1, 3 / 4.807692)` | 0.624 |
| Incoming-health cost | `3 × min(1, (50 / 1,000) × 3)` | 0.45 |
| Modeled chance of dying | `min(1, 50 × 4.807692 / 1,000) × (1 − 0.941176)` | 0.014140 |
| Death cost in the shared score unit | `1.05 × 0.014140 × 666.666667 / (1 + 4.807692)` | 1.704324 |
| Final fight score | `44.028827 × 0.624 − 0.45 − 1.704324` | **25.320** |

At five minutes, the code’s estimated hero bounty is 450 souls, and its two-participant reward share is 0.575. Its modeled death loss is `450 + 16.25 × (200 / 15) = 666.666667` souls: the bot’s bounty plus missed farming during the estimated respawn. Those bounty, damage, contact and respawn estimates are part of the model and are exposed for tuning.

Repeating the calculation with only enemy health changed gives:

| Enemy health | Fight score | Shared-wave score | Decision |
|---|---:|---:|---|
| Full | −0.402 | 7.56 | Farm; the long fight has poor expected conversion. |
| Half | 25.320 | 7.56 | Fight; a finish is more plausible. |
| One-quarter | 77.760 | 7.56 | Prefer the stronger finishing opportunity. |

**Why this is useful in play.** Nearby enemies do not automatically displace farming. An increasingly finishable enemy becomes more valuable, while a long chase loses reward through the contact estimate.

**Connection to the project.** The run-120 development account reported poor kill conversion and missed fighting opportunities. The correction separated dying from merely losing a fight and accounted for the enemy leaving. `FightRealDeathTests.OrderingAgainstFarm` verifies the three orderings above. The retained evidence establishes that scoring behavior; it does not establish that these exact situations produced kills in a later match.

### 3. Continue useful work instead of taking a marginal detour

**Situation.** The current action scores 8. A new option scores 9.6, but reaching it requires a ninety-degree turn and a short detour. A second possible detour scores 20. Each detour has a three-second commitment estimate.

Changing direction consumes time. The implemented rule charges the challenger for the turn and for replanning:

```
switch time = 90 degrees / 150 degrees per second + 0.2 seconds
            = 0.8 seconds

adjusted challenger = raw score × 3 / (3 + 0.8)
```

| Candidate | Substitution | Final score |
|---|---|---:|
| Continue the current action | Incumbent is unchanged | 8 |
| Small detour | `9.6 × 3 / 3.8` | 7.579 |
| Valuable detour | `20 × 3 / 3.8` | 15.789 |

**Decision.** Ignore the small detour because 7.579 is below 8. Take the valuable detour because 15.789 remains above 8.

**Why this is useful in play.** The bot can finish useful work without being pulled away by every small score improvement. A substantially better opportunity still wins. Emergency exceptions remain available in the implementation.

**Connection to the project.** Repeated unnecessary switching is **oscillation**. The run-88 review described camp-and-wave oscillation, and the run-127 development account described brief trips that returned to the previous activity. `PricedSwitchCostTests.ChallengerValueIsDilutedByTheSwitchOverItsCommitment` checks this small-detour versus worthwhile-detour distinction. It verifies the comparison designed to address the observed behavior; a later match measurement of reduced detours is a separate check.

## Strengths and promising behaviors

- **Playing with the wave.** A wave is the group of allied troopers advancing along a lane. Bots played alongside it and reset their position when it died, showing a recognizable response to the changing lane situation.
- **Emergent tower diving.** Bots sometimes committed to attacking an enemy beneath a defensive tower. These dives emerged during play and were an interesting behavior to investigate further.
- **Engaging a side camp.** Bots successfully drew the attention and attacks of a nearby neutral-enemy camp, although they did not successfully clear it.
- **Some team fighting.** Limited fighting alongside teammates was observed. This gave the work a starting point for coordinated combat, while sustained useful participation remained weak.

## Weaknesses and gaps

**Map-wide priorities were unreliable.** Bots sometimes failed to defend the base and wandered during teamfights. These were problems with choosing and committing to useful work at the scale of the match.

**The scoring weights still needed tuning.** A weight controls how strongly a consideration affects an action’s score. Bots sometimes stood under tower fire and absorbed damage—often called *facetanking*—rather than responding sensibly to the danger. The observed play showed that the balance between opportunity and risk still needed work.

**There was little, if any, useful farming.** Following a wave or engaging a camp did not consistently turn into collecting resources. The side-camp attempt illustrates the gap: starting the encounter worked, but finishing it did not.

Pathing problems and interference from Valve’s own bot decisions held back the result. A poor choice and a failed attempt to execute a useful choice needed different fixes.

## Perception version map

The modular `Bot.Contracts`, `Bot.Perception` and `Bot.Utility` projects declare assembly version **0.1.0** in this source snapshot. The revisions below identify the actual code changes; enabled settings and the run configuration determine which path was exercised.

| Implementation | Source revision and files | What it supplies | Associated evidence |
|---|---|---|---|
| Legacy observation and admission | `FirstBot/Model/Perception.cs`, `PolicyPerception.cs`, `WorldSnapshot.cs` | Separates raw diagnostics, admitted entities and policy observations. | Early combat and decision-recording investigations. |
| Shared modular contracts | `76b03da`, `src/Contracts/Types.cs` | Typed observations, assessments, intents and outcomes. | Retained contract and host preparation. |
| Legacy sensing facade | `664e45f`, then `c0d61dd`; `FirstBot/Perception/Legacy/LegacyPerceptionFacade.cs` | Makes the old sensing and route contributions explicit during migration. | Retained implementation and modular review. |
| Synchronous fire-ray kernel | `37eb2b4`, `src/Perception/SynchronousFireRay.cs` | Same-tick shot query, cache, budget and unknown result. | Preparation reports offline ray tests; runtime neutrality remained a separate check. |
| Shared range assessment | `9efb8cf`, `src/Perception/PointRangeAssessment.cs` | One range predicate for planning and aim callers. | Retained range checks and preparation report. |
| Native-brain observation | `20d4228`, `f63fbbb`; `FirstBot/NativeFieldReader.cs`, `NativeBrainObserver.cs` | Seen-list and enemy-retention state for replica comparisons. | Later shadow/control diagnostics, distinct from player-visible policy perception. |

## Reactive utility version map

| Generation | Source revision or file | Main change | Result to inspect |
|---|---|---|---|
| Weighted utility | `UtilitySelector.cs`, `LeashActivityScoring.cs`, `RoamingPolicy.cs` | Combines position, opportunity and health with danger, travel and switching costs. | Early hybrid play and later missed opportunities. |
| Shared reward per time | `1475f80`, `159be63`; `OneValueUnitPolicy.cs` | Puts activities on a shared reward/time scale and accounts for allies sharing a wave. | Worked own-wave versus unattended-wave comparison; run 105 generation. |
| Destination danger | `DangerRealThreatPolicy.cs`, `OscillationGuard.cs`; `a0ab21c` | Evaluates danger at the proposed destination. | Repeated returns to unsafe positions. |
| Fight-value correction | `22f81d1`, `OneValueEngagements.cs` | Separates losing a fight from dying and discounts uncertain kill opportunities. | Run-120 account and worked fight comparisons. |
| Switching-cost correction | `1bbf3a7`, `PricedSwitchCost.cs` | Charges time for turning and replanning. | Run-127 account of short detours. |
| Escape eligibility correction | `abb04cb`, `EscapeValueRule.cs` | Keeps an existing escape action available for normal comparison. | Run-128 account of an option disappearing between decisions. |

## Run table

| Run | Game build | Code revision | Why review it? |
|---|---|---|---|
| **5** | 6868 | `b3db599` | The early hybrid combined our utility and movement with Valve’s aim. The attending developer described it as the first lifelike build. Start here for the early promising behavior. |
| **36** | 6868 | `615372d` | A useful comparison point: the attending developer later preferred its play to run 48. Our goals were carried out through Valve’s movement. |
| **48** | 6871 | — | The comparison exposed missed wave advances and jumping in place. Review alongside run 36 to examine the regression. |
| **105** | 6880 | `c65205a` | A live demonstration of the shared-value utility model using Valve execution. Useful for inspecting that scoring generation; the server stopped with an error before game end. |
| **133** | 6882 | `5512499` | A later complete 6v6 game with our aim and input composition, still using Valve’s path and task machinery. Useful for inspecting the more integrated system. |

| Additional investigation | What was observed | Development implication |
|---|---|---|
| 6 | Nearby troopers existed in raw observations but were absent from combat candidates. | Check admission and visibility before changing combat weights. |
| 43–48 | Final scores were recorded without every input needed to replay the decision. | Keep the candidate set, observations and active parameters with the chosen action. |
| 88 replay review | Camp approaches and returns, unsafe routes and unproductive choices. | Separate commitment, candidate eligibility, destination danger and execution ownership. |
| 120, 127 and 128 source accounts | Weak fight conversion, short detours and unstable escape eligibility. | Motivated the specific tuning changes in the version map. |

The table identifies configurations worth inspecting. The behavior observations above are the attending developer’s qualitative review across the experiments; early recordings are not all included in the package.

## Calculation reference

The following equations and tables preserve the implemented models and worked examples. They support detailed inspection of the scoring. A **pure function** computes from its supplied inputs without reading the live game. A **fixture** is a controlled test example with specified inputs. The worked arithmetic below is illustrative calculation, not a recovered live decision.

### 2. The original weighted scoring framework

The common scoring function in `UtilitySelector.cs` is:

```
S = b + sum[w_i × ln(clamp(q_i, epsilon_i, 1))]
      - sum[c_j × x_j] - switching_cost
```

| Symbol | Meaning |
|---|---|
| `S` | The candidate's utility score; larger wins. |
| `b` | A starting score, such as a target-class preference. |
| `q_i` | A desirability estimate between zero and one, such as how favorable a target is to finish. |
| `w_i` | The nonnegative weight of that desirability term. |
| `epsilon_i` | A small positive floor so a zero estimate does not require the logarithm of zero. |
| `x_j`, `c_j` | A physical or opportunity cost and its nonnegative weight. |
| `switching_cost` | A penalty applied when changing away from the incumbent. |

`clamp` limits a value to the specified range. `ln` is the natural logarithm. A desirability of one contributes zero; smaller values contribute increasingly negative amounts. Increasing a term's weight makes that shortfall matter more. Invalid inputs produce no score. Missing observations can use an explicitly configured **prior**, a developer-supplied estimate, and the result retains that estimated status.

#### Activity health and danger

`LeashActivityScoring.cs` combines position and opportunity with health-related terms:

```
S_activity = position + baseline + opportunity + retreat_bonus
             - over_budget_cost - threat_weight × expected_damage / current_health
             - switching_cost

retreat_bonus = retreat_weight × (1 - health_fraction)^retreat_exponent
```

The health fraction is current health divided by maximum health, limited to the range zero to one. The baseline is one for lane presence and zero for the other activity kinds. The retreat bonus applies to the retreat activity; the damage term applies to the other activities in this original path.

The aggressive and cautious profiles use retreat weights of 16 and 20 respectively, with an exponent of four. At half health, those bonuses are 1 and 1.25. At one-quarter health they grow to about 5 and 6.3. The curved response makes lost health increasingly important without making this particular term an unconditional retreat instruction. Other enabled safety policies can impose stronger conditions.

#### Position and target scores

The base position scorer uses:

```
P = - threat_weight × expected_damage
    + safety_weight × ln(max(safety_floor, friendly_support))
    + attraction - travel_weight × travel_distance
```

Friendly support estimates how much nearby friendly units or structures help that position. Attraction rewards useful locations such as the wave. Travel penalizes moving to the candidate point. The host adds structure danger, commitment and other enabled adjustments around this base formula.

A later position model estimates a short combat window:

```
active_time = max(0, horizon - travel_time)
outgoing = best damage to one visible, in-range target during active_time
incoming = estimated incoming damage rate × horizon
recovery_time = incoming / recovery_rate + retreat_time
lost_opportunity = our_damage_rate × min(horizon, recovery_time) × recovery_fraction
net_position_value = damage_score_weight × (outgoing - incoming - lost_opportunity)
```

In the retained profiles the horizon is three seconds. The model considers one gun shooting one target; it does not sum simultaneous damage to every enemy. Its recovery and threat rates are declared estimates. The host removes the original ordinary threat charge when this net model is active, avoiding the same incoming damage being charged twice.

The original target selector also uses the logarithmic scoring function. Its finishability estimate is:

```
finishability = 1 / [1 + max(0, target_health / shot_damage - 1) × health_curve_scale]
```

A target close to dying has a larger finishability estimate. Target-class preference, aggression, expected incoming damage, tower exposure, relative kill time and distance contribute separately. Later target policies replace some of this with shared kill value or explicit priority bands. There is no single target formula active in every historical configuration.

### 3. Why the shared value model was introduced

The original roaming equation was:

```
S_roam = basis × opportunity
         - 0.65 × ln(1 + travel_seconds)
         - 5 × risk - 3 × (1 - health_fraction)
```

Here `basis` is an activity's starting value, `opportunity` its estimated usefulness, and `risk` expected encounter damage divided by current health. The numbers are implementing-agent tuning choices, not measurements of what a human player should value. For example, the source assigns an other-lane wave a basis of 11 and Walker defense a basis of 16 before adjustments.

This could leave two activities on incompatible scales. In the retained unit fixture, an unattended other-lane wave twenty seconds away scored about 9 on the old equation. Own-wave value was anchored around 14, and the old comparison did not symmetrically account for how many allies were already farming that wave.

`OneValueUnitPolicy` instead starts from reward per time committed:

```
V = W × reward_souls × share / max(1 second, travel_seconds + action_seconds)
W = 14 × 15 / 200 = 1.05
```

**Souls** are the game's purchase currency. A structure can be assigned a soul-equivalent reward so its value can enter the same calculation. `share` is the retained code's expected per-hero fraction when allies already occupy the opportunity. `W` is a calibration factor that keeps the alone-at-own-wave reference at 14; it is not an additional game reward.

The wave model uses developer priors of 200 souls and fifteen seconds to clear it. A **prior** is an explicit estimate used where the live observation or decoded constant is incomplete. The source distinguishes these priors from values it attributes to game data.

The first worked decision above shows the wave-sharing calculation and its two outcomes.

The shared-value path replaces the old basis-and-log-travel part of the roaming score. It still has surrounding health and risk adjustments. A feature flag is a runtime switch that enables a particular code path. Those switches and additional policies determine which complete path a recorded run used.

#### Elapsed match time: score tuning and candidate unlocks were different mechanisms

The numbers **15:00, 17:00 and 23:00 are elapsed times within the match**. USER specified the desired roaming progression; implementing agents translated it into different mechanisms as the design changed. A phase or posture here means the set of activities a bot is permitted to consider.

The retained source establishes these distinctions (SUPPORTED):

| Implementation | Runtime switch | What time changes |
|---|---|---|
| Earlier tuning, `fb38a07` | `N5_ROAMING_TUNING=1` | Between 12 and 18 game minutes, some rotation starting values increase up to 1.5 times and an uncontested own-lane score loses up to 3. This is soft score tuning. |
| Separate unlock rule, also introduced at `fb38a07` | `N5_ROAMING_RULE6_UNLOCK=1` | From 15 game minutes, other-wave, gank, join-fight and split-push candidates unlock even while the phase label remains LANING. This is a fixed eligibility rule. |
| First 15/17/23 progression, `7bb686c` | `N5_ROAMING_PROGRESSION=1` | A schedule promotes heroes into map-wide selection toward the 17- and 23-minute targets. This first version also increased rotation values and added time-scaled bonuses. |
| Revised progression, `a84a92c` and the inspected package snapshot | `N5_ROAMING_PROGRESSION=1`, with the phase gate enabled | The target fraction begins rising from zero at 15 minutes, reaches 40 percent at 17 and all heroes at 23. Fixed promotion rules widen the candidate set. The earlier score ramps, lane-score discounts and consideration bonuses are disabled under this progression mode. |

The progression implements its target by promoting whole heroes, with quieter lanes first; it is not a timer that assigns a different weight to every action. Heroes already in roaming or ending count toward the target. For six registered heroes, the 40 percent target rounds up to three heroes in map-wide selection. The remaining utility comparison uses the shared scoring model.

The source definitions establish what each enabled path does. Which of these switches was active in every historical run is **UNKNOWN in this walkthrough**; inspect that run's configuration before assigning its behavior to a timer rule. The progression source and host integration are `RoamingProgressionPolicy.cs`, `RoamingTuningPolicy.cs`, `PhaseGatePolicy.cs`, `LeashingNativeController.Progression.cs`, `LeashingNativeController.PhaseGate.cs` and `LeashingNativeController.Roaming.cs`.

### 4. Danger must discriminate between destinations

The replay review of run 88 identified a case where applying the same danger penalty to every option did not make retreat win. Subtracting the same amount from two scores leaves their ordering unchanged. The useful question is how much danger each proposed action exposes the bot to.

The later real-threat policy prices the fraction of health expected to be lost over a horizon:

```
danger = threat_weight × min(1, incoming_damage_per_second × horizon / current_health)
```

For an unsafe lane stand it also applies at least the configured unknown-threat estimate. The source retains stronger responses for immediate emergencies. The danger at the proposed destination is used where available, so leaving an enemy's range does not automatically erase the cost of returning to the same dangerous point.

**Recorded failure and learning:** the run-93 source account describes repeated lane-to-retreat changes. Danger was assessed at the bot's current position: retreat made the danger disappear, lane won again, and the bot returned into the fire. Destination-based scoring addressed that feedback error. It is a change in what is being evaluated, not merely a larger retreat weight.

See the replay-review source for the earlier observed failures and the distinction between utility intent and movement delegated to Valve.

### 5. Fighting: reward, survival and the chance to finish

`OneValueEngagements` estimates a fight's value from its reward and costs. Its model of winning is:

```
p_win = U² / (U² + E²)
```

`U` is the sum of our side's health fractions and `E` the equivalent sum for the enemy side. Unknown enemy health counts as full health. This is a modeling assumption about comparative strength, not a measured win probability for Deadlock.

The original shared-unit fight calculation was:

```
gain = Value(hero_bounty × kill_share × p_win, travel, fight_time)
old_death_cost = Value((1 - p_win) × death_souls, travel, fight_time)
S_fight_old = gain - incoming_health_loss_cost - old_death_cost
```

`Value` is the shared reward-per-time function from section 3. `kill_share` is the retained per-participant bounty fraction. `death_souls` combines the bot's modeled kill bounty, the reward associated with its elimination, with the farm it would miss during a modeled respawn. The bounty and respawn ramps include developer estimates; they are not complete observations of the actual reward and respawn mechanics.

**Recorded failure:** the implementing agent's run-120 account reported very little kill conversion and strongly negative fight values. The old formula treated losing a fight as equivalent to dying, even when the projected damage would not kill the bot.

The correction in commit `22f81d1` models death risk and contact separately:

```
p_death = min(1, incoming_damage_rate × fight_time / own_health) × (1 - p_win)
p_stays = min(1, 3 seconds / fight_time)
S_fight_new = gain × p_stays - incoming_health_loss_cost
              - Value(p_death × death_souls, travel, fight_time)
```

The three-second contact window is a developer prior for how long an enemy hero stays available. It reduces the value of a long hypothetical kill that the enemy could leave. Fight time comes from visible enemy health and estimated allied damage in the host; the pure helper has an explicit fallback when that estimate is absent.

The second worked decision above expands the half-health calculation and compares it with the healthy and low-health cases from `FightRealDeathTests`.

In the game host, an enemy at or below the configured finish threshold can retain the stronger of the legacy and shared-value scores. Thus this helper's value is only one part of the final host decision.

### 6. Avoiding repeated changes of plan

**Oscillation** means repeatedly switching back and forth between choices without making useful progress. The run-88 replay showed camp-and-wave oscillation; later source accounts describe retreat and short detour versions of the same symptom.

The first guard added temporary commitment and return penalties. With `k` recent abandonments of a choice, its default return penalty is `2.5 × 2^(k-1)`, while a short dwell bonus favors continuing the incumbent. Emergency handling can bypass these terms. This suppresses some reversals, but an additive penalty can hide an incorrect underlying value model.

A later policy charges the challenger for the time lost turning and replanning:

```
switch_time = min(180 degrees, absolute_turn) / 150 degrees_per_second + 0.2 seconds
V_challenger_adjusted = V_challenger × C / (C + switch_time)
```

`C` is the challenger's modeled commitment, floored at one second. The host version uses travel to the proposed point as that commitment estimate. Negative values are left unchanged; otherwise diluting a negative value would accidentally make it more attractive. The policy leaves the incumbent unchanged and exempts specified emergency, base-defense and finishing cases.

The third worked decision above shows the turning-time calculation and its effect on small and valuable detours.

Candidate availability is another source of apparent instability. In run 128's source account, a rule removed an already-active escape option when its value fell to zero, allowing a negative-valued wave choice to win. The escape option returned on the next decision. `EscapeValueRule` was changed so that positive value is required to enter escape, while an incumbent escape remains available to be outscored normally. No weight can retain a choice that has been deleted before comparison.

### 7. What tuning changed, and what its evidence establishes

| Stage | Problem or observation | Implementing-agent change | Supported result |
|---|---|---|---|
| Run 88 replay review | A bot repeatedly moved toward a camp and back; other choices crossed unsafe or irrelevant areas | Separate commitment, eligible camp selection, destination danger and execution ownership | The attending developer observed the unwanted behavior; the linked review identifies distinct causes and requested fixes. |
| Destination-threat change | Leaving danger made the lane attractive again, causing repeated returns | Score danger where the candidate would put the bot | Code addresses that feedback mechanism; its comment reports the motivating run-93 failures. |
| Shared value, commits `1475f80` and `159be63` | Own and other-wave preferences used incompatible bases and sharing treatment | Compare expected reward per commitment time with symmetric sharing | Unit fixtures demonstrate that an unattended reachable wave can beat an oversubscribed own wave. |
| Real-threat policy, `a0ab21c` | Large or equally applied penalties could dominate without distinguishing useful alternatives | Use expected health loss over a defined horizon, while retaining emergency handling | The code gives a common interpretable danger term; this alone does not establish good match play. |
| Fight correction, `22f81d1` | Run-120 account reported missed fighting opportunities and poor kill conversion | Distinguish losing from dying; discount kills that require more contact than expected | Worked fixtures rank healthy fights below farming and damaged, finishable enemies above it under the stated inputs. |
| Switching correction, `1bbf3a7` | Run-127 account reported many brief detours that returned to the prior activity | Dilute challengers by turning and replanning time | Unit fixtures reject a small detour while preserving a substantially better opportunity. |
| Escape eligibility, `abb04cb` | Run-128 account reported escape disappearing and returning between decisions | Apply the positive-score entry rule only to a new escape choice | The retained rule preserves the incumbent for normal comparison; evidence of a particular subsequent match is separate. |

The useful progress was making comparisons explainable: reward has a shared time basis, danger refers to a location, death has a physical exposure estimate, and switching consumes time. The remaining task is to judge the whole behavior against the meta with the intended configuration. Mathematical ordering checks establish a narrow property; the incomplete historical decision inputs prevent a full replay of the earlier utility pipeline.



### Code lookup

| Subject | Source or history to inspect |
|---|---|
| Generic score and final maximum selection | `FirstBot/Decision/Selection/UtilitySelector.cs` |
| Activity health terms and original target scoring | `FirstBot/Decision/Activities/LeashActivityScoring.cs`; `LeashingActivities.cs`; `config/personas/leash-aggressive.json`; `leash-cautious.json` |
| Position value and recovery cost | `FirstBot/Decision/Positioning/PositionNetValue.cs`; `PositionalScorer.cs`; host `LeashingNativeController.cs` |
| Original roaming score and shared-value substitution | `src/Utility/RoamingPolicy.cs`; `git show 1475f80^:src/Utility/RoamingPolicy.cs` |
| Reward, sharing and fight model | `src/Utility/OneValueUnitPolicy.cs`; `OneValueEngagements.cs`; `TargetKillValue.cs` |
| Danger and repeated switching | `src/Utility/DangerRealThreatPolicy.cs`; `OscillationGuard.cs`; `PricedSwitchCost.cs`; `EscapeValueRule.cs` |
| Worked ordering examples | `tests/TargetChoice.Tests/OneValueUnitTests.cs`; `FightRealDeathTests.cs`; `PricedSwitchCostTests.cs` |
| Runtime context for tuning | Commit messages for `22f81d1`, `1bbf3a7`, `abb04cb`; retained replay-tuning review; [run table](D04_perception_reactive_utility_and_meta.md#run-table) |

## Navigation

1. [Previous: How our code reaches the game](D03_how_our_code_reaches_the_game.md)
2. [Contents](D00_00_README.md)
3. [Next: Aim controller: versions and results](D05_aim_controller.md)
