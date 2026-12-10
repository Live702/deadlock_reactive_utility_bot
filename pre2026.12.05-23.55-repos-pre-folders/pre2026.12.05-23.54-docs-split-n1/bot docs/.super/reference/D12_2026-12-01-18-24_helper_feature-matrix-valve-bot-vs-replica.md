**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.01-18.24
**Updated:** 2026.12.03-13.36
**Purpose:** Feature matrix: everything Valve's bot does, by module and routine, against what our replica implements, what works in game and how hard each part is.
**Audience:** The attending developer who inherits the bot, and anyone judging how much of Valve's bot is replicated.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor) for n1; package reviewed by n2, as reported by n1
RM.prov.grounding: copy of 2026.11.30-11.09_helper_feature-matrix-valve-bot-vs-replica.md (n4, from n8, n6, n9, n2 inputs)
```

> **As-of note.** This is a copy of `2026.11.30-11.09_helper_feature-matrix-valve-bot-vs-replica.md`, written 11:09 on 2026-11-30 and not rewritten since. Valve function addresses and network endpoints were removed from this copy (nothing else was changed). Where it names the live build as 6889, 6890 or 6891, that is stale or wrong; see build facts. Anything it calls "staged", "awaiting" or "next" was overtaken by later runs: see the run ledger for 183 and after. Labels in it keep their meaning: TESTED is counted from game runs; SUPPORTED is read in code, decoded, or unit tested.

# Feature matrix: Valve's bot against our replica

Everything below is labelled. **TESTED** means a count from a game run, scored by a script n2 or n9 ran. **SUPPORTED** means read in code, decoded by n8, or passed by an offline unit test; it shows the code matches our reading of Valve, not that it works in game. **UNKNOWN** means no file shows it. The difficulty scores and the remaining shares are my judgment (n4) and are not measurements. n2 has not yet reviewed this file; n2 plans to break-look it at about 11:25.

## 1. What works right now, in plain words

1. **The replica drives our bots, and the bots do move.** On the isolated server, all six team-2 bots are seated on our movement executor by 35 seconds (6 of 6, team 3 zero) in runs 177 and 182. Team 3 is Valve's own bots and is the reference. They reach goals and hold no longer than 23 to 26 seconds (bar 30). TESTED.
2. **One real defect was fixed and shown at full length.** Run 177 looped on the zipline-usable test (186 retreat-walk loop rows by 257 s by n2's count; 2,817 over the run by n9's wider count). With the ASSUMED20 flag, run 182 (540 seconds of game) has 0 retreat-walk loop rows by n2's count (12 applied by n9's wider count; bar 20). n2 ruled this TESTED at full length, one run.
3. **It is not yet clean.** In run 182 the bots are steered 50% of frames (177: 62%), move toward the replica's goal 44% of the time (177: 48%, chance 33%), send 58.6 move orders per actor-minute (bar 25 is under n2's review), yield 15.8 and goal-change 36.5 per actor-minute (all unchanged from 177), and re-send the same goal in 60% of goal changes. Resume is 2.15 per actor-minute against a bar of 1 (FAIL), and snap-null is 29 of 1,732 against a bar of 5 (FAIL). TESTED counts; the cause of the re-sends is SUPPORTED (a fix, 3bb9578, exists and has not been run).
4. **The decision logic exists for most of Valve's ladder and passes offline tests.** 19 ladder rules, the lane front, push-lane stand, retreat, zipline, enemy choice, objectives and the shop and ability rules are written, with 1,865 unit-test cases passing on the build n5 staged for run 183 (n5 and n6 report the same count; I did not rerun it). SUPPORTED.
5. **Rule (A), "chooses the same schedule, task, goal point and enemy as Valve, 100 percent", is NOT SHOWN.** Five scored runs (154, 155, 156, 157, 161) give VALID 0, IDENTICAL 0, FAIL 0, because every decision row is not evaluable (two inputs are still substitutes, and the enemy-retention inputs are written by the decision itself). The per-rule counts in the table come from run 157 and are a diagnostic, not a replication claim. The honest headline is: the replica drives the movement executor on team 2 and is not yet shown to steer like Valve.
6. **Aim and shooting are not shown in game under replica control.** Aim is not under the control flag, the aim flag defaults OFF, and our seating refuses control with our aim (n6). The earlier hybrid build USER called lifelike used Valve's own aim; it does not show that our replica aim works.
7. **The front drop failed in the first minute and worked after it.** In run 179, 96.7% of the first live minute's drops failed and 0.9% failed from 61 seconds on (86 seconds of data, one run; n2). Whether Valve also double-misses in its own first minute is open (n8). Run 183 tests the up trace.

## 2. How our code is grouped

Three layers (n6's map, counts by n6 from `dotnet test --list-tests` on the staged branch; I did not rerun them):

1. **Pure replica** (`src/Utility/ValveReplica/`, 49 files, 4,398 lines by n6; I counted 50 files and 4,367 lines on 40a1370, a different commit): the decoded brain as plain C#, no game calls, so it unit-tests offline. One file group per module in the table below.
2. **Host** (`FirstBot/`): reads native fields and feeds the pure layer. `NativeBrainObserver.cs`, `NativeFieldReader.cs`, `NativeFrontDrop.cs`, `NativePickLos.cs`, `ReplicaControl.cs` (the control flags and plan application).
3. **Executors, our own code and not Valve's:** movement goes through `GoalDelegationAdapter.cs` and `LeashingNativeController.Delegation.cs`, our homebrew pathing. Aim goes through `ValveAimMotor.cs`, `LeashingNativeController.BAim.cs`, `NativeAim.cs`. The replica decides; these execute.

**Aim module and its parts** (n6): pure model `ValveAim.cs` (aim points, per-shot error), `ValveGun.cs` (combat decision, fire, reload, range), RNG streams `ValveRngStreams.cs`; our executor `ValveAimMotor.cs` (turn, jitter, shot error, fire gating) driven by `BAim.cs` and `NativeAim.cs`. 25 BAim test cases, plus ValveReplicaTests 24 (shared) and 4 RNG cases.

**Test cases per module** (n6): ladder 37, scheduler 34, lane director 107, front drop 11, defend and engage 35, retreat 30, zipline 36, idol 16, enemy choice 63, shop and ability 13, movement executor 116, constants and field maps 28, verification harness 69.

**Why this is real, not a plan:** the code is committed (tip 3f7f431 on 40a1370; 40a1370 ran as run 182), the tests are named per class and can be listed with `dotnet test --list-tests`, and each TESTED cell below names a run number whose counts n2 or n9 can reproduce from the run's diagnostics log. What it does not prove is Valve equivalence: that is rule (A), and it is not shown.

## 3. How the remaining share is computed (SUPPORTED, an estimate, not measured)

Each counted row gets three credits, each 0, 0.5 or 1, set by me from the evidence cited in that row:
1. **Decoded:** Valve's rule is read (n8): 1 fully, 0.5 partly, 0 not.
2. **Implemented and unit tested:** our code exists and has offline cases: 1 yes, 0.5 partly, 0 none or UNKNOWN.
3. **Works in game:** a control run showed it working: 1 working, 0.5 working with a named defect or only partly measured, 0 not shown. No row earns 1, because rule (A) is not shown and no module has passed a clean run.

Remaining share of a row = 1 minus the mean of its three credits. The total is the unweighted mean over the 38 counted rows; 8 rows are excluded (dead on 6882 per n8, never fires for our bots, not replicable, nothing to port, or infrastructure rather than a Valve behaviour). Rows are not weighted by effort or importance. The scores are my judgment and the sensitivity range is stated below.

## 4. The matrix

Difficulty 1 to 5, a judgment (n4) tied to our homebrew pathing and aiming experience: 1 a single predicate, 3 pure decision logic with open inputs, 5 depends on layers our homebrew work replaces or has no Valve decode. "Remaining" is the row's share by the method above.

| # | Valve routine: what it does | Our files (n6) | In game, TESTED (n9, n2, n7) | Supported (n8 decode, unit tests) | Difficulty and why | Remaining |
|---|---|---|---|---|---|---|
| 1.01 | Ladder rule 01 TestOverride: test ConVar, DEAD in play (n8 audit, 6882, static) | ValveScheduleLadder.cs | not applicable | decoded | 1: one predicate; never fires | excluded |
| 1.02 | Ladder rule 02 BrainDisabled ([address omitted]): gate false in normal AI-ON play | ValveBrainDisabledGate.cs (5 cases) | not separately measured | decoded + unit tested | 1: one predicate | 33% |
| 1.03 | Ladder rule 03 PreGameWait (GameState 6): wait before game start | ValveScheduleLadder.cs (Rule03 5) | not separately measured | decoded + unit tested | 1: one state test | 33% |
| 1.04 | Ladder rule 04 NotAlive: not alive: yield | ValveScheduleLadder.cs | not separately measured. Run 157 diagnostic: 1,238 identical / 2 fail / 0 BNE | decoded + unit tested | 1: one state test | 33% |
| 1.05 | Ladder rule 05 Reevaluate (brain +0x1898): re-select when flag raised | ValveScheduleLadder.cs, ValveScheduler.cs | applied in control runs as a yield, not scored alone. Run 157 diagnostic: 99 / 0 / 0 | decoded + unit tested | 2: flag writers decoded; the flag changes between frames (946 rows, n9 11.28), so neither frame matches Valve | 17% |
| 1.06 | Ladder rule 06 pre-pass [address omitted] (lane Director): side effect, no row | ValveDirector.cs (see 2.x) | see lane rows | decoded + unit tested | 3: see 2.2 | 33% |
| 1.07 | Ladder rule 07 FountainHeal (in fountain, HP below 90%): idle until healed | ValveScheduleLadder.cs | applied as a yield in control runs. Run 157 diagnostic: 91 / 0 / 0 | decoded + unit tested | 1: one state test | 17% |
| 1.08 | Ladder rule 08 Retreat (ShouldRetreat [address omitted], RetreatChooser [address omitted], latch +0x1720): retreat trigger, destination, walk or zipline | ValveRetreat.cs, ValveSafeSpotScore.cs, ValveHomeSubstitute.cs (30 cases) | run 177: zipline-usable loop, 2,817 rows, FAIL. Run 182 (full 540 s, ASSUMED20 flag): n2 counts 0 RETREAT_WALK ZiplineUsable rows (bar 20), n9 counts 12 applied; n2 ruled the loop fix TESTED at full length (one run). The usable test itself stays open: Valve walks only when it is false. Run 157 diagnostic: 510 identical / 9 fail / 45 BNE (the 9 are walk versus zipline) | decoded + unit tested; the zipline-usable value is an assumed 20 (declared deviation) | 4: our movement has no Valve navigator, so the walk-versus-zipline test depends on a reachability trace we approximate | 17% |
| 1.09 | Ladder rule 09 PendingAbility (+0x1890): cast pending ability | ValveAbilityRule.cs (6 cases) | run 182: 165 yields applied. Run 157 diagnostic: 713 / 0 / 18 | decoded + unit tested | 2: timer plus button bits; the cast aim is not decoded | 17% |
| 1.10 | Ladder rule 10 DefendBase ([address omitted]): k nearest allies respond to threats | ValveObjectives.cs defend dispatch (17 cases) | run 182: 256 yields applied. Run 157 diagnostic: 674 / 1 / 6 | decoded + unit tested | 2: census plus a stand point; no pathing of its own | 17% |
| 1.11 | Ladder rule 11 Riding (USING_ZIPLINE, state 89): ride the zipline | ValveScheduleLadder.cs, ValveZiplineTasks.cs | not separately measured. Run 157 diagnostic: 141 / 2 / 4 | decoded + unit tested | 3: board, ride and dismount need the engine zipline state | 33% |
| 1.12 | Ladder rule 12 ZiplineFromBase ([address omitted]): zip out of base | ValveZipFromBase.cs (4 cases) | not measured in control. Run 157 diagnostic: 66 identical / 18 fail / 35 BNE | decoded + unit tested; second-stage checks open | 3: 18 of 119 scored rows disagree on the 157 diagnostic | 33% |
| 1.13 | Ladder rule 13 ReturnIdol ([address omitted]): carry idol home | ValveReturnIdol.cs | not measured. Run 157 diagnostic: 34 / 1 / 0 | decoded + unit tested | 2: path to base only | 33% |
| 1.14 | Ladder rule 14 SupportAlly ([address omitted]): takeover support | none | never fires for our bots (n8 index) | not applicable | 1: dead for us | excluded |
| 1.15 | Ladder rule 15 Attack ([address omitted]): attack gate | ValveEngage.cs | not applicable. n8 audit (static, 6882): gate needs Priority at least 1 and Priority is always 0, so the gate is DEAD. 6883 not rechecked | decoded | 1: dead on 6882 per n8 | excluded |
| 1.16 | Ladder rule 16 DefendObjective (LaneMode 2): defend a lane objective | ValveObjectives.cs | no evidence: no verdict produced on the rows n9 read | decoded (trigger); flag F computation open | 3: depends on the lane-mode flag source | 33% |
| 1.17 | Ladder rule 17 RetrieveIdol ([address omitted]): go get the idol | ValveIdolAssignment.cs, ValveReturnIdol.cs (16 cases for idol rules) | no evidence: no verdict produced | decoded + unit tested | 2: path to the idol | 33% |
| 1.18 | Ladder rule 18 PushLane (LaneGoal [address omitted]): walk the lane to the stand point | ValvePushLane.cs (24), ValveObjectives.cs | run 177: toward the replica goal in 48% of 1 s buckets (decoy 35%, Valve team on its own goal 50%). Run 157 diagnostic: 3,543 / 40 / 97, conditional on Valve's own goal | decoded + unit tested; select rule only partly decoded | 4: the decision is small; getting a bot there with our own pathing is the hard part | 17% |
| 1.19 | Ladder rule 19 fallback MOVE_WITHOUT_GOAL and arrival: move without goal; arrival ends the schedule | ValveMovement.cs, ValveScheduler.cs | run 175 ARRIVAL_COMPLETES. Run 157 diagnostic: 919 / 55 / 46, conditional on Valve's own goal | decoded; arrival radius only partly (Valve 48 u, ours 100/250/60 u) | 4: our arrival radius is a declared deviation | 33% |
| 1.20 | Scheduler: re-selection cadence, interrupts, yield ends schedule: brain frame, condition updater, interrupt test | ValveScheduler.cs, ReplicaWait.cs (34 cases) | run 177: 952 yields applied; fix b4e6ca2 cut last-of-life yields from 19 of 181 to 6; run 182: 853 (15.8 per actor-minute) | decoded + unit tested; class-mask membership of conditions not decoded | 3: the condition lifecycle is subtle but pure logic | 33% |
| 2.1 | Lane nodes, resampling, curve, node count: lane data | ValveLaneNodes.cs, ValveLanePathTable.cs (600-line generated table), ValveLaneInput.cs (31 cases) | run 177: lane input equals native on 4,283 of 4,283 think rows (a read of native values; n9 marks laneNodes a substitute) | decoded + unit tested | 3: table is generated from Valve data; no pathing of ours inside | 17% |
| 2.2 | Lane front S/O/stand, pullback, assignment, Director objectives: where the lane front sits by minute | ValveDirector.cs (35), ValveObjectives.cs (9) | not measured alone. Whether Valve's first-minute front is floor or guardian+128 is UNKNOWN | decoded + unit tested | 3: the first-minute front formula is unresolved | 33% |
| 2.3 | Front ground-drop trace (mask 0x3011, two 2,000 u traces): drop the stand point to the ground | ValveGroundDrop.cs, FirstBot/NativeFrontDrop.cs (11 cases) | run 179, 86 s: first live minute 3,848 of 3,980 drops failed (96.7%); from 61 s 16 of 1,718 failed (0.9%), without the up trace (n2, one run, 26 s of data). Whether Valve itself also double-misses in its first minute is open (n8). Run 182 has no front-drop field; run 183 will test the up trace | decoded (statically); the bits of mask 0x3011 not decoded | 4: tied to our ground snap; the first-minute front (R=0) is the open case | 33% |
| 2.4 | PUSH_LANE stand: front minus safety, plus or minus 200 u side draw, SafeSpot: stand point | ValvePushLane.cs, ValveSafeSpotScore.cs (29 cases) | run 177 goal following (row 1.18); side re-roll unmatched (declared deviation) | decoded + unit tested | 3: stand z and ground drop depend on 2.3 | 17% |
| 2.5 | Engage position, UnderFire, engage radius, standpoint ring: where to stand in a fight | ValveEngage.cs (18 cases) | not measured in a control run | decoded + unit tested | 3: helper functions decoded late; the threat sampler lives with SafeSpot | 33% |
| 3.1 | Enemy choice: ChooseEnemy, retention, per-candidate visibility, pick LOS (mask 0x1041): which enemy | ValveTargeting.cs, ValvePickLos.cs, ValveUnits.cs, ReplicaEnemyState.cs, ValveRetentionPrev.cs; host NativePickLos.cs (63 cases) | only the seen-list bit: 23,133 eligible rows, 0 mismatches (equivalence of one decoded bit, not of the choice). Enemy retention on run 157: 1,133 identical / 1 fail / 6,028 BNE | decoded + unit tested | 3: the retention state is written by the pick itself, so exact inputs are hard to capture | 33% |
| 3.2 | Last hit, perception, melee, buffs: last-hit targeting | ValveTargeting.cs (LastHit 15 cases) | not measured | partly decoded. n8 audit (static, 6882): last hit is DEAD because the authored keys are ignored | 1: dead on 6882 per n8 | excluded |
| 3.3 | Aim point by entity class (vtable +0x610), attachments, trooper aim, idol mirror: where to point the crosshair | ValveAim.cs (pure); our executor ValveAimMotor.cs, LeashingNativeController.BAim.cs, NativeAim.cs (BAim.Tests 25 cases; ValveReplicaTests 24 shared) | not shown in a control run: aim is not under REPLICA_CONTROL, N5_B_AIM defaults OFF, and the seating refuses control with our aim (n6). The earlier hybrid build USER called lifelike used Valve's own aim, so it is not evidence for our replica aim (n1's record, not rescored) | decoded + unit tested; head chance and shot error are our own guesses (n8: unknown) | 3: we have homebrew aim experience, so the point choice is easy; the unauthored error values and the seating reconcile are the work | 33% |
| 3.4 | Final aim smoothing, recoil and spread: how the crosshair moves | our own homebrew aim motor stands in (turn rate, settle, jitter) | not measured. n8 11.28 index calls the aim model decoded; n8 11.03 inventory says final smoothing and recoil are NOT decoded: the later one is used. N5_B_AIM_PARITY logs native turn rate for comparison; no parity result read | not decoded | 5: the part players feel; no Valve decode to copy and our homebrew aim is what exists | 83% |
| 3.5 | Gun: CombatDecision [address omitted], GunAttack [address omitted], Reload [address omitted], weapon range: when to fire and reload | ValveGun.cs (inside the shared 24 cases) | not measured in a control run | decoded per n8 index 11.28; not in the 11.03 inventory | 3: decision ladder is plain logic | 33% |
| 4.1 | Movement executor: move-without-goal, native tick movement, navigator finish, goal refresh: how the bot actually walks | ValveMovement.cs, ValveControlPlan.cs, ReplicaGoalSnap.cs, ReplicaSeating.cs; ours: GoalDelegationAdapter.cs, LeashingNativeController.Delegation.cs (116 cases) | seated 6 of 6 in runs 177 and 182; goals reached (177 median goal distance 445 u; 182 holds 23 s under the 30 s bar). NOT clean: steered share 62% (177) fell to 50% (182); toward-goal 48% to 44%; MoveTo 58.6 per actor-minute (bar 25 under review); Resume 2.15 (bar 1) FAIL; snap-null 29 of 1,732 (bar 5) FAIL; 1,185 of 1,971 goal changes (60%) re-send the previous goal | decoded; ours is a stand-in, not a port | 5: we steer through our own homebrew pathing, not Valve's navigator | 17% |
| 4.2 | Valve pathing hooks: navigator path request, hull-aware distance ([address omitted], [address omitted]): the engine's own path | our homebrew nav / pathing stands in | not applicable: no Valve code runs on team 2 | not decoded | 5: this is the layer our homebrew work replaces; it is the largest known gap between replica and Valve | 100% |
| 4.3 | Stuck teleport: engine unstick | none | not replicable (no setter) | not applicable | 1: cannot be done | excluded |
| 5.1 | Zipline usable condition, finder, reachability, tasks, lane gate: use the zipline | ValveZiplineFinder.cs, ValveZiplineTasks.cs, ValveZipFromBase.cs, ValveModifierState.cs (36 cases) | run 182 (ASSUMED20 flag, 540 s): loop rows 0 for retreat walk by n2, 12 applied by n9, against 2,817 in 177; ruled TESTED at full length. Completions: ZIPLINING 215, RETREAT_ZIPLINE 84. The Valve team walks only when the usable test is false (56 of 56, 12 of 12), so the usable test remains open | decoded + unit tested; the usable value is assumed | 3: board, ride, dismount are engine state; the usable test is open | 17% |
| 5.2 | Zipline loop stopper: none found in Valve (n8) | not applicable | not applicable | decoded: none exists | 1: nothing to port | excluded |
| 6.1 | Director and objective choice, defend-base census, lane assignment: what the team goes for | ValveDirector.cs, ValveObjectives.cs (counted in 2.2) | not measured in control | decoded + unit tested | 3: several small decisions | 33% |
| 6.2 | Soul orb target: pick up orbs | none identified in n6's map | no evidence | decoded (n8 11.03); implementation UNKNOWN | 2: small | 67% |
| 7.1 | Ability chooser (Infernus), pending-ability writers, use-ability schedule: which ability and when | ValveAbilityRule.cs, ValveShopAndAbilities.cs (13 cases) | no evidence on casts. n9 lists ability casts as not decoded while n8 lists the Infernus chooser decoded: the two do not agree and I did not resolve it | decoded (n8) + unit tested | 3: timer plus button bits; where the cast aim happens is not decoded | 33% |
| 7.2 | Ability choosers of other heroes: other heroes | none | no evidence | partly decoded | 3: one chooser per hero | 83% |
| 7.3 | Shop gate and buy-now: when to buy | ValveShopAndAbilities.cs; LeashingNativeController.Purchases*.cs | no evidence (REPLICA_DISABLE_BUY kill switch exists) | decoded + unit tested | 2: gate and a purchase call | 33% |
| 7.4 | Item choice and build order: what to buy | ValveShopAndAbilities.cs (prescribed build, data in valve_builds.kv3) | no evidence | partly decoded | 3: item picks random per n8 index; MVP uses a prescribed build | 67% |
| 8.1 | Camps: jungle camps | none | not looked at (n8) | not decoded | 3: unknown scope | 100% |
| 8.2 | Mantle and dash handling beyond the REEVALUATE flag: movement tech | none | not looked at (n8) | not decoded | 3: unknown scope | 100% |
| 8.3 | Brain class-mask membership of conditions (+0x80/+0xa4): which conditions interrupt which schedules | none | not applicable | not decoded | 2: a data table to read | 100% |
| 9.1 | Constants, difficulty profile, native-field maps: infrastructure | ValveDifficulty.cs, ValveConstants.cs, ValveNativeFields.cs, ValveNativePlausibility.cs (28 cases) | 6883 only guard: native-field guard accepts only 6882 and 6883 | decoded + unit tested | 2: data entry; re-find on 6890 is 45 constants | excluded |
| 9.2 | Verification harness: shadow, replay, row contract: proves what matches Valve | ValveShadow*.cs, ValveReplay*.cs, ValveRowContract*.cs, ValveHostedThink.cs (69 cases) | rule (A): five scored runs (154, 155, 156, 157, 161): VALID 0, IDENTICAL 0, FAIL 0, every decision row BNE | built | 4: laneNodes and safeSpotTests still substitutes; retention inputs written by the decision itself | excluded |

## 5. Total

1. Counted rows: 38 of 46. Mean credit: decoded 80%, implemented and unit tested 82%, works in game 17%.
2. **Remaining share, all counted rows: about 40%** (SUPPORTED estimate; method in section 3; not measured).
3. Sensitivity: if only a fully clean in-game result counted (the half-credit "works with a defect" rows scored 0), the remaining share is about 46%. If any in-game showing counted in full, it is about 35%. In game, 0 rows earn full credit, 13 earn half and 25 earn none.
4. By stage: decoding is about 20% remaining, implementation about 18%, in-game proof about 83%. The work left is mostly proof in game, not writing code; and rule (A) proof covers all of it and is at zero.
5. Rows with nothing decoded: 5 of 38 counted rows have decoded credit 0 (camps, mantle and dash, class masks, Valve's own pathing, final aim smoothing).

## 6. Open items and conflicts, not resolved by me

1. **Aim model decoded or not:** n8's 11.28 coverage index lists the aim model as decoded; n8's 11.03 inventory says final smoothing and recoil are NOT decoded. I used the later one.
2. **Ability decode:** n9's 11.06 mail says ability casts are not decoded; n8 lists the Infernus chooser as decoded. Not resolved; the in-game cell is 0 either way.
3. **Zipline loop count:** n2 counts 0 retreat-walk loop rows in 182, n9 counts 12 applied; both pass the bar of 20. Different filters.
4. **Front drop wording:** n9's 11:06 evidence column says "NOT working". n2's 11:08 split shows 96.7% failures in the first minute and 0.9% after. I used n2's split.
5. **Code counts differ by commit:** n6 49 files and 4,398 lines; mine 50 and 4,367 on 40a1370.
6. **Not on the staged branch** (separate tips): ALIGN gate e2300ba, SAME_GOAL_NO_RESEND 3bb9578, the parked structure-ignore and solid-as-hit candidates.
7. **6890:** the live install updated to 6890; our work is on 6883. Moving to 6890 is a USER decision via n1 and would mean re-finding about 45 native constants.

## 7. Sources

n8 11.03 inventory and 11.04 routine list (static; nothing run by n8); n6 11.06 code grouping and aim answer; n9 11.06 evidence column and 182 jank mail, 11.07 182 score; n2 11.06 and 11.08 rulings; n7 11.04 scorecard; n8 coverage and live-dead indexes of 2026.11.28. I assembled and scored; I did not run any run or test. n2 review pending.
