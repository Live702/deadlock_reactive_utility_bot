**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.25-00.28
**Updated:** 2026.11.25-00.28
**Purpose:** Preserve USER's six clarified roaming rules and their precedence over the earlier phase-transition defaults.
**Audience:** USER, n1, n2 and n5 implementing or reviewing phase transitions and walker defense.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed Author root path required by the header interface)

```tags
RM.doc.kind: user-thinking
RM.lifecycle.stage: decision
RM.prov.author: from 2026.11.24-18.26_deadlock-bot-mod-v1_3_codex_servitor_voice-agent|
RM.prov.grounding: USER's 2026.11.25 typed ruling relayed by n1 at 00.26.22; verbatim wording preserved; n1 interpretations identified
RM.prov.supersedes: earlier last-standing-count interpretation for roaming; affected portions of the original meta remain preserved as prior dictation
```

# When roaming opens

USER's six rules below refine the [Deadlock meta](D58_2026-11-24-21-01_user-thinking_deadlock-meta.md). They replace the open “among the last standing” question and its provisional count. The bot may alternate farming elsewhere with returning to catch lane waves; opening roaming does not imply abandoning its lane permanently. Lifelike behavior remains the acceptance goal.

## USER wording

USER ruling relayed by n1 (original mail reference, not included in this handover: `command/mailbox/to-codex/2026.11.25-00.26.22_claude-command-1_667259.md`), 2026.11.25. Spelling and wording are preserved:

> roaming opens when 1) you have defeated enemy guaridan, pushed wave to within 30m of tower or are otherwise concerned about pushing up. you then leave to farm. returning to catch wave. until all other teams have begun roaming. 2) your guaridan is destroyed, you walker is not under threat. wave is at least to river. It is not a desirable resource trade to try to take enemy guardian. 3) 1 but both enemy and freindly gurdian are down. 4) both other lanes have entered roaming (i.e. your presence is now more valuable fighting/contesting objectives) 5) a walker other then yours is threatened and less then 2 people are defending. no was is withing 30m of your walker (aka a wave is 'crahsing' into your walker). no hero is actively adancing on your walker. 6) around the 15m mark, roaming becomes highly more attractive. around this point in the game, guardians becomes substaintially less valuable as their TTK/DPS is greatly reduced reltaive to farm.

## Implementation reading

The following organizes N1's structured reading of the ruling. Where it interprets shorthand or typos, that interpretation is attributed rather than substituted into USER's quotation.

1. **Enemy guardian defeated.** After destroying the enemy guardian, push the wave to within 30 metres of the next enemy tower, or stop pushing when further advance is concerning. Leave to farm and return to catch waves, continuing that cycle until the other lanes have begun roaming. N1 interprets the next tower as the Walker, and “other teams” as “other lanes.”
2. **Own guardian destroyed.** Roaming opens when the own guardian is gone, the own Walker is not under threat, the wave has reached at least river, and attacking the remaining enemy guardian is not a desirable resource trade. Preserve these combined conditions.
3. **Both local guardians destroyed.** USER gives the first rule again with both guardians down. Preserve the farm and wave-return behavior rather than treating a destroyed friendly guardian as permission to ignore lane pressure.
4. **Both other lanes roaming.** Roaming opens when both other lanes have entered roaming, because the hero is more valuable in fights and objective contests. This replaces a rule based merely on a count of surviving guardians. Phase state remains per hero; how a lane's roaming state is aggregated must be recorded as an implementation choice.
5. **Another Walker needs defense.** Rotate when another allied Walker is threatened and fewer than two allies defend it, provided no enemy wave is within 30 metres of the own Walker and no enemy hero is actively advancing on the own Walker. N1 reads “no was is withing” as “no wave is within” and the local threat as hostile. The own-Walker safety conditions qualify the earlier broad walker-defense priority; they must not disappear from the rotation test.
6. **Around fifteen minutes.** Make roaming substantially more attractive as Guardians become less valuable relative to farm and hero strength. This is an approximate change in strategic value, not an exact native engine lock or automatic simultaneous phase switch. N1 proposes a time ramp; its shape and weights remain developer choices.

## Units and remaining implementation choices

N1 interprets **30m as 30 metres** and **15m as fifteen minutes**. Establish the metres-to-engine-units conversion from native data or HUD sources before applying the distance threshold. Do not treat 30 metres as 30 engine units or silently choose a conversion.

Threat windows, defender-counting regions, “actively advancing,” concern about pushing, desirable resource trade, lane-level roaming aggregation, distance metrics and the fifteen-minute ramp need explicit implementation definitions. Label chosen values as development defaults under the standing best-judgement authority; do not attribute unstated numbers to USER. Record the evidence and inputs for each decision.

## Ticket reconciliation

N2 owns the revisions to 016 and 030 for phase transitions, 020 for cross-lane Walker defense, and 017 where the farm and wave-return cycle applies. Do not keep the old “last standing” count as an additional mandatory trigger. Retain the wider three-phase model and original dictation; this addendum governs these clarified conditions. The changes do not interrupt the current runtime priority.
