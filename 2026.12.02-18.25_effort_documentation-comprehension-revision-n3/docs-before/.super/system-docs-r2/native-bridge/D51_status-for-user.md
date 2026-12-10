**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-17.33
**Updated:** 2026.11.30-17.33
**Purpose:** Running log of the native bridge work done while USER is away, newest at the bottom.
**Audience:** USER on return.
**PII Exposure:** 0
**Machine Exposure:** 0

```tags
RM.doc.kind: log
RM.lifecycle.stage: working
RM.prov.author: from 2026.11.24-18.11_deadlock-bot-mod-v1_1_claude_command_deadlock-bot-mod|
RM.prov.grounding: USER typed in n3 chat 2026.11.30 about 17:35: "yep get that done", "continue work until I return"
```

# Native bridge: status while USER is away

## Plan
B, then A. B: stop Valve's brain think (RunAI) for our bridge-owned bots with one call-site hook; set navigator goals directly (no MoveTo, SetSchedule or Stop); keep Valve's movement routine open with a constant task token; call Valve's aim routine as in run 184; prove in one run that the brain's think counters stay at zero for our bots while Valve's navigator moves them. A: rebuild Valve's pieces in our C++ one at a time, each run side by side with Valve's original on the same live inputs and proven equal, Valve's brain used only as the benchmark.

## Where things are
Branch `n1/native-bridge-3f7f431` (local, not pushed): 7472b84 skeleton, d78d1bf aim binding, f425df2 review fixes, e6db99f lane goals, bb8d7f0 Valve-aim observe and log throttle. Runs 184 (bridge, AI off, aim proven to obey our target), 185 and 186 (pure-Valve benchmarks). Results: `D44_2026.11.30_runs-184-185-results.md`, `D42_2026.11.30_run-186-benchmark-aim.md`. Studies: `D46_aim-routine-6883.md`, `D49_navigator-direct-6883.md`, `D47_brain-off-architecture-6883.md`. Next free run number: 187.

## Log
- 2026.11.30-17.33 Started B: RunAI call-site skip, direct SetGoal, gate token, diagnostics. Open for USER: whether a one-time MoveTo per bot is allowed as a first diagnostic (not used meanwhile).
- 2026.11.30-17.34 USER chose A. B (RunAI hook, direct SetGoal) stopped before any code was written. A in progress: aim reconstruction with side-by-side proof (branch n1/aim-reconstruct). Next: movement-step reconstruction using only the engine's path query.
- 2026.11.30-17.40 USER: "just A". B dropped entirely. Aim and movement reconstruction agents working on branches n1/aim-reconstruct and n1/move-reconstruct.
- 2026.11.30-17.54 n3 independently proved three reconstructed aim helpers equal to Valve's original compiled code, bit for bit, 2,022,420 cases, builds 6883 and 6882 (2026.11.30-17.52_research_reconstructed-aim-math-review.md). Method adopted by both reconstruction agents: offline original-code harness first, game comparison after. n3 found the old C# ValveAim.cs wrong in four places; not used.
- 2026.11.30-18.22 Movement reconstruction committed on n1/move-reconstruct: 348345f (UpdateMovement, direction helper, ground and climb motor steps, with an offline benchmark against Valve's original code) and 639bcb9 (read-only comparison mode for the in-game check). Awaiting the agent's report for the benchmark results. Aim reconstruction: capture layer in progress, not yet committed.
- 2026.11.30-18.26 Movement reconstruction proven offline: UpdateMovement 0x854810, direction helper 0x82ab70, motor MoveAlongPath 0x847770 with ground 0x847b40 and climb 0x8479b0 steps, arrival test 0x6531e0; 1,000,000 scenarios, 0 mismatches, GCC and MSVC; 6 of 7 planted bugs caught (the 7th changes no bits). Commits 348345f, 639bcb9, 6b57a8a on n1/move-reconstruct. Scope doc movement-reconstruction-6883.md. Next: run 187, in-game comparison on pure-Valve bots, our code observing only; agent continues with navigator outer loop, path advancement, jump step, stuck evaluator.
- 2026.11.30-18.41 Aim reconstruction proven offline: AimUpdate rebuilt in C++ (branch n1/aim-reconstruct, commits 7a42c5c, a46c8fb, 2f67fea; doc aim-reconstruction-6883.md). Against Valve's original instructions on 6883 and 6882: 197,838 of 197,838 completed calls exact (all ten written floats, aimed handle, random draws consumed); 2,162 Valve-side faults all predicted; negative control caught. Outside the proven slice: target choice and admission, ability-aim hold, per-shot error (never called by our code).
- **DECISION FOR USER (not decided by n1): the in-game aim comparison needs writes to Valve's code in memory.** Compare and observe modes swap server.dll's RandomFloat import slot to a recorder so Valve's random draws can be replayed; the pure-Valve observe mode also places a 14-byte jump at the start of AimUpdate to capture its inputs. Both are undone at shutdown, touch no game state, isolated server only. This is a hook into Valve's code, which has not been explicitly authorised. Aim comparison runs are held until USER answers yes or no. Movement comparison (run 187) patches nothing and is running.
- 2026.11.30-18.49 Run 187 (pure-Valve bots, our movement copy observing): every compared row had bit-identical movement axes to Valve's own, Mantle agreed on every row. The apparent mismatches were the logger's fault: it compared button bits against a usercmd field Valve's bots leave empty (Valve's button state lives in the brain at +0x1838), and it paired the motor's direction with the next waypoint after Valve had already advanced. Logger fixed with tests (ab79a34). Jump-waypoint step reconstructed and proven offline (fae75d6; 32 Valve functions, 1,250,000 scenarios, 0 mismatches). Still to rebuild: navigator outer loop, path advance, waypoint-reach distance, post-step yaw, brain slot +0x1068, stuck evaluator (sized in movement-reconstruction-6883.md section 6).
- 2026.11.30-18.49 n3 independently re-ran the aim proof with strict raw-bit equality (the original comparator treated any two NaNs as equal): still 197,838 of 197,838 exact. n3 found three restoration defects in the held aim-recording hooks (unload with a hook still pointing into our DLL); being fixed offline. Movement verdict renamed 'axes-only parity'; full input parity (native button state at brain+0x1838) still to check. Review: 2026.11.30-18.47_research_aim-hooks-and-movement-review.md.
- 2026.11.30-18.56 USER: stop all work. All agents stopped; cron cancelled; interlace watcher left unarmed. Run 187 finished cleanly at its own 600 s quit (restore verified, hold re-applied, next run 188): movement axes bit-identical to Valve's in 427,636 of 428,152 usercmds (99.88%), valve-silent 0; remaining 0.12% consistent with the motor direction changing between Valve's call and our read; key-bit mismatches are a usercmd-mapping artefact (Valve's buttonstate1 never carries movement keys). Server ran at 0.567x real time (comparison cost, not profiled). Aim branch has commit eac6877 (no-patch compare) landed after the stop with an unverified FirstBot build; left for USER. Workspace line written to command/workspaces/workspaces.md; ws-save not run.
