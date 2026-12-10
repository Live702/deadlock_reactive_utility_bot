**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.02-00.25
**Updated:** 2026.12.03-16.48
**Purpose:** Explain the custom movement arrangements, useful findings, remaining failures and reusable code.
**Audience:** The attending developer inspecting or extending the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: in-review
RM.prov.author: Original movement implementers n5 and n6; comprehension revision by Codex for n3.
RM.prov.grounding: Inherited movement narratives and triage findings by n5/n6; direct reading of packaged FirstBot.cs and movement/test project paths, D24 movement mechanism record, D67 modular architecture and D52/D79 user rulings; no new game measurement.
```


## Recap

**Reactive utility** is the decision layer that compares the bot's available actions. Movement carries out its chosen destination.

This chapter synthesizes the inherited run reports, packaged code and user records; no new game was run for the revision. A recorded observation describes what happened in the cited configuration. A code reading supports an explanation of the implementation. An unmeasured outcome remains unknown.

**Evidence basis.** This is a **SUPPORTED** synthesis of code and inherited run reports, not a new **TESTED** game result. **USER judged** identifies a human observation. A matched demonstration that the custom executor reached Valve's movement quality remains **UNKNOWN**.

# Our own movement: what worked, what remained weak

The custom movement work got bots walking lanes and, in a later integration, participating in full games. Its recurring weaknesses were long periods of standing still, jumping while trying to hold position, and unreliable use of ziplines and raised base platforms. The available comparisons never established movement quality on a par with Valve's implementation. Those results made reuse of Valve's movement machinery a more practical route toward the reactive utility bot.

**Path planning** finds a route through the map; **path following** advances along its intermediate points, called waypoints; **movement input** tells the game how far forward or sideways to move and which buttons to press. The game's ordinary player-movement code then moves the character.

**Native code** executes as machine instructions; the native implementation in these historical movement paths came from Valve. The game's **AI switches** enable or disable parts of its bot behavior. A **scheduler** advances a sequence of tasks, such as finding a path and waiting for movement to finish. **Deadworks** is the server plugin framework that exposes game calls to our C# code.

## Where our code sat

The label "our movement" covered several different arrangements. Understanding which part was ours is essential when interpreting a run or choosing code to reuse.

| Arrangement | Our responsibility | Existing machinery used |
|---|---|---|
| Custom route follower | Choose and shorten a route, advance waypoints, slow near the destination and attempt recovery when stuck | Engine navigation-mesh queries find routes across the map's walkable areas; Deadworks `Bots.SetMoveInput` converts the next target point into movement input |
| Delegated movement | Choose the goal and decide when to send, cancel or replace an order | Valve's bot receives `MoveTo`; its scheduler advances the tasks that build and follow the path |
| Later AI-flag-off integration | Choose goals, compose the final player command and add recovery or traversal rules | Valve pathing is still reached through `MoveTo`; `ApplyMovement` uses that path to produce movement input |

The Deadworks `SetMoveInput` helper is outside the supplied bot source, so the custom-follower path does not establish that we implemented the complete conversion from a world-space target to player input.

The later integration disabled the game's AI switches, but it did not stop the brain's complete execution loop. The scheduler still carried the move orders and sometimes selected a fallback movement task after failure. This is why a run labeled "AI off" cannot establish complete independence from Valve's brain.

![Historical custom-follower and delegated-movement paths](diagrams/historical-movement-paths.svg)

The left path uses our waypoints and the Deadworks input helper; the right path sends a goal through Valve's task machinery. These are distinct historical configurations. [Open the diagram at full size](diagrams/historical-movement-paths.svg).

In the delegated route, `MoveTo` installs a forced-move schedule: Valve's task runner requests a path, keeps movement active and handles completion or failure. `ApplyMovement` then uses the path to produce movement input. The custom-follower route advances our own waypoints and passes the next point to Deadworks `SetMoveInput`. The [historical movement record](.super/system-docs-r2/docs-r2/chapters/D24_00a_brain-off-movement.md) retains the detailed call paths; its "brain off" shorthand refers to disabled settings, with the scheduler limitation described above.

## Where our movement worked

Our follower walked bots down the lane, advanced through waypoints, slowed near a destination and handled arrival. In the later integration (runs 107 to 134) five six-versus-six games reached the game's normal ending (runs 109, 125, 127, 130 and 133). In those games our code wrote the final player input every frame. The route itself came from Valve's pathing through move orders, with the game's AI switches disabled.

One diagnosis paid off directly. Bots hopped while holding position, which the user saw in runs 8 and 56 (**USER judged**). The investigation traced the hops to Valve's mantle input, the ledge-climb button, which arrived through a second part of the player command while our code controlled movement. Blocking that input during a deliberate hold removed the recorded hold hops in a later test (**SUPPORTED**: inherited diagnosis and run-65 counts).

## Where it did not work

**Standing still.** In runs 11 and 12, our movement on Amber spent about half or more of each window of roughly eight minutes stationary. Some bots kept choosing the point where they already stood, and others stayed in a retreat-and-heal activity after recovering health. A better follower could not fix a goal that led nowhere. The decision layer had to notice the lack of progress and choose again, which is why movement now reports progress, arrival and obstruction, and the decision layer acts on those reports whichever movement backend runs (the [modular architecture record](.super/user-records/D67_2026-11-26-17-35_user-thinking_modular-bot-architecture.md) has the design).

**Traversal.** Ziplines were boarded rarely, and the raised shrine platforms, called plinths, were often not reached. Recovery code could move a stuck bot without solving the route or objective that put it there. In run 71 a path segment could not be found, and run 74 added a fallback to Valve's movement for that case, which gave the configuration a native-path dependency.

**Jumping and holding.** Apart from the mantle fix above, bots still held position too long near their goals after changes meant to make them leave unproductive spots.

## Compared with Valve's native movement

Runs 8 to 12 put our movement on Amber and Valve's movement on Sapphire in the same game, so the two can be read side by side. In runs 11 and 12, Sapphire's Valve-controlled movement recorded no stationary time under the report's metric, while Amber stayed stationary for half or more of each window. A separate pure-Valve reference, called Native C in the reports, moved at roughly 360 to 390 world units per second on two Amber seats. Different runs and seatings make that a sense of scale, not a controlled speed comparison.

Valve's movement also carried the games that finished. In selected runs 59 to 75, ten games ended normally with Valve movement on both teams, and the five later integrated games above reached their endings on Valve's paths. These games say that Valve's movement can carry a full match. They are not wins for our own executor.

No controlled run puts our executor and Valve's movement on the same workload, so whether ours could reach Valve's quality is **UNKNOWN**. Exact values and run settings are in [movement runs and evidence](D04_2026-12-02-00-25_helper_ch03b-homebrew-pathing-and-movement-run-history.md).

## How the work progressed

Early tests examined movement and aim in smaller configurations. The run-7 series measured six bot seats, and those results come from a configuration of six Infernus heroes per team, primary fire only, no item purchases and no ability use, so they predate the later baseline.

The November 28 integration put the player decisions under our code, and several of its six-versus-six matches ended normally, with Valve's scheduler still running underneath. The repeated holding and traversal failures, together with the time already spent on custom controllers, led the project to reuse or faithfully reconstruct Valve's execution code. The [replica directive](.super/user-records/D79_2026-11-28-12-52_user-thinking_valve-brain-replica.md) made faithful reconstruction the primary effort, and the later [execution-code ruling](.super/user-records/D52_2026-11-30-13-58_user-thinking_valve-code-yes-brain-benchmark-only.md) welcomed Valve's movement and aim code while reserving its autonomous brain for reference testing.

## What an attending developer can reuse

The custom code remains in the sibling `bot/code-r2` repository. The paths below are relative to that repository. Offline checks run the relevant code without launching a game.

| Start here | What to inspect |
|---|---|
| `FirstBot/GlobalNav.cs`, `FirstBot/ApprovedGroundMovement.cs` | Route queries, approved path segments and the custom follower |
| `FirstBot/FirstBot.cs`, method `ComposeForFrame` | The split between the custom follower, `SetMoveInput`, near-goal braking and the brain-path movement mode |
| `FirstBot/Decision/Motor/GoalDelegationAdapter.cs` | Goal delivery and order cadence when using Valve's movement |
| `FirstBot/LeashingNativeController.OwnUnstick.cs`, `FirstBot/LeashingNativeController.OwnArrival.cs` | Recovery and arrival handling |
| `FirstBot/LeashingNativeController.OwnZipline.cs`, `FirstBot/LeashingNativeController.PlinthClimb.cs` | The incomplete traversal attempts |
| `tests/ExecutorIndependence`, `tests/CombinedHoldArrival` | Offline checks of movement isolation and hold/arrival coordination |

The custom recovery, zipline and plinth features are controlled by settings such as `N5_OWN_UNSTICK`, `N5_OWN_ZIPLINE` and `N5_PLINTH_CLIMB`; the supplied code leaves those features off by default. Inspect the setting and the selected implementation together rather than treating a filename as evidence that a feature was active in a run.

The test projects target .NET 10 and run Python extraction checks during their build. They can be inspected or run offline from `bot/code-r2` with `dotnet run --project tests/ExecutorIndependence` and `dotnet run --project tests/CombinedHoldArrival`. These commands were checked against the supplied project files, not executed for this documentation revision; their present pass status is **UNKNOWN** here. Passing them would check the encoded code behavior; movement quality still requires the relevant game comparison.

## Evidence and next reading

The next chapter collects the detailed movement comparisons, code identifiers and run settings in [D04: movement evidence](D04_2026-12-02-00-25_helper_ch03b-homebrew-pathing-and-movement-run-history.md). The broader project history is in [runs and learnings](.super/reference/D147_runs-and-learnings.md).

## Navigation

1. [Previous: What the utility brain did](D02_2026-12-02-00-38_helper_ch02-what-the-utility-brain-did.md)
2. [Contents](D00_00_README.md)
3. [Next: Movement runs and evidence](D04_2026-12-02-00-25_helper_ch03b-homebrew-pathing-and-movement-run-history.md)
