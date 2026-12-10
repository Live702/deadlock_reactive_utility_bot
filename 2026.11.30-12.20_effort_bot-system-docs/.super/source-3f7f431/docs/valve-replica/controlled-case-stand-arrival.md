# Controlled case C-STAND: one bot, alone, settles the MWG-to-PUSH stand mismatch

Owner: n7 (USER 16:38 differential method, via n3 and n1). The 726 (run 145) and 861 (run 146) re-selections where Valve chose MOVE_WITHOUT_GOAL and the replica chose PUSH_LANE are arrivals at Valve's own stand (n7 15:07). The open question is **where Valve's stand is**, compared with the replica's spec 3 and spec 12 stand. This case answers it with Valve's own leg goal, on the same captured inputs.

## Setup (observe mode; nothing is written to the game)

- **Map and build:** dl_midtown, 6882, isolated server, 1×. Valve brain ON, leash OFF.
  - Flags: `N5_NATIVE_BRAIN_OBSERVE=1`, `N5_NATIVE_OBSERVE_EXTRA=1`, `N5_VALVE_REPLICA=1`.
- **One Valve bot only:** team 2, lane 4 (the straight middle lane), difficulty Hard, so the pull-back is 0 m and P equals the front.
  - **No enemy heroes**, so rules 8-15 stay quiet and only the lane logic runs.
  - Troopers spawn as normal.
- **Duration: 12 match minutes.** This covers r = 0 to 1 (the front walks from S to O over 8 minutes), then 4 minutes at r = 1.
- **Variants**, run as separate short cases if time allows:
  - **C-STAND-E:** difficulty Easy. P should sit 197 u behind the front.
  - **C-STAND-L6:** lane 6, a curved lane, to test the flow-direction blend.
  - **C-STAND-T1:** destroy our lane-4 Guardian early (dev console, if available). This tests S jumping back to the Walker.

## What the logs must show

| Per | Field | Source | Why |
|---|---|---|---|
| each think row (≈1 Hz, and on change) | `schedule`, `task`, `taskStatus`, `x/y/z`, `clock` | `N5_NATIVE_BRAIN_OBSERVE` | when PUSH_LANE completes (task index 2) and MWG follows |
| each think row | **`brainLane`** | `NativeBotLane.Read` (tip13) | the lane the front is keyed by; must equal 4 throughout |
| **each new path** | **`goalBase`, `goalActual`**, `serial`, `created`, `success`, `failure`, `successRadius`, schedule, task, pawn x/y/z | **`N5_NATIVE_PATH_GOAL`** (`N5_NATIVE_OBSERVE_EXTRA`) | **Valve's OWN leg target**: the stand, or the 1,300 u leg toward it |
| state changes | structures (team, role, lane, alive) | `N5_STRUCTURE_STATE` | S and O for the replica |
| once | game-in-progress tick, `gameTime` 0 | `N5_GAME_STATE` | the r clock (settled: the logged clock is live seconds) |

## What settles it

Run the replay, then the audit:

    python3 -I ValveReplayTool/extract_frames.py <diag> --structure-positions ValveReplayTool/structure-positions-6882.json > f.jsonl
    dotnet run --project ValveReplayTool -- f.jsonl r.log --lanes config/lane-selected.json --difficulty Hard --life-reselect false
    python3 -I ValveReplayTool/stand_arrival.py <diag> r.log --json audit.json

For every PUSH_LANE leg, the audit compares Valve's goal G with the replica's deterministic stand centre P (LaneFront, before the random lateral and SafeSpot):
1. **Leg:** if the pawn is more than 1,300 + 436 u from P, then |G − pawn| must be 1,300 ± 236.
2. **Stand:** otherwise G − P, decomposed on the lane axis (toward the enemy front Q) and its perpendicular, must satisfy |lateral| ≤ 200 + 334 and |along| ≤ 334. SafeSpot is a ±236 u square on the world axes (n8 16:58, I-2), which reaches 334 u on the lane axes.
3. **Arrival:** at each MWG that follows a completed leg, |pawn − G| should be within the path's success radius. That is Valve's own arrival. |pawn − P| is the replica's.

**Each leg gets exactly one class** (USER 16:38):

| Class | Meaning here |
|---|---|
| random-draw | G is inside the envelope of the lateral draw plus SafeSpot (≤ 534 u lateral, ≤ 334 u along): **consistent, not identical**. Identity needs Valve's draws |
| unavailable-input | `brainLane` missing, or the replica had no front or position for that tick |
| uncertain-semantics | inputs complete and the lane agrees, but G is outside the envelope. The along-lane residual over time then names the term: S (it jumps when a tower falls), O (the 1,338.58 / 944 u sight point), r (steps per whole minute), or the flow test |
| code-defect | an unambiguous rule broken: a leg that is not about 1,300 u long, a non-leg goal far from P, or **`brainLane` ≠ the replica's lane** |

**Reading the C-STAND result:**
- If the uncertain-semantics share is near 0, the spec 12 front is right, and the run 145 and 146 spread came from lane attribution. Then the `brainLane` field closes those 726 / 861 cases in the full-game replay.
- If the along-lane residual is **constant**, S or O is offset: compare against 1,338.58 and the tower positions.
- If it **steps once per minute**, the r clock is wrong.
- If it **grows linearly** with time, the blend direction or the flow test is wrong.

## Zipline usable and attached logging (also n7)

The same flag adds these to every think row, by schema name (n8 spec 13): `zipAttachState` (`m_eAttachState`), `zipDamagedTime` (`m_flDamagedTime`), `zipCooldownEnd` (`m_flCooldownEnd`), `zipUsable` (the fair test), `inFountain`, `usingZipline` and `holdingIdol`.

- The replay reads them directly. ZIPLINING comes from attach state 3; rule 7 uses `inFountain`.
- **The controlled zipline case C-ZIP:** one bot, lane 4, start in base at full HP. That gives the USE_ZIPLINE_FROM_BASE path: WAIT_TO_USE, then EXECUTE, then ZIPLINING. Add one forced low-HP retreat if possible, for RETREAT_ZIPLINE.
- **The check:** `zipUsable` against Valve's choice of RETREAT_ZIPLINE versus RETREAT_WALK at each retreat re-selection. Also check the attach sequence 0 → 1 → 2 → 3 against the EXECUTE task status (spec 10).
