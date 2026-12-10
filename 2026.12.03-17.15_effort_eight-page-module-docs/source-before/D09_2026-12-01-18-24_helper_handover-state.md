**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.01-18.24
**Updated:** 2026.12.03-16.48
**Purpose:** Where the bot stands at handover, led by what does not work, with every claim labelled tested or supported.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor) for n1; package reviewed by n2, as reported by n1
RM.prov.grounding: run manifests and scorer output for runs 154 to 183; team helpers of 2026-11-30 (n2, n5, n6, n7, n8, n9); USER rulings of 2026-11-30 13:58 and 14:16
```

## Recap

The project developed a reactive utility decision layer alongside experiments in movement and aim. Some configurations called Valve’s existing routines; others reconstructed calculations in our C++ code. These paths have different code versions and test results.

# Handover state

This is a collection of working experiments, source implementations and useful findings. It is **not a completed, independently controlled bot accepted as lifelike**. The custom aim and movement remained weak, the replica's exact decision agreement was not established, and historical control builds left Valve's own decisions active.

The most recent recorded match was an observation experiment on Valve-controlled bots. It must not be mistaken for the most recent game played by our decision layer. The table below identifies those different starting points.

## Which implementation are you looking at?

A **replica** is our attempted copy of Valve's decision rules. **Rule A** is the requirement that the replica make the same decision when given the same relevant inputs as Valve's original. A **control** build sends our chosen goals to the game; an **observer** records another bot's behavior without choosing it. A **native adapter** is our C++ library exposing selected compiled game routines to our code.

| Workstream | Useful starting point | Main result and remaining limit | Evidence |
|---|---|---|---|
| Reactive utility and custom execution | Earlier hybrid and later 6v6 experiments; see the runs-and-learnings page | Several configurations moved, fought and completed games. Convincing execution and consistent decision quality remained uneven. Native pathing and schedule state still appeared in the later AI-switch-off line. | SUPPORTED by retained reports; human play judgments attributed in the source records |
| Decision replica | Shadow runs 154–161, where Valve played and our copy predicted decisions | Exact agreement was not established. Some inputs were substitutes or depended on state already written by our own decision. Reported mismatch percentages could not repair that evidence gap. | TESTED scoring reports |
| Last fully scored control configuration | Run 182, commit `40a1370` | A retreat loop improved, but repeated order/resume behavior and stuck-state checks still failed. Valve's live brain remained involved. | TESTED scoring reports |
| Last completed control run | Run 183, commit `3f7f431` | The run exited cleanly, but its ground-placement check failed and a bot held too long. Its replay was not accepted as proof of convincing play. | TESTED scoring reports |
| Direct native aim experiment | Run 184, native-adapter branch | Calls to Valve's aim routine succeeded with the AI switches off. Movement still entered the native scheduler; a stopped brain was not demonstrated. Firing was disabled. | SUPPORTED here from the run report |
| Native aim benchmark | Run 186 | Supported the same aim point, but moving and firing Valve bots were not a matched tracking comparison with the stationary experiment. | SUPPORTED here from the run report |
| Last completed run overall | Run 187, commit `6b57a8a`, branch `n1/move-reconstruct` | Our movement copy observed Valve-controlled bots and closely matched the forward/sideways axes. Complete input or full-brain equivalence was not established. | SUPPORTED here from the run report |

The [runs-and-learnings page](.super/reference/D147_runs-and-learnings.md) highlights the experiments to inspect for each question. The [detailed ledger](D10_2026-12-01-18-24_helper_run-ledger.md) preserves exact run identifiers, commits, settings and outcomes.

## What is useful in the package

The decision code, custom movement and aim, native adapter and reconstruction work remain available as separate development paths. Their value differs: one may offer a useful modular interface, another a measured failure to reproduce, another a narrow calculation that agreed with Valve under controlled inputs.

Selected reconstructed aim and movement calculations showed extensive offline agreement with Valve's compiled routines. **Offline** means a controlled calculation test outside normal gameplay. Those results support the specific exercised functions and completed cases. The in-game observation added evidence for movement axes, not for every button, state update or decision of a full replacement bot.

The package separates source, test evidence and environment preparation:

| Location | What it contains |
|---|---|
| `bot/code-r2` | The Git repository with the implementation branches; each cited commit identifies the version associated with a result. |
| `bot/runs` and `bot/runs-r2` | Selected game-run evidence, including manifests and available logs. |
| `bot/CODE_MAP-r4.md` | A file and branch map for inspecting a particular implementation. |
| `bot/setup-r2` | Environment preparation references for deliberately reproducing a test. |

These are paths inside the package, rather than viewer links. Game binaries are not bundled.

## What further work would need to establish

The decision replica needs independently correct inputs and a comparison that does not rely on circular state. The movement and aim work needs clear ownership of input and runtime state, with Valve's autonomous choices excluded where our engine is meant to own them. A selected function's agreement must be carried into a correctly controlled game before claiming the overall behavior.

The package records several candidate changes behind disabled flags. A **flag** is a configuration switch that activates code. A candidate that was built but never exercised in a qualifying run remains unaccepted; its presence in source is not an observed capability.

These statements describe the engineering state preserved at the end of the recorded work on 2026-11-30. Documentation preparation and revision did not resume game tests or alter the game installation. Build migration and any previously held native-code instrumentation remain follow-up work to scope separately.

[Contents](D00_00_README.md)
