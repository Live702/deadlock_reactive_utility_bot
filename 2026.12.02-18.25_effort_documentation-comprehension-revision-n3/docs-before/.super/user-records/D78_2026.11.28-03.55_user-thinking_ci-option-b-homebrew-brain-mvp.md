**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.28-03.55
**Updated:** 2026.11.28-03.55
**Purpose:** Record USER's option B: the MVP deliverable, the reactive utility requirements, how they relate to the engine, Deadworks and the decompile, and the deadline.
**Audience:** Every instance working on this root.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: decision
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: USER typed to n1, 2026.11.28 about 02:46-03:55 (option B chosen with n6; the MVP description; answers 1, 4, 5, 6, 7, 9; soul orbs back in; "reoath all, reset your mailbox, and go ... working and demoable by 1330 28th")
RM.trace.derives: 2026.11.27-14.42_user-thinking_deadlock-phase-meta-fab.md
RM.trace.derives: 2026.11.27-23.02_user-thinking_curse-wave-and-plinth.md
RM.trace.derives: 2026.11.27-22.54_user-thinking_test-run-speed.md
```

# CI: option B, our homebrew brain

## Deadline

The deliverable must be working and demoable by **13:30 on 2026.11.28**. USER expects a laning bot within about 1 hour of go and full current functionality restored within about 3 hours. USER authorised building, and using test runs as needed, provided the time is used efficiently.

## Intent

A reactive utility AI brain plays a full 6v6 Infernus match. It convincingly and appropriately emulates average humanlike play, shows no jank, and reacts to threats and opportunities in line with USER's guidance and the meta FAB.

Valve's bot brain is OFF. Our brain owns every decision a player makes: movement, target, aim and fire. Valve's aim feel is rewritten in our plugin from the decompile description.

## The match USER expects

- **Laning.** Play with the wave and take the side camp. Play aggressively, but never face-tank a Guardian: do not enter its range unless our wave is tanking it. Capitalise on low enemies and get kills. Use the wave as cover to do big tower damage whenever possible, until the lane is won.
- **Roaming.** Roaming starts after breaking the Guardian or on the 15 / 17 / 23 minute timeline, whichever comes first. It covers:
  - stealing the enemy jungle;
  - pathing through the jungle for a mix of camps and boxes;
  - taking every box within 2 m;
  - pushing out waves and crashing them into the Walker;
  - doing big Walker damage whenever possible;
  - playing with the team and focusing towers;
  - joining fights within 60 m.
- **After a Walker falls,** push out the wave.
- **Base.** Play with the wave to destroy T3. Jump onto each shrine's plinth and destroy both shrines, avoiding the shrine curse. Then attack the Patron while one or no defenders are in the pit; with two or more defenders in the pit, fight the defenders.
- **Defence.** Peel to defend our own Guardian, Walker, T3 and base.

## Priority order (highest first)

1. Base peel
2. Survive at 1/8 HP
3. Chase, kill and confirm targets at 1/4 HP or less
4. Defend the Walker
5. Defend T3
6. Defend the Guardian
7. Damage to structures
8. Farm
9. Damage to heroes

## Instant overrides, above the order

- the Patron's curse wave;
- the shrine's curse wave;
- Walker slams;
- tower fire.

Detect the hazard from game state, pre-empt every objective (except when stunned), step out at once, then return.

## In and out of scope

- **In:** soul orbs, taken and denied; ziplines.
- **Out:** the rune, the Urn, the mid boss and sinners.
- **n1 defaults pending USER:**
  - healing: break off to safety, and go back to base only if that heals faster;
  - buying: the prescribed item build;
  - distances: Source units treated as inches, so 60 m is about 2,360 u and 2 m is about 80 u.

## The reactive utility rules

- One formula. Each bot lists its open options every moment, scores them with one shared formula, and does the best one. Phases only narrow the open options. Distance, value and safety are the same everywhere, in one unit: souls or structure value per second of commitment.
- Fairness. Decisions use only what a human could know: team sight, native reveal rules and public information.
- Proof by outcome. Every behaviour logs what actually happened (position, damage, HP before and after), not only the decision label.

## The engine, Deadworks and the decompile

- **The engine.** Deadlock's Source 2 server holds the game's rules (damage gates, curse waves, vision, soul values). Our brain plays by those rules and never changes them. It drives each bot through its per-tick input (move axes, view angles, buttons), with no setters, grants or AP writes.
- **Deadworks** loads our C# plugin, FirstBot, into the isolated server (build 6882). It provides entities and their fields by name, hooks, traces and the input path. Any change to Deadworks itself, and any native hook, is USER-gated. Runs use the isolated copy through the fixed-path swap, never the live install.
- **The decompile** is n8's read-only analysis. It is the source for the native rules and for Valve's targeting score and aim model. We re-implement from the written description and never copy code. We use existing analysis only: no fresh import, because import hashes the binary. Valve's targeting terms fold into our one formula, using focus fire, with allies' DPS counted into time to kill.

## n1 ruling (04:17) under USER's "use its subroutines" direction

With the AI off, Valve's native mover (`brain.MoveTo` + `ApplyMovement`) may be used as a locomotion library. It turns a path into stick input, faces the bot while moving, and handles jump, mantle and stuck physics. Every decision stays ours: goal, target, aim, fire and buying. Native schedules are not used, so zipline boarding, riding and dismounting are re-implemented as ours. USER may overrule this.

## n1 rulings (05:25), pending USER

- **Locket.** It is not inserted into the prescribed build. The build stands as written, and the MVP does not name the Locket. The older "left click plus the Locket only" rule limits active use; it does not require buying a Locket. The Locket cast (e1fb462) stays behind its flag and fires only if one is ever owned.
- **Base peel below 1/8 HP.** Open for USER. The options are no, yes, or a middle ground: below 1/8 HP, a bot already inside its own base defends, but never walks in from outside. The middle ground is built and accepted behind `N5_BASE_PEEL_LOW_HP`, OFF.

## n1 reading (06:49), pending USER: ENDING is per side

ENDING's attack options (push to the base, shrines, Patron) open when two ENEMY Walkers have fallen or an ENEMY T3 is at half health. When our own Walkers or T3 meet the same trigger, it opens the base-defence posture instead, per USER at 14:45: "a T3 at half health ties directly to an immediate base-defence posture". The trigger is currently global, which sends the losing team after enemy shrines it cannot reach (J20).

## Buying status (06:07)

- **Tested.** No player-legit buying route exists on 6882 with the AI off. `buyitem` is a pawn client-command string, not a ConCommand. Run 112 tested `Server.ClientCommand` and it is a no-op on a fake client (SEEN 0; 15 of 15 attempts not acquired).
- **Until USER decides,** runs play with buying OFF and without the shop walk.
- **USER's options:**
  1. no buying;
  2. a Deadworks client-command callback (the smallest framework change);
  3. the native purchase patch.

  Options 2 and 3 are USER-gated.

## Acceptance

USER watches the match and judges it lifelike. Once B is stable, the same bots end the game natively. Kills, farm, structure damage and team fights per game minute are measured against Valve's own bots.
