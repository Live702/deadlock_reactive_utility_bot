**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.01-18.24
**Updated:** 2026.12.03-12.30
**Purpose:** Where the bot stands at handover, led by what does not work, with every claim labelled tested or supported.
**Audience:** The receiving developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor) for n1; package reviewed by n2, as reported by n1
RM.prov.grounding: run manifests and scorer output for runs 154 to 183; team helpers of 2026-11-30 (n2, n5, n6, n7, n8, n9); USER rulings of 2026-11-30 13:58 and 14:16
```

# Handover state

This is a collection of working experiments, source implementations and useful findings. It is **not a completed, independently controlled bot accepted as lifelike**. Three limits matter most:

- Our own aim and movement remained weak, so convincing play depended on borrowing Valve's execution code.
- We built a replica of Valve's decision rules and could not show that it agreed with the original. Some of its inputs were substitutes, and some depended on state our own decision had already written, so the comparison partly checked the replica against itself.
- Historical control builds still let Valve's native decision code run beside ours, which means a completed game from those builds does not show that our code alone made the decisions.

The most recent recorded match was an observation experiment on Valve-controlled bots. It must not be mistaken for the most recent game played by our decision layer. The table below separates those starting points.

## Which implementation are you looking at?

A **replica** is our attempted copy of Valve's decision rules. **Rule A** is the requirement that the replica make the same decision as Valve's original when given the same relevant inputs. An **AI switch** is a game setting meant to disable Valve's bot decision-making; with it off, Valve's native scheduler still ran (see [chapter 3](D03_2026-12-02-00-25_helper_ch03a-homebrew-pathing-and-movement.md)). A **control** build sends our chosen goals to the game; an **observer** records another bot's behavior without choosing it. A **native adapter** is our C++ library exposing selected compiled game routines to our code.

| Workstream | Useful starting point | Main result and remaining limit | Evidence |
|---|---|---|---|
| Reactive utility and custom execution | Earlier hybrid and later 6v6 experiments; see the runs-and-learnings page | Several configurations moved, fought and completed games. Convincing execution and consistent decision quality remained uneven. Native pathing and schedule state still appeared in the later AI-switch-off line. | SUPPORTED by retained reports; human play judgments attributed in the source records |
| Decision replica | Shadow runs 154–161, where Valve played and our copy predicted decisions | Exact agreement was not established. Some inputs were substitutes or depended on state already written by our own decision. Reported mismatch percentages could not repair that evidence gap. | TESTED scoring reports |
| Last fully scored control configuration | Run 182, commit `40a1370` | A retreat loop improved, but repeated order/resume behavior and stuck-state checks still failed. Valve's live brain remained involved. | TESTED scoring reports |
| Last completed control run | Run 183, commit `3f7f431` | The run exited cleanly, but its ground-placement check failed and a bot held too long. Its replay was not accepted as proof of convincing play. | TESTED scoring reports |
| Direct native aim experiment | Run 184, native-adapter branch | Calls to Valve's aim routine succeeded with the AI switches off. Movement still entered the native scheduler; a stopped brain was not demonstrated. Firing was disabled. | SUPPORTED here from the run report |
| Native aim benchmark | Run 186 | Supported the same aim point, but moving and firing Valve bots were not a matched tracking comparison with the stationary experiment. | SUPPORTED here from the run report |
| Last completed run overall | Run 187, commit `6b57a8a`, branch `n1/move-reconstruct` | Our movement copy observed Valve-controlled bots and closely matched the forward/sideways axes. Complete input or full-brain equivalence was not established. | SUPPORTED here from the run report |

The table keeps exact run numbers and commits so you can go straight to the source. The [runs-and-learnings page](.super/reference/D147_runs-and-learnings.md) explains which experiments to inspect for each question, and the [detailed ledger](D10_2026-12-01-18-24_helper_run-ledger.md) preserves the identifiers, commits, settings and outcomes.

## What is useful in the package

The decision code, custom movement and aim, native adapter and reconstruction work remain available as separate development paths, and their value differs. The utility code offers a modular interface between decisions and execution. The replica work offers a measured failure to reproduce Valve's decisions, which is useful because it shows which inputs a future attempt must get right. The reconstruction work offers narrow calculations that agreed with Valve under controlled inputs.

Selected reconstructed aim and movement calculations showed extensive offline agreement with Valve's compiled routines. **Offline** means a controlled calculation test outside normal gameplay. Those results support the specific exercised functions and completed cases. The in-game observation added evidence for movement axes, not for every button, state update or decision of a full replacement bot.

The [code map](.super/reference/D149_llm-quick-start.md) explains how to orient to the package's `bot` folder and its source branches. The file `bot/CODE_MAP-r4.md` provides the implementation map; `bot/setup-r2/SETUP-AGENT.md` describes acquiring and preparing the required environment. Game binaries are not bundled.

## What further work would need to establish

The decision replica needs independently correct inputs and a comparison that does not rely on circular state. The movement and aim work needs clear ownership of input and runtime state, with Valve's autonomous choices excluded where our engine is meant to own them. A selected function's agreement must be carried into a correctly controlled game before claiming the overall behavior.

The package records several candidate changes behind disabled flags. A **flag** is a configuration switch that activates code. A candidate that was built but never run in a qualifying test remains unaccepted, and its presence in source is not an observed capability. The [ledger](D10_2026-12-01-18-24_helper_run-ledger.md) lists these candidates.

These statements describe the engineering state at the end of the recorded work on 2026-11-30. Preparing and revising the documentation did not resume game tests or alter the game installation. Migrating to a newer game build, and any previously held native-code instrumentation, remain follow-up work to scope separately.

[Contents](D00_00_README.md)
