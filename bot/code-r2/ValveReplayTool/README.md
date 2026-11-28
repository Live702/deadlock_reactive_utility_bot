# valve-replay: offline replay of the Valve-brain replica

The replay scores the replica against Valve's own recorded schedule picks without a live run. Everything here is read-only: it launches nothing.

1. **Extract frames from an existing run** (Python, `-I`):

       python3 -I ValveReplayTool/extract_frames.py bot/logs/runNNN-...-diagnostics.log bot/logs/runNNN-...-snapshots.jsonl > /var/tmp/runNNN-frames.jsonl

   - The native schedule source is preferred in this order:
     1. `N5_NATIVE_BRAIN_OBSERVE`, which has a task index, for the reference runs;
     2. otherwise `N5_ZIPLINE_NATIVE`, which has the schedule only.
   - The enemy comes from `N5_NATIVE_TARGET_RECEIPT`. Health, position and the enemy hero's position come from the nearest snapshot.
2. **Replay:**

       dotnet run --project ValveReplayTool -- /var/tmp/runNNN-frames.jsonl /var/tmp/runNNN-replica.log [--difficulty Medium]

   - It writes one `N5_NATIVE_BRAIN_OBSERVE {json}` line per frame, in the live receipt's field names, with `replay: true`. So valvecmp can read the output exactly as it reads a live diagnostics log.
   - It prints the strict and assumed agreement **at Valve's re-selection instants only** (n2 13:38), plus the per-think agreement as information.
3. **Scoring rules**, the same as the live shadow:
   - A re-selection is a schedule change, a task reset to 0, or a new life. `NativeBrainObserveSampler.Reselected` is shared with the live observer.
   - `SCHED_FORCED_GO` is **our** forcing, not Valve's choice, so those rows are excluded (`excluded: true`). They still advance the re-selection state.

**Limits** (INTERPRETED, for n9):
- Older runs have no task index, so a re-pick of the same schedule is invisible.
- Without an observe row, maxHealth is the largest health seen in the life.
- The own Patron stands in for the base point.
- The front, fountain, idol and game-state inputs are null. The replica then skips those rules (fail-closed); see `ValveShadow.AssumptionTable`.
- Runs where our leash or brain-off drove the bot are contaminated well beyond FORCED_GO. Prefer the observe-mode reference runs (135 and later) once they exist.
