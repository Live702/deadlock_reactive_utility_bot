# Scored runs not archived in full here

The three archived runs (177, 180, 182) have their own folders. Every other run that n9 scored is listed here with the label its logs carry, how big they are, and where the full logs live. The logs themselves are NOT in this package (the largest single file per run is 0.3 to 0.6 GB, 1 to 2.5 GB per run); they sit under `bot/logs/` of the original working tree, which a receiving developer does not have unless it is shipped separately. Nothing here was re-scored by me: the scoring claims come from n9's one-pagers (see Sources), and I have marked them SUPPORTED by those documents, not TESTED by this package.

| run | label (original `bot/logs/` prefix) | kind | files | size on origin machine | full diagnostics log present | what n9 scored |
|---|---|---|---|---|---|---|
| 154 | `run154-REF-6v6-74bda43-6883-1x` | rule-a | 20 | 1.71 GB | yes | Rule (A) identity audit run (replica observing Valve native brain). Scored by n9: 0 VALID / 0 IDENTICAL / 0 FAIL, bar not evaluable on every decision point. |
| 155 | `run155-REF-6v6-74bda43-6883-4x` | rule-a | 20 | 1.52 GB | yes | Rule (A) identity audit run (replica observing Valve native brain). Scored by n9: 0 VALID / 0 IDENTICAL / 0 FAIL, bar not evaluable on every decision point. |
| 156 | `run156-REF-6v6-6bb4968-6883-ts4` | rule-a | 20 | 2.47 GB | yes | Rule (A) identity audit run (replica observing Valve native brain). Scored by n9: 0 VALID / 0 IDENTICAL / 0 FAIL, bar not evaluable on every decision point. |
| 157 | `run157-REF-6v6-189398e-6883-ts4` | rule-a | 20 | 1.79 GB | yes | Rule (A) identity audit run (replica observing Valve native brain). Scored by n9: 0 VALID / 0 IDENTICAL / 0 FAIL, bar not evaluable on every decision point. |
| 161 | `run161-REF-6v6-bc9a64d-6883-ts4` | rule-a | 20 | 1.14 GB | yes | Rule (A) identity audit run (replica observing Valve native brain). Scored by n9: 0 VALID / 0 IDENTICAL / 0 FAIL, bar not evaluable on every decision point. |
| 168 | `run168-CONTROL-6v6-53595ef-6883-1x` | control | 21 | 0.04 GB | yes | CONTROL run (replica steering team 2). Scored by n9; control picture only, rule (A) not shown. |
| 170 | `run170-CONTROL-6v6-53595ef-6883-1x` | control | 21 | 1.11 GB | yes | CONTROL run (replica steering team 2). Scored by n9; control picture only, rule (A) not shown. |
| 172 | `run172-CONTROL-6v6-df10e53-6883-1x` | control | 21 | 1.19 GB | yes | CONTROL run (replica steering team 2). Scored by n9; control picture only, rule (A) not shown. |
| 173 | `run173-CONTROL-6v6-533ec7b-6883-1x` | control | 21 | 1.20 GB | yes | CONTROL run (replica steering team 2). Scored by n9; control picture only, rule (A) not shown. |
| 174 | `run174-CONTROL-6v6-d691c1e-6883-1x` | control | 21 | 1.10 GB | yes | CONTROL run (replica steering team 2). Scored by n9; control picture only, rule (A) not shown. |
| 175 | `run175-CONTROL-6v6-2bd3d3d-6883-1x` | control | 21 | 1.11 GB | yes | CONTROL run (replica steering team 2). Scored by n9; control picture only, rule (A) not shown. |
| 176 | `run176-CONTROL-6v6-70b0c94-6883-1x` | control | 21 | 1.01 GB | yes | CONTROL run (replica steering team 2). Scored by n9; control picture only, rule (A) not shown. |
| 179 | `run179-CONTROL-6v6-77b287d-6883-1x` | control-stopped | 21 | 0.18 GB | yes | CONTROL run stopped early by a stop rule; partial data. |

Runs 177, 180 and 182 are archived under `runs/run177`, `runs/run180`, `runs/run182`; run 187, the snapshot, is archived under `runs-r2/run187`. Runs 183 to 186 are listed below and not archived.

| run | label (original `bot/logs/` prefix) | kind | files | size on origin machine | what is known |
|---|---|---|---|---|---|
| 183 | `run183-CONTROL-6v6-3f7f431-6883-1x` | control | 21 | 1.29 GB | Finished (runtimeExit 0, gateExit 0, game about 623 s, stopped by the monitor at game 540 s). Front-drop check FAIL (n2); unscored by n9. |
| 184 | `run184-BRIDGE-6v6-e6db99f-6883-1x` | bridge | 20 | 0.77 GB | n1's native bridge run. Game about 602 s at 0.50 of wall speed; 0 think rows. Unscored. |
| 185 | `run185-REF-6v6-e6db99f-6883-1x` | ref | 20 | 0.79 GB | REF run, replica observing, both teams Valve executor. Exit 0. Unscored by me; no n9 score known. |
| 186 | `run186-REF-6v6-bb8d7f0-6883-1x` | ref | 20 | 0.87 GB | As 185, plus Valve aim observation. Exit 0. Unscored. |
| 187 | `run187-REF-6v6-6b57a8a-6883-1x` | ref | 20 | 0.90 GB | As 186, plus the move-reconstruct bridge DLL. Exit 0. Archived as the snapshot. Unscored. |

The full logs for every run in this table live under `bot/logs/<label>-*` in the original working tree; each has a `-evidence-completions.jsonl.diagnostics.log` (the full diagnostics log). Claims about 183 to 187 are SUPPORTED by their plan.json, comparison-exit.json and server logs; speed figures are COMPUTED. I did not score 184 to 187.

## Sources (original tree, not shipped)

1. `2026.11.30-06.58_helper_rule-a-standing-runs-154-161-r3.md` — rule (A) standing, runs 154 to 161 (n9).
2. `2026.11.30-11.08_helper_rule-a-standing-and-control-runs-168-182.md` — rule (A) and control picture, 168 to 182 (n9, self-verified; n2 first-party review of it not established by me).
3. Per-run `END-REPORT-<run>.txt` under `_scratch/n5-run<run>/` for runs 175 to 182 (n5, jank first).
4. `plan.json`, `comparison-exit.json` and server logs of runs 183 to 187 (read by n5 for this table; n2 ruled 183 finished and front-drop FAIL).

## Rebuilding this table

`python3 runs/build-manifest.py <original-source-root> runs/` rewrites `manifest.json` from the origin `bot/logs/` directory (read-only). It needs that directory; on a machine without it the table above is the record.
