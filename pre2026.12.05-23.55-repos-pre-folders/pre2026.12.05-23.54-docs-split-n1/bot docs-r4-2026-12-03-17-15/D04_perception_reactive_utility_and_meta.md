**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-17.15
**Updated:** 2026.12.03-22.01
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

<span id="fig-5"></span>

**fig.5 — Perception and diagnostic inputs**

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

<span id="fig-6"></span>

**fig.6 — The developer’s starting meta flow**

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

Later refinements broadened roaming as the match progressed, while keeping lane activities available. Several approaches were tried to implement that progression; the equations below explain the timing rules and scoring changes.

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

<span id="fig-7"></span>

**fig.7 — The reactive utility decision cycle**

[![How candidates, scores, execution and new observations form the utility decision cycle](diagrams/reactive-utility-selection-cycle.svg)](diagrams/reactive-utility-selection-cycle.svg)

The scoring changed during development. Early versions combined weighted estimates of position, health and opportunity with costs for danger, travel and switching actions. A later model compared activities using expected reward per time committed:

```
activity value = calibration × expected reward × expected share
                 / max(one second, travel time + action time)
```

The calibration puts values on a common scale. Expected share accounts for allies already collecting the same reward. Other enabled policies then adjust for health, danger and changing away from the current action. For example, an unattended distant wave can become more valuable than a nearby wave already shared with allies, while the nearby wave can still win when the bot has it to itself. These are the intended comparisons; the estimates and configuration determine the actual choice. The worked decisions and equation explanations below show how those comparisons are calculated.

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
| Death cost in the shared score unit | `1.05 × 0.014140 × 666.67 / (1 + 4.807692)` | 1.704324 |
| Final fight score | `44.028827 × 0.624 − 0.45 − 1.704324` | **25.320** |

At five minutes, the code’s estimated hero bounty is 450 souls, and its two-participant reward share is 0.575. Its modeled death loss is `450 + 16.25 × (200 / 15) = 666.67` souls: the bot’s bounty plus missed farming during the estimated respawn. Those bounty, damage, contact and respawn estimates are part of the model and are exposed for tuning.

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

<span id="calculation-reference" aria-hidden="true"></span>

## How the utility equations work

The three examples ask a practical question: **which useful job is worth doing next?** The equations below break that judgment into smaller questions. Each starts with the idea in ordinary language, then shows how the code expresses it.

These are the scoring families used by the implementations described on this page. The earlier weighted model and the later reward-per-time model are successive versions. Their supporting rules changed too; the version map below connects those changes to the source.

### How do we compare different reasons for choosing an action?

The early model starts an action with a score, then adjusts it for the things that make it attractive or costly. A **weight** controls how strongly one consideration affects that score.

```
score = starting value + weighted desirability terms
        − weighted costs − cost of changing actions
```

Some desirability terms use a number between zero and one. One means the consideration is fully satisfied; lower numbers mean it is less favorable. The code turns that number into a penalty:

```
desirability term = weight × ln(clamp(desirability, floor, 1))
cost term = cost weight × cost amount
```

`clamp` keeps the input within the stated bounds. The small positive floor keeps zero out of `ln`, the natural logarithm. In this use, `ln` makes a small shortfall inexpensive and a very poor fit increasingly costly. A desirability of one contributes zero penalty. With a weight of two, a desirability of one-half contributes about −1.39.

The bot adds the terms and compares the resulting scores. Where an observation is missing, some policies use a **prior**: an explicitly supplied estimate. The estimate remains identifiable in the recorded result.

### When should low health make retreat more attractive?

The activity model combines the value of being somewhere with the opportunity available there. It subtracts danger, excessive travel and changing-plan costs. Retreat receives a bonus that grows as health falls:

```
activity score = position value + activity baseline + opportunity + retreat bonus
                 − over-budget cost − danger cost − switching cost

retreat bonus = retreat weight × (1 − current health / maximum health)^4
```

The power of four makes the response gentle at high health and much stronger near death. With the aggressive profile’s retreat weight of 16, half health gives a bonus of 1; one-quarter health gives about 5. The cautious profile uses a weight of 20.

In this earlier model, ordinary activities pay `threat weight × expected damage / current health`; retreat receives the health bonus instead. Lane presence starts with a baseline of one; other activities start at zero. The over-budget cost charges for exceeding an activity’s travel budget. These terms shape the comparison alongside the other enabled policies, including emergency responses.

### Which position lets us do useful work safely?

The first position model rewards friendly support and attraction to useful places, such as a wave. It charges for expected damage and travel:

```
position score = attraction
                 + safety weight × ln(max(support floor, friendly support))
                 − threat weight × expected damage
                 − travel weight × travel distance
```

The support floor supplies a minimum positive value for the logarithm. More support improves this part of the score, with diminishing returns. A nearby useful position can beat a distant one, while an exposed position loses value through its expected damage.

A later model asks a more concrete question: **over the next few seconds, how much can we do here, and what will it cost us?** It estimates a three-second window:

```
time available to shoot = max(0, window − travel time)
position score = damage-score weight × (outgoing damage − incoming damage
                                        − damage opportunity lost while recovering)
```

Outgoing damage is the best damage available against one currently visible, in-range target during the remaining time, capped by known target health. Incoming damage is the estimated incoming rate multiplied by the window. Recovering from that damage takes time:

```
recovery time = incoming damage / recovery rate + retreat time
lost opportunity = our damage rate × min(window, recovery time) × recovery fraction
```

A spot can therefore offer a shot and still be poor overall because reaching it takes too long or recovering afterward costs too much. When this net model is enabled, the host removes the earlier ordinary threat charge so that charge is not added on top of the new incoming-damage term.

### Which target is easier to finish?

The original target model gives an enemy more value as fewer shots are needed to finish it. Its **finishability** estimate is:

```
finishability = 1 / (1 + max(0, target health / shot damage − 1) × health-curve scale)
```

A target that needs one shot gets a value of one. More required shots lower the value; the health-curve scale controls how quickly it falls. This estimate enters the weighted target comparison alongside target type, distance, expected return damage and tower exposure. Later versions also use shared kill value or explicit target-priority rules.

### Is a wave, camp or structure worth the time?

The later shared-value model treats time as the price of an opportunity. It asks how much reward our bot expects to receive for the time it must commit:

```
value = 1.05 × expected reward × expected share
        / max(1 second, travel time + action time)
```

The calibration factor 1.05 keeps an unshared local wave at the earlier reference score of 14. The one-second minimum prevents tiny time estimates from producing enormous values. The first worked example shows how travel and sharing change the result.

The same equation is used with different reward and time estimates:

| Activity | What enters the comparison |
|---|---|
| Wave | A prior of 200 souls and fifteen seconds to clear it, adjusted for travel and allies sharing it. |
| Camp | The members’ estimated soul reward; clear time is seen camp health divided by our damage rate, or a six-second prior when that estimate is unavailable. |
| Structure pressure | Wave reward plus the value assigned to the fraction of a structure’s health we expect to remove. This prices progress in soul-equivalent units. |
| Own-lane tower pressure | The same structure-pressure calculation, with action time limited to how long our wave can absorb the tower’s attacks. |

For a weak camp, the retained estimate is `members × 43 × (1 + 0.0108 × elapsed game minutes)` souls; a later path accepts the camp’s authored reward directly. For structure pressure, the modeled damage fraction is `our landed damage rate × action time / structure health`, limited to the range zero to one.

The shared model replaced an earlier roaming equation:

```
earlier roam score = starting value × opportunity
                     − 0.65 × ln(1 + travel seconds)
                     − 5 × risk − 3 × (1 − health fraction)
```

Here, risk is expected encounter damage divided by current health. The earlier model gave activities separate starting values. The shared model made wave, camp and structure opportunities easier to compare on a common reward-and-time basis.

### How much danger does an action expose us to?

The later danger rule asks what fraction of our current health we expect to lose over a short window:

```
expected health fraction lost = incoming damage rate × window / current health
danger cost = threat weight × min(1, expected health fraction lost)
```

The location matters. The bot should price the danger at the place an action would take it. Otherwise, retreat can briefly remove the current danger, make the old position attractive again, and send the bot straight back into the same problem.

An unsafe lane position also pays at least the configured unknown-threat estimate. Structure threat depends on whether allied troopers are absorbing its attacks or the structure is attacking us. Immediate emergencies can invoke stronger responses.

### Is this fight worth taking?

The second worked example shows the corrected fight model. It combines the reward for a possible kill with the expected damage, the chance of dying and the time available to finish the enemy.

First, the model estimates relative strength from health fractions. It adds the friendly fractions together and does the same for the enemy:

```
modeled chance of winning = friendly strength²
                           / (friendly strength² + enemy strength²)
```

Unknown enemy health counts as full health. These are model estimates used to compare choices.

The reward starts with the shared value of the kill bounty, our participant share and that modeled winning chance. The correction then asks whether the enemy is likely to stay in contact long enough, and whether the expected damage could kill us:

```
gain = shared value of (enemy bounty × our reward share × chance of winning)
contact factor = min(1, 3 seconds / estimated fight time)
chance of dying = min(1, incoming damage rate × fight time / our health)
                  × (1 − chance of winning)

fight score = gain × contact factor − incoming-health cost − death cost
```

The three-second contact window discounts long hypothetical kills. Death cost uses the same shared-value equation, with this expected loss as its reward input:

```
expected death loss = chance of dying
                      × (our bounty + respawn time × missed farming rate)
```

The bounty and respawn estimates rise with elapsed game time. The retained model uses linear ramps over forty minutes: bounty from 200 to 2,200 souls, and respawn from ten to sixty seconds. Its missed-farming rate is the wave prior divided by its clear time. The half-health example above shows those inputs producing a modeled loss of 666.67 souls before multiplying by death probability.

The earlier fight version charged `(1 − chance of winning)` as the chance of dying. The correction ties death risk to the damage expected during the fight. In the host, a sufficiently low-health target can also retain the stronger legacy finishing score.

### How urgent is defending a Walker?

The Walker-defense model asks how likely the structure is to fall during the time needed to reach it and help:

```
time until it falls = Walker health / estimated incoming damage rate
urgency = clamp((travel time + defend time) / time until it falls, 0, 1)
defense score = shared value of (Walker reward × urgency)
```

The damage estimate combines nearby enemy heroes and troopers. With no estimated incoming damage, this defense score is zero. The retained defend-time prior is fifteen seconds, and the modeled Walker reward is 3,675 souls. Allies already defending reduce the bot’s expected share in the common value function.

A threatened Walker can therefore outweigh ordinary farming. Successful defense still depends on detecting the threat and reaching it. The observed gaps in map-wide defense remain part of the play assessment below.

### When is it worth changing the plan?

The third worked example prices turning and replanning as time that a new action must repay:

```
switch time = min(180 degrees, absolute turn) / 150 degrees per second
              + 0.2 seconds
adjusted challenger = challenger value × commitment time
                      / (commitment time + switch time)
```

The current action keeps its value. A challenger needs enough advantage to cover the switch. Commitment is floored at one second; the host uses estimated travel time for that term. Negative challenger scores are left unchanged. Emergency, base-defense and finishing cases have specified exceptions.

An earlier guard instead added a brief bonus for staying with an action and a temporary penalty for returning to recently abandoned work. Its default return penalty was `2.5 × 2^(recent abandonments − 1)`. Repeated returns became increasingly expensive.

Keeping a useful option available also matters. A new escape normally needs a positive value to enter the comparison. Once escape is the current action, it remains available to be outscored normally. Removing it just because its value briefly reached zero had allowed an even worse option to win.

### How does elapsed game time change the choices?

The development explored both changing scores over time and widening the set of available actions. The revised progression uses the latter approach: more heroes can consider map-wide work as the game develops, while the shared utility model compares their options.

| Mechanism | Plain-language effect |
|---|---|
| Earlier score tuning | From twelve to eighteen game minutes, some rotation values increased while an uncontested own-lane score was reduced. |
| Separate fifteen-minute unlock | Other-wave, gank, join-fight and split-push options became available even while a hero’s phase remained LANING. |
| Revised progression | The target share of heroes considering map-wide work rises from zero at fifteen minutes to 40 percent at seventeen, then to everyone at twenty-three. |

The revised target rises linearly between those times. It promotes whole heroes, starting with quieter lanes, and counts heroes already roaming or ending. For a six-hero team, the 40 percent target means three heroes. Under this mode, the earlier time-based score bonuses are disabled.

These are elapsed match times. The version and configuration determine which mechanism a run used.

### Equation source lookup

The explanations above are enough to follow the comparisons. This table points to the exact implementation and tests for further inspection.

| Question | Source |
|---|---|
| Weighted scores and final selection | `FirstBot/Decision/Selection/UtilitySelector.cs` |
| Activity health and retreat | `FirstBot/Decision/Activities/LeashActivityScoring.cs`; `config/personas/leash-aggressive.json`; `leash-cautious.json` |
| Position and recovery costs | `FirstBot/Decision/Positioning/PositionalScorer.cs`; `PositionNetValue.cs`; host `LeashingNativeController.cs` |
| Original target desirability | `FirstBot/Decision/Activities/LeashingActivities.cs` |
| Wave, camp and structure value | `src/Utility/OneValueUnitPolicy.cs` |
| Earlier roaming comparison | `src/Utility/RoamingPolicy.cs`; history before `1475f80` |
| Fight and Walker-defense value | `src/Utility/OneValueEngagements.cs`; `TargetKillValue.cs` |
| Danger | `src/Utility/DangerRealThreatPolicy.cs` |
| Commitment, switching and escape | `src/Utility/OscillationGuard.cs`; `PricedSwitchCost.cs`; `EscapeValueRule.cs` |
| Time-based tuning and eligibility | `src/Utility/RoamingTuningPolicy.cs`; `RoamingProgressionPolicy.cs`; `PhaseGatePolicy.cs` |
| The three worked comparisons | `tests/TargetChoice.Tests/OneValueUnitTests.cs`; `FightRealDeathTests.cs`; `PricedSwitchCostTests.cs` |

## Strengths and promising behaviors

- **Playing with the wave.** A wave is the group of allied troopers advancing along a lane. Bots played alongside it and reset their position when it died, showing a recognizable response to the changing lane situation.
- **Emergent tower diving.** Bots sometimes committed to attacking an enemy beneath a defensive tower. These dives emerged during play and were an interesting behavior to investigate further.
- **Engaging a side camp.** Bots successfully drew the attention and attacks of a nearby neutral-enemy camp, although they did not successfully clear it.
- **Some team fighting.** Limited fighting alongside teammates was observed. This gave the work a starting point for coordinated combat, while sustained useful participation remained weak.

## Weaknesses and gaps

- **Map-wide priorities were unreliable.** Bots sometimes failed to defend the base and wandered during teamfights. These were problems with choosing and committing to useful work at the scale of the match.

- **The scoring weights still needed tuning.** A weight controls how strongly a consideration affects an action’s score. Bots sometimes stood under tower fire and absorbed damage—often called *facetanking*—rather than responding sensibly to the danger. The observed play showed that the balance between opportunity and risk still needed work.

- **There was little, if any, useful farming.** Following a wave or engaging a camp did not consistently turn into collecting resources. The side-camp attempt illustrates the gap: starting the encounter worked, but finishing it did not.

- Pathing problems and interference from Valve’s own bot decisions held back the result. A poor choice and a failed attempt to execute a useful choice needed different fixes.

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

## Hooks

Copy a prompt into your LLM with this bundle available to it. Each one hooks a runbook in the `.super` folder, and pasting it authorizes what that runbook lists; the stop points are described on [D01](D01_overview.md#ask-your-llm-to-get-started).

**Change how the bot scores or chooses**

```text
Follow the runbook 2026.12.03-21.30_program_change-a-module.md in the .super folder of these docs. I want to change the reactive utility module so that [describe the behavior]. Use the worked scoring examples on D04 as the model for the offline test, then make the change on a new branch.
```

**Run the scoring tests**

```text
Follow the runbook 2026.12.03-21.30_program_build-and-test-the-bot.md in the .super folder of these docs. Run TargetChoice.Tests and the other offline projects and compare the counts with the retained record.
```

**Review a match for bad decisions**

```text
Follow the runbook 2026.12.03-21.30_program_review-a-match-replay.md in the .super folder of these docs. Focus my notes on oscillation, unsafe routes and unproductive choices, and show the utility rows beside each note.
```

**Reproduce a utility run**

```text
Follow the runbook 2026.12.03-21.30_program_reproduce-a-historical-run.md in the .super folder of these docs, for the run or utility version I name from the D04 version map.
```

**Turn the meta FAB into a test**

```text
Read the meta FAB flow on D04 and propose three in-match checks that would show whether the bot follows one phase of it, with what to look for in the replay and in the decision rows for each.
```
