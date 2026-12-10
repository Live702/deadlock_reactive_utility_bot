**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-12.55
**Updated:** 2026.11.30-12.58
**Purpose:** List every production class, record, struct, interface and enum in FirstBot and src at commit 3f7f431 with its location, responsibility, category and main collaborators, and list the test projects and what they reach.
**Audience:** The lead developer evaluating the bot system's architecture.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: docs agent C for n1
RM.prov.grounding: frozen source .super/source-3f7f431 (FirstBot, src, tests, *Checks, ValveReplayTool, csproj files); type declarations extracted by script and checked by hand for the types described in chapter 4
```

# Class inventory

## How this inventory was made, and its limits

Every type declaration in the production source (`FirstBot/**` and `src/**`, excluding `obj` and `bin`) was extracted by a script that matches `class`, `struct`, `record`, `record struct`, `interface` and `enum` declarations. That gives **1,204 types**: 1,037 top level and 167 nested. Partial declarations of one class are listed once (`LeashingNativeController` has 73 files; its partial files are described in [chapter 4, section 6](../chapters/D29_04_our-implementation.md)). Locations are `path:line` relative to the 3f7f431 source root. Every location is **SUPPORTED** by the source; no claim here says that a type works in a game.

The **Src** column says where the one-line responsibility comes from:

| Src | Meaning | Reliability |
|---|---|---|
| R | Written by this author after reading the type and its call sites. | Highest. 204 types. |
| C | The nearest source comment directly above the declaration (or on the same line), shortened. | The comment is the author's own words; a few comments describe the code just below rather than the type (one known case was corrected). 268 types. |
| S | Derived from the signature: record fields, enum values, or the first public members of a class. | Factual but says what the type holds, not why. 732 types, mostly small records and enums. |

**Category** follows the documentation set:

| Category | Meaning |
|---|---|
| INDEPENDENT | Our own behaviour or perception logic. |
| REPLICATED | Rebuilt from behavioural or decompile research on Valve's bot. |
| DELEGATED | Its job is to hand work to Valve's native code (goals, enemy, stop). |
| DEADWORKS-PROVIDED | A thin wrapper whose substance is a Deadworks service (path search, nav projection). |
| INFRASTRUCTURE | Hosting, fixtures, flags, ownership, identifiers, contract records. |
| DIAGNOSTIC | Evidence, receipts, probes, traces, timing, offline verification. |

Categories for R rows were assigned by hand. Others were assigned by folder and name rules (for example, everything under `src/Utility/ValveReplica/` is REPLICATED unless it is part of the shadow, replay or row-contract harness, which is DIAGNOSTIC). Treat a rule-assigned category as a first sort, not a ruling.

**Main collaborators** lists the production types most often named in the same file (comments excluded), for classes, structs and interfaces. It is a file-level approximation of coupling.

**Referenced from** (src projects only) says where the type's name appears outside its own file: `FirstBot`, another `src` file, or `own file only`. "Own file only" does not prove the type is dead: it may be used by a sibling type in the same file, or through an extension method. For the replica, the following classes were checked by hand and are **not called by any FirstBot code**, only by tests: `ValveAim`, `ValveGun`, `ValveReload`, `ValveShop`, `ValveAbilityChooser`, `ValveAbilityRule`, `ValveEnemyChooser`, `ReplicaSteering`, `ReplicaTraversal`, `ValveZiplineTasks`, `ValveStuckTaskBridge`, `ValveAttackPosition`, `ValveUnderFire`, `ValveLaneAssigner`. **SUPPORTED** (grep over `FirstBot` and `src`).

The 27 module interfaces in `src/Contracts/Types.cs:198-271` have **no implementation and no call site** anywhere in production or test code. **SUPPORTED**.

## Counts by project and category

| Project | Types | INDEPENDENT | REPLICATED | DELEGATED | DEADWORKS-PROVIDED | INFRASTRUCTURE | DIAGNOSTIC |
|---|---|---|---|---|---|---|---|
| FirstBot | 543 | 398 | 4 | 9 | 2 | 26 | 104 |
| src/Host | 3 | 0 | 0 | 0 | 0 | 3 | 0 |
| src/Contracts | 230 | 0 | 0 | 0 | 0 | 230 | 0 |
| src/Diagnostics.Contracts | 3 | 0 | 0 | 0 | 0 | 0 | 3 |
| src/Perception | 35 | 35 | 0 | 0 | 0 | 0 | 0 |
| src/Utility | 390 | 152 | 200 | 0 | 0 | 6 | 32 |
| total | 1204 | 585 | 204 | 9 | 2 | 265 | 139 |
## Test and check projects

No test or check project references `FirstBot.csproj` or loads `FirstBot.dll`; FirstBot needs the Deadworks runtime. Tests reach FirstBot code in three ways, given in the "Reaches FirstBot by" column: **linked files** (individual `.cs` files compiled into the test, possible only for files with no Deadworks dependency), **generated extract** (a script copies exact production methods into `Subject.Generated.cs` and compiles them against stubs; whether the extract matches 3f7f431 depends on re-running the script and was not checked), and **source text** (the test reads a FirstBot file as text and asserts on its content, which proves a line exists, not that it runs). Library projects (`Bot.Utility`, `Bot.Perception`, `Bot.Contracts`, `Bot.Host`) are referenced as projects and run as code. Counts and kinds are **SUPPORTED** by the csproj files and sources; pass or fail status was not checked for this page (the team reports 1,865 passing cases on 3f7f431, **ASSUMED**).

| Project | Kind | References (projects) | Reaches FirstBot by | Covers |
|---|---|---|---|---|
| `tests/TargetChoice.Tests` | xUnit, 166 files, about 1,507 `[Fact]`/`[Theory]` attributes | Utility, Perception, DecisionChecks | linked files (ability adapters, hold mantle block and others); source text (about 50 files use `ReadAllText`/`ReadAllLines`, including reads of `FirstBot.cs`, `FirstBot.LeashingFixture.cs`, `FirstBot.ObserveFixture.cs`, `NativeBrainObserver.cs`, `ValveReplicaFlag.cs`) | The main suite: target choice, phase gate, roaming, camps, runes, ending, hold, zipline, and the whole replica (`Valve*Tests`, `Replica*Tests`, `ObserveFixture*Tests`, `YieldEndsScheduleTests`, `ArrivalCompletesTests`). |
| `tests/BAim.Tests` | xUnit, 2 files | none | linked: `ValveAimMotor.cs`, `Estimate.cs`, `ScalarCommandIntent.cs` | Our Valve-style aim motor and fire-bit delivery. |
| `tests/Perception.Tests` | xUnit, 1 file | Perception | none | `Bot.Perception` helpers. |
| `tests/Step1.Tests` | xUnit, 2 files | Contracts, Diagnostics.Contracts, Host | none | DI host seam: construction, forwarding order, duplicate rejection; contracts have no game references. |
| `tests/Step2.Tests` | xUnit, 2 files, 13 `[Fact]` | Contracts, Perception, DecisionChecks | linked and compiled: `PerceptionRange.cs`, `Perception/Legacy/*`, `Movement/Legacy/*` with Deadworks test doubles; copied as text only: `LeashingNativeController.cs`, `.NativeAim.cs`, `.Structures.cs` | Legacy sensing extraction. **Stale:** `FormerLeakSitesHaveNoPrivateRouteOrFocusCaptureAccess` asserts that `LeashingNativeController.cs` contains `RefreshStructureHazards(a,frame,pawn,CaptureMovementRoute(a));` and that `Structures.cs` contains `a.Perception.AssessRoute(route,`; neither string exists at 3f7f431 (`LeashingNativeController.cs:250` reads `RefreshStructureHazards(a,frame,pawn);`), so that test cannot pass as written. Not run here; whether the team runs this project is UNKNOWN. |
| `tests/TowerTrade.Tests` | xUnit, 7 files | Utility, Perception, DecisionChecks | linked: `HeroFinisherCompatibility.cs`, `TowerTradeCompatibility.cs`; 2 source-text reads | Tower trade, hero finisher, tanked tower. |
| `tests/TraceBudget.Tests` | xUnit, 2 files | none | linked: `Model/SharedTraceBudget.cs`, `Model/Perception.cs`, `Model/TeamSightMemory.cs` and related | Trace budget and team sight memory. |
| `tests/Ending.Tests`, `tests/Roaming`, `tests/PurchasePort` | console programs | Utility (and DecisionChecks or `PurchasePortAdapter.cs`) | linked files | Ending policy, roaming policy, purchase adapter. |
| `tests/Replay` | console program, 29 files plus 6 Python checks | Perception, Contracts | generated extract (`Production/Subject.Generated.cs`), linked `Decision/**`, `Model/*`; 6 files read text | Controller-tape replay of decision code against recorded inputs. |
| `tests/ExecutorIndependence`, `tests/PerceptionParity` | console programs | Contracts, Perception | generated extract, linked `Decision/**`, `Model/*` | Utility decisions independent of executor; perception parity. |
| `tests/CombinedHoldArrival`, `tests/CombinedHoldIntentWitness` | console programs | Contracts | linked: `HoldDeliveryState.cs`, `LeashingNativeController.HoldDelivery.cs`, `NativeMovementOrder.cs`, `GoalDelegationAdapter.cs`; generated extract | Hold delivery and arrival interplay. |
| `tests/BoundarySchema`, `BoundaryValidator`, `CorpusFreeze`, `ReplayExtraction` | Python scripts and specs | none | none (data and schema) | Controller-tape schema, corpus freezing. |
| `DecisionChecks` and 14 projects built on it (`FiringChecks`, `FixtureChecks`, `LeashScoringChecks`, `PositionValueChecks`, `StructureChecks`, `Run16Checks` to `Run48Checks`) | console programs | DecisionChecks links `Decision/**`, `Model/*`, `ApprovedGroundMovement.cs`, Contracts | linked files; several read text | Decision-layer checks pinned to specific runs and fixes. |
| `Checks`, `CaptureChecks`, `WorkerChecks`, `DirectionChecks`, `HotStoveChecks`, `HotStoveDispatchChecks`, `MovementAdapterChecks`, `NativeChecks`, `ReceiptSamplingChecks`, `RecordingChecks`, `BotNameChecks` | console programs | none or Perception | linked single files (for example `EvidenceJournalWorker.cs`, `ValveAimResearchAdapter.cs`, `GoalDelegationAdapter.cs`, `RecordOnlySession.cs`) | Small unit checks of the linked files. |
| `ValveReplayTool` | console program | Utility | none | Offline replay of observer rows through the replica. |

Code that no test reaches as running code includes `LeashingNativeController.Plan` and `Apply` in their compiled form, `NativeBrainObserver`, `ReplicaControl`, `PolicyPerception`, `TeamKnowledge` and every plugin class: they depend on Deadworks types. Parts of them are reached only through generated extracts or source-text assertions. **SUPPORTED**.

## Types by project and folder

## FirstBot


### FirstBot/ (top level)

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `AbilityButtonAdapter` | class | `FirstBot/AbilityButtonAdapter.cs:5` | Pure mask composition for ability buttons at the ability-attempt seam. | R | INDEPENDENT | AbilityApproval, AbilityIntent |
| `AbilityUpgradeIndex` | enum | `FirstBot/AbilityLevelUpCommand.cs:2` | Ordinary player actions only. Exact literals, never a free-form command builder. | C | INDEPENDENT |  |
| `AbilityLevelUpCommand` | class | `FirstBot/AbilityLevelUpCommand.cs:3` | Fixed level-up command literals. | R | INDEPENDENT |  |
| `AbilityLevelUpSubmissionBudget` | class | `FirstBot/AbilityLevelUpCommand.cs:16` | Class; members: TryReserve(), Refused(), Check(). | S | INDEPENDENT |  |
| `AbilityLevelUpRefusal` | enum | `FirstBot/AbilityLevelUpCommand.cs:30` | Enum (values on following lines). | S | INDEPENDENT |  |
| `AbilityLevelUpPreflight` | class | `FirstBot/AbilityLevelUpCommand.cs:36` | Class; members: Check(). | S | INDEPENDENT |  |
| `AbilityLevelUpInputRoute` | class | `FirstBot/AbilityLevelUpInputRoute.cs:6` | Ability level-up through ordinary input (cursor and buttons). | R | INDEPENDENT |  |
| `ActivityFaultJournal` | class | `FirstBot/ActivityFaultJournal.cs:3` | Sink recording exceptions thrown by activity callbacks. | R | DIAGNOSTIC | IActivityFaultSink, ActivityFault, EvidenceJournalWorker |
| `ApprovedGroundMovement` | class | `FirstBot/ApprovedGroundMovement.cs:6` | Static approved map evidence: pinned lane spawn and hold points, ground classifier reference, short legs. | R | INFRASTRUCTURE | ActorGroundReference, LaneGeometry, SelectedLaneGeometry, GroundHoldPolicy |
| `Target` | record struct (nested) | `FirstBot/ApprovedGroundMovement.cs:8` | Data: Point, Source, PinnedRetreat. | S | INDEPENDENT |  |
| `GroundData` | record (nested) | `FirstBot/ApprovedGroundMovement.cs:37` | Data: A, B. | S | INDEPENDENT |  |
| `BotDisplayLabels` | class | `FirstBot/BotDisplayLabels.cs:6` | Scoreboard and replay label text per team, side and seat. | R | INFRASTRUCTURE |  |
| `SlotBook` | class (nested) | `FirstBot/BotDisplayLabels.cs:38` | One number per controller, 1, 2... per team and lane in first-registration order. | C | INDEPENDENT |  |
| `BotOwnership` | class | `FirstBot/BotOwnership.cs:2` | Registry of bots we created (owned), their initialization and creation difficulty; Remove cascades to seven other static stores. | R | INFRASTRUCTURE | SoulActuator, CombatController, LaningController, PhaseController |
| `CombatAbilities` | class | `FirstBot/CombatAbilities.cs:3` | Class; members: Remove(), Clear(), Input(). | S | INDEPENDENT | AbilityConservation, ObservedEntity, CombatController |
| `State` | class (nested) | `FirstBot/CombatAbilities.cs:5` | Class; members: Remove(), Clear(), Input(). | S | INDEPENDENT | AbilityConservation, ObservedEntity, CombatController |
| `CombatController` | class | `FirstBot/CombatController.cs:9` | Plugin: console-opt-in ordinary-input combat probe for owned bots; also logs native ability events (N5_COMBAT). | R | INDEPENDENT | NativeTargetFacts, CombatAbilities, BotOwnership, ObserveFixture |
| `Intent` | class (nested) | `FirstBot/CombatController.cs:12` | Class; members: Log(), Remove(), Clear(), Configure(). | S | INDEPENDENT | NativeTargetFacts, CombatAbilities, BotOwnership, ObserveFixture |
| `ConfigReceipt` | class | `FirstBot/ConfigReceipt.cs:9` | Plugin that logs build commit and every effective N5_* value at load (N5_CONFIG_RECEIPT). | R | DIAGNOSTIC | ReplicaControlFlag, ReplicaDisable, N5PluginBase, ObserveFixture |
| `DeveloperPerception` | class | `FirstBot/DeveloperPerception.cs:5` | Our FOV configuration and the FOV-plus-trace visibility test. | R | INDEPENDENT | Visibility, AimGeometry, VisibilityEvidence, NativePlanningSight |
| `EngagementObserver` | class | `FirstBot/EngagementObserver.cs:8` | Plugin computing per-bot engagement assessments; read by LaningController and ProactiveExitObserver (lane fixture). | R | DIAGNOSTIC | AuditId, SharedRouteEstimates, EngagementScore, HeroWeightProfiles |
| `Snapshot` | record (nested) | `FirstBot/EngagementObserver.cs:11` | Data: Id, Time, Actor, Target, Decision. | S | DIAGNOSTIC |  |
| `OwnAssessment` | record (nested) | `FirstBot/EngagementObserver.cs:12` | Data: Time, Frame, Readiness, Sensing. | S | INDEPENDENT |  |
| `EvidenceJournalWorker` | class | `FirstBot/EvidenceJournalWorker.cs:10` | Bounded queues and one background writer thread for diagnostics, decision trace and snapshots; never blocks or throws into callbacks. | R | DIAGNOSTIC | WorldSnapshotPacket, ActivityFault, DecisionTracePacket, TraceCounters |
| `LossReason` | enum (nested) | `FirstBot/EvidenceJournalWorker.cs:12` | Enum: NotRunning, QueueFull, Closing, WorkerFailed, Invalidated, StartFailed, DrainTimeout. | S | DIAGNOSTIC |  |
| `Record` | record struct (nested) | `FirstBot/EvidenceJournalWorker.cs:13` | Data: Path, Line, Marker, Snapshot, Fault, Trace, TraceSummary, TraceFinal .... | S | DIAGNOSTIC |  |
| `EvidenceClass` | enum (nested) | `FirstBot/EvidenceJournalWorker.cs:15` | Enum: Critical, Diagnostic, Trace. | S | DIAGNOSTIC |  |
| `Session` | class (nested) | `FirstBot/EvidenceJournalWorker.cs:17` | Class; members: LossSummary(), Invalidate(), Attach(), Classify(). | S | DIAGNOSTIC | WorldSnapshotPacket, ActivityFault, DecisionTracePacket, TraceCounters |
| `Timespec` | struct (nested) | `FirstBot/EvidenceJournalWorker.cs:48` | Class; members: Attach(), Classify(), EnqueueTraceSummary(), EnqueueTrace(), EnqueueFault(). | S | DIAGNOSTIC | WorldSnapshotPacket, ActivityFault, DecisionTracePacket, TraceCounters |
| `FirstBot` | class | `FirstBot/FirstBot.Composition.cs:4` | Main plugin: fixtures, per-frame composition of bot commands, usercmd hook, forwarding of damage, ability-attempt, entity and game events to LeashingNativeController; autostart and shutdown. | R | INFRASTRUCTURE | LeashingNativeController, LegacyControllerHost, ILegacyControllerLifecycle |
| `ExistingController` | class (nested) | `FirstBot/FirstBot.Composition.cs:13` | Class; members: Pump(), EndFrame(), Finish(), Reset(). | S | INDEPENDENT | LeashingNativeController, LegacyControllerHost, ILegacyControllerLifecycle |
| `ObserveFixture` | class | `FirstBot/FirstBot.ObserveFixture.cs:16` | State of the observe fixture (unowned seats) and of CONTROL reference seats that the observer reads. | R | INFRASTRUCTURE | LeashingSeat, LaneGeometryCatalog, FirstBot, EvidenceJournalWorker |
| `Motion` | class (nested) | `FirstBot/FirstBot.cs:22` | Class; members: PhaseObjectiveKilled(), Add(). | S | INDEPENDENT | LeashingNativeController, PluginFrameCosts, BotOwnership, ApprovedGroundMovement |
| `InputSlot` | record (nested) | `FirstBot/FirstBot.cs:47` | Data: Actor, Controller, Motion, Intent. | S | INDEPENDENT |  |
| `FixtureBotDisplayNames` | class | `FirstBot/FixtureBotDisplayNames.cs:5` | Applies display labels to fixture bots; never read by policy. | R | INFRASTRUCTURE | BotDisplayLabels, LeashingSeat, LeashMovementExecutor, EvidenceJournalWorker |
| `FrontObserver` | class | `FirstBot/FrontObserver.cs:7` | Class; members: Record(), AdvancePolicies(). | S | INDEPENDENT | EvidenceJournalWorker, ThreeLaneFront, LaneGeometryCatalog, BotOwnership |
| `GlobalNav` | class | `FirstBot/GlobalNav.cs:7` | Budgeted wrapper over Deadworks Nav.FindPath with retreat priority. | R | DEADWORKS-PROVIDED | NativePathBudget, PluginFrameCosts |
| `GuardianNavProbe` | class | `FirstBot/GuardianNavProbe.cs:12` | Plugin: one bounded read-only nav probe near guardians. | R | DIAGNOSTIC | LaneGeometry, N5PluginBase, EvidenceJournalWorker, SelectedLaneGeometry |
| `Candidate` | class (nested) | `FirstBot/GuardianNavProbe.cs:18` | Class (no public members found near declaration). | S | DIAGNOSTIC | LaneGeometry, N5PluginBase, EvidenceJournalWorker, SelectedLaneGeometry |
| `Lane` | class (nested) | `FirstBot/GuardianNavProbe.cs:23` | Class (no public members found near declaration). | S | DIAGNOSTIC | LaneGeometry, N5PluginBase, EvidenceJournalWorker, SelectedLaneGeometry |
| `HeroFinisherAdmission` | class | `FirstBot/HeroFinisherAdmission.cs:1` | Class (no public members found near declaration). | S | INDEPENDENT |  |
| `HeroFinisherCompatibility` | class | `FirstBot/HeroFinisherCompatibility.cs:3` | Class; members: Apply(), PromoteCommonFocus(), Expire(). | S | INDEPENDENT | LeashScene, TowerTradeDecision, TargetChoiceDecision, Estimate |
| `HeroHealthBinding` | class | `FirstBot/HeroHealthBinding.cs:10` | Reads a hero's health snapshot without calling enemy getters. | R | INDEPENDENT | HeroHealthSample, HeroFinisherAdmission, EvidenceJournalWorker |
| `HeroWeightProfiles` | class | `FirstBot/HeroWeightProfiles.cs:3` | Loads per-hero engagement weights from embedded JSON. | R | INDEPENDENT | HeroWeights |
| `Config` | record (nested) | `FirstBot/HeroWeightProfiles.cs:5` | Data: Authority, Profiles. | S | INDEPENDENT |  |
| `LaneGeometryCatalog` | class | `FirstBot/LaneGeometryCatalog.cs:9` | Lane polylines (selected geometry) per lane, with projection to progress along the lane. | R | INDEPENDENT | LaneGeometry, NativeLanes, SelectedLaneGeometry, GlobalNav |
| `LaneRouteDiagnostic` | class | `FirstBot/LaneRouteDiagnostic.cs:9` | Plugin: opt-in read-only nav route diagnosis along lanes. | R | DIAGNOSTIC | N5PluginBase, GlobalNav |
| `LaningController` | class | `FirstBot/LaningController.cs:10` | Plugin: AI-off lane-fixture controller with its own route follower and retreat logic; maintains structure and candidate identity indexes on entity events. | R | INDEPENDENT | ApprovedGroundMovement, GlobalNav, CombatController, SoulActuator |
| `State` | class (nested) | `FirstBot/LaningController.cs:13` | Class; members: UrgentRetreat(), Enabled(), Remove(), Clear(), Configure(). | S | INDEPENDENT | ApprovedGroundMovement, GlobalNav, CombatController, SoulActuator |
| `LeashAiGuard` | class | `FirstBot/LeashAiGuard.cs:6` | Checks native AI and brain ConVars every 5 s and stops the run on mismatch; in native-aim mode sets solo_bot_match=false and stop_shooting_los_time=0 globally, restored at end. | R | INFRASTRUCTURE | NativeResearchReadback, NativeAimChannels, LeashExecutionRules, EvidenceJournalWorker |
| `LeashFiringAuthority` | class | `FirstBot/LeashFiringAuthority.cs:8` | Dedicated self line-of-fire ray for firing proofs; reports occluders and through-enemy hits. | R | INDEPENDENT | Visibility, FireDenial, Fraction, TeamKnowledge |
| `RayHit` | record struct (nested) | `FirstBot/LeashFiringAuthority.cs:13` | N5_FIRE_OCCLUDED (n2 05:04, receipt only): the last fire ray's hit entity, read back on an Occluded denial in the same tick by the same observer. No behaviour reads it. | C | INDEPENDENT |  |
| `RayBinding` | class (nested) | `FirstBot/LeashFiringAuthority.cs:44` | Allocated identities are opaque. Native handle serial remains the binding key only. | C | INDEPENDENT | Visibility, FireDenial, Fraction, TeamKnowledge |
| `MidBossButtonAdapter` | class | `FirstBot/MidBossButtonAdapter.cs:4` | Pure mask seam for mid-boss fire input. | R | INDEPENDENT | MidBossFireLease, BotSession, EntityRef, MidBossFireRules |
| `N5PluginBase` | class | `FirstBot/N5PluginBase.cs:4` | Abstract base of all 19 plugins; seals Deadworks callbacks and charges each to PluginFrameCosts; attaches and drains the evidence writer. | R | INFRASTRUCTURE | PluginFrameCosts, EvidenceJournalWorker |
| `NativeBotLane` | class | `FirstBot/NativeBotLane.cs:2` | Reads a pawn's bot lane through the pinned API. | R | INFRASTRUCTURE |  |
| `NativeBrainObserver` | class | `FirstBot/NativeBrainObserver.cs:16` | Plugin that reads Valve's brain every frame for owned and reference bots, hosts the replica think (shadow) and, under CONTROL, selects replica orders. | R | DIAGNOSTIC | ObserverProfile, NativeCandidateInventory, NativeFieldReader, NativeObserveExtras |
| `CFrame` | record (nested) | `FirstBot/NativeBrainObserver.cs:659` | READ ORDER (n2 19:04 / 19:06; ValveInputClasses): class B / C inputs come from the PREVIOUS frame (post-think t-1 = the state this tick's think started from), class A fro ... | C | INDEPENDENT |  |
| `PrevFrame` | record (nested) | `FirstBot/NativeBrainObserver.cs:701` | Data: Schedule, Task, TaskStatus, Reevaluate, ScheduleStart. | S | INDEPENDENT |  |
| `GoalFollowUp` | record (nested) | `FirstBot/NativeBrainObserver.cs:715` | Data: Tick, Life, Schedule, Task, Enemy, Difficulty. | S | INDEPENDENT |  |
| `NativeBuildReader` | class | `FirstBot/NativeBuildReader.cs:9` | Parses native build kv3 data for prescribed builds. | R | INFRASTRUCTURE | StaticBuild, BuildStep, Optional |
| `NativeCampFacts` | class | `FirstBot/NativeCampFacts.cs:4` | Class; members: Observe(). | S | INDEPENDENT |  |
| `NativeCandidateInventory` | class | `FirstBot/NativeCandidateInventory.cs:8` | Identity-only index of entities by category (trooper, guardian, walker, patron, ...), fed by entity events. | R | INFRASTRUCTURE | StructureIdentityInventory, LeashingNativeController, CandidateIdentityIndex, NativeRuneFacts |
| `NativeDecisionTraceSink` | class | `FirstBot/NativeDecisionTraceSink.cs:2` | Sends decision-trace batches to the evidence journal. | R | DIAGNOSTIC | ITraceBatchSink, DecisionTracePacket, EvidenceJournalWorker |
| `NativeEndingObservation` | class | `FirstBot/NativeEndingObservation.cs:7` | Producer of ending-phase objective facts, stripped unless admitted. | R | INDEPENDENT | EndingObjective, ObservedEntity, LeashingNativeController, VisibilityEvidence |
| `NativeFieldReader` | class | `FirstBot/NativeFieldReader.cs:7` | Read-only Marshal.Read* of Valve brain, controller and GameRules fields at decoded offsets, version-guarded. | R | INFRASTRUCTURE | ValveNativeOffsets, ValveVersionGuard, ValveMemoryRaw, ValveInputSelect |
| `NativeFrontDrop` | class | `FirstBot/NativeFrontDrop.cs:9` | Host trace for the replica's lane-front ground drop via Deadworks Trace.TraceShape. | R | REPLICATED | ValveGroundDrop, Fraction, ValveReplicaFlag |
| `NativeHeroKnowledge` | class | `FirstBot/NativeHeroKnowledge.cs:4` | Enriches self facts for engagement scoring. | R | INDEPENDENT | PolicyField, ObservedEntity, Fields, VisibilityEvidence |
| `NativeLeashObservation` | class | `FirstBot/NativeLeashObservation.cs:4` | Enriches admitted facts (structure aggro, health bins) after visibility admission. | R | INDEPENDENT | Fields, PolicyField, HeroFinisherAdmission, LeashingNativeController |
| `NativeObserveExtras` | class | `FirstBot/NativeObserveExtras.cs:14` | Extra observer logging: native path goals and lane markers (N5_NATIVE_OBSERVE_EXTRA, N5_NATIVE_LANE_MARKERS). | R | DIAGNOSTIC | EvidenceJournalWorker, ValveModifierState, ValveZiplineData |
| `Zip` | record struct (nested) | `FirstBot/NativeObserveExtras.cs:66` | Data: AttachState, DamagedTime, CooldownEnd, Usable, InFountain, UsingZipline, HoldingIdol. | S | INDEPENDENT |  |
| `NativePickLos` | class | `FirstBot/NativePickLos.cs:17` | Host LOS trace for the replica's enemy pick (N7_VALVE_PICK_LOS). | R | REPLICATED | ValvePickLos, Aim, Fraction, NativeObserveExtras |
| `Context` | record (nested) | `FirstBot/NativePickLos.cs:22` | Data: Start, Range, SightPlayers, SightNpcs, Radius, BrainId, OwnerId, Hierarchy. | S | INDEPENDENT |  |
| `Detail` | record struct (nested) | `FirstBot/NativePickLos.cs:24` | Per-candidate trace detail for the row log (n9 18:30: 129 bit-5-SEES vs trace-BLOCKED rows to explain). | C | INDEPENDENT |  |
| `NativePlanningSight` | class | `FirstBot/NativePlanningSight.cs:5` | Producer geometry: body point and engine line-of-sight result for a target. | R | INDEPENDENT | AimGeometry, Fraction, SightHit, Visibility |
| `NativePrices` | class | `FirstBot/NativePrices.cs:3` | Loads embedded native item prices. | R | INFRASTRUCTURE |  |
| `NativeProjectPaths` | class | `FirstBot/NativeProjectPaths.cs:1` | Class (no public members found near declaration). | S | INDEPENDENT | FirstBot |
| `NativeResearchReadback` | class | `FirstBot/NativeResearchReadback.cs:8` | Captures brain ConVar values for before/after receipts. | R | DIAGNOSTIC |  |
| `Readback` | record (nested) | `FirstBot/NativeResearchReadback.cs:9` | Data: Name, Status, Entry. | S | DIAGNOSTIC |  |
| `NativeShopProbe` | class | `FirstBot/NativeShopProbe.cs:8` | Plugin probing native shop commands; not a working buy binding. | R | DIAGNOSTIC | NativePrices, BotOwnership, PluginFrameCosts, NativeBuildReader |
| `Attempt` | record (nested) | `FirstBot/NativeShopProbe.cs:21` | Data: ItemId, ItemName, Command, Wallet, Inventory, Started, Dispatched, AuthoredCost. | S | DIAGNOSTIC |  |
| `NativeTargetFacts` | class | `FirstBot/NativeTargetFacts.cs:4` | Producer: classifies an entity and reads its candidate facts as an ObservedEntity before admission. | R | INDEPENDENT | TargetKind, AttackKind, LeashingNativeController, ObservedEntity |
| `NavProjection` | class | `FirstBot/NavProjection.cs:4` | Nearest-navmesh projection test (Nav.GetNearestPoint), used for replica reachability. | R | DEADWORKS-PROVIDED |  |
| `ObserverProfile` | class | `FirstBot/ObserverProfile.cs:5` | Per-section timers inside NativeBrainObserver. | R | DIAGNOSTIC | EvidenceJournalWorker, NativeBrainObserver |
| `S` | enum (nested) | `FirstBot/ObserverProfile.cs:7` | Enum: Frame, GameStateIdol, CrateProbe, BotTotal, BrainWords, CaptureC, EmitPath, ListsCur .... | S | INDEPENDENT |  |
| `OwnedDamageVictim` | class | `FirstBot/OwnedDamageVictim.cs:4` | ModifierEvent.Damage.Victim is a plain CBaseEntity wrapper. CLR subclass identity is not native pawn identity. The owned registry supplies the full packed handle. | C | INDEPENDENT |  |
| `PerceptionRange` | class | `FirstBot/PerceptionRange.cs:4` | Range helpers over Bot.Perception PointRangeAssessmentService. | R | INDEPENDENT | WorldPoint, IPointRangeAssessment, PointRangeAssessmentService, TargetRangeObservation |
| `PerfStages` | class | `FirstBot/PerfStages.cs:5` | Perf pass (n2 20:05): behaviour-neutral per-stage timing of Plan and the per-tick usercmd path. | C | DIAGNOSTIC | Belief, EvidenceJournalWorker |
| `Stage` | enum (nested) | `FirstBot/PerfStages.cs:8` | Enum: Own, Candidates, Capture, Belief, Hazards, HotStoveFields, PreparePoints, ChoosePoints .... | S | DIAGNOSTIC |  |
| `PhaseCampProducer` | class | `FirstBot/PhaseCampProducer.cs:11` | Plugin producing weak-camp rosters from map-public data; forwards damage events to LeashingNativeController. | R | INDEPENDENT | LeashingNativeController, PolicyField, EvidenceJournalWorker, WeakCampCatalogue |
| `Camp` | record (nested) | `FirstBot/PhaseCampProducer.cs:14` | Data: Name, Centre, Slots, Subclasses. | S | INDEPENDENT |  |
| `Member` | record (nested) | `FirstBot/PhaseCampProducer.cs:67` | Data: Handle, Position, Hp, At, Dead. | S | INDEPENDENT |  |
| `Memory` | class (nested) | `FirstBot/PhaseCampProducer.cs:68` | Class; members: Observe(), CampKilled(), CampCleared(), CurrentVisibleMembers(), TryRoster(). | S | INDEPENDENT | LeashingNativeController, PolicyField, EvidenceJournalWorker, WeakCampCatalogue |
| `PhaseController` | class | `FirstBot/PhaseController.cs:6` | Plugin tracking guardian identities and each owned hero's phase from public objective deaths and admitted frames. | R | INDEPENDENT | PolicyPerception, HeroPhase, BotOwnership, N5PluginBase |
| `GuardianIdentity` | record (nested) | `FirstBot/PhaseController.cs:9` | Data: Handle, Index, Team, Lane. | S | INDEPENDENT |  |
| `PluginFrameCosts` | class | `FirstBot/PluginFrameCosts.cs:9` | Per-tick wall time of every plugin callback; evidence window end; flush to N5_FRAME_COST_FILE. | R | DIAGNOSTIC | EvidenceJournalWorker, GlobalNav, N5PluginBase, PeriodicWorkSchedule |
| `Frame` | class (nested) | `FirstBot/PluginFrameCosts.cs:14` | Class; members: EndWindow(), Measure(), Dispose(), RecordNavCall(), Initialize(). | S | DIAGNOSTIC | EvidenceJournalWorker, GlobalNav, N5PluginBase, PeriodicWorkSchedule |
| `Scope` | struct (nested) | `FirstBot/PluginFrameCosts.cs:31` | Class; members: Dispose(), RecordNavCall(), Initialize(), Flush(). | S | DIAGNOSTIC | EvidenceJournalWorker, GlobalNav, N5PluginBase, PeriodicWorkSchedule |
| `FrameCostReporter` | class | `FirstBot/PluginFrameCosts.cs:104` | Plugin that initialises and flushes PluginFrameCosts each frame. | R | DIAGNOSTIC | EvidenceJournalWorker, GlobalNav, N5PluginBase, PeriodicWorkSchedule |
| `PolicyPerception` | class | `FirstBot/PolicyPerception.cs:10` | Plugin and static entry point for policy perception: Capture() builds an admitted PolicyFrame; CaptureFiring() a per-shot proof. | R | INDEPENDENT | Fields, PolicyField, TeamKnowledge, Visibility |
| `HeroAdmissionSample` | record struct (nested) | `FirstBot/PolicyPerception.cs:71` | P5 N5_ADMISSION_RECEIPT (n2 21:55), diagnostic only: per actor, the latest leash-plan capture's enemy-hero visibility verdicts with the reason bits of the checks that fai ... | C | INDEPENDENT |  |
| `ProactiveExitObserver` | class | `FirstBot/ProactiveExitObserver.cs:5` | Class; members: ClearActors(), Remove(), Evaluate(). | S | INDEPENDENT | ProactiveExit, PolicyPerception, EngagementObserver, SensingStatus |
| `PurchasePortAdapter` | class | `FirstBot/PurchasePortAdapter.cs:6` | Native-independent body of the purchase hook (ABI-matched). | R | INDEPENDENT | PurchasePolicy, PurchaseDisposition, PurchaseSnapshot, PurchaseReceipt |
| `PurchasePortIntegration` | class | `FirstBot/PurchasePortIntegration.Patched.cs:3` | Plugin hosting our purchase port: console-command route and (patched builds only) a native purchase hook. | R | INDEPENDENT | PluginFrameCosts, LeashingNativeController, EvidenceJournalWorker |
| `ReadinessObserver` | class | `FirstBot/ReadinessObserver.cs:6` | Plugin logging owned-bot readiness about once per second; returns immediately when the leash slice is on. | R | DIAGNOSTIC | BotOwnership, ResourceReadiness, N5PluginBase, LeashingNativeController |
| `RecordOnlyControl` | class | `FirstBot/RecordOnlyControl.cs:4` | Issues the two fixed TV recording commands and logs game-state changes (N5_OUTCOME_DEMO). | R | DIAGNOSTIC | RecordOnlySession, EvidenceJournalWorker |
| `RecordOnlySession` | class | `FirstBot/RecordOnlySession.cs:4` | Pure once-per-run recording state used by RecordOnlyControl and offline checks. | R | DIAGNOSTIC |  |
| `ReplicaControlFlag` | class | `FirstBot/ReplicaControl.cs:12` | CONTROL switches and fail-closed refusal reason (needs N5_VALVE_REPLICA and N7_VALVE_PICK_LOS; refuses EXACT_INPUTS and captured stand); five option flags. | R | INFRASTRUCTURE | ReplicaRowJson, ValveControlAction, ValveTaskStatus, ReplicaSeating |
| `ReplicaDisable` | class | `FirstBot/ReplicaControl.cs:41` | Kill switches REPLICA_DISABLE_BUY and REPLICA_DISABLE_ABILITIES for our purchase and ability code (not Valve's). | R | INFRASTRUCTURE | ReplicaRowJson, ValveControlAction, ValveTaskStatus, ReplicaSeating |
| `ReplicaControl` | class | `FirstBot/ReplicaControl.cs:46` | Host side of replica CONTROL: per-actor scheduler state, Due/Select/Tally, enemy stepping, seating guard, and builders that rewrite the leash command from the replica order. | R | REPLICATED | ReplicaRowJson, ValveControlAction, ValveTaskStatus, ReplicaSeating |
| `State` | class (nested) | `FirstBot/ReplicaControl.cs:58` | Class; members: TryOrder(), Tally(), StepEnemy(). | S | INDEPENDENT | ReplicaRowJson, ValveControlAction, ValveTaskStatus, ReplicaSeating |
| `RetreatPathEvaluation` | class | `FirstBot/RetreatPathEvaluation.cs:5` | Class; members: Evaluate(), WarmSynthetic(). | S | INDEPENDENT | LaneGeometry, ActorGroundReference, RetreatPathDecision, RetreatPathResult |
| `RuneObserver` | class | `FirstBot/RuneObserver.cs:8` | Plugin observing rune pickups and emitting a rune plan; no invented pickup events. | R | DIAGNOSTIC | NativeRuneFacts, BotOwnership, RuneRotation, LeashingNativeController |
| `SelectedLaneGeometry` | class | `FirstBot/SelectedLaneGeometry.cs:8` | Loads the embedded selected lane geometry resource. | R | INFRASTRUCTURE | LaneGeometry |
| `SharedRouteEstimates` | class | `FirstBot/SharedRouteEstimates.cs:6` | Class; members: Clear(), Flush(), Get(). | S | INDEPENDENT | RouteEstimateCache, BotOwnership, CostStatistics, CachedRouteEstimate |
| `SoulActuator` | class | `FirstBot/SoulActuator.cs:9` | Probe-mode soul pickup actuator for owned bots; needs an admitted target. | R | INDEPENDENT | SoulCommandTelemetry, BotOwnership, PolicyPerception, PolicyFrame |
| `Target` | record (nested) | `FirstBot/SoulActuator.cs:11` | Data: Handle, Point, AdmittedAt, Fire, GroundRoute. | S | INDEPENDENT |  |
| `SoulCommandTelemetry` | class | `FirstBot/SoulCommandTelemetry.cs:6` | Class; members: Remove(), Clear(), Revoke(), Record(), Flush(). | S | DIAGNOSTIC | DeveloperPerception, CostStatistics |
| `Window` | class (nested) | `FirstBot/SoulCommandTelemetry.cs:8` | Class; members: Remove(), Clear(), Revoke(), Record(), Flush(). | S | DIAGNOSTIC | DeveloperPerception, CostStatistics |
| `SoulObserver` | class | `FirstBot/SoulObserver.Attribution.cs:4` | Plugin observing soul orbs for diagnostics; records not admitted to policy. | R | DIAGNOSTIC | BotOwnership, PluginFrameCosts, SoulAttribution, SoulOriginTracker |
| `Counters` | record (nested) | `FirstBot/SoulObserver.Attribution.cs:8` | Data: Wallet, Air, Ground, DenyGold, LastHits, Denies. | S | INDEPENDENT |  |
| `TrooperDeath` | record | `FirstBot/SoulOriginTracker.cs:5` | Data: Handle, Team, Lane, Position, Time. | S | INDEPENDENT |  |
| `OriginCorrelation` | record | `FirstBot/SoulOriginTracker.cs:6` | Data: Death, CandidateCount, Lane, TimeDelta, DistanceDelta, Evidence. | S | INDEPENDENT |  |
| `SoulOriginTracker` | class | `FirstBot/SoulOriginTracker.cs:7` | Class; members: Clear(), LogLeashCounters(), Record(), Match(). | S | INDEPENDENT | LaneGeometryCatalog, LaneThresholds |
| `SoulSelector` | class | `FirstBot/SoulSelector.cs:7` | Class; members: Origin(), Clear(), Observe(), Remove(), Select(). | S | INDEPENDENT | LaningController, OriginCorrelation, BotOwnership, PolicyPerception |
| `StructureHpSight` | class | `FirstBot/StructureHpSight.cs:9` | Last-seen enemy structure HP in captures (N5_STRUCTURE_HP_SIGHT). | R | INDEPENDENT | Fields, PolicyField, Memory, StructureHealthSource |
| `StructureIdentityInventory` | class | `FirstBot/StructureIdentityInventory.cs:7` | Identity-only index of structures. | R | INFRASTRUCTURE | PeriodicWorkSchedule, OrderedCandidateBatch |
| `StructureSafetyObserver` | class | `FirstBot/StructureSafetyObserver.cs:8` | Plugin observing owned damage and structure geometry; publishes the runtime guardian range. | R | DIAGNOSTIC | BotOwnership, GlobalNav, LeashingNativeController, NativeTargetFacts |
| `State` | class (nested) | `FirstBot/StructureSafetyObserver.cs:11` | Class; members: RuntimeGuardianRange(), Emergency(), Observe(). | S | INDEPENDENT | BotOwnership, GlobalNav, LeashingNativeController, NativeTargetFacts |
| `TeamKnowledge` | class | `FirstBot/TeamKnowledge.cs:5` | Visibility admission per observer: 2,500 u range, FOV, LOS trace budget, 0.25 s freshness; network-transmission diagnostic. | R | INDEPENDENT | Visibility, DeveloperPerception, VisibilityEvidence, SharedTraceBudget |
| `Transmission` | record (nested) | `FirstBot/TeamKnowledge.cs:7` | Data: Visible, Time. | S | INDEPENDENT |  |
| `AllySample` | record (nested) | `FirstBot/TeamKnowledge.cs:12` | Data: Entity, Team, Position. | S | INDEPENDENT |  |
| `ObserverView` | record (nested) | `FirstBot/TeamKnowledge.cs:14` | Data: Alive, Eye, Angles. | S | INDEPENDENT |  |
| `AdmissionReason` | enum (nested) | `FirstBot/TeamKnowledge.cs:34` | P5 (n2 21:55) diagnostic only: why the last Observe did not admit. Set by Check/Observe; never read by policy. | C | INDEPENDENT |  |
| `CheckOutcome` | enum (nested) | `FirstBot/TeamKnowledge.cs:35` | P5 (n2 21:55) diagnostic only: why the last Observe did not admit. Set by Check/Observe; never read by policy. | C | INDEPENDENT |  |
| `TargetIssue` | enum (nested) | `FirstBot/TeamKnowledge.cs:48` | Enum: TraceBudgetExhausted, ObserverLimit, NoObserver, InvalidObservation, Stale. | S | INDEPENDENT |  |
| `TowerTradeCompatibility` | class | `FirstBot/TowerTradeCompatibility.cs:4` | Class; members: PressureScore(). | S | INDEPENDENT | Estimate, TowerTradeDecision, SourceId |
| `ValveAimResearchAdapter` | class | `FirstBot/ValveAimResearchAdapter.cs:6` | The native seam for native-aim modes: TickTarget calls brain.SetEnemy when our choice differs; RequestValveMove calls brain.MoveTo; ObserveCommand reads a usercmd; ComposeNative masks buttons and injects our axes. | R | DELEGATED |  |
| `TargetReceipt` | record (nested) | `FirstBot/ValveAimResearchAdapter.cs:9` | Data: Status, Tick, Time, Pawn, Brain. | S | DIAGNOSTIC |  |
| `CommandReceipt` | record (nested) | `FirstBot/ValveAimResearchAdapter.cs:13` | Data: Status, NativeYaw, ButtonsBefore1. | S | DIAGNOSTIC |  |
| `ValveReplicaFlag` | class | `FirstBot/ValveReplicaFlag.cs:5` | Replica switches: N5_VALVE_REPLICA, EXACT_INPUTS, CAPTURED_STAND, NATIVE_FRONT_DROP, FRONT_DROP_UP_TRACE; input mode Fair or Exact. | R | INFRASTRUCTURE | ValveInputMode, NativeFrontDrop |
| `WorldSnapshot` | class | `FirstBot/WorldSnapshot.cs:11` | Plugin streaming full-server diagnostic state (structures, waves, clock); not a policy input. | R | DIAGNOSTIC | NativeCandidateInventory, EvidenceJournalWorker, LaneGeometryCatalog, FrontObserver |

### FirstBot/LeashingNativeController.*.cs (partial class and its nested types)

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `CastCountKey` | record struct (nested) | `FirstBot/LeashingNativeController.AbilityEvidence.cs:5` | Data: Actor, Life, Event, Ability, AbilityHandle, NameStatus. | S | DIAGNOSTIC |  |
| `LeashingNativeController` | class | `FirstBot/LeashingNativeController.cs:22 (+72 partial files)` | Static partial class (73 files, 8.8k lines) holding all per-bot planning, execution, CONTROL seam and ~150 flag-gated features; see chapter 4 section 6 for its partial files. | R | INDEPENDENT | EvidenceJournalWorker |
| `LevelUpState` | class (nested) | `FirstBot/LeashingNativeController.AbilityLevelUp.cs:14` | Class (no public members found near declaration). | S | INDEPENDENT | AbilityLevelUpPolicy, AbilityLevelUpRefusal, ActivityKind, AbilityLevelUpInputRoute |
| `AbilityPortState` | class (nested) | `FirstBot/LeashingNativeController.AbilityPort.cs:10` | Class; members: ApplyAbilityPort(). | S | INDEPENDENT | ActivityKind, LeashingNativeController, ReplicaDisable, AbilityCastPolicy |
| `OscillationState` | class (nested) | `FirstBot/LeashingNativeController.AntiOscillation.cs:11` | Class (no public members found near declaration). | S | INDEPENDENT | ChoiceIdentity, ActivityKind, Estimate, PhaseOption |
| `BAimParity` | class (nested) | `FirstBot/LeashingNativeController.BAim.cs:66` | ---- Aim-parity receipts (n1 05:0x, for n9 against run 105's Valve aim) ---- N5_B_AIM_PARITY per actor every 10 s: | C | INDEPENDENT | EvidenceJournalWorker, ValveAimOutput, LeashingNativeController, ValveAimProfile |
| `BaseAssaultReceipt` | class (nested) | `FirstBot/LeashingNativeController.BaseAssault.cs:56` | Class (no public members found near declaration). | S | DIAGNOSTIC | Fields, BaseAssaultPolicy, PhaseOption, PolicyField |
| `BaseAssaultSelection` | class (nested) | `FirstBot/LeashingNativeController.BaseAssault.cs:130` | Class (no public members found near declaration). | S | INDEPENDENT | Fields, BaseAssaultPolicy, PhaseOption, PolicyField |
| `ShrineFireWindow` | class (nested) | `FirstBot/LeashingNativeController.BaseAssault.cs:207` | J16 receipt (n2 21:35 item 5): one row when a shrine FIRE offer opens and one when it closes (no fire offer for that shrine on this actor's next evaluation, or 2 s withou ... | C | INDEPENDENT | Fields, BaseAssaultPolicy, PhaseOption, PolicyField |
| `PlinthRouteState` | class (nested) | `FirstBot/LeashingNativeController.BaseAssault.cs:262` | Class; members: EndingStructureRole(). | S | INDEPENDENT | Fields, BaseAssaultPolicy, PhaseOption, PolicyField |
| `CampTripMemory` | class (nested) | `FirstBot/LeashingNativeController.Camps.cs:39` | Class; members: RecordCampSensing(), CampNativeClear(), CampAppliedDamage(), CampPublicDeath(). | S | INDEPENDENT | PhaseCampProducer, CampTripPhase, PhaseOption, EvidenceJournalWorker |
| `BoxScanState` | class (nested) | `FirstBot/LeashingNativeController.ChooserPriority.cs:182` | Class (no public members found near declaration). | S | INDEPENDENT | ChooserPriority, ActivityKind, Fields, PolicyField |
| `CurseWave` | class (nested) | `FirstBot/LeashingNativeController.CurseWave.cs:15` | Class (no public members found near declaration). | S | INDEPENDENT | CurseWaveEscape, WorldPoint, NativeCandidateInventory, EvidenceJournalWorker |
| `CurseEscapeState` | class (nested) | `FirstBot/LeashingNativeController.CurseWave.cs:16` | Class (no public members found near declaration). | S | INDEPENDENT | CurseWaveEscape, WorldPoint, NativeCandidateInventory, EvidenceJournalWorker |
| `CurseSource` | record struct (nested) | `FirstBot/LeashingNativeController.CurseWave.cs:20` | Generic telegraphed curse sources (n1 23:12): any hostile AoE whose cast state is readable from game state. | C | INDEPENDENT |  |
| `NavSnapProbe` | class (nested) | `FirstBot/LeashingNativeController.Delegation.cs:109` | n2 07:43:44 diagnostic: per Move, the pre-snap goal, the snapped goal (null = snapNull, the pre-snap goal was sent) and the native Schedule at +0.05/+0.25/+0.5 s. | C | DIAGNOSTIC | DelegationReason, DelegationAction, ReplicaControlFlag, PositionEstimate |
| `DelegationNativeState` | record (nested) | `FirstBot/LeashingNativeController.Delegation.cs:132` | Data: Schedule, TaskIndex, TaskStatus, MovementTask, MovementTaskStatus. | S | DELEGATED |  |
| `EndingState` | class (nested) | `FirstBot/LeashingNativeController.Ending.cs:18` | Class (no public members found near declaration). | S | INDEPENDENT | EndingObjectiveKind, NativeCandidateInventory, Fields, PolicyField |
| `TunedEndingEntry` | record (nested) | `FirstBot/LeashingNativeController.EndingTuning.cs:18` | Data: Candidate, Target, NativeObjectiveLane, Support. | S | INDEPENDENT |  |
| `GuardianGoalGuardState` | class (nested) | `FirstBot/LeashingNativeController.GuardianGoalGuard.cs:23` | Class (no public members found near declaration). | S | INDEPENDENT | GuardianGoalGuard, Fields, PolicyField, PositionEstimate |
| `GuardianStandState` | class (nested) | `FirstBot/LeashingNativeController.GuardianStand.cs:21` | Class (no public members found near declaration). | S | INDEPENDENT | Fields, GuardianStandPolicy, PositionEstimate, SourceId |
| `HoldProgressMemory` | class (nested) | `FirstBot/LeashingNativeController.HoldProgress.cs:10` | Class (no public members found near declaration). | S | INDEPENDENT | HoldProgressPolicy, LeashingNativeController, HoldProgressDecision, LaneGeometryCatalog |
| `OwnDamageMemory` | class (nested) | `FirstBot/LeashingNativeController.KillPreference.cs:18` | Class; members: ObserveOwnDamage(), HitEnemyHeroWithin(). | S | INDEPENDENT | CampTripPhase, ActivityKind, LeashingNativeController, PressureStructure |
| `OwnStructureSnap` | record struct (nested) | `FirstBot/LeashingNativeController.LaningPlay.cs:22` | Plain-data copy of our structures, taken INSIDE the leash-plan lease (SnapshotLaningPlay). | C | INDEPENDENT |  |
| `LaningPlayState` | class (nested) | `FirstBot/LeashingNativeController.LaningPlay.cs:23` | Class; members: AdmittedNetWorth(). | S | INDEPENDENT | ActivityKind, LaningPlayPolicy, PolicyField, PolicyFrame |
| `MidBossState` | class (nested) | `FirstBot/LeashingNativeController.MidBoss.cs:23` | Class; members: ApplyMidBossFirePort(). | S | INDEPENDENT | Hp, MidBossFireRules, ActivityKind, Fields |
| `PendingKill` | record (nested) | `FirstBot/LeashingNativeController.NativeAim.cs:333` | Data: Attacker, Victim, Tick, Time, Before, Lost. | S | INDEPENDENT |  |
| `OneValueState` | class (nested) | `FirstBot/LeashingNativeController.OneValue.cs:8` | Class (no public members found near declaration). | S | INDEPENDENT | OneValueUnitPolicy, Fields, PolicyField, PolicyFrame |
| `OwnReloadState` | class (nested) | `FirstBot/LeashingNativeController.OwnReload.cs:10` | Class (no public members found near declaration). | S | INDEPENDENT | OwnReloadPolicy, LeashingNativeController, EvidenceJournalWorker |
| `OwnUnstickState` | class (nested) | `FirstBot/LeashingNativeController.OwnUnstick.cs:15` | Class (no public members found near declaration). | S | INDEPENDENT | UnstickPolicy, PositionEstimate, LeashingNativeController, EvidenceJournalWorker |
| `OwnZiplineInput` | class (nested) | `FirstBot/LeashingNativeController.OwnZipline.cs:31` | Class; members: OwnZiplineAttachState(), OwnOnZipline(). | S | INDEPENDENT | ZiplineTravelStage, EvidenceJournalWorker, LeashingNativeController, ZiplineTravelPolicy |
| `PhaseOffer` | record (nested) | `FirstBot/LeashingNativeController.PhaseGate.cs:16` | Data: Plan, OnSelected, WinnerLabel. | S | INDEPENDENT |  |
| `PlinthClimbState` | class (nested) | `FirstBot/LeashingNativeController.PlinthClimb.cs:19` | Class (no public members found near declaration). | S | INDEPENDENT | DashClimbPolicy, PlinthClimbPolicy, EvidenceJournalWorker, LeashingNativeController |
| `WalkerApproachState` | class (nested) | `FirstBot/LeashingNativeController.Progression.cs:45` | Early Walker protection: the nearest admitted enemy's distance to our Walker, sampled at most every 0.5 s. | C | INDEPENDENT | RoamingProgressionPolicy, LeashingNativeController, GamePhase, ObservedEntity |
| `PurchaseState` | class (nested) | `FirstBot/LeashingNativeController.Purchases.cs:16` | Class; members: PreparePurchaseShops(), ResetPurchasePort(). | S | INDEPENDENT | PurchasePortIntegration, PurchaseReceipt, PurchaseSnapshot, EvidenceJournalWorker |
| `PurchaseShop` | record (nested) | `FirstBot/LeashingNativeController.Purchases.cs:26` | Data: Team, Lane, Point. | S | INDEPENDENT |  |
| `PendingPurchase` | record (nested) | `FirstBot/LeashingNativeController.Purchases.cs:28` | Data: Actor, State, Decision, Before. | S | INDEPENDENT |  |
| `EscapeProgressState` | class (nested) | `FirstBot/LeashingNativeController.RetreatSafety.cs:98` | Class (no public members found near declaration). | S | INDEPENDENT | SourceId, PositionChoice, RetreatRouteSafety, EscapeStandPolicy |
| `RoamingTuningState` | class (nested) | `FirstBot/LeashingNativeController.Roaming.cs:24` | Class (no public members found near declaration). | S | INDEPENDENT | MapWideConsideration, PhaseOption, RoamingOptionKind, OneValueUnitPolicy |
| `OptionRefusal` | record (nested) | `FirstBot/LeashingNativeController.Roaming.cs:98` | Data: Kind, Lane, Target, Camp, Stage, Reason. | S | INDEPENDENT |  |
| `RuneIncoming` | record (nested) | `FirstBot/LeashingNativeController.RunePlatform.cs:15` | Data: Present, Held, Changed, Scroll. | S | INDEPENDENT |  |
| `RunePlatformHost` | class (nested) | `FirstBot/LeashingNativeController.RunePlatform.cs:16` | Class (no public members found near declaration). | S | INDEPENDENT | RunePlatformAccessPolicy, ActivityKind, RuneRopeInputPolicy, EvidenceJournalWorker |
| `RuneHost` | class (nested) | `FirstBot/LeashingNativeController.Runes.cs:18` | Class (no public members found near declaration). | S | INDEPENDENT | EvidenceJournalWorker, NativeRuneFacts, ActivityKind, RuneMeleeAction |
| `SafeAreaVerdictState` | class (nested) | `FirstBot/LeashingNativeController.SafeArea.cs:8` | Class (no public members found near declaration). | S | INDEPENDENT | PhaseSafetyState, LeashingNativeController, PhaseSafetyAssessment, PhaseSafeArea |
| `SoulHintState` | class (nested) | `FirstBot/LeashingNativeController.Souls.cs:18` | Class; members: SoulOrbOrigin(), ObserveSoulOrbsTick(). | S | INDEPENDENT | EvidenceJournalWorker, SoulOrbView, OriginCorrelation, ActivityKind |
| `SoulObserveState` | class (nested) | `FirstBot/LeashingNativeController.Souls.cs:72` | Step 1 observe stage (runs with HINT off). Captures orbs in weapon range through perception, reads them inside the lease, and returns plain views. | C | INDEPENDENT | EvidenceJournalWorker, SoulOrbView, OriginCorrelation, ActivityKind |
| `ReentryState` | class (nested) | `FirstBot/LeashingNativeController.StructureReentry.cs:8` | Class (no public members found near declaration). | S | INDEPENDENT | StructureReentryGate, EvidenceJournalWorker, LeashingNativeController, StructureSafetyObserver |
| `UtilityAbilityIntentSource` | class | `FirstBot/LeashingNativeController.SustainedFire.cs:220` | Class; members: Read(). | S | INDEPENDENT | PhaseOption, EntityKind, SustainedFireGeometry, Fields |
| `TowerBlock` | class (nested) | `FirstBot/LeashingNativeController.TowerAggro.cs:11` | Class (no public members found near declaration). | S | INDEPENDENT | TowerAggroEscape, Fields, PolicyField, ActivityKind |
| `TowerAggroState` | class (nested) | `FirstBot/LeashingNativeController.TowerAggro.cs:13` | Class (no public members found near declaration). | S | INDEPENDENT | TowerAggroEscape, Fields, PolicyField, ActivityKind |
| `TowerLimitSlot` | class (nested) | `FirstBot/LeashingNativeController.TowerDamageLimit.cs:15` | Class; members: TowerLimitFor(), ShrineLimitFor(). | S | INDEPENDENT | TowerDamageLimit, SustainedFireGeometry, TowerDamageLimits, EvidenceJournalWorker |
| `TowerHitWindow` | class (nested) | `FirstBot/LeashingNativeController.TowerDamageRange.cs:10` | Class; members: ObserveTowerDamageRange(). | S | INDEPENDENT | LeashingNativeController, SustainedFireGeometry, EvidenceJournalWorker |
| `TradeState` | class (nested) | `FirstBot/LeashingNativeController.TowerTrade.cs:26` | Class; members: Identify(). | S | INDEPENDENT | TowerTradeDecision, HeroFinisherAdmission, TimePoint, TowerCover |
| `TowerWindow` | class (nested) | `FirstBot/LeashingNativeController.TowerWindow.cs:15` | Class (no public members found near declaration). | S | INDEPENDENT | ActivityKind, Fields, PolicyField, ObservedEntity |
| `UrnState` | class (nested) | `FirstBot/LeashingNativeController.Urn.cs:19` | Class (no public members found near declaration). | S | INDEPENDENT | UrnPolicy, PhaseOption, UrnNativeState, EvidenceJournalWorker |
| `ValveRouteState` | class (nested) | `FirstBot/LeashingNativeController.ValveRouteGuard.cs:13` | Class (no public members found near declaration). | S | INDEPENDENT | MoveOrderReason, LeashMovementExecutor, LeashingNativeController, ValveRouteGuard |
| `WalkerDamageMemory` | class (nested) | `FirstBot/LeashingNativeController.WalkerDamageEvidence.cs:9` | Class (no public members found near declaration). | S | DIAGNOSTIC | WalkerDamageEvidence, EvidenceJournalWorker, WalkerDamageClassification, LeashingNativeController |
| `ZiplineMetricHost` | class (nested) | `FirstBot/LeashingNativeController.ZiplineMetrics.cs:11` | Class (no public members found near declaration). | S | DIAGNOSTIC | WorldPoint, ZiplineMetricObservation, LeashingNativeController, ZiplineTripMetrics |
| `ZiplineTravelHost` | class (nested) | `FirstBot/LeashingNativeController.ZiplineTravel.cs:29` | Class (no public members found near declaration). | S | INDEPENDENT | ZiplineCatalogue, ActivityKind, PositionEstimate, ZiplineTravelPolicy |
| `ZiplineWitness` | class (nested) | `FirstBot/LeashingNativeController.ZiplineWitness.cs:11` | Class; members: ObserveNativeZipline(). | S | DIAGNOSTIC | ActivityKind, LeashingNativeController, ZiplineWitnessCounts, GamePhase |
| `Actor` | class (nested) | `FirstBot/LeashingNativeController.cs:31` | Class (no public members found near declaration). | S | INDEPENDENT | PerfStages, SourceId, Estimate, PositionEstimate |

### FirstBot/Decision/

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `EntityKind` | enum | `FirstBot/Decision/Belief.cs:3` | Enum: Unknown, Self, Hero, Trooper, Structure, Neutral, AirSoul, GroundSoul .... | S | INDEPENDENT |  |
| `PlayerLife` | record struct | `FirstBot/Decision/Belief.cs:4` | Data: Player, Life, LifeKnown. | S | INDEPENDENT |  |
| `BeliefEntity` | record struct | `FirstBot/Decision/Belief.cs:5` | Data: Handle, Identity, Team, Kind, Position, Alive, Lane, Health .... | S | INDEPENDENT |  |
| `OwnState` | record struct | `FirstBot/Decision/Belief.cs:6` | Data: Health, MaximumHealth, Ammo, Reloading, Souls, Readiness. | S | INDEPENDENT |  |
| `Belief` | class | `FirstBot/Decision/Belief.cs:8` | Copies an admitted PolicyFrame into Estimate values behind an expiring Lease. | R | INDEPENDENT | Estimate, PolicyField, SourceId, PositionEstimate |
| `Lease` | struct (nested) | `FirstBot/Decision/Belief.cs:44` | Class; members: IsCurrent(), TryEntities(). | S | INDEPENDENT | Estimate, PolicyField, SourceId, PositionEstimate |
| `EstimateStatus` | enum | `FirstBot/Decision/Estimate.cs:3` | Enum: Unknown, Known, Estimated, Unavailable, Deferred. | S | INDEPENDENT |  |
| `SourceId` | enum | `FirstBot/Decision/Estimate.cs:4` | Enum: None, Admission, OwnNative, PublicMap, NativeRouteSample, DeveloperPrior, LastSeen, PublicEvent .... | S | INDEPENDENT |  |
| `Estimate` | record struct | `FirstBot/Decision/Estimate.cs:5` | Value with status, source, age and spread; unknown stays unknown. | R | INDEPENDENT |  |
| `PositionEstimate` | record struct | `FirstBot/Decision/Estimate.cs:28` | 3D point with status, source, age and precision. | R | INDEPENDENT |  |
| `LifeWitness` | enum | `FirstBot/Decision/Memory.cs:2` | Enum: None, AdmittedSighting, SeenDeath, PublicDeath, AdmittedRespawn. | S | DIAGNOSTIC |  |
| `EnemyMemory` | record struct | `FirstBot/Decision/Memory.cs:3` | Data: Identity, Pawn, LastPosition, LastHealth, LastSeen, AliveKnown, PersistentNetWorth, PositionAt .... | S | INDEPENDENT |  |
| `Memory` | class | `FirstBot/Decision/Memory.cs:5` | Explicit admitted witness only. No native getters, inferred death, account ID or handle-index repair. | C | INDEPENDENT | Estimate, PlayerLife, PositionEstimate, EstimateStatus |

### FirstBot/Decision/Activities/

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `AbilityObservationCapture` | class | `FirstBot/Decision/Activities/AbilityObservationCapture.cs:8` | Copies the existing current-frame admitted target; no native target lookup or new sensing. Unknown current admission must not become a cast request. | C | INDEPENDENT | AbilityCastObservation, LeashTarget, PositionEstimate |
| `Channel` | enum | `FirstBot/Decision/Activities/ActivityRunner.cs:4` | Enum: None, Move, Look, Fire, Melee, Ability, Buy. | S | INDEPENDENT |  |
| `OutcomeKind` | enum | `FirstBot/Decision/Activities/ActivityRunner.cs:5` | Enum: Running, Deferred, Completed, Abandoned, Invalidated, Failed, Interrupted, Unsupported. | S | INDEPENDENT |  |
| `ExitReason` | enum | `FirstBot/Decision/Activities/ActivityRunner.cs:6` | Enum: BetterOption, Completed, MechanicalInvalidity, Failed, Unsupported, OwnershipLost, Abandoned, Interrupted. | S | INDEPENDENT |  |
| `ActivityOutcome` | record struct | `FirstBot/Decision/Activities/ActivityRunner.cs:7` | Data: Kind, Cause. | S | INDEPENDENT |  |
| `ActivityCall` | enum | `FirstBot/Decision/Activities/ActivityRunner.cs:8` | Enum: Enter, Tick, Viability, Exit. | S | INDEPENDENT |  |
| `ActivityException` | enum | `FirstBot/Decision/Activities/ActivityRunner.cs:9` | Enum: InvalidOperation, Argument, NullReference, Overflow, Other. | S | INDEPENDENT |  |
| `ActivityFault` | record struct | `FirstBot/Decision/Activities/ActivityRunner.cs:10` | Data: Actor, Tick, Epoch, Kind, Call, Exception. | S | INDEPENDENT |  |
| `IActivityFaultSink` | interface | `FirstBot/Decision/Activities/ActivityRunner.cs:11` | Interface (members in body). | S | INDEPENDENT | OptionKey, ActivityKind, Estimate |
| `BusyModel` | enum | `FirstBot/Decision/Activities/ActivityRunner.cs:12` | Enum: SharedWeaponGroupDeveloperDefault. | S | INDEPENDENT |  |
| `ActivityContext` | record struct | `FirstBot/Decision/Activities/ActivityRunner.cs:13` | Data: Actor, Tick, Time, Epoch, Option, Granted, BusyPolicy. | S | INDEPENDENT |  |
| `IActivity` | interface | `FirstBot/Decision/Activities/ActivityRunner.cs:14` | Activity contract: Enter, Tick, Viability, Exit. | R | INDEPENDENT | OptionKey, ActivityKind, Estimate |
| `ChannelClaims` | class | `FirstBot/Decision/Activities/ActivityRunner.cs:23` | Per-channel (move, look, fire, melee, ability, buy) ownership by activity epoch. | R | INDEPENDENT | OptionKey, ActivityKind, Estimate |
| `ActivityRunner` | class | `FirstBot/Decision/Activities/ActivityRunner.cs:50` | Runs one IActivity at a time with epochs and channel claims; isolates activity exceptions into faults. | R | INDEPENDENT | OptionKey, ActivityKind, Estimate |
| `CampTargetDelivery` | class | `FirstBot/Decision/Activities/CampTargetDelivery.cs:2` | Class; members: Apply(). | S | INDEPENDENT | LeashScene, LeashTarget, LeashTargetClass |
| `LeashHealthProfile` | record struct | `FirstBot/Decision/Activities/LeashActivityScoring.cs:6` | Developer score-scale hypotheses, not health eligibility thresholds or a rank model. | C | INDEPENDENT |  |
| `LeashActivityScoring` | class | `FirstBot/Decision/Activities/LeashActivityScoring.cs:20` | Scores the three leash options from position value, opportunity, health and threat terms. | R | INDEPENDENT | Estimate, SourceId, EstimateStatus, OptionKey |
| `LeashTargetProducer` | class | `FirstBot/Decision/Activities/LeashTargetProducer.cs:7` | Inputs are scoped belief facts from the actor's PolicyFrame, never the raw inventory. Wave support/rail membership is intentionally not combat-target eligibility. | C | INDEPENDENT | LeashTargetClass, EntityKind, Estimate, LeashExecutionRules |
| `LeashTargetClass` | enum | `FirstBot/Decision/Activities/LeashingActivities.cs:7` | Enum: None, Minion, Tower, Hero, Objective. | S | INDEPENDENT |  |
| `LeashTarget` | record struct | `FirstBot/Decision/Activities/LeashingActivities.cs:8` | Data: Handle, Class, Position, Health, AdmittedTick, InPrimaryRange, FriendlyTankProbability, Alive .... | S | INDEPENDENT |  |
| `TargetWeights` | record struct | `FirstBot/Decision/Activities/LeashingActivities.cs:9` | Data: Minion, Tower, Hero, LastHit, DistancePenalty. | S | INDEPENDENT |  |
| `LeashTargetChoice` | record struct | `FirstBot/Decision/Activities/LeashingActivities.cs:10` | Data: HasTarget, Target, Score, UsedPrior, Top1, Top2, Top3, RunnerUpTarget .... | S | INDEPENDENT |  |
| `LeashCommand` | record struct | `FirstBot/Decision/Activities/LeashingActivities.cs:11` | Per-frame activity output: actor, tick, epoch, stand, face, target, move/fire requests, hold. | R | INDEPENDENT |  |
| `LeashScene` | class | `FirstBot/Decision/Activities/LeashingActivities.cs:12` | What a leash activity sees: self, health, threat, admitted targets, chosen lane, tower and retreat points. | R | INDEPENDENT | ActivityKind, Estimate, SourceId, Channel |
| `TargetUtilityProfile` | record | `FirstBot/Decision/Activities/LeashingActivities.cs:28` | Data: Epsilon, HealthCurveScale, OtherOutcomeWeight, AggressionWeight, DamageWeight, RelativeTtkWeight. | S | INDEPENDENT |  |
| `LeashTargetSelection` | class | `FirstBot/Decision/Activities/LeashingActivities.cs:33` | Ranks admitted targets for an activity from persona weights and overrides. | R | INDEPENDENT | ActivityKind, Estimate, SourceId, Channel |
| `LeashExecutionPort` | class | `FirstBot/Decision/Activities/LeashingActivities.cs:88` | Per-actor activity backend: parameter state and the per-frame LeashCommand (stand, face, target, move, fire). | R | INDEPENDENT | ActivityKind, Estimate, SourceId, Channel |
| `LeashingActivity` | class | `FirstBot/Decision/Activities/LeashingActivities.cs:131` | Base of the three leash activities; delegates to LeashExecutionPort. | R | INDEPENDENT | ActivityKind, Estimate, SourceId, Channel |
| `LanePresence` | class | `FirstBot/Decision/Activities/LeashingActivities.cs:140` | Leash activity: stand behind the wave front on the lane. | R | INDEPENDENT | ActivityKind, Estimate, SourceId, Channel |
| `PressureStructure` | class | `FirstBot/Decision/Activities/LeashingActivities.cs:141` | Leash activity: approach and damage an enemy structure. | R | INDEPENDENT | ActivityKind, Estimate, SourceId, Channel |
| `RetreatHeal` | class | `FirstBot/Decision/Activities/LeashingActivities.cs:142` | Leash activity: retreat towards home to heal. | R | INDEPENDENT | ActivityKind, Estimate, SourceId, Channel |
| `LeashingScope` | class | `FirstBot/Decision/Activities/LeashingActivities.cs:143` | Declares which activity kinds the leash slice generates. | R | INDEPENDENT | ActivityKind, Estimate, SourceId, Channel |
| `PhaseActivityPlan` | record | `FirstBot/Decision/Activities/PhaseActivityPlan.cs:5` | Data: Option, Kind, Point, Focus, Fire, Score, Reason, CandidateId. | S | INDEPENDENT |  |
| `PhaseContentActivity` | class | `FirstBot/Decision/Activities/PhaseActivityPlan.cs:9` | Class; members: Choose(). | S | INDEPENDENT | ActivityKind, PhaseOption, PositionChoice, CandidateId |
| `PhasePlanDelivery` | class | `FirstBot/Decision/Activities/PhaseActivityPlan.cs:11` | Class; members: Choose(). | S | INDEPENDENT | ActivityKind, PhaseOption, PositionChoice, CandidateId |
| `UtilityTargetDelivery` | class | `FirstBot/Decision/Activities/UtilityTargetDelivery.cs:4` | Consume the common decision; never re-score it or fall back to a native enemy. | C | INDEPENDENT | LeashTargetClass, ActivityKind, LeashTargetChoice, LeashScene |

### FirstBot/Decision/Assessments/

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `Combatant` | record struct | `FirstBot/Decision/Assessments/Fields.cs:3` | Data: Handle, Team, Position, Health, Dps, Range, Readiness, TargetSelfProbability. | S | INDEPENDENT |  |
| `FieldResult` | record struct | `FirstBot/Decision/Assessments/Fields.cs:4` | Data: ExpectedDamage, Safety, KnownThreats, UnknownThreats, KnownSupports, UnknownSupports. | S | INDEPENDENT |  |
| `Fields` | class | `FirstBot/Decision/Assessments/Fields.cs:7` | Threat field at a point from combatants (expected damage, unknown threats, relative TTK). | R | INDEPENDENT | Estimate, SourceId, PositionEstimate |
| `AssessmentKey` | record struct | `FirstBot/Decision/Assessments/Fields.cs:57` | A tick alone is not an authority key. Each observer and admission/model revision has a separate cache. | C | INDEPENDENT |  |
| `AssessmentCache` | class | `FirstBot/Decision/Assessments/Fields.cs:58` | Per-tick cache of field assessments. | R | INDEPENDENT | Estimate, SourceId, PositionEstimate |

### FirstBot/Decision/Fixtures/

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `LeashMovementExecutor` | enum | `FirstBot/Decision/Fixtures/LeashingFixture.cs:4` | Executor choice: Ours, Valve, Delegation. | R | INFRASTRUCTURE |  |
| `LeashingSeat` | record struct | `FirstBot/Decision/Fixtures/LeashingFixture.cs:6` | One fixture seat: team, lane, ordinal, persona, birth point. | R | INFRASTRUCTURE |  |
| `LeashingFixture` | class | `FirstBot/Decision/Fixtures/LeashingFixture.cs:23` | Seat sets, persona resolution and executor resolution for the leash fixture. | R | INFRASTRUCTURE | LaneGeometry |

### FirstBot/Decision/Motor/

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `MotorProfile` | record | `FirstBot/Decision/Motor/CoupledMotor.cs:4` | Data: Name, Authority, ReactionSeconds, BallisticSeconds, OvershootFraction, SettleSeconds. | S | INDEPENDENT |  |
| `MotorFrame` | record struct | `FirstBot/Decision/Motor/CoupledMotor.cs:15` | Data: Actor, Focus, Tick, Now, Delta, Position, Eye, NativePitch .... | S | INDEPENDENT |  |
| `MotorOutput` | record struct | `FirstBot/Decision/Motor/CoupledMotor.cs:17` | Data: Forward, Left, Pitch, Yaw, ReactionReady, AimAligned, Phase. | S | INDEPENDENT |  |
| `CoupledMotor` | class | `FirstBot/Decision/Motor/CoupledMotor.cs:18` | Our aim motor: reaction delay, ballistic turn, settle, tracking lag and aim error; outputs view and readiness. | R | INDEPENDENT | PositionEstimate |
| `FireDenial` | enum | `FirstBot/Decision/Motor/CoupledMotor.cs:66` | Enum (values on following lines). | S | INDEPENDENT |  |
| `FiringLease` | record struct | `FirstBot/Decision/Motor/CoupledMotor.cs:71` | Data: Observer, Target, Tick, Origin, Endpoint, Admitted, ClearLOS, NativeReady .... | S | INDEPENDENT |  |
| `DirectionalMove` | record struct | `FirstBot/Decision/Motor/DirectionalInput.cs:3` | Data: Forward, Left, Buttons. | S | INDEPENDENT |  |
| `DirectionalInput` | class | `FirstBot/Decision/Motor/DirectionalInput.cs:5` | Encodes move axes into direction button bits. | R | INDEPENDENT |  |
| `DelegationMode` | enum | `FirstBot/Decision/Motor/GoalDelegationAdapter.cs:4` | Enum: Released, Travel, Hold. | S | DELEGATED |  |
| `DelegationAction` | enum | `FirstBot/Decision/Motor/GoalDelegationAdapter.cs:5` | Enum: None, MoveTo, Stop, IdleSchedule. | S | DELEGATED |  |
| `DelegationReason` | enum | `FirstBot/Decision/Motor/GoalDelegationAdapter.cs:6` | Enum: None, FirstGoal, OwnerChanged, GoalChanged, Resume, Arrived, HoldRequested, HoldPolicyChanged .... | S | DELEGATED |  |
| `DelegationNativeReceipt` | record struct | `FirstBot/Decision/Motor/GoalDelegationAdapter.cs:7` | Data: Known, ForcedGo, TaskIndex, WorldGoal, Velocity, VelocityKnown, FreeMovement. | S | DIAGNOSTIC |  |
| `DelegationOrder` | record struct | `FirstBot/Decision/Motor/GoalDelegationAdapter.cs:8` | Data: Action, Reason, Mode, Goal, Tolerance, HoldSeconds. | S | DELEGATED |  |
| `GoalDelegationProfile` | record struct | `FirstBot/Decision/Motor/GoalDelegationAdapter.cs:18` | Mechanical request priors, NOT recovered native scheduler thresholds: | C | DELEGATED |  |
| `GoalDelegationAdapter` | class | `FirstBot/Decision/Motor/GoalDelegationAdapter.cs:35` | Movement request policy over Valve's MoveTo: legs, arrival, stall retry, reassert limits, hold experiment, goal snap. | R | DELEGATED | PositionEstimate, SourceId |
| `NativeAimChannels` | class | `FirstBot/Decision/Motor/NativeAimChannels.cs:3` | Guard predicate for native-aim ConVar state. | R | INFRASTRUCTURE |  |
| `MoveOrderReason` | enum | `FirstBot/Decision/Motor/NativeMovementOrder.cs:4` | Enum: None, Goal, Stall. | S | INDEPENDENT |  |
| `NativeMovementOrder` | struct | `FirstBot/Decision/Motor/NativeMovementOrder.cs:6` | Debounced MoveTo request state for the ours and valve executors. | R | DELEGATED | PointRangeAssessment, MotorOutput |
| `LeashExecutionRules` | class | `FirstBot/Decision/Motor/NativeMovementOrder.cs:31` | Small execution rules: AI-off check, look point. | R | INDEPENDENT | PointRangeAssessment, MotorOutput |
| `ValveAimProfile` | record | `FirstBot/Decision/Motor/ValveAimMotor.cs:23` | Option B aim and fire (N5_B_AIM, default OFF). Re-implemented from n8's written description of Valve's 6882 bot aim (research doc 2026.11.28-02.50, mail 02:52). | C | INDEPENDENT |  |
| `ValveAimFrame` | record struct | `FirstBot/Decision/Motor/ValveAimMotor.cs:35` | Target: the admitted target's origin and eye height (eye height 0 = use the origin, as for a point target). | C | INDEPENDENT |  |
| `ValveAimOutput` | record struct | `FirstBot/Decision/Motor/ValveAimMotor.cs:39` | ErrorDegrees = the per-shot offset applied; ViewErrorDegrees = the 3-D angle between the OBSERVED native view and the true aim point (NaN without a target). | C | INDEPENDENT |  |
| `ReloadFrame` | record struct | `FirstBot/Decision/Motor/ValveAimMotor.cs:40` | Data: Clip, Capacity, Reloading, HasEnemy, EnemyDistance, EnemyGoneSeconds, SinceLastShot. | S | INDEPENDENT |  |
| `ValveAimMotor` | class | `FirstBot/Decision/Motor/ValveAimMotor.cs:41` | Valve-style aim and fire re-implemented from a written decode (N5_B_AIM, AI-off path only). | R | REPLICATED | PositionEstimate |

### FirstBot/Decision/Parameters/

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `ParamKind` | enum | `FirstBot/Decision/Parameters/ParameterState.cs:2` | Enum: Stateless, Budget, Elapsed. | S | INDEPENDENT |  |
| `ParamTiming` | enum | `FirstBot/Decision/Parameters/ParameterState.cs:3` | Enum: FrozenAtEnter, Live. | S | INDEPENDENT |  |
| `ParamUnit` | enum | `FirstBot/Decision/Parameters/ParameterState.cs:4` | Enum: Scalar, WorldUnits, HealthDamage, Seconds. | S | INDEPENDENT |  |
| `ParameterSpec` | record struct | `FirstBot/Decision/Parameters/ParameterState.cs:5` | Data: Id, Kind, Timing, Unit, OverrunCostPerUnit. | S | INDEPENDENT |  |
| `LeashParameterId` | enum | `FirstBot/Decision/Parameters/ParameterState.cs:6` | Enum: Standoff, StepForwardDepth, Aggression, DamageBudget. | S | INDEPENDENT |  |
| `LeashParameterSpecs` | class | `FirstBot/Decision/Parameters/ParameterState.cs:7` | Specs of the leash parameters. | R | INDEPENDENT | Estimate, SourceId, EstimateStatus, Seconds |
| `ParameterInputs` | record struct | `FirstBot/Decision/Parameters/ParameterState.cs:14` | Data: Threat, Readiness, Value. | S | INDEPENDENT |  |
| `IParameterModel` | interface | `FirstBot/Decision/Parameters/ParameterState.cs:15` | Interface (members in body). | S | INDEPENDENT | Estimate, SourceId, EstimateStatus, Seconds |
| `LinearParameterModel` | record struct | `FirstBot/Decision/Parameters/ParameterState.cs:21` | One pure model serves both L3 option preview and L5 execution; preview consumes no state/events. | C | INDEPENDENT |  |
| `ParameterSeed` | record struct | `FirstBot/Decision/Parameters/ParameterState.cs:37` | Data: Spec, Value. | S | INDEPENDENT |  |
| `ParameterReading` | record struct | `FirstBot/Decision/Parameters/ParameterState.cs:38` | Data: Spec, Value, Spent, OverrunCost, Elapsed, Exhausted, SuggestRethink, ConfirmedSpendLowerBound .... | S | INDEPENDENT |  |
| `DamageAttribution` | enum | `FirstBot/Decision/Parameters/ParameterState.cs:39` | Enum: Unattributed, Ambiguous, UniqueCompatible. | S | INDEPENDENT |  |
| `AppliedDamageReceipt` | record struct | `FirstBot/Decision/Parameters/ParameterState.cs:41` | ReceiptId deduplicates the applied-event stream. Epoch alone is NEVER an attribution witness. | C | DIAGNOSTIC |  |
| `ReceiptStatus` | enum | `FirstBot/Decision/Parameters/ParameterState.cs:42` | Enum: Accepted, Duplicate, WrongEpochOrVictim, Ambiguous, InvalidDamage, CapacityExhausted. | S | DIAGNOSTIC |  |
| `ParameterState` | class | `FirstBot/Decision/Parameters/ParameterState.cs:43` | Per-epoch activity parameters (standoff, aggression, damage budget) and applied-damage receipts. | R | INDEPENDENT | Estimate, SourceId, EstimateStatus, Seconds |
| `Cell` | struct (nested) | `FirstBot/Decision/Parameters/ParameterState.cs:45` | Class; members: Enter(), UpdateLive(), Consume(), TryRead(). | S | INDEPENDENT | Estimate, SourceId, EstimateStatus, Seconds |

### FirstBot/Decision/Positioning/

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `GoalCommitment` | class | `FirstBot/Decision/Positioning/GoalCommitment.cs:3` | Commitment cost of abandoning the current goal. | R | INDEPENDENT | PositionEstimate |
| `HotStoveProfile` | record | `FirstBot/Decision/Positioning/HotStove.cs:4` | Data: WindowSeconds, TriggerFraction, ReleaseFraction, CalmSeconds, MinimumHoldSeconds, Radius, Falloff, EscapeStep .... | S | INDEPENDENT |  |
| `HotStoveView` | record struct | `FirstBot/Decision/Positioning/HotStove.cs:14` | Data: Active, Zone, DamageFractionPerSecond, TriggerAt, LastDamageAt, Overflow. | S | INDEPENDENT |  |
| `HotStoveState` | class | `FirstBot/Decision/Positioning/HotStove.cs:16` | Rolling applied-damage window that triggers and releases the hot-stove response. | R | INDEPENDENT |  |
| `HotStoveCost` | class | `FirstBot/Decision/Positioning/HotStove.cs:59` | Position cost near the hot zone. | R | INDEPENDENT |  |
| `PositionNetProfile` | record | `FirstBot/Decision/Positioning/PositionNetValue.cs:4` | Data: HorizonSeconds, DamageScoreWeight, MoveSpeed, RecoveryHpPerSecond, RecoveryOpportunityFraction, UnknownIncomingPerThreat, HoldGraceSeconds, HoldRampSeconds .... | S | INDEPENDENT |  |
| `PositionShot` | record struct | `FirstBot/Decision/Positioning/PositionNetValue.cs:14` | Data: Handle, Position, Health, VisibleCurrent. | S | INDEPENDENT |  |
| `PositionNetTerms` | record struct | `FirstBot/Decision/Positioning/PositionNetValue.cs:15` | Data: Outgoing, Incoming, TravelSeconds, RetreatSeconds, RecoverySeconds, RecoveryOpportunity, NetDamage, Score .... | S | INDEPENDENT |  |
| `PositionNetValue` | class | `FirstBot/Decision/Positioning/PositionNetValue.cs:16` | Net damage value of a candidate position (shots available minus expected damage). | R | INDEPENDENT | Estimate, PositionEstimate, PositionChoice, PositionScore |
| `HoldPositionTerms` | record struct | `FirstBot/Decision/Positioning/PositionNetValue.cs:41` | Data: Age, DurationCost, RevisitCost, Total. | S | INDEPENDENT |  |
| `HoldPositionHistory` | class | `FirstBot/Decision/Positioning/PositionNetValue.cs:43` | Physical pose, not a repeated goal/IDLE request, defines a stationary episode. | C | INDEPENDENT | Estimate, PositionEstimate, PositionChoice, PositionScore |
| `PositionWinnerMargin` | record struct | `FirstBot/Decision/Positioning/PositionNetValue.cs:69` | Data: WinnerScore, RunnerUp, Margin, BestRaw, BestRawScore. | S | INDEPENDENT |  |
| `PositionMargins` | class | `FirstBot/Decision/Positioning/PositionNetValue.cs:70` | Class; members: Summarize(). | S | INDEPENDENT | Estimate, PositionEstimate, PositionChoice, PositionScore |
| `UnknownContributionPrior` | record struct | `FirstBot/Decision/Positioning/PositionalScorer.cs:7` | Per missing admitted contributor: damage-over-the-field-horizon for threat, support units for safety. | C | INDEPENDENT |  |
| `PositionWeights` | record struct | `FirstBot/Decision/Positioning/PositionalScorer.cs:11` | Data: Threat, Safety, Travel, SafetyFloor, Hysteresis. | S | INDEPENDENT |  |
| `PositionCandidate` | record struct | `FirstBot/Decision/Positioning/PositionalScorer.cs:12` | Data: Id, Point, NativeSnapConfirmed, Fields, Attractor, Travel, RetiredByUtility. | S | INDEPENDENT |  |
| `PositionReason` | enum | `FirstBot/Decision/Positioning/PositionalScorer.cs:14` | Enum: Scored, SnapUnready, UnknownField, UnknownAttractorOrTravel, InvalidConfiguration, MechanicallyUnavailable, RetiredUtilityGoal, StructureUnsafe. | S | INDEPENDENT |  |
| `PositionScore` | record struct | `FirstBot/Decision/Positioning/PositionalScorer.cs:15` | Data: Id, Score, DamageTerm, SafetyTerm, AttractorTerm, TravelTerm, UsedPrior, Reason. | S | INDEPENDENT |  |
| `PositionChoice` | record struct | `FirstBot/Decision/Positioning/PositionalScorer.cs:16` | Data: HasChoice, Id, Point, Score, KeptIncumbent, Status, Degraded, HoldOnly .... | S | INDEPENDENT |  |
| `PositionAttractors` | class | `FirstBot/Decision/Positioning/PositionalScorer.cs:17` | Lane reference points: behind the front, behind the own guardian, lane candidate proposals. | R | INDEPENDENT | Estimate, PositionEstimate, EstimateStatus, Fields |
| `PositionalScorer` | class | `FirstBot/Decision/Positioning/PositionalScorer.cs:61` | Chooses a position among candidates from attraction, threat, safety and travel terms. | R | INDEPENDENT | Estimate, PositionEstimate, EstimateStatus, Fields |
| `StructureDangerProfile` | record | `FirstBot/Decision/Positioning/StructureDanger.cs:5` | L5 developer priors in score units/native distance units; never candidate eligibility. | C | INDEPENDENT |  |
| `StructureHazard` | record struct | `FirstBot/Decision/Positioning/StructureDanger.cs:19` | Data: Handle, Position, Walker, Tanked, Windup, GuardianRange. | S | INDEPENDENT |  |
| `StructureDangerTerms` | record struct | `FirstBot/Decision/Positioning/StructureDanger.cs:20` | Data: Guardian, GuardianMargin, Stomp, HullMargin, PositionMargin, EscapeLatency. | S | INDEPENDENT |  |
| `StructureDanger` | class | `FirstBot/Decision/Positioning/StructureDanger.cs:26` | Structure danger terms for a position (range, incoming, wind-up). | R | INDEPENDENT |  |

### FirstBot/Decision/Scheduling/

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `DirtyReason` | enum | `FirstBot/Decision/Scheduling/WorkScheduler.cs:3` | Enum: None, Scheduled, Admission, Damage, TargetChanged, Outcome, Viability. | S | INDEPENDENT |  |
| `WorkItem` | record struct | `FirstBot/Decision/Scheduling/WorkScheduler.cs:4` | Data: Actor, Reasons, RequestedTick, Sequence. | S | INDEPENDENT |  |
| `WorkScheduler` | class | `FirstBot/Decision/Scheduling/WorkScheduler.cs:6` | Bounded round-robin of dirty actors; at most one run per tick. | R | INFRASTRUCTURE |  |
| `Slot` | struct (nested) | `FirstBot/Decision/Scheduling/WorkScheduler.cs:8` | Class; members: MarkDirty(), TryRun(), Remove(). | S | INDEPENDENT |  |

### FirstBot/Decision/Selection/

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `ActivityKind` | enum | `FirstBot/Decision/Selection/UtilitySelector.cs:2` | Enum: LanePresence, FarmCamp, CatchWave, TakeRune, RetreatHeal, FightHero, PressureStructure, DefendStructure .... | S | INDEPENDENT |  |
| `UncertainPolicy` | enum | `FirstBot/Decision/Selection/UtilitySelector.cs:3` | Enum: Pessimistic, Neutral, Optimistic. | S | INDEPENDENT |  |
| `OptionKey` | record struct | `FirstBot/Decision/Selection/UtilitySelector.cs:4` | Data: Kind, Target, Goal. | S | INDEPENDENT |  |
| `Consideration` | record struct | `FirstBot/Decision/Selection/UtilitySelector.cs:5` | Data: Value, Weight, Epsilon, Policy, PessimisticPrior, NeutralPrior, OptimisticPrior. | S | INDEPENDENT |  |
| `PhysicalCost` | record struct | `FirstBot/Decision/Selection/UtilitySelector.cs:6` | Data: Value, Weight, Policy, PessimisticPrior, NeutralPrior, OptimisticPrior. | S | DIAGNOSTIC |  |
| `UnscoredReason` | enum | `FirstBot/Decision/Selection/UtilitySelector.cs:7` | Enum: None, MissingInputOrPrior, WorkDeferred, MechanicallyUnavailable, InvalidKind. | S | INDEPENDENT |  |
| `ScoredOption` | record struct | `FirstBot/Decision/Selection/UtilitySelector.cs:8` | Data: Key, Score, Reason. | S | INDEPENDENT |  |
| `OptionAssessment` | record struct | `FirstBot/Decision/Selection/UtilitySelector.cs:9` | Data: Key, Scored, Reason, KindBest, CrossKindTie. | S | INDEPENDENT |  |
| `SelectionResult` | record struct | `FirstBot/Decision/Selection/UtilitySelector.cs:10` | Data: HasChoice, Key, Score, EstimatedScore, Degraded, KindTieCount, ScoreKnown. | S | INDEPENDENT |  |
| `SwitchingPrior` | record struct | `FirstBot/Decision/Selection/UtilitySelector.cs:11` | Data: Policy, Pessimistic, Neutral, Optimistic. | S | INDEPENDENT |  |
| `SwitchingResolution` | record struct | `FirstBot/Decision/Selection/UtilitySelector.cs:16` | Data: Cost, UsedPrior, Policy. | S | INDEPENDENT |  |
| `UtilityTermKind` | enum | `FirstBot/Decision/Selection/UtilitySelector.cs:17` | Enum: Bias, Desirability, Cost, Switching. | S | INDEPENDENT |  |
| `UtilityTerm` | record struct | `FirstBot/Decision/Selection/UtilitySelector.cs:18` | Data: Kind, Slot, Contribution, UsedPrior. | S | INDEPENDENT |  |
| `UtilityScoring` | class | `FirstBot/Decision/Selection/UtilitySelector.cs:19` | Log-utility scoring of considerations and costs with declared priors for unknown inputs. | R | INDEPENDENT | Estimate, EstimateStatus, LanePresence, SourceId |
| `UtilitySelector` | class | `FirstBot/Decision/Selection/UtilitySelector.cs:63` | Selects the best scored option with incumbent and tie handling. | R | INDEPENDENT | Estimate, EstimateStatus, LanePresence, SourceId |

### FirstBot/Decision/Trace/

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `TraceRowType` | enum | `FirstBot/Decision/Trace/DecisionTrace.cs:5` | Enum: Context, Begin, Candidate, End, Shot, Damage, Death, Fault .... | S | DIAGNOSTIC |  |
| `TraceHeader` | record struct | `FirstBot/Decision/Trace/DecisionTrace.cs:6` | Data: Type, Decision, Belief, Tick, Actor, Controller, Life, ActionEpoch. | S | DIAGNOSTIC |  |
| `DecisionRowCodec` | class | `FirstBot/Decision/Trace/DecisionTrace.cs:9` | Encodes trace headers and feature rows. | R | DIAGNOSTIC | Belief |
| `TraceBuffer` | class | `FirstBot/Decision/Trace/DecisionTrace.cs:31` | Fixed-size row buffer for the decision trace. | R | DIAGNOSTIC | Belief |
| `DecisionTracePacket` | record struct | `FirstBot/Decision/Trace/DecisionTrace.cs:41` | Data: Buffer. | S | DIAGNOSTIC |  |
| `ITraceBatchSink` | interface | `FirstBot/Decision/Trace/DecisionTrace.cs:50` | sink consumes ownership even on rejection | C | DIAGNOSTIC | Belief |
| `TraceLoss` | enum | `FirstBot/Decision/Trace/DecisionTrace.cs:51` | Enum: RowCap, PoolEmpty, QueueRejected, SinkFault. | S | DIAGNOSTIC |  |
| `TraceCounters` | record struct | `FirstBot/Decision/Trace/DecisionTrace.cs:52` | Data: Attempted, Queued, RowCap, PoolEmpty, QueueRejected, SinkFault. | S | DIAGNOSTIC |  |
| `DecisionTraceWriter` | class | `FirstBot/Decision/Trace/DecisionTrace.cs:53` | Buffers binary decision-trace rows and flushes them to a sink. | R | DIAGNOSTIC | Belief |

### FirstBot/Decision/Travel/

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `TravelNode` | record struct | `FirstBot/Decision/Travel/TravelCatalogue.cs:4` | Data: Id, Key, Kind, Origin, Source. | S | INDEPENDENT |  |
| `TravelCatalogue` | record | `FirstBot/Decision/Travel/TravelCatalogue.cs:5` | Map travel nodes (from config/travel-reference-inputs.json) extended with lane points. | R | INDEPENDENT |  |
| `EdgeFailure` | enum | `FirstBot/Decision/Travel/TravelGraph.cs:3` | Enum: NativeFailed, InvalidLength, InvalidEndpoint, StartMismatch, EndMismatch. | S | INDEPENDENT |  |
| `LegStatus` | enum | `FirstBot/Decision/Travel/TravelGraph.cs:4` | Enum: Deferred, Complete, Failed. | S | INDEPENDENT |  |
| `LegSample` | record struct | `FirstBot/Decision/Travel/TravelGraph.cs:5` | Data: Status, Length, Start, End. | S | INDEPENDENT |  |
| `ILegSampler` | interface | `FirstBot/Decision/Travel/TravelGraph.cs:6` | Interface (members in body). | S | DIAGNOSTIC | Estimate, SourceId, TravelNode, PositionEstimate |
| `TravelEdge` | record struct | `FirstBot/Decision/Travel/TravelGraph.cs:7` | Data: From, To, Length, SampleTime. | S | INDEPENDENT |  |
| `TravelGraph` | class | `FirstBot/Decision/Travel/TravelGraph.cs:9` | Directed native samples are estimates. Missing edges never imply unreachable. | C | INDEPENDENT | Estimate, SourceId, TravelNode, PositionEstimate |

### FirstBot/Model/

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `HeroConserveFixture` | record | `FirstBot/Model/AbilityConservation.cs:2` | Data: HeroId, Label, CampConserveSlots, ProbeCastSlots. | S | INFRASTRUCTURE |  |
| `AbilityConservation` | class | `FirstBot/Model/AbilityConservation.cs:3` | Class; members: ForHero(), Allows(). | S | INDEPENDENT |  |
| `ActorCompositionBudget` | class | `FirstBot/Model/ActorCompositionBudget.cs:3` | Developer default: a slow actor defers subsequent composition by at most one native tick. | C | INDEPENDENT |  |
| `NativeRailChord` | record | `FirstBot/Model/ActorGroundReference.cs:4` | Data: Start, End. | S | INDEPENDENT |  |
| `GroundLevelAnchor` | record | `FirstBot/Model/ActorGroundReference.cs:5` | Data: Position, Source. | S | INDEPENDENT |  |
| `ActorGroundLane` | record | `FirstBot/Model/ActorGroundReference.cs:6` | Data: Chords, Levels, Anchors, Guardians, ClusterAnchors. | S | INDEPENDENT |  |
| `ActorGroundReference` | class | `FirstBot/Model/ActorGroundReference.cs:7` | Class; members: V2(), ActorOnlyV1(), Guardian(), ActorProjection(), RailDistance(). | S | INDEPENDENT | LaneProjection, LaneGeometry |
| `AimedInput` | record struct | `FirstBot/Model/Aim.cs:3` | Data: Pitch, Yaw, Forward, Left. | S | INDEPENDENT |  |
| `Aim` | class | `FirstBot/Model/Aim.cs:4` | Class; members: At(). | S | INDEPENDENT |  |
| `AimAdmissionResult` | record | `FirstBot/Model/AimAdmission.cs:3` | Data: Allowed, Reason, ObservedPoint. | S | INDEPENDENT |  |
| `AimAdmission` | class | `FirstBot/Model/AimAdmission.cs:4` | Class; members: Evaluate(). | S | INDEPENDENT | PolicyFrame |
| `AimGeometry` | class | `FirstBot/Model/AimGeometry.cs:4` | Producer-only body transform. Source angles: X=pitch (positive down), Y=yaw, Z=roll. | C | INDEPENDENT | Visibility |
| `SightHit` | enum | `FirstBot/Model/AimGeometry.cs:27` | Enum: None, Target, Other. | S | INDEPENDENT |  |
| `SightRules` | class | `FirstBot/Model/AimGeometry.cs:28` | Class; members: Line(). | S | INDEPENDENT | Visibility |
| `BearingEnvelope` | record | `FirstBot/Model/BearingBuffer.cs:7` | Detached measurement only. No PolicyFrame/entity references, visibility memory or policy callbacks. | C | INDEPENDENT |  |
| `BearingEnvelopeConverter` | class | `FirstBot/Model/BearingBuffer.cs:8` | Class; members: Read(), Write(), Add(), Flush(), Rejected(). | S | INDEPENDENT |  |
| `BearingBuffer` | class | `FirstBot/Model/BearingBuffer.cs:20` | Class; members: Add(), Flush(), Rejected(), Summary(). | S | INDEPENDENT |  |
| `BuildStep` | record | `FirstBot/Model/Builds.cs:2` | Data: AbilityId, ItemName, Category, RequiredFlexSlots, ImbueTarget. | S | INDEPENDENT |  |
| `StaticBuild` | record | `FirstBot/Model/Builds.cs:3` | Data: Hero, HeroId, BuildId, Label, Source, SourceSHA256. | S | INDEPENDENT |  |
| `BuildProgress` | class | `FirstBot/Model/Builds.cs:5` | Class; members: DeferUnprovenStep(), SkipUnsupportedImbue(), ObservePurchase(). | S | INDEPENDENT |  |
| `CandidateIdentityIndex` | class | `FirstBot/Model/CandidateIdentityIndex.cs:4` | Raw candidate identities only; no observed field or policy admission is stored. Fixed engine index domain; serials remain part of the packed handle. | C | INDEPENDENT |  |
| `CommandOwnershipDecision` | record struct | `FirstBot/Model/CombatCommandOwnership.cs:2` | Data: Controls, ReleaseHeld, LogYield. | S | INFRASTRUCTURE |  |
| `CombatCommandOwnership` | class | `FirstBot/Model/CombatCommandOwnership.cs:3` | Class; members: Evaluate(), CanMove(), CanAttack(). | S | INFRASTRUCTURE |  |
| `CombatReach` | class | `FirstBot/Model/CombatCommandOwnership.cs:12` | Class; members: CanMove(), CanAttack(). | S | INDEPENDENT |  |
| `CostDistribution` | record | `FirstBot/Model/CostStatistics.cs:2` | Data: Count, Median, P95, Maximum. | S | DIAGNOSTIC |  |
| `CostStatistics` | class | `FirstBot/Model/CostStatistics.cs:3` | Class; members: Summarize(). | S | DIAGNOSTIC |  |
| `CurrentShotAdmission` | class | `FirstBot/Model/CurrentShotAdmission.cs:2` | Class; members: Own(). | S | INDEPENDENT | PolicyField, ObservedEntity, Fields |
| `EndingAttackAdmission` | class | `FirstBot/Model/EndingAttackAdmission.cs:5` | Current field-level perception check, shared by both aim bindings. Never reads an optional field without its capability, and never promises native cease-fire. | C | INDEPENDENT | Fields, PolicyField, EndingObjective, ObservedEntity |
| `EndingCandidateScope` | class | `FirstBot/Model/EndingCandidateScope.cs:7` | Apply the per-hero strategy unlock BEFORE native sensing spends its budget. Feature configuration alone never opens base or mid-boss candidates. | C | INDEPENDENT | PhaseGateDecision, GamePhase, PhaseOption |
| `EndingSightPriority` | class | `FirstBot/Model/EndingSightPriority.cs:4` | Public identity/position + owned remembered destruction only schedule ONE existing query. No LOS, health, damageability or native attack permission is produced here. | C | INDEPENDENT |  |
| `EnemyWaveGuard` | class | `FirstBot/Model/EnemyWaveGuard.cs:3` | n2 09.25.06: exact admitted grounded fronts; no replacement of the frozen diagnostic classifier. | C | INDEPENDENT |  |
| `Interval` | record | `FirstBot/Model/Engagement.cs:3` | Data: Minimum, Maximum. | S | INDEPENDENT |  |
| `ResourceComponent` | record | `FirstBot/Model/Engagement.cs:9` | Data: Name, Fraction, Source. | S | INDEPENDENT |  |
| `ReadinessInputs` | record | `FirstBot/Model/Engagement.cs:10` | Data: Components, Source. | S | INDEPENDENT |  |
| `FarmInputs` | record | `FirstBot/Model/Engagement.cs:11` | Data: NetWorth, Level, Items, BuildCoverage, Source. | S | INDEPENDENT |  |
| `HeroKnowledge` | record | `FirstBot/Model/Engagement.cs:12` | Data: HeroId, Farm, Resources. | S | INDEPENDENT |  |
| `HeroWeights` | record | `FirstBot/Model/Engagement.cs:13` | Data: HeroId, Label, Health, Ammo, Signatures, ActiveItems. | S | INDEPENDENT |  |
| `ArrivalEstimate` | record | `FirstBot/Model/Engagement.cs:15` | Data: Hero, RouteLength, Seconds, Source. | S | INDEPENDENT |  |
| `HeroStrength` | record | `FirstBot/Model/Engagement.cs:16` | Data: Handle, Team, HeroId, Readiness, Farm, Power, Arrival. | S | INDEPENDENT |  |
| `EngagementDecision` | record | `FirstBot/Model/Engagement.cs:18` | Data: Action, Reason, Ratio, Heroes, Sensing. | S | INDEPENDENT |  |
| `EngagementScore` | class | `FirstBot/Model/Engagement.cs:27` | Class; members: Readiness(), Evaluate(). | S | INDEPENDENT | Seconds, SensingStatus, Fraction, PolicyFrame |
| `ExactTickCache` | class | `FirstBot/Model/ExactTickCache.cs:3` | Producer facts only; crossing any simulation tick, including rewind, clears all values. | C | INDEPENDENT |  |
| `FixedRecordQueue` | class | `FirstBot/Model/FixedRecordQueue.cs:5` | Fixed storage: no ConcurrentQueue segment growth in a steady producer path. | C | INDEPENDENT |  |
| `FrontNode` | record | `FirstBot/Model/Front.cs:3` | Data: Lane, Trooper, Position, Progress, RiverProgress. | S | INDEPENDENT |  |
| `FrontSegment` | record | `FirstBot/Model/Front.cs:5` | Data: FromLane, ToLane, Start, End. | S | INDEPENDENT |  |
| `FrontFrame` | record | `FirstBot/Model/Front.cs:6` | Data: Team, Nodes, Segments. | S | INDEPENDENT |  |
| `ThreeLaneFront` | class | `FirstBot/Model/Front.cs:8` | Class; members: Build(), Area(), SimpleEnvelope(), Retreat(). | S | INDEPENDENT | LaneGeometry, TrooperObservation, LaneThresholds, ObservedEntity |
| `PublicGroundObstacle` | record | `FirstBot/Model/GroundAvoidance.cs:3` | Data: Handle, Position, Radius, RadiusSource. | S | INDEPENDENT |  |
| `GroundStuckRecovery` | class | `FirstBot/Model/GroundAvoidance.cs:4` | Class; members: Observe(), ReachedPin(), Side(), Clear(). | S | INDEPENDENT |  |
| `GroundHoldPolicy` | class | `FirstBot/Model/GroundHoldPolicy.cs:2` | Class; members: Valid(), NeedsImmediateFallback(). | S | INDEPENDENT |  |
| `LaneBranchEvidence` | class | `FirstBot/Model/LaneBranchEvidence.cs:5` | Payload construction is shared so synthetic serialization warms the actual rare-branch types. | C | DIAGNOSTIC | EnemyWaveGuard, RetreatPathDecision, WaveRetreatPolicy |
| `LaneWarmupReport` | record | `FirstBot/Model/LaneModelWarmup.cs:4` | Data: Branches, FirstFrameEqual. | S | DIAGNOSTIC |  |
| `LaneModelWarmup` | class | `FirstBot/Model/LaneModelWarmup.cs:6` | Initialization only: no native entities, issued perception leases, controller state or policy outputs. | C | INDEPENDENT | LaneBranchEvidence, LanePositioning, EnemyWaveGuard, ObservedEntity |
| `SyntheticIdentity` | record (nested) | `FirstBot/Model/LaneModelWarmup.cs:103` | Data: Handle, Category. | S | INDEPENDENT |  |
| `NativeLanes` | class | `FirstBot/Model/Lanes.cs:5` | Class; members: Identity(), LaneProjection(), Project(), ProjectXY(). | S | INDEPENDENT | WaveFrontDefinition, ActorGroundReference |
| `LaneProjection` | record struct | `FirstBot/Model/Lanes.cs:21` | Data: Progress, LateralDistance, Point. | S | INDEPENDENT |  |
| `LaneGeometry` | class | `FirstBot/Model/Lanes.cs:22` | Class; members: Project(), ProjectXY(), AtProgress(), FromStartTo(). | S | INDEPENDENT | WaveFrontDefinition, ActorGroundReference |
| `TrooperObservation` | record | `FirstBot/Model/Lanes.cs:133` | Data: Handle, Team, Lane, Position, Alive, Dormant. | S | INDEPENDENT |  |
| `WaveClassification` | record | `FirstBot/Model/Lanes.cs:134` | Data: Status, Reason, BotProgress. | S | INDEPENDENT |  |
| `LaneThresholds` | record | `FirstBot/Model/Lanes.cs:139` | Data: CorridorWidth, WithWaveTolerance. | S | INDEPENDENT |  |
| `WaveClassifier` | class | `FirstBot/Model/Lanes.cs:144` | Class; members: Classify(). | S | INDEPENDENT | WaveFrontDefinition, ActorGroundReference |
| `LaneStructure` | record | `FirstBot/Model/Laning.cs:3` | Data: Handle, Position, Range, Lane, Type, Role. | S | INDEPENDENT |  |
| `LanePositionPlan` | record | `FirstBot/Model/Laning.cs:5` | Data: Destination, Reason, FriendlyFront, EnemyFront. | S | INDEPENDENT |  |
| `LanePositioning` | class | `FirstBot/Model/Laning.cs:8` | Class; members: Plan(), Troops(), Envelope(), LaneEnvelope(). | S | INDEPENDENT | SensingStatus, TrooperObservation, WaveFrontDefinition, PolicyFrame |
| `LaneEnvelope` | class | `FirstBot/Model/Laning.cs:62` | Class; members: Safe(), Opportunity(), FarmSafe(), GroundRetreatStep(), GroundRejoinStep(). | S | INDEPENDENT | SensingStatus, TrooperObservation, WaveFrontDefinition, PolicyFrame |
| `RangeBoundExclusion` | record | `FirstBot/Model/Laning.cs:140` | Data: Structure, Point, Radius, Reason. | S | INDEPENDENT |  |
| `LaningGoalPolicy` | class | `FirstBot/Model/LaningGoalPolicy.cs:2` | Class; members: Allowed(), Replace(). | S | INDEPENDENT | EnemyWaveGuard, SupportFrontPolicy |
| `NativeCommandRow` | class | `FirstBot/Model/NativeCommandRow.cs:3` | Parameter123 version2. First4 legacy features retained. No floats store an entire64bit value. | C | INDEPENDENT |  |
| `NativePathBudget` | class | `FirstBot/Model/NativePathBudget.cs:5` | A deferred request is not a failed native query. Only native failures enter the run cache. | C | INDEPENDENT |  |
| `NativeTargetReceiptSampler` | class | `FirstBot/Model/NativeTargetReceiptSampler.cs:3` | Diagnostic transport only. Never gates native calls, target selection or control. | C | DIAGNOSTIC |  |
| `Signature` | record struct (nested) | `FirstBot/Model/NativeTargetReceiptSampler.cs:5` | Data: Life, Chosen, Before, After, Status. | S | DIAGNOSTIC |  |
| `Pending` | record struct (nested) | `FirstBot/Model/NativeTargetReceiptSampler.cs:6` | Data: Actor, Phase, Life, LastEmittedTick, Coalesced. | S | DIAGNOSTIC |  |
| `Summary` | record struct (nested) | `FirstBot/Model/NativeTargetReceiptSampler.cs:7` | Data: Attempts, Emitted, Coalesced, CapacityResets, PeriodTicks, MaximumKeys, PendingCounts. | S | DIAGNOSTIC |  |
| `State` | record struct (nested) | `FirstBot/Model/NativeTargetReceiptSampler.cs:8` | Data: Signature, Tick, Skipped. | S | DIAGNOSTIC |  |
| `OrderedCandidateBatch` | class | `FirstBot/Model/OrderedCandidateBatch.cs:3` | Preserves legacy query-category priority, source order within each category and packed-handle deduplication. | C | INDEPENDENT |  |
| `Visibility` | enum | `FirstBot/Model/Perception.cs:5` | Enum: Unknown, Visible, Hidden. | S | INDEPENDENT |  |
| `HeroHealthSample` | record | `FirstBot/Model/Perception.cs:8` | Read-time identity is established; the native producer exposes no sample-age or sample-life marker. Its intended 0.1s refresh is not an age guarantee. | C | INDEPENDENT |  |
| `EndingObjectiveObservation` | record | `FirstBot/Model/Perception.cs:13` | Data: Phase, AliveState, Damageable, Transitioning, OwnPitEligible, MidBossDamageWindow. | S | INDEPENDENT |  |
| `RuneAvailability` | record | `FirstBot/Model/Perception.cs:20` | Data: Active, Interactive. | S | INDEPENDENT |  |
| `ObservedEntity` | record | `FirstBot/Model/Perception.cs:21` | Data record (members in body). | S | INDEPENDENT |  |
| `SoulPolicyFacts` | record | `FirstBot/Model/Perception.cs:94` | Data: OnGround, OriginTeam, OriginLane, OriginEvidence. | S | INDEPENDENT |  |
| `VisibilityEvidence` | record | `FirstBot/Model/Perception.cs:101` | Data: State, ObservedAt, Source, Fields, Observer, SelfLineOfFire, Range, Fov. | S | DIAGNOSTIC |  |
| `DiagnosticFrame` | record | `FirstBot/Model/Perception.cs:102` | Data: Time, Entities. | S | DIAGNOSTIC |  |
| `SensingStatus` | enum | `FirstBot/Model/Perception.cs:105` | Observer/configuration readiness only. Target-dependent trace work is diagnostic, never a frame flag. | C | INDEPENDENT |  |
| `ObserverSensing` | class | `FirstBot/Model/Perception.cs:106` | Class; members: Evaluate(), PolicyFrame(), SensingAt(), PerceptionDiagnostics(), Project(). | S | INDEPENDENT | PolicyField, Fields, AttackKind, PolicyFields |
| `PolicyFrame` | record | `FirstBot/Model/Perception.cs:119` | Data: Time, Self, AdmittedEntities. | S | INDEPENDENT |  |
| `PerceptionDiagnostics` | record | `FirstBot/Model/Perception.cs:126` | Diagnostic-only raw aggregates. Never attach to a PolicyFrame or a belief. | C | DIAGNOSTIC |  |
| `PerceptionBoundary` | class | `FirstBot/Model/Perception.cs:128` | Class; members: Project(), Diagnose(). | S | INDEPENDENT | PolicyField, Fields, AttackKind, PolicyFields |
| `PolicyFieldRead` | record | `FirstBot/Model/PerceptionAudit.cs:5` | Data: Handle, Field, Source, Count, Allowed. | S | DIAGNOSTIC |  |
| `PerceptionAuditRow` | record | `FirstBot/Model/PerceptionAudit.cs:6` | Data: Id, Time, Actor, Consumer, Admitted, Used, Rejected, Sources .... | S | DIAGNOSTIC |  |
| `PerceptionAudit` | class | `FirstBot/Model/PerceptionAudit.cs:7` | Class; members: Issue(), Use(), Drain(), CompleteBeforeTick(). | S | DIAGNOSTIC | PolicyFrame, AuditId, Fields, PerceptionDiagnostics |
| `Lease` | record (nested) | `FirstBot/Model/PerceptionAudit.cs:9` | Data: Frame, Consumer, Used, Rejected, Handle, Field. | S | DIAGNOSTIC |  |
| `PeriodicWorkSchedule` | class | `FirstBot/Model/PeriodicWorkSchedule.cs:3` | Developer phases distribute existing polling cadences; no actor facts are carried between captures. | C | INDEPENDENT |  |
| `GuardianDeath` | record | `FirstBot/Model/Phases.cs:2` | Data: Handle, Team, Lane, Time, Evidence. | S | INDEPENDENT |  |
| `HeroPhase` | class | `FirstBot/Model/Phases.cs:3` | Class; members: ObserveProactive(), Observe(). | S | INDEPENDENT | ProactiveExitDecision |
| `PolicyField` | enum | `FirstBot/Model/PolicyFields.cs:3` | Enum: None, Position, Team, Kind, Alive, Lane, Dormant, AttackEligibility .... | S | INDEPENDENT |  |
| `PolicyFields` | class | `FirstBot/Model/PolicyFields.cs:4` | Class; members: VisibleHealthIfAdmitted(), Scope(). | S | INDEPENDENT | Visibility, EndingObjective, ObservedEntity, Fields |
| `PositionReceiptSampler` | class | `FirstBot/Model/PositionReceiptSampler.cs:4` | Diagnostic rate limit only; never gates scoring/control. One flat candidate row per32ticks per actor, cycling purposes so pressure/retreat are not starved by lane-first c ... | C | DIAGNOSTIC |  |
| `State` | class (nested) | `FirstBot/Model/PositionReceiptSampler.cs:7` | Class; members: ShouldEmit(), TakeSummary(). | S | DIAGNOSTIC |  |
| `GuardianStatus` | record | `FirstBot/Model/ProactiveExit.cs:2` | Data: Handle, Team, Lane, Alive, Source. | S | INDEPENDENT |  |
| `ProactiveOpportunity` | record | `FirstBot/Model/ProactiveExit.cs:3` | Data: Target, Kind, Utility, ArrivalSeconds, Source. | S | INDEPENDENT |  |
| `ProactiveExitDecision` | record | `FirstBot/Model/ProactiveExit.cs:4` | Data: Exit, Reason, Standing, KnownLanes, Opportunity. | S | INDEPENDENT |  |
| `ProactiveExit` | class | `FirstBot/Model/ProactiveExit.cs:6` | Class; members: Evaluate(). | S | INDEPENDENT |  |
| `AbilityReadiness` | record | `FirstBot/Model/Readiness.cs:2` | Data: Handle, Name, Slot, Unlocked, Cooling. | S | INDEPENDENT |  |
| `ResourceReadiness` | class | `FirstBot/Model/Readiness.cs:11` | Class; members: HealthFraction(), ClipFraction(). | S | INDEPENDENT |  |
| `RetreatPathDecision` | record | `FirstBot/Model/RetreatPathResult.cs:3` | Data: Complete, Backward, First, FirstProgress. | S | INDEPENDENT |  |
| `RetreatPathResult` | class | `FirstBot/Model/RetreatPathResult.cs:5` | Same pure result processing for synthetic initialization and actual returned path points. | C | INDEPENDENT | LaneGeometry, ActorGroundReference, WaveRetreatPolicy |
| `RetreatStructureSafety` | class | `FirstBot/Model/RetreatStructureSafety.cs:5` | Detached admitted/public geometry assessment. No native/world queries or score coefficients. | C | INDEPENDENT | LaneStructure, PositionEstimate, StructureSafetyRules |
| `CachedRouteEstimate` | record | `FirstBot/Model/RouteEstimateCache.cs:3` | Data: Length, Origin, Target, RecordedAt, Capped, Reason. | S | INDEPENDENT |  |
| `RouteCacheStats` | record | `FirstBot/Model/RouteEstimateCache.cs:4` | Data: Pass, Queries, CacheHits, Capped, ActorQuotas, ActorQueries. | S | INDEPENDENT |  |
| `RouteEstimateCache` | class | `FirstBot/Model/RouteEstimateCache.cs:5` | Class; members: Begin(), Get(), Statistics(). | S | INDEPENDENT |  |
| `RuneSightConsumer` | class | `FirstBot/Model/RuneSightConsumer.cs:3` | The same name must issue AND use an admission lease. No quota is allocated here. | C | INDEPENDENT | SharedTraceBudget |
| `PerceptionConsumerRegistry` | class | `FirstBot/Model/RuneSightConsumer.cs:8` | Class; members: Effective(), Validate(). | S | INDEPENDENT | SharedTraceBudget |
| `RuneSite` | record | `FirstBot/Model/Runes.cs:3` | Data: Id, Position, Provenance. | S | INDEPENDENT |  |
| `NativeRuneFacts` | class | `FirstBot/Model/Runes.cs:4` | Class; members: RuneContext(), RuneIntent(), Tick(). | S | INDEPENDENT |  |
| `RuneContext` | record | `FirstBot/Model/Runes.cs:12` | Data: Clock, Position, RouteAvailable, PickupPresent. | S | INDEPENDENT |  |
| `RuneIntent` | record | `FirstBot/Model/Runes.cs:14` | Data: State, Action, Destination, Reason. | S | INDEPENDENT |  |
| `RuneRotation` | class | `FirstBot/Model/Runes.cs:16` | Class; members: Tick(). | S | INDEPENDENT |  |
| `ScalarCommandIntent` | record struct | `FirstBot/Model/ScalarCommandIntent.cs:2` | Data: DecisionTick, ExpiresTick, Controls. | S | INDEPENDENT |  |
| `TraceShareStats` | record | `FirstBot/Model/SharedTraceBudget.cs:2` | Data: Actor, Consumer, Share, UsedThisSlice, NativeTraces, CacheHits, Capped, ChargedTo .... | S | DIAGNOSTIC |  |
| `SharedTraceBudget` | class | `FirstBot/Model/SharedTraceBudget.cs:3` | Class; members: IsNoRayConsumer(), IsRegisteredConsumer(), RequireRegisteredConsumer(), BudgetConsumer(), Share(). | S | DIAGNOSTIC | VisibilityEvidence, PolicyPerception |
| `SnappedLegPolicy` | class | `FirstBot/Model/SnappedLegPolicy.cs:4` | Pure shortening policy: each proposal is snapped and checked again by the caller. | C | INDEPENDENT |  |
| `RetreatFallbackDecision` | class | `FirstBot/Model/SnappedLegPolicy.cs:21` | Class; members: Begin(), CompleteAttempt(), Reset(). | S | INDEPENDENT |  |
| `ClassifiedHero` | record | `FirstBot/Model/SnapshotClassifier.cs:6` | Data: Time, Handle, Lane, Classification. | S | DIAGNOSTIC |  |
| `SnapshotClassifier` | class | `FirstBot/Model/SnapshotClassifier.cs:8` | Class; members: LoadGeometry(), Classify(). | S | DIAGNOSTIC | LaneGeometry, TrooperObservation, WaveClassification, LaneThresholds |
| `SoulCandidate` | record | `FirstBot/Model/SoulAttribution.cs:3` | Data: Handle, EntityIndex, FirstObserved, Designer, OriginTeam. | S | INDEPENDENT |  |
| `CurrencyObservation` | record | `FirstBot/Model/SoulAttribution.cs:4` | Data: Name, Time, Actor, CurrentOrbHandle, OrbIndex. | S | INDEPENDENT |  |
| `RewardAttribution` | record | `FirstBot/Model/SoulAttribution.cs:6` | Data: EventKind, ActorAttribution, OpportunityAttribution. | S | INDEPENDENT |  |
| `SoulAttribution` | class | `FirstBot/Model/SoulAttribution.cs:10` | Distinguishes what an event actually identifies from inferred causal pairing. | C | INDEPENDENT |  |
| `StructureSafetyRules` | class | `FirstBot/Model/StructureSafetyRules.cs:3` | Class; members: Range(), MayTraverse(), ClampFromPin(), MayOccupy(). | S | INDEPENDENT | LaneStructure, TrooperObservation |
| `StructureSupportTerm` | record | `FirstBot/Model/StructureSupport.cs:3` | Data: Structure, Role, Distance, Bonus, ForceCase, AlliedMinimum, AlliedMaximum, EnemyMinimum .... | S | INDEPENDENT |  |
| `StructureSupport` | class | `FirstBot/Model/StructureSupport.cs:5` | Class; members: Evaluate(). | S | INDEPENDENT | Interval, Seconds, PolicyFrame, ArrivalEstimate |
| `SupportFrontPolicy` | class | `FirstBot/Model/SupportFrontPolicy.cs:4` | n2 10.01.34 developer default: body of the wave, never its unsupported lone leader. | C | INDEPENDENT |  |
| `SustainedFireFacts` | class | `FirstBot/Model/SustainedFireFacts.cs:3` | Class; members: StructureHealthFraction(). | S | INDEPENDENT | ObservedEntity, Fields, PolicyField |
| `SustainedStructureSightPriority` | class | `FirstBot/Model/SustainedStructureSightPriority.cs:3` | Producer scheduling only. Selection does not confer visibility, aggro or attack permission. | C | INDEPENDENT |  |
| `TargetKind` | enum | `FirstBot/Model/TargetCombat.cs:3` | Enum: Unknown, EnemyHero, Trooper, NeutralUnit, Breakable, HeavyBox, RunePickup. | S | INDEPENDENT |  |
| `AttackKind` | enum | `FirstBot/Model/TargetCombat.cs:4` | Enum: None, Gun, LightMelee, HeavyMelee, Slide, Ability. | S | INDEPENDENT |  |
| `TargetCombat` | class | `FirstBot/Model/TargetCombat.cs:5` | Class; members: Allows(), Nearest(), Held(), Reset(). | S | INDEPENDENT | ObservedEntity, PolicyFrame |
| `MeleePulse` | class | `FirstBot/Model/TargetCombat.cs:18` | Timing is a developer input candidate, never a native charge threshold or successful melee proof. | C | INDEPENDENT | ObservedEntity, PolicyFrame |
| `TeamSightMemory` | class | `FirstBot/Model/TeamSightMemory.cs:7` | P2 N5_TEAM_SIGHT_MEMORY (n2 22:01 GO under n8 21:59's four limits; | C | INDEPENDENT | VisibilityEvidence, Fields, Visibility, PolicyField |
| `UtilityWinnerFamily` | enum | `FirstBot/Model/UtilityWinnerDiagnostic.cs:6` | Diagnostic sidecar only. It is never a selector input or an execution plan. | C | DIAGNOSTIC |  |
| `UtilityWinnerLabel` | record struct | `FirstBot/Model/UtilityWinnerDiagnostic.cs:7` | Data: Family, Producer. | S | DIAGNOSTIC |  |
| `UtilityWinnerSlot` | record struct | `FirstBot/Model/UtilityWinnerDiagnostic.cs:22` | Data: Label, GateOption, HoldOnly, FireRequested. | S | DIAGNOSTIC |  |
| `UtilityWinnerSnapshot` | record struct | `FirstBot/Model/UtilityWinnerDiagnostic.cs:23` | Data: Candidate, Label, Option, IdentityStatus. | S | DIAGNOSTIC |  |
| `UtilityWinnerDiagnostic` | class | `FirstBot/Model/UtilityWinnerDiagnostic.cs:26` | Class; members: Capture(). | S | DIAGNOSTIC | PhaseOption, ActivityKind, RoamingOptionKind, EndingAction |
| `VisibilityRules` | class | `FirstBot/Model/VisibilityRules.cs:3` | Class; members: InFieldOfView(). | S | INDEPENDENT |  |
| `VisibleCampMemberFacts` | class | `FirstBot/Model/VisibleCampMemberFacts.cs:2` | Class; members: Current(), NativeCampClearJoin(), SameSite(), Accept(). | S | INDEPENDENT | PolicyField, Fields, ObservedEntity, AttackKind |
| `NativeCampClearJoin` | record | `FirstBot/Model/VisibleCampMemberFacts.cs:8` | Data: Actor, Activator, Life, TripLife, ExpectedCamp, OutputCamp. | S | INDEPENDENT |  |
| `NativeCampClearWitness` | class | `FirstBot/Model/VisibleCampMemberFacts.cs:11` | Class; members: SameSite(), Accept(). | S | DIAGNOSTIC | PolicyField, Fields, ObservedEntity, AttackKind |
| `DamageParty` | record | `FirstBot/Model/WalkerDamageEvidence.cs:2` | Data: Handle, Designer, Schema, AbilityName, Walker. | S | DIAGNOSTIC |  |
| `OwnedDamageSnapshot` | record | `FirstBot/Model/WalkerDamageEvidence.cs:3` | Data: Attacker, Ability, Inflictor, Originator. | S | DIAGNOSTIC |  |
| `WalkerDamageClassification` | enum | `FirstBot/Model/WalkerDamageEvidence.cs:9` | Enum: NotWalker, ExactStompAbility, OtherNamedWalkerAbility, UnknownWalkerDamage. | S | DIAGNOSTIC |  |
| `WalkerDamageEvidence` | class | `FirstBot/Model/WalkerDamageEvidence.cs:10` | Class; members: StompIdentitySource(), Classify(), Applied(). | S | DIAGNOSTIC |  |
| `WaveEvidence` | class | `FirstBot/Model/WaveEvidence.cs:2` | Class; members: Add(), Summary(). | S | DIAGNOSTIC | WaveClassification |
| `WaveFrontDefinition` | class | `FirstBot/Model/WaveFrontDefinition.cs:3` | Shared by the diagnostic classifier and admitted-policy lane controller. | C | INDEPENDENT | TrooperObservation, ActorGroundReference |
| `WaveRetreatPolicy` | class | `FirstBot/Model/WaveRetreatPolicy.cs:2` | Class; members: Losing(), Anticipate(), BackwardGoal(), FirstStepBackward(), Ahead(). | S | INDEPENDENT |  |
| `SnapshotPoint` | record struct | `FirstBot/Model/WorldSnapshotPacket.cs:7` | Data: x, y, z. | S | DIAGNOSTIC |  |
| `SnapshotHero` | record struct | `FirstBot/Model/WorldSnapshotPacket.cs:9` | Data: handle, team, assignedLane, controllerAssignedLane, laneSource, ownedProbe, phase, position .... | S | DIAGNOSTIC |  |
| `SnapshotTrooper` | record struct | `FirstBot/Model/WorldSnapshotPacket.cs:10` | Data: handle, team, lane, position, health, dormant. | S | DIAGNOSTIC |  |
| `SnapshotTrooperCount` | record struct | `FirstBot/Model/WorldSnapshotPacket.cs:11` | Data: lane, team, count. | S | DIAGNOSTIC |  |
| `SnapshotStructure` | record struct | `FirstBot/Model/WorldSnapshotPacket.cs:12` | Data: handle, team, alive, health, position, role, type, sourcedRange .... | S | DIAGNOSTIC |  |
| `SnapshotBuffer` | class | `FirstBot/Model/WorldSnapshotPacket.cs:14` | Fixed preallocated slots. Values only; no SDK entities/pointers or read sinks. | C | DIAGNOSTIC |  |
| `WorldSnapshotPacket` | record struct | `FirstBot/Model/WorldSnapshotPacket.cs:30` | Data: Time, Sequence, MatchState, CaptureMs, Buffer. | S | DIAGNOSTIC |  |
| `ZiplineNativeRideGuard` | class | `FirstBot/Model/ZiplineNativeRideGuard.cs:4` | One instance per actor/life host. Current OWN physical facts only; never an ever-seen latch. | C | INDEPENDENT | BotSession |
| `ZiplineMetricObservation` | record struct | `FirstBot/Model/ZiplineTripMetrics.cs:4` | Observer only. No reference to the transport state, command or input writer. | C | DIAGNOSTIC |  |
| `ZiplineTripMetrics` | class | `FirstBot/Model/ZiplineTripMetrics.cs:6` | Class; members: Begin(), Board(), Dismount(), Censor(), Observe(). | S | DIAGNOSTIC | WorldPoint, ZiplineRoute |
| `ZiplineWitnessCounts` | class | `FirstBot/Model/ZiplineWitnessCounts.cs:3` | Read-only measurement bookkeeping: missing samples are not false observations. | C | DIAGNOSTIC |  |

### FirstBot/Movement/Legacy/

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `HoldIntentCensorReason` | enum | `FirstBot/Movement/Legacy/HoldDeliveryState.cs:4` | Enum (values on following lines). | S | INDEPENDENT |  |
| `HoldDeliveryState` | class | `FirstBot/Movement/Legacy/HoldDeliveryState.cs:11` | State machine for experimental hold delivery and its stop owner (N5_HOLD_DELIVERY). | R | INDEPENDENT | StopIntervalRelease, NoTranslationStopOwner |
| `HoldMantleBlock` | class | `FirstBot/Movement/Legacy/HoldMantleBlock.cs:4` | J13: Hold-only Mantle block (pure rule; executor mechanics only). | C | INDEPENDENT |  |
| `LegacyMovementRouteReporter` | class | `FirstBot/Movement/Legacy/LegacyMovementRouteReporter.cs:9` | Reports route contributions from the legacy movement code. | R | DIAGNOSTIC | WorldPoint, OwnedValues, LegacyRouteContribution |
| `NoTranslationReason` | enum | `FirstBot/Movement/Legacy/NoTranslationStopOwner.cs:3` | Enum: Hold, Arrival, NoPropulsion. | S | INDEPENDENT |  |
| `StopIntervalRelease` | enum | `FirstBot/Movement/Legacy/NoTranslationStopOwner.cs:4` | Enum: Translation, OutsideArrivalHandoff, Stale, OwnershipLost. | S | INDEPENDENT |  |
| `NoTranslationStopOwner` | class | `FirstBot/Movement/Legacy/NoTranslationStopOwner.cs:9` | Single owner of no-translation Stop requests shared by hold and arrival features. | R | INDEPENDENT | Interval |
| `OwnArrivalInhibit` | class | `FirstBot/Movement/Legacy/OwnArrivalInhibit.cs:6` | Arrival inhibition rules for the ours executor (N5_OWN_ARRIVAL_INHIBIT). | R | INDEPENDENT | DistanceMetric |
| `OwnArrivalFreshness` | class | `FirstBot/Movement/Legacy/OwnArrivalInhibit.cs:39` | Per-actor executor ownership only. A stale feed cannot create a permanent Hold. | C | INDEPENDENT | DistanceMetric |

### FirstBot/Perception/Legacy/

| Type | Kind | Location | Responsibility | Src | Category | Main collaborators |
|---|---|---|---|---|---|---|
| `NativeFocusContext` | record struct | `FirstBot/Perception/Legacy/LegacyNativeFocusReader.cs:9` | Native binding inside the private migration facade, to be separated in step7. | C | INDEPENDENT |  |
| `LegacyNativeFocusReader` | class | `FirstBot/Perception/Legacy/LegacyNativeFocusReader.cs:10` | Reads native focus candidates for the facade. | R | INDEPENDENT | LeashTargetClass, SourceId, ILegacyFocusReader, LeashTarget |
| `LegacyRouteContribution` | record | `FirstBot/Perception/Legacy/LegacyPerceptionFacade.cs:12` | Data: Actor, Life, Captured. | S | INDEPENDENT |  |
| `ILegacyFocusReader` | interface | `FirstBot/Perception/Legacy/LegacyPerceptionFacade.cs:15` | Interface (members in body). | S | INDEPENDENT | LeashTarget, EntityId, Generation, EngineTick |
| `LegacyPerceptionFacade` | class | `FirstBot/Perception/Legacy/LegacyPerceptionFacade.cs:20` | Native focus refresh extracted from the controller (step 2 refactor). | R | INDEPENDENT | LeashTarget, EntityId, Generation, EngineTick |
| `LegacyTargetChoiceCapture` | class | `FirstBot/Perception/Legacy/LegacyTargetChoiceCapture.cs:9` | Class; members: Capture(), Identity(). | S | INDEPENDENT | LeashTargetClass, EntityKind, Fraction, HpPerSecond |

## src/Host


### src/Host/

| Type | Kind | Location | Responsibility | Src | Category | Referenced from | Main collaborators |
|---|---|---|---|---|---|---|---|
| `ILegacyControllerLifecycle` | interface | `src/Host/LegacyControllerHost.cs:7` | Four-call lifecycle port implemented by FirstBot.ExistingController. | R | INFRASTRUCTURE | FirstBot |  |
| `LegacyControllerHost` | class | `src/Host/LegacyControllerHost.cs:14` | Forwards Pump, EndFrame, Finish and Reset to the registered ILegacyControllerLifecycle. | R | INFRASTRUCTURE | FirstBot |  |
| `BotHostRegistration` | class | `src/Host/LegacyControllerHost.cs:21` | DI registration extension methods AddBotHost / AddBotContracts; called by FirstBot as an extension method (FirstBot.Composition.cs:8), so its type name never appears there. | R | INFRASTRUCTURE | own file only |  |

## src/Contracts


### src/Contracts/

| Type | Kind | Location | Responsibility | Src | Category | Referenced from | Main collaborators |
|---|---|---|---|---|---|---|---|
| `AbilityIntent` | record | `src/Contracts/AbilityIntent.cs:5` | Utility -> ability adapter. A request to press one ability slot at one target for a bounded tick window; it is permission to press, never proof of a cast. | C | INFRASTRUCTURE | FirstBot |  |
| `AbilityCastObservation` | record | `src/Contracts/AbilityIntent.cs:8` | Perception facts the cast policy reads. A null fact is Unknown and refuses. | C | INFRASTRUCTURE | FirstBot |  |
| `AbilityApproval` | record | `src/Contracts/AbilityIntent.cs:13` | Utility approval for the native brain's OWN ability presses (man-in-the-middle): bit (1 << slot) approves that slot this tick; everything not approved is blocked. | C | INFRASTRUCTURE | FirstBot |  |
| `AbilityLevelUpIntent` | record | `src/Contracts/AbilityIntent.cs:16` | Utility -> level-up adapter: spend ability points on one slot this decision. | C | INFRASTRUCTURE | FirstBot |  |
| `AbilitySlotUpgrade` | record | `src/Contracts/AbilityIntent.cs:19` | Per-slot upgrade facts; null is Unknown and refuses. | C | INFRASTRUCTURE | FirstBot |  |
| `AbilityLevelUpObservation` | record | `src/Contracts/AbilityIntent.cs:20` | Data: Tick, UnspentPoints, Slots. | S | INFRASTRUCTURE | FirstBot |  |
| `CampTripPhase` | enum | `src/Contracts/CampTrip.cs:2` | Enum: Idle, Farming, Returning, Approaching. | S | INFRASTRUCTURE | FirstBot |  |
| `CampTripObservation` | record | `src/Contracts/CampTrip.cs:3` | Data: Actor, Now, CampCleared, UrgentWave, Emergency, RosterFresh, DistanceToWave. | S | INFRASTRUCTURE | other src file |  |
| `CampTripDecision` | record | `src/Contracts/CampTrip.cs:14` | Data: Phase, Camp, Reason. | S | INFRASTRUCTURE | other src file |  |
| `EndingObjectiveKind` | enum | `src/Contracts/Ending.cs:10` | Immutable same-Plan scalar copies. Coordinates/ranges are Source world units, health/damage are HP, DPS is HP/s, score/costs are dimensionless developer priors. | C | INFRASTRUCTURE | FirstBot |  |
| `EndingAction` | enum | `src/Contracts/Ending.cs:11` | Enum: Approach, Attack, ObserveTransition. | S | INFRASTRUCTURE | FirstBot |  |
| `EndingObjective` | record struct | `src/Contracts/Ending.cs:14` | Detached admitted/public facts only. No entity, adapter, schedule or world-state setter. | C | INFRASTRUCTURE | FirstBot |  |
| `EndingSituation` | record struct | `src/Contracts/Ending.cs:19` | Data record (members in body). | S | INFRASTRUCTURE | FirstBot |  |
| `EndingCandidate` | record struct | `src/Contracts/Ending.cs:23` | Data record (members in body). | S | INFRASTRUCTURE | FirstBot |  |
| `EndingSupportAlly` | record struct | `src/Contracts/EndingSupport.cs:4` | Detached current-Plan admitted ally facts; no native objects or shared-state writes. | C | INFRASTRUCTURE | FirstBot |  |
| `EndingSupportAssessment` | record struct | `src/Contracts/EndingSupport.cs:5` | Data: Bonus, AllyCount, Distance, HealthFraction, Reason. | S | INFRASTRUCTURE | FirstBot |  |
| `EndingTuningObjective` | record struct | `src/Contracts/EndingTuning.cs:3` | Borrowed same-Plan immutable inputs; null safety/tanking/grounding is Unknown. | C | INFRASTRUCTURE | FirstBot |  |
| `EndingStageObservation` | record struct | `src/Contracts/EndingTuning.cs:4` | Data: Candidate, Self, OwnGrounded. | S | INFRASTRUCTURE | other src file |  |
| `EndingStageProposal` | record struct | `src/Contracts/EndingTuning.cs:6` | Data: Offer, Point, RetainOwnStand, Reason. | S | INFRASTRUCTURE | other src file |  |
| `MidBossFireObservation` | record struct | `src/Contracts/MidBoss.cs:2` | Data: Actor, Boss, Tick, SeenAlive. | S | INFRASTRUCTURE | other src file |  |
| `MidBossFireLease` | record struct | `src/Contracts/MidBoss.cs:4` | Data: Actor, Boss, Tick, Permit, Reason. | S | INFRASTRUCTURE | FirstBot |  |
| `RaySubjectKey` | record struct | `src/Contracts/PerceptionQueries.cs:6` | Narrow migration seams. RaySubjectKey is an opaque binding-scoped cache identity, not an admitted entity, session or target authorization. | C | INFRASTRUCTURE | FirstBot |  |
| `FireRayQuery` | record struct | `src/Contracts/PerceptionQueries.cs:7` | Data: Observer, Target. | S | INFRASTRUCTURE | FirstBot |  |
| `FireRaySample` | record struct | `src/Contracts/PerceptionQueries.cs:9` | Data: Fraction, StartInSolid, HitTarget. | S | INFRASTRUCTURE | FirstBot |  |
| `FireRayResult` | record struct | `src/Contracts/PerceptionQueries.cs:10` | Data: State, Clear. | S | INFRASTRUCTURE | FirstBot |  |
| `ISynchronousFireRayBudget` | interface | `src/Contracts/PerceptionQueries.cs:12` | Interface (members in body). | S | INFRASTRUCTURE | FirstBot | EngineTick, WorldPoint, Fraction, KnowledgeState |
| `IFireRayBinding` | interface | `src/Contracts/PerceptionQueries.cs:14` | Interface (members in body). | S | INFRASTRUCTURE | FirstBot | EngineTick, WorldPoint, Fraction, KnowledgeState |
| `ISynchronousFireRay` | interface | `src/Contracts/PerceptionQueries.cs:16` | Interface (members in body). | S | INFRASTRUCTURE | FirstBot | EngineTick, WorldPoint, Fraction, KnowledgeState |
| `PointRangeAssessment` | record struct | `src/Contracts/PerceptionQueries.cs:22` | Assessment of the legacy point-distance predicate, not admission or a fire permit. | C | INFRASTRUCTURE | FirstBot |  |
| `IPointRangeAssessment` | interface | `src/Contracts/PerceptionQueries.cs:23` | Interface (members in body). | S | INFRASTRUCTURE | FirstBot | EngineTick, WorldPoint, Fraction, KnowledgeState |
| `TargetRangeObservation` | record struct | `src/Contracts/PerceptionQueries.cs:28` | Narrow migration observation projected from the same admitted target/own-eye inputs. Pure values only; neither range flag is admission, visibility or firing authority. | C | INFRASTRUCTURE | FirstBot |  |
| `GamePhase` | enum | `src/Contracts/PhaseGate.cs:2` | Enum: LANING, ROAMING, ENDING. | S | INFRASTRUCTURE | FirstBot |  |
| `PhaseOption` | enum | `src/Contracts/PhaseGate.cs:3` | Enum: Escape, CatchOwnWave, TakeDenySouls, FightWinnable, TankSupportedTower, BuyNextItem, SideCamp, Rune .... | S | INFRASTRUCTURE | FirstBot |  |
| `PhaseSafetyState` | enum | `src/Contracts/PhaseGate.cs:7` | Enum: Unknown, Safe, Dangerous. | S | INFRASTRUCTURE | FirstBot |  |
| `PhaseSafetyAssessment` | record | `src/Contracts/PhaseGate.cs:8` | Data: State, BehindWaveUnits, NearbyAllyDistance, FarmShrink, UnseenShrink, Reason. | S | INFRASTRUCTURE | FirstBot |  |
| `PhaseRoamingFacts` | record | `src/Contracts/PhaseGate.cs:9` | Data: EnemyGuardianDefeated, WaveNearEnemyTowerOrConcerned. | S | INFRASTRUCTURE | FirstBot |  |
| `PhaseGateObservation` | record | `src/Contracts/PhaseGate.cs:13` | Data: Envelope, FallenWalkers, RoamingRules. | S | INFRASTRUCTURE | FirstBot |  |
| `EndingSideFacts` | record struct | `src/Contracts/PhaseGate.cs:27` | Walkers fallen per side; whether any T3 of that side is destroyed or SEEN at half HP or lower (age-capped). | C | INFRASTRUCTURE | FirstBot |  |
| `PhaseGateDecision` | record | `src/Contracts/PhaseGate.cs:28` | Data: Enabled, Phase, UnlockedMask, EligibleMask, Reason, Changed. | S | INFRASTRUCTURE | FirstBot |  |
| `PrescribedItem` | record | `src/Contracts/Purchases.cs:3` | Data: DisplayName, NativeName, Tier, Cost. | S | INFRASTRUCTURE | other src file |  |
| `PurchaseSnapshot` | record | `src/Contracts/Purchases.cs:4` | Data: Pawn, Controller, Life, Alive, Wallet, ItemCount, InNativeShop. | S | INFRASTRUCTURE | FirstBot |  |
| `PurchaseIntent` | record | `src/Contracts/Purchases.cs:5` | Data: Pawn, Controller, Life, BuildIndex, Item, Cost, IssuedTick, ExpiresAfterTick. | S | INFRASTRUCTURE | other src file |  |
| `PurchaseDisposition` | enum | `src/Contracts/Purchases.cs:6` | Enum: PassUnowned, Suppress, AllowOriginal, Substitute. | S | INFRASTRUCTURE | FirstBot |  |
| `PurchaseInterception` | record | `src/Contracts/Purchases.cs:7` | Data: Disposition, Item, BuildIndex, Reason, Attempt. | S | INFRASTRUCTURE | FirstBot |  |
| `PurchaseReceipt` | record | `src/Contracts/Purchases.cs:8` | Data: Pawn, Controller, Life, BuildIndex, Item, AuthoredCost. | S | INFRASTRUCTURE | FirstBot |  |
| `RoamingOptionKind` | enum | `src/Contracts/RoamingOptions.cs:4` | Values are copied by Perception. Unknown safety/health is never a zero-cost clear. | C | INFRASTRUCTURE | FirstBot |  |
| `RoamingCandidate` | record | `src/Contracts/RoamingOptions.cs:5` | Data: Id, Kind, Destination. | S | INFRASTRUCTURE | FirstBot |  |
| `RoamingObservation` | record | `src/Contracts/RoamingOptions.cs:20` | Data: Enabled, RoamingUnlocked, MatchElapsed. | S | INFRASTRUCTURE | FirstBot |  |
| `RoamingAssessment` | record | `src/Contracts/RoamingOptions.cs:22` | Data: Candidate, Eligible, Score, Reason. | S | INFRASTRUCTURE | FirstBot |  |
| `RunePickupObservation` | record struct | `src/Contracts/Rune.cs:6` | Immutable own-sight pickup snapshots. World units / simulation seconds / HP. | C | INFRASTRUCTURE | FirstBot |  |
| `RuneObservation` | record | `src/Contracts/Rune.cs:8` | Data: Envelope, Unlocked, MatchSeconds. | S | INFRASTRUCTURE | other src file |  |
| `RuneDecision` | record struct | `src/Contracts/Rune.cs:11` | Data: Offer, Pickup, Site, Destination. | S | INFRASTRUCTURE | FirstBot |  |
| `RuneMeleeObservation` | record struct | `src/Contracts/Rune.cs:13` | Data: Actor, Tick, Time, Pickup. | S | INFRASTRUCTURE | FirstBot |  |
| `RuneMeleeAction` | enum | `src/Contracts/Rune.cs:16` | Enum: None, HoldHeavy, Release. | S | INFRASTRUCTURE | FirstBot |  |
| `RuneMeleeDecision` | record struct | `src/Contracts/Rune.cs:17` | Data: Action, Attempts, Exhausted, Reason. | S | INFRASTRUCTURE | FirstBot |  |
| `RuneApproachObservation` | record struct | `src/Contracts/Rune.cs:20` | Public static site and timing permit inspection, never a pickup/fire grant. | C | INFRASTRUCTURE | other src file |  |
| `RuneApproachDecision` | record struct | `src/Contracts/Rune.cs:23` | Data: Offer, Site, Destination, Score, Reason. | S | INFRASTRUCTURE | other src file |  |
| `RuneVisitStage` | enum | `src/Contracts/Rune.cs:24` | Enum: Idle, Approaching, Inspecting, Engaging, Backoff. | S | INFRASTRUCTURE | other src file |  |
| `RuneRopeBounds` | record struct | `src/Contracts/RunePlatform.cs:4` | Read-only map geometry and owned physics; these do not grant pickup sight or fire. | C | INFRASTRUCTURE | FirstBot |  |
| `RunePlatformRoute` | record struct | `src/Contracts/RunePlatform.cs:5` | Data: Site, Rope, Entry, Upper, Pickup. | S | INFRASTRUCTURE | FirstBot |  |
| `RunePlatformStage` | enum | `src/Contracts/RunePlatform.cs:6` | Enum: Unavailable, ApproachAccess, Attach, Climb, ApproachPickup, InMeleeRange. | S | INFRASTRUCTURE | FirstBot |  |
| `RunePlatformStep` | record struct | `src/Contracts/RunePlatform.cs:7` | Data: Offer, Stage, Destination, Reason. | S | INFRASTRUCTURE | other src file |  |
| `SustainedPressureTarget` | record | `src/Contracts/SustainedPressure.cs:2` | Data: Entity, EnemyAlive. | S | INFRASTRUCTURE | FirstBot |  |
| `SustainedPressureObservation` | record | `src/Contracts/SustainedPressure.cs:5` | Data: Envelope, HotStove. | S | INFRASTRUCTURE | FirstBot |  |
| `SustainedPressureDecision` | record | `src/Contracts/SustainedPressure.cs:7` | Data: Commit, Target. | S | INFRASTRUCTURE | other src file |  |
| `AbilityUseDisposition` | enum | `src/Contracts/SustainedPressure.cs:10` | This is a utility opportunity, not permission to invoke a specific native ability. | C | INFRASTRUCTURE | FirstBot |  |
| `AbilityTargetKind` | enum | `src/Contracts/SustainedPressure.cs:11` | Enum: None, Hero, Structure. | S | INFRASTRUCTURE | other src file |  |
| `AbilityUseIntent` | record | `src/Contracts/SustainedPressure.cs:12` | Data: Envelope, Decision. | S | INFRASTRUCTURE | FirstBot |  |
| `AbilityOpportunityObservation` | record | `src/Contracts/SustainedPressure.cs:14` | Data: Envelope, Decision. | S | INFRASTRUCTURE | FirstBot |  |
| `AbilityUseIntentReceipt` | record | `src/Contracts/SustainedPressure.cs:21` | Evidence-safe, flat projection of AbilityUseIntent: primitives only. | C | INFRASTRUCTURE | FirstBot |  |
| `TargetChoiceCandidate` | record | `src/Contracts/TargetChoice.cs:4` | Detached assessments from one admitted Perception revision; no native enemy/readback. | C | INFRASTRUCTURE | FirstBot |  |
| `TargetChoiceObservation` | record | `src/Contracts/TargetChoice.cs:20` | Data: Envelope, CombatAllowed. | S | INFRASTRUCTURE | FirstBot |  |
| `TargetChoiceTier` | enum | `src/Contracts/TargetChoice.cs:22` | Enum: Ordinary, Wave, Threat, ProjectedHeroFinisher. | S | INFRASTRUCTURE | FirstBot |  |
| `TargetChoiceDecision` | record | `src/Contracts/TargetChoice.cs:23` | Data: Enabled, Focus. | S | INFRASTRUCTURE | FirstBot |  |
| `TradeTargetObservation` | record | `src/Contracts/TowerTradeObservation.cs:4` | Perception-owned immutable input. Projections are observations/assessments, not policy scores. | C | INFRASTRUCTURE | FirstBot |  |
| `TradeDamageObservation` | record | `src/Contracts/TowerTradeObservation.cs:21` | Data: Actor, Event, At. | S | INFRASTRUCTURE | FirstBot |  |
| `TowerTradeObservation` | record | `src/Contracts/TowerTradeObservation.cs:23` | Data: Envelope, OwnHealth. | S | INFRASTRUCTURE | FirstBot |  |
| `TowerTradeDecision` | record | `src/Contracts/TowerTradeObservation.cs:32` | Data: Applied, Target, Score. | S | INFRASTRUCTURE | FirstBot |  |
| `MatchId` | record struct | `src/Contracts/Types.cs:3` | Data: Value. | S | INFRASTRUCTURE | FirstBot |  |
| `BotId` | record struct | `src/Contracts/Types.cs:4` | Data: Value. | S | INFRASTRUCTURE | FirstBot |  |
| `EntityId` | record struct | `src/Contracts/Types.cs:5` | Data: Value. | S | INFRASTRUCTURE | FirstBot |  |
| `Generation` | record struct | `src/Contracts/Types.cs:6` | Data: Value. | S | INFRASTRUCTURE | FirstBot |  |
| `TeamId` | record struct | `src/Contracts/Types.cs:7` | Data: Value. | S | INFRASTRUCTURE | own file only |  |
| `LaneId` | record struct | `src/Contracts/Types.cs:8` | Data: Value. | S | INFRASTRUCTURE | own file only |  |
| `EntityRef` | record struct | `src/Contracts/Types.cs:9` | Data: Id, Generation, Match. | S | INFRASTRUCTURE | FirstBot |  |
| `BotSession` | record struct | `src/Contracts/Types.cs:10` | Data: Match, Bot, Session, Life. | S | INFRASTRUCTURE | FirstBot |  |
| `GameBuild` | record struct | `src/Contracts/Types.cs:11` | provenance, never an executor selector | C | INFRASTRUCTURE | own file only |  |
| `EngineTick` | record struct | `src/Contracts/Types.cs:12` | Data: Value. | S | INFRASTRUCTURE | FirstBot |  |
| `SimulationSeconds` | record struct | `src/Contracts/Types.cs:13` | Data: Value. | S | INFRASTRUCTURE | own file only |  |
| `MatchSeconds` | record struct | `src/Contracts/Types.cs:14` | Data: Value. | S | INFRASTRUCTURE | FirstBot |  |
| `Seconds` | record struct | `src/Contracts/Types.cs:15` | Data: Value. | S | INFRASTRUCTURE | FirstBot |  |
| `WorkMicroseconds` | record struct | `src/Contracts/Types.cs:16` | Data: Value. | S | INFRASTRUCTURE | own file only |  |
| `ClockRate` | record struct | `src/Contracts/Types.cs:17` | Data: TicksPerSimulationSecond. | S | INFRASTRUCTURE | own file only |  |
| `Units` | record struct | `src/Contracts/Types.cs:18` | Data: Value. | S | INFRASTRUCTURE | FirstBot |  |
| `UnitsPerSecond` | record struct | `src/Contracts/Types.cs:19` | Data: Value. | S | INFRASTRUCTURE | own file only |  |
| `Hp` | record struct | `src/Contracts/Types.cs:20` | Data: Value. | S | INFRASTRUCTURE | FirstBot |  |
| `HpPerSecond` | record struct | `src/Contracts/Types.cs:21` | Data: Value. | S | INFRASTRUCTURE | FirstBot |  |
| `Degrees` | record struct | `src/Contracts/Types.cs:22` | Data: Value. | S | INFRASTRUCTURE | own file only |  |
| `Fraction` | record struct | `src/Contracts/Types.cs:23` | Data: Value. | S | INFRASTRUCTURE | FirstBot |  |
| `WorldPoint` | record struct | `src/Contracts/Types.cs:24` | Data: X, Y, Z. | S | INFRASTRUCTURE | FirstBot |  |
| `WorldVelocity` | record struct | `src/Contracts/Types.cs:25` | Data: X, Y, Z. | S | INFRASTRUCTURE | own file only |  |
| `WorldDirection` | record struct | `src/Contracts/Types.cs:26` | normalized, dimensionless | C | INFRASTRUCTURE | own file only |  |
| `WorldAngles` | record struct | `src/Contracts/Types.cs:27` | Data: Yaw, Pitch. | S | INFRASTRUCTURE | own file only |  |
| `WorldPose` | record struct | `src/Contracts/Types.cs:28` | Data: Position, Orientation. | S | INFRASTRUCTURE | FirstBot |  |
| `Revision` | record struct | `src/Contracts/Types.cs:29` | Data: Value. | S | INFRASTRUCTURE | FirstBot |  |
| `EvidenceId` | record struct | `src/Contracts/Types.cs:30` | Data: Value. | S | INFRASTRUCTURE | own file only |  |
| `AuditId` | record struct | `src/Contracts/Types.cs:31` | Data: Value. | S | INFRASTRUCTURE | FirstBot |  |
| `EventId` | record struct | `src/Contracts/Types.cs:32` | Data: Value. | S | INFRASTRUCTURE | other src file |  |
| `IntentId` | record struct | `src/Contracts/Types.cs:33` | Data: Value. | S | INFRASTRUCTURE | own file only |  |
| `GoalId` | record struct | `src/Contracts/Types.cs:34` | Data: Value. | S | INFRASTRUCTURE | own file only |  |
| `GoalRef` | record struct | `src/Contracts/Types.cs:35` | Data: Actor, Goal, Revision. | S | INFRASTRUCTURE | other src file |  |
| `LeaseId` | record struct | `src/Contracts/Types.cs:36` | Data: Value. | S | INFRASTRUCTURE | own file only |  |
| `BudgetId` | record struct | `src/Contracts/Types.cs:37` | Data: Value. | S | INFRASTRUCTURE | own file only |  |
| `ReasonId` | record struct | `src/Contracts/Types.cs:38` | Data: Value. | S | INFRASTRUCTURE | other src file |  |
| `ActivityId` | record struct | `src/Contracts/Types.cs:39` | Data: Value. | S | INFRASTRUCTURE | FirstBot |  |
| `DecisionId` | record struct | `src/Contracts/Types.cs:40` | Data: Value. | S | INFRASTRUCTURE | other src file |  |
| `CandidateId` | record struct | `src/Contracts/Types.cs:41` | Data: Value. | S | INFRASTRUCTURE | FirstBot |  |
| `ProfileId` | record struct | `src/Contracts/Types.cs:42` | Data: Value. | S | INFRASTRUCTURE | own file only |  |
| `Optional` | record struct | `src/Contracts/Types.cs:43` | Data: HasValue, Value. | S | INFRASTRUCTURE | FirstBot |  |
| `OwnedValues` | class | `src/Contracts/Types.cs:44` | Copy-owned immutable value collection used by contract records. | R | INFRASTRUCTURE | FirstBot | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `KnowledgeState` | enum | `src/Contracts/Types.cs:54` | Enum: Unknown, Known, Estimated, Stale, Unavailable, Unsupported. | S | INFRASTRUCTURE | FirstBot |  |
| `EvidenceSource` | enum | `src/Contracts/Types.cs:55` | Enum: OwnObservable, OwnEvent, SelfSeen, TeamKnowledge, PublicMap, PublicEvent, SharedAssessment, DeclaredPrior. | S | INFRASTRUCTURE | FirstBot |  |
| `TimePoint` | record struct | `src/Contracts/Types.cs:56` | Data: Tick, Simulation, MatchClock. | S | INFRASTRUCTURE | FirstBot |  |
| `Validity` | record struct | `src/Contracts/Types.cs:57` | Data: Captured, ExpiresAfterTick, Revision. | S | INFRASTRUCTURE | FirstBot |  |
| `EvidenceRef` | record struct | `src/Contracts/Types.cs:58` | Data: Id, Audit, Observation. | S | INFRASTRUCTURE | other src file |  |
| `EvidenceStamp` | record struct | `src/Contracts/Types.cs:59` | Data: Validity, Source, Evidence. | S | INFRASTRUCTURE | FirstBot |  |
| `Fact` | record | `src/Contracts/Types.cs:60` | Data: State, Value. | S | INFRASTRUCTURE | FirstBot |  |
| `MessageEnvelope` | record | `src/Contracts/Types.cs:63` | AbsoluteError: same units as numeric T; radial units for a point. Absent for IDs/bools. | C | INFRASTRUCTURE | FirstBot |  |
| `BudgetRef` | record struct | `src/Contracts/Types.cs:65` | Data: Id, Owner, Tick. | S | INFRASTRUCTURE | own file only |  |
| `WorkBudget` | record | `src/Contracts/Types.cs:66` | Data: Limit, SharedRayBudget. | S | INFRASTRUCTURE | own file only |  |
| `BotTickContext` | record | `src/Contracts/Types.cs:67` | Data: Actor, Now, Clock. | S | INFRASTRUCTURE | own file only |  |
| `EntityKind` | enum | `src/Contracts/Types.cs:70` | Enum: Unknown, Hero, Trooper, Guardian, Walker, OtherStructure, Neutral. | S | INFRASTRUCTURE | FirstBot |  |
| `HealthObservation` | record | `src/Contracts/Types.cs:72` | Data: Current, Maximum. | S | INFRASTRUCTURE | own file only |  |
| `WeaponObservation` | record | `src/Contracts/Types.cs:74` | Data: Range, DamagePerActivation. | S | INFRASTRUCTURE | own file only |  |
| `ResourceObservation` | record | `src/Contracts/Types.cs:77` | Data: Souls, LastHits, Denies. | S | INFRASTRUCTURE | own file only |  |
| `EntityObservation` | record | `src/Contracts/Types.cs:78` | Data: Entity, Kind. | S | INFRASTRUCTURE | own file only |  |
| `SelfObservation` | record | `src/Contracts/Types.cs:82` | Data: Entity, Pose. | S | INFRASTRUCTURE | own file only |  |
| `PublicLandmark` | record | `src/Contracts/Types.cs:85` | Data: Entity, Kind. | S | INFRASTRUCTURE | own file only |  |
| `LaneGeometry` | record | `src/Contracts/Types.cs:88` | Data: Lane, GroundPolyline. | S | INFRASTRUCTURE | FirstBot |  |
| `MapObservation` | record | `src/Contracts/Types.cs:90` | Data: Revision, Lanes. | S | INFRASTRUCTURE | own file only |  |
| `RangeAssessment` | record | `src/Contracts/Types.cs:92` | Data: Subject, Target. | S | INFRASTRUCTURE | own file only |  |
| `CorridorKey` | record | `src/Contracts/Types.cs:94` | Data: Candidate, From, To. | S | INFRASTRUCTURE | own file only |  |
| `CorridorAssessment` | record | `src/Contracts/Types.cs:95` | Data: Key, TravelTime. | S | INFRASTRUCTURE | own file only |  |
| `WaveAssessment` | record | `src/Contracts/Types.cs:98` | Data: Lane, FrontProgress. | S | INFRASTRUCTURE | own file only |  |
| `TargetState` | record struct | `src/Contracts/Types.cs:100` | Data: HasTarget, Target. | S | INFRASTRUCTURE | other src file |  |
| `TankAssessment` | record | `src/Contracts/Types.cs:101` | Data: Tower, FriendlyTroopersInsideRange. | S | INFRASTRUCTURE | own file only |  |
| `AssessmentSnapshot` | record | `src/Contracts/Types.cs:103` | Data: Ranges. | S | INFRASTRUCTURE | own file only |  |
| `CombatEventKind` | enum | `src/Contracts/Types.cs:106` | Enum: Fired, Hit, AppliedDamage, LethalHealthLoss. | S | INFRASTRUCTURE | own file only |  |
| `CombatOutcome` | record | `src/Contracts/Types.cs:108` | Data: Envelope, Event. | S | INFRASTRUCTURE | own file only |  |
| `ObservationSnapshot` | record | `src/Contracts/Types.cs:111` | Data: Envelope, SnapshotRevision. | S | INFRASTRUCTURE | own file only |  |
| `IntentOperation` | enum | `src/Contracts/Types.cs:117` | Enum: Replace, Repeat, Cancel. | S | INFRASTRUCTURE | own file only |  |
| `Urgency` | enum | `src/Contracts/Types.cs:118` | Enum: Ordinary, Urgent, Safety. | S | INFRASTRUCTURE | own file only |  |
| `Interruption` | enum | `src/Contracts/Types.cs:119` | Enum: Normal, SupersedePriorIntent. | S | INFRASTRUCTURE | own file only |  |
| `IntentRef` | record struct | `src/Contracts/Types.cs:120` | Data: Actor, Intent, Revision. | S | INFRASTRUCTURE | other src file |  |
| `CommandHeader` | record | `src/Contracts/Types.cs:121` | Data: Envelope, Intent. | S | INFRASTRUCTURE | own file only |  |
| `DecisionRationale` | record | `src/Contracts/Types.cs:123` | Data: Decision, Activity. | S | INFRASTRUCTURE | own file only |  |
| `MovementMode` | enum | `src/Contracts/Types.cs:125` | Enum: Move, Hold, Release. | S | INFRASTRUCTURE | own file only |  |
| `DistanceMetric` | enum | `src/Contracts/Types.cs:126` | Enum: PlanarXY, SpatialXYZ. | S | INFRASTRUCTURE | FirstBot |  |
| `ArrivalTolerance` | record struct | `src/Contracts/Types.cs:127` | Data: Position, Orientation. | S | INFRASTRUCTURE | FirstBot |  |
| `UtilityGoalAction` | enum | `src/Contracts/Types.cs:129` | Enum: NoGoal, Adopt, Continue, Retire, Reacquire. | S | INFRASTRUCTURE | FirstBot |  |
| `GoalPolicyDirective` | record | `src/Contracts/Types.cs:130` | Data: Action, Reason. | S | INFRASTRUCTURE | other src file |  |
| `MovementIntent` | record | `src/Contracts/Types.cs:132` | Data: Header, Goal. | S | INFRASTRUCTURE | own file only |  |
| `FocusMode` | enum | `src/Contracts/Types.cs:136` | Enum: NoTarget, ExplicitTarget, ChooseWithinAdmittedSet. | S | INFRASTRUCTURE | FirstBot |  |
| `FocusSelection` | record | `src/Contracts/Types.cs:137` | Data: Mode, Target. | S | INFRASTRUCTURE | other src file |  |
| `FacingMode` | enum | `src/Contracts/Types.cs:139` | Enum: Unspecified, WorldDirection, AdmittedLookPoint. | S | INFRASTRUCTURE | own file only |  |
| `FacingRequest` | record | `src/Contracts/Types.cs:140` | Data: Mode, Direction. | S | INFRASTRUCTURE | own file only |  |
| `FireDisposition` | enum | `src/Contracts/Types.cs:142` | Enum: None, Request, Cease. | S | INFRASTRUCTURE | FirstBot |  |
| `TargetFireIntent` | record | `src/Contracts/Types.cs:143` | Data: Focus, Fire. | S | INFRASTRUCTURE | own file only |  |
| `AimIntent` | record | `src/Contracts/Types.cs:146` | Target and fire have ONE parent revision and ONE atomic delivery/validation unit. | C | INFRASTRUCTURE | own file only |  |
| `ActorIntent` | record | `src/Contracts/Types.cs:149` | Data: Envelope, Decision. | S | INFRASTRUCTURE | own file only |  |
| `Support` | enum | `src/Contracts/Types.cs:153` | Enum: Unknown, Supported, Conditional, Unsupported. | S | INFRASTRUCTURE | FirstBot |  |
| `ExecutionChannel` | enum | `src/Contracts/Types.cs:154` | Enum: Movement, Facing, Fire. | S | INFRASTRUCTURE | own file only |  |
| `Capability` | record | `src/Contracts/Types.cs:155` | Data: Support, Conditions. | S | INFRASTRUCTURE | other src file |  |
| `ChannelCoupling` | record | `src/Contracts/Types.cs:156` | Data: Requested. | S | INFRASTRUCTURE | own file only |  |
| `MovementCapabilities` | record | `src/Contracts/Types.cs:158` | Data: GoalPose, Hold. | S | INFRASTRUCTURE | own file only |  |
| `AimCapabilities` | record | `src/Contracts/Types.cs:161` | Data: ExplicitFocus, Facing. | S | INFRASTRUCTURE | own file only |  |
| `CapabilitySnapshot` | record | `src/Contracts/Types.cs:165` | Data: Envelope, Revision. | S | INFRASTRUCTURE | own file only |  |
| `SubmissionStatus` | enum | `src/Contracts/Types.cs:168` | Enum: Unknown, Accepted, Refused, Unsupported. | S | INFRASTRUCTURE | own file only |  |
| `ExecutionStatus` | enum | `src/Contracts/Types.cs:169` | Enum: Unknown, Pending, Progressing, Arrived, Blocked. | S | INFRASTRUCTURE | own file only |  |
| `ExecutionLease` | record | `src/Contracts/Types.cs:171` | Data: Id, Intent. | S | INFRASTRUCTURE | own file only |  |
| `SubmissionReceipt` | record | `src/Contracts/Types.cs:173` | Data: Envelope, Intent. | S | INFRASTRUCTURE | own file only |  |
| `MovementGoalResultKind` | enum | `src/Contracts/Types.cs:176` | Enum: Unknown, InProgress, GoalCompletedChooseNext, Interrupted. | S | INFRASTRUCTURE | other src file |  |
| `MovementGoalResult` | record | `src/Contracts/Types.cs:177` | Data: Goal, Kind. | S | INFRASTRUCTURE | other src file |  |
| `MovementOutcome` | record | `src/Contracts/Types.cs:179` | Data: Envelope, Intent. | S | INFRASTRUCTURE | own file only |  |
| `AimOutcome` | record | `src/Contracts/Types.cs:184` | Data: Envelope, Intent. | S | INFRASTRUCTURE | own file only |  |
| `LifecycleEvent` | record | `src/Contracts/Types.cs:188` | Data: Envelope, Kind. | S | INFRASTRUCTURE | own file only |  |
| `LifecycleKind` | enum | `src/Contracts/Types.cs:189` | Enum: Activate, ResetLife, EndSession, Deactivate. | S | INFRASTRUCTURE | own file only |  |
| `FirePermissionStatus` | enum | `src/Contracts/Types.cs:191` | Enum: Unknown, Allowed, Denied, Unsupported. | S | INFRASTRUCTURE | own file only |  |
| `FireCheckRequest` | record | `src/Contracts/Types.cs:192` | Data: Envelope, AimIntent. | S | INFRASTRUCTURE | own file only |  |
| `FirePermission` | record | `src/Contracts/Types.cs:195` | Data: Envelope, AimIntent. | S | INFRASTRUCTURE | own file only |  |
| `IObservationSnapshots` | interface | `src/Contracts/Types.cs:198` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IMovementIntents` | interface | `src/Contracts/Types.cs:199` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IAimIntents` | interface | `src/Contracts/Types.cs:200` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IFirePermission` | interface | `src/Contracts/Types.cs:201` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IExecutionOutcomeIntake` | interface | `src/Contracts/Types.cs:202` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IReactiveUtility` | interface | `src/Contracts/Types.cs:209` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IMovementAdapter` | interface | `src/Contracts/Types.cs:210` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IAimAdapter` | interface | `src/Contracts/Types.cs:211` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IBotSessionLifecycle` | interface | `src/Contracts/Types.cs:212` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `BotSlot` | record struct | `src/Contracts/Types.cs:214` | Data: Bot, Team, Lane. | S | INFRASTRUCTURE | own file only |  |
| `BotSessionStart` | record | `src/Contracts/Types.cs:215` | Data: Slot, Session. | S | INFRASTRUCTURE | own file only |  |
| `MatchStartContext` | record | `src/Contracts/Types.cs:217` | Data: Match, Build. | S | INFRASTRUCTURE | own file only |  |
| `ModuleReadiness` | record | `src/Contracts/Types.cs:219` | Data: Ready, Reasons. | S | INFRASTRUCTURE | own file only |  |
| `IMatchInitializable` | interface | `src/Contracts/Types.cs:220` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IBotActivatable` | interface | `src/Contracts/Types.cs:224` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IPerceptionSession` | interface | `src/Contracts/Types.cs:229` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IUtilitySession` | interface | `src/Contracts/Types.cs:231` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IMovementSession` | interface | `src/Contracts/Types.cs:232` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IAimSession` | interface | `src/Contracts/Types.cs:237` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IMovementAdapterSession` | interface | `src/Contracts/Types.cs:241` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IAimAdapterSession` | interface | `src/Contracts/Types.cs:243` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IBotBrain` | interface | `src/Contracts/Types.cs:245` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IBotRuntimeSession` | interface | `src/Contracts/Types.cs:246` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IPerceptionFactory` | interface | `src/Contracts/Types.cs:250` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IReactiveUtilityFactory` | interface | `src/Contracts/Types.cs:252` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IMovementFactory` | interface | `src/Contracts/Types.cs:254` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IAimFactory` | interface | `src/Contracts/Types.cs:256` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IMovementAdapterFactory` | interface | `src/Contracts/Types.cs:259` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IAimAdapterFactory` | interface | `src/Contracts/Types.cs:261` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IBotBrainFactory` | interface | `src/Contracts/Types.cs:263` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `IBotSessionFactory` | interface | `src/Contracts/Types.cs:267` | Interface (members in body). | S | INFRASTRUCTURE | own file only | Aim, Channel, TeamKnowledge, AbilityUseIntent |
| `WeakCampDefinition` | record | `src/Contracts/WeakCampCatalogue.cs:2` | Data: Name, Centre, Slots, Subclasses. | S | INFRASTRUCTURE | other src file |  |
| `ZiplineNode` | record struct | `src/Contracts/ZiplineTravel.cs:3` | Static public map points and detached, expiring safety assessments. Units/sim seconds. | C | INFRASTRUCTURE | other src file |  |
| `ZiplinePath` | record | `src/Contracts/ZiplineTravel.cs:4` | Data: Id, Lane, FirstTeam, Nodes. | S | INFRASTRUCTURE | FirstBot |  |
| `ZiplineNodeSafety` | record struct | `src/Contracts/ZiplineTravel.cs:5` | Data: Index, Safe. | S | INFRASTRUCTURE | FirstBot |  |
| `ZiplineTravelObservation` | record | `src/Contracts/ZiplineTravel.cs:6` | Data: Envelope, Unlocked, Self, Goal. | S | INFRASTRUCTURE | other src file |  |
| `ZiplineRoute` | record struct | `src/Contracts/ZiplineTravel.cs:9` | Data: Offer, Path, Lane, Entry, Exit, Direction. | S | INFRASTRUCTURE | FirstBot |  |
| `ZiplineTravelStage` | enum | `src/Contracts/ZiplineTravel.cs:11` | Enum: Idle, Approach, Boarding, Riding, Detaching, Completed, Failed. | S | INFRASTRUCTURE | FirstBot |  |
| `ZiplineTripObservation` | record struct | `src/Contracts/ZiplineTravel.cs:12` | Data: Actor, Tick, Time, ScopeFresh. | S | INFRASTRUCTURE | other src file |  |
| `ZiplineTripCommand` | record struct | `src/Contracts/ZiplineTravel.cs:15` | Data: Stage, OwnMovement, RequestBoard. | S | INFRASTRUCTURE | FirstBot |  |

## src/Diagnostics.Contracts


### src/Diagnostics.Contracts/

| Type | Kind | Location | Responsibility | Src | Category | Referenced from | Main collaborators |
|---|---|---|---|---|---|---|---|
| `DiagnosticToken` | record struct | `src/Diagnostics.Contracts/Types.cs:3` | not convertible to EntityRef | C | DIAGNOSTIC | own file only |  |
| `AimDiagnosticReport` | record | `src/Diagnostics.Contracts/Types.cs:4` | Data: Envelope, Intent. | S | DIAGNOSTIC | own file only |  |
| `IAimDiagnosticIntake` | interface | `src/Diagnostics.Contracts/Types.cs:7` | Interface (members in body). | S | DIAGNOSTIC | own file only | Fact, MessageEnvelope, IntentRef, FocusSelection |

## src/Perception


### src/Perception/

| Type | Kind | Location | Responsibility | Src | Category | Referenced from | Main collaborators |
|---|---|---|---|---|---|---|---|
| `GuardianStandRefusal` | enum | `src/Perception/GuardianStandPolicy.cs:7` | n2 22:13 YES: the raised-ground Guardian approach candidate (N5_GUARDIAN_RAISED_STAND). | C | INDEPENDENT | FirstBot |  |
| `GuardianStandPolicy` | class | `src/Perception/GuardianStandPolicy.cs:9` | Class; members: Proposal(), Admits(). | S | INDEPENDENT | FirstBot | WorldPoint, SustainedFireGeometry, TowerDamageLimit |
| `HeroFinisherPerception` | class | `src/Perception/HeroFinisherPerception.cs:7` | Separate hero damage history; reuses slice1's measured speed, complete public-nav route, exit margins, incoming cover and Hoeffding calculation verbatim. | C | INDEPENDENT | FirstBot | BotSession, Estimate, EntityRef, Fact |
| `HeroKillConfirmation` | class | `src/Perception/HeroKillConfirmation.cs:6` | Delivered public death joins only an ALREADY observed owned lethal hit. Never queue an earlier death for a later hit, including same-tick callback order. | C | INDEPENDENT | FirstBot | EntityRef, BotSession, TimePoint, TowerKillConfirmation |
| `Life` | class (nested) | `src/Perception/HeroKillConfirmation.cs:8` | Class; members: ObserveAlive(), AppliedDamage(), PublicDeath(). | S | INDEPENDENT | FirstBot | EntityRef, BotSession, TimePoint, TowerKillConfirmation |
| `HeroContact` | record | `src/Perception/HeroMotionPerception.cs:5` | Data: Supported, Seconds, Samples, SpeedReserve, Reason. | S | INDEPENDENT | own file only |  |
| `HeroMotionPerception` | class | `src/Perception/HeroMotionPerception.cs:7` | Conditional short-horizon motion prediction, NOT an ability-aware upper bound. | C | INDEPENDENT | FirstBot | BotSession, EntityRef, Seconds |
| `MidBossVulnerability` | class | `src/Perception/MidBossVulnerability.cs:3` | 6875 da8400 + TakeDamageOld caller: idle rejects HP loss. Detached own-sight reads only. | C | INDEPENDENT | FirstBot |  |
| `PhaseSafeAreaInput` | record | `src/Perception/PhaseSafeArea.cs:4` | Development geometry defaults; inferred safety is not an omniscient certificate. | C | INDEPENDENT | own file only |  |
| `PhaseSafeArea` | class | `src/Perception/PhaseSafeArea.cs:10` | Class; members: BeliefRadius(), UnseenBelief(), Assess(). | S | INDEPENDENT | FirstBot | PhaseSafetyState, PhaseSafetyAssessment |
| `PointRangeAssessmentService` | class | `src/Perception/PointRangeAssessment.cs:5` | Class; members: Assess(). | S | INDEPENDENT | FirstBot | WorldPoint, IPointRangeAssessment, PointRangeAssessment, Units |
| `PublicCampApproach` | class | `src/Perception/PublicCampApproach.cs:3` | Class; members: Stand(), Arrived(), Inner(). | S | INDEPENDENT | FirstBot | WorldPoint |
| `TowerCover` | record | `src/Perception/StaticTowerKillPerception.cs:5` | Data: Position, Range, Dps. | S | INDEPENDENT | FirstBot |  |
| `EscapeRoute` | record | `src/Perception/StaticTowerKillPerception.cs:6` | Data: Points, Length, Complete. | S | INDEPENDENT | FirstBot |  |
| `TowerKillForecast` | record | `src/Perception/StaticTowerKillPerception.cs:7` | Data: Complete, EscapeSeconds, EffectiveDpsLower. | S | INDEPENDENT | FirstBot |  |
| `StaticTowerKillPerception` | class | `src/Perception/StaticTowerKillPerception.cs:12` | Perception-owned history and forecast. It never reads a backend's private route. | C | INDEPENDENT | FirstBot | BotSession, Estimate, KnowledgeState, EntityRef |
| `Window` | class (nested) | `src/Perception/StaticTowerKillPerception.cs:17` | Class; members: Pose(), Shot(), AppliedPrimaryDamage(), ObserveTarget(), Forecast(). | S | INDEPENDENT | FirstBot | BotSession, Estimate, KnowledgeState, EntityRef |
| `StructureHealthRule` | enum | `src/Perception/StructureHealthSight.cs:9` | n2 22:40 ruling on n8 22:39 (N5_STRUCTURE_HP_SIGHT, default OFF). | C | INDEPENDENT | FirstBot |  |
| `StructureHealthSource` | enum | `src/Perception/StructureHealthSight.cs:10` | Enum: None, Live, Remembered, AlwaysTransmitted. | S | INDEPENDENT | FirstBot |  |
| `StructureHealthSample` | record struct | `src/Perception/StructureHealthSight.cs:11` | Data: Health, Maximum, Fraction, SeenAt. | S | INDEPENDENT | FirstBot |  |
| `StructureHealthAdmission` | record struct | `src/Perception/StructureHealthSight.cs:15` | Data: Source, Sample, Age. | S | INDEPENDENT | own file only |  |
| `StructureHealthSight` | class | `src/Perception/StructureHealthSight.cs:17` | Class; members: UsableForKillProjection(), RuleFor(), Admit(), Record(), TryRecall(). | S | INDEPENDENT | FirstBot | Fraction |
| `StructureHealthMemory` | class | `src/Perception/StructureHealthSight.cs:55` | One memory per team: teammates share legitimate sight. A current time that goes backwards (new match) clears it. | C | INDEPENDENT | FirstBot | Fraction |
| `SustainedFireGeometry` | class | `src/Perception/SustainedFireGeometry.cs:3` | Class; members: DamageCap(), NativeRange(), HeightAllowed(), FireAdmitted(), CappedRange(). | S | INDEPENDENT | FirstBot | WorldPoint, TowerDamageLimit |
| `SynchronousFireRay` | class | `src/Perception/SynchronousFireRay.cs:5` | Dedicated Solid/Hitbox query only. The binding must not reuse a visibility ray. | C | INDEPENDENT | FirstBot | KnowledgeState, Fraction, FireRayResult, FireRayQuery |
| `TargetChoiceThreatHistory` | class | `src/Perception/TargetChoiceThreatHistory.cs:4` | Observed owned HP loss / window, not predicted enemy capacity or a complete feed claim. | C | INDEPENDENT | FirstBot | BotSession, EntityRef, Hp |
| `TowerDamageLimit` | record struct | `src/Perception/TowerDamageLimits.cs:11` | n1 21:0x (follow-up to n6 038b47a, with n8): read the Guardian and Walker player-damage limits LIVE so a game update cannot silently move them. | C | INDEPENDENT | FirstBot |  |
| `TowerDamageLimits` | class | `src/Perception/TowerDamageLimits.cs:17` | Class; members: ResolveShrine(), Resolve(), Plausible(). | S | INDEPENDENT | FirstBot | SustainedFireGeometry |
| `TowerKillConfirmation` | class | `src/Perception/TowerKillConfirmation.cs:6` | Perception joins a delivered owned lethal damage result with an independently public objective-death notice. Neither deletion nor a lethal result alone is a kill. | C | INDEPENDENT | FirstBot | BotSession, EntityRef, TimePoint |
| `WalkerSlamAssessment` | class | `src/Perception/WalkerSlamAssessment.cs:3` | Class; members: CurrentTelegraph(), Threatens(). | S | INDEPENDENT | FirstBot | WorldPoint, Units |
| `WeakCampCatalogue` | class | `src/Perception/WeakCampCatalogue.cs:5` | Class; members: ReadCoordinate(), Load(), NearTowerOrConcern(). | S | INDEPENDENT | FirstBot | PhaseSafetyState, WeakCampDefinition, WorldPoint |
| `RoamingLaneAssessment` | class | `src/Perception/WeakCampCatalogue.cs:29` | Class; members: NearTowerOrConcern(). | S | INDEPENDENT | FirstBot | PhaseSafetyState, WeakCampDefinition, WorldPoint |
| `ZiplineCatalogue` | class | `src/Perception/ZiplineCatalogue.cs:4` | Class; members: Progress(). | S | INDEPENDENT | FirstBot | ZiplinePath, OwnedValues, WorldPoint, ZiplineNode |
| `Catalogue` | record (nested) | `src/Perception/ZiplineCatalogue.cs:6` | Data: Source, Paths. | S | INDEPENDENT | own file only |  |
| `PathRow` | record (nested) | `src/Perception/ZiplineCatalogue.cs:7` | Data: Id, Lane, FirstTeam, Nodes. | S | INDEPENDENT | own file only |  |

## src/Utility


### src/Utility/

| Type | Kind | Location | Responsibility | Src | Category | Referenced from | Main collaborators |
|---|---|---|---|---|---|---|---|
| `AbilityCastProfile` | record | `src/Utility/AbilityCastPolicy.cs:5` | Data: Enabled, Slot, PulseTicks, RetryTicks. | S | INDEPENDENT | own file only |  |
| `AbilityCastPolicy` | class | `src/Utility/AbilityCastPolicy.cs:10` | Minimal first policy: cast the configured slot on the current target when it is alive, in range and the slot is ready. | C | INDEPENDENT | FirstBot | AbilityIntent, AbilityCastObservation, AbilityApproval |
| `AbilityLevelUpProfile` | record | `src/Utility/AbilityLevelUpPolicy.cs:8` | Order: the first slot is levelled until maxed, then the rest in the fixed order. | C | INDEPENDENT | own file only |  |
| `AbilityLevelUpPolicy` | class | `src/Utility/AbilityLevelUpPolicy.cs:14` | Chooses which ability slot to upgrade. | R | INDEPENDENT | FirstBot | AbilityLevelUpIntent, AbilityLevelUpObservation |
| `BaseAssaultFacts` | record struct | `src/Utility/BaseAssaultPolicy.cs:11` | Fix H (USER 14.44-14.5x, root 2026.11.27-14.42 FAB "base assault order"). | C | INDEPENDENT | FirstBot |  |
| `BaseAssaultPolicy` | class | `src/Utility/BaseAssaultPolicy.cs:21` | Base-assault ordering and patron pit rules (N5_BASE_ASSAULT_ORDER). | R | INDEPENDENT | FirstBot | WorldPoint, EndingAction, RoamingPolicy, EndingObjectiveKind |
| `OwnBaseThreat` | class | `src/Utility/BaseAssaultPolicy.cs:131` | Fix H2: our base is threatened when enemy heroes are inside it (INFERRED: | C | INDEPENDENT | FirstBot | WorldPoint, EndingAction, RoamingPolicy, EndingObjectiveKind |
| `PatronPitVolume` | class | `src/Utility/BaseAssaultPolicy.cs:149` | H3: native Patron pit volume trigger_tier3phase2_shield (n8 15:43: | C | INDEPENDENT | FirstBot | WorldPoint, EndingAction, RoamingPolicy, EndingObjectiveKind |
| `PitDwellTracker` | class | `src/Utility/BaseAssaultPolicy.cs:162` | H3: continuous dwell inside the pit per hero. Qualified = dwell over m_flAllyPitTimeMin, whose default is UNKNOWN (n8: data suggests 2-4 s); 3 s is the prior. | C | INDEPENDENT | FirstBot | WorldPoint, EndingAction, RoamingPolicy, EndingObjectiveKind |
| `BaseUnderAttack` | class | `src/Utility/BaseUnderAttack.cs:5` | N5_BASE_UNDER_ATTACK (n2 10:18 GO; n4 10:17 read of run 125). | C | INDEPENDENT | FirstBot | Hp |
| `CampApproachHoldWatch` | class | `src/Utility/CampApproachHoldWatch.cs:10` | n1/n2 10:00 GO, n2 10:05 hold + 10:01 amendment (run 124: a camp approach held a bot in place 97 s, "ApproachPublicCamp;OccupancyUnknown", stand = self, NO approach point ... | C | INDEPENDENT | FirstBot |  |
| `Verdict` | enum (nested) | `src/Utility/CampApproachHoldWatch.cs:13` | Enum: None, Retarget, End. | S | INDEPENDENT | FirstBot |  |
| `CampInspectionBackoff` | class | `src/Utility/CampInspectionBackoff.cs:3` | Backoff after a failed camp inspection. | R | INDEPENDENT | FirstBot | BotSession |
| `CampPolicy` | class | `src/Utility/CampPolicy.cs:4` | Side-camp and other-camp option rules. | R | INDEPENDENT | FirstBot | CampTripPhase, BotSession, RoamingOptionKind, WorldPoint |
| `SideCampSelection` | class | `src/Utility/CampPolicy.cs:48` | FAB: "take my side camp (the camp next to my lane)". A camp on our side of the map that is not next to the lane is not a side camp, so in LANING that lane has none (run 8 ... | C | INDEPENDENT | FirstBot | CampTripPhase, BotSession, RoamingOptionKind, WorldPoint |
| `CampTripState` | class | `src/Utility/CampPolicy.cs:63` | Class; members: CampOffersAllowed(), CanStart(), SelectedApproach(), Selected(), NotSelected(). | S | INDEPENDENT | FirstBot | CampTripPhase, BotSession, RoamingOptionKind, WorldPoint |
| `PriorityBand` | enum | `src/Utility/ChooserPriority.cs:12` | Option B chooser (USER 2026.11.28-03.55, n1 04:07 assignment to n4). | C | INDEPENDENT | FirstBot |  |
| `ChooserClass` | enum | `src/Utility/ChooserPriority.cs:13` | Enum: Hero, Trooper, Neutral, SoulOrb, Box, Structure. | S | INDEPENDENT | FirstBot |  |
| `OwnStructureTier` | enum | `src/Utility/ChooserPriority.cs:14` | Enum: None, Guardian, T3, Walker, Base. | S | INDEPENDENT | FirstBot |  |
| `ActivityScope` | enum | `src/Utility/ChooserPriority.cs:15` | Enum: None, Wave, Fight, Camp, Structure, Defend, Objective, Retreat. | S | INDEPENDENT | FirstBot |  |
| `ChooserFacts` | record struct | `src/Utility/ChooserPriority.cs:18` | What the host knows about one candidate. Distances in Source units; null = not known (never guessed). | C | INDEPENDENT | FirstBot |  |
| `ObjectiveFacts` | record struct | `src/Utility/ChooserPriority.cs:28` | Piece 3: the structure and objective rules INSIDE the chooser. | C | INDEPENDENT | own file only |  |
| `ChooserPriority` | class | `src/Utility/ChooserPriority.cs:31` | Option-B chooser priority across objectives (N5_CHOOSER_PRIORITY). | R | INDEPENDENT | FirstBot | OneValueUnitPolicy, SoulHintAction, TargetChoiceTier, MidBossFireRules |
| `CommonGoalState` | class | `src/Utility/CommonGoalState.cs:5` | Utility-owned goal identity, completion and urgency revision. | R | INDEPENDENT | FirstBot | UtilityGoalAction, WorldPoint, ActivityId, ArrivalTolerance |
| `Retired` | record struct (nested) | `src/Utility/CommonGoalState.cs:7` | Data: Objective, Pose, Tolerance, Goal, CompletedAt. | S | INDEPENDENT | FirstBot |  |
| `CurseWaveAction` | enum | `src/Utility/CurseWaveEscape.cs:7` | N5_CURSE_WAVE_EMERGENCY (USER 23:03-23:05 via n1/n3): the curse removes primary fire, abilities and stamina, so no player would choose to be in it. | C | INDEPENDENT | FirstBot |  |
| `CurseWaveEscape` | class | `src/Utility/CurseWaveEscape.cs:8` | Escape point from the Patron curse wave. | R | INDEPENDENT | FirstBot | WorldPoint |
| `DangerRealThreatPolicy` | class | `src/Utility/DangerRealThreatPolicy.cs:9` | N5_DANGER_REAL_THREAT (n2 GO 20:21; n4 audit 20:20). One rule for every danger term: | C | INDEPENDENT | FirstBot | SustainedRetreatPolicy |
| `DashClimbPolicy` | class | `src/Utility/DashClimbPolicy.cs:13` | R2b (n1 07:5x; n8 07:52 read, re-implemented, no code copied): | C | INDEPENDENT | FirstBot | WorldPoint |
| `Buttons` | enum (nested) | `src/Utility/DashClimbPolicy.cs:20` | Enum: None, Dash, Jump, Mantle. | S | INDEPENDENT | FirstBot |  |
| `Action` | record struct (nested) | `src/Utility/DashClimbPolicy.cs:21` | Data: Active, Pressed, Held, Attempt, Started, Judged, Climbed, Aborted .... | S | INDEPENDENT | FirstBot |  |
| `EndingFinishPolicy` | class | `src/Utility/EndingFinishPolicy.cs:3` | Finishing rules for ending-phase structures. | R | INDEPENDENT | FirstBot | EndingObjectiveKind, EndingSituation, EndingTuningObjective, EndingCandidate |
| `EndingPolicy` | class | `src/Utility/EndingPolicy.cs:5` | Ending-phase candidate rules. | R | INDEPENDENT | FirstBot | EndingObjectiveKind, EndingCandidate, EndingAction, WorldPoint |
| `EndingRouteLanePolicy` | class | `src/Utility/EndingRouteLanePolicy.cs:5` | Lane choice for ending-phase base routes. | R | INDEPENDENT | FirstBot | EndingObjectiveKind |
| `EndingSupportPolicy` | class | `src/Utility/EndingSupportPolicy.cs:4` | Ending-phase support of teammates. | R | INDEPENDENT | FirstBot | EndingCandidate, EndingObjectiveKind, SustainedRetreatPolicy, WorldPoint |
| `EndingTuningPolicy` | class | `src/Utility/EndingTuningPolicy.cs:3` | Ending staged route tuning. | R | INDEPENDENT | FirstBot | WorldPoint, EndingCandidate, EndingObjectiveKind, EndingAction |
| `EndingSnapBudget` | class | `src/Utility/EndingTuningPolicy.cs:56` | Class; members: Spend(). | S | INDEPENDENT | FirstBot | WorldPoint, EndingCandidate, EndingObjectiveKind, EndingAction |
| `EscapeStandPolicy` | class | `src/Utility/EscapeStandPolicy.cs:9` | Jank fix (n7 04:59 replay of run 107: 13 of 18 un-unstuck windows were ESCAPE with the retreat stand equal to the bot's own position). | C | INDEPENDENT | FirstBot |  |
| `EscapeValueRule` | class | `src/Utility/EscapeValueRule.cs:5` | N5_OPEN_SET_HOLD "Escape needs value > 0" applies only to ENTERING Escape (run 128, Amber L4 actor 1501104854: | C | INDEPENDENT | FirstBot |  |
| `GoalProgressWatch` | class | `src/Utility/GoalProgressWatch.cs:6` | N5_ESCAPE_NO_PROGRESS (run 121: one bot frozen 138 s, 559 Escape plans toward an unreachable stand). | C | INDEPENDENT | FirstBot |  |
| `GuardianGoalGuard` | class | `src/Utility/GuardianGoalGuard.cs:11` | Keeps movement goals out of an untanked guardian's range. | R | INDEPENDENT | FirstBot | WorldPoint |
| `Guardian` | record struct (nested) | `src/Utility/GuardianGoalGuard.cs:14` | Data: Handle, Position, Range, Tanked. | S | INDEPENDENT | FirstBot |  |
| `RouteKind` | enum (nested) | `src/Utility/GuardianGoalGuard.cs:15` | Enum: None, Exit, Around. | S | INDEPENDENT | own file only |  |
| `Result` | record struct (nested) | `src/Utility/GuardianGoalGuard.cs:16` | Data: Goal, Changed, Guardian, Range, GoalDistanceBefore, Route. | S | INDEPENDENT | FirstBot |  |
| `HeroEncounterCostEstimate` | record struct | `src/Utility/HeroEncounterCost.cs:2` | Data: Eligible, Damage, UsedPrior, PricedEnemies, EngagementSeconds, Reason. | S | DIAGNOSTIC | own file only |  |
| `HeroEncounterCost` | class | `src/Utility/HeroEncounterCost.cs:3` | Cost of routes that meet enemy heroes. | R | INDEPENDENT | FirstBot | SustainedRetreatPolicy |
| `HeroFinisherProfile` | record | `src/Utility/HeroFinisherPolicy.cs:4` | Data: Enabled, MaximumHealthFraction, MaximumContactSeconds. | S | INDEPENDENT | own file only |  |
| `HeroFinisherPolicy` | class | `src/Utility/HeroFinisherPolicy.cs:6` | Hero finisher admission and exit rules. | R | INDEPENDENT | FirstBot | KnowledgeState, TowerTradeObservation, TowerTradeDecision, TowerTradePolicy |
| `HoldProgressObservation` | record | `src/Utility/HoldProgressPolicy.cs:3` | Data: Actor, Now, OwnPosition, FreshFrontLag. | S | INDEPENDENT | own file only |  |
| `HoldProgressDecision` | record | `src/Utility/HoldProgressPolicy.cs:5` | Data: SuppressCurrentPose, Reason, StationarySeconds. | S | INDEPENDENT | FirstBot |  |
| `HoldProgressPolicy` | class | `src/Utility/HoldProgressPolicy.cs:7` | Common utility state, never an executor lease. A new re-plan does not reset its anchor. | C | INDEPENDENT | FirstBot | BotSession, WorldPoint, CommonGoalState |
| `KillConfirmEnd` | enum | `src/Utility/KillConfirmChase.cs:13` | N5_KILL_CONFIRM_CHASE (USER offer via n1 02:0x; n2 02:01 P1 kept approach out of target choice, so the chase is its own candidate). | C | INDEPENDENT | FirstBot |  |
| `KillConfirmSighting` | record struct | `src/Utility/KillConfirmChase.cs:15` | EvidenceAt (N5_CHASE_TEAM_SIGHT): when this sighting was observed (own, ally or native team reveal). null = now. | C | INDEPENDENT | FirstBot |  |
| `KillConfirmChase` | class | `src/Utility/KillConfirmChase.cs:16` | Chase rules to confirm a kill (N5_KILL_CONFIRM_CHASE). | R | INDEPENDENT | FirstBot | Estimate, TargetKillValueEstimate, WorldPoint, SustainedRetreatPolicy |
| `LanePushPolicy` | class | `src/Utility/LanePushPolicy.cs:3` | Finite development weights, in existing utility units. No visibility or route authority. | C | INDEPENDENT | FirstBot |  |
| `LaneTankedPush` | class | `src/Utility/LaneTankedPush.cs:9` | Push pace (run 123: our wave tanked each Guardian 12-41 s per 10 min, with a bot present for only 24% of those s). | C | INDEPENDENT | FirstBot |  |
| `LaneTowerEdge` | class | `src/Utility/LaneTowerEdge.cs:9` | Flip root (run 117 N5_FLIP_TERMS, 901 LanePresence<->RetreatHeal flips): | C | INDEPENDENT | FirstBot |  |
| `SafePositionKind` | enum | `src/Utility/LaningPlayPolicy.cs:7` | FIX E (danger is option-specific) and FIX F (safe positions; structure defence as an objective). | C | INDEPENDENT | FirstBot |  |
| `SafePosition` | record struct | `src/Utility/LaningPlayPolicy.cs:10` | HealthFraction is the structure's own health fraction when admitted (null = unknown); Behind is "just behind or under it" relative to our base along its lane. | C | INDEPENDENT | FirstBot |  |
| `LaningThreatPicture` | record struct | `src/Utility/LaningPlayPolicy.cs:11` | Data: OwnHealthFraction, EnemyHeroesNear, AlliedHeroesNear, EnemyHeroStronger. | S | INDEPENDENT | FirstBot |  |
| `StructureAttacker` | record struct | `src/Utility/LaningPlayPolicy.cs:14` | One enemy unit estimated to be hitting our structure: its estimated DPS on it and its health (null = unknown; the host's existing hero/trooper health priors apply). | C | INDEPENDENT | FirstBot |  |
| `DefendStructureInput` | record struct | `src/Utility/LaningPlayPolicy.cs:15` | Data: OwnHealthFraction, Heroes, StructureHealthFraction. | S | INDEPENDENT | own file only |  |
| `DefendAssessment` | record struct | `src/Utility/LaningPlayPolicy.cs:17` | Data: Eligible, Score, Focus, IncomingDps, Reason. | S | INDEPENDENT | FirstBot |  |
| `LaningFightInput` | record struct | `src/Utility/LaningPlayPolicy.cs:18` | Data: OwnHealthFraction, EnemyHealthFraction, EnemyInsideOwnStructureRange. | S | INDEPENDENT | own file only |  |
| `LaningAssessment` | record struct | `src/Utility/LaningPlayPolicy.cs:29` | Data: Eligible, Score, Reason. | S | INDEPENDENT | FirstBot |  |
| `LaningPlayPolicy` | class | `src/Utility/LaningPlayPolicy.cs:31` | Laning fight, danger and escape credit rules (N5_LANING_PLAY, N5_DANGER_*). | R | INDEPENDENT | FirstBot |  |
| `MidBossFireRules` | class | `src/Utility/MidBossFireRules.cs:3` | Class; members: Assess(), Allows(), Open(). | S | INDEPENDENT | FirstBot | MidBossFireLease, MidBossFireObservation, BotSession, EntityRef |
| `MidBossUtilityPolicy` | class | `src/Utility/MidBossUtilityPolicy.cs:10` | n1 16:11, FAB ENDING 'mid boss': a first-pass utility-chosen Mid Boss option (N5_MID_BOSS_UTILITY, default OFF). | C | INDEPENDENT | FirstBot | WorldPoint, EndingCandidate, EndingObjectiveKind, EndingSituation |
| `Assessment` | record struct (nested) | `src/Utility/MidBossUtilityPolicy.cs:19` | Data: Bonus, Reason. | S | INDEPENDENT | FirstBot |  |
| `MidBossMemory` | class | `src/Utility/MidBossUtilityPolicy.cs:44` | Own-team memory of the Mid Boss, so the option exists when no bot is looking at the pit right now. | C | INDEPENDENT | FirstBot | WorldPoint, EndingCandidate, EndingObjectiveKind, EndingSituation |
| `NativeBrainObserveKey` | record struct | `src/Utility/NativeBrainObserveSampler.cs:6` | N5_NATIVE_BRAIN_OBSERVE (n2 12:58 / 13:17 option (a)): an OBSERVE-ONLY row per bot of Valve's own brain state for the true-Valve reference (snapshot mode, leash off). | C | INDEPENDENT | own file only |  |
| `NativeBrainObserveSampler` | class | `src/Utility/NativeBrainObserveSampler.cs:7` | Coalescing and re-selection detection for observer rows. | R | DIAGNOSTIC | FirstBot |  |
| `Slot` | class (nested) | `src/Utility/NativeBrainObserveSampler.cs:10` | Class; members: Life(), Reselected(), ShouldEmit(). | S | INDEPENDENT | FirstBot |  |
| `Native` | class (nested) | `src/Utility/NativeBrainObserveSampler.cs:22` | Valve's RE-SELECTION instant (n2 13:38): the native schedule changed, or its task index reset to 0 (a re-pick of the same schedule). | C | INDEPENDENT | FirstBot |  |
| `ObserveFixtureSeats` | class | `src/Utility/ObserveFixtureSeats.cs:9` | Parses N5_OBSERVE_FIXTURE_SEATS into a seat set. | R | INFRASTRUCTURE | FirstBot |  |
| `FightValueEstimate` | record struct | `src/Utility/OneValueEngagements.cs:7` | N5_ONE_VALUE_UNIT F5 + F6 (n2 rulings 21:14 conditions 6-8, 21:16, 21:19; | C | INDEPENDENT | FirstBot |  |
| `WalkerDefenceEstimate` | record struct | `src/Utility/OneValueEngagements.cs:8` | Data: Value, FallProbability, TimeToFallSeconds, Health, HealthPrior, Defenders. | S | INDEPENDENT | FirstBot |  |
| `OneValueEngagements` | class | `src/Utility/OneValueEngagements.cs:9` | One-value pricing of fights and camps. | R | INDEPENDENT | FirstBot | OneValueUnitPolicy, HeroEncounterCost, TargetKillValue, DangerRealThreatPolicy |
| `Priors` | class (nested) | `src/Utility/OneValueEngagements.cs:11` | Class; members: DeathProbability(), DeathCost(), HeroBounty(), KillShare(), RespawnSeconds(). | S | INDEPENDENT | FirstBot | OneValueUnitPolicy, HeroEncounterCost, TargetKillValue, DangerRealThreatPolicy |
| `OneValueUnitPolicy` | class | `src/Utility/OneValueUnitPolicy.cs:8` | N5_ONE_VALUE_UNIT (n2 ruling 21:14 on n4 F1-F6; USER one-formula rule 18:45). | C | INDEPENDENT | FirstBot |  |
| `Priors` | class (nested) | `src/Utility/OneValueUnitPolicy.cs:12` | ONE table of soul priors (condition 2). All are DISCLOSED developer priors until n8's 6880 VData decode lands; none is a measured game constant. | C | INDEPENDENT | FirstBot |  |
| `ChoiceIdentity` | record struct | `src/Utility/OscillationGuard.cs:5` | Stable decision identity: activity kind, phase option (-1 for the three legacy options) and a stable subject such as a camp index. | C | INDEPENDENT | FirstBot |  |
| `OscillationProfile` | record | `src/Utility/OscillationGuard.cs:10` | Developer tuning priors (USER: guidelines, not numbers). A short commitment to the current choice, the existing 0.5 switching cost extended to phase options, and a short- ... | C | INDEPENDENT | own file only |  |
| `OscillationAdjustment` | record struct | `src/Utility/OscillationGuard.cs:26` | Data: Delta, Dwell, SwitchCost, ReturnPenalty, Abandonments, Lifted. | S | INDEPENDENT | FirstBot |  |
| `OscillationFlip` | record struct | `src/Utility/OscillationGuard.cs:28` | Data: From, To, HeldSeconds, FromAbandonments, ToAbandonments. | S | INDEPENDENT | own file only |  |
| `OscillationGuard` | class | `src/Utility/OscillationGuard.cs:32` | Anti-oscillation score adjustments per actor. | R | INDEPENDENT | FirstBot | SustainedRetreatPolicy, SwitchCost |
| `Abandonment` | class (nested) | `src/Utility/OscillationGuard.cs:34` | Class; members: EmergencyExempt(), LowHealthRetreatExempt(), Abandonments(), IsLifted(), Adjust(). | S | INDEPENDENT | own file only | SustainedRetreatPolicy, SwitchCost |
| `DestinationThreat` | class | `src/Utility/OscillationGuard.cs:126` | A3 (run 93: CatchOwnWave<->Escape still 4,001 flips with A2's terms applied). | C | INDEPENDENT | FirstBot | SustainedRetreatPolicy, SwitchCost |
| `OwnReloadPolicy` | class | `src/Utility/OwnReloadPolicy.cs:7` | Option B R1 (n1 04:16 ruling: the AI is OFF, so nobody presses Reload): | C | INDEPENDENT | FirstBot |  |
| `Reason` | enum (nested) | `src/Utility/OwnReloadPolicy.cs:10` | Enum: None, Empty, TopUp, InReload, Unknown, Firing. | S | INDEPENDENT | FirstBot |  |
| `PhaseGateProfile` | record | `src/Utility/PhaseGatePolicy.cs:3` | Data: Enabled, TransitionSeconds, EndingWalkerCount, RetainQualifiedRoaming, Rule6OptionUnlock, PerSideEnding. | S | INDEPENDENT | own file only |  |
| `PhaseGatePolicy` | class | `src/Utility/PhaseGatePolicy.cs:4` | Phase gate: which phase content may be offered (LANING, ROAMING, ENDING). | R | INDEPENDENT | FirstBot | PhaseOption, GamePhase, KnowledgeState, PhaseGateObservation |
| `PhaseOfferSet` | class | `src/Utility/PhaseOfferSet.cs:3` | Collection of phase offers per decision. | R | INDEPENDENT | FirstBot | PhaseGateDecision, PhaseOption |
| `PlinthClimbPolicy` | class | `src/Utility/PlinthClimbPolicy.cs:10` | R2 (USER: "jump onto the plinth"; n8 04:16 read of Valve's traversal, re-implemented, no code copied). | C | INDEPENDENT | FirstBot | WorldPoint |
| `Press` | enum (nested) | `src/Utility/PlinthClimbPolicy.cs:14` | Enum: None, Jump, Mantle. | S | INDEPENDENT | FirstBot |  |
| `Action` | record struct (nested) | `src/Utility/PlinthClimbPolicy.cs:15` | Data: Active, Press, Attempt, Started, Judged, Climbed, ZBefore, ZAfter. | S | INDEPENDENT | FirstBot |  |
| `PlinthRoute` | class | `src/Utility/PlinthRoute.cs:7` | J20b (run 116: 0 bot-seconds within 450 u of a shrine; the closest was 788 u and 360 u BELOW the plinth, while all 16 plinth snaps were SnappedOnTop). | C | INDEPENDENT | FirstBot |  |
| `PlinthStaging` | class | `src/Utility/PlinthStaging.cs:11` | n1 10:1x (run 125: a selected shrine approach stalled 2,600-3,300 u out; | C | INDEPENDENT | FirstBot | WorldPoint |
| `PrescribedBuild6875` | class | `src/Utility/PrescribedBuild6875.cs:5` | Embedded prescribed item build. | R | INDEPENDENT | FirstBot | PrescribedItem |
| `PricedSwitchCost` | class | `src/Utility/PricedSwitchCost.cs:6` | N5_SWITCH_COST_PRICED (n2 GO 10:47/10:48; run 127: A -> B -> A bounces 2.2 per bot-minute, B winning by a median +1.6). | C | DIAGNOSTIC | FirstBot |  |
| `PurchasePolicy` | class | `src/Utility/PurchasePolicy.cs:6` | Our purchase decision through a normal native transaction port. | R | INDEPENDENT | FirstBot | PurchaseDisposition, PurchaseInterception, PurchaseSnapshot, PrescribedItem |
| `RetreatRouteSafety` | class | `src/Utility/RetreatRouteSafety.cs:8` | N5_RETREAT_ROUTE_SAFE (n2 09:33; n9 09:32: 73% of run 123's face-tank was Escape routing through, or leaving the bot inside, an UNTANKED enemy Guardian's range). | C | INDEPENDENT | FirstBot | LaneTowerEdge, ChooserPriority |
| `RoamingPolicy` | class | `src/Utility/RoamingPolicy.cs:4` | Roaming option rules. | R | INDEPENDENT | FirstBot | RoamingOptionKind, RoamingAssessment, RoamingObservation, RoamingCandidate |
| `MapWideConsideration` | enum | `src/Utility/RoamingProgressionPolicy.cs:11` | USER roaming progression (typed about 18:38, root 2026.11.27-14.42 FAB; | C | INDEPENDENT | FirstBot |  |
| `ProgressionHero` | record struct | `src/Utility/RoamingProgressionPolicy.cs:12` | Data: Handle, Team, Phase, OwnLaneContested, Promoted. | S | INDEPENDENT | FirstBot |  |
| `RoamingProgressionPolicy` | class | `src/Utility/RoamingProgressionPolicy.cs:14` | Time-based unlock of roaming scope. | R | INDEPENDENT | FirstBot | GamePhase |
| `RoamingTuningPolicy` | class | `src/Utility/RoamingTuningPolicy.cs:7` | FAB ROAMING tuning (n1 assignment 2026.11.27; USER roaming rules root 2026.11.25-00.28, rule 6). | C | INDEPENDENT | FirstBot | RoamingOptionKind |
| `RuneApproachPolicy` | class | `src/Utility/RuneApproachPolicy.cs:3` | Rune approach and visit state. | R | INDEPENDENT | FirstBot | RuneVisitStage, BotSession, MatchId, BotId |
| `RuneVisitState` | class | `src/Utility/RuneApproachPolicy.cs:15` | Class; members: Observe(), CanOffer(), Selected(), ObserveOwnedBuffGain(), Refuse(). | S | INDEPENDENT | FirstBot | RuneVisitStage, BotSession, MatchId, BotId |
| `RuneWindowKnowledge` | class | `src/Utility/RuneApproachPolicy.cs:58` | Own observed effect memory follows the stable controller through pawn deaths. A different match/window is Unknown again; no remote actor or disappearance input. | C | INDEPENDENT | FirstBot | RuneVisitStage, BotSession, MatchId, BotId |
| `RuneCollectionPolicy` | class | `src/Utility/RuneCollectionPolicy.cs:3` | Rune collection and climb budgets. | R | INDEPENDENT | FirstBot | BotSession, WorldPoint, RuneDecision, RuneObservation |
| `RuneClimbProgress` | class | `src/Utility/RuneCollectionPolicy.cs:27` | Owned trip budget. Public spawn-window changes cannot erase a failed-climb backoff. | C | INDEPENDENT | FirstBot | BotSession, WorldPoint, RuneDecision, RuneObservation |
| `RuneHeldButtonPolicy` | class | `src/Utility/RuneHeldButtonPolicy.cs:5` | Ordinary held input, with precisely one rising edge and one release. Other buttons are preserved. Used for the existing Weapon1 heavy-melee intent. | C | INDEPENDENT | FirstBot | BotSession, RuneRopeCommand, RunePlatformAccessPolicy |
| `RunePlatformAccessPolicy` | class | `src/Utility/RunePlatformAccessPolicy.cs:4` | Access to raised rune platforms. | R | INDEPENDENT | FirstBot | WorldPoint, RunePlatformStage, RuneRopeBounds, BotSession |
| `RunePolicy` | class | `src/Utility/RunePolicy.cs:5` | Rune option rules and melee delivery. | R | INDEPENDENT | FirstBot | RuneMeleeAction, WorldPoint, BotSession, PhaseSafetyState |
| `RuneMeleeState` | class | `src/Utility/RunePolicy.cs:40` | The .8/1.2 timings reuse the existing MeleePulse developer candidate. They are not a native threshold or a verified heavy strike. Each site has its own state. | C | INDEPENDENT | FirstBot | RuneMeleeAction, WorldPoint, BotSession, PhaseSafetyState |
| `RuneButtonDelivery` | class | `src/Utility/RunePolicy.cs:82` | Input adapter seam: Weapon1 INPUT bit32, never the heavy DAMAGE flag bit33. | C | INDEPENDENT | FirstBot | RuneMeleeAction, WorldPoint, BotSession, PhaseSafetyState |
| `RuneRopeInput` | record struct | `src/Utility/RuneRopeInputPolicy.cs:4` | Data: Attach, Ascend, Reason. | S | INDEPENDENT | FirstBot |  |
| `RuneRopeInputPolicy` | class | `src/Utility/RuneRopeInputPolicy.cs:5` | Rope input for rune platforms. | R | INDEPENDENT | FirstBot | BotSession, RunePlatformStage, RunePlatformAccessPolicy |
| `RuneRopeCommand` | record struct | `src/Utility/RuneRopeInputPolicy.cs:59` | Data: Applied, Held, Changed, Scroll, Owned, Delivered, Reason. | S | INDEPENDENT | other src file |  |
| `SoulHintAction` | enum | `src/Utility/SoulHintPolicy.cs:10` | FAB ALWAYS "take and deny souls" (n1 assignment 2026.11.27; mechanics n8 17:20, build 6880 authored data). | C | INDEPENDENT | FirstBot |  |
| `SoulOrbView` | record struct | `src/Utility/SoulHintPolicy.cs:11` | Data: Handle, Distance, OriginTeam, AttackableFrom, AttackableUntil. | S | INDEPENDENT | FirstBot |  |
| `SoulHintInput` | record struct | `src/Utility/SoulHintPolicy.cs:12` | Data: OwnTeam, OwnHealthFraction, PhaseSafe, Heroes. | S | INDEPENDENT | own file only |  |
| `SoulHint` | record struct | `src/Utility/SoulHintPolicy.cs:14` | Data: Action, Handle, Until, Reason. | S | INDEPENDENT | own file only |  |
| `SoulHintPolicy` | class | `src/Utility/SoulHintPolicy.cs:16` | Soul-orb hint targeting (N5_SOUL_HINT). | R | INDEPENDENT | FirstBot | LaningPlayPolicy, LaningThreatPicture |
| `StructureReentryGate` | class | `src/Utility/StructureReentryGate.cs:7` | A4a (run 95 leash-trace: CatchOwnWave<->Escape driven by the tower-hit retreat memory 2000*exp(-dt/3 s)). | C | INDEPENDENT | FirstBot |  |
| `Entry` | class (nested) | `src/Utility/StructureReentryGate.cs:10` | Class; members: Hit(), Observe(), CostAt(), Clear(). | S | INDEPENDENT | FirstBot |  |
| `CurrentPressureFact` | class | `src/Utility/SustainedPressurePolicy.cs:3` | Class; members: NearbyAllyBonus(), CanRally(), Choose(). | S | INDEPENDENT | own file only | EntityKind, AbilityTargetKind, Validity, SustainedPressureDecision |
| `SustainedPressurePolicy` | class | `src/Utility/SustainedPressurePolicy.cs:14` | Sustained structure pressure planning. | R | INDEPENDENT | FirstBot | EntityKind, AbilityTargetKind, Validity, SustainedPressureDecision |
| `AbilityOpportunityPolicy` | class | `src/Utility/SustainedPressurePolicy.cs:43` | Class; members: Choose(). | S | INDEPENDENT | FirstBot | EntityKind, AbilityTargetKind, Validity, SustainedPressureDecision |
| `SustainedRetreatPolicy` | class | `src/Utility/SustainedRetreatPolicy.cs:3` | Retreat rule under sustained pressure. | R | INDEPENDENT | FirstBot |  |
| `SustainedTradeGate` | class | `src/Utility/SustainedTradeGate.cs:3` | Gate on trading during sustained pressure. | R | INDEPENDENT | FirstBot | TowerTradeDecision |
| `SwitchCost` | class | `src/Utility/SwitchCost.cs:8` | P2 N5_SWITCH_COST (n2-approved, n1 06:45; run 113: 7.1 flips per game minute, CatchOwnWave<->Escape 925). | C | DIAGNOSTIC | FirstBot | OneValueUnitPolicy, Seconds |
| `TankInference` | class | `src/Utility/TankInference.cs:9` | Passivity fix (n1 06:20; run 111: 44,189 tower-trade decisions with no target, tanked fact null in 5,366 of 5,376 tower rows because the tower's native target was never S ... | C | INDEPENDENT | FirstBot |  |
| `TargetChoiceProfile` | record | `src/Utility/TargetChoicePolicy.cs:4` | Data: Enabled, MaximumAge. | S | INDEPENDENT | own file only |  |
| `TargetChoicePolicy` | class | `src/Utility/TargetChoicePolicy.cs:9` | Utility target choice independent of backend (N5_TARGET_CHOICE). | R | INDEPENDENT | FirstBot | EntityKind, TargetChoiceTier, EntityRef, KnowledgeState |
| `TargetKillValueEstimate` | record struct | `src/Utility/TargetKillValue.cs:15` | P1 N5_TARGET_KILL_VALUE (n2 02:01 YES; USER one-formula rule). | C | INDEPENDENT | FirstBot |  |
| `TargetKillValue` | class | `src/Utility/TargetKillValue.cs:18` | Shared kill value for ranking targets. | R | INDEPENDENT | FirstBot | OneValueUnitPolicy, OneValueEngagements, LaningPlayPolicy, HeroEncounterCost |
| `Priors` | class (nested) | `src/Utility/TargetKillValue.cs:20` | Class; members: KillProbability(), OwnDeathCost(), Assess(), WithTravel(). | S | INDEPENDENT | FirstBot | OneValueUnitPolicy, OneValueEngagements, LaningPlayPolicy, HeroEncounterCost |
| `TowerAggroReason` | enum | `src/Utility/TowerAggroEscape.cs:10` | N5_TOWER_AGGRO_ESCAPE (n1 09:2x, USER instant override "tower fire"): | C | INDEPENDENT | FirstBot |  |
| `TowerAggroEscape` | class | `src/Utility/TowerAggroEscape.cs:11` | Instant step-out of tower fire (N5_TOWER_AGGRO_ESCAPE). | R | INDEPENDENT | FirstBot |  |
| `TowerTradeProfile` | record | `src/Utility/TowerTradePolicy.cs:5` | All numeric values are explicit policy priors, not claimed measurements. | C | INDEPENDENT | other src file |  |
| `TowerTradePolicy` | class | `src/Utility/TowerTradePolicy.cs:13` | Tower trade decision per owned life (N5_TOWER_TRADE_FIX). | R | INDEPENDENT | FirstBot | EntityKind, OneValueUnitPolicy, TowerTradeObservation, KnowledgeState |
| `PricedExchangeTerms` | record struct (nested) | `src/Utility/TowerTradePolicy.cs:161` | Data: Value, Gain, Death, DeathProbability, DamageShare, StructureSouls. | S | INDEPENDENT | own file only |  |
| `UnstickPolicy` | class | `src/Utility/UnstickPolicy.cs:11` | Our stall detection and unstick manoeuvre (AI-off path). | R | INDEPENDENT | FirstBot | WorldPoint |
| `Kind` | enum (nested) | `src/Utility/UnstickPolicy.cs:14` | Enum: None, Maneuver, Detour. | S | INDEPENDENT | FirstBot |  |
| `Action` | record struct (nested) | `src/Utility/UnstickPolicy.cs:15` | Data: Kind, Stage, DirX, DirY, Jump, Detour, StageStarted, Recovered .... | S | INDEPENDENT | FirstBot |  |
| `UrnNativeState` | enum | `src/Utility/UrnPolicy.cs:12` | FAB ROAMING "run the Urn", first pass (n1 assignment 2026.11.27 16:11; | C | INDEPENDENT | FirstBot |  |
| `UrnInput` | record struct | `src/Utility/UrnPolicy.cs:13` | Data: Phase, OwnHealthFraction, Heroes. | S | INDEPENDENT | own file only |  |
| `UrnAssessment` | record struct | `src/Utility/UrnPolicy.cs:15` | Data: Eligible, Score, State, CancelOwnOrder, Reason. | S | INDEPENDENT | own file only |  |
| `UrnPolicy` | class | `src/Utility/UrnPolicy.cs:17` | Urn option rules (N5_URN). | R | INDEPENDENT | FirstBot | GamePhase, LaningPlayPolicy, LaningThreatPicture |
| `ValveRouteGuardProfile` | record | `src/Utility/ValveRouteGuard.cs:8` | Fix D (n4 behaviour 5, run 88): on Valve's movement executor the same unreachable goal was re-issued every 3 s and every transient non-move tick released the order, so th ... | C | INDEPENDENT | own file only |  |
| `RouteGuardResult` | record struct | `src/Utility/ValveRouteGuard.cs:19` | Data: Destination, Detour, Reason, RouteFailure, GoalDistance. | S | INDEPENDENT | own file only |  |
| `ValveRouteGuard` | class | `src/Utility/ValveRouteGuard.cs:21` | Stable handover of goals to Valve's route and route-failure detection (ours, despite the name). | R | INDEPENDENT | FirstBot |  |
| `WaveReactivity` | class | `src/Utility/WaveReactivity.cs:3` | Reaction to wave state changes (N5_WAVE_REACTIVE). | R | INDEPENDENT | FirstBot | RoamingOptionKind, RoamingAssessment, RoamingCandidate |
| `ZiplineTravelPolicy` | class | `src/Utility/ZiplineTravelPolicy.cs:3` | Our zipline trip planning (N5_PHASE_ZIPLINE). | R | INDEPENDENT | FirstBot | ZiplineTravelStage, WorldPoint, ZiplineRoute, BotSession |
| `ZiplineTravelState` | class | `src/Utility/ZiplineTravelPolicy.cs:44` | Class; members: Begin(), Abort(), SameGoal(), Tick(). | S | INDEPENDENT | FirstBot | ZiplineTravelStage, WorldPoint, ZiplineRoute, BotSession |

### src/Utility/ValveReplica/

| Type | Kind | Location | Responsibility | Src | Category | Referenced from | Main collaborators |
|---|---|---|---|---|---|---|---|
| `ReplicaBypassEnv` | class | `src/Utility/ValveReplica/ReplicaBypassEnv.cs:5` | Refuses CONTROL launch when any of four bypass flags is set. | R | INFRASTRUCTURE | FirstBot |  |
| `ReplicaDirtyEvent` | enum | `src/Utility/ValveReplica/ReplicaEnemyState.cs:11` | n2 05:49 R3/R4 and 05:53 conditions: under CONTROL the replica owns its enemy retention. | C | REPLICATED | FirstBot |  |
| `ReplicaDraw` | record struct | `src/Utility/ValveReplica/ReplicaEnemyState.cs:12` | Data: Now, Value. | S | REPLICATED | own file only |  |
| `ReplicaEnemyChange` | enum | `src/Utility/ValveReplica/ReplicaEnemyState.cs:15` | n8 05:58 replica rule 1: Cleared = the held entity no longer resolved (UpdateEnemies path: | C | REPLICATED | own file only |  |
| `ReplicaEnemySnapshot` | record struct | `src/Utility/ValveReplica/ReplicaEnemyState.cs:16` | Data: Enemy, Deadline, Dirty, Seed, Interval, Jitter, DrawCount, RecentDraws .... | S | REPLICATED | other src file |  |
| `ReplicaEnemyState` | class | `src/Utility/ValveReplica/ReplicaEnemyState.cs:17` | Replica-owned enemy retention and re-pick state per actor. | R | REPLICATED | FirstBot | ValveMemoryEntry, Interval, ValveBrainData, ValveRandom |
| `ReplicaGoalSnap` | class | `src/Utility/ValveReplica/ReplicaGoalSnap.cs:5` | Optional navmesh snap of the Move goal (diagnostic, not Valve's snap). | R | INFRASTRUCTURE | FirstBot |  |
| `Result` | record struct (nested) | `src/Utility/ValveReplica/ReplicaGoalSnap.cs:7` | Data: Sent, Snapped, SnapNull, Queried. | S | INFRASTRUCTURE | FirstBot |  |
| `ReplicaRowJson` | class | `src/Utility/ValveReplica/ReplicaRowJson.cs:4` | Finite-safe JSON helpers for replica rows. | R | DIAGNOSTIC | FirstBot | ReplicaEnemySnapshot, Interval |
| `ReplicaSeating` | class | `src/Utility/ValveReplica/ReplicaSeating.cs:5` | Pure seating guard: launch refusal and runtime verdict. | R | INFRASTRUCTURE | FirstBot |  |
| `Verdict` | enum (nested) | `src/Utility/ValveReplica/ReplicaSeating.cs:18` | Enum: Waiting, Seated, ZeroSeated, Partial, NoFixture. | S | INFRASTRUCTURE | FirstBot |  |
| `ReplicaWait` | class | `src/Utility/ValveReplica/ReplicaWait.cs:4` | Seeded RandomFloat(1,2) wait of MOVE_WITHOUT_GOAL. | R | REPLICATED | FirstBot |  |
| `ValveAbilityData` | record struct | `src/Utility/ValveReplica/ValveAbilityRule.cs:7` | RVAs (6882, n8 spec 7): ability chooser 0x853a40; ability virtuals state 0x960, targeting 0x950, flags 0xa30, cast range 0x988/0x808, castable 0x55d7b0, other primary 0x5 ... | C | REPLICATED | other src file |  |
| `ValveAbilityState` | record struct | `src/Utility/ValveReplica/ValveAbilityRule.cs:10` | Data: . | S | REPLICATED | other src file |  |
| `ValveAbilityContext` | record struct | `src/Utility/ValveReplica/ValveAbilityRule.cs:12` | Data: TrainingMode, EnemyIsPlayer, EnemyDistance, OwnHealthPercent, EnemyPassesPawnCheck. | S | REPLICATED | other src file |  |
| `ValveAbilityVerdict` | enum | `src/Utility/ValveReplica/ValveAbilityRule.cs:13` | Enum: Candidate, PreventBotUsage, Active, PreventTrainingBotUsage, NotCastable, UltimateNeedsPlayer, Flag100NeedsPlayer, FriendlyHealthAbove .... | S | REPLICATED | other src file |  |
| `ValveAbilityRule` | class | `src/Utility/ValveReplica/ValveAbilityRule.cs:14` | Class; members: EffectiveRange(), Evaluate(), EnemyGate(). | S | REPLICATED | other src file | ValveDifficulty |
| `ValveInfernusKit` | class | `src/Utility/ValveReplica/ValveAbilityRule.cs:52` | The Infernus kit as VData facts (6882 abilities.vdata, per spec 7). Cast ranges are runtime values (scale functions). | C | REPLICATED | own file only | ValveDifficulty |
| `IValveRandom` | interface | `src/Utility/ValveReplica/ValveAim.cs:4` | RVAs (6882, n8 02.50/00.27): AimUpdate 0x8705d0, aim-target source 0x82d7a0, aim admission 0x868b10, per-shot error 0x82d050, hero aim point 0x8088c0, NPC aim point 0xd47 ... | C | REPLICATED | other src file | ValveConVars, ValveBrainData, ValveDifficulty |
| `ValveRandom` | class | `src/Utility/ValveReplica/ValveAim.cs:5` | Class; members: Float(), Int(), HeroAimPoint(), PitchTo(), YawTo(). | S | REPLICATED | FirstBot | ValveConVars, ValveBrainData, ValveDifficulty |
| `ValveAimPose` | enum | `src/Utility/ValveReplica/ValveAim.cs:11` | Enum: Standing, TinyCharacter, Sliding. | S | REPLICATED | own file only |  |
| `ValveAim` | class | `src/Utility/ValveReplica/ValveAim.cs:13` | Replica aim update (tracking, mouse-mimic offset); not referenced by FirstBot. | R | REPLICATED | other src file | ValveConVars, ValveBrainData, ValveDifficulty |
| `ValvePerturbInput` | record struct | `src/Utility/ValveReplica/ValveAim.cs:62` | Per-shot difficulty error (helper 8036d0 / 82d050), applied after tracking only when the Attack bit is set. | C | REPLICATED | own file only |  |
| `ValvePerturb` | class | `src/Utility/ValveReplica/ValveAim.cs:63` | Class; members: Amplitude(), RollMiss(). | S | REPLICATED | own file only | ValveConVars, ValveBrainData, ValveDifficulty |
| `ValveGateInputs` | record | `src/Utility/ValveReplica/ValveBrainDisabledGate.cs:11` | Ladder rule 02: the gate 0x841270 (n8 18:14 decode), EXACT, from READ values (never literals). | C | REPLICATED | own file only |  |
| `ValveBrainDisabledGate` | class | `src/Utility/ValveReplica/ValveBrainDisabledGate.cs:22` | Class; members: Evaluate(). | S | REPLICATED | FirstBot |  |
| `ValveConVars` | class | `src/Utility/ValveReplica/ValveConstants.cs:5` | RVAs (6882, n8 02.50): UpdateInputCommands 0x848440 (combat 0x854260, aim 0x8705d0, serialization 0x8092c0, scratch reset 0x80ec20); | C | REPLICATED | other src file |  |
| `ValveBrainData` | class | `src/Utility/ValveReplica/ValveConstants.cs:14` | Class; members: First(). | S | REPLICATED | FirstBot |  |
| `ValveCombatStep` | enum | `src/Utility/ValveReplica/ValveConstants.cs:27` | The combat decision order (0x854260): the first step that acts wins the update; the gun is last, then movement. | C | REPLICATED | own file only |  |
| `ValveCombatOrder` | class | `src/Utility/ValveReplica/ValveConstants.cs:28` | Class; members: First(). | S | REPLICATED | own file only |  |
| `ValveControlAction` | enum | `src/Utility/ValveReplica/ValveControlPlan.cs:10` | REPLICA_CONTROL (n6; design 2026.11.30-05.33_plan_replica-control-design.md). | C | REPLICATED | FirstBot |  |
| `ValveControlGoals` | record struct | `src/Utility/ValveReplica/ValveControlPlan.cs:11` | Data: PushGoal, RetreatHome. | S | REPLICATED | FirstBot |  |
| `ValveControlOrder` | record struct | `src/Utility/ValveReplica/ValveControlPlan.cs:12` | Data: Action, Schedule, Rule, Goal, Enemy, Cause. | S | REPLICATED | FirstBot |  |
| `ValveControlPlan` | class | `src/Utility/ValveReplica/ValveControlPlan.cs:13` | Maps the replica schedule to a Move, Hold or Yield order. | R | REPLICATED | FirstBot | ValveSchedule |
| `ValveDifficultyLevel` | enum | `src/Utility/ValveReplica/ValveDifficulty.cs:6` | RVAs (6882, n8): CBotDifficultyDefinition constructor 0x73c1c0, serializer 0x751ef0; | C | REPLICATED | own file only |  |
| `ValveDifficulty` | record | `src/Utility/ValveReplica/ValveDifficulty.cs:7` | Bot difficulty profiles and native name mapping. | R | REPLICATED | FirstBot |  |
| `ValveLaneObjective` | enum | `src/Utility/ValveReplica/ValveDirector.cs:7` | Coverage elements 6 (lane FRONT points) and 7 (lane assignment, lane change, lane objectives), from n8 spec 9 (_scratch/valve-replica/spec/2026.11.28-13.38_spec_valve-bot ... | C | REPLICATED | other src file |  |
| `ValveDirectorData` | class | `src/Utility/ValveReplica/ValveDirector.cs:8` | Class; members: Result(), R(), Compute(), ComputeWith(), ValveLaneTower(). | S | REPLICATED | own file only | ValveLaneFlag, ValveLaneData |
| `ValveDirectorFront` | class | `src/Utility/ValveReplica/ValveDirector.cs:19` | FRONT writer (0x84d880), per active lane and team (coverage element 6: DECODED as of n8 13:48). | C | REPLICATED | other src file | ValveLaneFlag, ValveLaneData |
| `Result` | record struct (nested) | `src/Utility/ValveReplica/ValveDirector.cs:21` | Data: Front, P0, R, Blended. | S | REPLICATED | FirstBot |  |
| `ValveLaneTower` | record struct | `src/Utility/ValveReplica/ValveDirector.cs:53` | Spec 12 S and O from structures and the team's lane path (nodes ordered from the team's own base toward the enemy). | C | REPLICATED | other src file |  |
| `ValveFrontPoints` | class | `src/Utility/ValveReplica/ValveDirector.cs:54` | Class; members: LaneTower(), SightRange(), Outermost(), S(), O(). | S | REPLICATED | other src file | ValveLaneFlag, ValveLaneData |
| `ValveObjectivePlanner` | class | `src/Utility/ValveReplica/ValveDirector.cs:93` | Lane OBJECTIVE planner (0x817090), per active lane L and team T. | C | REPLICATED | other src file | ValveLaneFlag, ValveLaneData |
| `ValveLaneAssigner` | class | `src/Utility/ValveReplica/ValveDirector.cs:110` | Lane assignment pre-pass (0x865b30, ladder step 6) and ChangeLane (0x807260). | C | REPLICATED | own file only | ValveLaneFlag, ValveLaneData |
| `Manager` | record struct (nested) | `src/Utility/ValveReplica/ValveDirector.cs:116` | the lane manager 0x80bb00 (host) | C | REPLICATED | own file only |  |
| `ValveLaneFlags` | class | `src/Utility/ValveReplica/ValveDirector.cs:148` | Lane flag F (0x84f340) and the defend-lane test D (0x807740), n8 14:56 (REFERENCE 5.1 items 4-5, DECODED). | C | REPLICATED | other src file | ValveLaneFlag, ValveLaneData |
| `ValveDirectorHelpers` | class | `src/Utility/ValveReplica/ValveDirector.cs:175` | Class; members: BaseThreat(), TeamBot(), BotsInLane(). | S | REPLICATED | own file only | ValveLaneFlag, ValveLaneData |
| `TeamBot` | record struct (nested) | `src/Utility/ValveReplica/ValveDirector.cs:184` | The lane manager's bot count: the team's bots per lane, excluding self; a hero respawning within 10 s counts. | C | REPLICATED | own file only |  |
| `ValveInfo` | enum | `src/Utility/ValveReplica/ValveEngage.cs:8` | Spec 5 (n8 13:03; 6882 UnderFire 0x807b30, AttackPosition 0x827aa0) and spec 4 rules 10 / 15 (n8 13:02; | C | REPLICATED | other src file |  |
| `ValveInfoTag` | record struct | `src/Utility/ValveReplica/ValveEngage.cs:9` | Data: Input, Valve, Replica, Note. | S | REPLICATED | own file only |  |
| `ValveFairInfo` | class | `src/Utility/ValveReplica/ValveEngage.cs:10` | Class; members: ValveDamageMemory(), Test(), ValveTower(), ValveEngageInput(), ValveEngageResult(). | S | REPLICATED | own file only | IValveRandom, ValveHomeSubstitute, ValveDifficulty, ValveObjectives |
| `ValveDamageMemory` | record struct | `src/Utility/ValveReplica/ValveEngage.cs:32` | Data: AttackerClass, Damage. | S | REPLICATED | own file only |  |
| `ValveUnderFire` | class | `src/Utility/ValveReplica/ValveEngage.cs:33` | Class; members: Test(), ValveTower(), ValveEngageInput(), ValveEngageResult(), Decide(). | S | REPLICATED | own file only | IValveRandom, ValveHomeSubstitute, ValveDifficulty, ValveObjectives |
| `ValveTower` | record struct | `src/Utility/ValveReplica/ValveEngage.cs:44` | Data: Position, DangerRange. | S | REPLICATED | own file only |  |
| `ValveEngageInput` | record struct | `src/Utility/ValveReplica/ValveEngage.cs:45` | Data: Bot, Enemy, EnemyClass, EnemyPassesNpcTest, ThreatDirection. | S | REPLICATED | own file only |  |
| `ValveEngageResult` | record struct | `src/Utility/ValveReplica/ValveEngage.cs:47` | Data: Point, Branch. | S | REPLICATED | own file only |  |
| `ValveAttackPosition` | class | `src/Utility/ValveReplica/ValveEngage.cs:48` | Class; members: Decide(), ValveEnemyUnit(), ValveDefendBaseResult(), Test(), ValveAlly(). | S | REPLICATED | own file only | IValveRandom, ValveHomeSubstitute, ValveDifficulty, ValveObjectives |
| `ValveEnemyUnit` | record struct | `src/Utility/ValveReplica/ValveEngage.cs:75` | Spec 4 rule 10 (DEFEND_BASE). Valve: any alive enemy unit within 2000 u (2-D) of our base point; | C | REPLICATED | other src file |  |
| `ValveDefendBaseResult` | record struct | `src/Utility/ValveReplica/ValveEngage.cs:76` | Data: Fires, Target, UnseenIgnored. | S | REPLICATED | own file only |  |
| `ValveDefendBase` | class | `src/Utility/ValveReplica/ValveEngage.cs:77` | Class; members: Test(), ValveAlly(), ValveDefendResponders(), ValveDefendDispatch(), Dispatch(). | S | REPLICATED | other src file | IValveRandom, ValveHomeSubstitute, ValveDifficulty, ValveObjectives |
| `ValveDispatchReading` | enum | `src/Utility/ValveReplica/ValveEngage.cs:102` | GAP 11, DEFEND_BASE dispatch (n8 13:40, spec 4 step 10 DECODED). | C | REPLICATED | other src file |  |
| `ValveAlly` | record struct | `src/Utility/ValveReplica/ValveEngage.cs:103` | Data: Id, Position, Alive. | S | REPLICATED | other src file |  |
| `ValveDefendResponders` | record struct | `src/Utility/ValveReplica/ValveEngage.cs:105` | Who may respond: our team's heroes (OwnTeam information) and this bot's id. Required by the DEFEND_BASE claim. | C | REPLICATED | other src file |  |
| `ValveDefendDispatch` | record struct | `src/Utility/ValveReplica/ValveEngage.cs:106` | Data: Defends, Threats, Rank, NearestThreat, Stand, UnseenIgnored, Reason. | S | REPLICATED | own file only |  |
| `ValveDefendDispatcher` | class | `src/Utility/ValveReplica/ValveEngage.cs:107` | Class; members: Dispatch(), ValveAttackGateInput(), Test(). | S | REPLICATED | other src file | IValveRandom, ValveHomeSubstitute, ValveDifficulty, ValveObjectives |
| `ValveAttackGateInput` | record struct | `src/Utility/ValveReplica/ValveEngage.cs:138` | Spec 4 rule 15 (ATTACK_ENEMY gate). Attack the current enemy unless it is more than 1200 u past our wave front on the enemy's side. | C | REPLICATED | other src file |  |
| `ValveAttackGate` | class | `src/Utility/ValveReplica/ValveEngage.cs:143` | Class; members: Test(). | S | REPLICATED | other src file | IValveRandom, ValveHomeSubstitute, ValveDifficulty, ValveObjectives |
| `ValveGroundDrop` | class | `src/Utility/ValveReplica/ValveGroundDrop.cs:6` | The front writer's ground drop (native 0xc661b0 via wrapper 0xc66170; | C | REPLICATED | FirstBot | Fraction |
| `Hit` | record struct (nested) | `src/Utility/ValveReplica/ValveGroundDrop.cs:9` | Data: Fraction, End. | S | REPLICATED | FirstBot |  |
| `Result` | record struct (nested) | `src/Utility/ValveReplica/ValveGroundDrop.cs:11` | Diagnostics of one drop. Fraction/StartInSolid/EndZ are null when the trace did not run. | C | REPLICATED | FirstBot |  |
| `ValveGunRefusal` | enum | `src/Utility/ValveReplica/ValveGun.cs:4` | RVAs (6882, n8 02.50): CombatDecision 0x854260, GunAttack 0x8558b0, Reload 0x855cd0, LOS trace 0xc5e490, weapon range 0x272d10, not-shot helper 0x808180. | C | REPLICATED | own file only |  |
| `ValveGunInput` | record struct | `src/Utility/ValveReplica/ValveGun.cs:5` | Data record (members in body). | S | REPLICATED | own file only |  |
| `ValveGunDecision` | record struct | `src/Utility/ValveReplica/ValveGun.cs:9` | Data: Attack, Attack2, Refusal, LastClearLos. | S | REPLICATED | own file only |  |
| `ValveGun` | class | `src/Utility/ValveReplica/ValveGun.cs:11` | Replica combat decision and fire; not referenced by FirstBot. | R | REPLICATED | own file only | ValveBrainData, ValveConVars |
| `ValveReloadReason` | enum | `src/Utility/ValveReplica/ValveGun.cs:35` | Enum: None, Empty, TopOffIdle, EnemyFar, EnemyGone, NotShooting. | S | REPLICATED | own file only |  |
| `ValveReloadInput` | record struct | `src/Utility/ValveReplica/ValveGun.cs:36` | Data: DisableAttacks, Disarmed, HasActiveWeapon, WeaponInReload. | S | REPLICATED | own file only |  |
| `ValveReload` | class | `src/Utility/ValveReplica/ValveGun.cs:39` | Replica reload decision; not referenced by FirstBot. | R | REPLICATED | own file only | ValveBrainData, ValveConVars |
| `ValveHomeSubstitute` | class | `src/Utility/ValveReplica/ValveHomeSubstitute.cs:7` | SUBSTITUTE (n8 host-input points 17 and 25; n2 14:42 / n1 14:5x: | C | REPLICATED | FirstBot |  |
| `ValveHostInputs` | record struct | `src/Utility/ValveReplica/ValveHostedThink.cs:9` | ONE hosting step for the replica's think, shared by the OFFLINE replay (ValveReplay.Run) and the LIVE shadow (NativeBrainObserver), n2 15:41 / 16:29 tip14: | C | REPLICATED | FirstBot |  |
| `ValveHostedThink` | class | `src/Utility/ValveReplica/ValveHostedThink.cs:26` | One hosted replica think shared by offline replay and the live shadow. | R | REPLICATED | FirstBot | ValveRetreat, ValveReplayStructure, ValveReplayHero, ValveReplayTrooper |
| `ValveIdol` | record struct | `src/Utility/ValveReplica/ValveIdolAssignment.cs:10` | Rule 17 RETRIEVE_IDOL's Director idol assignment, DERIVED (n8 18:55; | C | REPLICATED | FirstBot |  |
| `ValveIdolCandidate` | record struct | `src/Utility/ValveReplica/ValveIdolAssignment.cs:11` | Data: Id, Position, Alive, IsBot. | S | REPLICATED | own file only |  |
| `ValveIdolAssignment` | class | `src/Utility/ValveReplica/ValveIdolAssignment.cs:12` | Class; members: Assigned(), IsAssigned(), ValveIdolPlayer(), IsRebuildTick(), Observe(). | S | REPLICATED | other src file |  |
| `ValveIdolPlayer` | record struct | `src/Utility/ValveReplica/ValveIdolAssignment.cs:46` | n8 19:41 (0x872cb0, EXACT candidate set): per team T in {2, 3}, the candidates are ALL player slots of team T (humans and bots; | C | REPLICATED | FirstBot |  |
| `ValveIdolPass` | class | `src/Utility/ValveReplica/ValveIdolAssignment.cs:47` | Class; members: IsRebuildTick(), Observe(), Entry(), Decide(). | S | REPLICATED | own file only |  |
| `ValveIdolAssignmentMap` | class | `src/Utility/ValveReplica/ValveIdolAssignment.cs:69` | The replica's copy of the Director's map (n8 19:43): CLEARED and REBUILT once per citadel_bot_team_sensing_tick_interval (100) ticks, at tick % interval == 6, and held be ... | C | REPLICATED | FirstBot |  |
| `ValveInputClass` | enum | `src/Utility/ValveReplica/ValveInputClass.cs:9` | READ-ORDER CLASSES (n2 19:04 / 19:06; run 154 proved the observer reads POST-think on the tick, lag 0 on 769 / 769): | C | DIAGNOSTIC | own file only |  |
| `ValveInputClassRow` | record struct | `src/Utility/ValveReplica/ValveInputClass.cs:10` | Data: Input, Class, Writer, Row. | S | DIAGNOSTIC | own file only |  |
| `ValveInputClasses` | class | `src/Utility/ValveReplica/ValveInputClass.cs:11` | Class; members: Of(). | S | DIAGNOSTIC | own file only |  |
| `ValveInputMode` | enum | `src/Utility/ValveReplica/ValveInputMode.cs:7` | N5_VALVE_REPLICA_EXACT_INPUTS (n1 12:59 ruling, rule (A); n1 16:5x). | C | REPLICATED | FirstBot |  |
| `ValveInputSelect` | class | `src/Utility/ValveReplica/ValveInputMode.cs:8` | Class; members: HomeOffset(), BaseHandleOffset(), Pick(), DefendBaseOmniscient(), Tag(). | S | REPLICATED | FirstBot |  |
| `ValveLaneInput` | class | `src/Utility/ValveReplica/ValveLaneInput.cs:5` | n1 08:2x (n8: native reads the WORKING lane m_pBot+0x4990; n9: | C | REPLICATED | FirstBot |  |
| `ValveLaneMarker` | record struct | `src/Utility/ValveReplica/ValveLaneNodes.cs:6` | SUPERSEDED for identity (n2 / n1 17:4x): lane nodes are the RESAMPLED PATH POINTS of each lane_marker_path, not the marker entities' positions. | C | REPLICATED | own file only |  |
| `ValveLaneNodes` | class | `src/Utility/ValveReplica/ValveLaneNodes.cs:7` | Class; members: FromMarkers(), ValvePathNode(), SegmentLength(), Sample(), Knots(). | S | REPLICATED | own file only |  |
| `ValvePathNode` | record struct | `src/Utility/ValveReplica/ValveLaneNodes.cs:33` | n8 spec 2026.11.28-17.38 (lane-node resampling): each lane_marker_path's spawn keyvalue pathNodes gives k nodes (local position, in-tangent, out-tangent). | C | REPLICATED | other src file |  |
| `ValveLanePathResampler` | class | `src/Utility/ValveReplica/ValveLaneNodes.cs:34` | Class; members: SegmentLength(), Sample(), Knots(), ToWorld(), Resample(). | S | REPLICATED | other src file |  |
| `ValveLanePathTable` | class | `src/Utility/ValveReplica/ValveLanePathTable.cs:8` | GENERATED by _scratch/n7c-lanes/lane_paths.py from the 6883 map copy (n1 18:4x; | C | REPLICATED | FirstBot | ValvePathNode, ValveLanePathResampler |
| `Path` | record (nested) | `src/Utility/ValveReplica/ValveLanePathTable.cs:18` | Data: Lane, PathIndex, HammerId, Origin, Nodes. | S | REPLICATED | FirstBot |  |
| `ValveModifierState` | class | `src/Utility/ValveReplica/ValveModifierState.cs:5` | Valve's HasModifierState (n8 18:38, 0xe3cbc0): (m_bvEnabledStateMask OR m_bvEnabledPredictedStateMask)[s >> 5] bit (s & 31), two networked uint32[12] arrays on CModifierP ... | C | REPLICATED | FirstBot |  |
| `ReplicaMovementConstants` | class | `src/Utility/ValveReplica/ValveMovement.cs:10` | USER 12:52 ruling (root 2026.11.28-12.52_user-thinking_valve-brain-replica.md): | C | REPLICATED | own file only | WorldPoint, ValveTask, ValveTaskStatus, ValveBrainData |
| `ReplicaKeys` | enum | `src/Utility/ValveReplica/ValveMovement.cs:23` | Held/pressed key bits as the doc names them (the host maps these onto its own InputButton values). | C | REPLICATED | other src file |  |
| `ReplicaCommand` | struct | `src/Utility/ValveReplica/ValveMovement.cs:28` | The per-tick scratch: zeroed after every submit, so every axis and button is re-decided every tick (doc: | C | REPLICATED | other src file | WorldPoint, ValveTask, ValveTaskStatus, ValveBrainData |
| `ReplicaMotorKind` | enum | `src/Utility/ValveReplica/ValveMovement.cs:34` | Enum: Ordinary, Zipline, MoveWithoutGoal. | S | REPLICATED | own file only |  |
| `ReplicaSteering` | class | `src/Utility/ValveReplica/ValveMovement.cs:36` | Replica steering of Valve's movement executor; not referenced by FirstBot. | R | REPLICATED | own file only | WorldPoint, ValveTask, ValveTaskStatus, ValveBrainData |
| `ReplicaNavType` | enum | `src/Utility/ValveReplica/ValveMovement.cs:66` | Enum: Ground, Jump, Drop, Climb. | S | REPLICATED | own file only |  |
| `ReplicaTraversal` | class | `src/Utility/ValveReplica/ValveMovement.cs:68` | Replica traversal (jump, mantle links); not referenced by FirstBot. | R | REPLICATED | own file only | WorldPoint, ValveTask, ValveTaskStatus, ValveBrainData |
| `Result` | record struct (nested) | `src/Utility/ValveReplica/ValveMovement.cs:73` | Doc "Jump and mantle traversal": Valve traverses with Mantle, never an ordinary Jump. | C | REPLICATED | FirstBot |  |
| `ReplicaStuck` | class | `src/Utility/ValveReplica/ValveMovement.cs:90` | Doc "Stuck detection" (inside the builder) and "Recovery". Numeric audit (n1 rule A): | C | REPLICATED | other src file | WorldPoint, ValveTask, ValveTaskStatus, ValveBrainData |
| `Verdict` | enum (nested) | `src/Utility/ValveReplica/ValveMovement.cs:92` | Enum: None, Progress, Suppressed, Waiting, Recover, MajorEscape. | S | REPLICATED | FirstBot |  |
| `Recovery` | record struct (nested) | `src/Utility/ValveReplica/ValveMovement.cs:109` | Data: Dash, Yaw, BestProbe, BestScore. | S | REPLICATED | FirstBot |  |
| `ValveNavigationUse` | class | `src/Utility/ValveReplica/ValveMovement.cs:154` | n8 13:13 answers to n7 (part B.3, "Navigation use"), folded in here. | C | REPLICATED | own file only | WorldPoint, ValveTask, ValveTaskStatus, ValveBrainData |
| `ValveLaneAssignment` | class | `src/Utility/ValveReplica/ValveMovement.cs:185` | n8 13:13 B.2: the lane (controller +0x4990) writer is NOT decoded; | C | REPLICATED | own file only | WorldPoint, ValveTask, ValveTaskStatus, ValveBrainData |
| `ValveNativeOffsets` | class | `src/Utility/ValveReplica/ValveNativeFields.cs:7` | n8 16:41 native fields for the top mismatches, read READ-ONLY by the observer (n1 re-rule via n2 16:41, 4 conditions): | C | REPLICATED | FirstBot | Memory, EnemyMemory |
| `ValveMemoryRaw` | record struct | `src/Utility/ValveReplica/ValveNativeFields.cs:48` | Data: Handle, LastSeen. | S | REPLICATED | FirstBot |  |
| `ValveSeenPlausibility` | class | `src/Utility/ValveReplica/ValveNativeFields.cs:49` | Class; members: Check(), ZiplineUsable(), Values(). | S | REPLICATED | FirstBot | Memory, EnemyMemory |
| `ValveMemoryPlausibility` | class | `src/Utility/ValveReplica/ValveNativeFields.cs:60` | Class; members: Check(), ZiplineUsable(), Values(), NotStored(). | S | REPLICATED | FirstBot | Memory, EnemyMemory |
| `ValveNativeFields` | record | `src/Utility/ValveReplica/ValveNativeFields.cs:75` | Data record (members in body). | S | REPLICATED | FirstBot |  |
| `ValveVersionGuard` | class | `src/Utility/ValveReplica/ValveNativeFields.cs:162` | Class; members: ParseServerVersion(), Probe(), Resolve(), Refusal(). | S | REPLICATED | FirstBot | Memory, EnemyMemory |
| `Probe` | record (nested) | `src/Utility/ValveReplica/ValveNativeFields.cs:176` | Locating game/citadel/steam.inf on the DEPLOYED layout (run 149: | C | REPLICATED | FirstBot |  |
| `ValveNativePlausibility` | class | `src/Utility/ValveReplica/ValveNativePlausibility.cs:11` | PLAUSIBILITY of native field reads (n2 17:29: make a WRONG-OBJECT read fail loudly, as run 150's controller+0x49xx reads should have). | C | DIAGNOSTIC | FirstBot | ValveNativeFields |
| `ValveObjectiveData` | class | `src/Utility/ValveReplica/ValveObjectives.cs:6` | N5_VALVE_REPLICA spec 4 (n8 _scratch/valve-replica/spec/2026.11.28-13.02_spec_valve-objective-choice.md): | C | REPLICATED | own file only | IValveRandom, ValveInfo, ValveDefendResponders, IValveSpotTests |
| `ValveUnit` | record struct | `src/Utility/ValveReplica/ValveObjectives.cs:13` | Data: Id, Position, Alive. | S | REPLICATED | own file only |  |
| `ValveClaim` | record struct | `src/Utility/ValveReplica/ValveObjectives.cs:14` | Data: Claims, Target, Subject, Reason. | S | REPLICATED | own file only |  |
| `ValveObjectives` | class | `src/Utility/ValveReplica/ValveObjectives.cs:19` | Objective predicates of the ladder (defend base, defend objective, idol). | R | REPLICATED | other src file | IValveRandom, ValveInfo, ValveDefendResponders, IValveSpotTests |
| `AttackFacts` | record struct (nested) | `src/Utility/ValveReplica/ValveObjectives.cs:97` | Step 15 ATTACK_ENEMY gate (0x81bad0, decoded): the current enemy, alive; | C | REPLICATED | own file only |  |
| `ValveIdolAssignment` | record struct (nested) | `src/Utility/ValveReplica/ValveObjectives.cs:122` | Step 17 RETRIEVE_IDOL (0x81df20, CORE 13:42; REQUIRED per n2 14:37), from n8's spec 4 prose: | C | REPLICATED | other src file |  |
| `ValvePickLos` | class | `src/Utility/ValveReplica/ValvePickLos.cs:8` | The final pick's LOS test (brain virtual +0x1030 -> 0xd52fa0), per n8's 18:05 spec; | C | REPLICATED | FirstBot |  |
| `ValveLaneData` | class | `src/Utility/ValveReplica/ValvePushLane.cs:7` | N5_VALVE_REPLICA spec 3 (n8 _scratch/valve-replica/spec/2026.11.28-12.59_spec_valve-push-lane-stand.md): | C | REPLICATED | other src file | ValveBrainData, IValveRandom, ValveDifficulty |
| `ValveLaneFacts` | record struct | `src/Utility/ValveReplica/ValvePushLane.cs:24` | The lane facts for one bot at one plan. Null = absent / invalid in Valve's terms. | C | REPLICATED | other src file |  |
| `IValveSpotTests` | interface | `src/Utility/ValveReplica/ValvePushLane.cs:34` | SafeSpot (0x823360) tests; internals of the safety test are Unknown, so the host supplies both. | C | REPLICATED | other src file | ValveBrainData, IValveRandom, ValveDifficulty |
| `ValveSafeSpot` | class | `src/Utility/ValveReplica/ValvePushLane.cs:49` | Class; members: Result(), Pick(), TryGet(), Choose(), PreSnapGoal(). | S | REPLICATED | other src file | ValveBrainData, IValveRandom, ValveDifficulty |
| `Result` | record struct (nested) | `src/Utility/ValveReplica/ValvePushLane.cs:53` | 1..3 samples around S within 236 u; first safe AND reachable wins, else S itself. | C | REPLICATED | FirstBot |  |
| `ValveLaneFront` | class | `src/Utility/ValveReplica/ValvePushLane.cs:86` | Class; members: TryGet(), Result(), Choose(), PreSnapGoal(), FromStand(). | S | REPLICATED | other src file | ValveBrainData, IValveRandom, ValveDifficulty |
| `ValveStandPoint` | class | `src/Utility/ValveReplica/ValvePushLane.cs:101` | Class; members: Result(), Choose(), PreSnapGoal(), FromStand(), Evaluate(). | S | REPLICATED | own file only | ValveBrainData, IValveRandom, ValveDifficulty |
| `Source` | enum (nested) | `src/Utility/ValveReplica/ValvePushLane.cs:103` | Enum: FrontSide, FallbackPath, FallbackEnemyBase, None. | S | REPLICATED | FirstBot |  |
| `Result` | record struct (nested) | `src/Utility/ValveReplica/ValvePushLane.cs:104` | Data: Source, Point, Front, SideOffset, Unsnapped, Unknown. | S | REPLICATED | FirstBot |  |
| `ValveLaneGoal` | class | `src/Utility/ValveReplica/ValvePushLane.cs:124` | Class; members: PreSnapGoal(), Result(), FromStand(), Evaluate(). | S | REPLICATED | other src file | ValveBrainData, IValveRandom, ValveDifficulty |
| `Verdict` | enum (nested) | `src/Utility/ValveReplica/ValvePushLane.cs:130` | Enum: Push, PushLeg, Arrived, NoStand. | S | REPLICATED | FirstBot |  |
| `Result` | record struct (nested) | `src/Utility/ValveReplica/ValvePushLane.cs:131` | Unknown: a SafeSpot score was unread | C | REPLICATED | FirstBot |  |
| `ValveReplayTrooperJson` | record | `src/Utility/ValveReplica/ValveReplay.cs:10` | OFFLINE REPLAY (n1 14:1x): feed recorded per-bot frames from an existing run log into the replica's think (ValveShadow.Think, the same call the live observer makes) and e ... | C | DIAGNOSTIC | own file only |  |
| `ValveReplayFrame` | record | `src/Utility/ValveReplica/ValveReplay.cs:19` | Data record (members in body). | S | DIAGNOSTIC | own file only |  |
| `ValveReplayRow` | record | `src/Utility/ValveReplica/ValveReplay.cs:57` | Data record (members in body). | S | DIAGNOSTIC | own file only |  |
| `ValveReplay` | class | `src/Utility/ValveReplica/ValveReplay.cs:78` | Offline replay of logged rows through the hosted think. | R | DIAGNOSTIC | own file only | ValveRandom, Units, Hp, ValveReplayStructure |
| `ValveReplayEye` | class | `src/Utility/ValveReplica/ValveReplay.cs:165` | INTERPRETED: the bot's eye = its origin + 64 u (the observe row carries the origin only; Valve measures from the eye). | C | DIAGNOSTIC | own file only | ValveRandom, Units, Hp, ValveReplayStructure |
| `ValveReplayStructure` | record struct | `src/Utility/ValveReplica/ValveReplayHost.cs:14` | Offline replay HOSTING (n1 14:4x): facts the live shadow assumes, computed from recorded snapshots with the replica's own rules, so the replay scores Valve's ladder on ho ... | C | DIAGNOSTIC | FirstBot |  |
| `ValveReplayHero` | record struct | `src/Utility/ValveReplica/ValveReplayHost.cs:15` | Data: Handle, Team, Alive, Position, Lane. | S | DIAGNOSTIC | FirstBot |  |
| `ValveReplayTrooper` | record struct | `src/Utility/ValveReplica/ValveReplayHost.cs:16` | Data: Team, Alive, Position. | S | DIAGNOSTIC | FirstBot |  |
| `ValveReplayHosted` | record struct | `src/Utility/ValveReplica/ValveReplayHost.cs:17` | Data: LaneGoal, Verdict, OwnFront, EnemyFront, DefendBase, Note, StandDistance2D, Stand .... | S | DIAGNOSTIC | FirstBot |  |
| `ValveReplayHost` | class | `src/Utility/ValveReplica/ValveReplayHost.cs:18` | Hosts director facts for the replica: lane goal, front, defend dispatch, flags F and D. | R | REPLICATED | FirstBot | ValveLaneGoal, ValveFrontPoints, ValveLanePathTable, IValveSpotTests |
| `AllPass` | class (nested) | `src/Utility/ValveReplica/ValveReplayHost.cs:56` | Class; members: LaneOf(), Front(), DefendBase(), Host(). | S | DIAGNOSTIC | FirstBot | ValveLaneGoal, ValveFrontPoints, ValveLanePathTable, IValveSpotTests |
| `Zero` | class (nested) | `src/Utility/ValveReplica/ValveReplayHost.cs:89` | IValveRandom that always returns the lower bound, for deterministic offline defend dispatch. | R | DIAGNOSTIC | FirstBot | ValveLaneGoal, ValveFrontPoints, ValveLanePathTable, IValveSpotTests |
| `ValveRetentionPrev` | class | `src/Utility/ValveReplica/ValveRetentionPrev.cs:5` | n7 / n2 20:33 + 05:36 (2026.11.30): retention's inputs are Valve's state on the PREVIOUS server frame (class B), never row t's. | C | REPLICATED | FirstBot |  |
| `Entry` | record struct (nested) | `src/Utility/ValveReplica/ValveRetentionPrev.cs:7` | Data: Tick, Life, Enemy, Deadline, Dirty. | S | REPLICATED | FirstBot |  |
| `ValveLaneFlag` | enum | `src/Utility/ValveReplica/ValveRetreat.cs:11` | Spec 2 (n8 12:57, CORRECTED 13:02; 6882 ShouldRetreat 0x8075a0, RetreatChooser 0x81dc60), from the description only. | C | REPLICATED | other src file |  |
| `ValveRetreatInput` | record struct | `src/Utility/ValveReplica/ValveRetreat.cs:12` | Data: Health, MaxHealth, LaneFlag, DistanceToHome2D. | S | REPLICATED | own file only |  |
| `ValveRetreatDecision` | record struct | `src/Utility/ValveReplica/ValveRetreat.cs:24` | Data: Retreat, Schedule, Reason, HealthPercent, Threshold. | S | REPLICATED | other src file |  |
| `ValveRetreat` | class | `src/Utility/ValveReplica/ValveRetreat.cs:31` | Retreat trigger and walk-versus-zipline decision. | R | REPLICATED | other src file | ValveSchedule, ValveDifficulty |
| `ValveReturnSite` | record struct | `src/Utility/ValveReplica/ValveReturnIdol.cs:8` | Rule 13 RETURN_IDOL, hosted EXACTLY (n8 I-3 correction, 0x81e200): | C | REPLICATED | FirstBot |  |
| `ValveReturnIdol` | class | `src/Utility/ValveReplica/ValveReturnIdol.cs:9` | Class; members: Decide(). | S | REPLICATED | FirstBot |  |
| `ValveSubsystem` | enum | `src/Utility/ValveReplica/ValveRngStreams.cs:5` | n2 13:13: ONE IValveRandom PER BOT PER SUBSYSTEM, seeded from (match seed, bot, subsystem), so a change in one subsystem's draw count never shifts another's. | C | REPLICATED | FirstBot |  |
| `ValveRngStreams` | class | `src/Utility/ValveReplica/ValveRngStreams.cs:6` | Seeded random streams per bot and subsystem. | R | REPLICATED | FirstBot | IValveRandom, Aim, ValveRandom |
| `ValveProvenance` | enum | `src/Utility/ValveReplica/ValveRowContract.cs:11` | TIP16 ROW CONTRACT WRITER (n2 16:56 / 17:06; n9's identity.py STEP 0). | C | DIAGNOSTIC | FirstBot |  |
| `ValveInputRecord` | record struct | `src/Utility/ValveReplica/ValveRowContract.cs:12` | Data: Name, Value, Source, From, Note. | S | DIAGNOSTIC | FirstBot |  |
| `ValveRowContractInput` | record | `src/Utility/ValveReplica/ValveRowContract.cs:13` | Data record (members in body). | S | DIAGNOSTIC | other src file |  |
| `ValveRowContract` | class | `src/Utility/ValveReplica/ValveRowContract.cs:34` | Writes and validates replica row provenance for rule (A) scoring. | R | DIAGNOSTIC | FirstBot | ValveInputMode, ValveSchedule, ValveSchedules |
| `ValveRowContractFixture` | class | `src/Utility/ValveReplica/ValveRowContractFixture.cs:6` | Writer-generated fixtures for n9's identity.py STEP 0 (n2 17:06). | C | DIAGNOSTIC | own file only | ValveProvenance, ValveInputRecord, ValveInputMode, ValveRowContractInput |
| `ValveSpotKind` | enum | `src/Utility/ValveReplica/ValveSafeSpotScore.cs:18` | SafeSpot tests EXACT (n8 19:51, 0x80b9e0 / 0x80aff0 / 0x823360; | C | REPLICATED | FirstBot |  |
| `ValveThreatUnit` | record struct | `src/Utility/ValveReplica/ValveSafeSpotScore.cs:19` | Data: Id, Team, Health, Origin, BoundsMin, BoundsMax, Kind, Alive .... | S | REPLICATED | FirstBot |  |
| `ValveSafeSpotWorld` | record | `src/Utility/ValveReplica/ValveSafeSpotScore.cs:20` | Data: Team, OwnMaxHealth, Units. | S | REPLICATED | FirstBot |  |
| `ValveSafeSpotScore` | class | `src/Utility/ValveReplica/ValveSafeSpotScore.cs:27` | SafeSpot scoring internals; used by exact spot tests. | R | REPLICATED | own file only | Units, IValveSpotTests |
| `ValveExactSpotTests` | class | `src/Utility/ValveReplica/ValveSafeSpotScore.cs:88` | The exact tests for ValveSafeSpot.Pick: Begin gathers the threat list around S' under both z-band readings; | C | REPLICATED | other src file | Units, IValveSpotTests |
| `ValveBrainFacts` | record | `src/Utility/ValveReplica/ValveScheduleLadder.cs:7` | SelectSchedule (spec 1, n8 12:57; 6882 0x864390): a STRICT first-match ladder. | C | REPLICATED | other src file |  |
| `ValveLatch` | enum | `src/Utility/ValveReplica/ValveScheduleLadder.cs:28` | the retreat latch, brain +0x1720 | C | REPLICATED | other src file |  |
| `ValveRowResult` | record struct | `src/Utility/ValveReplica/ValveScheduleLadder.cs:29` | Data: Fires, Schedule, Latch. | S | REPLICATED | own file only |  |
| `ValveLadderRow` | record struct | `src/Utility/ValveReplica/ValveScheduleLadder.cs:35` | Data: Rule, Eval. | S | REPLICATED | own file only |  |
| `ValveSelection` | record struct | `src/Utility/ValveReplica/ValveScheduleLadder.cs:39` | Data: Schedule, Rule, UnknownSkipped, Latch. | S | REPLICATED | other src file |  |
| `ValveScheduleLadder` | class | `src/Utility/ValveReplica/ValveScheduleLadder.cs:40` | The decoded SelectSchedule rules 01-18 in order. | R | REPLICATED | FirstBot | ValveSchedule, ValveRetreatDecision |
| `ValveTaskStatus` | enum | `src/Utility/ValveReplica/ValveScheduler.cs:16` | The CAI scheduling loop (public Source CAI semantics; n6), with n8's 13:29 cadence decode (element 2): | C | REPLICATED | FirstBot |  |
| `ValveScheduleEnd` | enum | `src/Utility/ValveReplica/ValveScheduler.cs:17` | Enum: None, Completed, Failed, Interrupted. | S | REPLICATED | FirstBot |  |
| `ValveCondition` | enum | `src/Utility/ValveReplica/ValveScheduler.cs:20` | Condition bits (n8 13:29; names from their initializers). HealthCritical, ObjectiveLost and OutOfAmmo appear in interrupt sets but have NO setter on 6882: | C | REPLICATED | FirstBot |  |
| `ValveReevaluateFlag` | class | `src/Utility/ValveReplica/ValveScheduler.cs:31` | GatherConditions (0x8256c0, every think), from host facts. REEVALUATE: | C | REPLICATED | other src file | ValveSchedule, ValveTask, ValveSchedules, ValveScheduleLadder |
| `ValveConditionFacts` | record struct | `src/Utility/ValveReplica/ValveScheduler.cs:37` | Data: ReevaluatePending, GroundDashing, AirDashing, ZiplineUsable, Silenced, HoldingIdol. | S | REPLICATED | FirstBot |  |
| `ValveConditions` | class | `src/Utility/ValveReplica/ValveScheduler.cs:38` | Class; members: Gather(), ValveSchedulerStep(), ValveTaskInputs(), Status(), Tick(). | S | REPLICATED | FirstBot | ValveSchedule, ValveTask, ValveSchedules, ValveScheduleLadder |
| `ValveSchedulerStep` | record struct | `src/Utility/ValveReplica/ValveScheduler.cs:51` | Data: Schedule, TaskIndex, Task, Ended, Previous, Rule. | S | REPLICATED | own file only |  |
| `ValveTaskInputs` | record struct | `src/Utility/ValveReplica/ValveScheduler.cs:61` | I-10 (n8 18:53): PUSH_LANE's task semantics. GET_PATH_TO_LOCATION (tolerance 100): | C | REPLICATED | FirstBot |  |
| `ValveTaskSemantics` | class | `src/Utility/ValveReplica/ValveScheduler.cs:62` | Class; members: Status(), Tick(). | S | REPLICATED | FirstBot | ValveSchedule, ValveTask, ValveSchedules, ValveScheduleLadder |
| `ValveScheduler` | class | `src/Utility/ValveReplica/ValveScheduler.cs:77` | CAI schedule and task loop with interrupts; Tick and WouldEnd. | R | REPLICATED | FirstBot | ValveSchedule, ValveTask, ValveSchedules, ValveScheduleLadder |
| `ValveTask` | enum | `src/Utility/ValveReplica/ValveSchedules.cs:6` | N5_VALVE_REPLICA schedule VOCABULARY (owner n4 per n2 13:02; first authored by n6). | C | REPLICATED | other src file |  |
| `ValveSchedule` | enum | `src/Utility/ValveReplica/ValveSchedules.cs:12` | Enum (values on following lines). | S | REPLICATED | FirstBot |  |
| `ValveSchedules` | class | `src/Utility/ValveReplica/ValveSchedules.cs:20` | Schedule task lists and native names. | R | REPLICATED | FirstBot | ValveCondition |
| `ValveShadowObservation` | record struct | `src/Utility/ValveReplica/ValveShadow.cs:17` | N5_VALVE_REPLICA SHADOW (n1 13:31 GO; log only). Each think, in observe mode (Valve's brain drives), the replica computes the schedule ITS ladder would pick from the same ... | C | DIAGNOSTIC | FirstBot |  |
| `ValveShadowAssumption` | record struct | `src/Utility/ValveReplica/ValveShadow.cs:72` | Data: Rule, Input, Value, Why. | S | DIAGNOSTIC | own file only |  |
| `ValveShadowResult` | record struct | `src/Utility/ValveReplica/ValveShadow.cs:73` | Data: Strict, Assumed, Assumptions. | S | DIAGNOSTIC | FirstBot |  |
| `ValveShadow` | class | `src/Utility/ValveReplica/ValveShadow.cs:82` | Evaluates the replica ladder in STRICT and ASSUMED readings; log-only shadow pick. | R | REPLICATED | FirstBot | ValveBrainFacts, ValveRetreat, ValveZipFromBase, ValveEnemyPick |
| `ValveShadowRow` | record struct | `src/Utility/ValveReplica/ValveShadowScore.cs:8` | Shadow scoring (n2 13:38): replica-vs-Valve agreement is scored ONLY at Valve's re-selection instants (the rows the observer marks reselect=true: | C | DIAGNOSTIC | other src file |  |
| `ValveShadowTally` | class | `src/Utility/ValveReplica/ValveShadowScore.cs:10` | Class; members: Score(). | S | DIAGNOSTIC | own file only |  |
| `ValveShadowScoreReport` | class | `src/Utility/ValveReplica/ValveShadowScore.cs:11` | Class; members: Score(). | S | DIAGNOSTIC | own file only |  |
| `ValveShadowScore` | class | `src/Utility/ValveReplica/ValveShadowScore.cs:20` | Offline scoring of shadow agreement. | R | DIAGNOSTIC | own file only |  |
| `ValveShopPath` | enum | `src/Utility/ValveReplica/ValveShopAndAbilities.cs:7` | RVAs (6882, n8 spec 6/7): shop think 0x858a40 (siblings 0x859130, 0x877d20), item resolve 0xfad9f0, eligibility 0xc71da0, excluded 0x55d7a0, blocked 0x55d9f0, buy-now 0xc ... | C | REPLICATED | own file only |  |
| `ValveShopItem` | record struct | `src/Utility/ValveReplica/ValveShopAndAbilities.cs:9` | Spec 6 as UPDATED 13:41 (CORE). Unknown helpers arrive as host booleans; null fails closed. | C | REPLICATED | own file only |  |
| `ValveBuyNowFacts` | record struct | `src/Utility/ValveReplica/ValveShopAndAbilities.cs:10` | Data: Field78IsOne, C6f0f0, Controller864e30, C626c0, Check8650c0. | S | REPLICATED | own file only |  |
| `ValveShopChoice` | record struct | `src/Utility/ValveReplica/ValveShopAndAbilities.cs:11` | Data: Item, Path, Candidates, MinimumTier, BuyNow, Reason. | S | REPLICATED | own file only |  |
| `ValveShop` | class | `src/Utility/ValveReplica/ValveShopAndAbilities.cs:12` | Replica shop gate and item choice; not referenced by FirstBot. | R | REPLICATED | own file only | ValveDifficulty, IValveRandom, ValveReevaluateFlag, ValveAbilityRule |
| `ValveAbilityOption` | record struct | `src/Utility/ValveReplica/ValveShopAndAbilities.cs:55` | Data: Slot, CanCast, InRange, TargetValid. | S | REPLICATED | own file only |  |
| `ValveAbilityChoice` | record struct | `src/Utility/ValveReplica/ValveShopAndAbilities.cs:56` | Data: Slot, Candidates, Reason. | S | REPLICATED | own file only |  |
| `ValveAbilityChooser` | class | `src/Utility/ValveReplica/ValveShopAndAbilities.cs:57` | Replica ability chooser; not referenced by FirstBot. | R | REPLICATED | own file only | ValveDifficulty, IValveRandom, ValveReevaluateFlag, ValveAbilityRule |
| `ValveTargetClass` | enum | `src/Utility/ValveReplica/ValveTargeting.cs:5` | RVAs (6882, n8 02.50): ChooseEnemy 0x5e7ba0, ShouldChooseNewEnemy 0xd66090, BestEnemy 0xd47310, candidate builder 0xd51360, sort 0xd43790/0xd45350, PriorityEvaluator 0x82 ... | C | REPLICATED | own file only |  |
| `ValvePriorityInput` | record struct | `src/Utility/ValveReplica/ValveTargeting.cs:6` | Data record (members in body). | S | REPLICATED | own file only |  |
| `ValvePriority` | class | `src/Utility/ValveReplica/ValveTargeting.cs:17` | Priority (n8 02.50 "PriorityEvaluator"). Unknown-meaning predicates (F(bot,4)>10, the lane flags, the pawn special state, +0xec4) are inputs, not guesses. | C | REPLICATED | own file only | ValveDifficulty, ValveBrainData, ValveUnitKind, LaneStructure |
| `ValveCandidate` | record struct | `src/Utility/ValveReplica/ValveTargeting.cs:53` | Data: Handle, DistanceSquared, Priority, LosWithinRange. | S | REPLICATED | own file only |  |
| `ValveEnemyChooser` | class | `src/Utility/ValveReplica/ValveTargeting.cs:54` | Alternative enemy chooser; not referenced by FirstBot. | R | REPLICATED | own file only | ValveDifficulty, ValveBrainData, ValveUnitKind, LaneStructure |
| `ValveMemoryEntry` | record struct | `src/Utility/ValveReplica/ValveTargeting.cs:95` | D2 (n8 17:57; n2 17:59 ruling): Valve's picker has NO line-of-sight test and NO range cap. | C | REPLICATED | FirstBot |  |
| `ValveEnemyPick` | record struct | `src/Utility/ValveReplica/ValveTargeting.cs:100` | Data: Handle, Reason, Candidates, BaselineEstablished. | S | REPLICATED | other src file |  |
| `ValveSortKey` | record struct | `src/Utility/ValveReplica/ValveTargeting.cs:105` | Data: Handle, Priority, Dist2, MemoryIndex. | S | REPLICATED | other src file |  |
| `ValveEnemyPicker` | class | `src/Utility/ValveReplica/ValveTargeting.cs:106` | Replica enemy pick over a memory list with validity gates. | R | REPLICATED | FirstBot | ValveDifficulty, ValveBrainData, ValveUnitKind, LaneStructure |
| `ValveEnemyRetention` | class | `src/Utility/ValveReplica/ValveTargeting.cs:157` | n8 18:33 (A): Valve re-picks only when ShouldChooseNewEnemy holds: | C | REPLICATED | other src file | ValveDifficulty, ValveBrainData, ValveUnitKind, LaneStructure |
| `ValveMemoryResolve` | class | `src/Utility/ValveReplica/ValveTargeting.cs:179` | The captured memory (handle, lastSeen; n8 18:02) resolved to picker entries by the host. | C | REPLICATED | FirstBot | ValveDifficulty, ValveBrainData, ValveUnitKind, LaneStructure |
| `ValveUnitKind` | enum | `src/Utility/ValveReplica/ValveUnits.cs:8` | Host unit facts (n8 14:40 host-input checklist points 12, 32 and 41: | C | REPLICATED | FirstBot |  |
| `ValveUnitFact` | record struct | `src/Utility/ValveReplica/ValveUnits.cs:9` | Data: Handle, Team, Lane, Position, Health, Kind, Dormant, SeenByTeam. | S | REPLICATED | FirstBot |  |
| `ValveCandidateStates` | record | `src/Utility/ValveReplica/ValveUnits.cs:15` | The modifier states the validity virtual 0xd56e70 tests (Deadworks EModifierState values, n8 17:57). | C | REPLICATED | FirstBot |  |
| `ValveUnits` | class | `src/Utility/ValveReplica/ValveUnits.cs:16` | Unit facts and the defend-base census. | R | REPLICATED | FirstBot | ValveEnemyUnit |
| `ValveZipFromBase` | class | `src/Utility/ValveReplica/ValveZipFromBase.cs:12` | Rule 12 USE_ZIPLINE_FROM_BASE, hosted (n8 18:19, ZipFromBase 0x81e3f0; | C | REPLICATED | FirstBot |  |
| `ValveZipNode` | record struct | `src/Utility/ValveReplica/ValveZiplineFinder.cs:11` | D1 hosting (n8 17:58 spec): the RETREAT_ZIPLINE upgrade's node finder and reachability, re-described (no code copied). | C | REPLICATED | FirstBot |  |
| `ValveZipFinding` | record struct | `src/Utility/ValveReplica/ValveZiplineFinder.cs:15` | Data: Node, Reachable, Note. | S | REPLICATED | FirstBot |  |
| `ValveZiplineFinder` | class | `src/Utility/ValveReplica/ValveZiplineFinder.cs:16` | Zipline node finder and reachability facts. | R | REPLICATED | FirstBot | Capability |
| `ValveZiplineData` | class | `src/Utility/ValveReplica/ValveZiplineTasks.cs:7` | Zipline use in schedules (coverage rows 12-14), from n8's 04.16 doc section (b) and mails 04:30 / 04:37 (6882 bodies SAME as 6875). | C | REPLICATED | FirstBot | ValveTaskStatus, ReplicaKeys, ReplicaCommand, ValveAim |
| `ValveAttachState` | enum | `src/Utility/ValveReplica/ValveZiplineTasks.cs:24` | Enum: None, AwaitingTether, Latched, Attached. | S | REPLICATED | other src file |  |
| `ValveZiplineHoldGate` | class | `src/Utility/ValveReplica/ValveZiplineTasks.cs:29` | Input handler 0x4999e0 + hold gate 0x4b7a60 (04:37 correction): | C | REPLICATED | own file only | ValveTaskStatus, ReplicaKeys, ReplicaCommand, ValveAim |
| `ValveKeyEdges` | class | `src/Utility/ValveReplica/ValveZiplineTasks.cs:43` | A press is HELD plus CHANGED (the edge trap): only a not-held -> held transition is fresh. | C | REPLICATED | own file only | ValveTaskStatus, ReplicaKeys, ReplicaCommand, ValveAim |
| `ValveZiplineTasks` | class | `src/Utility/ValveReplica/ValveZiplineTasks.cs:48` | Replica zipline task execution; not referenced by FirstBot. | R | REPLICATED | own file only | ValveTaskStatus, ReplicaKeys, ReplicaCommand, ValveAim |
| `ValveZipTaskResult` | record struct | `src/Utility/ValveReplica/ValveZiplineTasks.cs:84` | n8 spec 10 (_scratch/valve-replica/spec/2026.11.28-13.47_spec_valve-zipline-tasks.md): | C | REPLICATED | own file only |  |
| `ValveZiplineTaskStatus` | class | `src/Utility/ValveReplica/ValveZiplineTasks.cs:85` | Class; members: WaitToUse(), Execute(), StatusFor(). | S | REPLICATED | own file only | ValveTaskStatus, ReplicaKeys, ReplicaCommand, ValveAim |
| `ValveStuckTaskBridge` | class | `src/Utility/ValveReplica/ValveZiplineTasks.cs:129` | The replica's substitute for Valve's major-escape teleport (coverage row 26: | C | REPLICATED | own file only | ValveTaskStatus, ReplicaKeys, ReplicaCommand, ValveAim |