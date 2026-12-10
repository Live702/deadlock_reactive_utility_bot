**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.02-00.25
**Updated:** 2026.12.03-12.30
**Purpose:** Explain the custom movement arrangements, useful findings, remaining failures and reusable code.
**Audience:** The receiving developer inspecting or extending the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: in-review
RM.prov.author: Original movement implementers n5 and n6; comprehension revision by Codex for n3.
RM.prov.grounding: Inherited movement narratives and triage findings by n5/n6; direct reading of packaged FirstBot.cs and movement/test project paths, D24 movement mechanism record, D67 modular architecture and D52/D79 user rulings; no new game measurement.
```


# Our own movement: what worked, what remained weak

The custom movement work got bots walking lanes and, in a later integration, participating in full games. Its recurring weaknesses were long periods of standing still, jumping while trying to hold position, and unreliable use of ziplines and raised base platforms. The available comparisons never established movement quality on a par with Valve's implementation. Those results made reuse of Valve's movement machinery a more practical route toward the reactive utility bot.

**Reactive utility** is the decision layer that compares the bot's available actions. Movement carries out its chosen destination. **Path planning** finds a route through the map; **path following** advances along its intermediate points, called waypoints; **movement input** tells the game how far forward or sideways to move and which buttons to press. The game's ordinary player-movement code then moves the character.

**Native code** executes as machine instructions; the native implementation in these historical movement paths came from Valve. The game's **AI switches** enable or disable parts of its bot behavior. A **scheduler** advances a sequence of tasks, such as finding a path and waiting for movement to finish. **Deadworks** is the server plugin framework that exposes game calls to our C# code.

**Evidence basis.** This is a **SUPPORTED** synthesis of code and inherited run reports, not a new **TESTED** game result. **USER judged** identifies a human observation. A matched demonstration that the custom executor reached Valve's movement quality remains **UNKNOWN**.

Two more terms appear below. A **hold** is a deliberate decision to stay at a position, and a **hold hop** is a jump made while holding. **Amber** and **Sapphire** are the game's two teams. `MoveTo` is the call that sends a Valve bot toward a point, and `ApplyMovement` is the step that turns Valve's path into movement input.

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

The [movement interfaces record](.super/system-docs-r2/docs-r2/chapters/D24_00a_brain-off-movement.md) contains the underlying call paths. Its historical "brain off" terminology must be read with the AI-switch limitation above. The [diagram atlas](.super/reference/D144_diagrams.md) shows the main arrangements visually.

## What the testing taught us

The symptoms below were recorded in separate runs, each under its own configuration. The table gives the exact recorded values; the sections after it explain what each one taught the team. Run context and the full comparison are in the [movement evidence](D04_2026-12-02-00-25_helper_ch03b-homebrew-pathing-and-movement-run-history.md).

| Symptom | Run | Recorded | Basis |
|---|---|---|---|
| Standing still | 7d | Across six seats, bots stood still for 288 to 418 seconds of a window of about seven minutes (409 to 428 s); all six fired | SUPPORTED |
| Holding in place | 11 and 12 | Amber stationary about half or more of each eight-minute window; Sapphire, on Valve's movement, none under the report's metric | SUPPORTED |
| Hold hops | 57 and 65 | 71 hops in 259 holds, then none in 230 holds after hold-mantle blocking; the builds differed in other ways | SUPPORTED |
| No route found | 71 | One lane stood still about six minutes after no acceptable path segment was found | SUPPORTED |

The first two rows point to the decision layer, the third to a second writer of player input, and the fourth to a missing response when a route fails.

### A stationary bot can have a decision problem

Some bots kept selecting the point where they already stood. Others remained in a retreat-and-heal activity after recovering health. Improving the route follower could not make those goals useful: the decision layer had to recognize lack of progress and reconsider its action.

This finding helped establish the intended module boundary. Movement should report progress, arrival and obstruction. The decision layer should use those observations to choose an action without depending on which movement implementation is selected. The [modular architecture record](.super/user-records/D67_2026-11-26-17-35_user-thinking_modular-bot-architecture.md) records the design and the dependencies that motivated it.

### Input ownership matters as much as route quality

The user reported stalling and hopping while watching runs 8 and 56 (**USER judged**). The later investigation traced hold hops to Valve's mantle input (**SUPPORTED**, inherited diagnosis and run-65 counts). **Mantling** is climbing over a ledge; its button could arrive through a separate part of the player command while our code controlled movement. Blocking that input during a deliberate hold removed the recorded hold hops in a later test.

That was a useful narrow result. It identified a second input writer and a way to suppress its unwanted action. It did not establish that route choice, ordinary movement or traversal as a whole had reached Valve's quality.

### Moving across a lane did not establish reliable traversal

Later games reached their normal ending, but ziplines were boarded rarely and raised shrine platforms were often not reached. A **shrine plinth** is the raised platform around a shrine in the enemy base. Recovery code could move a stuck bot without solving the route or objective that had put it there.

A match ending therefore demonstrated that the combined system could progress through a game. It left separate questions about who completed the objectives, how much native movement contributed and whether the bot could repeatedly traverse the difficult locations. The focused measurements and their limitations are in [movement runs and evidence](D04_2026-12-02-00-25_helper_ch03b-homebrew-pathing-and-movement-run-history.md).

## How the work progressed

Early tests examined movement and aim in smaller configurations. For example, the run-7 series measured six bot seats (one bot per seat). Those experiments should not be read as though they already satisfied the later baseline: **six Infernus heroes on each team, primary fire only, no item purchases and no ability use**.

The later November 28 integration aimed to put all player decisions under our code, and several of its six-versus-six matches ended normally. Native scheduler use remained in that implementation despite the AI switches being disabled. The repeated holding and traversal failures, together with the time already spent on custom controllers, led the project away from inventing those controllers and toward reusing or faithfully reconstructing Valve's execution code.

The policy and the implementation must remain separate. The [replica directive](.super/user-records/D79_2026-11-28-12-52_user-thinking_valve-brain-replica.md) made faithful reconstruction the primary effort. The later [execution-code ruling](.super/user-records/D52_2026-11-30-13-58_user-thinking_valve-code-yes-brain-benchmark-only.md) welcomed Valve's movement and aim code while reserving its autonomous brain for reference testing. Historical delegation paths did not satisfy that later boundary.

## What a receiving developer can reuse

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

This chapter synthesizes the inherited run reports, packaged code and user records; no new game was run for the revision. A recorded observation describes what happened in the cited configuration. A code reading supports an explanation of the implementation. An unmeasured outcome remains unknown.

For the detailed movement comparisons, code identifiers and run settings, continue to [D04: movement evidence](D04_2026-12-02-00-25_helper_ch03b-homebrew-pathing-and-movement-run-history.md). The broader project history is in [runs and learnings](.super/reference/D147_runs-and-learnings.md).

## Navigation

1. [Previous: What the utility brain did](D02_2026-12-02-00-38_helper_ch02-what-the-utility-brain-did.md)
2. [Contents](D00_00_README.md)
3. [Next: Movement runs and evidence](D04_2026-12-02-00-25_helper_ch03b-homebrew-pathing-and-movement-run-history.md)
