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

Runs 177, 180 and 182 are archived under `runs/run177`, `runs/run180`, `runs/run182`. Run 183 launched but never finished (a USER pause stopped work while it was live), so it has no scorecard and is not archived. Runs 184 to 187 exist in the origin logs (a later `QUEUE` ran them); I did not score or archive them and make no claim about them.

## Sources (original tree, not shipped)

1. `2026.11.30-06.58_helper_rule-a-standing-runs-154-161-r3.md` — rule (A) standing, runs 154 to 161 (n9).
2. `2026.11.30-11.08_helper_rule-a-standing-and-control-runs-168-182.md` — rule (A) and control picture, 168 to 182 (n9, self-verified; n2 first-party review of it not established by me).
3. Per-run `END-REPORT-<run>.txt` under `_scratch/n5-run<run>/` for runs 175 to 182 (n5, jank first).

## Rebuilding this table

`python3 runs/build-manifest.py <original-source-root> runs/` rewrites `manifest.json` from the origin `bot/logs/` directory (read-only). It needs that directory; on a machine without it the table above is the record.
