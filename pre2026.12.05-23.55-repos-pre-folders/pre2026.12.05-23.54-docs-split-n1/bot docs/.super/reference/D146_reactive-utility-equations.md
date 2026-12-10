**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-18.37
**Updated:** 2026.12.03-16.48
**Purpose:** Explain the retained reactive-utility equations, worked decisions and the tuning changes motivated by observed behavior.
**Audience:** A developer inspecting or extending the bot's decision model.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root path)

```tags
RM.doc.kind: reference
RM.lifecycle.stage: draft
RM.prov.author: Codex equations helper for n3
RM.prov.grounding: Packaged code-r2 at bb8d7f0; inspected utility files unchanged from 3f7f431; commits 1475f80, 159be63, 22f81d1, 1bbf3a7, abb04cb; their source fixtures; USER replay record D74.
```

## Recap

Reactive utility ranks the things a bot could do by their desirability in the present situation. A **candidate** is a concrete choice, such as farming a particular wave or fighting a particular enemy. A **score** is the number used to compare candidates. The **incumbent** is the choice the bot is already following.

The homebrew utility line in this package has several generations of scoring. It began with weighted position, health and opportunity terms, then introduced a shared value-per-time model for farming, fighting and objectives. Later changes addressed excessive retreat, weak combat conversion and repeated plan changes. These are retained implementations to inspect; the later Valve-brain replica is a separate decision system.

**Evidence scope: SUPPORTED.** The equations, defaults and fixture expectations below were read in the packaged code and its tests; they were not newly measured in a game. **Illustrative worked arithmetic (SUPPORTED)** reproduces those formulas for stated inputs and is not a recovered live decision. **Recorded finding (SUPPORTED)** means the user replay review or implementing agent's retained account, rather than a new independent game measurement. The run records do not contain every input needed to replay the full decision pipeline.

# How utility scores become bot decisions

A pure function calculates from its supplied inputs without reading live game state; a unit fixture tests it with specified inputs.

## 1. The decision has more than one scoring step

```
Observable game state
    → phase and safety rules determine available candidates
    → score possible positions and targets
    → score each activity at its proposed position
    → apply enabled danger, value and switching policies
    → choose the highest-scoring candidate
    → movement and aim execute that intent
    → observe the result and reconsider
```

The [diagrams page](D144_diagrams.md) shows how these decision and execution responsibilities fit together. Candidate generation matters as much as scoring: a missing activity cannot win, and an activity removed by a fixed rule cannot be rescued by increasing its weight.

The final selector takes the best target within each activity kind and then the best activity. It does not add the scores of several targets together. Duplicate targets therefore do not make an activity stronger merely by being numerous. When final scores tie, the selector prefers the incumbent if it is among the tied best choices.

## 2. The original weighted scoring framework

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

### Activity health and danger

`LeashActivityScoring.cs` combines position and opportunity with health-related terms:

```
S_activity = position + baseline + opportunity + retreat_bonus
             - over_budget_cost - threat_weight × expected_damage / current_health
             - switching_cost

retreat_bonus = retreat_weight × (1 - health_fraction)^retreat_exponent
```

The health fraction is current health divided by maximum health, limited to the range zero to one. The baseline is one for lane presence and zero for the other activity kinds. The retreat bonus applies to the retreat activity; the damage term applies to the other activities in this original path.

The aggressive and cautious profiles use retreat weights of 16 and 20 respectively, with an exponent of four. At half health, those bonuses are 1 and 1.25. At one-quarter health they grow to about 5 and 6.3. The curved response makes lost health increasingly important without making this particular term an unconditional retreat instruction. Other enabled safety policies can impose stronger conditions.

### Position and target scores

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

## 3. Why the shared value model was introduced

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

### Worked example: when rotating becomes worthwhile

Assume no additional danger or health penalty. The same wave value formula gives:

| Choice | Travel | Existing allies there | Value |
|---|---:|---:|---:|
| Farm the own wave alone | None | None | 14 |
| Farm the own wave with two allies already there | None | Two | 5.0 |
| Catch an unattended other wave | 20 seconds | None | 6.0 |

For the shared own wave the code uses a per-hero share of 0.36. The unattended other wave wins over that shared wave, but loses to the own wave when the bot has it to itself. This is the intended ordering demonstrated by `OneValueUnitTests`; it is not evidence that a particular live rotation was safe or successful.

The shared-value path replaces the old basis-and-log-travel part of the roaming score. It still has surrounding health and risk adjustments. A feature flag is a runtime switch that enables a particular code path. Those switches and additional policies determine which complete path a recorded run used.

### Elapsed match time: score tuning and candidate unlocks were different mechanisms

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

## 4. Danger must discriminate between destinations

The replay review of run 88 identified a case where applying the same danger penalty to every option did not make retreat win. Subtracting the same amount from two scores leaves their ordering unchanged. The useful question is how much danger each proposed action exposes the bot to.

The later real-threat policy prices the fraction of health expected to be lost over a horizon:

```
danger = threat_weight × min(1, incoming_damage_per_second × horizon / current_health)
```

For an unsafe lane stand it also applies at least the configured unknown-threat estimate. The source retains stronger responses for immediate emergencies. The danger at the proposed destination is used where available, so leaving an enemy's range does not automatically erase the cost of returning to the same dangerous point.

**Recorded failure and learning:** the run-93 source account describes repeated lane-to-retreat changes. Danger was assessed at the bot's current position: retreat made the danger disappear, lane won again, and the bot returned into the fire. Destination-based scoring addressed that feedback error. It is a change in what is being evaluated, not merely a larger retreat weight.

See the [replay-review source](../user-records/D74_2026-11-27-14-08_user-thinking_replay-tuning-oscillation-and-kill-preference.md) for the earlier observed failures and the distinction between utility intent and movement delegated to Valve.

## 5. Fighting: reward, survival and the chance to finish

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

### Worked example: the correction can favor a finishable fight

The retained `FightRealDeathTests` uses this illustrative situation:

| Input | Fixture value |
|---|---|
| Elapsed match time | Five minutes |
| Friendly participants | Our bot and one ally, both at full health |
| Enemy participants | One hero, with health varied below |
| Our health and damage rate | 1,000 health; 52 health per second |
| Travel | One second |
| Estimated incoming damage | 50 health per second |
| Alternative action | A wave shared with one ally; value about 7.6 |

| Enemy's remaining health | Modeled fight time | Corrected fight value | Ordering against the shared wave |
|---|---:|---:|---|
| Full | 9.6 seconds | -0.4 | Farm the wave |
| Half | 4.8 seconds | 25 | Fight |
| One-quarter | 2.4 seconds | 78 | Stronger fight preference |

For the half-health case, the estimated winning chance is about 0.94. The gain before contact adjustment is about 44; the contact factor reduces it to about 27. After incoming-health and death costs, the score is about 25. The source fixture verifies this ordering. The arithmetic was reproduced for this page; it is not a live-game replay or a calibrated promise that these fights will be won.

In the game host, an enemy at or below the configured finish threshold can retain the stronger of the legacy and shared-value scores. Thus this helper's value is only one part of the final host decision.

## 6. Avoiding repeated changes of plan

**Oscillation** means repeatedly switching back and forth between choices without making useful progress. The run-88 replay showed camp-and-wave oscillation; later source accounts describe retreat and short detour versions of the same symptom.

The first guard added temporary commitment and return penalties. With `k` recent abandonments of a choice, its default return penalty is `2.5 × 2^(k-1)`, while a short dwell bonus favors continuing the incumbent. Emergency handling can bypass these terms. This suppresses some reversals, but an additive penalty can hide an incorrect underlying value model.

A later policy charges the challenger for the time lost turning and replanning:

```
switch_time = min(180 degrees, absolute_turn) / 150 degrees_per_second + 0.2 seconds
V_challenger_adjusted = V_challenger × C / (C + switch_time)
```

`C` is the challenger's modeled commitment, floored at one second. The host version uses travel to the proposed point as that commitment estimate. Negative values are left unchanged; otherwise diluting a negative value would accidentally make it more attractive. The policy leaves the incumbent unchanged and exempts specified emergency, base-defense and finishing cases.

### Worked example: a small detour loses, a valuable one survives

The switching time in this example assumes a 90-degree turn.

| Choice | Value before switching cost | Commitment | Switching time | Adjusted value |
|---|---:|---:|---:|---:|
| Continue current task | 8 | — | None | 8 |
| Small detour | 9.6 | 3 seconds | 0.8 seconds | 7.6 |
| Valuable detour | 20 | 3 seconds | 0.8 seconds | 16 |

The small detour no longer wins simply because its raw score is slightly larger. A materially better action still wins. This ordering is reproduced in `PricedSwitchCostTests`, motivated by the implementing agent's run-127 account of frequent short return trips.

Candidate availability is another source of apparent instability. In run 128's source account, a rule removed an already-active escape option when its value fell to zero, allowing a negative-valued wave choice to win. The escape option returned on the next decision. `EscapeValueRule` was changed so that positive value is required to enter escape, while an incumbent escape remains available to be outscored normally. No weight can retain a choice that has been deleted before comparison.

## 7. What tuning changed, and what its evidence establishes

| Stage | Problem or observation | Implementing-agent change | Supported result |
|---|---|---|---|
| Run 88 replay review | A bot repeatedly moved toward a camp and back; other choices crossed unsafe or irrelevant areas | Separate commitment, eligible camp selection, destination danger and execution ownership | USER observed the unwanted behavior; the linked review identifies distinct causes and requested fixes. |
| Destination-threat change | Leaving danger made the lane attractive again, causing repeated returns | Score danger where the candidate would put the bot | Code addresses that feedback mechanism; its comment reports the motivating run-93 failures. |
| Shared value, commits `1475f80` and `159be63` | Own and other-wave preferences used incompatible bases and sharing treatment | Compare expected reward per commitment time with symmetric sharing | Unit fixtures demonstrate that an unattended reachable wave can beat an oversubscribed own wave. |
| Real-threat policy, `a0ab21c` | Large or equally applied penalties could dominate without distinguishing useful alternatives | Use expected health loss over a defined horizon, while retaining emergency handling | The code gives a common interpretable danger term; this alone does not establish good match play. |
| Fight correction, `22f81d1` | Run-120 account reported missed fighting opportunities and poor kill conversion | Distinguish losing from dying; discount kills that require more contact than expected | Worked fixtures rank healthy fights below farming and damaged, finishable enemies above it under the stated inputs. |
| Switching correction, `1bbf3a7` | Run-127 account reported many brief detours that returned to the prior activity | Dilute challengers by turning and replanning time | Unit fixtures reject a small detour while preserving a substantially better opportunity. |
| Escape eligibility, `abb04cb` | Run-128 account reported escape disappearing and returning between decisions | Apply the positive-score entry rule only to a new escape choice | The retained rule preserves the incumbent for normal comparison; evidence of a particular subsequent match is separate. |

The useful progress was making comparisons explainable: reward has a shared time basis, danger refers to a location, death has a physical exposure estimate, and switching consumes time. The remaining task is to judge the whole behavior against the meta with the intended configuration. Mathematical ordering checks establish a narrow property; the incomplete historical decision inputs prevent a full replay of the earlier utility pipeline.

## 8. Inspect the code and reproduce the worked checks

The source files named here are retained in `bot/code-r2`. For the inspected utility files, the packaged `bb8d7f0` snapshot has no changes from the run-183 snapshot `3f7f431`; this does not make the legacy utility the decision path used by run 183. The later replica/control mode bypasses or replaces parts of that older path.

| Subject | Source or history to inspect |
|---|---|
| Generic score and final maximum selection | `FirstBot/Decision/Selection/UtilitySelector.cs` |
| Activity health terms and original target scoring | `FirstBot/Decision/Activities/LeashActivityScoring.cs`; `LeashingActivities.cs`; `config/personas/leash-aggressive.json`; `leash-cautious.json` |
| Position value and recovery cost | `FirstBot/Decision/Positioning/PositionNetValue.cs`; `PositionalScorer.cs`; host `LeashingNativeController.cs` |
| Original roaming score and shared-value substitution | `src/Utility/RoamingPolicy.cs`; `git show 1475f80^:src/Utility/RoamingPolicy.cs` |
| Reward, sharing and fight model | `src/Utility/OneValueUnitPolicy.cs`; `OneValueEngagements.cs`; `TargetKillValue.cs` |
| Danger and repeated switching | `src/Utility/DangerRealThreatPolicy.cs`; `OscillationGuard.cs`; `PricedSwitchCost.cs`; `EscapeValueRule.cs` |
| Worked ordering examples | `tests/TargetChoice.Tests/OneValueUnitTests.cs`; `FightRealDeathTests.cs`; `PricedSwitchCostTests.cs` |
| Runtime context for tuning | Commit messages for `22f81d1`, `1bbf3a7`, `abb04cb`; [run review D74](../user-records/D74_2026-11-27-14-08_user-thinking_replay-tuning-oscillation-and-kill-preference.md); [runs and learnings](D147_runs-and-learnings.md) |

From the handover folder, inspect a historical implementation without changing the checkout:

```sh
git -C bot/code-r2 show 22f81d1:src/Utility/OneValueEngagements.cs
git -C bot/code-r2 show 1bbf3a7:src/Utility/PricedSwitchCost.cs
```

The three named unit-fixture files define the reproducible examples. Running them requires the .NET test environment described by the code's setup references; no game match is needed for those arithmetic checks. A historical function is enabled in a match only when its caller, feature flags and run settings select that path. Check those settings before attributing a live result to an equation.

[Project model](../../D01_2026-12-02-00-25_helper_ch01-goal-and-reactive-utility.md) · [Utility capabilities](../../D02_2026-12-02-00-38_helper_ch02-what-the-utility-brain-did.md) · [Contents](../../D00_00_README.md)
