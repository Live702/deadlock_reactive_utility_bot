**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.01-18.17
**Updated:** 2026.12.03-11.22
**Purpose:** Where the bot stands at handover, led by what does not work, with every claim labelled tested or supported.
**Audience:** The attending developer who inherits the bot.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor) for n1; first-party review by n2 pending
RM.prov.grounding: run manifests and scorer output for runs 154 to 183; team helpers of 2026-11-30 (n2, n5, n6, n7, n8, n9); USER rulings of 2026-11-30 13:58 and 14:16
```

# Handover state

Labels used everywhere in this package. **TESTED**: a count taken from a game run, scored by a script someone on the team ran. **SUPPORTED**: read in code, decoded from Valve's compiled code, or checked offline by unit tests; it matches our reading of Valve, but it has not been shown to work in a game. Numbers are rounded the way the team's scorers printed them. Where a number comes from a team note and was not recomputed here, it is marked SUPPORTED.

## 1. What does not work

1. **Rule A is NOT SHOWN.** The goal of the Valve-brain replica was that, given the same inputs, our code picks the same schedule as Valve's decision ladder (19 rules). In five scored shadow runs (154, 155, 156, 157, 161) the count of rows judged identical is 0 and of rows judged valid is 0; every decision row is "benefit of the doubt not earned" because two inputs (the lane nodes and the safe-spot tests) are still substitutes and the retention inputs are written by the decision itself. TESTED. The replica agrees with Valve on a share of rows (about 18 to 25 percent schedule mismatch in 154, 157 and 161), but that is a diagnostic, not proof.
2. **The control runs do not run our code end to end.** In the CONTROL runs (162 to 183) our decision layer steers team 2 by handing goals to Valve's own movement call (the "Delegation" executor), and the bots aim with Valve's native aim. Valve's native AI stays on and our code yields back to it. USER ruled in two rulings filed on 2026-11-30 at 13:58 and 14:16 that keeping Valve's brain running is drift: Valve's execution code may be used, Valve's decision layer may not run for bots our code controls. CONTROL as built does not meet that ruling.
3. **Our own aim is not the default and is not shown.** The setting that turns on our aim (N5_B_AIM) is off by default and control refuses to launch without Valve's aim on. Our head-shot chance and shot error are our guesses; Valve's values are not decoded. The hybrid build that USER called lifelike on 2026-11-26 (run 5) used Valve's aim, so it is no evidence for ours. SUPPORTED.
4. **The movement jank bars still fail in the last completed control run (182).** Per actor-minute: Yield 15.8, goal changes 36.5, MoveTo 58.6, Resume 2.15 (bar 1, FAIL); stuck snaps to null 29 of 1,732 (bar 5, FAIL). Replica-steered share of team-2 frames 50 percent against 62 percent in run 177. TESTED (n2, n9, n7 scorers).
5. **The native front drop is not working.** In run 183 (3f7f431) 18.1 percent of drops failed after the first minute (bar: at most 10, FAIL) and 97.6 percent in the first minute. TESTED. In run 179 the first-minute failure was 96.7 percent and after 61 seconds 0.9 percent (one run, 86 s). Whether Valve's own bots also miss their first minute is open (n8).
6. **Snapshot and later runs.** USER's rule is that the snapshot is the last completed run. Read from the run register: the last completed run overall is run 187 (commit 6b57a8a, branch n1/move-reconstruct; 600 s, clean exit; pure-Valve bots with our movement copy only observing). The last completed control run, the one where our decision layer played, is run 183 on commit 3f7f431: 621 s, clean exit, scored by the team's scripts, with a front-drop FAIL (18.1 percent after the first minute against a bar of 10) and no team score, and its demo was not play-verified. Run 182 (40a1370, 686 s) ended by the harness's stop and overran its window, so it is not a clean exit, but it is the last control run with every bar scored and the source of the jank figures in section 1 item 4. Runs 184 to 186 (e6db99f, bb8d7f0) were clean-exit bridge and benchmark runs; 179, 180 and 181 were stopped (by their own rule, by a mis-specified rule, and by the network guard) and are not results. Nothing in this package should be read as one verified build.
7. **Parts of Valve's bot cannot be replicated or are dead in play.** Rule 15 attack gate and last-hit are dead on build 6882 per a static audit (6883 not rechecked); rule 14 never fires for our bots; the stuck teleport is not replicable. SUPPORTED.

## 2. What works

1. **The zipline retreat loop is fixed.** Run 182 (40a1370, flag ASSUMED20_ZIPLINE) shows 12 applied retreat-walk rows against 2,817 in run 177 and 186 in the same window of 177. TESTED, one run.
2. **Option B, our code moving, aiming and firing with Valve's AI off,** completed full 6v6 games (runs 109, 125, 127, 130, 133, each to a native game end); the AI guard read off on every readback in the three runs where the register records it (109, 125, 130). TESTED. Those runs predate the replica work and used our own pathing and aim.
3. **The replica code is real and tested offline.** About 50 files and 4,400 lines in a pure replica layer; 1,865 target-choice test cases pass on 3f7f431 (n5 and n6 ran them; not rerun for this package). SUPPORTED.
4. **Reconstructed Valve routines match Valve's compiled code offline.** Three aim helpers, bit for bit over 2,022,420 cases (n3, strict raw-bit equality, 197,838 of 197,838 completed calls on the aim-update rebuild); movement step functions over 1,000,000 scenarios with 0 mismatches. TESTED offline, not in a game. In game, run 187 (pure-Valve bots, our movement copy only observing) matched Valve's movement axes on 427,636 of 428,152 commands (99.88 percent); this is axes only, not full input parity. These sit on separate branches (see the ledger) and are not part of the control line.

## 3. State of the work

The team stopped on USER's "stop all work" at 18:56 on 2026-11-30. Nothing was running at that point. The package was assembled on 2026-12-01 under a pause lifted for this job only.

1. The decision work (rule A) needs two substitutes replaced by Valve's real inputs and a scorer that does not give benefit of the doubt on self-written inputs.
2. The movement work is to bring the movement executor under our decision layer without Valve's brain (USER's 14:16 goal: code that reads like Valve's own and calls its execution routines, from C# bindings or native C++ beside Valve's libraries). Open authority: whether native code and hooks into Valve's libraries are allowed was asked of USER and not answered.
3. Migration from the isolated build to the live build is a USER decision (see the build facts page).
