**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.24-21.01
**Updated:** 2026.11.24-21.02
**Purpose:** Preserve USER's first-pass Deadlock meta as the behavioral foundation for bot implementation and SME refinement.
**Audience:** USER, n1, n2, n5 and agents implementing or reviewing the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: draft
RM.prov.author: from 2026.11.24-18.26_deadlock-bot-mod-v1_3_codex_servitor_voice-agent|
RM.prov.grounding: USER's gameplay-meta voice dictation in this conversation, including corrections; no independent verification of gameplay mechanics; {third-party}'s model excluded
RM.prov.use: foundation for the CI that a functional bot plays in line with this user-thinking meta; n2 directs and reviews n5
```

# Deadlock meta

This captures USER's first-pass model of Deadlock for shaping lifelike bot behavior. Gameplay claims and numerical examples below come from USER's dictation; they are not independently verified engine rules. Approximate strengths, timings and priorities are starting heuristics for SME tuning. The acceptance criterion remains lifelike, believable play for an SME-defined behavior grouping. Winning is a secondary byproduct. {third-party}'s document is not an authority for this model.

## The three phases

USER divides the match into laning, roaming and ending. Structure losses and opportunities drive transitions; players need not all change phases simultaneously. USER described three lanes, named green, yellow and blue, with blue central. These are the dictated identifiers, pending reconciliation with the actual map and framework identifiers.

## Resources and aggression

A hero's current resource strength combines health, ammunition/reload state, ready abilities and ready active items. Maximum readiness means full health, a loaded gun and abilities/items available. Minimum readiness means almost no health, an empty gun and expended cooldowns. USER corrected the initial wording: an ability on cooldown is waiting; an available cooldown means ready to use.

Contributions differ by hero. An ultimate can be much more valuable on one hero than another. Readiness influences aggression: willingness to advance, engage and remain engaged.

Relative farm strength also matters: souls, purchased items, item build and boon/hero level. In an isolated one-versus-one with no competing objective, USER's illustrative rule is to avoid an enemy about 30 percent ahead in farm and be willing to attack one about 30 percent behind, potentially even at half resource readiness. The farm difference can outweigh the cooldown difference. This is an example, not a completed strength formula.

Engagement assessment extends to all relevant heroes. Combine each hero's current resources, relative farm and distance/estimated rotation time. An enemy near another enemy is more threatening; nearby allied support can offset that threat. The mixed scorecard must consider who can join and when, rather than treating an engagement as an isolated duel by default.

## Line of scrimmage and defensive support

The line of scrimmage connects the furthest-forward friendly troopers in each lane. When all waves are halfway along their lanes, it lies at river. Uneven wave progress produces a skewed front. River names the central trough across the map in USER's model.

Playing with or behind the friendly wave preserves protection and room to retreat. Advancing into enemy troopers can cause substantial damage. Pushing waves forward expands the team's operating area and access to farm; being pushed into base restricts both.

Distance back to an allied defensive structure affects aggression independently of wave position. USER gave illustrative perceived strength increases:

| Defensive structure | Ordinary support | Support when an unmatched enemy force can swarm/dive |
| --- | --- | --- |
| Guardian | About 30 percent | About 5 percent |
| Walker | About 50–70 percent | About 15 percent |
| T3 | About 40 percent | About 40 percent |

These are behavioral estimates, not literal game damage or resistance multipliers. USER initially described three or more attackers, then clarified that net numerical advantage matters. Even forces such as three-versus-three do not cause the same reduction in structure support. The precise numerical threshold remains undefined.

Team centroid was introduced as another global concept, but its definition and use were not supplied.

## Laning

The main responsibility is to remain in the assigned lane, acquire souls from enemy troopers and avoid unnecessary damage. Play with or behind the advancing friendly wave. Secure the souls released by enemy trooper kills, collect dropped souls, and shoot the souls released by friendly trooper deaths to deny the enemy.

The early routine USER described is:

1. At roughly two minutes, push the friendly wave to the enemy guardian, leave to take the nearest easy jungle camp, buy, and return to lane.
2. Around 4:40, rotate toward the rune expected at five minutes, capture it and return.
3. When safe and sufficiently ready, apply pressure to opposing laners or structures. Account for health loss, expended abilities and relative farm when deciding how far to advance.

Guardian losses open the transition out of laning. A player's own guardian falling strongly encourages a change. If that guardian is among the last standing, the player should proactively consider fights and farm elsewhere. Winning lane and destroying the enemy guardian also opens a natural exit: push toward the walker, stop before unsafe pressure, then buy, farm or gank.

## Roaming

Roaming emphasizes farming, catching/pushing waves, selected ganks and defending walkers. It generally resists purposeless large fights. A player follows a prescribed item build and buys whatever is affordable along that build; the bot need not invent item builds. Before an intended gank, spend available souls on that build where practical.

A gank brings ready combat power to another lane to kill enemies, restore a struggling lane or help destroy its guardian. A crowd-control ultimate can make the opportunity attractive. After freeing the lane, its players can also rotate and farm.

Prefer a catchable lane wave over jungle farm. USER's reasoning is that waves are time-sensitive income while a camp usually remains available. Push the wave until further progress becomes unsafe because of enemies or a structure the hero cannot appropriately fight. The model treats walkers as unsuitable early targets, especially before about fifteen minutes, with pressure becoming more realistic around fifteen to twenty minutes.

Where safe, prefer enemy-side camps and the resource USER called “sinners,” then work back through available farm. Safety depends on enemy strength and arrival times. The exact object meant by “sinners” remains unresolved and must not be silently replaced with another resource.

Defending walkers has the highest roaming priority in this model, including walkers outside the originally assigned lane. Losing walkers opens item slots and changes team power. Conversely, leaving an unfinished lane to three-stack the defense of another guardian is almost never preferred. Defending a guardian is situational; walker defense is substantially more important.

## Ending

One or two walker losses mark the approximate transition into ending. Which team's losses trigger an individual transition was not fully specified. Play becomes coordinated pressure across remaining walkers, Mid Boss and bases, while continuing to farm and win useful fights.

Decisions depend on hero readiness, relative farm, ally/enemy arrival times, structure health, damage available against structures, lane pressure, Mid Boss status, urn and Rift. Rotating and distributing pressure create opportunities to break structures and advance toward the enemy base.

### Mid Boss

USER describes a central boss in an arena below the map, with a lengthy kill that opponents can contest. It drops three crystals that can be secured or stolen by heavy melee. In the stated model, its reward provides three extra lives through resurrection at the death location, improving the team's ability to sustain an objective push.

A proposed opportunity is after about twenty minutes, with at least two enemies dead and lanes pushed past river. Take Mid Boss, use the advantage to take structures or T3s, and repeat after later favorable kills and wave pressure. Several Mid Boss cycles may be needed to finish. Contest an enemy attempt when the engagement score suggests the team can beat them.

### Urn

Carry the urn across the map for souls. USER described a route using vents toward rune locations, moving along river and taking the corresponding vent on the other side to deliver. There are four vents in this account. Take a rune along the route if available.

The reward is more valuable when the team is behind, making urn delivery particularly important then. Account for interception. An opposing carrier can be stopped by killing or meleeing them, causing the urn to drop. After delivery, the released souls can still be contested by shooting or meleeing them. A leading team should contest an opponent's comeback urn when appropriate.

### Rift

Rift is described as an area capture objective along river in the side lanes. Capturing it provides significant bonuses and stronger troopers that help take structures. USER did not specify the complete reward and was uncertain whether souls were included.

In USER's model, a team behind in souls receives increased resistance inside Rift, making a Rift fight especially attractive when behind. This is a stated policy premise, pending exact mechanics and tuning.

## Base attack and defense

The lane defense sequence is guardian, walker and T3 defenses, followed by the base's two shared shrines and patron. T3s in other lanes can attack a hero who approaches too closely even when entering through an already-broken lane. There are three sets in USER's account; one has commonly been broken to permit entry.

Destroy both shrines first. This drops the patron. The patron then has two damage phases. In the first phase it can be damaged from outside the pit; depleting that phase is called cracking the patron. In the final phase the attacker must stand inside the pit to damage it. Reducing the final phase to zero ends the game.

USER describes the final patron as invulnerable with two or more defenders in the pit, and resistant with one. Attackers therefore need to remove defenders; defenders should group and avoid isolated deaths that prevent maintaining enough heroes in the pit.

## Mechanical foundations already described

Fighting requires locating an enemy, reaching an engagement position, aiming, firing and using abilities. Farming requires locating waves, camps and breakable resources, reaching them, and applying appropriate attacks. Target identification matters: under USER's stated rule, a large/heavy box requires heavy melee and cannot be broken by light melee or sliding.

Ability use is context-dependent. The SME may prefer conserving particular abilities against camps while using them against players. Resource readiness, movement and simultaneous aiming/attacking must be represented accurately enough for those choices to have visible consequences.

## Definitions still to complete

The scorecard formula, hero-specific weights, numerical-advantage threshold, team-centroid definition, exact “sinners” resource, complete Rift rewards, perception assumptions and precise phase-transition conditions remain open. Timings and numerical examples above are not finalized constants. This document preserves USER's meta as the behavioral foundation; it does not assert that framework access or live implementation has already been demonstrated.
