**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.02-00.25
**Updated:** 2026.12.03-11.22
**Purpose:** Chapter: what the decompilation work gave the project, what it decoded (behaviour level), and what stayed unknown.
**Audience:** The receiving developer who inherits the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n8 (Claude, bound servitor, native decompiler) for n1; revision 2 after n3 independent check; n2 re-review pending
RM.prov.grounding: n8's decode specs and index files of 2026-11-28 to 2026-12-01; the modern-game-decompilation effort (Ghidra pilot results and n4's adversarial audit); the native-bot-study tier plan; static reading only, no game run by n8
```

# Chapter: what the decompilation work gave us

**Labels.** **SUPPORTED** = read from Valve's compiled server code (static), or cross-checked by a second reader, but not shown in a game by this chapter. **TESTED** = counted from a game run by a script the team ran. Everything below is SUPPORTED unless it says TESTED. Where the records do not say, this chapter says UNKNOWN.

## 1. Why decompilation happened at all

The goal of the project was a reactive utility AI that follows the meta design document (see the other chapters). Writing our own aim and movement was judged too slow, and our own tests of both were fairly weak (that story is told in the homebrew chapters, not here). So the project chose to reuse Valve's own bot for aim, movement and firing, steered through whatever API layer is exposed (Deadworks and the native bridge).

The study was planned in tiers (SUPPORTED, from the effort plan): first research the exposed APIs, console variables and community knowledge; only for what that could not answer, read Valve's server binary statically; and in parallel record how Valve's bots behave with their AI on in a research-mode run. The aim was that our utility layer decides **where and what**, and native code does the shooting, instead of hand-writing all targeting.

The decompilation tier therefore existed to answer practical questions: what does Valve's bot do, which settings feed it, which entry points can we steer, and what must we leave alone.

## 2. How it was done (and its limits)

**Two different builds and two different methods. Do not merge them.**

| | Ghidra pilot | Manual disassembly and the replica specs |
|---|---|---|
| Build | **6868** (per n3 and chapter 2 of the system docs; the first-pass binary maps and the Ghidra pilot read the same isolated server copy) | **6882, then 6883** |
| Method | RTTI, vtable and string mapping, then the Ghidra decompiler on three functions: the target-priority evaluator, the aim update, the input-command orchestration | Disassembly read by hand, function by function (my specs) |
| Status | SUPPORTED | SUPPORTED (static). Decoded or candidate, **not verified**, unless a spec names a game run |

- **Cross-check (SUPPORTED, 6868 pilot only).** n4 compared the three decompiled functions with my disassembly of that build: all 1,308 instruction addresses and bytes matched. This shows consistent decoding of those three bodies on 6868. It does not show the behaviour is right, and it says nothing about 6882 or 6883.
- **Carrying 6868 findings to 6882/6883 is a claim, not a result.** The 6882/6883 specs re-read the routines by hand on those builds; the Ghidra output was never re-run on them in the records I read (UNKNOWN whether a later Ghidra pass exists).
- **Names (SUPPORTED, partly).** The first-pass readings recovered class names through RTTI, and schema metadata gives field names and offsets. Function and local names are not in the decompiler output: those in our notes are our own labels. n3 reports that further original names were recovered through profiler or runtime metadata; I have not seen that record, so I make no claim either way (UNKNOWN to me).
- **Limits that stay (SUPPORTED).** Whole-module automatic analysis was never completed on the pilot. No debug symbols file was found. The decompiler output has untyped helper calls and unresolved constants, so it was used beside the assembly, not as source. Nothing in the decompilation work calls a native function or runs the game.
- **Later builds move things (SUPPORTED).** Decoded addresses are build-specific; a written list of 24 re-find items gives a method for each. The older C# replica reader hard-codes about 45 offsets guarded by an allowed-server-version list (6882 and 6883) and does **no signature scan**. That is scoped to that reader only: the native bridge binds Valve functions by signature (system docs chapter 9, with a per-build check; calls into Valve internals are USER-gated there).

**Decoded versus verified.** In section 3, DECODED, CORE and candidate mean "read in code and written down", never "shown to match a live game". Replica unit tests show our code matches our reading, not that Valve behaves that way. Rule A (our replica picks what Valve's brain picks) is not shown.

## 3. What it gave us (behaviour level)

Counted in the coverage index of 2026-11-28 (33 elements of Valve's bot behaviour, status at 14:04 that day; builds 6882/6883, manual reading): **19 DECODED** (a full rule with constants), **11 CORE** (rule decoded, some named helpers not), **1 DATA** (constants known, consumer not found), **2 not replicable**. None needed more tooling than disassembly. All SUPPORTED; none of this table is a game measurement.

| Area | What we learned (plain words) |
|---|---|
| Brain schedule choice | A fixed ladder of 19 rules, in order, picks what a bot does next (retreat, heal at the fountain, push a lane, attack an enemy, defend the base, zipline, and so on). The rules, their order and how often the choice is revisited or interrupted are decoded. |
| Retreat and healing | Retreat triggers at low health percentage thresholds (20 and 15 are the recorded values) and heads to a decoded destination; at the fountain the bot idles until about 90 percent health. |
| Lane positioning | Where a bot stands in a lane is computed from a "front" point that blends from our own structure toward the lane objective over roughly the first eight minutes, plus a safety offset and lateral spread. Decoded to constants; a few helper tests remain unread. |
| Attack decision | A bot keeps its current enemy unless the enemy is far past our front; defend-base sends the nearest allies when several threats are close. |
| Targeting, aim, fire and reload | The target pick and switch, the aim model, and the fire and reload ladder are decoded. The target priority has conditional zero paths and an integer conversion before the final choice, which is why a simple smooth score would not match. The aim adds one sampled error to both pitch and yaw, not independent noise per axis (second reader agrees). |
| Movement executor | Steering, traversal of zipline, stuck handling and recovery are decoded; the movement executor includes a stuck teleport that we cannot replicate. |
| Abilities | The generic data-driven ability chooser is decoded; no per-hero bot logic exists for the hero checked. |
| Shop | The purchase think (gate, stagger, tier minimum, random pick) is decoded to its core, and the route by which a bot buys (a buy command through a pawn function) is decoded. |
| Difficulty profile | The names, offsets and default values of the profile fields that feed targeting, aim and perception (reaction time, sensing interval, last-hit threshold, roll chance, soul-orb timings) are recorded. |

**What this was used for.** It told us which Valve behaviours were worth keeping and which controls to pass in. The project notes record that the first build USER called lifelike combined our utility layer with Valve's aim (2026-11-26); this chapter does not re-verify that, see the run ledger. The same decoding later fed the second chapter (the Valve-replica attempt), which is covered separately.

## 4. What stayed unknown or undecoded

All of these are UNKNOWN as of the last index (2026-11-28 20:31 plus later notes) unless a later spec closed them.

- Which think/simulation order runs the brain versus other entities within a frame (engine-runtime, not in the static binary).
- The exact comparison used in several unit-query height tests, the exact meaning of some entity type bytes, and a few navigator arrival metrics.
- The consumer of the soul-orb timings and of several other loaded settings; whether a loaded profile is the one a given bot actually owns, and when it reloads.
- Several ability "busy / castable" tests, some shop flags, the lane manager's inner choice for some objectives, and how the Director computes certain table values.
- Every inherently random draw (stand side, ability pick, recovery angle): the draws themselves cannot be replayed from static reading; only outputs can be read.
- The first-minute behaviour of the lane front and an observed double miss: not decoded.
- Which of the 6868 pilot results hold unchanged on 6882/6883 beyond what the specs re-read.
- Aim prototype detail (output parameter versus hidden return) and the effective difficulty record in a live match: not established.
- Whether our own code and Valve's can safely share movement and combat ownership: static work cannot show it; only runs can.

## 5. How to use this safely

1. Treat every decoded rule as a hypothesis to test in a run, not as fact about live behaviour.
2. Do not copy Valve code or bytes into the repo; this package describes behaviour only.
3. Re-find addresses after any game update before trusting any offset.
4. The specs that back this chapter are listed in the separate specs index; they cite private work files that are not shipped.

---
Chapter 8 of 8. [Previous: 7. Exposed API layer](D118_2026-12-01-23-15_helper-stub_story-06-exposed-api-layer.md) | [Contents: 00_README.md](D113_00_README.md) | Next: none (last chapter)
