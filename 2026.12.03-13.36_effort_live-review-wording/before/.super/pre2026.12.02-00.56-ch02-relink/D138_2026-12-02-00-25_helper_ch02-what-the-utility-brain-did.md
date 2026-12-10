**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-00.25
**Updated:** 2026.12.03-11.22
**Purpose:** Chapter 2 of the handover story: what our reactive utility brain did in game, and what the records do and do not show about it.
**Audience:** The receiving developer who inherits the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: in-review
RM.prov.author: n9 (Claude Sonnet 5.5, bound servitor), from the reviewed evidence page 2026.12.01-23.16 with n2's fixes L1 to L4
RM.prov.grounding: n5's utility-input-coverage research on runs 43 to 48, n4's run-6 combat-admission diagnosis, the 2026-11-26 run-number map, the first-party stalled-effort testimonial, and chapter 1 of this package
```

# Chapter 2: What the utility brain did

Labels are the package scheme, stated in the README: **TESTED** is a game run, or a count on its logs, by a script the team ran. **SUPPORTED** is code, commits, offline tests or team notes, not recomputed here. **UNKNOWN** is not in our records. This chapter is thin on outcomes, and it says so: our records for the utility runs are mostly about what was logged, not about how well the bots played.

## 1. What the chapter does NOT cover
1. I did not read the user-thinking files, the homebrew pathing and aim histories (chapters 3 and 4 hold those), or the per-run results of runs 5 to 149. A claim about a run in that range is UNKNOWN here unless it is cited below.
2. Outcomes of runs 43 to 48 (wins, matches against Valve's bots, which candidate was stronger): UNKNOWN. The reports I read measure logging coverage, not play strength.

## 2. The runs 43 to 48
The runs were numbered as one linear chain on 2026-11-26 (SUPPORTED, n1's naming map and the manifest commits).
1. Run 43: bake-off candidate (a), the code of run 36 (commit 615372d).
2. Run 44: candidate (b), plus the retreat fix (ec55d3c).
3. Run 45: candidate (c), plus the less-cautious fix (891a430).
4. Run 46: candidate (e), plus the tower push, TowerWave flag on (d4a8a6c).
5. Run 47: the run-5.5 build (824f8ac).
6. Run 48: run 36's code with one side on our walking and aggressive, the other on Valve's walking and cautious (60e202b).

## 3. What the logs show (TESTED, n5's measurement, one run each, measurement only, no replay)
1. The six runs hold 84,501 observed completed actor-decisions.
2. No run recorded a complete dynamic utility-input frame: 0 percent in every run. A bit-for-bit replay of our utility decisions from the logs is not possible.
3. The three activity scores, with their validity, reason and contribution packets, are recorded at about 100 percent of the surviving decisions in every run. This SUPPORTS a narrower after-the-fact check of the final scoring step. It does not show that perception, target choice, positioning or parameter state would recompute the same scores; the report says so itself.
4. Weak or absent: own position at the same tick for about 34 percent of decisions (4.5 percent in run 47); own health 1.6 percent; the full target list, the full positional-scorer inputs, route state, hold history and live parameter state: 0 percent in every run.
5. Trace rows were lost in runs 43 to 47 (1,363; 54; 9,066; 134; 8 rows), so their percentages hold for the surviving rows only. Run 48 lost none.
6. Souls, buying, abilities and camps are not inputs to this decision path (SUPPORTED, the report's scope).
7. This says what we logged of our own utility brain, not how well it played.

## 4. What USER and the records judged about play
1. Run 48 (TESTED as a human observation, not a measurement): USER judged our Amber side worse than run 36, with missed wave advances and jumping in place. Source: the modular-bot plan record, as cited in chapter 1. This is the one negative judgment on record for the 43 to 48 line.
2. Whether any of runs 43 to 47 beat a Valve bot, won a match, or looked lifelike to USER: UNKNOWN in the reports I read.
3. The hybrid run 5 (our utility with Valve's aim, 2026-11-26) is a separate record, and a team note says USER called it lifelike (SUPPORTED, a team note, not recomputed). It is not one of runs 43 to 48.
4. Full games under the option-B brain are covered in chapter 1 (runs 109, 125, 127, 130, 133, SUPPORTED there).

## 5. A combat-admission finding (run 6, n4)
1. TESTED on two run-6 server logs, hash-verified: the zero candidate count in the observer cost record was a soul-pickup count, not combat candidates. Combat candidates were 113 and 106 leash-plan candidates.
2. TESTED: the failure seen was enemy line-of-sight admission. The audited samples hold only team-known ally and public-map structure sources, and raw snapshots show enemy troopers nearby (nearest 163 and 483 units), so a blanket lack of targets is ruled out.
3. SUPPORTED, not proven: foot-point tracing, the trace mask and a quota cap (269,267 and 404,871 quota-capped calls) as plausible causes. The report says the exact blocker was not established. The commit added diagnostic counters only and does not claim restored target selection.

## 6. A lesson about our own bars (process)
The first-party stalled-effort testimonial (2026-11-25) records that agents stopped on a pass bar they wrote themselves (89.63 percent against 90 percent, two seconds short on a laning check). It is a SUPPORTED account, a source and not a measurement. The point for a developer taking over: several of our pass bars were proxies, not USER's own criteria. The testimonial calls the day's laning bot "run 44", which is an earlier numbering than the linear chain above; do not mix the two.

## 7. Unknowns, stated once
1. Play strength of runs 43 to 47 against any baseline. UNKNOWN.
2. Results of runs 5 to 149 other than those cited here and in chapter 1. UNKNOWN to this chapter.
3. Whether the utility-input gaps in section 3 were closed after run 48. UNKNOWN.

## Navigation

1. [Previous: The goal: a reactive utility bot that follows the meta](D137_2026-12-02-00-25_helper_ch01-goal-and-reactive-utility.md)
2. [Contents](D136_00_README.md)
3. [Next: Our own pathing and movement, 3a: what we built, the attempts, and why they were set aside](D139_2026-12-02-00-25_helper_ch03a-homebrew-pathing-and-movement.md)
