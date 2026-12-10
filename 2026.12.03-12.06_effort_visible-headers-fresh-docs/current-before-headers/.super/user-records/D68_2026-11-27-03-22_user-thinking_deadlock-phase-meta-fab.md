**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.27-03.22
**Updated:** 2026.11.27-03.22
**Purpose:** USER's phase meta for the reactive utility, written in FAB: which phase a hero is in, where is safe, and which options each phase opens.
**Audience:** Every instance building or reviewing the utility's phase gate, considerations or scoring.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: decision
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: USER voice rulings in n3 chat 2026.11.27 02:58-03:21 ("You can use FAB to model it"; "two walkers have fallen, is ending phase"; "buy items would be always"; "from eight hundred souls"; "only relevant at item cost increments"; "roaming also adds sinners if health is above what sinners would kill"; "Let's add that as FAB meta document")
RM.trace.derives: 2026.11.24-21.01_user-thinking_deadlock-meta.md
RM.trace.derives: 2026.11.25-00.28_user-thinking_deadlock-roaming-rules.md
```

# Deadlock phase meta, in FAB

USER confirmed this tree on 2026.11.27 at 03:21 as the phase meta for the reactive utility. Game phases are the implementation strategy. Each phase unlocks a set of considerations, the utility scores every unlocked option, and the bot does the best one. Weights are not set here.

Ending retains the roaming options. Side camps and runes remain options in every phase after their respective timed unlocks, whenever available.

Where this tree differs from the earlier meta, this tree wins. Ending opens when two Walkers have fallen, replacing "one or two Walker losses". The side camp and rune are open in every phase rather than in laning only. Buying is always open.

```
Which phase am I in?
├─ two Walkers have fallen → ENDING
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
│  └─ split push
└─ ENDING adds
   ├─ mid boss
   └─ push to the base, shrines and Patron
```

## Terms

- **My lane is won or lost** abbreviates USER's roaming rules 1 to 3 and 5 in `D59_2026-11-25-00-28_user-thinking_deadlock-roaming-rules.md`. Those rules give the exact Guardian, wave and Walker conditions. Rule 4 is "the other lanes are roaming". Rule 6, around 15 minutes, raises roaming scores and is not a gate.
- **Safe** follows USER's 03:10 framing. The safe area is behind the line of scrimmage or near enough teammates, and it shrinks with the enemy's farm lead and with the believed enemy positions and arrival times.
- **Sinners** is USER's term. It most likely means Sinner's Sacrifice. n8 confirms the native entity and its damage on build 6875 before anyone builds it, and no other object is substituted.
- **Buy** scores only when unspent souls reach the cost of the next item in the prescribed build. Below that it is not a candidate.
