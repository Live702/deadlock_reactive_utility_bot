**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-00.25
**Updated:** 2026.12.03-16.28
**Purpose:** Collect the movement run configurations, significant observations and source lookup in readable reference tables.
**Audience:** The attending developer inspecting or extending the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: in-review
RM.prov.author: Original movement implementers n5 and n6; comprehension revision by Codex for n3.
RM.prov.grounding: Original movement history by n5 based on run manifests and logs 1-134; revision cross-read D23 run register, D24 movement mechanism record, D67 modular architecture and supplied source/test projects; inherited counts were not recomputed.
RM.prov.supersedes: 2026.12.02-00.25_helper_ch03b-homebrew-pathing-and-movement-run-history.md
```


## Recap

The movement work produced a useful lane-walking prototype and identified concrete failures in goal selection, input ownership and traversal. It did not produce a matched demonstration of custom movement reaching Valve's quality. This page collects the movement evidence behind [D03's explanation](D03_2026-12-02-00-25_helper_ch03a-homebrew-pathing-and-movement.md); the [project-wide runs and learnings](.super/reference/D147_runs-and-learnings.md) provides the wider chronology.

# Movement runs and evidence

**Path planning** finds a route. A **follower** advances through points on that route. A **movement executor** turns the requested motion into the player command's forward/sideways values and buttons. **Delegation** means sending our destination to Valve's movement system. **Oscillation** means repeatedly switching actions or goals without useful progress. **Holding** means staying at a selected position; it is distinct from being stuck while trying to travel.

**Evidence basis.** **SUPPORTED** marks the inherited observations and code/configuration readings summarized here; they were not recomputed for this revision. **TESTED** is reserved for a result counted from a game run by the team, and the linked source records retain those original labels. **USER judged** marks a human observation; **UNKNOWN** marks an outcome the evidence does not establish. Build numbers identify different versions of Valve's game and are retained where they help locate the code or interpret a comparison. Distances and speeds use the game's world-coordinate units.

## 1. Which implementation ran?

Amber is team 2; Sapphire is team 3. **Native code** means Valve's compiled game code; its **scheduler** advances sequences of bot tasks. **AI switches** are settings that enable or disable parts of bot behavior. A recorded "AI switches off" setting does not mean the whole native brain or its task runner was stopped.

**Table basis: SUPPORTED**, from the inherited manifests and run register.

| Runs | Game build | Movement arrangement | What the configuration can establish |
|---|---|---|---|
| 1–2 | Not identified here | Initial test-harness checks | The manifests record setup, but no outcome field |
| 5 | 6868 | Custom movement on Amber, Valve movement on Sapphire; Valve aim | An early hybrid: our goals/movement combined with existing aiming |
| 7, 7b, 7c, 7d | 6868 | Engine path queries with our route follower and aim; AI switches off | The independent-follower candidate; not proof that the whole native brain stopped |
| 8–12 | 6868 | Custom movement on Amber, Valve movement on Sapphire; Valve aim and AI enabled | Early measurements of holding, travel speed and unwanted inputs |
| 13a–40 | 6868 | Our Amber goals delegated to Valve; Valve movement on Sapphire | Goal policy and order delivery with native movement in both conditions |
| 43–48 | 6871 | Utility comparison and input-recording studies; configurations differ | Decision-recording coverage, not a controlled movement-quality result |
| 52–58 | 6875 | Custom movement on Amber with Valve aim and AI enabled | Holding, route and mantle-input diagnosis |
| 59–75, selected runs | 6875–6877 | Valve movement on both teams | The fallback configuration used to reach game endings |
| 65, 67 | 6875 | Custom movement on Amber; hold-input and hold-progress changes | Narrow checks of hopping and repeated selection of the current position |
| 71, 74 | 6875–6877 | Custom movement with a later delegation fallback | Failure to find a path segment, then handoff to Valve when that happens |
| 107–134 | 6882 | Later 6v6 integration; our final input, Valve paths through move orders, AI switches off | Full-game progress with remaining native scheduler dependence |
| 162–183 | 6883 for the final control build | Replica-selected goals delegated to an active Valve brain | A later control experiment, outside the custom-controller comparison |

Earlier tests used smaller configurations. Run 7d, for example, reports six bot seats. The later target was **6v6 Infernus, primary fire only, no purchases and no ability use**; that target must not be projected backward onto every early experiment.

## 2. Significant tests and what they taught us

**Table basis: SUPPORTED**, from the inherited movement reports and register; human judgments and unknown outcomes are identified in the relevant rows.

| Run or comparison | Observed result | Material learning or limitation |
|---|---|---|
| 5 | Ran for about nine minutes and exited cleanly. The run register carries a team report of a user judgment that the combined bot looked lifelike (**SUPPORTED**). | A promising early hybrid, but the judgment does not isolate movement quality and no comparable movement score is recorded. |
| 7d | Across its six seats, bots stood still for roughly five to seven minutes of an eight-minute window. All six fired. | The route/follower candidate was not practically mobile enough. Its causes included holding and input-delivery failures. |
| 11 versus 12 | Amber still spent about half or more of each eight-minute window stationary. Sapphire's Valve-controlled movement recorded no stationary time under the report's metric. | Near-goal holding remained even after changes intended to make the bot leave unproductive positions. |
| 12, exit condition | The new condition for leaving a held position never fired in the observed sample. | The test does not establish whether that condition would fix the intended case. |
| 13a–40 | Orders went through Valve's movement. | These runs tested our choice and delivery of goals, not the custom movement executor. |
| 43–48 | About 85,000 completed decisions were recorded, but none included all inputs needed to replay the decision. | Final scores could be inspected; complete decision reproduction and tuning from those records remained limited. |
| 57 versus 65 | Recorded hold hops fell from 71 to none after a hold-only mantle-input block. | A useful input-ownership finding. The builds differed in other ways too, so the comparison does not isolate the block as the sole cause. |
| 67 | Tested an exit from repeatedly selecting the position already held. | Its quantitative outcome is **UNKNOWN** in the evidence assembled here. |
| 71 | One lane stood still for about six minutes after no acceptable path segment was found. | A failed route needs an explicit response; zero movement can otherwise persist. |
| 74 | Added fallback to Valve movement when our path segment was missing; exited cleanly. | The configuration acquired a native-path dependency. A clean exit alone does not show the stall frequency improved. |
| Selected runs 60–75 | Ten games ended normally with Valve movement on both teams. | Existing movement supported progression through a match; these were not custom-controller wins. |
| 109, 125, 127, 130, 133 | Five later 6v6 games reached the game's normal ending. | The combined integration could complete matches, while still using Valve paths and scheduler machinery. |
| 118 | About one fifth of bot time was recorded as stuck. | Recovery quality varied substantially between versions. |
| 134 | The staged demonstration stopped with an error before game end. | Its clocks disagree in the source records; see the duration note below. |

The early speed comparisons and the later match completions answer different questions. The former expose movement weaknesses over short windows; the latter establish that a larger integration could reach an ending. Neither provides a controlled, end-to-end demonstration that the custom executor matched Valve's movement.

## 3. Early movement measurements

### Independent-follower candidate: run 7d

The report defines "stationary" as horizontal displacement within one world unit for at least three seconds during the same life. The observation window was eight minutes. These values are **SUPPORTED** by the inherited report, not a remeasurement.

| Bot seat | Stationary time | Average speed, world units/second |
|---|---:|---:|
| Amber 1 | 288 seconds | 39 |
| Amber 4 | 308 seconds | 30 |
| Amber 6 | 302 seconds | 38 |
| Sapphire 1 | 303 seconds | 30 |
| Sapphire 4 | 361 seconds | 18 |
| Sapphire 6 | 418 seconds | Less than 1 |

Sapphire 6 traveled only about 330 world units in total. The frame-cost report also exceeded the team's allotted time for a simulation step: about 35 milliseconds against a roughly 16-millisecond allowance. That allowance was an engineering check, not the user's criterion for lifelike play.

### Custom Amber movement: runs 11 and 12

Each observation window was eight minutes. Stationary time remained substantial even when the bot was near its current destination. **Table basis: SUPPORTED**, inherited run-11/run-12 reports.

| Amber seat | Stationary time, run 11 | Stationary time, run 12 | Average speed, run 11 | Average speed, run 12 |
|---|---:|---:|---:|---:|
| 1 | 263 seconds | 244 seconds | 94 units/second | 101 units/second |
| 4 | 252 seconds | 247 seconds | 104 units/second | 97 units/second |
| 6 | 293 seconds | 288 seconds | 72 units/second | 77 units/second |

A separate pure-Valve reference, called "Native C" in the reports, recorded roughly 360–390 world units/second on two Amber seats. Different runs and seatings make that a sense of scale rather than a controlled speed comparison. The record contains no matched custom-versus-Valve result establishing equivalent movement quality.

## 4. Holding, recovery and traversal

**Mantling** is climbing over a ledge. A **plinth** is the raised platform around an enemy shrine. The task is complete only when the bot reaches and can use the destination; selecting a climb or sending movement input is an intermediate step.

**Table basis: SUPPORTED**, inherited diagnosis and measurement reports; this pass did not isolate the changes in a new game.

| Issue | Evidence | What remains unresolved |
|---|---|---|
| Re-selecting the current position | Most sampled stationary windows in run 8 were holds very close to a newly selected stand point. | The decision could be unproductive even when the executor correctly held the goal. |
| Direction input without travel | Runs 7/7b recorded stationary bots; reports attributed this to missing direction keys on that path. | Input values and actual displacement need separate checks. |
| Jumping during a deliberate hold | Run 57: 71 hold hops in 259 holds. Run 65 with hold-mantle blocking: none in 230 holds. | Other changes prevent a single-variable causal conclusion. |
| Repeated recovery actions | Run 109 recorded about 890 recovery steps and 410 recoveries; run 133 about 500 steps and 260 recoveries. | More recovery activity is not itself evidence of better route completion. |
| Stuck time | About 13 percent in run 107; roughly 2–4 percent in runs 109–132, with other changes in flight. Run 118 was worse, at about 20 percent. | The improvement cannot be assigned to one recovery change from this comparison. |
| Ziplines | Two rides recorded in run 122 and two in 124; other reported tests generally recorded none. | The custom boarding metric disagreed with the observed rides. Reliable boarding was not established. |
| Shrine platforms | One judged climb in run 127, none in run 130. Earlier run 109 selected platform approaches without reaching them. | The climb features were not shown to resolve base entry consistently. |
| Tower pressure | Run 111 never named a tower in about 44,000 tower-trade decisions; run 116 recorded no applied hero damage on structures. | Completed movement and a game ending did not establish useful hero pressure on objectives. |
| Native fallback under disabled AI switches | Native fallback movement appeared in about 3 percent of sampled run-107 states and about 13 percent in run 109. | The native scheduler remained active, so these runs cannot establish complete brain independence. |

A schedule is Valve's sequence of tasks for an activity. Sending `MoveTo` installs such a sequence; the native task runner builds and advances the path. The later integration used that route even though our code wrote the final player input. The [movement mechanism record](.super/system-docs-r2/docs-r2/chapters/D24_00a_brain-off-movement.md) explains the calls and the recorded fallback behavior.

## 5. Full-game results and source lookup

The five normal endings in the later integration occurred after approximately 18–25 minutes of game time. This is elapsed time in the simulated match, not the time on a wall clock.

**Table basis: SUPPORTED**, normal endings and clocks carried from the inherited register.

| Run | Ending game time | Result in the inherited register |
|---|---:|---|
| 109 | About 18½ minutes | Normal game end |
| 125 | About 22 minutes | Normal game end |
| 127 | About 21½ minutes | Normal game end |
| 130 | About 19½ minutes | Normal game end |
| 133 | About 25 minutes | Normal game end |
| 134 | About 15 minutes on the manifest's game clock | Error; no game end |

For run 134, the register records about 16 minutes while the manifest's game clock records about 15 minutes. How those time bases relate is **UNKNOWN** in the source. This discrepancy does not change the recorded outcome: the run stopped before a normal game ending.

| Lookup | Location or identifier |
|---|---|
| Detailed inherited run entries | [Run register](.super/D23_2026-12-01-18-24_helper_run-register-detail.md) |
| Later control and reconstruction runs | [Run ledger](D10_2026-12-01-18-24_helper_run-ledger.md) |
| Movement calls, source paths and AI-switch observations | [Movement mechanism record](.super/system-docs-r2/docs-r2/chapters/D24_00a_brain-off-movement.md) |
| Hold-only mantle-input block | Commit `c63d30a`, setting `N5_HOLD_MANTLE_BLOCK` in the supplied `bot/code-r2` history |
| Custom follower and input composition | `FirstBot/FirstBot.cs`, `ComposeForFrame`; `FirstBot/GlobalNav.cs`; `FirstBot/ApprovedGroundMovement.cs` |
| Delegated goal delivery | `FirstBot/Decision/Motor/GoalDelegationAdapter.cs` |
| Custom recovery and traversal | `FirstBot/LeashingNativeController.OwnUnstick.cs`, `FirstBot/LeashingNativeController.OwnZipline.cs`, `FirstBot/LeashingNativeController.PlinthClimb.cs` |

Run labels and source settings should be checked before reproducing a test. Several historical configurations combined our goals with Valve movement, and settings named `ours` still used existing helpers. The [movement overview](D03_2026-12-02-00-25_helper_ch03a-homebrew-pathing-and-movement.md) explains those responsibilities; the global [runs-and-learnings page](.super/reference/D147_runs-and-learnings.md) identifies useful starting points across the project.

## Navigation

1. [Previous: Our own movement](D03_2026-12-02-00-25_helper_ch03a-homebrew-pathing-and-movement.md)
2. [Contents](D00_00_README.md)
3. [Next: Our own aim](D05_2026-12-02-00-25_helper_ch05-homebrew-aim.md)
