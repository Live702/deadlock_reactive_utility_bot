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

Prepared 2026-12-01 for a receiving developer taking over the work. Drafted by n4 (Claude, bound servitor); first-party review by n2 is pending, so treat everything here as a draft until that review is noted.

## What the bot is

A bot for Valve's game Deadlock, run as a plugin inside a Deadlock dedicated server (6v6, map dl_midtown). Valve ships its own bot, with a "brain" that picks what each bot does and "execution" code that moves, aims, fires, casts and buys. This project built a utility-based decision layer of our own and then, from 2026-11-28, a **replica of Valve's brain** that should pick the same schedule as Valve's from the same inputs, so that our code can stand in for Valve's brain and run Valve's execution code under it. The goal behind it, in USER's words, is code that reads like Valve's own, so Valve could take it with little vetting.

## The honest state, first

1. **Rule A (the replica picks what Valve's brain picks) is not shown.** Zero rows judged identical in five scored runs.
2. **The control runs still use Valve's brain and Valve's aim.** That is the opposite of where USER wants to go (Valve's execution code yes, Valve's brain no).
3. **Our own aim is not the default and is not shown;** the movement jank bars still fail in run 182; the native front drop fails its bar in run 183, which ran to a clean exit and was not accepted.
4. What does work is listed, with labels, in the handover-state page. Read that page before anything else.

Labels: **TESTED** means counted from a game run by a script the team ran; **SUPPORTED** means read in code, decoded or unit tested but not shown in a game.

## Reading order

1. `handover-state`: what does not work, what does, what is next.
2. `run-ledger`: every run from 154 to 187 with commit, flags, change, outcome and label; which run is the snapshot (last completed run 187; last completed control run 183) and what each later or stopped run was; the four parked candidate commits (never accepted).
3. `one-page-report`: the report written for USER on 2026-11-30.
4. `feature-matrix`: everything Valve's bot does, by module, against what we implemented and what is shown in a game; a total, with its method stated.
5. `build-facts`: game builds (isolated server 6883; the live install keeps moving, read its steam.inf), and what a move to a newer build costs.
6. `index_user-and-front-chat-records` with the two chat records (`baf_user-voice…`, `baf_front-chat-turns…`): USER's own words. The two newest rulings in `.super/user-records/` (13:58 and 14:16 on 2026-11-30) override the earlier design.

## Layout

1. Root: this file and eight dated documents (plus the two chat records). Names start with the creation stamp, then the type, then the theme.
2. `.super/`: working material. The full report body (v4), n9's rule A standing page, the detailed run register (runs 1 to 183), `system-docs/` (copied analysis), `user-records/` (28 copied files of USER's thinking, including one back-and-forth) and earlier drafts of root files under a `pre` folder.

## What is not here

1. **Code.** The bot code is in the sibling `bot` folder (not part of this docs folder). No game binaries: build references and what to obtain are in the build-facts page.
2. **System documentation** (architecture chapters, Valve native bot, interop, diagrams, the native symbol map with addresses and offsets, and the native-bridge studies) is copied under `.super/system-docs/` and labelled our analysis, supported. Raw decompiler or disassembly output and `.asm` files are not included. The feature matrix and one-page report copies at root have addresses removed.
3. **The team's mail, brains and instance records:** not included.

## Dates and checks

Everything is dated 2026-11-28 to 2026-12-01. Figures in the matrix and report are as of 2026-11-30 11:10 and are not rewritten (where they or the register name the live build as 6889, 6890 or 6891, the build-facts page governs); the ledger carries the later runs (183 and after). Self-verification by the author only: file names, headers, a pattern scan for machine paths, addresses and endpoints, and a read of the docs against their sources. No independent review has happened yet.

## License

The framework in the sibling `alphalisk` folder is MIT-licensed, copyright {copyright holder}. The holder is left as a placeholder on purpose.
