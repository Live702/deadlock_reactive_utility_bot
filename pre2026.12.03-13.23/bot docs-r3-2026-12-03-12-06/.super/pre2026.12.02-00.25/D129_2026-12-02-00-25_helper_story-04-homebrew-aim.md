**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.02-00.25
**Updated:** 2026.12.03-11.22
**Purpose:** Chapter 4 of the handover story: our own aim, how far it got, what it stuck on and why Valve's aim is used.
**Audience:** The receiving developer who inherits the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n6 (Claude Sonnet 5.5, bound servitor) for n4 and n1; first-party review by n2 pending
RM.prov.grounding: bot code at code-r2 head bb8d7f0 (ValveAimMotor.cs header), the custom aim-sight research and run-6 diagnosis of 2026-11-26, the engine-lessons log, the run register, the handover state; corrections from n3's independent check; no new run was made
```

# Our own aim: how far it got and why it stalled

## What does NOT work (read first)

1. **Our own aim has never been shown to match Valve's aim in a game.** The feature matrix row 3.4 says final smoothing and recoil are "not measured". **Two records disagree on the values.** The handover state calls head-shot chance and shot error our guesses. The code header (`ValveAimMotor.cs` lines 3-22, below) says shot error 3 degrees and head chance 0 were set from n8's description and from Valve's 6882 settings read live in runs 105 and 109, and that only the threat and distance error scales (set to 1) are unauthored priors. I could not settle which is right from the records. Treat the values as **SUPPORTED parity by configuration, UNKNOWN as to fidelity**.
2. **Our aim has never driven a replica-control run.** The switch for our aim is `N5_B_AIM` and it is OFF by default. `ReplicaSeating.LaunchRefusal` refuses replica control unless Valve's aim is on (`N5_LEASH_NATIVE_AIM=1`). SUPPORTED, read in code.
3. **The sight and occlusion layer our aim relied on had open defects when the work stopped.** Sections below. Native validation of the custom firing sight was still pending when it was written (n4 research, 2026-11-26 01.35).
4. Numbers here are team figures I did not recompute (SUPPORTED) unless marked. I made no run for this chapter.

Labels (TESTED, SUPPORTED, UNKNOWN) are defined once in the README; this chapter uses exactly those words.

## Three different things called "our aim"

These are easy to confuse. Keep them apart.

1. **The earlier from-scratch aim and firing path (2026-11-25 to 11-26).** Our own firing authority, sight checks and view turning, written by us with no Valve model behind them. Code: `FirstBot/LeashFiringAuthority.cs` (first commit 73ff61d, 2026-11-25 22:24, "coupled leash motor, two personas and current-frame firing authority") and the custom firing-sight work (n4, branch `n4/custom-aim-sight`, commit c4addd6, 2026-11-26).
2. **`ValveAimMotor.cs` and the Option B aim (2026-11-28).** A re-implementation, in our own code, from n8's written description of Valve's aim in build 6882. It is neither the from-scratch aim (it copies Valve's structure) nor the exact native reconstruction (it is not a translation of Valve's code). Its header, `FirstBot/Decision/Motor/ValveAimMotor.cs` lines 3-22 at bb8d7f0, says so:
   1. "Re-implemented from n8's written description … No code was copied; constants marked n8 are from that description, **the others are developer priors because the authored difficulty values are unread**" (lines 3-5). That is the **reconstructed-model inputs** (turn rate 15 with yaw multiplier 10, reaction 0.75 s, shot error 3 degrees divided by 6 against non-heroes, fire cone 0.9) and the **developer priors** (the values Valve authors but we never read; threat and distance error scales are set to 1, line 22).
   2. "**ONE deliberate divergence**": Valve re-rolls the per-shot offset on every attacking update; ours re-rolls once the view has settled on the previous offset, "because a per-update re-roll is visible jitter (jank)" (lines 20-21). Same amplitude and distribution. **Note:** a later commit (9fce307, 2026-11-28) changed the roll to once per weapon cycle, so line 20-21's wording may be out of date; I did not re-check the logic against the comment.
   3. Defaults were set to match Valve's 6882 values as read live in runs 105 and 109 (lines 15-19). That is parity by configuration, not by shared code.
   4. Offline tests: `tests/BAim.Tests` (the feature matrix says 25 cases; I counted 22 test attributes in the two files, so treat 25 as the team's figure, not recomputed). In-game fidelity: **UNKNOWN**.
3. **The exact native C++ reconstruction (2026-11-30, branch `n1/aim-reconstruct`).** Valve's own aim-update routine reconstructed from the compiled code, bound to the live routine and compared against it offline. This is Valve's aim, not ours. SUPPORTED offline: three aim helpers equal bit for bit over 2,022,420 cases, and 197,838 of 197,838 completed calls on the aim-update rebuild (n3, handover state). Whether it drives a bot in a game: see `N1_NATIVE_AIM` (default OFF) in the code and runs 185 and 186 in the run ledger (pure-Valve benchmark; Valve's bots settle at about the same aim height as the bridge, 70.4 against 70.5 units; SUPPORTED, n2 and n9, not recomputed).

## How far the from-scratch aim got (thing 1)

1. **Built (SUPPORTED, n4 research 2026-11-26 01.35).** A rotated and scaled collision-body centre as the aim point, shared pitch and yaw vector math, and an outgoing-view ray after all view writers. "Empty sight is sufficient for visibility but insufficient for crosshair alignment": the view ray must hit the target or a linked structure part, and friendly team layers are excluded through the bullet trace masks.
2. **Offline checks (SUPPORTED):** 339 pure model checks, 129 decision checks, 340 leash scoring checks and 11 leash-report tests passed on that commit. The note itself says "offline tests establish classification and math, not successful native shots, exact skeletal damage-hitgroup parity or native frame cost".
3. **Not done at the time (SUPPORTED, same note):** native validation was pending under the no-launch instruction.

## Sticking points

1. **Enemy sight admission (run 6, SUPPORTED, n4 diagnosis 2026-11-26 01.42).** The bots saw few enemies. Nearby enemy troopers appeared in 214 and 255 raw snapshots (nearest about 163 and 483 units), yet the leash-plan sources held only allies and public-map structures. The audits counted 214,372 and 245,646 native traces, with 269,267 and 404,871 calls cut by the trace quota. The note concludes: "Neither the exact blocker nor a single sufficient behavioral fix can be established from these logs."
2. **Trigger volumes polluted the sight traces (TESTED by n7 and n5; engine-lessons EL001).** Run 7 had 3,209 of 3,209 sampled results start-solid; after excluding trigger layers, run 7b showed 197 start-solid, 2,273 blocked, 532 clear and 293 target in the 90 s window. The log says this is not elimination of every start-solid result.
3. **Friendly shapes not filtered (EL003, n7 recount).** All 60 friendly Guardian shapes in the run 7b firing queries passed the friendly-team exclusion; a team number on the entity does not match the collision-shape membership the query uses. The question whether game bullets pass friendly buildings stayed unresolved.
4. **Map markup refusals (EL002).** All 223 markup refusals in the run 7b firing window were outgoing view rays (155 map annotations identified). SUPPORTED.
5. **Option B bugs found by running it (SUPPORTED, commit messages 2026-11-28):** the hero and trooper entity tests were always false through base wrappers (4ce32ed), view pitch crept toward -89 degrees from punch feedback (ad8ee41), the fire ray ended at the target's feet (fef4d2d), and the Attack bit was tied to one tick and missed (ef06a85, a6bbdd3). All were fixed. How many others remained is **UNKNOWN**.

## Why Valve's aim is used

1. **The hybrid build worked.** Run 5 (2026-11-26 01:45, commit b3db599, our utility moving, Valve aiming) is the build USER called the first lifelike one (run register row for run 5, `.super/2026.12.01-18.24_helper_run-register-detail.md` line 37, holds the config and USER's quote; SUPPORTED). Until then our aim had not produced comparable play.
2. **An agent's rating, then USER's replica directive.** On 2026-11-28 at 20:43 an agent rated the homebrew brain's lane play about 5 against Valve's 10, USER restated it and asked why Valve's brain outperforms ours (voice record lines 46-51, machine transcribed). The rating is the agent's and is about laning, not aim. USER's directive to build a faithful replica of Valve's brain is in 2026.11.28-12.52_user-thinking_valve-brain-replica.md, repeated by voice at 20:49:54 (line 79). SUPPORTED.
3. **USER's 2026-11-30 ruling.** Valve's execution code for aiming and firing is wanted; Valve's brain is not (USER thinking 2026-11-30 13.58). Valve's aim is used because it exists, matches the reference by construction, and avoided another round of tuning priors.
4. **Cost.** Matching Valve's aim feel fully would need Valve's authored difficulty values, which the header says were unread (lines 4-5, 22). The decompilation gave the model; it did not give those values.

## Unknowns, stated once

1. Aim accuracy or shot error of `ValveAimMotor` against Valve's in a game. UNKNOWN.
2. Whether our head chance (0) and shot error (3 degrees) equal what Valve really applies, and Valve's threat and distance error scales. UNKNOWN; the two records above disagree.
3. Whether the sight defects (items 1 to 4 above) were ever fully resolved. UNKNOWN; the last records I read leave them open.
4. In-game results of the exact native aim reconstruction when driving a CONTROL run. Not run to my knowledge (UNKNOWN).

---

1. Previous: [Chapter 3b, run history](D123_2026-12-01-23-26_helper_ch03b-homebrew-pathing-and-movement-run-history.md)
2. Contents: [00_README.md](D113_00_README.md)
3. Next: [Chapter 6, why Valve code](D120_2026-12-01-23-18_helper_ch-05-why-valve-code.md)
