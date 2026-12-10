**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.02-00.25
**Updated:** 2026.12.03-11.22
**Purpose:** Chapter 3a of the handover story: our own pathing and movement, how far it got, what it stuck on and why it was set aside for Valve's movement executor.
**Audience:** The receiving developer who inherits the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n6 (Claude Sonnet 5.5, bound servitor) for n4 and n1; first-party review by n2 pending
RM.prov.grounding: bot code history (branches in code-r2), the jank triage ledger and run ledgers of 2026-11-26 to 11-28, the movement acceptance spec, USER's voice records; no new run was made for this chapter
```

# Chapter 3a. Our own pathing and movement: what we built and why it was set aside

The run-by-run history is chapter 3b: [3b, run history](2026.12.02-00.25_helper_ch03b-homebrew-pathing-and-movement-run-history.md). Read this chapter first.

## What does NOT work (read first)

1. **Our own movement executor never passed the team's acceptance rule (the 04.04 movement acceptance spec, a rule the team wrote, not one USER set).** USER's statement of the reason (2026-12-01 23:10, relayed by n1) is that our own aim and movement tests came out fairly bad and that writing them well was too slow to finish. The records below show the specific failures. I found no run in our records where our own executor matched Valve's movement on a matched comparison. **UNKNOWN** is the honest status of any claim that it did.
2. **No acceptance result exists for our executor.** The movement acceptance spec (2026-11-26 04.04) set the rule "use the candidate only when a matched comparison shows no jank regression and fidelity; UNKNOWN is never a pass". The records I read contain no passing verdict for a homebrew motor under that rule.
3. **The most recent offline-quality homebrew work (Option B, 2026-11-28) was left behind by a USER decision, not finished.** Its flags (`N5_OWN_UNSTICK`, `N5_OWN_ZIPLINE`, `N5_PLINTH_CLIMB` and others) ship default OFF in the code.
4. **Where this chapter has numbers, they are team figures I did not recompute.** I label them SUPPORTED. I made no run for this chapter.

Labels (TESTED, SUPPORTED, UNKNOWN) are defined once in the README; this chapter uses exactly those words.

## What we built, in three attempts

### Attempt 1: our follower on the engine's path queries (2026-11-25 to 11-27)

Two setups share this heading and must be kept apart. **The run 7 series ran with Valve's AI off.** **Runs 8, 52 to 58 and 65 ran our executor with Valve's aim and Valve's AI on** (n2 review, from n5 §3.2). The mantle failure in J13 came from Valve's own recovery code, which only runs with the AI on. Each failure below says which setup it came from where the records say.

1. **What it was (SUPPORTED, commit history and the 2026-11-26 17.38 movement module spec).** A route follower of ours that asked the engine for bounded ground paths (`GlobalNav.cs`, `ApprovedGroundMovement.cs`), shortened and followed waypoints, and wrote stick axes and key bits into the bot's input command each tick, with Valve's bot AI switched off in the run 7 series. The commit "Use native leash movement with custom aim and enforce both AI-off inputs" is dated 2026-11-26 00:26.
2. **How much of the movement computation was ours (SUPPORTED, code read at commit bb8d7f0, the code-r2 head).** Less than "our own movement" suggests. The standalone path follower at `FirstBot/FirstBot.cs:321-340` computes the next waypoint with our `follower.Update` (line 323) and then calls Deadworks `Bots.SetMoveInput(cmd, pawn, target, lookAt, jump)` (line 325; a second call is at line 285). Turning a target point into stick values happens inside that Deadworks call, not in our code. After it our code only scales the forward and left axes near the goal (lines 328-340). So this path is **not evidence that all movement computation was ours**; our part was route choice, waypoint following, braking and recovery rules. What `SetMoveInput` does inside, and whether it uses Valve code, is **UNKNOWN** to me; the Deadworks source is outside this repository.
3. **Sticking points the team listed (SUPPORTED, jank triage ledger 2026-11-26 03.21):**
   1. **Standing still (J1).** Run 8 (AI on, our executor): Amber bots stationary 133 to 213 s of 300 s, against 93 to 163 s in run 5.5b. About 97 percent of the sampled stationary windows were holds within 25 units of a stand point the utility had just re-picked. That is a decision problem, not a path problem; the ledger says so.
   2. **Moving input, no motion (J2).** Run 5.5b: one Amber bot sent 352 non-zero axis commands in 164 to 169 s with no displacement. Runs 7 and 7b (AI off): all six bots stationary, cause recorded as missing direction keys on the AI-off path.
   3. **Jumping and hopping in place (J3, J13).** USER saw it live in run 8 and again in run 56 (both AI on) ("stalling and hopping"). The root, found by n8 and n2: in all 86 of 86 covered hold cycles in run 58 the hop was a mantle bit coming from Valve's recovery and traversal code, arriving only in one raw button word. A fix that blocks that bit only while our own hold is active was built (`N5_HOLD_MANTLE_BLOCK`, default OFF).
   4. **Facing away from the threat (J4).** Run 8: facing more than 90 degrees away from the engaged target in 24.6 percent of Amber samples and 36.7 percent of Sapphire samples.
   5. **Order churn (J5).** Run 4: a new move order about every 1.4 s. n2 classed it as a blatant failure (06.18); USER's own blatant list is a separate list in the same ledger.
4. **A fix that worked in the measured window (SUPPORTED, noon report and J13 note).** Run 65 (AI on), Amber on our movement executor and the mantle block on: hold hops fell from 71 (run 57) to 0 in the three lanes; all hops 71 to 3. The ledger discloses that run 57 was not a single-variable control. This shows the fix removed one named failure; it does not show our executor was good.

### Attempt 2: our goals, Valve's executor (delegation, from 2026-11-26 04:56)

1. **What it was (SUPPORTED, delegation reference 2026-11-26 04.44).** `GoalDelegationAdapter` hands each utility goal to Valve's own movement executor as a move order and cancels or replaces orders on urgent changes. Native code owns path to stick conversion, facing, mantle and stuck recovery. Our comments in the code state the same: "Owns requests and cadence only."
2. **Why it was tried.** It tests our goal policy against autonomous Valve play and removes the executor from the variables. The spec says plainly it "cannot establish that a homebrew executor beats Valve, because the executor is Valve in both conditions".
3. **Results (SUPPORTED, acceptance spec update 06.20 and noon report).** Judged against a pure Valve baseline ("Native C"), run 14 Amber speed was about 67.6 to 73.9 percent of Native C per lane and applied damage 64.4 percent; run 16 stayed at about 67.4 to 71.0 percent. These runs were delegation, so they measure our goal policy and request cadence, not a homebrew motor.
4. **Run 36 and later (SUPPORTED).** Reissuing the current stand brought the "completed stand lost" failure to zero in one sample and again in a repeat; damage reached about 85 to 87 percent of Native C. A second defect, native code overriding a pending order, stayed open.
5. USER's own stated preference on 2026-11-26 (16:58) was to keep Amber on "our walking" in future bake-offs, so that one team runs Valve's executor and one runs ours. That direction was recorded; the later Option B work followed it.

### Attempt 3: Option B, our executor and our aim with Valve's AI off (2026-11-28)

1. **Intent (SUPPORTED, USER thinking record 2026-11-28 03.55).** "Valve's bot brain is OFF. Our brain owns every decision a player makes: movement, target, aim and fire." Deadline 13:30 the same day. n1 then ruled (04:17), under USER's "use its subroutines" direction, that Valve's native mover could be used as a locomotion library with the AI off; zipline boarding, riding and dismounting were to be ours. The record says USER may overrule.
2. **What was built (SUPPORTED, git history, all flags default OFF):** own stall and unstick recovery (`N5_OWN_UNSTICK`, 04:30), own zipline trip (`N5_OWN_ZIPLINE`, 04:32, with orphan-landing and trip-hold fixes), plinth climb (`N5_PLINTH_CLIMB`, 07:47) and dash-jump plinth climb over a roughly 250 unit edge (`N5_PLINTH_DASH_CLIMB`, 07:56), zipline navigation ground (`N5_ZIPLINE_NAV_GROUND`, 08:48).
3. **What ran (SUPPORTED, run register, checked against logs by n4):** run 107 (first Option B, 480 s, exited); run 109 "first B 6v6: our code moves, aims and fires", ended at the game's own end (Sapphire, 1,109 s); runs 125, 127, 130 and 133 also reached a game end; run 134, the live demo at 13:30, stopped on an error after 937 s with no game end (the run register's line; chapter 3b gives 900.7 s and names the clock behind that figure).
4. **Sticking points the team recorded after those runs (SUPPORTED, jank ledger):**
   1. **J18, escape to nowhere.** Run 107 replay: 13 of 18 non-mobility stuck windows, up to 41 s, because the retreat stand was the bot's own position.
   2. **J19, passive laning.** Run 111: the tower trade decision named no tower in all 44,189 decisions.
   3. **J20, never entering the enemy base.** Run 109: no bot-seconds within 450 units of an enemy shrine; the closest approach was 1,738 to 1,835 units, about 470 units below the plinth; 17 plinth snaps chosen, none reached.
   4. **J21, zero structure damage by heroes.** Run 116: no applied hero damage on any structure.
   5. Whether the plinth climb and own zipline flags fixed J20 or J21: **UNKNOWN**. I found no scored run for them in the records I read.

## Why it was set aside

1. **An agent's rating, restated by USER.** On 2026-11-28 at 20:42:47 USER asked what rating the agent would give the bot's ability to play lane, out of ten. At 20:43:09 USER restated the agent's answer: "if the Valve brain is a ten … you feel that homebrew brain is a five", and at 20:43:34 asked why Valve's brain outperforms ours (voice record lines 46-51, machine transcribed). The rating is the agent's, it is about lane play, and it is not USER's judgment. SUPPORTED as a transcript.
2. **USER's challenge on revision cycles.** At 20:44:42 USER asked how many revision cycles and runs the homebrew brain had been through. I did not count them for this chapter; the run register lists them. UNKNOWN as a number here.
3. **Two USER rulings, cited separately.** (a) The replica directive: "This supersedes all other work. Build a faithful homebrew copy of Valve's bot brain in our code", with USER's reasoning that the homebrew brain "spent about 25 runs inventing and hand-tuning mechanisms that Valve has already solved" (2026.11.28-12.52_user-thinking_valve-brain-replica.md, SUPPORTED). USER repeated it by voice at 20:49:54, "Have this supersede any further work" (voice record line 79; the line exists, and it is later than the 12.52 file's stamp, which I did not reconcile). (b) The ruling of 2026-11-30 (2026.11.30-13.58_user-thinking_valve-code-yes-brain-benchmark-only.md): Valve's execution code for movement and aiming is wanted underneath, and Valve's brain is only a benchmark. (a) is where our own movement stopped being the plan; (b) is why Valve's executor is used.
4. **What Valve's executor offers us now.** Movement step functions were reconstructed from Valve's compiled code and match it on 1,000,000 offline scenarios with 0 mismatches (n3, SUPPORTED, offline only). Our own motor has no such comparison.

## What is left for a successor

1. Code: `FirstBot/ApprovedGroundMovement.cs`, `GlobalNav.cs`, `LeashingNativeController.OwnUnstick.cs`, `.OwnZipline.cs`, `.OwnArrival.cs`, `.PlinthClimb.cs`, and the delegation path `Decision/Motor/GoalDelegationAdapter.cs`, in the `bot/code-r2` repository. Their flags are default OFF.
2. Tests for the homebrew path exist offline under `tests/` (for example `ExecutorIndependence`, `CombinedHoldArrival`). I did not rerun them for this chapter. Whether they still pass on the current head is **UNKNOWN**.

## Unknowns, stated once

1. A homebrew executor result against Valve's executor on matched runs. UNKNOWN.
2. Whether own zipline or plinth climb fixed the base-entry failures (J20, J21). UNKNOWN.
3. The exact number of runs between run 109 and the 2026-11-28 20:43 lane-play rating. UNKNOWN to me; the run register lists them.

## Navigation

1. [Previous: What the utility brain achieved before Valve code came in](D138_2026-12-02-00-25_helper_ch02-what-the-utility-brain-did.md)
2. [Contents](D136_00_README.md)
3. [Next: Our own pathing and movement, 3b: the run-by-run history](2026.12.02-00.25_helper_ch03b-homebrew-pathing-and-movement-run-history.md)
