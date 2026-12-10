**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs-r4-2026-12-03-17-15
**Created:** 2026.12.03-18.46
**Updated:** 2026.12.03-19.45
**Purpose:** Provide the full manifest of the original Markdown records identified for Deadlock bot engineering.
**Audience:** The attending developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root)

```tags
RM.doc.kind: reference
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), consolidating the existing documentation under USER’s eight-page instruction
RM.prov.grounding: File-by-file inventory of canonical Deadlock engineering collections, original Markdown purpose/type fields and work-item titles; no source-record bodies changed.
```

## Recap

Alphalisk records distinguish intent, research, plans, specifications, implementation state and work items. D02 highlights ten starting files. The original development workspace and the exported project package are separate locations.

# Deadlock bot engineering records: full manifest

This manifest covers the canonical engineering record collections below. It leaves out scratch/worktree copies, general framework development, viewer and reader setup, and the rewritten web-portal chapters. Original filenames and record types are retained; the purpose column summarizes each record’s own stated purpose or title.

## Intent, plans and investigations at the workspace root

Paths are relative to the original development workspace.

| Record | Type | Purpose |
|---|---|---|
| <code>2026.11.24-18.34_user-thinking_deadlock-bot-project.md</code> | user-thinking | State a concise interpretation of USER&#x27;s Deadlock bot intent, persona, user stories and implementation approach for correction. |
| <code>2026.11.24-18.46_helper_deadlock-bot-glossary.md</code> | helper | Keep the agreed Deadlock bot terminology and its project application in one running glossary. |
| <code>2026.11.24-18.48_user-thinking_deadlock-bot-project.md</code> | user-thinking | Express USER&#x27;s clarified goal, player persona, user stories and development approach for further correction. |
| <code>2026.11.24-19.02_research_dota-bot-scripting-reference.md</code> | research | Preserve and explain the complete linked Dota bot scripting reference as a critical technical source for the Deadlock bot project. |
| <code>2026.11.24-19.08_edex_deadlock-bot-sources.md</code> | edex | Index the supplied project references, record exactly what was read, and preserve source lookup and boot-load guidance. |
| <code>2026.11.24-19.16_research_dota-bot-api-freshness.md</code> | research | Verify the freshness and scope of the available Dota bot API references before treating them as a complete current interface. |
| <code>2026.11.24-20.07_research_deadlock-native-framework-gaps.md</code> | research | Compare Valve-native exposure, Deadworks and Modlock against full bot control, pathing and ingest, identifying structural constraints and unresolved evidence. |
| <code>2026.11.24-20.07_research_deadworks-bot-interface-reference.md</code> | research | Document Deadworks bot, state, navigation and server interfaces with pinned source evidence and implementation sequences. |
| <code>2026.11.24-20.07_research_modlock-bot-interface-reference.md</code> | research | Document Modlock host, sandbox, bot controls and observation interfaces with versioned source evidence and implementation sequences. |
| <code>2026.11.24-20.16_research_deadlock-native-client-server-reference.md</code> | research | Explain native native/framework exposure, setup and API usage with pinned source locations, examples, lifetimes and intrinsic constraints. |
| <code>2026.11.24-20.16_research_deadworks-framework-implementation-reference.md</code> | research | Explain deadworks native/framework exposure, setup and API usage with pinned source locations, examples, lifetimes and intrinsic constraints. |
| <code>2026.11.24-20.16_research_modlock-framework-implementation-reference.md</code> | research | Explain modlock native/framework exposure, setup and API usage with pinned source locations, examples, lifetimes and intrinsic constraints. |
| <code>2026.11.24-20.36_research_deadlock-native-client-server-reference.md</code> | research | Explain native engine/framework exposure, setup and API usage with pinned source locations, examples, lifetimes and intrinsic constraints. |
| <code>2026.11.24-20.36_research_deadworks-framework-implementation-reference.md</code> | research | Explain deadworks native/framework exposure, setup and API usage with pinned source locations, examples, lifetimes and intrinsic constraints. |
| <code>2026.11.24-20.36_research_modlock-framework-implementation-reference.md</code> | research | Explain modlock native/framework exposure, setup and API usage with pinned source locations, examples, lifetimes and intrinsic constraints. |
| <code>2026.11.24-21.01_user-thinking_deadlock-meta.md</code> | user-thinking | First-pass Deadlock meta as the behavioral foundation for bot implementation and SME refinement. |
| <code>2026.11.24-21.12_research_deadlock-meta-framework-gaps.md</code> | research | Compare USER&#x27;s Deadlock meta observations and actions with the pinned Deadworks, Modlock and native references; prioritize n5&#x27;s Deadworks implementation gaps without conflating source coverage, runtime evidence or undefined requirements. |
| <code>2026.11.25-00.28_user-thinking_deadlock-roaming-rules.md</code> | user-thinking | Six clarified roaming rules and their precedence over the earlier phase-transition defaults. |
| <code>2026.11.25-20.32_user-thinking_developing-architecture-and-strategy.md</code> | user-thinking | Approach to researching, developing and testing an architecture that can support the whole bot project. |
| <code>2026.11.25-20.32_user-thinking_why-reactive-utility.md</code> | user-thinking | Architectural rationale for reactive utility and the roles of state, behavior trees and heuristics. |
| <code>2026.11.26-00.33_user-thinking_command-strategy-exploration-and-debt.md</code> | user-thinking | Standing command strategy for n1 and n2: exploration of what is viable, and disciplined use of imperfect working solutions. |
| <code>2026.11.26-01.35_research_custom-aim-sight-candidate.md</code> | research | Present the isolated custom aiming and firing candidate for review. |
| <code>2026.11.26-01.42_research_run6-combat-admission-diagnosis.md</code> | research | Separate run-6 evidence from hypotheses and provide a bounded diagnostic candidate. |
| <code>2026.11.26-01.44_research_shared-planning-firing-sight-ready.md</code> | research | Present one shared planning and firing sight implementation for run-7 review. |
| <code>2026.11.26-02.49_research_run8-structure-danger-ready.md</code> | research | Present the run8 soft structure-danger implementation and validation for review. |
| <code>2026.11.26-03.43_user-thinking_overnight-goals-and-jank.md</code> | user-thinking | Overnight goals (2026.11.26, 03:20 to 12:00), the jank doctrine and the stretch target, so every agent works to the same bar. |
| <code>2026.11.26-03.47_user-thinking_ci-amended.md</code> | user-thinking | Amended CI (commander&#x27;s intent). |
| <code>2026.11.26-16.43_user-thinking_tower-damage-net-value.md</code> | user-thinking | Ruling that bots may take tower damage when the trade is worth it, which replaces the &quot;zero tower hits&quot; gate. |
| <code>2026.11.26-16.58_user-thinking_amber-our-walking.md</code> | user-thinking | Direction that Amber uses our own walking (movement executor) in future runs, and that each watchable run contrasts one factor between the teams. |
| <code>2026.11.26-17.35_user-thinking_modular-bot-architecture.md</code> | user-thinking | Modular bot architecture (perception, reactive utility, movement and aim modules with swappable adapters), the research behind it, and the current code&#x27;s violations. |
| <code>2026.11.26-17.39_plan_modular-bot-implementation.md</code> | plan | Plan an incremental separation of perception, utility, movement and aim with replaceable implementations. |
| <code>2026.11.26-17.39_reference_csharp-modular-design.md</code> | reference | General C# guidance for modular systems, contracts, initialization, dependency management and efficient execution. |
| <code>2026.11.26-17.40_plan_modular-bot-refactor.md</code> | plan | The implementation plan for the modular bot. It covers perception, utility, movement and aim, plus their swappable adapters: module boundaries, repository layout, refactor order, and how the held fixes re-land. |
| <code>2026.11.26-17.42_reference_csharp-modular-bot-practice.md</code> | reference | C# best practice for modularising and initialising the bot (perception, reactive utility, movement, aim and their adapters): contracts, inversion of control, dependency injection, data models and versioning. |
| <code>2026.11.26-17.48_plan_replay-harness-step-zero.md</code> | plan | Design step 0&#x27;s offline replay and equivalence gate, with honest coverage and cost. |
| <code>2026.11.26-18.13_research_utility-input-coverage-runs43-48.md</code> | research | Measure recorded utility-input coverage at actual completed decision ticks in runs43–48. |
| <code>2026.11.26-18.18_brief_user-decisions-modular-refactor.md</code> | brief | A one-page brief of the three decisions USER needs to make before the modular refactor can start, each with a recommendation, its consequence and the time it adds. |
| <code>2026.11.26-19.04_plan_run49-full-input-recording.md</code> | plan | Hold RUN49 for n2 review with unchanged run48 behavior and full decision-boundary recording. |
| <code>2026.11.26-19.30_plan_golden-contracts-seam-migration.md</code> | plan | Keep one frozen behavioral reference across controller extraction and the moved modules. |
| <code>2026.11.27-00.05_report_jank-walkthrough-draft.md</code> | report | Give USER a noon-review walkthrough of observed jank, held remedies and the live proof still owed. |
| <code>2026.11.27-01.56_helper_no-file-hashing-for-launches.md</code> | helper | Ruling that we expressly abstain from file hashing on server staging and launch, and why hashing does not fit this project. |
| <code>2026.11.27-02.15_helper_noon-one-page-report.md</code> | helper | One-page noon report for USER against the locked CI: can the bots end the game, what has been blacklisted, what has run live, and what needs USER&#x27;s call. It is updated after each live run. |
| <code>2026.11.27-03.22_user-thinking_deadlock-phase-meta-fab.md</code> | user-thinking | USER&#x27;s phase meta for the reactive utility, written in FAB: which phase a hero is in, where is safe, and which options each phase opens. |
| <code>2026.11.27-03.34_user-thinking_ci-fab-meta-return.md</code> | user-thinking | Lock in USER&#x27;s CI for the return around midday on 2026.11.27: the FAB phase meta implemented as the reactive utility brain, able to end the game. |
| <code>2026.11.27-03.48_user-thinking_prescribed-item-build.md</code> | user-thinking | Prescribed item build. Every bot hero buys it, in the same order, left to right. |
| <code>2026.11.27-04.46_helper_jank-walkthrough-noon.md</code> | helper | Noon jank walkthrough for USER, updated with tonight&#x27;s live facts: what still looks wrong, why, and what has fixed it. |
| <code>2026.11.27-06.29_helper_noon-one-page-report.md</code> | helper | One-page noon report for USER against the locked CI and the 04:01 acceptance bar, covering runs 60 to 68. |
| <code>2026.11.27-09.15_helper_noon-one-page-report.md</code> | helper | One-page noon report for USER against the locked CI and the 04:01 acceptance bar (runs 60 to 82), with the detail in an appendix. |
| <code>2026.11.27-13.08_user-thinking_sticky-jungle-camp-completion.md</code> | user-thinking | Requested future jungle-camp completion preference while observing RUN 90; no immediate implementation. |
| <code>2026.11.27-13.18_user-thinking_active-casts-off-passives-retained.md</code> | user-thinking | Record USER proposed next direction: suppress active casts while retaining passive ability unlocks. |
| <code>2026.11.27-13.20_user-thinking_deadlock-phase-meta-fab.md</code> | user-thinking | Fresh USER-amended FAB phase meta: add running the Urn to ROAMING and defending the base to ENDING. |
| <code>2026.11.27-14.08_user-thinking_replay-tuning-oscillation-and-kill-preference.md</code> | user-thinking | Replay-review tuning rulings: the side-camp oscillation in run 88, and the stickiness and kill-preference rules that fix it. |
| <code>2026.11.27-14.20_helper_deadlock-lane-glossary.md</code> | helper | Define team-relative lane names and USER&#x27;s behaviour-review terms for replay review and bot testing. |
| <code>2026.11.27-14.42_user-thinking_deadlock-phase-meta-fab.md</code> | user-thinking | Fresh USER-amended FAB phase meta: any T3 at half health also opens ENDING (on top of the 13.20 revision: the Urn in ROAMING and defending the base in ENDING). |
| <code>2026.11.27-20.12_helper_valve-only-baseline-findings.md</code> | helper | Record what the Valve-only baseline (run 100) showed about our utility: games 2 to 3 times longer, far more escaping, far less fighting and tower pressure. |
| <code>2026.11.27-22.54_user-thinking_test-run-speed.md</code> | user-thinking | Ruling on the server speed for test runs. |
| <code>2026.11.27-23.02_user-thinking_curse-wave-and-plinth.md</code> | user-thinking | Rulings on curse-wave evacuation and the shrine plinth position, given while watching run 104. |
| <code>2026.11.28-03.55_user-thinking_ci-option-b-homebrew-brain-mvp.md</code> | user-thinking | Option B: the MVP deliverable, the reactive utility requirements, how they relate to the engine, Deadworks and the decompile, and the deadline. |
| <code>2026.11.28-07.15_helper_demo-one-pager-mvp.md</code> | helper | One page for USER at the 13:30 demo: what the Option B build does against the MVP, what to watch, the known gaps and the open decisions. |
| <code>2026.11.28-12.52_user-thinking_valve-brain-replica.md</code> | user-thinking | Ruling that a faithful homebrew replica of Valve&#x27;s brain supersedes all other work. |
| <code>2026.11.30-05.29_missive_n1_replica-control-push.md</code> | missive | N1&#x27;s tasking to the bound team for USER&#x27;s 12:45 {tz} objective: the Valve-brain replica genuinely controlling the bots. |
| <code>2026.11.30-05.33_plan_replica-control-design.md</code> | plan | One-page design of REPLICA_CONTROL, the mode in which the replica&#x27;s schedule, task, goal point and enemy drive the bot, written before any code for n1 and n2 to rule on. |
| <code>2026.11.30-06.51_helper_replica-control-code-path-guide.md</code> | helper | A one-page reading-order guide to the code that lets the Valve-brain replica control the bots, for USER&#x27;s 12:00 report. |
| <code>2026.11.30-06.58_helper_rule-a-standing-runs-154-161.md</code> | helper | One-page standing of rule (A) across runs 154 to 161 for the 12:00 report to USER. |
| <code>2026.11.30-06.59_helper_rule-a-standing-runs-154-161.md</code> | helper | One-page standing of rule (A) across runs 154 to 161 for the 12:00 report to USER. |
| <code>2026.11.30-07.00_helper_rule-a-standing-runs-154-161-r3.md</code> | helper | One-page standing of rule (A) across runs 154 to 161 for the 12:00 report to USER. |
| <code>2026.11.30-07.14_helper_replica-control-code-path-guide-53595ef.md</code> | helper | One-page guide to the code that lets the Valve-brain replica control the bots, written against n6&#x27;s final seating tip. |
| <code>2026.11.30-07.23_helper_replica-control-code-path-guide-53595ef-v2.md</code> | helper | One-page guide to the code that lets the Valve-brain replica control the bots, written against n6&#x27;s final seating tip. |
| <code>2026.11.30-07.23_helper_report-1200-evidence-rule-a-half-page-r2.md</code> | helper | Half-page evidence and rule (A) section for the 12:00 report to USER, honest standing first. |
| <code>2026.11.30-07.23_helper_report-1200-evidence-rule-a-half-page.md</code> | helper | Half-page evidence and rule (A) section for the 12:00 report to USER, honest standing first. |
| <code>2026.11.30-07.23_helper_report-how-to-read-the-code-half-page.md</code> | helper | A half page for n1 to lift into the 12:00 report: how a reader should approach the replica-control code. |
| <code>2026.11.30-07.58_helper_report-how-to-read-the-code-half-page-r2.md</code> | helper | A half page for n1 to lift into the 12:00 report: how a reader should approach the replica-control code. |
| <code>2026.11.30-08.44_helper_rule-a-standing-and-control-runs-168-173.md</code> | helper | One page for the 12:00 report: rule (A) identity standing and the run 168-173 control picture, kept apart. |
| <code>2026.11.30-08.55_helper_rule-a-standing-and-control-runs-168-173-r2.md</code> | helper | One page for the 12:00 report: rule (A) identity standing and the run 168-173 control picture, kept apart. |
| <code>2026.11.30-08.57_helper_rule-a-standing-and-control-runs-168-174.md</code> | helper | One page for the 12:00 report: rule (A) identity standing and the run 168-174 control picture, kept apart. |
| <code>2026.11.30-09.02_helper_rule-a-standing-and-control-runs-168-174-r2.md</code> | helper | One page for the 12:00 report: rule (A) identity standing and the run 168-174 control picture, kept apart. |
| <code>2026.11.30-09.13_helper_rule-a-standing-and-control-runs-168-175.md</code> | helper | One page for the 12:00 report: rule (A) identity standing and the run 168-174 control picture, kept apart. |
| <code>2026.11.30-09.28_helper_rule-a-standing-and-control-runs-168-176.md</code> | helper | One page for the 12:00 report: rule (A) identity standing and the run 168-174 control picture, kept apart. |
| <code>2026.11.30-09.44_helper_rule-a-standing-and-control-runs-168-177.md</code> | helper | One page for the 12:00 report: rule (A) identity standing and the run 168-174 control picture, kept apart. |
| <code>2026.11.30-09.55_helper_rule-a-standing-and-control-runs-168-177-r3.md</code> | helper | One page for the 12:00 report: rule (A) identity standing and the run 168-174 control picture, kept apart. |
| <code>2026.11.30-10.10_helper_rule-a-standing-and-control-runs-168-179-stopped.md</code> | helper | One page for the 12:00 report: rule (A) identity standing and the run 168-174 control picture, kept apart. |
| <code>2026.11.30-11.08_helper_rule-a-standing-and-control-runs-168-182.md</code> | helper | One page for the 12:00 report: rule (A) identity standing and the run 168-174 control picture, kept apart. |
| <code>2026.11.30-11.09_helper_feature-matrix-valve-bot-vs-replica.md</code> | helper | Feature matrix of everything Valve&#x27;s bot does, by module and routine, against what our replica implements, what is tested in game, how hard each part is and how much remains, requested by USER at 11:02. |
| <code>2026.11.30-13.58_user-thinking_valve-code-yes-brain-benchmark-only.md</code> | user-thinking | Ruling that Valve&#x27;s execution code may be reused but Valve&#x27;s brain may run only as a benchmark after the replica directive. |
| <code>2026.11.30-14.16_user-thinking_valve-adoptable-native-cpp.md</code> | user-thinking | Goal that the bot be written as native C++ in Valve&#x27;s own style, on Valve&#x27;s infrastructure, so Valve could adopt it with minimal vetting. |

## Reactive utility architecture

Folder: `2026.11.25-20.37_effort_reactive-utility-architecture`.

| Record | Type | Purpose |
|---|---|---|
| <code>00_README.md</code> | index | Reactive utility architecture effort |
| <code>architecture/2026.11.25-21.00_reference_reactive-utility-architecture.md</code> | reference | The end-to-end reference architecture and implementation guide for the Deadlock bot&#x27;s decision layer, built on phase-A research, the meta breakdown and the environment inventory. |
| <code>architecture/2026.11.25-21.06_review_n2-attack-on-architecture-draft-1.md</code> | review | N2&#x27;s adversarial phase-B review of reference architecture draft 1, ranked by severity, checked against the meta breakdown (including §10 continuous parameters), the environment references and n2&#x27;s six R4 gaps. |
| <code>architecture/2026.11.25-21.07_review_n5-implementer-draft-2.md</code> | review | Review draft 2 for implementability, specify missing contracts and a 256-byte trace layout, and order a broad first prototype. |
| <code>architecture/2026.11.25-21.20_reference_reactive-utility-architecture-v2.md</code> | reference | Consolidated draft 2 of the reference architecture and implementation guide for the Deadlock bot&#x27;s decision layer, folding in every phase-B review. |
| <code>architecture/2026.11.26-04.46_spec_side-camp-utility-and-survival.md</code> | spec | Specify emergent side-camp utility, admitted finish-health estimation and continuously re-scored soft survival costs for USER B8/B9. |
| <code>architecture/2026.11.26-05.03_spec_rune-utility-and-zipline-travel.md</code> | spec | Specify admitted TakeRune utility, zipline capability boundaries, collection evidence and detector rows without scripted rotations. |
| <code>architecture/2026.11.26-05.08_spec_late-game-push-utility.md</code> | spec | Specify admitted late-game push utility, shrine/Patron dependencies, left-click capability boundaries and truthful objective outcome evidence. |
| <code>environment/2026.11.25-20.47_reference_environment-budgets-perception-limits.md</code> | reference | Record performance constraints, admitted perception and operational limits for architecture design. |
| <code>environment/2026.11.25-20.47_reference_environment-capabilities.md</code> | reference | Describe available observations and ordinary controls without granting omniscient policy access. |
| <code>environment/2026.11.25-20.47_reference_environment-component-disposition.md</code> | reference | Inventory reusable infrastructure and paused decision components by source path. |
| <code>environment/2026.11.25-21.04_reference_scenario-and-capture-feasibility.md</code> | reference | Bound legitimate scenario staging and design perception-consistent human and decision capture within the existing native and worker budgets. |
| <code>environment/2026.11.25-21.27_reference_travel-nodes-units-hero-speeds.md</code> | reference | Source the map-public coarse travel nodes, metre conversion and authored hero movement priors needed by the phase-C build. |
| <code>environment/2026.11.25-21.35_reference_infernus-ability-item-descriptors.md</code> | reference | Supply native Infernus ability and build-item descriptors for the phase-C ability-choice implementation. |
| <code>evidence/camp-utility/history/2026.11.26-04.46_spec_side-camp-utility-and-survival-before-soft-risk-ruling.md</code> | spec | Specify emergent side-camp utility, admitted finish-health estimation and mandatory reassessment/disengagement for USER B8/B9. |
| <code>meta-breakdown/2026.11.25-20.45_meta-breakdown_decisions-considerations.md</code> | analysis | Map every behaviour in USER&#x27;s meta and roaming rules to the decisions the bot makes, the utility considerations behind each, the admitted perception and memory they need, and the execution they imply; mark the trade-offs. |
| <code>research/2026.11.25-20.45_research_r4-heuristics-to-utility-weights.md</code> | research | Establish, from primary sources, how expert heuristics and pairwise judgements can produce initial utility weights for the Deadlock bot, how those weights are fitted, isolated and evaluated per behaviour set, how the approach compares with learned alternatives, and recommend a concrete pipeline… |
| <code>research/2026.11.25-20.46_research_r1-utility-ai-practice.md</code> | research | Evaluate utility AI techniques and credible alternatives for the Deadlock reference architecture without presupposing a winner. |
| <code>research/2026.11.25-20.55_research_r2-behaviour-trees-and-hybrids.md</code> | research | Compare reactive behavior trees, execution semantics and planning or utility hybrids for the Deadlock architecture hypothesis. |
| <code>research/2026.11.25-21.00_research_r3-state-beliefs-and-believability.md</code> | research | Research retained state, opponent beliefs and believable execution while comparing alternatives to a purely reactive utility bot. |
| <code>scenarios/2026.11.25-21.16_reference_scenario-catalogue-v1.md</code> | reference | The phase-C scenario catalogue: narrow, naturally reached circumstances that expose WHY the bot chose what it did, plus the analysis method against the meta. |

## Native execution reuse

Folder: `2026.11.25-23.37_effort_native-bot-reuse`.

| Record | Type | Purpose |
|---|---|---|
| <code>00_README_n1-tiers.md</code> | index | Native bot study effort |
| <code>2026.11.25-23.37_plan_native-bot-investigation.md</code> | plan | Investigate reusable controls and implementation evidence for Valve&#x27;s existing Deadlock bots alongside the current utility demo work. |
| <code>2026.11.25-23.40_research_native-bot-interfaces.md</code> | research | Identify source-backed controls for Valve native hero bots and the smallest experiments that distinguish reusable combat from custom input control. |
| <code>2026.11.25-23.41_research_native-bot-binary-map.md</code> | research | Identify existing native bot control paths and bounded binary entry-point evidence before considering deeper decompilation. |
| <code>2026.11.25-23.51_research_native-bot-controls.md</code> | research | Map native bot steering and call surfaces with versioned sources and explicit build6868 verification limits. |
| <code>2026.11.25-23.58_research_native-bot-controls.md</code> | research | Map native bot steering and call surfaces with versioned sources and explicit build 6868 verification limits. |
| <code>2026.11.26-00.03_research_brain-enemy-schedule-preconditions.md</code> | research | Establish reachability and preconditions for the admitted-enemy named-attack-schedule probe. |
| <code>2026.11.26-00.03_research_native-bot-controls.md</code> | research | Map native bot steering and call surfaces with versioned sources and explicit build 6868 verification limits. |
| <code>2026.11.26-00.04_plan_native-bot-investigation-v2.md</code> | plan | Consolidate the native bot study into its canonical effort and record the two research owners and unresolved verification work. |
| <code>2026.11.26-00.26_research_brain-enemy-schedule-preconditions-reviewed.md</code> | research | Establish reachability and preconditions for the admitted-enemy named-attack-schedule probe. |
| <code>2026.11.26-00.26_research_native-bot-controls-reviewed.md</code> | research | Map native bot steering and call surfaces with versioned sources and explicit build 6868 verification limits. |
| <code>2026.11.26-00.27_env_native-tracing-tools.md</code> | env | Pin the read-only discovery of existing Windows tracing tools without starting a recording or attaching. |
| <code>2026.11.26-00.29_research_native-runtime-tracing-options.md</code> | research | Compare native execution-tracing methods and recommend a bounded non-injecting first pass with explicit evidence limits. |
| <code>2026.11.26-00.33_research_native-perception-admission-controls.md</code> | research | Assess exposed controls for limiting native bot perception and distinguish target assignment, information restriction and final action gating. |
| <code>2026.11.26-00.33_research_native-runtime-tracing-options-reviewed.md</code> | research | Compare native execution-tracing methods and recommend a bounded non-injecting first pass with explicit evidence limits. |
| <code>2026.11.26-01.15_research_ai-on-settings-preflight.md</code> | research | Supply evidence-qualified AI-on research settings and a read-only preflight packet for runs 5 and 6 under n2 direction. |
| <code>2026.11.26-02.12_research_bullethit-damage-accuracy-semantics.md</code> | research | Answer n2&#x27;s bounded BulletHit, DamageTaken linkage and Infernus accuracy questions from existing pinned sources. |
| <code>2026.11.26-03.04_reference_engine-lessons-log.md</code> | reference | Maintain one evidence-qualified engine-lessons log separating exact-source/runtime findings, hypotheses and withdrawn interpretations. |
| <code>2026.11.26-03.22_research_native-jump-console-levers.md</code> | research | Assess console-level native jump suppression candidates and their registration/effect limits for n2 and n6. |
| <code>2026.11.26-03.52_research_locket-normal-purchase-and-cast.md</code> | research | Establish the legitimate Locket purchase gate, activation surfaces and proof requirements for LOCKET-1. |
| <code>2026.11.26-03.55_research_structure-health-scaling-controls.md</code> | research | Identify exposed structure/mid-boss health and damage controls for the optional shortened outcome fixture. |
| <code>2026.11.26-04.01_research_ability-name-resolution-type-gate.md</code> | research | Explain a pinned SDK type-resolution failure candidate for run10&#x27;s missing ability names. |
| <code>2026.11.26-04.04_spec_movement-adapter-acceptance-decision.md</code> | spec | Define the matched-run jank and fidelity decision for the movement delegation adapter, including coverage failures and fallback. |
| <code>2026.11.26-04.23_spec_twelve-bot-fixture-engineering.md</code> | spec | Specify a separately selectable two-per-lane twelve-bot fixture and the engineering/evidence gates before a judged run. |
| <code>2026.11.26-05.58_spec_b6-admitted-bearing-metric-and-producer.md</code> | spec | Specify the corrected B6/J4 cohort, sustained facing detector and bounded admitted-bearing producer for n4/n5, without reconstructing admission from hidden positions. |
| <code>2026.11.26-06.38_research_persona-term-flow-and-soft-difference.md</code> | research | Trace every persona field through a168411 delegation/Valve aim, bound the evidence from14/14p, and propose one soft cautious-only difference without slowing the aggressive configuration. |
| <code>2026.11.26-06.47_spec_noon-demo-recording.md</code> | spec | Specify an isolated, explicitly reviewed SourceTV recording mode for the noon bot demonstration without modifying USER&#x27;s client or firewall. |
| <code>2026.11.26-07.32_research_trooper-target-argmax-and-native-hints.md</code> | research | Explain rare utility trooper choices in16/16r/21, distinguishing eligibility, scoring, activity choice, native hints and sampled command intent. |
| <code>2026.11.26-17.25_spec_utility-executor-interface.md</code> | spec | Separate reactive utility decisions from interchangeable movement and aim implementations. |
| <code>2026.11.26-17.28_research_utility-executor-aim-review.md</code> | research | Review ActorIntent and execution receipts for interchangeable aim implementations. |
| <code>2026.11.26-17.37_spec_aim-module-and-adapters.md</code> | spec | Specify stable aim intent and outcomes independently of Valve and homebrew execution adapters. |
| <code>2026.11.26-17.38_spec_movement-module-and-adapters.md</code> | spec | Define stable movement semantics, swappable execution adapters and the disposition of current route, cancellation and jump code. |
| <code>2026.11.26-17.40_research_perception-module-inventory-615372d.md</code> | research | Inventory the game-state read sites in 615372d against USER&#x27;s proposed perception outputs and distinguish fair knowledge from research evidence. |
| <code>2026.11.26-17.57_spec_utility-module-ports-v2.md</code> | spec | Close the five interface gaps and aim review against the canonical modular plan and C# practice. |
| <code>2026.11.26-17.58_reference_bot-identification-decision.md</code> | reference | Prepare USER&#x27;s bot-identification choice with effort, limitations and connected-client verification. |
| <code>2026.11.26-18.02_research_no-target-fire-contract-ordering.md</code> | research | Verify NoTarget/fire migration risk and define the behavioral contract for aim seam review. |
| <code>2026.11.26-18.03_spec_bot-contracts-type-inventory.md</code> | spec | Inventory the proposed Bot.Contracts seam types and their behavioural semantics before plan step1. |
| <code>2026.11.26-18.04_research_bot-contracts-aim-review.md</code> | research | Review Bot.Contracts aim/fire/target types against C# practice5b and actual native-free behavior. |
| <code>2026.11.26-18.06_spec_bot-contracts-type-inventory-v2.md</code> | spec | Revise Contracts for atomic target/fire semantics and utility-owned completed-goal retirement/reacquisition. |
| <code>2026.11.26-18.20_spec_three-tested-root-fixes.md</code> | spec | Specify exact modular fixes and acceptance tests for three tested root causes. |
| <code>2026.11.26-18.24_spec_target-choice-exact-fix.md</code> | spec | Specify utility-owned target choice, kill/dive precedence, atomic fire semantics and measurable acceptance for decision(a). |
| <code>2026.11.26-18.27_spec_bot-contracts-type-inventory-v3.md</code> | spec | Apply LazyMagic-derived boundary ownership, class practice, DI registration and per-bot factories to contracts v3. |
| <code>2026.11.26-18.27_spec_common-utility-continuity-fix.md</code> | spec | Specify adapter-independent activity dwell and stand switching costs, a Native-C-derived timescale, and reversal/stall acceptance. |
| <code>2026.11.26-18.42_research_hot-stove-fix-boundary-review.md</code> | research | Review root-fix design 3 against the RUN48 episode and modular ownership. |
| <code>2026.11.26-18.54_research_valve-style-bot-architecture.md</code> | research | Answers whether our bots can be written in Valve&#x27;s own AI vocabulary and language, and recommends a path. |
| <code>2026.11.26-18.57_spec_valve-vocabulary-naming-proposal.md</code> | spec | Proposes Valve-vocabulary names, CAI enum IDs and C++-portable C# rules for the contracts v3 seams, and bridges the two semantic gaps. |
| <code>2026.11.26-19.02_research_step0-replay-adversarial-review.md</code> | research | Independent adversarial review of n5&#x27;s step-0 replay tool at commit d2d3927. |
| <code>2026.11.26-19.10_research_n4-perception-and-tower-fix-adversarial-review.md</code> | research | Independent adversarial review of n4&#x27;s perception steps 3 and 4 and the fix1 tower-targeting branch. |
| <code>2026.11.26-19.14_research_n7-step5-adversarial-review.md</code> | research | Independent adversarial review of n7&#x27;s step-5 branch (17041ec), with a note on n6&#x27;s step-2 working tree. |
| <code>2026.11.26-19.18_research_n6-step2-adversarial-review.md</code> | research | Independent adversarial review of n6&#x27;s step-2 sensing facade (664e45f) and its fitness as n7&#x27;s rebase base. |
| <code>2026.11.26-19.22_research_step0-replay-rereview.md</code> | research | Adversarial re-review of n5&#x27;s step-0 replay fix (7636517) with fresh mutations. |
| <code>2026.11.26-19.26_research_step2-fix-and-run49-schema-review.md</code> | research | Confirms or rejects n6&#x27;s step-2 M6 fix (c0d61dd) and reviews n4&#x27;s run-49 tape schema (da935ac) for missing behaviour-relevant inputs. |
| <code>2026.11.26-19.32_spec_replay-mutation-matrix.md</code> | spec | The standing mutation matrix that the step-0 replay gate, and its companion gates, must kill before any refactor step may land. |
| <code>2026.11.26-19.37_research_run49-strict-schema-review.md</code> | research | Verifies n4&#x27;s strict typed run-49 schema (working tree, uncommitted) against n9&#x27;s 19.26 schema findings. |
| <code>2026.11.26-19.41_spec_step5-review-corrections.md</code> | spec | Describe held step5 implementation, intentional behavior deltas, tests and landing prerequisites. |
| <code>2026.11.26-19.42_research_n7-step5-fix-review.md</code> | research | Adversarial review of n7&#x27;s corrected step 5 (517e359) with ten fresh targeted mutations. |
| <code>2026.11.26-19.46_research_n8-recorder-adversarial-review.md</code> | research | Adversarial review of n8&#x27;s three-phase boundary recorder (uncommitted on 60e202b) and of its sample against n4&#x27;s 48ad0bd schema. |
| <code>2026.11.26-19.48_research_mm-v1-on-e21f462.md</code> | research | Mm-v1 (all 31 rows) run against n6&#x27;s replay coverage commit e21f462, with the kill and survive table. |
| <code>2026.11.26-19.49_research_n8-recorder-c90a63d-verdict.md</code> | research | Verdict on n8&#x27;s pinned recorder c90a63d and its delivered sample against n4 f369585, including blockers for the 60 s NOT JOINABLE smoke. |
| <code>2026.11.26-19.52_research_r05-equiv-and-capture-scope.md</code> | research | The equivalence argument for mm-v1 row R05, for n2&#x27;s signature, and a review of n8&#x27;s two-actor capture-scope proposal. |
| <code>2026.11.26-19.59_research_n7-step5-threat-fifo-shuttle-review.md</code> | research | Review of n7&#x27;s step-5 threat, FIFO and shuttle fixes, and of its mm-v1 golden-diff mapping (n7 mail 19.52.26). |
| <code>2026.11.26-20.02_research_mm-v1-on-5173d45.md</code> | research | Mm-v1 (all 31 rows) against n6&#x27;s 5173d45, with the L6 and L7 EI check, giving the kill table. |
| <code>2026.11.26-20.07_research_n5-gate-1294fe7-verdict.md</code> | research | Verifies n5&#x27;s shipped replay gate at 1294fe7: matrix kills, the R05 and L7 labels, and golden versioning and drift refusal. |
| <code>2026.11.26-20.07_research_n7-step5-1ec425b-verdict.md</code> | research | Verdict on n7&#x27;s committed step 5 (1ec425b): X12, the coverage-diff classification, the L9 label, and readiness for landing. |
| <code>2026.11.26-20.09_research_step0-gate-signoff-and-importer-review.md</code> | research | The step-0 sign-off decision on n5&#x27;s gate 1294fe7, and an adversarial review of n5&#x27;s checkpoint importer 1009ffa. |
| <code>2026.11.26-20.13_research_step5-coverage-classification.md</code> | research | Classify every frozen coverage-trace leaf diff and record review-tree isolation and remaining landing gates. |
| <code>2026.11.26-20.15_research_step0-gate-signoff-60e491d.md</code> | research | The step-0 replay-gate sign-off on n5&#x27;s 60e491d, plus a note on efb11a2 against the importer holes. |
| <code>2026.11.26-20.17_research_step5-classification-crosscheck.md</code> | research | Independent cross-check of n7&#x27;s step-5 coverage classification (2,811 leaves), and the verdict on that landing blocker. |
| <code>2026.11.26-20.21_research_importer-c694fbc-verdict.md</code> | research | Verifies n5&#x27;s importer c694fbc against the 20.09 fail-open holes, the 6 negatives and a production mutation. |
| <code>2026.11.26-20.22_research_step5-classification-reconcile.md</code> | research | Reconciles n6&#x27;s 2,501-record step-5 classification with n7&#x27;s 2,811-leaf ledger, leaf by leaf. |
| <code>2026.11.26-20.24_research_n4-tower-trade-rework-review.md</code> | research | Adversarial review of n4&#x27;s FIX 1 tower-trade rework (71afeba on 68de093) against USER&#x27;s tower doctrine and n9&#x27;s 19.10 objections. |
| <code>2026.11.26-20.27_research_n8-recorder-2dd38be-delta.md</code> | research | Fast adversarial delta review of n8&#x27;s final recorder 2dd38be against c90a63d. |
| <code>2026.11.26-20.30_spec_steps3-4-side-by-side-mutation-matrix.md</code> | spec | The mutation rows that the steps 3 and 4 side-by-side harness must kill, so that n7 can build the rework against them. |
| <code>2026.11.26-20.35_research_recorder-5599b5d-and-validator-f231b6c.md</code> | research | Fast delta review of n8&#x27;s recorder 5599b5d, and an adversarial review of n6&#x27;s run-49 tape validator f231b6c. |
| <code>2026.11.26-20.39_research_l7-close-and-tower-trade-9625bb1.md</code> | research | Confirms the L7 kill at a0cd9a1 and the matrix flip, and reviews n4&#x27;s tower-trade re-submission 9625bb1 against USER&#x27;s kill and dive doctrine. |
| <code>2026.11.26-20.44_spec_lighter-recorder-acceptance.md</code> | spec | The acceptance checks that n8&#x27;s lighter recorder must pass before runs 52 and 53 (A/B), so that it keeps replay fidelity while it gets cheaper. |
| <code>2026.11.26-20.48_research_run50-run51-jank-baseline.md</code> | research | Establish the run50/run51 early-game jank baseline from unchanged native logs. |
| <code>2026.11.26-20.50_research_hero-finisher-design-review.md</code> | research | Review of n4&#x27;s hero-finisher and projected-kill design (429e6b2): fact availability, the choice of first slice, and the C2/K3 witnesses. |
| <code>2026.11.26-20.54_research_sapphire-reversal-causes.md</code> | research | Classify Sapphire reversal windows in runs50/51 without treating every combat turn as jank. |
| <code>2026.11.26-21.03_research_run51-native-replay-independent-check.md</code> | research | Independent adversarial check of n5&#x27;s milestone: run 51 real native Plan replay, 586 of 586 PASS. |
| <code>2026.11.26-21.06_research_own-arrival-hop-design-review.md</code> | research | Adversarial review of n6&#x27;s own-arrival hop root cause and guard design (5c9e5fe). |
| <code>2026.11.26-21.09_research_steps3-4-rework-verdict.md</code> | research | Verifies n7&#x27;s steps 3 and 4 rework (cb8540d) against n9&#x27;s mm34-v1, and gives the landing verdict. |
| <code>2026.11.26-21.13_spec_step6-hold-delivery-contract.md</code> | spec | Specify adapter-independent Hold delivery and the tests required before step 5 can land. |
| <code>2026.11.26-21.15_research_raybinding-eviction-confirm.md</code> | research | Verifier confirmation of n7&#x27;s RayBinding eviction fix (5fca096 and 598009f), the precondition for landing steps 3 and 4. |
| <code>2026.11.26-21.20_research_projected-tower-kill-slice1-review.md</code> | research | Review of n4&#x27;s projected-tower-kill slice 1 (0e18e64, flags default OFF, held). |
| <code>2026.11.26-21.23_research_step6-hold-contract-review.md</code> | research | Review of n7&#x27;s step-6 Hold-delivery contract (2026.11.26-21.13_spec_step6-hold-delivery-contract.md, accepted by n2 at 21.14.26). |
| <code>2026.11.26-21.42_research_L0-verifier-receipt.md</code> | research | Independent verifier receipt for landing L0 (step-0 tooling) at integration head ecf2ef5. |
| <code>2026.11.26-21.52_research_hold-arrival-combined-seam-review.md</code> | research | Review of the combined Hold and arrival seam: n7 step-6 (8d9c557, then 6e20753) and n6&#x27;s arrival fix (c679665). |
| <code>2026.11.26-22.06_research_L0-final-81da945-verifier-receipt.md</code> | research | Independent verifier receipt for the L0 FINAL head 81da945, which supersedes the 21.42 ecf2ef5 receipt. |
| <code>2026.11.26-22.16_research_step6-shared-stop-handoff.md</code> | research | Hand off the tested common Stop owner and retain the exact limits before one-base integration. |
| <code>2026.11.26-22.19_research_l3-on-l2-0677dfa-verdict.md</code> | research | Verifier verdict on n7&#x27;s L3-on-L2 fix 0677dfa (n7/step3-4-on-l2), and on n5&#x27;s tooling preflight a43c5ea. |
| <code>2026.11.26-22.26_research_L1-final-49c90b6-verifier-receipt.md</code> | research | Independent verifier receipt for the L1 FINAL head 49c90b6 (step-1 Contracts and inert Host on signed L0). |
| <code>2026.11.26-22.40_research_lr-v1-vectors-and-importer-review.md</code> | research | N9 confirmation of the shared lr-v1 640-vector semantics (contract f75179fe) and adversarial review of n5&#x27;s lr-v1 importer 6e953bd. |
| <code>2026.11.26-22.41_research_L2-4875d33-verifier-receipt.md</code> | research | Independent verifier receipt for the L2 candidate 4875d33 (step-2 sensing on signed L1, with n5&#x27;s L2 tooling 1d8ccd2). |
| <code>2026.11.26-22.43_research_step5-trial-rebase-L1.md</code> | research | Report disposable step5 rebase conflicts and strict-EI expectations before real integration. |
| <code>2026.11.26-22.45_research_hold-own-perception-retask-witness.md</code> | research | A proposal and adversarial check of a native re-task witness during Hold built from our own observations instead of native schedule state, after n8&#x27;s 0f9fc6ae table found no certified idle witness. |
| <code>2026.11.26-22.56_research_step5-trial-rebase-L2.md</code> | research | Surface actual step5 rebase conflicts against signed L2 before real integration. |
| <code>2026.11.26-23.02_research_L3L4-e613ce1-verifier-receipt.md</code> | research | Independent verifier receipt for L3/L4 e613ce1 (integration/modular-0-4-attempt2; steps 3–4 product 0677dfa on signed L2 4875d33). |
| <code>2026.11.26-23.10_research_projected-tower-repair-review-and-rebase.md</code> | research | Independently review n6&#x27;s projected-tower repair and define its modular rebase boundary. |
| <code>2026.11.26-23.14_research_projected-tower-repair-4b22e49-review.md</code> | research | Independent adversarial review of n6&#x27;s projected-tower slice-1 repair (4b22e49, n6/fix1-tower-kill, READY-HELD, default OFF). |
| <code>2026.11.26-23.33_research_w1-hold-witness-d17663a-review.md</code> | research | Adversarial review of n7&#x27;s W1 Hold native-intent re-task witness (d17663a, n7/step6-w1-hold-witness, default OFF, held) against n2&#x27;s 23.07 conditions. |
| <code>2026.11.27-00.12_research_tower-replay-off-neutrality-review.md</code> | research | Review of n5&#x27;s tower replay (1b98610, plus the 7cb457e no-delete correction) as an OFF-neutrality proof for n4&#x27;s tower port 9b4600b on signed L4 e613ce1. |
| <code>2026.11.27-00.13_research_step5-trial-rebase-L4.md</code> | research | Report the signed-L4 disposable step5 rebase, conflict inventory and strict-EI expectation. |
| <code>2026.11.27-00.14_research_run52-53-launch-harness-safety-review.md</code> | research | Independent safety review (second pair of eyes after n2 23.25) of n5&#x27;s run-52/53 launch harness, n5/settled-paired-runs 44ecb38 with the profile-bound 6875 runtime. |
| <code>2026.11.27-00.23_research_step5-L5-product-e451ddf-lineage-check.md</code> | research | Lineage check of n7&#x27;s real step-5 product e451ddf (rebased on signed L4 e613ce1) against the reviewed step-5 head 6f68af5. Gate runs come once n5&#x27;s L5 tooling lands. |
| <code>2026.11.27-00.26_reference_tower-off-proof-scope.md</code> | reference | Record the two reading-only OFF-neutrality arguments missing replay sensitivity witnesses. |
| <code>2026.11.27-00.38_spec_hero-finisher-slice2-held.md</code> | spec | Specify the held hero-finisher slice, its conditional forecasts, binding blocker and acceptance evidence. |
| <code>2026.11.27-00.46_reference_combined-seam-ready-held.md</code> | reference | Publish the completed, corrected combined Hold/arrival seam and its offline review evidence. |
| <code>2026.11.27-00.53_research_combined-seam-cb3a15c-and-lr-host-28be85b-review.md</code> | research | Review of (A) n6&#x27;s combined Hold/arrival/W1 seam at cb3a15c (superseding c4e85de) and (B) n8&#x27;s lighter-recorder host at 28be85b, both on signed L4 e613ce1. |
| <code>2026.11.27-01.00_research_target-choice-run47-51-evidence.md</code> | research | Establish the tested target-choice defect before designing its held replacement. |
| <code>2026.11.27-01.04_spec_target-choice-policy-and-valve-delivery.md</code> | spec | Design a backend-independent target-choice policy and its held Valve-aim delivery. |
| <code>2026.11.27-01.06_research_hero-finisher-slice2-ee87da2-review.md</code> | research | Review of n4&#x27;s hero-finisher slice 2 (ee87da2, READY-HELD, flags OFF) against n2&#x27;s 00.03 slice scope, including what is reachable while the max-HP binding is Unknown. |
| <code>2026.11.27-01.09_research_pure-hero-max-health-field.md</code> | research | Pin a pure schema maximum-health snapshot and distinguish producer equality from current-tick freshness. |
| <code>2026.11.27-01.12_research_fixed-path-swap-safety-requirements.md</code> | research | N9 safety requirements for the fixed-path 6875 swap (n1 paste and n2 01.12.12), written before implementation so that n8 and n5 build to them. I will safety-check the implementation against this list. |
| <code>2026.11.27-01.18_research_target-choice-3805920-review.md</code> | research | Adversarial review of n4&#x27;s target-choice diagnosis (runs 47–51) and its held Utility policy prototype (1092c17, then 3805920). |
| <code>2026.11.27-01.32_plan_run56-step5-hold-arrival-package.md</code> | plan | Specify the held run56 product, exact configuration, deciding gates and critical-path re-verification. |
| <code>2026.11.27-02.12_plan_run56-live-package.md</code> | plan | Finish the run56 package plan under USER&#x27;s live-first restart instruction. |
| <code>2026.11.27-02.19_research_hero-maxhp-freshness-hud.md</code> | research | Separate a pure native max-health snapshot from current-tick freshness and HUD evidence for the flagged hero finisher. |
| <code>2026.11.27-02.39_research_native-zipline-camp-rune-facts-6875.md</code> | research | Supply current isolated6875 static locations, existing read paths and native action candidates for stretch behavior runs. |
| <code>2026.11.27-02.49_research_run56-hold-intent.md</code> | research | Compare explicit utility Hold intents with run-56 motion and selected stands. |
| <code>2026.11.27-04.10_research_native-phase-facts-6875.md</code> | research | Native 6875 facts for the locked FAB phase meta and its feature owners. |
| <code>2026.11.27-04.10_research_native-purchase-hook-source-only.md</code> | research | Revertible default-OFF native purchase hook; honest source-only release status. |
| <code>2026.11.27-04.24_research_run60-native-game-end-certification.md</code> | research | Certify run60 winner and native result, and distinguish demonstrated end cause from inference. |
| <code>2026.11.27-04.40_research_rune-sites-collection-6875.md</code> | research | Close current6875 rune sites, normal timing, availability and ordinary collection mechanics for FAB utility owners. |
| <code>2026.11.27-04.57_research_midboss-native-facts-6875.md</code> | research | Supply current6875 Mid Boss identity, health, vulnerability, aggro and reward facts for ENDING owners. |
| <code>2026.11.27-05.12_research_zipline-native-facts-6875.md</code> | research | Supply 6875 zipline inputs, native bot task bindings, lane geometry and outcome reads for the camps-and-runes stretch goal. |
| <code>2026.11.27-05.25_research_amber-hop-raw-mask-root-cause.md</code> | research | Identify Amber&#x27;s Hold hop input for the noon JANK walkthrough from existing run 57/58 evidence. |
| <code>2026.11.27-05.45_research_bl4-free-cursor-ability-upgrade-route.md</code> | research | Identify a chosen-slot earned-AP route using existing plugin surfaces after the registered upgrade_ability route failed. |
| <code>2026.11.27-05.58_research_native-camp-clear-rune-pickup-receipts.md</code> | research | Supply native outcome receipts for run66/67 camp and rune evaluation. |
| <code>2026.11.27-06.04_research_run64-ending-review.md</code> | research | Assess run64&#x27;s recorded ENDING offers, selections and physical outcomes; propose tuning without code or launch. |
| <code>2026.11.27-06.12_research_weak-camp-members-native-facts.md</code> | research | Give run 67 the native weak-camp roster, targeting, wake and damage facts. |
| <code>2026.11.27-06.23_research_run64-66-ending-native-outcomes.md</code> | research | Attribute retained run64/66 Mid Boss, shrine and Patron damage and distinguish it from utility intent and match victory. |
| <code>2026.11.27-06.24_research_hero-fighting-runs64-and66.md</code> | research | Count actual hero fighting and trace the Gank and JoinFight options to retained outcomes. |
| <code>2026.11.27-06.44_research_run68-native-farming-and-result.md</code> | research | Count run68 native farming outcomes and decode the actual native result. |
| <code>2026.11.27-06.46_research_run68-hot-stove-slam-and-tower-deaths.md</code> | research | Give a bounded run-68 safety read with explicit trigger, slam and death-attribution limits. |
| <code>2026.11.27-06.51_research_run68-final-safety-sme.md</code> | research | Supersede the interim run-68 safety counts with the completed capture and retain attribution limits. |
| <code>2026.11.27-06.51_research_run68-rune-collection-gap-and-fix.md</code> | research | Diagnose run68&#x27;s pre-melee rune gap and prepare a flagged current-pickup utility correction for72. |
| <code>2026.11.27-06.52_research_run69-native-zipline-not-evaluated.md</code> | research | Read run69&#x27;s native boarding, attachment and dismount evidence without assigning success to an unexercised transport. |
| <code>2026.11.27-06.56_research_rune-platform-authored-access-6875.md</code> | research | Answer n2/n7&#x27;s elevated rune-access question from retained6875 authoring without inventing a grounded stand or path. |
| <code>2026.11.27-07.07_research_walker-slam-applied-info-6875.md</code> | research | Walker slam: applied damage discriminator on 6875 |
| <code>2026.11.27-07.08_helper_run72-cumulative-package.md</code> | helper | Describe the run72 cumulative outcome arm and distinguish its measured and unproved behaviors. |
| <code>2026.11.27-07.10_research_run70-ending-tuning-versus64.md</code> | research | Compare completed run70&#x27;s flagged ENDING routes, costs and finishing interval against64; distinguish utility contribution from native victory. |
| <code>2026.11.27-07.11_research_saved-demo-playback-6875.md</code> | research | Establish saved native demo compatibility and give USER exact local playback steps. |
| <code>2026.11.27-07.20_research_movement-adapter-noon-verdict.md</code> | research | Give USER and n9 one evidence table for the movement-adapter fallback decision. |
| <code>2026.11.27-07.21_research_native-versus-utility-ap-runs68-70.md</code> | research | Determine whether native autonomous AP spending competes with our Afterburn-first input in runs68 and70. |
| <code>2026.11.27-07.26_research_run71-stall-null-short-leg.md</code> | research | Separate requested Hold from the run-71 lane-4 executor stall using recorded positions, intents and pinned routing code. |
| <code>2026.11.27-07.27_spec_ending-finish-run73.md</code> | spec | Prepare a small default-OFF ENDING finishing correction for73 using existing sight and execution seams. |
| <code>2026.11.27-07.39_helper_run74-null-leg-delegation.md</code> | helper | Describe run74&#x27;s default-OFF native movement fallback for the run71 null-authored-leg stall. |
| <code>2026.11.27-07.41_research_run72-native-zipline-and-rune-verdict.md</code> | research | Give n5 the final run72 native zipline and rune evidence for run73&#x27;s arm. |
| <code>2026.11.27-07.44_spec_zipline-native-ride-guard.md</code> | spec | Replace the enabled zipline adapter&#x27;s match-global native-observation veto with a current actor/life ride guard. |
| <code>2026.11.27-07.55_helper_run75-cumulative-package.md</code> | helper | Describe the cumulative run75 outcome arm, guarded transport test and source/runtime compatibility limits. |
| <code>2026.11.27-08.05_research_6877-native-anchor-vtable-map-diff.md</code> | research | Close the requested6875→6877 static schema, detour, virtual-slot and map comparison before run75. |
| <code>2026.11.27-08.05_research_net-value-audit-runs70-72.md</code> | research | Audit active trade/dive cost accounting in runs70 and72 against USER net-value doctrine. |
| <code>2026.11.27-08.06_spec_rune-sight-share75.md</code> | spec | Correct the rune fresh-sight consumer mismatch and add the requested startup registration assertion without extra ray allocation. |
| <code>2026.11.27-08.11_research_run74-6877-native-readings-sanity.md</code> | research | Check the exercised native reading paths in run74 on6877 and flag unexercised or invalid values. |
| <code>2026.11.27-08.17_research_6877-ability-counts-mode-difference.md</code> | research | Explain missing aggregate ability-count receipts on6877 without confusing capture mode with a native-hook regression. |
| <code>2026.11.27-08.22_research_slam-primary-entity-identity-run77.md</code> | research | Recover native stomp identity when Info.Ability.AbilityName is null, and recount retained run73 evidence. |
| <code>2026.11.27-08.23_research_6877-run74-75-demo-playback.md</code> | research | Update USER playback steps for run74/run75 recorded on6877 and distinguish compatibility from recording finalization. |
| <code>2026.11.27-08.31_research_ending-tails72-73.md</code> | research | Measure runs 72/73 from the second observed Walker fall to native victory and propose the next bounded ending change. |
| <code>2026.11.27-08.32_research_run74-residual-stationarity.md</code> | research | Attribute the remaining run-74 stationary time to policy intent and executor outcomes; propose the next minimal fix without changing product code. |
| <code>2026.11.27-08.39_spec_ending-route-lane78.md</code> | spec | Hand off the default-OFF Patron physical route-lane fallback for run 78. |
| <code>2026.11.27-08.42_research_run75-native-rune-zipline-slam-outcomes.md</code> | research | Report run75&#x27;s rune pickup, adapter zipline and native Walker stomp outcomes from retained evidence. |
| <code>2026.11.27-08.44_research_run75-utility-hold-stationarity.md</code> | research | Measure physical stationary time overlapping authoritative utility Hold for all twelve run-75 Valve-walking bots. |
| <code>2026.11.27-09.02_research_net-value-effect-runs75-76.md</code> | research | Measure run76 cost-side fixes against the completed run75 baseline, without attributing causation from one game per arm. |
| <code>2026.11.27-09.05_research_climb-rope-input-binding-6877.md</code> | research | Pin ordinary rune-platform rope attachment, ascent and dismount input on 6877. |
| <code>2026.11.27-09.06_research_run75-76-midboss-ending-damage.md</code> | research | Establish native Mid Boss engagement and utility-named Patron/shrine damage in completed 6877 runs75/76. |
| <code>2026.11.27-09.15_research_native-held-input-6877.md</code> | research | Pin native held-input encoding and the minimal ordinary adapter delivery path for 6877 rope climb and heavy melee. |
| <code>2026.11.27-09.20_spec_rune-platform-access79.md</code> | spec | Hand off run79&#x27;s bounded rune-platform access and genuine held-input transport. |
| <code>2026.11.27-09.24_research_run77-native-outcome-slam-certification.md</code> | research | Certify run77 native match outcome and count corrected542278a applied Walker slam receipts. |
| <code>2026.11.27-09.28_helper_retreat-structure-safe.md</code> | helper | Prevent RetreatHeal from selecting goals inside known enemy defense ranges or moving initially inward under a defense. |
| <code>2026.11.27-09.37_plan_run79-rune-evidence-read.md</code> | plan | Produce the run79 rune result within five minutes of final drain, with activator and physical traversal evidence kept distinct. |
| <code>2026.11.27-09.47_research_tower-death-baseline-runs76-78.md</code> | research | Publish the same-method pre-retreat-safe tower-death baseline for runs76/77/78. |
| <code>2026.11.27-09.48_research_run78-ending-timeline-comparison.md</code> | research | Certify run78&#x27;s bounded native outcome and compare its ending timeline with runs72/73/76. |
| <code>2026.11.27-10.02_research_run79-native-outcome-certification.md</code> | research | Certify run79 native winner, duration and victory path from terminal receipts. |
| <code>2026.11.27-10.08_spec_ending-push-support81v1.md</code> | spec | Describe the default-off finishing-push support candidate for run 81. |
| <code>2026.11.27-10.20_research_6880-native-anchor-map-diff.md</code> | research | Report the requested read-only 6877-to-6880 native anchor and map comparison. |
| <code>2026.11.27-10.27_research_run80-native-outcome-certification.md</code> | research | Record the requested native run80 terminal outcome. |
| <code>2026.11.27-15.10_research_patron-damageable-versus-pit-defenders.md</code> | research | Answer n2&#x27;s request of 14:48: whether the Patron&#x27;s damageable state flips with two or more defenders in the pit, and which field carries it. |
| <code>2026.11.27-15.43_research_patron-pit-native-volume-and-defender-gate.md</code> | research | Answer n1&#x27;s follow-up: the native Patron pit volume, USER&#x27;s defender rule re-tested with defenders counted inside that volume, and the native gate behind it. |
| <code>2026.11.27-16.20_research_sinners-sacrifice-damage-6880.md</code> | research | Confirm the native Sinner&#x27;s Sacrifice entity and its damage on 6880, so the FAB ROAMING option &quot;take sinners if my health is above what they would deal&quot; can be built. |
| <code>2026.11.27-16.53_research_shrine-plinth-and-curse-wave-native-6880.md</code> | research | Find the native shrine plinth volume and the curse-wave timing and area, so fix H can use real geometry instead of its proxies. |
| <code>2026.11.27-17.19_research_soul-orb-secure-deny-6880.md</code> | research | Find how a soul orb is secured or denied on 6880, and whether our admitted perception can see it, for the FAB ALWAYS line &quot;take and deny souls&quot;. |
| <code>2026.11.27-18.56_research_team-vision-map-wide-6880.md</code> | research | For USER&#x27;s map-wide 23:00 decisions: what our team can legitimately know about enemy positions map-wide (team sight sharing, minimap reveal, trooper vision, Guardian and Walker sight), so &quot;detected early before damage&quot; and &quot;teammates being ganked&quot; use own-team information only. |
| <code>2026.11.27-20.06_research_shrine-activation-mbactive-6880.md</code> | research | Answer n1&#x27;s urgent fix-H question: what activates a shrine on 6880, what flips m_bActive, and whether shrines share the Patron&#x27;s backdoor rule. |
| <code>2026.11.27-20.37_research_structure-damage-gates-vs-predicates-6880.md</code> | research | For n2&#x27;s 20:27 ask: compare every structure damageability and targeting predicate in our ending and structure code with the native 6880 damage-handler conditions, and name each mismatch. |
| <code>2026.11.27-21.17_research_soul-values-per-source-6880.md</code> | research | For n4&#x27;s F1 (one value unit, souls per second): the native 6880 soul value of each source (lane troopers, neutral camps, objectives, hero kills, runes and the urn), with team and last-hit shares and their sources. |
| <code>2026.11.27-21.33_research_shrine-player-damage-condition-6880.md</code> | research | Give n6 the exact native 6880 condition under which a player&#x27;s hit damages a shrine, replacing H3&#x27;s 400-unit plinth proxy that stalled run 102. |
| <code>2026.11.27-23.09_research_shrine-ranged-armor-correction-6880.md</code> | research | Correct the 21:33 shrine damage condition: shrines (and, by range ramp, the Walker and Patron) carry a ranged-armor modifier that zeroes player gun and ability damage beyond a range. Also answer whether a shrine has its own AoE, and whether the platform top is reachable. |
| <code>2026.11.28-00.18_research_6880-to-6882-native-delta.md</code> | research | Read-only native delta from 6880 to 6882 for the run 106 plugin (f450ca0): schema, signatures, vtables, input and perception, the load-bearing 6880 decodes, VData, ConVars and assets. Each item is ruled same, moved or changed. |
| <code>2026.11.28-02.50_research_valve-bot-targeting-aim-fire-6882.md</code> | research | For n6, at USER&#x27;s request: Valve&#x27;s native bot targeting, read on 6882. Covers (a) how the brain picks and switches its enemy, with scoring and re-pick cadence; (b) aim tracking, lead and aim error; (c) fire and reload timing. Pseudocode with addresses; read-only, no hooks or patches. |
| <code>2026.11.28-04.16_research_valve-movement-zipline-aim-fire-6882.md</code> | research | For option B: what Valve&#x27;s movement executor does on 6882 that ours must re-implement (stuck recovery, jump and mantle traversal, ziplines and ropes), plus the remaining aim and fire reads for n6. |
| <code>binary/2026.11.25-23.48_research_native-brain-static-map.md</code> | research | Map isolated native bot RTTI, target priority, aim and fire code and their difficulty-data consumers. |
| <code>binary/2026.11.25-23.50_research_native-brain-static-map-v2.md</code> | research | Map isolated native bot RTTI, target priority, aim and fire code and their difficulty-data consumers. |
| <code>binary/2026.11.26-00.12_research_enemy-acquisition-retention-observables.md</code> | research | Map native bot enemy acquisition, retention, visibility and firing grace, and verify A2 observation surfaces. |
| <code>binary/2026.11.26-00.27_research_aim-difficulty-a2c.md</code> | research | Map native aiming, difficulty perturbation, reaction delay and shooting LOS grace for the A2c hybrid. |
| <code>binary/2026.11.26-00.30_research_a-a2-runtime-observables.md</code> | research | Give n5 exact installed-wrapper observations and static predictions for the A/A2 enemy-plus-schedule probes. |
| <code>binary/2026.11.26-00.33_research_native-bot-call-graph.md</code> | research | Recover the native bot tick call graph through decompilation and assembly, classify callable steering surfaces, and relate the graph to baseline A observations. |
| <code>binary/2026.11.26-02.36_research_hook-order-facing.md</code> | research | Answer n2&#x27;s 02.29 task for n6: usercmd hook ordering, no-enemy facing, and native goals with our movement executor. |
| <code>binary/2026.11.26-02.53_research_engine-button-representation.md</code> | research | Answer n2&#x27;s 02.52 question about engine button storage, managed protobuf edits and the absent-button masking gap. |
| <code>binary/2026.11.26-03.03_research_readable-native-button-mask.md</code> | research | Answer n2&#x27;s urgent03.02 question about exposed native button reads and their timing before usercmd replacement. |
| <code>binary/2026.11.26-03.11_spec_native-b-movement-capture.md</code> | spec | Supply n5 the exact source-backed readable fields, phases and gaps for the USER-directed Native B movement capture. |
| <code>binary/2026.11.26-03.23_research_native-jump-suppression.md</code> | research | Answer n2&#x27;s03.19 native jump/traversal cause and exposed per-bot suppression question, using existing evidence only. |
| <code>binary/2026.11.26-03.48_research_native-movement-chain.md</code> | research | Map the static native movement chain, facing ownership, stuck/traversal behavior and re-path limits to Native B capture fields for movement-adapter design. |
| <code>binary/2026.11.26-03.58_research_safe-motor-seam.md</code> | research | Answer n2 Task A: identify an exposed AI-on locomotion surface that preserves native combat/view, and distinguish field preservation from independent movement control. |
| <code>binary/2026.11.26-04.07_research_typed-current-task-identity.md</code> | research | Answer n2&#x27;s04.04 routed question for n6: typed global task identity and the exact short-recovery task predicate. |
| <code>binary/2026.11.26-04.11_research_native-b-static-cross-check.md</code> | research | Task B: test native movement static claims against Native B, preserving phase, gap and missing-field limits. |
| <code>binary/2026.11.26-04.31_research_native-idle-hold-entry-exit.md</code> | research | Support n6&#x27;s run-12 HOLD experiment: native idle task, public entry/exit requests, short-recovery classification and combat/long-stuck limits. |
| <code>binary/2026.11.26-04.53_research_twelve-birth-validation.md</code> | research | Task A for n4/n2: review n7&#x27;s twelve birth seeds against retained navigation/map evidence and native bot creation/lane semantics. |
| <code>binary/2026.11.26-05.03_research_stop-moveto-latency.md</code> | research | Task B for n6/n2: native Stop→MoveTo ordering, scheduler adoption versus effective motion latency, and idle WAIT cancellation. |
| <code>binary/2026.11.26-05.13_research_ready12-runtime-birth-verification.md</code> | research | Specify the typed runtime birth evidence n4/n5 must obtain for n2&#x27;s twelve-seat review; preserve missing volume evidence and three unqueried Sapphire seeds. |
| <code>binary/2026.11.26-05.44_research_facing-geometry-and-metric-scope.md</code> | research | Quantify completed 13a/14 facing geometry and propose the smallest soft correction without treating public Guardian targeting as proved combat engagement. |
| <code>binary/2026.11.26-05.45_research_delegation-facing-cause.md</code> | research | Answer n2&#x27;s05.29 facing-away cause task and05.36 hero/trooper refinement using completed runs13a/14, pinned facdeb3/91e74d7 source and isolated native code. |
| <code>binary/2026.11.26-06.05_research_shotavailable-producer-independent-check.md</code> | research | Independent check of n4&#x27;s four ShotAvailable producer findings, as redirected by n2 at05.53; include source-exact synthetic pipeline and quota checks. |
| <code>binary/2026.11.26-06.20_research_native-c-fidelity-gap.md</code> | research | Decompose run14&#x27;s NativeC fidelity gap into wave presence, movement, combat opportunity and damage mix, and propose one soft correction. |
| <code>binary/2026.11.26-06.29_research_native-fidelity-gap-static-cross-check.md</code> | research | Rank the native-side explanations of the Native C versus delegation speed and approach gap using isolated static evidence and completed captures. |
| <code>binary/2026.11.26-06.34_research_forced-go-setup-churn-addendum.md</code> | research | Connect the newly verified forced-go task table to immediate request receipts and the native movement predicate. |
| <code>binary/2026.11.26-06.58_research_last-hit-native-seam.md</code> | research | Establish the native last-hit selection evidence, limits of SetEnemy steering, and attributed lethal-health-loss comparison without substituting native farm counters. |
| <code>binary/2026.11.26-07.13_research_run17-completed-goal-churn.md</code> | research | Localize the run17 reversal regression against loss-free16r and distinguish completed-goal feedback from hysteresis and stale-goal hypotheses. |
| <code>binary/2026.11.26-07.22_research_hot-stove-reachability.md</code> | research | Determine whether one Guardian or Walker can meet USER’s unchanged hot-stove threshold, reproduce run17 windows, and identify why qualifying incoming damage produced no trigger. |
| <code>binary/2026.11.26-07.34_research_run21-focus-to-native.md</code> | research | Finish n2’s07.27 bounded planning-focus-to-native-execution thread and hand evidence to n7 without duplicating the broader target-utility study. |
| <code>binary/2026.11.26-07.53_research_structure-damage-b6-upside.md</code> | research | Deliver the freeze review of run22/run23 structure episodes and run17/run22 B6-KNOWN away runs, including action upside, request adherence, clocks and measurement limits. |
| <code>binary/2026.11.26-08.10_research_push-lane-yield-and-retreat-authority.md</code> | research | Bound what PUSH_LANE yields to and identify the unresolved retreat-authority seam. |
| <code>binary/2026.11.26-08.15_research_retreat-authority-options.md</code> | research | Present retreat-authority options with permission boundaries, risks and tests for the noon decision. |
| <code>binary/2026.11.26-08.27_research_run25-request-to-body-timeline.md</code> | research | Answer n2&#x27;s run25 request-adoption question using retained native receipts and body samples; distinguish installation, navigation adoption and natural reselection. |
| <code>binary/2026.11.26-08.32_research_native-adoption-latency-h1-h2.md</code> | research | Test n2&#x27;s H1 retry-starvation and H2 stale native ownership hypotheses; deliver sampled latency distributions and bound the run23 forced-go exit cause. |
| <code>binary/2026.11.26-08.48_research_hero-engagement-nooverride-gap.md</code> | research | Explain sampled run24/24r hero target and position choices and propose a post-freeze soft scoring experiment. |
| <code>binary/2026.11.26-08.59_research_run27-adoption-verdict.md</code> | research | Deliver n2&#x27;s first-priority run27 adoption, Guardian-response, refusal and combat-interference audit; explain the stationary episode. |
| <code>binary/2026.11.26-09.00_research_native-refusal-cause-and-soft-response.md</code> | research | Bound the actual reason for run27 local refusal caps and propose a minimal soft alternative-goal response. |
| <code>binary/2026.11.26-09.08_research_24-24r-jank-verdict-table.md</code> | research | Deliver n2&#x27;s single24/24r structure and B6-KNOWN verdict table, with upside, hot-stove timing and explicit candidate/count limits. |
| <code>binary/2026.11.26-09.12_research_run27r-adoption-repeat.md</code> | research | Deliver n2&#x27;s priority repeat of the27 adoption and near-Guardian inward-retreat audit; separate native JSON accounting from binary capture loss. |
| <code>binary/2026.11.26-09.43_research_run28a-distinct-events-and-damage.md</code> | research | Count distinct28a failures and distinguish the real damage increase from an unproven validation benefit. |
| <code>binary/2026.11.26-09.56_research_run29-lane4-no-front-reversal-churn.md</code> | research | Locate run29lane4excess reversals relative to sampled no-front fallback and actual goal requests before29r. |
| <code>binary/2026.11.26-10.01_research_positional-passivity-noon-options.md</code> | research | Compare27-line positional contact with NativeC/Cr and list post-noon soft levers with risks. |
| <code>binary/2026.11.26-10.02_research_friendly-guardian-stand-stalls.md</code> | research | Explain all three stationary episodes on the27 freeze line, census friendly structure footprint overlaps, and propose a finite physical-clearance cost without implementing or promoting a candidate. |
| <code>binary/2026.11.26-13.32_research_run32-matched-proximity.md</code> | research | Deliver n2&#x27;s matched29/29r/32 proximity and per-lane measurements with the sparse admission cohort kept separate. |
| <code>binary/2026.11.26-13.36_research_run31-clearance-and-executor-gap.md</code> | research | Deliver run31 matched contact, clearance-prior coverage and the standing far-NONE executor diagnostic across29/29r/32/31. |
| <code>binary/2026.11.26-13.45_research_run33-matched-proximity.md</code> | research | Deliver run33&#x27;s matched raw proximity and native-override standing split against29/29r. |
| <code>binary/2026.11.26-13.53_research_native-forced-go-failure-and-drift.md</code> | research | Explain the native forced-go failure fallback and velocity-directed free movement underlying the run31 working hypothesis. |
| <code>binary/2026.11.26-13.57_research_resumed-matched-run-scoreboard.md</code> | research | Consolidate the completed29/29r/31/32/33/34retry per-lane metrics, standingA/Breceipts and34decay-applicability checks. |
| <code>binary/2026.11.26-14.04_research_run36-matched-proximity-and-request-spans.md</code> | research | Run 36: matched proximity and native request spans |
| <code>binary/2026.11.26-14.15_research_run37-failure-audit-and-native-request-spans.md</code> | research | Run 37: completed failure audit and native request spans |
| <code>binary/2026.11.26-14.29_research_6871-three-signature-candidates.md</code> | research | Stage three statically verified6871 signature candidates without modifying the framework. |
| <code>binary/2026.11.26-14.36_research_36r-lane6-native-override-contact.md</code> | research | Classify the run-36r lane-6 Guardian contact and test whether StandReacquire ordered inward motion. |
| <code>binary/2026.11.26-14.49_research_6871-upstream-and-copy-verification.md</code> | research | Close isolated-copy signature verification and report upstream audit leads. |
| <code>binary/2026.11.26-15.36_research_6871-joined-abi-audit.md</code> | research | 6871 joined ABI audit — n8, with n7 control/protobuf slice |
| <code>binary/2026.11.26-15.41.55_run36-6871-user-demo-held/2026.11.26-15.41_plan_user-demo36-on6871.md</code> | plan | Pin a held client-joinable freeze36 demonstration on isolated6871. |
| <code>binary/2026.11.26-15.48_n4-passivity-trade-price/2026.11.26-15.57_spec_passivity-price-fidelity-gates.md</code> | spec | Release the passivity-price source for review with explicit fidelity and jank gates. |
| <code>binary/2026.11.26-16.18_n4-native6871-versus6868/2026.11.26-16.18_research_native6871-versus6868-one-table.md</code> | research | Compare completed6871 NativeC with the6868 NativeC targets and repeat. |
| <code>binary/2026.11.26-16.29_n4-bakeoff-a36-6871-table/2026.11.26-16.29_research_bakeoff-a36-6871-one-table.md</code> | research | Give the first observed6871 run36 comparison and capture-aware jank headline. |
| <code>binary/2026.11.26-16.33_research_locket1-native-buy-cast-6871.md</code> | research | LOCKET-1: native purchase and item activation, isolated 6871 |
| <code>binary/2026.11.26-16.43.47_n4-bakeoff-scoreboard/2026.11.26-16.43_research_bakeoff-scoreboard.md</code> | research | Maintain the capture-aware6871 bake-off scoreboard. |
| <code>binary/2026.11.26-16.45.34_n4-bakeoff-scoreboard/2026.11.26-16.45_research_bakeoff-scoreboard.md</code> | research | Maintain the capture-aware6871 bake-off scoreboard. |
| <code>binary/abi-6871-n8/n7/2026.11.26-15.09_research_firstbot-control-and-usercmd-abi.md</code> | research | Supply n7&#x27;s reviewable 6868-to-6871 raw-control, usercmd, protobuf and FirstBot source slice to n8&#x27;s joined compatibility audit. |
| <code>binary/abi-6872-n8/2026.11.26-21.52_research_6872-static-abi-diff.md</code> | research | Report the read-only6871-to6872 configured binding comparison and its exact assurance limits before any runtime move. |
| <code>binary/aim-adapter-6871-n7/2026.11.26-16.13_research_6871-aim-adapter-evidence-gates.md</code> | research | Audit the 6871 aim-adapter smoke and specify evidence needed for a functional bake-off claim. |
| <code>binary/aim-adapter-bakeoff-n8/2026.11.26-16.44_research_full-run-aim-adapter-proof.md</code> | research | Full 6871 bake-off (a)/(b): aim adapter remains unproved |
| <code>binary/capture-regression-n8/2026.11.26-16.59_research_capture-pool-backpressure-fix.md</code> | research | Diagnose retained 6871 trace loss and deliver a minimal telemetry-only fix for review. |
| <code>binary/client-bot-names-n7/2026.11.26-17.28_research_client-bot-display-name-source.md</code> | research | Explain the client display path behind run48 missing scoreboard names. |
| <code>binary/executor-independence-n7/2026.11.26-18.45_reference_executor-independence-scenarios.md</code> | reference | Document constructed executor-independence fixtures and known legacy divergences for step0. |
| <code>binary/lr-v1-n8-host-proof/2026.11.27-00.37_reference_lr-host-ready.md</code> | reference | Hand off the signed-base lighter recorder candidate with exact binaries and scoped offline proof. |
| <code>binary/run48-vs47-n8/2026.11.26-17.23_research_run48-run47-nativec-comparison.md</code> | research | Give one matched per-seat table for RUN48, RUN47 and fresh6871 Native C. |
| <code>binary/schedule-classification-6872-n8/2026.11.26-22.38_research_6872-schedule-classification.md</code> | research | Pin build6872 schedule/local-task classifications for n6/n7&#x27;s bounded re-task observation. |
| <code>binary/step5-common-utility-n7/26ce628/2026.11.26-19.12_spec_step5-common-utility-state.md</code> | spec | Describe held step5 implementation, intentional behavior deltas, tests and landing prerequisites. |
| <code>binary/step5-common-utility-n7/517e359/2026.11.26-19.12_spec_step5-common-utility-state.md</code> | spec | Describe held step5 implementation, intentional behavior deltas, tests and landing prerequisites. |
| <code>binary/sticky-hot-stove-n8/2026.11.26-17.31_research_sticky-hot-stove-offline-runtime-check.md</code> | research | Test historical-zone release latching and bound its contribution to RUN48. |
| <code>binary/sticky-hot-stove-n8/2026.11.26-18.07_research_run48-sticky-hot-stove-timeline.md</code> | research | Explain the RUN48 Sapphire lane-6 retreat latch with an episode timeline and reconstructed saved-zone geometry. |
| <code>binary/tower-target-gate-n8/2026.11.26-17.58_research_tower-target-gate-runs43-48.md</code> | research | Measure admitted in-range tower target scores and identify their negative contributions in runs 43–48 without changing code. |
| <code>binary/twelve-6871-validation-n7/2026.11.26-16.45_research_twelve-spawn-priors-on-6871.md</code> | research | Audit all741f2d2 twelve-seat positions against retained6871 navigation and map geometry. |
| <code>binary/twelve-first-birth-n7/2026.11.26-15.41_research_twelve-first-birth-snap-failure.md</code> | research | Diagnose the first twelve-seat validation failure and provide a minimal fixed-seed/diagnostic proposal without changing the fixture or running the game. |
| <code>binary/type-b-6871-n7/2026.11.26-15.25_research_6871-type-b-route-failure-inputs.md</code> | research | Identify 6871 forced-go failure conditions and existing goal inputs relevant to Type-B retreat failures, without runtime calls or setters. |
| <code>evidence/2026.11.25-23.52_env_tier1-decoder.md</code> | env | Record the preexisting decoder used for read-only native resource research. |
| <code>evidence/movement-acceptance/review-intake/2026.11.26-03.43_user-thinking_overnight-goals-and-jank.md</code> | user-thinking | Overnight goals (2026.11.26, 03:20 to 12:00), the jank doctrine and the stretch target, so every agent works to the same bar. |
| <code>evidence/n6-tower-review2/2026.11.26-23.24_reference_tower-rewind-speed-review-controls.md</code> | reference | Close n9&#x27;s23.14 rewind/minimum-speed survivors and bound the finisher claim. |
| <code>evidence/step0-capture-candidate-v1/2026.11.26-19.35_reference_complete-boundary-recorder.md</code> | reference | Describe the opt-in recorder, its exact snapshot boundaries and outstanding runtime gates. |
| <code>evidence/step0-capture-candidate-v2/2026.11.26-20.08_reference_scoped-recorder-ab-smoke.md</code> | reference | Pin the declared two-seat recorder transport and the adopted recorder-off/on smoke protocol. |
| <code>evidence/step0-capture-candidate-v2/2026.11.26-20.20_reference_guard-resolver-read-proof.md</code> | reference | Pin exact predicate/resolver capture and its getter-count/source-erasure evidence. |
| <code>evidence/step0-capture-candidate-v3/2026.11.26-20.31_reference_recorder-burst-and-auxiliary-skip.md</code> | reference | Record the approved pre-smoke queue and auxiliary-oversize hardening after recorder 2dd38be. |
| <code>evidence/step0-capture-candidate-v4/2026.11.26-20.31_reference_recorder-burst-and-auxiliary-skip.md</code> | reference | Record the approved pre-smoke queue and auxiliary-oversize hardening after recorder 2dd38be. |
| <code>evidence/w1-hold-n7/d17663a/2026.11.26-23.10_spec_hold-native-intent-witness.md</code> | spec | Define the held, default-off W1 Hold re-task witness and the first-run latency evidence. |

## Native bot study

Folder: `2026.11.25-23.40_effort_native-bot-study`.

| Record | Type | Purpose |
|---|---|---|
| <code>00_README.md</code> | index | Native bot study effort |
| <code>tier1-api-research/2026.11.25-23.49_research_native-bot-controls.md</code> | research | Map native bot steering and call surfaces with versioned sources and explicit build6868 verification limits. |
| <code>tier1-api-research/2026.11.25-23.51_research_native-bot-controls.md</code> | research | Map native bot steering and call surfaces with versioned sources and explicit build6868 verification limits. |
| <code>tier1-api-research/2026.11.25-23.57_research_native-bot-controls.md</code> | research | Map native bot steering and call surfaces with versioned sources and explicit build6868 verification limits. |
| <code>tier1-api-research/2026.11.25-23.58_research_native-bot-controls.md</code> | research | Map native bot steering and call surfaces with versioned sources and explicit build 6868 verification limits. |
| <code>tier1-api-research/2026.11.26-00.01_research_brain-enemy-schedule-preconditions.md</code> | research | Establish reachability and preconditions for the admitted-enemy named-attack-schedule probe. |
| <code>tier1-api-research/evidence/2026.11.25-23.52_env_tier1-decoder.md</code> | env | Record the preexisting decoder used for read-only native resource research. |
| <code>tier2-decompilation/2026.11.25-23.48_research_native-brain-static-map.md</code> | research | Map isolated native bot RTTI, target priority, aim and fire code and their difficulty-data consumers. |
| <code>tier2-decompilation/2026.11.25-23.50_research_native-brain-static-map-v2.md</code> | research | Map isolated native bot RTTI, target priority, aim and fire code and their difficulty-data consumers. |

## Decompilation investigation

Folder: `2026.11.25-23.58_effort_modern-game-decompilation`.

| Record | Type | Purpose |
|---|---|---|
| <code>2026.11.26-00.05_index_modern-game-decompilation.md</code> | index | Orient the team to n4&#x27;s modern game decompilation effort, sources and proposed Deadlock pilot. |
| <code>2026.11.26-00.05_plan_deadlock-native-brain-decompilation.md</code> | plan | Propose a bounded, evidence-preserving decompilation workflow for n8 without authorizing installations or runtime work. |
| <code>2026.11.26-00.05_research_decompilation-primary-source-register.md</code> | research | Record primary-source coverage and the limits of this decompilation research collection. |
| <code>2026.11.26-00.05_research_decompilers-and-llm-integrations.md</code> | research | Compare current decompilers, LLM bridges and learned models with compatibility, cost, licensing and accuracy limits. |
| <code>2026.11.26-00.05_research_modern-game-decompilation-state.md</code> | research | Explain game decompilation goals, matching communities, tooling and recent attributed successes. |
| <code>2026.11.26-00.05_research_source2-recovery-and-boundaries.md</code> | research | Explain Source-family evidence recovery, validation and legal and ethical boundaries. |
| <code>2026.11.26-00.19_plan_ghidra-approved-install-recipe.md</code> | plan | Pin an isolated Ghidra/JDK installation and three-function headless pilot, ready for explicit release of the install hold. |
| <code>2026.11.26-00.19_review_native-static-map-adversarial-audit.md</code> | review | Separate strong static anchors from heuristic discovery, missing semantics and runtime-only claims in n8 canonical maps. |
| <code>2026.11.26-00.21_env_ghidra-approved-install.md</code> | env | Record scoped first-party Ghidra acquisition and tool locations under USER approval. |
| <code>2026.11.26-00.34_research_ghidra-native-three-function-results.md</code> | research | Record the approved isolated Ghidra/JDK install and actual three-function pseudo-C exports reviewed against n8 disassembly. |

## Bot work items and sprint records

Folder: `bot/tickets`.

| Record | Type | Purpose |
|---|---|---|
| <code>2026.11.26-03.21_reference_jank-triage-ledger.md</code> | reference | N2&#x27;s single jank-triage ledger: every observed JANK item, ranked by severity, with an owner, a cause hunt, a fix and the measured count that must drop in the next run. |
| <code>2026.11.26-05.26_reference_overnight-run-ledger.md</code> | reference | Maintained source-cited run ledger for USER&#x27;s noon review: run identity, jank, fidelity, callback cost, capture limits and outstanding decisions. |
| <code>2026.11.26-07.00_helper_noon-report-and-decisions.md</code> | helper | Give USER an edit-ready account of the demo, measured fidelity, rejected attempts and noon decisions. |
| <code>2026.11.26-07.00_reference_resolved-jank-walkthrough.md</code> | reference | Walk through every J/B issue with observed symptoms, bounded causes, fixes, fidelity checks and evidence. |
| <code>2026.11.26-14.35_helper_what-to-watch-for.md</code> | helper | Give USER a short observational guide for a future client-compatible demo, with measured limits and sources. |
| <code>doing/028_integrated-combat-farm-loop.md</code> | ticket | Bot locates, reaches, aims at and kills heroes, troopers and camps by ordinary attack |
| <code>doing/034_leashing-slice.md</code> | ticket | Leashing slice: 3v3 bots show dynamic aggression and caution in lane |
| <code>done/001_server-copy-runs-deadworks.md</code> | ticket | Separate server copy runs Deadworks v0.6.5 headless on localhost |
| <code>done/002_headless-bots-move-both-modes.md</code> | ticket | Headless probe adds bots that move in path and brain modes |
| <code>done/003_world-state-snapshot-log.md</code> | ticket | Per-second world-state snapshot log runs for 10 minutes |
| <code>done/004_laning-stays-behind-wave.md</code> | ticket | Laning bot stays in its assigned lane, with or behind its friendly wave |
| <code>on-hold/005_laning-secures-enemy-trooper-souls.md</code> | ticket | Laning bot secures souls released by enemy trooper kills |
| <code>on-hold/006_laning-denies-friendly-trooper-souls.md</code> | ticket | Laning bot shoots souls released by friendly trooper deaths to deny them |
| <code>on-hold/007_resource-readiness-observed.md</code> | ticket | Each bot&#x27;s resource readiness is computed and logged every second |
| <code>on-hold/009_rune-rotation-at-four-forty.md</code> | ticket | Around 4:40 the bot rotates to the five-minute rune, takes it and returns |
| <code>on-hold/010_target-classification-fight-farm.md</code> | ticket | Bot classifies each target as fight or farm, including heavy boxes |
| <code>on-hold/011_ability-use-by-context.md</code> | ticket | Bot conserves designated abilities on camps and uses them on players |
| <code>on-hold/012_readiness-and-farm-scorecard.md</code> | ticket | Engagement score combines readiness, relative farm, distance and nearby support |
| <code>on-hold/013_structure-support-weights.md</code> | ticket | Aggression rises near allied structures, reduced when an unmatched force can dive |
| <code>on-hold/014_perception-boundary.md</code> | ticket | Policy inputs pass through a perception boundary separate from raw observations |
| <code>on-hold/015_builds-and-real-buying.md</code> | ticket | Bot buys along a static per-hero build through the native shop |
| <code>on-hold/016_phase-transition-laning-to-roaming.md</code> | ticket | Bot opens roaming on USER&#x27;s guardian rules R1-R3 |
| <code>on-hold/029_three-lane-front.md</code> | ticket | Bot maintains the connected three-lane line of scrimmage and uses it |
| <code>on-hold/030_proactive-laning-exit.md</code> | ticket | Bot opens roaming when both other lanes roam, with the 15-minute ramp |
| <code>on-hold/033_heavy-box-reward-attribution.md</code> | ticket | Heavy-box reward is natively attributed to the box and the breaking subject |
| <code>sprints/01_sprint.md</code> | sprint | Project work record; no purpose field was recorded. |
| <code>sprints/02_sprint.md</code> | sprint | Project work record; no purpose field was recorded. |
| <code>sprints/03_sprint.md</code> | sprint | Project work record; no purpose field was recorded. |
| <code>sprints/04_sprint.md</code> | sprint | Project work record; no purpose field was recorded. |
| <code>sprints/05_sprint.md</code> | sprint | Project work record; no purpose field was recorded. |
| <code>sprints/06_sprint.md</code> | sprint | Project work record; no purpose field was recorded. |
| <code>sprints/07_sprint.md</code> | sprint | Project work record; no purpose field was recorded. |
| <code>sprints/08_sprint.md</code> | sprint | Project work record; no purpose field was recorded. |
| <code>sprints/09_sprint.md</code> | sprint | Sprint 09 |
| <code>todo/008_early-routine-two-minutes.md</code> | ticket | At about two minutes the bot pushes to the enemy guardian, takes a near camp, buys and returns |
| <code>todo/017_roaming-wave-before-camp.md</code> | ticket | Roaming bot prefers a catchable lane wave over jungle farm and pushes until unsafe |
| <code>todo/018_enemy-side-farm-and-sinners.md</code> | ticket | Bot prefers safe enemy-side camps and Sinner&#x27;s Sacrifice, then works back |
| <code>todo/019_ganks.md</code> | ticket | Bot ganks another lane with ready combat power and spends souls first |
| <code>todo/020_walker-defense-priority.md</code> | ticket | Bot defends threatened walkers, including other lanes, above other roaming goals |
| <code>todo/021_phase-transition-to-ending.md</code> | ticket | Bot enters ending after walker losses and coordinates pressure |
| <code>todo/022_mid-boss-and-crystals.md</code> | ticket | Bot takes or contests Mid Boss and secures or steals crystals with heavy melee |
| <code>todo/023_urn-carry-and-contest.md</code> | ticket | Bot carries the urn by the vent route, and contests or intercepts urns |
| <code>todo/024_rift-capture.md</code> | ticket | Bot captures Rift and favours Rift fights when behind |
| <code>todo/025_base-attack-shrines-patron.md</code> | ticket | Bot attacks shrines first, cracks the patron, and enters the pit for the final phase |
| <code>todo/026_base-defense-pit-grouping.md</code> | ticket | Defending bots group in the pit and avoid isolated deaths |
| <code>todo/027_end-to-end-lifelike-sme-gate.md</code> | ticket | The assembled bot plays full matches and the SME judges it lifelike |
| <code>todo/031_gank-purposes.md</code> | ticket | Bot ganks to restore a losing lane or help destroy its guardian, favouring a ready CC ultimate |
| <code>todo/032_full-match-runner-and-local-recording.md</code> | ticket | A complete match runs and is recorded locally for review |
| <code>todo/035_melee-dueling-subsystem.md</code> | ticket | Bots visibly participate in melee duels with enemy heroes |

## Versioned implementation records in the package

Folder: `[package] bot/code-r2/docs`.

| Record | Type | Purpose |
|---|---|---|
| <code>2026.11.26-01.16_spec_valve-aim-research-adapter.md</code> | spec | Integrate one shared native aim/fire adapter into research runs5/6 without taking build ownership. |
| <code>2026.11.26-04.29_spec_hot-stove-utility.md</code> | spec | Hand off the AI-on-first hot-stove utility and its explicit observation/release limits. |
| <code>2026.11.26-04.44_reference_movement-goal-delegation.md</code> | reference | Hand off the bounded native-goal delegation candidate and distinguish offline checks from native acceptance. |
| <code>2026.11.26-05.05_reference_target-receipt-coalescing.md</code> | reference | Reduce duplicate native-target diagnostic traffic while preserving command and disagreement evidence. |
| <code>2026.11.26-05.20_spec_j1-net-value-positioning.md</code> | spec | Hand off J1 per-position diagnostics and net-value positioning for the AI-on delegation seats. |
| <code>2026.11.26-06.00_spec_run16-admitted-targets-and-neutral-override.md</code> | spec | Define run16&#x27;s neutral target choice, admitted enemy producer corrections and bounded diagnostic receipts on880f9ad. |
| <code>2026.11.26-06.40_spec_run17-goal-commitment-and-bounded-evidence.md</code> | spec | Pin run17&#x27;s finite goal commitment, admitted-bearing object wire and coverage-preserving command evidence. |
| <code>2026.11.26-07.17_spec_run22-completed-goal-lifecycle.md</code> | spec | Define the approved completed-goal lifecycle correction on run17 while preserving new intent, safety and real recovery. |
| <code>2026.11.26-07.26_spec_run23-hot-stove-victim-dispatch.md</code> | spec | Restore owned hot-stove damage recording for plain API victim wrappers as a separate run23 change on unchanged run22. |
| <code>2026.11.26-07.37_spec_run24-persona-on-run23.md</code> | spec | Port the approved persona experiment onto the run23 lifecycle and hot-stove lineage. |
| <code>2026.11.26-08.33_spec_run27-receipt-limited-reassertion.md</code> | spec | Prepare receipt-triggered bounded delegated-leg reassertion without restarting native path setup. |
| <code>2026.11.26-13.37_spec_run36-receipt-stand-reacquisition.md</code> | spec | Restore completed stand requests after receipt-proven far native drift. |
| <code>2026.11.26-16.34_reference_bot-scoreboard-names.md</code> | reference | Document the names-only fixture candidate and pinned naming API. |
| <code>2026.11.26-17.10_spec_run48-explicit-personas-and-names.md</code> | spec | Pin run48&#x27;s run36 walking/persona contrast with actual-loaded-profile names. |
| <code>2026.11.26-18.39_session_step1-contracts-host.md</code> | session | Record step-1 Contracts and inert legacy Host wrapper for review before replay-neutral landing. |
| <code>2026.11.26-18.48_session_step3-4-perception-preparation.md</code> | session | Record staged perception ray and shared range extraction with ordered landing gates. |
| <code>2026.11.26-19.06_reference_step0-pinned-corpus.md</code> | reference | Hand off the frozen run 43–48 corpus and validated historical replay inputs. |
| <code>2026.11.27-03.50_reference_ending-content.md</code> | reference | Ending content handoff: base, shrines, native Patron phases/pit, and mid-boss through shared FAB utility. |
| <code>2026.11.27-03.57_reference_prescribed-purchase-port.md</code> | reference | Define the prescribed-build purchase policy, native interception adapter body and receipt boundary. |
| <code>2026.11.27-04.03_reference_run61-cumulative-package.md</code> | reference | One run-61 integration commit: phase/push, ending, wall-cadence guard, ability port. |
| <code>2026.11.27-04.16_reference_roaming-fab-options.md</code> | reference | Describe the flag-gated FAB roaming content and its explicit mechanic gaps. |
| <code>2026.11.27-04.20_reference_run62-cumulative-package.md</code> | reference | Run62 one-commit integration: sustained structure fire, grouping, safe retreat availability, priority evidence and recording companion. |
| <code>2026.11.27-04.33_reference_ending-candidate-phase-gate.md</code> | reference | Fix premature ending sensing/candidates; run63 feature handoff and run61 audit evidence. |
| <code>2026.11.27-04.35_reference_run63-cumulative-package.md</code> | reference | Describe the one-commit run63 ALL-ON cumulative package on the accepted run62 product. |
| <code>2026.11.27-04.55_reference_rune-option-run64.md</code> | reference | Flagged FAB ALWAYS Rune option and bounded ordinary heavy-melee delivery for run64. |
| <code>2026.11.27-05.07_helper_run64-cumulative-package.md</code> | helper | Describe the one-commit run64 cumulative arm, its source components and live limits. |
| <code>2026.11.27-05.09_reference_mid-boss-option-run65.md</code> | reference | Flagged ENDING Mid Boss option using current6875 damage-window and own-pit facts. |
| <code>2026.11.27-05.19_helper_run65-cumulative-package.md</code> | helper | Describe the one-commit run65 cumulative package and the distinction between offline checks and native outcomes. |
| <code>2026.11.27-05.24_reference_passive-native-zipline-witness.md</code> | reference | Passive native-first zipline measurement for n2&#x27;s05.17 ruling, before any transport arm. |
| <code>2026.11.27-05.34_reference_roaming-zipline-option-run66.md</code> | reference | DefaultOFF native zipline travel adapter for existing long ROAMING goals, held pending the native-first witness. |
| <code>2026.11.27-05.42_research_sustained-structure-sight-starvation.md</code> | research | Explain the run-64 pre-navigation refusal and the bounded producer scheduling repair for run 67. |
| <code>2026.11.27-05.43_reference_rune-public-approach.md</code> | reference | Repair run64&#x27;s zero Rune offers with public-site approach and bounded own-sight inspection. |
| <code>2026.11.27-05.51_helper_run67-cumulative-package.md</code> | helper | Describe the one-commit run67 sight-priority, rune-approach and level-up input composition. |
| <code>2026.11.27-06.08_research_run65-hold-renewal-repair.md</code> | research | Document the remaining run-65 hold stall and a bounded shared-utility renewal repair. |
| <code>2026.11.27-06.24_helper_run69-cumulative-package.md</code> | helper | Describe the one-commit run69 transport, ending and aligned hold-progress composition. |
| <code>2026.11.27-06.28_reference_ending-staged-route-tuning.md</code> | reference | Implement run64 ENDING route/hazard tuning without discounting structure danger. |
| <code>2026.11.27-06.32_research_run67-recovery-hold-bypass.md</code> | research | Explain the tested full-health recovery bypass of the run-67 hold exit and its bounded repair. |
| <code>2026.11.27-06.35_spec_zipline-quick-run-measurements.md</code> | spec | Define run69 zipline quick-run outcomes and fill missing physical/timing evidence without transport behavior changes. |
| <code>2026.11.27-06.37_helper_run70-cumulative-package.md</code> | helper | Describe the run70 six-versus-six outcome arm and its conditional zipline flag. |
| <code>2026.11.27-06.51_research_run68-rune-collection-gap-and-fix.md</code> | research | Diagnose run68&#x27;s pre-melee rune gap and prepare a flagged current-pickup utility correction for72. |
| <code>2026.11.27-07.08_helper_run72-cumulative-package.md</code> | helper | Describe the run72 cumulative outcome arm and distinguish its measured and unproved behaviors. |
| <code>2026.11.27-07.14_research_walker-slam-damage-evidence.md</code> | research | Identify native Walker slam damage and record qualified hit counts without changing policy. |
| <code>2026.11.27-07.27_spec_ending-finish-run73.md</code> | spec | Prepare a small default-OFF ENDING finishing correction for73 using existing sight and execution seams. |
| <code>2026.11.27-07.32_helper_run73-cumulative-package.md</code> | helper | Pin the single-commit run73 package and its explicit environment delta. |
| <code>2026.11.27-07.39_helper_run74-null-leg-delegation.md</code> | helper | Describe run74&#x27;s default-OFF native movement fallback for the run71 null-authored-leg stall. |
| <code>2026.11.27-07.44_spec_zipline-native-ride-guard.md</code> | spec | Replace the enabled zipline adapter&#x27;s match-global native-observation veto with a current actor/life ride guard. |
| <code>2026.11.27-07.55_helper_run75-cumulative-package.md</code> | helper | Describe the cumulative run75 outcome arm, guarded transport test and source/runtime compatibility limits. |
| <code>2026.11.27-08.06_spec_rune-sight-share75.md</code> | spec | Correct the rune fresh-sight consumer mismatch and add the requested startup registration assertion without extra ray allocation. |
| <code>2026.11.27-08.09_helper_sustained-trade-gate-run76.md</code> | helper | Close the sustained-pressure cost-side bypass, preserving unknown compatibility under n2&#x27;s ruling. |
| <code>2026.11.27-08.12_helper_hero-encounter-cost-run76.md</code> | helper | Price unknown incoming hero encounter damage explicitly instead of zero in JoinFight/Gank. |
| <code>2026.11.27-08.17_helper_run76-cumulative-package.md</code> | helper | Pin run76 as run75 plus the two approved cost-side corrections. |
| <code>2026.11.27-08.22_research_slam-primary-entity-identity-run77.md</code> | research | Recover native stomp identity when Info.Ability.AbilityName is null, and recount retained run73 evidence. |
| <code>2026.11.27-08.34_helper_run77-slam-only-package.md</code> | helper | Close run77 slam-only under n1/n2&#x27;s cutoff ruling. |
| <code>2026.11.27-08.43_helper_run78-ending-route-lane-package.md</code> | helper | Close run78 with the approved ending physical-route lane correction. |
| <code>2026.11.27-09.28_helper_retreat-structure-safe.md</code> | helper | Prevent RetreatHeal from selecting goals inside known enemy defense ranges or moving initially inward under a defense. |
| <code>2026.11.27-09.33_helper_run80-rune-retreat-safe-package.md</code> | helper | Hand off run80 as one cumulative commit on the final approved run79 product plus the approved retreat-destination safety fix. |
| <code>2026.11.27-10.18_helper_run81-ending-support-package.md</code> | helper | Hand off run81 ending-support composition, the Rune BL3 blacklist and3000s cap with explicit6880-or6877 routing. |
| <code>2026.11.27-13.20_spec_utility-winner-diagnostic.md</code> | spec | Define the utility selector&#x27;s winning-option diagnostic and its evidence limits. |

## Navigation

1. [Contents](../D00_00_README.md)
2. [Next: FAB specification](R2_FAB_1_1.md)
