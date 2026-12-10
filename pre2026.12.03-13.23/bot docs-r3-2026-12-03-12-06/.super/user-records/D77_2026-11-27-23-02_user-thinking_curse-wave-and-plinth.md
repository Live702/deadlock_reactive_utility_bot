**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.27-23.02
**Updated:** 2026.11.27-23.02
**Purpose:** Record USER's rulings on curse-wave evacuation and the shrine plinth position, given while watching run 104.
**Audience:** Every instance building or reviewing the base assault and its emergencies.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: decision
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: USER voice in n3 chat 2026.11.27 about 22:59, relayed by n3 at 23:00 and 23:00:57 (shrine mantling and curse-wave reaction "still missing in 104"; "immediate 100% reaction except stun for BOTH shrine and phase2 pit"; "do not drop the requested plinth-position behavior")
RM.trace.derives: 2026.11.27-14.42_user-thinking_deadlock-phase-meta-fab.md
```

# Curse-wave evacuation and the shrine plinth

USER watched run 104 and found two MVP behaviours missing: bots did not get onto the shrine plinths, and they did not evacuate from curse waves.

## Rulings

1. **A curse wave gets an immediate reaction, every time.** That covers the Patron's phase-2 pit and the shrine. The only exception is a bot that is stunned. The reaction is not a utility choice that can lose to another option. It is an emergency: get outside the wave's radius now.
   USER's reason (about 23:04): the curse removes primary fire, abilities and stamina, so no player would ever choose to be cursed. Staying in the wave is "genuinely untenable".
2. **Bots stand on the plinth during the shrine assault.** This stays, even though the game's damage rule does not require the plinth.

**Refinement (about 23:05):** USER framed the curse reaction as something the one formula should produce, not a special rule. A sufficiently descriptive reactive utility weighs the DPS done to enemy players or structures against the incoming DPS. Weighted accurately, it always chooses to exit, because the exit path is at most about 15 m and the wave is highly telegraphed. USER then clarified (about 23:03) that it need not live in the utility itself: "It can simply be that you're able to detect the curse wave incoming through the game state, and then" exit. So the build is a direct override. It detects the curse wave from game state, preempts every ordinary objective except a stun, steps out to beyond the radius at once, and returns to the objective after the wave.

## Why it was missing (from n3's reading of the run 104 source)

- The curse exit was an ordinary ending candidate, scored as the original candidate minus travel cost, so it could lose selection.
- The plinth stand kept the bot's own height before snapping to the nav mesh, and checked distance only horizontally (400 u). Nothing ever climbed onto the plinth top.

## The fixes in hand

- n6 builds the curse-wave evacuation as a direct override under `N5_CURSE_WAVE_EMERGENCY`, per USER's 23:03 clarification. Its receipts record detection, the command, the position 3.5 s later and the damage taken.
- n4 builds the plinth-top stand in 3-D, with n8 checking whether the plinth top is on the nav mesh or needs a mantle.
