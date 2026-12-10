**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.01-23.26
**Updated:** 2026.12.03-11.22
**Purpose:** Chapter 3 of the handover story: the run history of our own pathing and movement, what each approach achieved, and why it stalled.
**Audience:** The attending developer who inherits the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n5 (Claude Sonnet 5.5, bound servitor, primary implementer) for n4, who leads the re-frame ordered by n1 after USER's ruling of 2026-12-01 23:10
RM.prov.grounding: run manifests and logs for runs 1 to 134 (read directly), the run register copied into this package, the run reports of the codex servitors for runs 7d, 11 and 12, the movement chapter in the copied system docs, USER's direction of 2026-11-26 16:58 on which team walks with our executor, and USER's ruling of 2026-12-01 23:10 relayed by n1
RM.prov.supersedes: 2026.12.01-23.19_helper_ch03-homebrew-pathing-and-movement-run-history.md
```

# Our own pathing and movement, part 3b: the run-by-run history

This is chapter 3b. Chapter 3a (what we built, the three attempts and why they were set aside) is [2026.12.01-23.18_helper_story-03-homebrew-pathing-and-movement.md](2026.12.01-23.18_helper_story-03-homebrew-pathing-and-movement.md). Read 3a first; this chapter holds the run numbers behind it. The labels TESTED, SUPPORTED and UNKNOWN are defined once, in the package README; the one-line meanings below apply here.

**Labels.** TESTED: a number I read or counted from a run's own manifest or log for this chapter. SUPPORTED: taken from a team report, the copied run register or the copied system docs, or read in code, and not recomputed here. UNKNOWN: the records do not show it. I have not filled any gap with a guess.

**Words.** "Movement executor" means the code that turns a chosen direction into the bot's per-tick input. "Pathing" means finding the route. "Valve's brain" means Valve's decision code for its bots. "Our executor" is the flag value `ours`; "delegation" hands our goal to Valve's own pathing and steering.

## 1. Summary

1. We wrote our own movement executor and ran it on the Amber team against Valve's on Sapphire from run 5 onward. It walked lanes and, in the later "Option B" runs 107 to 134, played whole matches that ended natively. It never matched Valve's movement for speed or for how little of a run it stood still. **SUPPORTED** for the comparison (section 4); the numbers are in the sections below.
2. The recurring failures were standing still (holding), stall loops where no route was found, small hop jitter on holds, and traversal pieces (ziplines, plinths, climbs) that boarded rarely. Each was patched; none was closed to a standard we could show beside Valve's.
3. **A caution on what "ours" meant.** In the Option B runs our code wrote the final input, but the path came from Valve's own pathing through its move order (section 3.8, item 6). The fully brain-free route (our own path search plus our own follower) ran only in the early run 7 series, where bots stood still for most of the run. **SUPPORTED** (code and register).
4. **No formal decision retiring our executor is in the records I read.** The practical outcome is that from the control runs 162 onward, our adapter issues goals and Valve's movement executor does the pathing and steering. The date and wording of any such decision: **UNKNOWN**. The reason, as USER stated it on 2026-12-01 (relayed by n1): writing our own aim and movement was judged time-prohibitive, and our homebrew tests were fairly bad. **SUPPORTED** (relayed ruling); this chapter supplies the numbers behind "fairly bad".

## 2. Run map

Run numbers are linear. Game builds changed along the way: 6868 (runs 5 to 40), 6871 (43 to 51), 6875 (52 to 73), 6877 (74 to 80), 6880 (81 to 105), 6882 (106 to 147). **SUPPORTED** (register). Settings per run come from each run's manifest (**TESTED**).

| Runs | Team 2 / Team 3 executor | What was being tried |
|---|---|---|
| 1, 2 | not recorded | First harness runs; no outcome field in the manifest |
| 5 | ours / Valve | Our utility moving, Valve's aim ("hybrid") |
| 7, 7b, 7c, 7d | AI off, our aim | Brain-free path search and follower |
| 8 to 12 | ours / Valve | Our executor with Valve's aim, jank measured |
| 13a, 13b, 14 to 40 | delegation / Valve | Our goals handed to Valve's pathing, overnight |
| 52 to 58 | ours / Valve | Our executor on the 6875 build; hold and path fixes |
| 59 to 64, 66, 68, 70, 72, 73, 75 | Valve / Valve | Valve's walking on both teams (USER's fallback to finish games) |
| 65, 67 | ours / Valve | Hold-jitter diagnosis and the hold-progress exit |
| 71, 74 | ours / Valve | Stall found; null-leg delegation fix |
| 107 to 134 | ours / ours, Valve's brain off | "Option B": our brain, our aim, our input |
| 162 onward | delegation / Valve | Control runs (see the run ledger) |

## 3. What happened, in order

### 3.1 Runs 1 to 4 and run 5: first movement

Runs 1 and 2 were harness checks; their manifests carry seven keys and no outcome (**TESTED**). Run 5 (build 6868) ran our executor on team 2, Valve's on team 3, with Valve's aim: it exited cleanly after 516 s (**TESTED**, manifest). The run register's row for run 5 records USER calling it the first lifelike build (**SUPPORTED**, run register row 5; the manifest itself carries no such label). Variants run5-5 and run5-5b stopped with errors (**TESTED**). The bot moved, but no jank number was recorded for it: **UNKNOWN**.

### 3.2 Run 7 series: our own path search and follower, AI off

Runs 7, 7b, 7c and 7d used our own aim and no Valve brain, with our own route search (a navigation-mesh path query) and our own waypoint follower. Run 7 and 7c each stopped once at the harness window (exit 255) and ran again (**TESTED**).

Run 7d (the last of the series, 480 s window), from the codex servitor report (**SUPPORTED**):

| Lane | Stationary seconds | Speed (u/s) |
|---|---|---|
| Amber 1 | 288.4 | 39.2 |
| Amber 4 | 307.6 | 30.3 |
| Amber 6 | 301.7 | 38.2 |
| Sapphire 1 | 303.1 | 30.3 |
| Sapphire 4 | 361.0 | 18.1 |
| Sapphire 6 | 418.0 | 0.8 |

"Stationary" is XY movement within 1 unit for at least 3 seconds in the same life. Sapphire 6 moved about 332 units in total. All six bots fired (930 shots). The report named "severe holding"; the causes were mixed. The cost gate failed too (worst frame 35 ms against a 15.6 ms bar). That series did not return to the brain-free route in any later run (**SUPPORTED**, movement chapter).

### 3.3 Runs 8 to 12: our executor, Valve's aim, jank measured

These were the clearest early measurements of our executor on Amber (480 s windows). Run 12, against run 11 (**SUPPORTED**, reports):

| Amber lane | Stationary s, run 11 | Stationary s, run 12 | Speed u/s, run 11 | Speed u/s, run 12 |
|---|---|---|---|---|
| 1 | 263.1 | 244.4 | 93.6 | 100.6 |
| 4 | 251.7 | 246.6 | 103.6 | 96.9 |
| 6 | 292.7 | 287.6 | 72.4 | 76.8 |

Sapphire (Valve's executor) was stationary 0 s in both runs. Amber was stationary for about half the window or more. The report states that zero far-goal stationary time does not erase holding near the goal. The "hot stove" exit logic added in run 12 was never triggered (0 of 0), so its effect is **UNKNOWN**.

For scale, the matched pure-Valve reference run "Native C" (same build family, six lanes, 480 s) recorded 385.5 u/s on Amber lane 1 and 362.8 u/s on lane 4 (**SUPPORTED**, recorded in the movement-acceptance spec). Our run 12 lanes 1 and 4 were 100.6 and 96.9 u/s. These are different runs with different seatings, so it is a scale comparison, not a controlled one.

**Why it stalled.** The records name two mechanisms: the utility kept re-choosing the spot it already held, and a retreat-to-heal action kept holding at full health. Both were patched (a hold-progress exit; recovery expiry), yet near-goal holding stayed large in run 12 (**SUPPORTED**).

### 3.4 Runs 13 to 40: delegation overnight

From run 13a, our goals went to Valve's move order and Valve's executor did the pathing and steering (**TESTED**, manifests: runs 14 to 25, 27, 29 to 40 record delegation on team 2). On 2026-11-26 about 16:58 USER, watching a bake-off, saw both teams timid and oscillating and found both were using Valve's walking. USER directed that Amber use our own walking again by default, Sapphire Valve's, with one named factor contrasted per run (**SUPPORTED**, USER's record). No jank table for runs 14 to 40 is in the records I read in full: **UNKNOWN**.

### 3.5 Runs 43 to 48: why the movement records are thin

Runs 43 to 48 (team 2 delegation) were the utility-input coverage corpus: 84,501 observed completed actor-decisions, none with a complete dynamic input frame (**SUPPORTED**, research note). That is a limit on tuning the utility from logs; it is not a movement result.

### 3.6 Runs 52 to 58, 65 and 67: holds that hop

On 6875, runs 52 to 58 ran our executor with Valve's aim. The recorded jank pattern was "J13": a bot that should hold still hopped. The cause found: Valve's own Mantle press landed in the scroll-button word of our command. A Hold-only Mantle block (commit `c63d30a`, flag `N5_HOLD_MANTLE_BLOCK`) was added. Run 57 (without the block) counted 71 hops in 259 hold cycles; run 65 (with it) counted 0 hops in 230 (**TESTED live**; the two builds differ in more than the block, so the cause is **SUPPORTED**, not isolated). Run 67 tested the hold-progress exit for the utility re-choosing the current spot; I do not have its quantitative result in this chapter: **UNKNOWN**.

### 3.7 Runs 71 and 74: the stall

In run 71 our executor found no approved path leg within 1,000 units and sent zero movement; lane 4 stood still for 335 s (**TESTED** in the run record). Run 74 added "null-leg delegation": when our executor cannot path to a moment, it hands that moment to Valve's walking. It exited cleanly (**TESTED**); a stall count for it is **UNKNOWN** here. In the `ours` executor mode this was the first point where Valve's pathing became a required part of the walking; delegation runs 13 to 40 had already used Valve's pathing throughout.

Ten games ended natively in the same period with Valve's walking on both teams (runs 60, 61, 62, 64, 66, 68, 70, 72, 73, 75), USER's fallback rule (**SUPPORTED**, register).

### 3.8 Runs 107 to 134: Option B

On 2026-11-28 USER chose Option B: our reactive utility brain owns every decision, Valve's brain is off, our aim is on, and our code writes the final input. Runs 107 to 134 on build 6882 (**TESTED**, manifests) include five native match ends: runs 109, 125, 127, 130 and 133 (**SUPPORTED**, register), with game clocks at end of 1,108.7, 1,338.7, 1,284.8, 1,175.8 and 1,516.7 s. Run 134 was the staged demo run and stopped on an error. The run register says after 937 s; the manifest's game clock reads 900.7 s. I could not reconcile the two here, so I use the register's 937 s as the length and give 900.7 s as the manifest's game-clock reading (**TESTED** for the manifest; **SUPPORTED** for the register).

Movement results recorded for these runs (**SUPPORTED**, copied movement chapter and team reports):

1. Bots walked their lanes: total horizontal path 2.24 M units in run 109 and 2.42 M in run 133.
2. The stuck share of bot time fell from 13% (run 107) to 1.8 to 4.1% (runs 109 to 132), confounded by other changes. Run 118 held too long, with about 20% of bot time stuck.
3. Our unstick routine fired 889 steps against 408 recoveries in run 109 (and 502 against 259 in run 133).
4. Our zipline route: no board through about run 120; 2 rides in run 122 and 2 in run 124; 0 in other runs. Our own zipline metric disagrees with the rides, so it is suspect.
5. Plinth climbs: one judged climb in run 127, none in run 130. Boarding was the gap, not the mechanism.
6. The routes in these runs were planned by Valve's pathing through its move order, with our code writing the final input. Where that path failed, Valve's own fallback movement schedule appeared in 2.7% of samples in run 107 and 12.7% in run 109 (**SUPPORTED**).

## 4. Why it stalled, and why Valve's executor took over

| Sticking point | What we saw | Label |
|---|---|---|
| Holding and passivity | Amber stationary about 245 to 293 s of 480 in runs 11 and 12; run 7d 288 to 418 s | SUPPORTED |
| Scale of speed | Run 12 about 77 to 101 u/s against Native C 363 to 386 u/s (different runs) | SUPPORTED |
| No path leg | Run 71, lane 4 still 335 s | TESTED |
| Hold hops | 71 of 259 hold cycles (run 57); 0 of 230 after the block (run 65) | TESTED |
| Stuck-loop rework | Own unstick took many steps per recovery in B runs | SUPPORTED |
| Traversal | Zipline boards rare; plinth climb once | SUPPORTED |
| Cost | Frame cost over the 15.6 ms bar in run 7d; later 4 to 5 ms per tick against 0.6 for Valve alone (run 100 baseline, single run) | SUPPORTED |
| Native game end | Valve's walking on both teams ended games in runs 60 to 75; our Option B ended five | SUPPORTED |

The honest reading, labelled **SUPPORTED, not tested as a decision**: our movement worked well enough to end matches in Option B, but not to the standard of Valve's own executor on speed, holding, or traversal, and every fix added code we had to maintain. Two rulings moved the work away from our own executor. On 2026-11-28 about 12:52 USER directed a faithful homebrew replica of Valve's brain, to be understood piece by piece before our utility is brought onto it (`2026.11.28-12.52_user-thinking_valve-brain-replica.md`; **SUPPORTED**). The later ruling of 2026-11-30 about 13:58 set the rule that Valve's execution code runs underneath and Valve's brain is used only as a benchmark (cited separately; **SUPPORTED**, not re-read for this chapter). After that, runs 138 onward are Valve reference and replica runs, and the control runs use delegation (see the run ledger).

## 5. Unknowns

1. Jank tables for runs 14 to 40, run 67 and run 74: **UNKNOWN** from the records read here.
2. Whether run 5's "lifelike" judgment was about movement alone: **UNKNOWN**.
3. A dated decision retiring our executor: **UNKNOWN**.
4. How much of the Option B distance came from our code against Valve's path following: **UNKNOWN** (no per-source axis log).
5. A controlled speed comparison of our executor against Valve's on the same seating: **UNKNOWN**; only the Native C scale comparison exists.

---
[Previous: chapter 3a](2026.12.01-23.18_helper_story-03-homebrew-pathing-and-movement.md) | [Chapter 3a](2026.12.01-23.18_helper_story-03-homebrew-pathing-and-movement.md) | [Contents: 00_README.md](D113_00_README.md) | [Next: 2026.12.01-23.15_helper-stub_story-04-homebrew-aim.md](D117_2026-12-01-23-15_helper-stub_story-04-homebrew-aim.md)
