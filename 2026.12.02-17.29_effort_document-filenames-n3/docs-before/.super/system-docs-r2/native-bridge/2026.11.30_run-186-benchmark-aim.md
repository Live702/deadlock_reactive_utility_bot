**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-17.28
**Updated:** 2026.11.30-17.28
**Purpose:** Valve's own bot aim measured in pure-Valve run 186 with the same aim-error metric as the native bridge's run 184, compared by range band.
**Audience:** n1, the engineers binding our native bot to Valve's execution code, and the lead developer.
**PII Exposure:** 0
**Machine Exposure:** 1 (absolute repository paths to the evidence)

```tags
RM.doc.kind: research
RM.lifecycle.stage: draft
RM.prov.author: run operator agent for n1
RM.prov.grounding: run 186 logs (bot/logs/run186-REF-6v6-bb8d7f0-6883-1x-*), run 184 server log, commit bb8d7f0 on n1/native-bridge-3f7f431, analysis output /var/tmp/an186-out.txt; aim-routine-6883.md; 2026.11.30_runs-184-185-results.md
```

# Run 186: Valve's own aim against the bridge's (run 184)

Run 186 completed 600 game seconds with Valve's AI on, 12 observed bots and our code observing only. It is the first run that records Valve's own aim output. The result answers what run 184 left open. The vertical aim point the bridge showed, 70.5 u above the target's origin, is Valve's own: Valve's bots settle on the same height (median 70.4 u). Where the two differ is tracking. The bridge's bots stood still facing still targets at 62 u, so their yaw sat on target (p50 0.00°, 97.5% of ticks settled). Valve's bots fight in motion: median yaw error 2.2° and 15.9% of samples settled. In the three bands where ranges match, Valve's median angle to the target eye is 1.2° to 1.9° larger than the bridge's. That difference reflects game state, not the routine, as section 4 explains.

## 1. What changed (commit bb8d7f0, branch n1/native-bridge-3f7f431, not pushed)

| Change | Where | Effect |
|---|---|---|
| Valve aim observe, `N1_VALVE_AIM_OBSERVE=1` (default off; needs `N5_NATIVE_BRAIN_OBSERVE=1`) | `FirstBot/ValveAimObserve.cs` (new), two hooks in `FirstBot/NativeBrainObserver.cs` | Per observed bot, read-only: Valve's output view `+0x17a8/+0x17ac/+0x17b0`, tracked pitch `+0x17b4`, aimed handle `+0x176c`, suppression byte `+0x17b8`, Attack bit `+0x1730`; the pawn's eye angles and eye position; Valve's current enemy (`brain.Enemy`) with its origin and, for heroes, its eye. Version-guarded by `NativeFieldReader.Refusal` (6882 and 6883 only). Output goes two ways: a `valveAim` object merged into every think row, and a compact `N1_VALVE_AIM_OBSERVE` row per bot at most every 0.25 s of game time. No writes, hooks or commands. |
| Bridge receipt throttle | `native/botcore/src/bot_core.{h,cpp}`, test in `native/botcore/tests/bot_core_test.cpp`, `native/README.md` | `N1_NATIVE_MOVE` and `N1_NATIVE_AIM` rows are written on every change of their key fields (state, schedule, executor result, axes, leak; verdict, skip, applied, target), and otherwise at most once per 0.25 s of game time per bot. Each row carries `suppressed`, the number of rows it stands for. The 10 s `N1_NATIVE_AIM_SUMMARY` and heartbeat still count every call. Not yet run in game. |

Checks: botcore rebuilt (431,104 bytes); signature_scan 66, valve_aim 46 and bot_core 100 checks passed, including the new throttle test. FirstBot built with 0 warnings and 0 errors. TargetChoice 1,865 passed, NativeBridge.Tests 37 passed. The stager rebuilt and retested both at bb8d7f0 (bundle `_scratch/n5c-run92-bundle/bundle-bb8d7f0-6883`, FirstBot.dll SHA-256 prefix 868f7a6f33c1895c).

## 2. The run

| Item | Result |
|---|---|
| Label, attempt | `run186-REF-6v6-bb8d7f0-6883-1x`, `_scratch/n5-run186/attempt-REF-6v6-2026.11.30-17.11.03` |
| Flags | run 185's set (run 159 plus 12 seats, 600 s, `N1_NATIVE_BRIDGE=0`) plus `N1_VALVE_AIM_OBSERVE=1` |
| AI on, roster | `observe-ai-enabled observed:true`; `complete:true, actors:12, owned:0` |
| Checkpoint | `cp.sh` PASS at game 40 s |
| End | `run-ended` at game 601.20 s; launcher exit 0 |
| Speed | 0.925 (run 185: 0.931) |
| Log volume | 27,167 `N1_VALVE_AIM_OBSERVE` rows, 18.4 MB. Journal diagnostics 173 MB against 142.7 MB in run 185, server log 4.9 MB |
| Restore | `RESTORED` tx `661fd3a5…`, `bot/swap-lock-661fd3a50c0c40bfbf4846fe0963e56a.restored.json`; no lock, no parked folder; 6868 / 6883; 0 `deadworks.exe`; manifest `exited 0`, `liveUnchanged` true, no error, guard passed; 175 of 175 socket samples empty |
| Holds | Released by rename with the n1 note (USER "continue work", 2026.11.30 about 16:58; n2 `N2-LAUNCH-OK` waived by n1 while the team is paused): `_scratch/n5-HOLD-release-note-2026.11.30-17.13.25.json`. Re-applied after the run: `_scratch/n5-HOLD.json` holds the original content byte for byte, `cp.sh`'s re-applied copy is preserved as `_scratch/n5-HOLD-cp186-reapplied-copy-*.json`, and the attempt `HOLD.json` is back |

## 3. Method

The metric is the same as run 184's. Take the output view direction (pitch, yaw) and the direction from the bot's eye to the target's eye. Report the angle between them, the yaw error, and the pitch error. Also report the implied aim height: the view ray's height at the target's horizontal distance, minus the target's origin height. A row counts as settled when \|yaw error\| < 1° and the aim height is within 70.5 ± 2 u.

| | Run 184 (bridge) | Run 186 (Valve) |
|---|---|---|
| Rows used | `N1_NATIVE_AIM` with verdict `accepted` and `applied` (Valve aimed at our target and we used the output): 330,828 | `N1_VALVE_AIM_OBSERVE` where Valve's enemy is a hero and `+0x176c` equals it (Valve aimed at its own enemy): 6,194 |
| Angles | the output read after our AimUpdate call | `valveView` (brain `+0x17a8/+0x17ac`), the angles the command builder copies into the usercmd. The pawn's `eyeAngles` are reported as a cross-check |
| Sampling | every tick (64 Hz) | every 0.25 s per bot. Both are uniform in time |
| Fire | always off | not separable (see the caveats) |

Census of run 186's 27,167 sample rows: Valve aimed at a hero enemy 6,194; aimed at a non-hero enemy (troopers and other units) 7,574; no enemy 5,627; enemy held but `+0x176c` = -1, hero 3,505 and non-hero 3,890; aimed at something other than its enemy 377. The suppression byte `+0x17b8` was set in 67 rows.

## 4. Results by range band

Median angle to the target eye (°), with p90 in brackets, over hero targets:

| Band (u) | Run 184 median range | Run 186 median range | Run 184 n | Run 186 n | Run 184 angle p50 (p90) | Run 186 angle p50 (p90) |
|---|---|---|---|---|---|---|
| 0-250 | 62 | 171 | 301,192 | 950 | 20.66 (27.83) | 12.00 (72.77) |
| 250-500 | 375 | 377 | 8,583 | 1,789 | 3.67 (5.08) | 4.89 (51.14) |
| 500-1000 | 734 | 709 | 15,638 | 2,951 | 1.98 (19.78) | 3.84 (68.51) |
| 1000-2000 | 1,090 | 1,094 | 5,415 | 501 | 40.87 (99.16) | 4.72 (88.08) |
| all | 62 | 553 | 330,828 | 6,194 (fire-off-labelled 6,191) | 20.61 (27.83) | 5.34 (66.47) |

The components, all bands:

| Measure | Run 184 p10 / p50 / p90 | Run 186 p10 / p50 / p90 |
|---|---|---|
| \|yaw error\| (°) | 0.00 / 0.00 / 0.01 | 0.26 / 2.19 / 66.81 |
| Pitch error, output minus geometric to eye (°) | 11.20 / 20.61 / 27.83 | 0.56 / 2.81 / 7.94 |
| Implied aim height above target origin (u) | 70.49 / 70.50 / 70.51 | 41.83 / 70.39 / 87.39 |
| Settled share | 97.5% | 15.9% |

Per band, |yaw error| p50 for run 184 against run 186: 0-250 0.00 / 4.31, 250-500 0.00 / 1.80, 500-1000 0.00 / 1.94, 1000-2000 11.72 / 3.09. Aim height p50 by band for run 186: 70.21, 70.36, 70.38, 70.69, constant across range as in run 184. The pawn's eye angles give the same picture (angle p50 4.97°) with a higher aim height (p50 75.2 u). The pawn's view is the processed usercmd, a tick behind the brain's output and possibly with view punch; that is INFERRED, not tested.

How to read it.

1. **The aim point is Valve's, and it is the same in both runs.** Valve aims about 70.4 u above the target origin, about 23.5 u below the eye. In run 184 the bridge's 20° "error" at 62 u is that aim point seen from very close. Run 186's 0-250 band reads 12° for the same reason at a median of 171 u. A metric meant to show aim quality should measure against the point 70.5 u above the origin, not the eye.
2. **Yaw tracking is where the runs differ, and the difference is the game state.** In run 184 both bot and target stood still at the lane goal, so AimUpdate converged and stayed exact. In run 186 bots and targets move, targets change, and the view turns at Valve's 150°/s yaw rate, so most samples catch a turn in progress (p90 about 67° in every band).
3. **In the matched bands (250 to 2,000 u, medians within 25 u) Valve's median angle to the eye is 1.2° to 1.9° larger than the bridge's, except at 1,000-2,000 u.** There the bridge's rows were mostly turns right after acquisition, starting from the pitch-89 transient (run 184 jank J2). These are the same routine run under different conditions. The comparison shows that the bridge's call reproduces Valve's aim point and convergence when conditions are calm. It does not show equal quality in combat.

## 5. Caveats

1. **Fire is not observable at the sample point.** Valve's post-reset `0x80ec20` clears `+0x1730` at the end of every bot tick, before the observer's game-frame read; only 3 of 6,194 rows saw the Attack bit. Valve's angles include AimPerturb's per-shot error whenever it fired, so run 186 mixes firing and non-firing ticks while run 184 never fired. Fixing this needs a read inside the bot tick: a hook, or the bridge's own call site.
2. **Range composition differs below 250 u** (62 against 171 u median). Compare that band only through the range-independent measures (aim height, yaw error).
3. **Sample sizes differ** (330,828 per-tick rows against 6,194 quarter-second rows). Both are uniform in time.
4. **Valve rejects its own enemy more often.** 3,505 of about 9,700 hero-enemy samples (36%) read `+0x176c` = -1, against 12.8% of run 184's calls with a target. In run 184 most rejections came from range, with targets beyond 1,200 u. In run 186 the cause is not split; range, line of sight and veto schedules are candidates.
5. The `N1_VALVE_AIM_OBSERVE` row repeats a long `source` string, about a third of its 18 MB. Trim it if volume matters.

## 6. Anomalies

None stopped the run. No crash, no refusal, no checkpoint failure. The stale n5 monitor `mon181.sh` noted in the run 184/185 results is still running against run 181's frozen logs. The bridge throttle in section 1 has passed unit tests only; it was not exercised in run 186, which does not load the bridge.

## 7. Evidence on disk

`bot/logs/run186-REF-6v6-bb8d7f0-6883-1x-*` (`evidence-completions.jsonl.diagnostics.log` holds the `N1_VALVE_AIM_OBSERVE` rows and the `valveAim` think fields), `bot/demos/run186-REF-6v6-bb8d7f0-6883-1x/`, the attempt folder above, and `/var/tmp/deadlock-scratch/n5c/run160/stage186.log`, `cp186.log`, `mon186.sh`. Full comparison output `/var/tmp/an186-out.txt`; run 184 analysis `/var/tmp/an184-out.txt`. The next free run number is 187.
