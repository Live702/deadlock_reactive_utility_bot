**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-18.55
**Updated:** 2026.11.30-18.55
**Purpose:** In-game comparison of the movement reconstruction (commit 6b57a8a) against Valve's own UpdateMovement on pure-Valve bots, run 187.
**Audience:** n1, the engineers reconstructing Valve's movement chain, and the lead developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (absolute repository paths to the evidence)

```tags
RM.doc.kind: research
RM.lifecycle.stage: draft
RM.prov.author: run operator agent for n1
RM.prov.grounding: bot/logs/run187-REF-6v6-6b57a8a-6883-1x-* (server.log N1_MOVE_RECON_BIND, N1_MOVE_RECON, N1_MOVE_RECON_SUMMARY; manifest; sockets), attempt _scratch/n5-run187/attempt-REF-6v6-2026.11.30-18.28.29, aggregation output /var/tmp/an187-out.txt, movement-reconstruction-6883.md section 5, native/botcore/src/movement_compare.cpp at 6b57a8a
```

# Run 187: movement reconstruction against Valve's own movement

**Status: COMPLETE.** The run reached FirstBot's clean quit at game 601.5 s. USER's stop-all-work message arrived at game 528.6 s; the run was left to finish its last 72 game seconds rather than being killed, because the runbook's clean stop is that drain. Analysis is limited to the logged summaries and rows. No further work was started.

**Result in one paragraph.** With tier0 math bound, the reconstruction's forward and left axes were bit-identical to the usercmd Valve's motor built in 427,636 of 428,152 compared usercmds (99.88%). Valve-silent: 0. The headline exact rate is 15.25% only because Valve's usercmd never carried the movement-key bits: `buttonstate1 & 0x618` was 0 on every logged row (38,401), while `UpdateMovement` sets 0x8/0x10/0x200/0x400 from the axis signs. Either the command builder does not copy those bits into `buttonstate1` as Deadworks exposes it, or they live elsewhere. The doc's chain table, stage 10, says "+0x1730 → buttonstate1" as a static (SUPPORTED) reading; this run contradicts that for the key bits.

## 1. Run facts

| Item | Result |
|---|---|
| Commit, worktree | 6b57a8a, `_scratch/n1-move-reconstruct` (branch `n1/move-reconstruct`) |
| botcore.dll | rebuilt there 18:27, 480,768 bytes. Tests: signature_scan 66, valve_aim 46, bot_core 100, movement_test **134** checks passed (the doc says 136) |
| Stager | 0 warnings, 0 errors; TargetChoice 1,865 passed; bundle `_scratch/n5c-run92-bundle/bundle-6b57a8a-6883` (FirstBot.dll SHA-256 prefix bbbb4cf589fa3fc1) |
| Flags | run 186's observe set (12 seats, AI on, `N1_VALVE_AIM_OBSERVE=1`) plus `N1_MOVE_RECONSTRUCT_COMPARE=1` and `N1_NATIVE_BRIDGE_DLL` = the worktree DLL. `N1_NATIVE_BRIDGE` unset. `N1_MOVE_RECONSTRUCT_COMPARE_ROWS` left at the default, because the plugin supports only `all` for the whole run, not "all for 120 s" |
| Bind | `{"event":"bound","updateMovement":"0x854810","gate":"0x8411d0","direction":"0x82ab70","conVar":"0x3c9a320","entityList":"0x3a00140","facingAxis":"0x44f7fd0","math":"tier0","allRows":false,"observeOnly":true}`. **math tier0: verified.** |
| AI on, roster | `observe-ai-enabled observed:true`; `complete:true, actors:12, owned:0`; `cp.sh` PASS |
| End | `run-ended` at game 601.45 s; launcher exit 0 |
| Restore | `RESTORED` tx `cb8b90c6…`, `bot/swap-lock-cb8b90c674fa49c98f9025734b499de1.restored.json`; no lock, no parked folder; 6868 / 6883; 0 `deadworks.exe`; manifest `exited 0`, `liveUnchanged` true, no error, guard passed; 209 of 209 socket samples empty |
| Holds | Released with the n1 note (USER "continue work until I return", "just A", 2026.11.30 about 17:35-17:40; n2 `N2-LAUNCH-OK` waived): `_scratch/n5-HOLD-release-note-2026.11.30-18.33.26.json`. Re-applied: `_scratch/n5-HOLD.json` is byte-identical to the original, `cp.sh`'s copy is kept as `_scratch/n5-HOLD-cp187-reapplied-copy-*.json`, and the attempt `HOLD.json` is back |

## 2. Results (59 summary windows, game 7.7 to 597.7 s)

| Measure | Value |
|---|---|
| Rows / compared / excluded | 431,200 / 428,152 / 3,048 |
| Exact (axes and keys) | 65,283 (**15.25%**) |
| Axes bit-identical (exact plus keys-only mismatches) | 427,636 (**99.88%**) |
| Mismatches by reason | keys 362,353; axes 510; valve-moved 6; **valve-silent 0** |
| Exclusions by reason | zipline-unread 2,424; view-overwritten 599; origin-dirty 25 |
| Exits | axes 363,486; gate 58,709; pawn-not-alive 8,965; zero-direction 40 |
| Direction sources | path 360,661; velocity 70,395; away-from-enemy 133; facing 11 |
| Axis difference, per-window p50 / p90 / p99 / max | 0 / 0 / ≤ 0.034 (1 window non-zero) / ≤ 1.90 (26 windows non-zero) |
| Angle difference (°), per-window p50 / p90 / p99 / max | 0 / 0 / ≤ 2.36 (2 windows) / ≤ 154.2 (23 windows) |
| Logged rows (38,401: mismatches capped at 200 per window, plus 4 Hz samples) | axis difference p50/p90/p99 0, max 1.036; angle difference p50/p90/p99 0, max 73.5 |
| Mantle | compared 428,177, agree 428,152 (25 disagreements), undetermined 574. Valve pressed Mantle in **0** rows, so agreement is almost entirely both-not-pressed |
| Motor entry (ground and climb recomputed from the snapshot) | compared 283,056, exact 277,201 (97.9%); kinds ground 281,095, climb 1,961, no-waypoint 147,212, jump-anchor-unread 839, other 93. A non-zero max angle difference in every window (up to 179.6°) |
| Keys seen | Valve `buttonstate1 & movement keys` = 0 on all 38,401 logged rows. Ours: 520 (0x208), 1032 (0x408), 1040 (0x410), 528 (0x210), 8, 1024, 0 |

How to read it.

1. **OnProcessUsercmds sees the command Valve's motor built.** DEMONSTRATED: 363,486 usercmds left `UpdateMovement` by the axes exit, our axes matched Valve's bit for bit in 99.88% of compared rows, and Valve-silent was 0. This settles runtime unknown 1 of the doc's section 5.
2. **Keys are the one systematic mismatch, and it sits outside the reconstruction.** The key bits follow the axis signs (doc section 2, note 2), and the axes match, so the reconstruction's keys are right for `+0x1730`. The usercmd's `buttonstate1` does not carry them. That makes the "exact" rate measure the usercmd mapping, not the reconstruction. Re-scoring keys against `+0x1730` (which is cleared before our read) or against the in-memory command, or dropping keys from exactness, would remove the artefact. UNKNOWN which of these is right; it needs a read of the builder at 0x8092c0.
3. **510 axes mismatches (0.12%).** At p99 the axis and angle differences are 0 in all but one or two windows, and the maxima are large (up to 1.9 in axis, 154° in angle), so these are a few large disagreements, not last-bit noise. That fits runtime unknown 2 of section 5: the motor entry's direction changing between `UpdateMovement` and our read, which the doc expects as small-angle mismatches on waypoint changes. The motor block's 2.1% non-exact ground and climb recomputations, with angle differences up to 179.6°, point the same way. INFERRED, not attributed per row here.
4. **Mantle** is not tested in practice: Valve pressed it 0 times. The 25 disagreements are rows where we predicted a press and Valve did not.

## 3. Anomalies

1. **Server speed 0.567× real time** (601.7 game s over 1,051.8 wall s), against 0.925× for run 186 with the same observe flags. Logging is small (about 650 rows per 10 s window, server log not a factor), so the comparison work per usercmd is the likely cost: about 770 observes per second, each reading the brain under SEH and running `UpdateMovement` two or three times. INFERRED; not profiled. Game logic is per tick, so the comparison is unaffected.
2. The stale n5 `mon181.sh` (PID 1392268, since 10:31) is still running against run 181's frozen logs; it did not act. The second PID seen briefly during staging was one of its subshells.
3. Two transient `No data available` (Errno 61) reads of the server log from WSL during monitoring; retries succeeded.
4. The doc says movement_test has 136 checks; the build ran 134.

## 4. Evidence on disk

`bot/logs/run187-REF-6v6-6b57a8a-6883-1x-*`, `bot/demos/run187-REF-6v6-6b57a8a-6883-1x/`, the attempt folder above, `/var/tmp/deadlock-scratch/n5c/run160/stage187.log`, `cp187.log`, `mon187.sh`. Aggregation `/var/tmp/an187-out.txt`. The next free run number is 188.
