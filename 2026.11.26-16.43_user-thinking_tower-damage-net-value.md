**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.26-16.43
**Updated:** 2026.11.26-16.43
**Purpose:** Record USER's ruling that bots may take tower damage when the trade is worth it, which replaces the "zero tower hits" gate.
**Audience:** n1, n2 and every agent who builds or judges bot tower behaviour.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: decision
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: USER voice 2026.11.26 about 16.26-16.43, while watching bake-off (a) on 6871; companion to 2026.11.26-03.43_user-thinking_overnight-goals-and-jank.md
```

# Tower damage is a trade, not a taboo

## What USER saw
While watching bake-off (a), run 36 on 6871, USER said Sapphire was "much too fearful" and was "failing to do any damage to tower even when it has wave". USER suspected over-tuned tower fear.

n2 then measured guardian damage dealt per bot, against the pure-Valve reference:

| | Our bots (all 6) | Valve's bots |
|---|---|---|
| Guardian damage dealt per bot | 0 | 428 to 1,841 |

The cause is supported but not yet tested. It is our tower weighting:
- the scoring's tower-exposure cost;
- our own "tower 0" acceptance gate, under which any structure hit fails a run.

## USER's ruling (verbatim, 16:42)
> "Yeah, yeah, the bots are allowed to take damage from tower. It's about what they're gaining for that damage. It's like the damage taken both should be considered in aggregate and the DPS they're receiving should both the bot should be reactive both to the current DPS they're receiving as well as like how much total damage they've taken in exchange for what they think they're accomplishing."

## What follows
1. **Retire the "tower 0" gate.** It was our own over-strict reading of the jank doctrine. The doctrine bans being lasered by a turret or Guardian and face-tanking structure damage, not every tower hit.
2. **Tower damage is jank only when nothing is gained for it:**
   - no wave tanking;
   - dives that cannot secure the kill and still escape with about 10% HP (see the tower-dive section);
   - face-tanking with no objective progress.
3. **The utility reacts to two things:**
   - the current incoming DPS (the hot stove stays);
   - the aggregate damage taken, set against the value being gained (tower damage dealt, wave progress, kills).
   It backs off when that exchange stops being worth it.
4. **Candidate (e)** (n4, `d4a8a6a`, tower pressure with the wave) is released to run. The aggregate-exchange accounting is the follow-up build.

## Kill confirmation and the tower dive (USER, about 16:44)
- Bots should **highly prefer kill confirmation** on heroes and on towers.
- The model is **the classic tower dive.**
  - Diving a low-HP enemy hero under its tower is very appealing when the bot calculates it has the DPS to secure the kill, even if the bot ends at low HP.
  - **Never trade your life for a kill.** "Basically never the case that you would choose to sacrifice yourself to get a kill; that's usually considered incorrect."
  - **The dive is worth it when the bot calculates it can kill and still escape** with at least about **10% of its HP**.
- In utility terms, the dive is scored by three things together:
  - (a) the projected time to kill versus the target's effective HP;
  - (b) the projected damage taken from the tower and defenders during the dive and the escape;
  - (c) the HP remaining at a safe position, which must stay above about 10% of max HP.

## Good versus bad trades (USER, about 16:45)
- Going in (diving) for the kill is usually worth it when the bot has **high confidence of securing the kill**.
- **A bad trade is one in which you take more damage than the enemy takes.**
  - Walking under the tower and receiving more damage than you deal to the enemy accomplishes nothing: you traded more of your HP than you removed from theirs.
  - Going in for a small amount of damage and coming out on the wrong side of that exchange is incorrect.
- **Scoring:** for any engagement, including under a tower, the trade value is the damage dealt minus the damage taken, plus the value of objectives secured (kills, tower damage).
  - A negative trade with no kill or objective is jank-adjacent. It should be avoided, not merely accepted.
