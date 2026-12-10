**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.01-23.33
**Updated:** 2026.12.03-12.30
**Purpose:** Chapter 5 of the handover story: what our own aim tried to do, what it achieved, where it stopped and why Valve's aim is used.
**Audience:** The developer who inherits the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n2 (Claude Opus 5.5), revising the chapter first written by n6 (Claude Sonnet 5.5) for n4 and n1; revised after independent review by n3 (Codex), 2026.12.02-18.43
RM.prov.grounding: bot code at code-r2 bb8d7f0 (ValveAimMotor.cs) and the commits cited in D148; the run register and run ledger; the handover state; USER records D52 and D79; the earlier chapter, preserved in the effort 2026.12.02-18.35_effort_aim-docs-comprehension-n2; no new run was made
RM.prov.supersedes: the 2026.12.01-23.33 text of this chapter
```

# Our own aim: what it achieved and why Valve's aim is used

## Where aim stands at handover

Our own aim was used in completed matches, but the records do not establish whether it matched Valve's accuracy. Historical control builds, where our code supplied goals to Valve's live bot, used Valve's own aim. The later native adapter successfully called Valve's original aim routine; a separate C++ copy agreed on checked offline cases but did not drive aiming through a full match.

Labels follow the [Contents](D00_00_README.md) scheme. **TESTED** means a team script counted the result on a named game run. **SUPPORTED** means the claim rests on code, an offline check or a retained team report that this chapter did not recompute. **UNKNOWN** means the records do not settle it. **USER judged** marks a human observation rather than a measurement. Exact figures, commits and run names are collected in the [aim evidence reference](.super/reference/D148_aim-evidence.md).

## What aiming involves

Aiming is the part of execution that turns a decision such as "attack that trooper" into the controls a player would use. The bot first **admits** a target, meaning it accepts that the target is real, visible and allowed. It then chooses an **aim point** on the target, turns its **view angles** toward that point at a limited rate, and presses **Attack** only once the view is close enough. **Pitch** is the up-and-down view angle and **yaw** the left-and-right one.

A believable bot does not aim perfectly. Valve's bots add a deliberate **shot error**, a small random angle offset, and wait out a short **reaction time** after a new enemy appears before firing. These imperfections are designed. A bot that misses for other reasons, such as aiming at a target's feet or shaking its view, is broken rather than humanlike.

Aiming also depends on **sight**. Before firing, the bot asks the engine whether a straight line from its eye reaches the target. The engine answers these **trace** queries against collision shapes; a **trace mask** selects which collision layers count. Much of the early aim work was really sight work.

## Four distinct aiming arrangements

The name "our aim" covers several arrangements with different ownership of the calculation.

| System | Period | What it is | Where it got to |
|---|---|---|---|
| From-scratch aim and firing | 2026-11-25 to 11-26 | Our own target sight, aim point and firing check, with no Valve model behind them | Built and checked offline; stalled on sight defects |
| Option B aim (`ValveAimMotor.cs`) | 2026-11-28 | Our own code, written from a teammate's description of how Valve's aim behaves in game build 6882; no Valve code copied | Played complete matches; accuracy never measured |
| Direct native aim adapter | 2026-11-30 | Our C++ library calls Valve's original compiled aim routine | Original routine executed in run 184; stationary, non-firing workload |
| Native aim reconstruction | 2026-11-30 | Our C++ copy of selected Valve aim calculations | Agreed on checked offline cases; did not aim for a team through a match |

The adapter and reconstruction use different calculation paths even where they share integration code. The [diagram comparison](.super/reference/D144_diagrams.md#4-calling-valves-calculation-versus-reconstructing-it) shows their relationship. The copied calculation belongs with the [reverse-engineering work](D08_2026-12-02-00-25_helper_ch08-what-the-decompilation-gave-us.md).

## The from-scratch aim: sight was the hard part

The first attempt built its own aim point, view math and firing check. It aimed at the centre of the target's collision body and fired only when a ray along the bot's actual outgoing view struck the target, because a clear line to the target does not mean the crosshair is on it. Offline checks of the geometry and classification passed (SUPPORTED). The team's own note says those checks established the mathematics, not that shots landed in a game.

In-game runs then showed the bots saw too few enemies. In run 6, enemy troopers stood within a few hundred units, yet the bots' planning never listed them as targets, and the diagnosis could not name a single blocker (SUPPORTED). Runs 7 and 7b then exposed three concrete sight defects:

1. **Trigger volumes blocked sight.** Trigger volumes are invisible regions that detect entry and have no physical surface. They were included in the trace mask, so in run 7 every sampled sight trace began inside a solid. Excluding trigger layers removed most of these failures, though not all (TESTED).
2. **The friendly filter missed buildings.** Sight traces were meant to ignore friendly structures, yet every friendly Guardian shape got through the filter. The team number stored on an entity is not the collision-layer membership the trace checks (TESTED). Whether real bullets pass friendly buildings was never settled (UNKNOWN).
3. **Map markup rejected view rays.** Every markup refusal in the run 7b firing window came from an outgoing view ray meeting a map annotation (SUPPORTED).

The exact figures behind each defect sit in one table; the three defects and the earlier target-admission problem account for most of the early aim work.

| Problem | Run | Recorded | Basis |
|---|---|---|---|
| Few enemies admitted | 6 | Enemy troopers present in 214 and 255 raw snapshots yet absent from the plan; the cause was never named | SUPPORTED |
| Trigger volumes in the mask | 7, 7b | Run 7: 3,209 of 3,209 sampled traces started inside a solid. Run 7b, after excluding trigger layers: 197 still started solid, 2,273 blocked, 532 clear, 293 reached the target | TESTED |
| Friendly filter | 7b | All 60 friendly Guardian shapes passed the exclusion | TESTED |
| Map markup | 7b | All 223 markup refusals were outgoing view rays | SUPPORTED |

The work stopped with these defects open, and no later record shows them resolved (UNKNOWN).

## Option B: Valve's design, our code

Option B took a different route. One teammate read Valve's build-6882 aim code and described its behavior in writing; another implemented that description in `FirstBot/Decision/Motor/ValveAimMotor.cs` without copying code. The motor chooses a point on the upper part of the target, turns at capped rates, waits through a reaction delay and applies a random aiming offset before deciding whether to fire. Its constants and the source of each appear in the [aim evidence tables](.super/reference/D148_aim-evidence.md).

Some defaults were attributed to Valve settings read in a running game; others came from the written interpretation. The reads and the implementation were associated with different game builds, and whether every setting carried over unchanged is UNKNOWN. Threat and distance error scales were not recovered. This was an implementation of the team's model of Valve's aim, with deliberate differences, rather than a demonstrated equivalent copy (SUPPORTED, code and source record).

Game tests exposed failures that angle-math checks had missed: target classification could prevent the intended rules applying, recoil could feed back into view state, and attack commands could be lost before the game consumed them. The useful lesson was that aiming depends on correct perception, persistent state and input delivery together. The fixes and their observed symptoms are tabulated in the reference (SUPPORTED, retained commits and reports).

With those fixes, Option B played five complete six-versus-six matches to a natural game end on 2026-11-28 (runs 109, 125, 127, 130 and 133), moving, aiming and firing with Valve's AI switches off (TESTED). Switching the AI off did not stop Valve's native task scheduler, which still carried movement orders, so these runs are not evidence of complete independence from Valve's brain ([chapter 3a](D03_2026-12-02-00-25_helper_ch03a-homebrew-pathing-and-movement.md)). The live demonstration for USER on the same build, run 134, stopped with an error before the game ended (TESTED). Nothing measured whether its shots hit as often as Valve's (UNKNOWN), and USER never judged its aim on its own. It is off by default (`N5_B_AIM`), and the CONTROL launcher, which runs the delegated-control configuration of runs 162 to 183 (our adapter chooses goals; Valve's native executor and native aim drive the bots), refuses to start unless Valve's native aim is on (SUPPORTED, read in code, `CODE_MAP-r4.md`).

## Direct calls and the reconstructed calculation

The direct adapter selected a target and called Valve's live routine in run 184. The routine executed many times without a native fault, and its accepted outputs pointed toward the supplied target (SUPPORTED, retained report). The test disabled firing and used bots that eventually held position. Its AI settings were off, but native scheduling still ran; it did not establish that the whole brain update had stopped. The pure-Valve benchmark supported the same aim point, while its moving and firing workload prevented a like-for-like tracking comparison.

The reconstruction was a separate calculation in our C++ code, tested against Valve's original on supplied inputs. Selected helpers and completed aim-update cases agreed bit for bit (identical outputs down to every bit) under the checked setup (SUPPORTED, offline reports). Those results establish useful narrow agreement, while exceptional paths and the full gameplay context remain to be checked.

![Calling the original routine and reconstructing it are separate paths](diagrams/native-bridge-and-reconstruction.svg)

## Why Valve's aim is used

The clearest record of play quality is run 5. On 2026-11-26 it combined our decision layer and movement with Valve's aim, and USER called it the first lifelike build (USER judged), which means no earlier build had earned that description. USER never judged Option B's aim on its own. On 2026-11-28 USER directed the team to build a faithful replica of Valve's brain ([D79](.super/user-records/D79_2026-11-28-12-52_user-thinking_valve-brain-replica.md)). On 2026-11-30 USER ruled that Valve's execution code for aiming and firing is wanted and Valve's decision-making is not ([D52](.super/user-records/D52_2026-11-30-13-58_user-thinking_valve-code-yes-brain-benchmark-only.md)).

Valve's aim was already tuned and produced play USER accepted. Matching it with our own code would need Valve's authored difficulty values, some of which were never read. Reusing Valve's routine removes that tuning problem and leaves the decision layer as the part the project owns.

## What a developer can do next

Option B is the quickest place to measure aim, because it already plays whole matches. A useful first test is a hit-rate comparison against Valve's bots on the same build, heroes and targets; if it shows a gap, inspect target admission, state updates and the unread error scales before attributing it to one cause. The reconstructed calculation needs a live-output check and a moving, firing comparison before it can claim normal gameplay behavior. The direct adapter's successful call is evidence about the original routine, not that copy. Any revived sight work should start from the three trace defects above. The [aim evidence reference](.super/reference/D148_aim-evidence.md) lists the commits, runs and figures behind each claim.

## Navigation

1. [Previous: Our own pathing and movement, 3b: the run-by-run history](D04_2026-12-02-00-25_helper_ch03b-homebrew-pathing-and-movement-run-history.md)
2. [Contents](D00_00_README.md)
3. [Next: Why Valve's code is used at all](D06_2026-12-02-00-25_helper_ch06-why-valve-code.md)
