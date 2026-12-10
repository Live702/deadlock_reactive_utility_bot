**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.27-14.08
**Updated:** 2026.11.27-14.08
**Purpose:** Record USER's replay-review tuning rulings: the side-camp oscillation in run 88, and the stickiness and kill-preference rules that fix it.
**Audience:** Every instance building or reviewing camp choice, target choice or decision stability.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: decision
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: USER voice in n3 chat 2026.11.27 about 13:59-14:08, while watching the run 88 replay
RM.trace.derives: 2026.11.27-13.08_user-thinking_sticky-jungle-camp-completion.md
RM.trace.derives: 2026.11.27-13.20_user-thinking_deadlock-phase-meta-fab.md
```

# Replay tuning: oscillation and kill preference

## How this review works

USER watches a replay and names inappropriate or poorly tuned behaviours. We implement fixes, run another game, and USER checks the new replay to see whether each behaviour is corrected.

## Behaviour 1: side-camp oscillation (run 88)

On Amber's left side lane, from 2:04 to 2:15 game time, the Amber bots oscillate on the side camp. The lane is defined as follows: standing at Amber's side and facing the enemy base, mid is on Amber's right. A bot appears to want the camp, cannot make up its mind, and returns to the wave. One of the two Amber bots changes its mind about ten times in that window.

This is jank. A player may walk toward something and back once if they change their mind. A player changes their mind more than twice in under 1% of cases. Choosing, changing mind and leaving is normal. Choosing, leaving, returning, leaving and returning again does not happen.

## Fixes USER asked for

1. **Camp stickiness.** Once the bot has dealt 25 damage to any creep of a camp, it strongly wants to complete that camp. It resists leaving, but leaving is still possible.
2. **Anti-oscillation.** At most two changes of mind on the same choice in a short window. Returning to a choice just abandoned is strongly penalised.
3. **Later clean-up stays allowed.** The penalty must not stop a bot returning to finish a camp after the situation has changed, for example after it left for a fight and the pressure has gone. The reactive utility decides that return as normal.

## Two separate problems

USER separates them. The rapid oscillation is classic reactive-utility oscillation: an independent weighting issue that needs its own fix (fix 2 above). The elimination preference does not prevent it. What camp stickiness and the elimination preference produce is that there are no **pathological camp interactions**: no shooting a camp without killing anything, and no walking away from a creep that is about to die.

## Kill preference (global stickiness)

USER frames these as guidelines for tuning the weights and for understanding a **global elimination preference** that every unit experiences. They are not exact numbers.

Players prefer kills of every kind: on players, towers and jungle creeps. While focusing one creep, a player wants that creep dead before leaving, even if they cannot take the whole camp. Preference spikes at each kill in progress. If a player can achieve the elimination of a unit or structure, they almost always prefer it, because damage that does not end in an elimination is very often doing nothing.

- **Creeps and camps.** There is no point shooting a jungle camp without killing at least one creep. The same holds for troopers. USER's example of what a human would never do: deal 30 damage to one creep while walking away from the camp. The only value of a camp is killing it. Partial damage has no utility, and it can actively help the enemy: if conditions change and the enemy pushes up and takes the damaged camp, all the bot did was assist the enemy in taking its own camp. Two further costs: the bot takes damage from the camp for nothing in return, and an unfinished camp delays the camp's respawn. So a player almost always finishes the camp they start.
- **Structures.** For a Guardian or a Walker, the kill usually takes several engagements, so the damage comes in chunks. Each chunk still counts toward the kill.
- **Players are the exception.** Damage to an enemy player has value without the kill. Poke out-trades them, wards them out of the area being controlled so farming and structure damage can continue, and leaves them unhealthy for an upcoming fight.

## Lane naming

USER names the lane of behaviour 1 "Amber left of mid". Seen from the other side it is "Sapphire right of mid": the same physical lane, lane 1 in our logs (n6's geometry). **Pathological** is USER's term for AI behaviour that makes no sense at all.

## Behaviour 2: face-tanking (run 88, 3:40)

From 3:40, a Sapphire Infernus face-tanks on Amber left of mid. USER has not yet described what it was tanking.

## Behaviour 3: river rotation (run 88, 4:54)

From 4:54, a Sapphire laner on Sapphire right of mid makes a pathological rotation into the river. It looks like a rune attempt, although our rune options were off for this stack. It spends a long time in the river failing its pathing, starts pathing back toward lane before 5:20, and is back in lane at 5:20. USER first found it an interesting emergent behaviour, then judged it very strange pathological behaviour with no fathomable reason: if it was a rune attempt, it was not a correct one. The bot could never have pathed to a rune that way: it did not have the movement to get out of the river canal. At 5:54 it repaths to the same location, runs down the river and repeats the exact same behaviour, jumping on the sandbags. This time it makes it up and keeps running toward mid. By 6:06 it appears to change its mind and runs through its own friendly jungle, then leaves a jungle camp. USER calls this completely paradoxical. By 6:13 it is running toward mid again, through another friendly jungle camp, gets stuck, runs on, and by 6:19 is running back. By 6:27 it has spent time awkwardly pathing on a bridge in a way USER does not understand, basically looping on the bridge incorrectly. At 6:33 it shows more weird looping pathing. It then returns to lane, is back by 6:37 and is participating in lane by 6:42. USER: if that was all emergent utility scoring, they have no conception of how it could have occurred. n4 is checking the logs to see whether our utility or Valve's native brain chose it.

n4's log diagnosis (14:20, supported, not tested): it was not a rune attempt. Two Sapphire bots made the trips (4:54 and 5:54). Both were our FarmCamp choice, sent to a camp near mid about 5,300 u from their lane while still in LANING, which breaks the FAB (laning opens only the side camp). Valve's movement executor walked the goal, stalled at a river ledge directly under a rune site at rune spawn time, and Valve's own lane push later took the bot home. The 6:06 "change of mind" was our FarmCamp and LanePresence flip-flop. Fix C restricts laning camps to the lane's side camp.

## Behaviour 4: tower dive (run 88, 7:04)

By 7:04, one of the Sapphire right-of-mid laners has decided to tower dive. It is playing behind both Amber left-of-mid laners, having walked past them, close to the tower, without its wave, while both Amber laners are at full HP. USER: pathological, and entirely inappropriate. It takes tower damage, the Amber laners let it leave without killing it, and it is back playing lane by 7:14.

n4's diagnosis (14:22, supported): the diver is the same Sapphire bot as behaviour 3 from 5:54. Our utility had chosen FarmCamp, but Valve's own lane-push schedule held control for about 7 s and walked it into tower range (fix D). Our danger penalty hit every option equally, so it did not make retreat win (fix E). The Amber laners had no fight option in LANING, although the FAB makes "fight an enemy I can beat" always open, and the diver never registered as a threat (fix F).

## Behaviour 5: oscillation, then river movement (run 88, 12:19)

From 12:19 on Amber left of mid there is a bit of oscillation, then a paradoxical movement toward the river again, possibly rune-related (unclear). Both Sapphire right-of-mid laners path toward mid in the river, for no apparent value. Both wander around the river and then their own friendly jungle. By 12:41 one of the Sapphire laners has pathed back to lane, while the other Sapphire right-of-mid laner is largely pathing in circles on the bridge (as in behaviour 3), to no avail. At 12:50 it begins its return to lane, and by 12:54 both laners are back in lane. USER cannot explain it at all: the same pathological behaviour as behaviour 3. n4's diagnosis (14:26, supported): the same far-camp FarmCamp trigger as behaviour 3, on both bots at 12:22 (fix C), plus a second failure on the way back: Valve's route to lane makes no progress for 16 s while our movement handover flaps between three schedules (fix D).

## Behaviour 6: no tower defence (run 88, from about 15:22)

The Amber left-of-mid laners do not choose to defend their tower. They flee, and the tower takes substantial damage. At 15:22 a Sapphire wave approaches the Amber Guardian while an Amber left-of-mid laner is not even 15 m from the Guardian.

**Rule (USER):** laners should have a big preference for catching the wave in defence of a structure.

- A laner plays with its structure the same way it plays with its wave: to defeat the enemy wave.
- A player always wants to defend a structure and to catch and destroy a wave. Both are very highly desirable actions.
- The only exceptions are when the bot would immediately die for doing so: it is very low (under about 3% HP, where enemy troopers would kill it), or it is very diveable by an enemy player.
- In that situation the only things to fear are the tower being destroyed and being killed by enemy players. The chance of dying to troopers is so low that it is rarely considered, unless the bot is at about 1% to 3% HP.
- Playing with a structure is at least as good as playing with the wave. Structures are like better waves: they do not move, so they cannot push the lane up or provide aggression, but once the enemy wave has pushed up to the tower, the tower assists and gives far better defence than a wave. The comfiest spot a laner can be is just behind a defensive structure. USER's ranking of the comfiest spots in the game, safest first:
  1. standing under your own Walker;
  2. standing just behind your T3s in base;
  3. standing just behind a Guardian;
  4. standing behind your own wave (less comfy than any structure).

  Strength as a position: Walkers are strongest, T3s second, Guardians third, waves least. But a wave is dynamic: you can push with a wave, and you cannot push with a Guardian. If you could push with a Guardian or a Walker you would always stand with it. T3s are asymmetric: they are good mainly because of the base geometry, and by the time they come into play they are weaker than a Walker. So the bot needs a stickiness where it is happy to stand with a structure, to defend it and catch the wave there, but not so happy to stay that it never provides aggression. Once the enemy wave is cleared, it makes sense to push up with its own wave as that wave extends beyond the structure. Unless the bot is under immediate threat of death AND the structure is extremely low, there is almost no reason to leave a structure and let it take the aggro. Behaviour 6 at about 15:22 is the example.

**How USER would model it.** As SAFE POSITIONS. Playing with the wave is just one of several safe positions, and one of the safest is a fairly healthy structure. Desirability as a safe position: Walker most, then T3, then Guardian, then the wave least. The point is to understand, in reactive utility terms, why a player chooses to stand there. Separately, the player has a secondary objective of defending the structure, much like any of their other objectives: they should try to target anything that is targeting a structure, specifically to reduce the DPS the structure is taking.

**Structure defence rule (USER, exact):** when a structure is receiving damage, the bot responds by focusing the highest-DPS threat to that structure, with the intent of reducing the damage to the structure to zero. To choose among threats, the bot looks at its time to kill (TTK) for each one and prioritises by the ratio of the threat's DPS on the structure to the bot's TTK on it. The bot's role is to reduce the damage the structure receives by eliminating the threats to it. This is core to the defensive posture.

**In base too.** The same rule applies in base. A bot defending base against attackers trades off two reactive utility equations: reducing the harm to a structure such as a shrine, and fighting an attacker out of the base. The desire to fight that unit trades off how killable the unit is against how much the bot is assisting in a fight, and how easily it can survive in that fight.

## Behaviour 7: base defence (run 88, by 20:32; start time to be confirmed)

USER left Amber left of mid to describe an equally pathological behaviour in base, rooted in very similar decision-making. By 20:32 it is under way; it begins earlier.

Two Amber bots are attacking the Sapphire base, and Sapphire does not peel to defend. A Sapphire laner even exits its base while two enemies are inside and its shrine is taking damage.

**Rules (USER):**
- Base defence is always the highest objective. Everyone stops what they are doing to defend base, always.
- The shrine is the most valuable defensive structure in the game, and it is protected with absolute preference.
- In behaviour 6 the bot and the structure were both at full HP: no danger of the bot being killed and no danger of the structure being destroyed. Walking away from a structure it could defend, rather than catching the wave, is purely pathological.

## Advanced meta (for later)

USER noted an advanced meta to employ at some point, not now: in an ENEMY camp, intentionally leave the least valuable creep undamaged, so the enemy camp's respawn is delayed. This is the deliberate exception to finishing the camp you start, and it applies only to enemy camps.

## Keep

USER liked a Sapphire bot pushing onto Amber's camp just before 2:39 as emergent behaviour. The fixes must keep that possible, while still preferring kills and stickier camps.

## Status

Recorded rulings only. n6 is diagnosing the cause of the run 88 flips from the logs. No code has changed and no run has been launched for these rulings.
