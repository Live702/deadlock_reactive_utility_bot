**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.27-14.42
**Updated:** 2026.11.27-14.45
**Purpose:** Fresh USER-amended FAB phase meta: any T3 at half health also opens ENDING (on top of the 13.20 revision: the Urn in ROAMING and defending the base in ENDING).
**Audience:** Every instance building or reviewing the utility's phase gate, considerations or scoring.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: decision
RM.prov.author: USER, recorded by n5; inherited original meta authored by n1
RM.prov.grounding: USER voice rulings in n3 chat 2026.11.27 02:58-03:21 ("You can use FAB to model it"; "two walkers have fallen, is ending phase"; "buy items would be always"; "from eight hundred souls"; "only relevant at item cost increments"; "roaming also adds sinners if health is above what sinners would kill"; "Let's add that as FAB meta document")
RM.prov.amendment: Direct USER realtime voice 2026.11.27 about 14:42 ("a T3 falling begins ending phase automatically", corrected at about 14:45 to "any T3 at half health"); earlier: Direct USER realtime voice 2026.11.27-13.20; mint a fresh FAB copy, add running the Urn to ROAMING and defending base to ENDING
RM.prov.supersedes: 2026.11.27-13.20_user-thinking_deadlock-phase-meta-fab.md
RM.trace.derives: 2026.11.27-13.20_user-thinking_deadlock-phase-meta-fab.md
RM.trace.derives: 2026.11.27-03.22_user-thinking_deadlock-phase-meta-fab.md
RM.trace.derives: 2026.11.24-21.01_user-thinking_deadlock-meta.md
RM.trace.derives: 2026.11.25-00.28_user-thinking_deadlock-roaming-rules.md
```

# Deadlock phase meta, in FAB

USER confirmed the original tree on 2026.11.27 at 03:21 and amended this fresh copy at 2026.11.27-13.20 to add running the Urn under ROAMING and defending the base under ENDING. Game phases are the implementation strategy. Each phase unlocks a set of considerations, the utility scores every unlocked option, and the bot does the best one. Weights are not set here.

Ending retains the roaming options. Side camps and runes remain options in every phase after their respective timed unlocks, whenever available.

Where this tree differs from the earlier meta, this tree wins. Ending opens when two Walkers have fallen, replacing "one or two Walker losses", or automatically when any T3 reaches half health (USER, about 14:45, correcting "a T3 falling" at 14:42). The side camp and rune are open in every phase rather than in laning only. Buying is always open.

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

## Terms

- **My lane is won or lost** abbreviates USER's roaming rules 1 to 3 and 5 in `D59_2026-11-25-00-28_user-thinking_deadlock-roaming-rules.md`. Those rules give the exact Guardian, wave and Walker conditions. Rule 4 is "the other lanes are roaming". Rule 6, around 15 minutes, raises roaming scores and is not a gate.
- **Safe** follows USER's 03:10 framing. The safe area is behind the line of scrimmage or near enough teammates, and it shrinks with the enemy's farm lead and with the believed enemy positions and arrival times.
- **Sinners** is USER's term. It most likely means Sinner's Sacrifice. n8 confirms the native entity and its damage on build 6875 before anyone builds it, and no other object is substituted.
- **Buy** scores only when unspent souls reach the cost of the next item in the prescribed build. Below that it is not a candidate.

## This revision

USER requested a fresh copy of the meta while observing RUN 90. “Earn” in the voice transcript is recorded as the game objective **Urn** (“running Urn”). This revision adds those two options only; it does not claim that current bot behaviour proves they are implemented. Existing phase thresholds, inherited options and safety framing are retained. Scoring, triggers and detailed mechanics for the new options were not specified in this instruction. No bot code, live configuration or run queue changed.

## USER follow-up: completion, defense and base hazards

Direct USER voice while observing RUN 90, 2026.11.27-13.21. These are USER-provided requirements/mechanics; this note does not assert separate native verification or completed implementation.

- **Base defense is highly preferable.** Defending our base is a strongly preferred ENDING option. USER did not specify a numeric weight or an absolute priority over every emergency.
- **Camp completion is sticky after engagement.** Once the bot begins killing a jungle camp, give it a fairly high desire to finish that entire camp rather than casually leaving it. This is the previously recorded future request; numerical stickiness and exit exceptions remain unspecified.
- **Shrine damage requires the attacker on the shrine plinth.** Weapon range or shooting from elsewhere is insufficient under USER's stated mechanic. Positioning for shrine attacks must account for actually standing on the plinth.
- **Avoid the shrine-plinth curse wave.** Treat evasion as a required part of shrine engagement, analogous to avoiding the Walker stomp, rather than simply continuing the attack through it.
- **Avoid the pit curse wave too.** Pit engagement likewise needs curse-wave avoidance.

Exact native signals, geometry, timing, damage and evasion paths remain implementation/research details; none are invented here. These notes do not change the running match.

## USER follow-up: base assault order (about 14:44)

Relayed by n3 from USER's voice, 2026.11.27 about 14:44. These are USER-stated requirements, not verified mechanics or completed implementation.

- In the enemy base, target the shrines before the Patron. The Patron is attacked only after BOTH shrines are destroyed.
- Attack a shrine by standing on its plinth.
- Leave the plinth for the curse waves, and return once they complete.
- Pit curse-wave evasion, recorded at 13:21, still applies.
- A T3 at half health opening ENDING ties directly to an immediate base-defence posture.
- The Patron also produces curse waves. The pit has to be entered and exited to avoid the Patron's curse wave (USER, about 14:48).
- **Two defenders in the pit make the Patron invulnerable** (USER, about 14:48). Defenders therefore have an advantage and a strong desire to keep two defenders in the pit at all times. Attackers must kill those defenders in order to damage the Patron: as soon as two defenders in the pit are preventing Patron damage, attackers stop wasting fire on the Patron and focus the defenders.
- **Evidence check, corrected (n8, 15:44; supported, read-only):** USER's rule is native and right; n8 withdrew its 15:10 conclusion, whose 534 u proxy counted defenders who had only just entered. The pit is the map trigger `trigger_tier3phase2_shield` (about 1,440 x 1,380 u, z 624-837; centred at (-1252, -7952) for Amber and (1264, 7960) for Sapphire). In the Patron's phase 2 the game's own damage handler applies: an attacker outside the pit does 0 damage; 2 or more qualified defenders inside make damage 0; exactly 1 halves it. A defender qualifies only after a minimum time in the pit (unknown default; data suggests 2 to 4 s). Runs 78 and 91: 110 phase-2 seconds with two qualified defenders, Patron HP lost 0. Attackers must therefore stand inside the pit, and switch to the defenders while two qualified defenders are present.
- **Evidence check, shrines and curse waves (n8, 16:54; supported, read-only, static decode of 6880; given the 15:10 pit misread, treat as provisional until a run receipt):**
  - **Plinth:** no native plinth trigger and no attacker-position test in the shrine damage handler. The plinth is static world geometry, so standing on it may matter for line of sight and reach rather than as a damage gate. H keeps its plinth radius as a disclosed positioning heuristic. USER's rule stands.
  - **Curse wave:** the Patron's own AoE ability (`citadel_ability_tier3boss_aoe_wave`), aimed at a shrine-attack target position, with at least 10 s between attacks. 3.5 s cast warning, then a ring expanding to about 472 u in about 0.63 s; a hit deals 300 damage plus 20% HP and a 3 s curse (disarm, silence, mute, 24% slow). This matches USER's "the plinth produces curse waves": attackers at the shrine get curse-waved by the Patron.
  - **Backdoor protection:** while no enemy troopers are within about 1,575 u, the Patron takes 65% less damage from players and regenerates 75 HP/s. Pushing the base with our wave present matters. Whether shrines get the same protection is unknown.

## Open question for USER (n1, 16:57)

Roaming rule 6 (around 15 minutes) is recorded as a score raise, not a gate. Run 92 showed ROAMING open for only about 1% of decisions: most bots went straight from LANING to ENDING at about 40 minutes, because two gate routes could never fire (n4 16:55; n2 ruled it a defect, being fixed). n4 proposes that from 15:00 the ROAMING options also unlock even when no other roaming rule has fired. That would change rule 6 from a score raise into a gate, so it is built switched off (N5_ROAMING_RULE6_UNLOCK) until USER rules.

## USER rulings (typed, about 18:33)

- "Melee dueling is nice to have but not MVP." Sinners (held heavy melee) is deprioritised; the run 97 quick test stands, but no further sinner work is on the critical path.
- "Camp farm on side camp is desirable during lane." This confirms the side camp from 2:00 in LANING.
- "Roaming needs to reach 25% at least." ROAMING must be at least 25% of decisions. Run 92 to 95 measured about 1%. n1 reads this as authorising whatever is needed to reach it, including the rule 6 unlock from 15:00 (N5_ROAMING_RULE6_UNLOCK), and is enabling it from run 99. USER confirmed in writing at about 18:35: "15 min roam unlock fine".
- **Roaming target raised (USER, typed, about 18:36):** "I would say roaming target should be 40%." This replaces the 25% target. Denominator: the share of each bot's decisions made while its phase gate reads ROAMING, as n9 measures it; n2 also wants the roaming-behaviour share reported.
- **Roaming progression (USER, typed, about 18:38):** "At 17 min and 100% by 23 min. At 23 min decision making is map wide based on ability to peel for team fights, teammates being ganked, pushing out lanes, likelihood to kill enemy walkers, need to protect friendly walkers (detected early before dmg occurs, rotate, catch wave, defend), and global farm." Read with the 40% target and the approved 15:00 unlock (n3's reading):
  - 15:00: roaming options unlock;
  - 17:00: roaming at 40%;
  - 23:00: 100%, with decisions fully map-wide.
  - The map-wide considerations at 23:00 are:
    - peel for team fights;
    - help teammates being ganked;
    - push out lanes;
    - the likelihood of killing enemy Walkers;
    - protect friendly Walkers, detected early before damage occurs (rotate, catch the wave, defend);
    - global farm.
- **Laning versus lane play (USER, typed, about 18:43):** "Lane play becomes 'pushing out lane' or 'catching wave' or 'fighting with wave' or 'pushing enemy tower' but its not laning in the same sense. Laning has a consistent rythem and confines you to a fairly narrow area of the map. While the RU weights surrounding how you position relative to wave and enemy are similar, the reactivity and selection space are not." So LANING is a posture: a sustained local rhythm in a narrow region. In ROAMING and map-wide play, catching a wave, pushing out a lane, fighting with a wave and pushing an enemy tower are map-wide choices among all the others. The roaming target is judged on the selection space (the bot choosing map-wide), not on whether the chosen action involves a wave.
- **One formula (USER, typed, about 18:45):** "The goal would be to create laning by limiting the selection space, that way the larger more adaptive formula of selection are not disjointed. The same rules of distance, value and saftey remain." There is one shared reactive utility scoring model. Phases and the roaming progression control only which candidates (actions and locations) are available. LANING emerges from a restricted local selection space that widens toward map-wide choices. Distance, value and safety rules stay the same throughout. This matches the FAB's original intent ("Game phases are the implementation strategy. Each phase unlocks a set of considerations").
- **Value-per-time KPIs (USER, typed, about 18:48):** "Some useful metrics may be kpi around value per time like kills/time or farm/time or %structure damage/time or team fights won/time. Where a team fight is a fight where 3 or more enemy players die." So the KPIs are kills per minute, farm (souls) per minute, percentage of structure damage per minute, and team fights won per minute, where a team fight is one engagement in which 3 or more players of the SAME team die, either team (USER corrected the wording at once: "Where 3 or more players on one team die"). Scattered deaths in unrelated encounters do not count. All rates are per GAME minute.
