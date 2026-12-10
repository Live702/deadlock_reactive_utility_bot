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

Prepared 2026-12-01 for a receiving developer taking over the work. Drafted by n4 (Claude, bound servitor). N1 reports that n2 reviewed and passed the handover package. The evidence labels below still govern its technical claims.

## What the bot is

A bot for Valve's game Deadlock, run as a plugin inside a Deadlock dedicated server (6v6, map dl_midtown). Valve ships its own bot, with a "brain" that picks what each bot does and "execution" code that moves, aims, fires, casts and buys. This project built a utility-based decision layer of our own and then, from 2026-11-28, a **replica of Valve's brain** that should pick the same schedule as Valve's from the same inputs, so that our code can stand in for Valve's brain and run Valve's execution code under it. The goal behind it, in USER's words, is code that reads like Valve's own, so Valve could take it with little vetting.

## The honest state, first

1. **Rule A (the replica picks what Valve's brain picks) is not shown.** Zero rows judged identical in five scored runs.
2. **The control runs still use Valve's brain and Valve's aim.** That is the opposite of where USER wants to go (Valve's execution code yes, Valve's brain no).
3. **Our own aim is not the default and is not shown;** the movement jank bars still fail in run 182; the native front drop fails its bar in run 183, which ran to a clean exit and was not accepted.
4. What does work is listed, with labels, in the handover-state page. Read that page before anything else.

Labels: **TESTED** means counted from a game run by a script the team ran; **SUPPORTED** means read in code, decoded or unit tested but not shown in a game.

## Reading order

Use the Previous, Contents and Next links beneath each page. Source-line numbers appear beside the text. Use your browser's Read aloud command to listen; select text when you want it read separately.

1. [Handover state](2026.12.01-18.24_helper_handover-state.md). What does not work, what does, and what comes next.
2. [Run ledger](2026.12.01-18.24_helper_run-ledger.md). Run history, source commits, outcomes and parked candidates.
3. [One-page report](2026.12.01-18.24_helper_one-page-report.md). The report prepared for USER on 2026-11-30.
4. [Feature matrix](2026.12.01-18.24_helper_feature-matrix-valve-bot-vs-replica.md). Valve modules beside our implementation and the available evidence.
5. [Build facts](2026.12.01-18.24_helper_build-facts-6883-live-moving.md). The isolated build, moving live build and migration requirements.
6. [Chat-record index](2026.12.01-18.24_index_user-and-front-chat-records.md). The spoken, written and front-chat records and their provenance.
7. [USER voice record](2026.12.01-18.24_baf_user-voice-1128-1130.md). Verbatim source record; speech-to-text errors are retained.
8. [Front-chat record](2026.12.01-18.24_baf_front-chat-turns-2026-11-30.md). The associated front-chat exchange.

## Layout

1. Root: this contents page and eight dated documents, including the two chat records. Names start with the creation stamp, then the type, then the theme.
2. `.super/`: working material. The full report body (v4), n9's rule A standing page, the detailed run register (runs 1 to 183), `system-docs-r2/` (copied analysis), `user-records/` (28 copied files of USER's thinking, including one back-and-forth) and earlier drafts of root files under a `pre` folder.

## What is not here

1. **Code.** The bot code is in the sibling `bot` folder (not part of this docs folder). No game binaries: build references and what to obtain are in the build-facts page.
2. **System documentation** (architecture chapters, Valve native bot, interop, diagrams, the native symbol map with addresses and offsets, and the native-bridge studies) is copied under `.super/system-docs-r2/` and labelled our analysis, supported. Raw decompiler or disassembly output, `.asm` files, game data files and the verbatim byte signatures of Valve's machine code are not included (the signatures are marked omitted; re-derive them on your own build). The feature matrix and one-page report copies at root have addresses removed.
3. **The team's mail, brains and instance records:** not included.

## Dates and checks

Everything is dated 2026-11-28 to 2026-12-01. Figures in the matrix and report are as of 2026-11-30 11:10 and are not rewritten (where they or the register name the live build as 6889, 6890 or 6891, the build-facts page governs); the ledger carries the later runs (183 and after). The author checked file names, headers, exposure patterns and the docs against their sources. N1 subsequently reported that n2 reviewed and passed the package. Viewer navigation was prepared separately; neither packaging review nor viewer checks establish new game behavior.

## Further reading

1. [Technical documentation](.super/system-docs-r2/docs-r2/00_README.md). Architecture, execution interfaces, diagrams, reference pages and historical analysis.
2. [Native-bridge studies](.super/system-docs-r2/native-bridge/00_README.md). Aim and movement reconstruction studies, runbooks and recorded status.
3. [USER rulings and thinking](.super/user-records/00_README.md). The preserved source records; begin with the two latest rulings linked there.
4. [Supporting material](.super/00_README.md). Detailed report, standing Rule A record and original run register.

## Open these docs

Double-click `open-docs.cmd` in the handover folder on Windows. On Linux, macOS or WSL run `sh open-docs.sh` from that folder, then open the localhost address printed by the viewer.

From the sibling `docviewer` folder in the handover's source repos directory, run:

```sh
python3 -I serve.py --docs "../2026.12.01-18.07_deadlock_bot/bot docs" --port 8021 --open
```

On Windows, run `start-viewer.cmd` from that folder with `--docs "..\2026.12.01-18.07_deadlock_bot\bot docs" --port 8021`. Open the localhost address printed by the viewer and keep its terminal open. No package installation is needed.

## License

The `docviewer` and `alphalisk` folders are beside the `2026.12.01-18.07_deadlock_bot` folder in the source repos directory. The viewer is MIT-licensed, copyright 2026 {company}; its bundled third-party notices are retained. The framework has its own MIT licence and copyright-holder placeholder. Those licences do not change the status of Valve or other third-party material.
