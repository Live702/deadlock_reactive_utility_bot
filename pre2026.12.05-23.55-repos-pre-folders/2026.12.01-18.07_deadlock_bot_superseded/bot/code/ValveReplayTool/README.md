# valve-replay: offline replay of the Valve-brain replica

The replay scores the replica against Valve's own recorded schedule picks without a live run. Everything here is read-only: it launches nothing.

1. **Extract frames from an existing run** (Python, `-I`):

       python3 -I ValveReplayTool/extract_frames.py bot/logs/runNNN-...-diagnostics.log bot/logs/runNNN-...-snapshots.jsonl > /var/tmp/runNNN-frames.jsonl

   - The native schedule source is preferred in this order:
     1. `N5_NATIVE_BRAIN_OBSERVE`, which has a task index, for the reference runs;
     2. otherwise `N5_ZIPLINE_NATIVE`, which has the schedule only.
   - The enemy comes from `N5_NATIVE_TARGET_RECEIPT`. Health, position and the enemy hero's position come from the nearest snapshot.
   - **Reference runs (observe mode, no snapshots):** `extract_frames.py <diag.log> --structure-positions ValveReplayTool/structure-positions-6882.json`. Positions, health and heroes come from `N5_NATIVE_BRAIN_OBSERVE`. Structures come from `N5_STRUCTURE_STATE` (team, role, lane, alive), placed by the static 6882 position table, which is built from run 106's snapshot. These are map entities, so it is INTERPRETED as the same map.
2. **Replay:**

       dotnet run --project ValveReplayTool -- /var/tmp/runNNN-frames.jsonl /var/tmp/runNNN-replica.log [--difficulty Medium]

   - It writes one `N5_NATIVE_BRAIN_OBSERVE {json}` line per frame, in the live receipt's field names, with `replay: true`. So valvecmp can read the output exactly as it reads a live diagnostics log.
   - It prints the strict and assumed agreement **at Valve's re-selection instants only** (n2 13:38), plus the per-think agreement as information.
2b. **Hosting** (`--lanes config/lane-selected.json`). This computes the facts the live shadow only assumes, using the replica's own rules (`ValveReplayHost`):
   - **LaneGoal:** the Director front for both teams (spec 9), then the PUSH_LANE stand and LaneGoal (spec 3), measured from the recorded pawn. The lane centerlines serve as the nodes.
   - **DefendBase:** an alive enemy hero within 2,000 u of our Patron.
   - The front also feeds the attack leash.
   - The INTERPRETED inputs are listed in the `ValveReplayHost.cs` header.
   - The tool also prints a **CLEAN** score: re-selections that do not come straight after our FORCED_GO. It also prints a Valve → replica **confusion** table, and the constant-floor baseline (always picking Valve's most common schedule).

3. **Scoring rules**, the same as the live shadow:
   - A re-selection is a schedule change, a task reset to 0, or a new life. `NativeBrainObserveSampler.Reselected` is shared with the live observer.
   - `SCHED_FORCED_GO` is **our** forcing, not Valve's choice, so those rows are excluded (`excluded: true`). They still advance the re-selection state.

**Options:**
- `--native-lanes <diag.log>`: build the lane nodes from the run's `N5_NATIVE_LANE_MARKERS` row, the map's own CLaneMarkerPath entities. It replaces `--lanes config/lane-selected.json`, so the provenance is no longer a substitute.
- `--fountain-radius 600`: the IN_FOUNTAIN stand-in, the 2-D distance from the spawn-centroid home (n8 spec 13).
- `--life-reselect false`: a respawn into the same schedule is not scored, because Valve's death-time IDLE carries on. The default `true` matches the live rule.
- **Observe fields** are used when the receipt carries them: `brainLane`, `laneObjective`, `zipAttachState`, `pendingAbility`, `inFountain`, `usingZipline` and `holdingIdol`.

**Limits** (INTERPRETED, for n9):
- Older runs have no task index, so a re-pick of the same schedule is invisible.
- Without an observe row, maxHealth is the largest health seen in the life.
- The own Patron stands in for the base point.
- The front, fountain, idol and game-state inputs are null. The replica then skips those rules (fail-closed); see `ValveShadow.AssumptionTable`.
- Runs where our leash or brain-off drove the bot are contaminated well beyond FORCED_GO. Prefer the observe-mode reference runs (135 and later) once they exist.
