**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.26-03.43
**Updated:** 2026.11.26-03.43
**Purpose:** Preserve USER's overnight goals (2026.11.26, 03:20 to 12:00), the jank doctrine and the stretch target, so every agent works to the same bar.
**Audience:** n1, n2 and every agent tasked overnight; USER at the noon review.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: decision
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: USER voice 2026.11.26 about 03.18-03.43, recited back and confirmed in parts; companion to 2026.11.26-00.33_user-thinking_command-strategy-exploration-and-debt.md
```

# Overnight goals, jank doctrine and stretch target

## Jank doctrine
**Jank** is any behaviour with **no possible upside** given the bot's current capabilities. It is not "risky behaviour": risk has an upside, jank never does.

Blatant jank (fix, no debate):
- being lasered in the face by a turret or Guardian;
- walking under a tower and getting heavy-meleed and stunned;
- standing in fire or any damage zone;
- walking into a wall;
- jumping in place;
- turning away from a known enemy to look at nothing;
- face-tanking structure DPS;
- dying to neutrals, jungle creeps or the mid boss;
- starting Sinner's Sacrifice, or any camp, without enough health to finish it, or staying until it kills you.

The team identifies and remediates jank itself. USER is the cross-check, not the detector.

Every fix carries a **fidelity check** against the previous run: reactivity, aggression, speed and fluidity. A fix that makes the bot slower, more passive or stiffer is flagged.

Each item is classified:
- **blatant:** fix it;
- **borderline:** a plausible upside exists in context; make it contextual and occasional, and list it for USER with reasoning;
- **humanlike quirk:** keep it.

**SME tuning** (USER as SME; tunable, not hard-coded):
- **Hot stove:** any incoming DPS of 30% or more of max HP per second triggers an immediate involuntary flinch away, and the zone becomes off-limits until it is safe.
- **Walker slam:** maximally avoided.
- **Positions** are scored by net value over a short horizon (damage dealt minus damage taken, including retreat and heal time), not by instantaneous DPS.

## Decisions
- **Aim:** Valve's aim, through n8's adapter, is the demo path. Our homebrew aim is a learning-only track (n4).
- **Movement:** the movement adapter (from Native B) must **match or beat Valve's movement executor** on jank and fidelity in a matched run. Otherwise both teams use Valve's movement for the demo, and ours continues in development.
- **Scope:** left click only and no buying, except the **Restorative Locket**. Every bot buys it when it can and uses it as a utility choice (lower HP and higher incoming damage raise its value). First prove **LOCKET-1**: one bot farms troopers alone, walks to the shop, buys the locket (earned souls, no grant), then casts it. It is time-boxed; drop it if intractable.
- **Queued for USER at noon:** the Deadworks bridge patch to enforce left-click-only.

## Stretch target (the ideal final state)
A full game, start to finish:
- an Infernus in every lane on both teams, each playing with its wave and responding to enemy pressure and tower damage;
- each bot buys and uses the locket;
- optionally, farming side camps and taking runes via the zipline (no vent tech needed);
- once multiple Walkers fall, optionally the mid boss, or pushing the base: kill the shrines, drop the Patron, destroy the Patron;
- optionally, contesting the Rift.

All of it as soft utility and jank-free. The morning report separates what was demonstrated from what is unfinished.
