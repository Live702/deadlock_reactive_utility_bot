# Run archive

**What does NOT work, first.** Rule (A) (our replica of Valve's bot brain behaving identically to Valve's native brain at every re-selection instant) is **NOT SHOWN** by any run here. Every archived run is a CONTROL run in which our replica steers team 2; Valve's native aim and Valve's movement execution drive the bots. Run 183, the first with the faithful front drop, launched but never finished, so it is not archived and nothing is claimed about it.

Three runs are archived in full, one folder each:

| folder | commit | how it ended | read it as |
|---|---|---|---|
| `run177/` | b4e6ca2 | full length, game about 557 s | the last full run before the loop fix; a baseline |
| `run180/` | 40a1370 | stopped at game about 256 s by a monitor rule; the rule was ruled FALSE (it counted startup rows) | a partial run on the accepted base, not a failure of the bots |
| `run182/` | 40a1370 | ran to game about 687 s (the stop monitor was late; the bar was 540 s) | the last COMPLETED run; the snapshot this package is built from |

Each folder holds: `attempt/` (the plan the harness ran, its sha256, the composition, the launcher log, `QUEUE-EXIT.json` with the run's exit code), `logs/` (the per-run comparison, guard, manifest and demo JSON, the leash trace, and the full diagnostics log gzip-compressed as `diagnostics.log.gz`), `END-REPORT-<run>.txt` (the jank-first report written at the time), `STOPPED.txt` where a stop was recorded, and `scorecard.txt` (the raw scoring output with its caveats on top).

Not copied, because of size (0.2 to 0.6 GB each): the evidence-completions log, the frame-costs log, snapshots and the perception audit. They live under `bot/logs/run<N>-*` in the original working tree; `../runs/MANIFEST.md` says where.

Claim labels: numbers in `scorecard.txt` are COMPUTED from the logs; interpretation is SUPPORTED. Nothing in this folder is TESTED against Valve's native brain in the sense rule (A) requires.

Machine exposure: plan, launcher and guard files carry absolute paths of the original machine (a Windows user directory) and the original instance names. They are verbatim because `plan.sha256` pins `plan.json`; scrubbing them would break that evidence. Decide before sharing outside the friend.

`MANIFEST.md` lists every other scored run and where its full log lives. `build-manifest.py` regenerates `manifest.json` from the original tree.
