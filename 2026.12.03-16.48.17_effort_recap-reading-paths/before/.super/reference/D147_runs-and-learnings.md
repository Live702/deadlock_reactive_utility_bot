**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.02-18.40
**Updated:** 2026.12.03-16.28
**Purpose:** Consolidate significant run configurations, practical learnings, evidence limits and useful starting points for the attending developer.
**Audience:** Developers inspecting the code and deciding which results or configurations to investigate.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed Author root path)

```tags
RM.doc.kind: reference
RM.lifecycle.stage: in-review
RM.prov.author: Codex for n3
RM.prov.grounding: D02-D05 inherited evidence; direct reading of original utility-input-coverage and run6-combat-admission research; D23 detailed run register; D10 ledger; D42/D43 native comparison reports; package CODE_MAP-r4.md and runs-r2/README-r3.md; cited commit objects checked in code-r2, no game run or rescoring.
```

## Recap

The most useful run depends on the question. The early hybrid is a lead for inspecting lifelike play, the movement comparisons expose concrete controller failures, and later native comparisons test narrow reconstruction claims. No run establishes a finished, accepted reactive utility bot across the full intended behavior.

# Runs and learnings

## Read the configurations first

A **run** is one recorded test. A **build** is a version of Valve's game. A **commit** identifies our code version. An **executor** carries out movement or aim; **delegation** sends our chosen goal to Valve's executor. A **replica** is our attempted copy of Valve's decision logic. In **shadow mode**, it computes beside the live Valve bot without controlling that bot. In **control mode**, it supplies goals for a bot to follow. A **native bridge** is our C++ library connecting our requests to functions inside the compiled game.

"AI switches off" records settings, not proof that the entire Valve brain stopped. Historical move orders still used Valve's **scheduler**, the component that advances task sequences. A normal game ending means the game reached its own end condition; it differs from a test program stopping the server after a time limit.

The later behavior baseline was **6v6 Infernus, primary fire only, no purchases and no ability use**. Early component tests used smaller setups. Durations below are elapsed game time unless otherwise stated.

**Evidence basis.** This page is a **SUPPORTED** synthesis of inherited measurements, reports, code records and the archived-run inventory; it does not add a new **TESTED** game result. **USER judged** identifies a human assessment. **UNKNOWN** marks an unestablished result. The linked run records retain their original per-row evidence labels.

## 1. Early utility, movement and aim

**Table basis: SUPPORTED**, unless a row explicitly identifies a human judgment or unknown outcome.

| Runs and game version | Configuration or code | What happened | Useful learning or limitation |
|---|---|---|---|
| 1–2, initial harness | Commit `11479aa`; Deadworks 0.6.5 | Setup manifests exist without outcome fields. | The test environment was being established; no play-strength result follows from those manifests. |
| 5, build 6868 | `b3db599`; custom utility/movement with Valve aim | Exited cleanly after about nine minutes. The inherited project record attributes a "first lifelike build" judgment to the user. | A useful qualitative starting point for the hybrid. The judgment did not isolate movement or supply a controlled comparison. |
| 6, early combat investigation | Custom candidate and sight checks; inherited diagnostic reports | Nearby enemies existed in raw observations but were absent from the admitted combat candidates. | Investigate observation and visibility admission before tuning combat scores. The record did not establish one sufficient fix. |
| 7 series, build 6868 | Engine route queries with our follower and aim; AI switches off | The final six-seat test spent much of its eight-minute window stationary. | Movement input delivery and unproductive holds were unresolved. This was not the later full 6v6 baseline. |
| 11–12, build 6868 | Custom Amber movement with Valve aim; Valve movement on Sapphire | Amber remained stationary for about half or more of the observation window. | Clear evidence of the early movement weakness; the new held-position exit did not trigger in the observed sample. |
| 13a–40, build 6868 | Delegation began at `facdeb3`; run-36 code is `615372d` | Our goals were delivered through Valve movement. Later user comparison judged run 48 worse than run 36. | Useful for examining goal policy and delivery; movement in these tests was not entirely custom. Run 36 is a historical comparison point, not an accepted best build. |
| 43–48, build 6871 | Candidate versions around `615372d`, `ec55d3c`, `891a430`, `d4a8a6a`, `824f8ac`, `60e202b` | About 85,000 completed decisions were recorded, with final scores but no complete input set for reproducing them. Run 48 drew a negative user judgment for missed wave advances and jumping in place (**USER judged**, recorded in the unpackaged modular implementation plan). | More recorded decisions did not make the underlying decision process reproducible. A play-strength winner is **UNKNOWN** from these variants. |
| 57 versus 65, build 6875 | Hold-only mantle blocking; commit `c63d30a`, setting `N5_HOLD_MANTLE_BLOCK` | Recorded jumps during holds fell from 71 to none. | A narrow input-ownership result. Other build changes prevent isolating the block as the sole cause. |
| Selected 60–75, builds 6875–6877 | Valve movement on both teams | Ten games ended normally. | Existing movement supported full-match progression; these were not wins for the custom executor. |
| 71 versus 74, builds 6875–6877 | Run 74 `f5defde` added delegation when our route segment was absent | Run 71 had a long stationary period; run 74 exited cleanly. | The fallback added a Valve movement dependency. A measured reduction in stalls was not established. |
| 105, build 6880 | `c65205a`; our utility with Valve execution; user demonstration | The server stopped with an error before a normal game ending. | A long demonstration did not establish successful completion of that scenario. |
| 107–134, build 6882 | Later 6v6 integration; our aim and final inputs; Valve paths/scheduler still used with AI settings disabled | Runs 109, 125, 127, 130 and 133 ended normally. Traversal and structure pressure remained weak; run 134 stopped with an error. | The integration could complete games, but the results did not establish lifelike play or complete independence from Valve's brain. |

The detailed movement observations and their comparison limits are in [D04](../../D04_2026-12-02-00-25_helper_ch03b-homebrew-pathing-and-movement-run-history.md). The different aiming implementations are explained in [D05](../../D05_2026-12-02-00-25_helper_ch05-homebrew-aim.md). Their results should be interpreted in their specific configurations rather than merged into one progressing score.

The run-48 human comparison recorded in these tables comes from the unpackaged `2026.11.26-17.39_plan_modular-bot-implementation.md`; the architectural source explains the resulting module boundary separately.

## 2. Replica control and native comparisons

**Rule A** was the requirement that our reconstructed decision matches Valve's decision given the same inputs. A **schedule** is the selected sequence of tasks. In the reconstruction tests, matching movement **axes** means matching the forward and sideways values of a player input command; it does not establish that every button or the full bot behavior matched.

**Table basis: SUPPORTED**, carried from the ledger and native comparison reports; none of these measurements was rescored for this revision.

| Runs and game version | Configuration or code | What happened | Useful learning or limitation |
|---|---|---|---|
| 154–157 and 161, build 6883 | Replica shadow comparisons; `74bda43`, `6bb4968`, `189398e`, `bc9a64d` | The strict Rule-A assessment accepted no decision rows as valid. Diagnostic schedule disagreement was roughly one fifth to one quarter in the cited runs. | Substitute and self-dependent inputs prevented the intended equivalence claim. Agreement rates alone did not establish a faithful brain copy. |
| 162–168, build 6883 | First replica-control integrations; first applied orders at `53595ef` in run 168 | Early runs exposed delivery defects; run 168 recorded applied orders in a short test. | A generated goal and an applied goal need separate evidence. |
| 170, build 6883 | `53595ef`; our goals delegated to active Valve AI | Valve replaced our movement orders shortly after they were issued. | Two competing decision owners made the bot's behavior hard to attribute to our code. |
| 173–177, build 6883 | Arrival and task-completion changes, ending at `b4e6ca2` | Some long holds were removed; a later change exposed repeated zipline-retreat orders. | Fixes to action completion could create new repeated behavior elsewhere. |
| 182, build 6883 | `40a1370`; delegated control with zipline change | The zipline loop improved, while repeated order/resume behavior and failed position snaps still missed the team's checks. | The most fully scored later control comparison in the package, useful for diagnosis rather than a passing release. |
| 183, build 6883 | `3f7f431`; last completed control run | Clean exit after about ten minutes. Projecting the lane-front position onto the ground still failed its check, especially early in the match. | Latest completed control code is not the best-tested or accepted bot. Some results remain unscored. |
| 184, build 6883 | `e6db99f`; native bridge calling Valve aim, firing off; AI settings disabled | All 12 seats moved to lane goals in the recorded test. About 400,000 native aim calls completed without a native fault. | The binding and limited lane-goal behavior worked. Movement still used `MoveTo` and Valve's scheduler; the whole brain was not stopped. |
| 185–186, build 6883 | Pure-Valve references; `e6db99f`, then `bb8d7f0` with aim observation | Run 186 recorded an aim point at about the same height as the bridge. | The bridge test used largely stationary targets with firing off; the reference involved moving combat, so tracking accuracy was not a fair head-to-head comparison. |
| 187, build 6883 | `6b57a8a`; movement reconstruction observing pure-Valve play | Forward/sideways values matched on about 99.9 percent of compared commands; the script's combined axes/key-field comparison reported about 15 percent, with its key-field mapping unverified. | Strong partial evidence for the movement step. Button mapping and some axis differences remained unresolved; the copy was observing, not driving the bots. |

The historical [run ledger](../../D10_2026-12-01-18-24_helper_run-ledger.md) carries exact control-run settings and results. The [run-186 aim report](../system-docs-r2/native-bridge/D42_2026-11-30_run-186-benchmark-aim.md) and [run-187 movement report](../system-docs-r2/native-bridge/D43_2026-11-30_run-187-movement-compare.md) supply the detailed native comparisons. The underlying [run register](../D23_2026-12-01-18-24_helper_run-register-detail.md) preserves earlier configuration and outcome records.

## 3. Which result should I inspect first?

There is no single demonstrated "best bot" in this package. The strongest starting point depends on the behavior or claim you want to investigate.

| Your question | Useful starting point | Why this is useful | Boundary |
|---|---|---|---|
| What did the user find promising? | Run 5, commit `b3db599`; [D05's hybrid account](../../D05_2026-12-02-00-25_helper_ch05-homebrew-aim.md) | The recorded lifelike-play judgment concerns this utility-plus-Valve-aim combination. | A qualitative judgment, not proof of custom aim quality or superiority to Valve. |
| Why did our custom movement stall? | Runs 7d, 11–12 and 57/65; [movement evidence](../../D04_2026-12-02-00-25_helper_ch03b-homebrew-pathing-and-movement-run-history.md) | These distinguish holding, input ownership and traversal problems. | Test setups differ, so their numbers must not be treated as one controlled score. |
| What is the best logged later control comparison to debug? | Run 182, commit `40a1370`, package `bot/runs/run182/` | Its control behavior has a fuller scored account than run 183. | It still used an active Valve brain and failed important checks. |
| What code last completed a control test? | Run 183, commit `3f7f431` | It identifies the latest completed historical control state. | It failed its lane-front projection check and was not fully play-verified. |
| What is the latest completed comparison? | Run 187, commit `6b57a8a`, package `bot/runs-r2/run187/` | Archived evidence exists for the reconstructed movement-step comparison. | It was a Valve-played reference test, not our bot playing. |
| How do I understand the actual utility equations? | [The equations walkthrough](D146_reactive-utility-equations.md), then the named code versions | It connects formulas, variables and tuning decisions to concrete examples. | A worked calculation must be distinguished from a decision reproduced from game inputs. |

## 4. Finding and trying the code

The following are paths inside the handover package, not web links. The viewer serves the documentation folder; use a file manager or terminal for the sibling `bot` folder.

| Package location | What it contains |
|---|---|
| `bot/CODE_MAP-r4.md` | Code groups, branch pointers and the code selected at packaging |
| `bot/code-r2/` | The local Git repository with retained source history; the code used in a run is identified by its commit |
| `bot/runs/run177/`, `bot/runs/run180/`, `bot/runs/run182/` | Archived control-run evidence; run 180 is partial |
| `bot/runs-r2/run187/` | Archived reconstruction comparison, including its logs and speed/integrity scorecard |
| `bot/runs-r2/README-r3.md`, `bot/runs-r2/MANIFEST-r2.md` | Corrected archive inventory and locations of other original logs |
| `bot/setup-r2/SETUP-AGENT.md` | Setup instructions for a matching game environment |

Most early logs and the full rule-A corpus are not archived in this package. Their records identify the original log prefixes, but reproducing those measurements requires obtaining the corresponding logs separately. The archived subset should not be mistaken for every run listed above.

To inspect a historical version without changing the supplied checkout, run `git show <commit>:<path>` from `bot/code-r2`. For example, `git show b3db599:FirstBot/FirstBot.cs` shows the early hybrid source. The run commits cited in this page were checked to exist in the packaged repository. A branch's current head can contain changes made after the cited run, so use the run commit when reproducing that configuration.

Offline tests run the relevant code without launching the game and can be explored first. The source tree includes `tests/TargetChoice.Tests` for decision code, `tests/BAim.Tests` for the C# aim model, and `tests/NativeBridge.Tests` for the native-library loader and guards. The native C++ build instructions are in `bot/code-r2/native/README.md`. These are entry points to inspect, not a claim that their present state has been rerun for this documentation pass. Some source comments describe earlier states; the run-specific evidence above supplies the later observed results.

Game bindings are tied to the recorded game build. Reading code or passing offline checks does not make an old configuration compatible with the current game install. Follow the packaged setup instructions for a matching environment before attempting a historical run.

## Navigation

[Contents](../../D00_00_README.md) · [Utility outcomes](../../D02_2026-12-02-00-38_helper_ch02-what-the-utility-brain-did.md) · [Movement evidence](../../D04_2026-12-02-00-25_helper_ch03b-homebrew-pathing-and-movement-run-history.md)
