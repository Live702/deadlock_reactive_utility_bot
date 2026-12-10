**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.12.03-12.06
**Updated:** 2026.12.03-12.06
**Purpose:** Index and introduce deadlock bot: handover docs.
**Audience:** The receiving developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (scrubbed author root path)

```tags
RM.doc.kind: index
RM.lifecycle.stage: maintained
RM.prov.author: n3 (Codex), preparing the index header
RM.prov.grounding: Retained index body; metadata header added on 2026.12.03-12.06 under USER's visible-header instruction.
```

# Deadlock bot: handover docs

Prepared 2026-12-01 for a receiving developer taking over the work. Drafted by n4 (Claude, bound servitor) and re-framed on 2026-12-01 at USER's ruling. Nothing here is accepted by USER until they say so. The labels below govern every technical claim.

## What the project was for

The goal was **a reactive utility AI that plays Deadlock the way USER's meta document describes**, an intelligent bot whose choices change with the game state (wave, pressure, health, abilities, objectives), delivered with as much helpful packaged code as possible. The decision layer is ours.

Valve's own bot code is in the final system for one reason: we judged that writing our own aim and our own movement was too slow to finish, and our own aim and movement tests came out fairly bad (USER's statement of the reason, 2026-12-01 23:10). The chapters below set out how far our own aim and movement got, what they stuck on, and why they were set aside. The final system is Valve's bot driven through the exposed layer (Deadworks and the native bridge) with what our decompilation work gave us. The effort to replicate Valve's brain, and the unresolved question whether the replica matches it (rule A), is a second chapter, not the frame.

Labels: **TESTED** means counted from a game run by a script the team ran; **SUPPORTED** means read in code, decoded or unit tested but not shown in a game, or taken from a team note and not recomputed; **UNKNOWN** means no file in our records shows it.

## The story, in reading order

Chapters 1 to 7 are being written now; each link opens a stub that names its owner, sources and contents until the chapter replaces it.

1. [The goal: a reactive utility bot that follows the meta](D108_2026-12-01-23-17_helper_ch-01-goal-and-reactive-utility.md)
2. [What the utility brain achieved before Valve code came in](2026.12.01-23.15_helper-stub_story-02-what-the-utility-brain-did.md)
3. [Our own pathing and movement: how far it got and why it stalled](2026.12.01-23.15_helper-stub_story-03-homebrew-pathing-and-movement.md)
4. [Our own aim: how far it got and why it stalled](2026.12.01-23.15_helper-stub_story-04-homebrew-aim.md)
5. [Why Valve's code is used at all](D109_2026-12-01-23-17_helper_ch-05-why-valve-code.md)
6. [The exposed layer: Deadworks and the native bridge](2026.12.01-23.15_helper-stub_story-06-exposed-api-layer.md)
7. [What the decompilation work gave us](2026.12.01-23.14_helper_ch-decompilation-what-it-gave-us.md)

## Chapter two: the Valve-brain replica and rule A

1. [Handover state](2026.12.01-18.24_helper_handover-state.md). What does not work, what does, and what comes next. Rule A (that the replica picks what Valve's brain picks) is not shown.
2. [Run ledger](2026.12.01-18.24_helper_run-ledger.md). Runs 154 to 187 with commits, flags, outcomes and the parked candidate commits.
3. [Build facts](2026.12.01-18.24_helper_build-facts-6883-live-moving.md). The isolated build, the moving live build and what a migration costs.

## Reference and records

1. [Feature matrix: Valve's bot against the replica](2026.12.01-18.24_helper_feature-matrix-valve-bot-vs-replica.md). Supported.
2. [One-page report](2026.12.01-18.24_helper_one-page-report.md). The short state of the project.
3. [Index of USER and front-chat records](2026.12.01-18.24_index_user-and-front-chat-records.md). USER's voice records and the front chat, kept as sources.
4. [Supporting material](.super/00_README.md). The detailed report, the standing rule A page and the full run register.
5. [Technical documentation](.super/system-docs-r2/docs-r2/00_README.md). Architecture, execution interfaces, diagrams and reference pages, our analysis, supported.
6. [Native-bridge studies](.super/system-docs-r2/native-bridge/00_README.md). Aim and movement reconstruction studies and runbooks.
7. [USER rulings and thinking](.super/user-records/00_README.md). The preserved source records.

## What is not here

1. **Code.** The bot code is in the sibling `bot` folder. No game binaries: build references and what to obtain are in the build facts.
2. Raw decompiler or disassembly output, game data files, byte signatures of Valve's machine code and user paths are not included.
3. The team's mail, brains and instance records are not included.

## Open these docs

Double-click `open-docs.cmd` in the handover folder on Windows. On Linux, macOS or WSL run `sh open-docs.sh` from that folder, then open the localhost address printed by the viewer.

From the sibling `docviewer` folder in the handover's source repos directory, run:

```sh
python3 -I serve.py --docs "../2026.12.01-18.07_deadlock_bot/bot docs" --port 8021 --open
```

On Windows, run `start-viewer.cmd` from that folder with `--docs "..\2026.12.01-18.07_deadlock_bot\bot docs" --port 8021`. Open the localhost address printed by the viewer and keep its terminal open. No package installation is needed.

## License

The `docviewer` and `alphalisk` folders are beside the `2026.12.01-18.07_deadlock_bot` folder in the source repos directory. The viewer is MIT-licensed, copyright 2026 {company}; its bundled third-party notices are retained. The framework has its own MIT licence and copyright-holder placeholder. Those licences do not change the status of Valve or other third-party material.
