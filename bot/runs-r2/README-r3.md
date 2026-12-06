# Run archive (r3; supersedes the earlier runs/README.md, now kept in the _superseded tree, and runs-r2/README.md)

**What does NOT work, first.** Rule (A) (our replica of Valve's bot brain behaving identically to Valve's native brain at every re-selection instant) is **NOT SHOWN** by any run here. Runs 177, 180 and 182 are CONTROL runs: our adapter chooses goals and issues native move orders for team 2, while Valve's native movement executor and Valve's native aim drive the bots. Run 183 FAILED its front-drop check. Run 187 has no behaviour score at all.

**The snapshot.** USER's rule is the last completed run. Read from the run artifacts (each run's `comparison-exit.json`, `QUEUE-EXIT.json` and server log; there is no separate ledger file that I could find), the last run that ran to its bar and exited 0 is **run 187, commit 6b57a8a** (QUEUE-EXIT 0 at 2026-12-01 02:54 UTC, game about 602 s). It is archived in `run187/`. The earlier README named 182 the last completed run and said 183 never finished; both were wrong.

| run | commit | kind | how it ended | status in this package |
|---|---|---|---|---|
| 177 | b4e6ca2 | CONTROL | full length, game about 557 s | archived: `../runs/run177/` |
| 180 | 40a1370 | CONTROL | stopped at game about 256 s by a monitor rule that n2 ruled FALSE | archived: `../runs/run180/`, partial |
| 182 | 40a1370 | CONTROL | game about 687 s (stop monitor was late; bar 540 s) | archived: `../runs/run182/` |
| 183 | 3f7f431 | CONTROL, 182 plus the native front drop | game about 623 s; stopped by the monitor at game 540 s on schedule (my STOPPED.txt); comparison-exit runtimeExit 0, gateExit 0; **front-drop FAIL** (n2); no scorecard | logs listed in `MANIFEST-r2.md`, not archived |
| 184 | e6db99f | BRIDGE: n1's native C++ bridge for goals and moves; both teams on our executor | game about 602 s but at 0.50 of wall speed; 0 think rows (the usual brain log is absent); exit 0 | listed, not archived, not scored |
| 185 | e6db99f | REF, replica observing; both teams on Valve's executor | game about 601 s; exit 0 | listed, not archived, not scored |
| 186 | bb8d7f0 | REF, replica observing plus Valve aim observation | game about 601 s; exit 0 | listed, not archived, not scored |
| 187 | 6b57a8a | REF, replica observing plus Valve aim observation, move-reconstruct bridge DLL | game about 602 s at 0.57 of wall speed; exit 0 | **archived: `run187/`; the snapshot** |

Labels: the kinds and flags come from each run's `plan.json` (SUPPORTED: they say what was configured, not what happened). Game lengths and ratios are COMPUTED by speed.py from the server logs. Nothing here is TESTED against Valve's native brain in the sense rule (A) requires. Who ran 184 to 187: their dispatch logs name a Codex instance 5; I did not run them and did not score them.

**run187/** holds `attempt/` (plan.json and its sha256, composition, launcher log, `QUEUE-EXIT.json`, READY, release), `logs/` (comparison, demo, guard, manifest, live-before/after JSON, steam.inf, and the full diagnostics log gzip-compressed, 17.9 MB), and `scorecard.txt` (speed and integrity only). It has no END-REPORT and no scoring.

**Machine exposure.** plan.json and the launcher log carry the Windows user directory and the original instance names verbatim, and 187's plan names a scratch path for its native bridge DLL. They are verbatim because `plan.sha256` pins plan.json (the digest was re-verified on the copy). The binary DLL is not shipped. Decide before sharing beyond the intended recipient.

`MANIFEST-r2.md` is the table of every other run and where its full logs live. The 177, 180 and 182 folders are unchanged in `../runs/`.
