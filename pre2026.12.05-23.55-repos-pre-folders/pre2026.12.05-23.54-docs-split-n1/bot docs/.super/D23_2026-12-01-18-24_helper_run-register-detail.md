**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/repos/2026.12.01-18.07_deadlock_bot/bot docs
**Created:** 2026.12.01-18.24
**Updated:** 2026.12.03-11.21
**Purpose:** The detailed run register (runs 1 to 183, every column the team recorded), the source behind the run ledger.
**Audience:** The attending developer who inherits the bot.
**PII Exposure:** 0
**Machine Exposure:** 1 (Author root path, required by the header interface)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: n4 (Claude Sonnet 5.5, bound servitor) for n1; first-party review by n2 pending
RM.prov.grounding: copy of 2026.11.30-12.20_effort_bot-system-docs/docs-r2/reference/05_run-register.md (docs agent F for n1)
```

> **As-of note.** This is a copy of `docs-r2/reference/05_run-register.md`, written 12:39 on 2026-11-30 and not rewritten since. Valve function addresses and network endpoints were removed from this copy (nothing else was changed). Where it names the live build as 6889, 6890 or 6891, that is stale or wrong; see build facts. Anything it calls "staged", "awaiting" or "next" was overtaken by later runs: see the run ledger for 183 and after. Labels in it keep their meaning: TESTED is counted from game runs; SUPPORTED is read in code, decoded, or unit tested.

# Run register

Runs are numbered linearly; retries and variants share the number with a suffix. Times are local (UTC minus 8); manifests store UTC. "Game s" is the last game-clock readback (`effectiveRate.gameTimeAtEnd`). "Exit" is the manifest's `serverExit` / `outcome`: `0 exited` is a clean end, `255 exited` is the harness stopping the server at its window or stop rule, `stopped-error` is an abort before or during the run.

Evidence tags follow [../chapters/07_status-and-evidence.md](system-docs-r2/docs-r2/chapters/D32_07_status-and-evidence.md): **D** = verified in this pass from the log or manifest; **D\*** = recomputed in this pass with the named scorer; **T** = team-scored figure taken from a helper, not recomputed; **U** = could not be verified from the log (source named).

Log paths: every run's files share the prefix in the last column under `bot/logs/` (for example `bot/logs/run183-CONTROL-6v6-3f7f431-6883-1x-manifest.json`, `-server.log`, `-evidence-completions.jsonl.diagnostics.log`, `-snapshots.jsonl`, `-demo.json`). Runs 43-51 are under `bot-6871/logs/`.

Mode abbreviations: **REF** = both teams on Valve's executor, replica in shadow if `VALVE_REPLICA`; **EXACT** = `N5_VALVE_REPLICA_EXACT_INPUTS=1`; **CONTROL** = `N5_REPLICA_CONTROL=1`, team 2 on Delegation, team 3 Valve, Valve aim; **B** = Option B, homebrew brain, our executor and our aim, Valve AI off. Flag names drop the `N5_` and `REPLICA_` prefixes where unambiguous; see [04_flags-and-modes.md](system-docs-r2/docs-r2/reference/D38_04_flags-and-modes.md).

> **Correction (2026.12.01-18.17, n1 ruling 2026-12-01 18:16).** The live-build figures in this register (6889 from run 161 to run 180, 6890 from run 181) are the manifests' launch readings and are stale or wrong; read the live build from `steam.inf` (build facts). The isolated 6883 figures stand. Run 183 is shown here as recorded (621 s window); n2 later recomputed 622.6 game seconds, clean exit, front drop 97.6 % in the first 60 s and 18.1 % from 61 s; the ledger states which run is the snapshot.

## 1. Milestone runs before 150

| Run | Local date, time | Commit | Game build (isolated) | Mode / key flags | Purpose | Outcome | Score or result | Tag | Log prefix |
|---|---|---|---|---|---|---|---|---|---|
| 1, 2 | 11.24 21:11 | 11479aa | not recorded | framework v0.6.5 | First harness runs | no outcome field | none | D (manifest has 7 keys) | `run01-`, `run02-` |
| native-baseline | 11.26 00:10 | 9c551ff | 6868 | `native-baseline`, 600 s | First Valve-only baseline, unnumbered | exited | none | D | `native-baseline-2026.11.26-00.10.18-` |
| **5 (hybrid)** | 11.26 01:45 | b3db599 | 6868 | native-aim: team 2 executor **Ours**, team 3 Valve, `LEASH_NATIVE_AIM=1` | Our utility brain moving, Valve aiming | exited, 516 s | USER called it "the first lifelike build" | D for config; U for the "lifelike" label (mail 2026.11.28-02.46.38, feature matrix line 28) | `run5-2026.11.26-01.45.26-` (also `run5-replay-`, `run5-5-`, `run5-5b-`, the last two stopped-error) |
| 13a, 13b | 11.26 04:56 | facdeb3 | 6868 | first **Delegation** executor runs | Our goals handed to Valve's `MoveTo` | see logs | none | D (config only) | `run13a-…`, `run13b-…` |
| 43-46 | 11.26 16:18-16:47 | 615372d, ec55d3c, 891a430, d4a8a6a | 6871 | team 2 Delegation, team 3 Valve | Utility input-coverage corpus (about 14,000 decisions each) | exited | coverage only | D (manifests); mapping from 2026.11.26-18.13 research lines 79-82 | `bot-6871/logs/bakeoff-…` labels |
| 47 | 11.26 17:03 | 824f8ac | 6871 (first isolated 6871) | Ours / Valve | Coverage | exited | N = 13,995 | D | `bot-6871/logs/run47-6871-…` |
| 49 | 11.26 20:37 | 5599b5d | 6871 | capture ON, 60 s | Full input recording test | stopped-error ("Native research restoration missing or failed") | none | D | `bot-6871/logs/run49-6871-2026.11.26-20.37.13-` |
| 52 | 11.27 01:59 | 60e202b | 6875 (first) | native-aim, 60 s | 6875 smoke | exited | "PASS 7 of 7" | D (exit); U (pass count, noon report) | `run52-6875-USER-2026.11.27-01.59.33-` |
| 59 | 11.27 03:15 | 884402f | 6875 | Valve / Valve, 2,400 s | **First 6v6** | stopped-error after 1,507 s (AI guard receipt stale) | none | D | `run59-M1-6v6-6875-` |
| 60 | 11.27 03:50 | c7e2fd7 | 6875 | `host_timescale 2` (first speed-up) | First native game end | native end | Sapphire, 1,156 s | D | `run60-M1-push-6875-2x-` |
| 62 | 11.27 04:30 | 45a3ddd | 6875 | 2x, `OUTCOME_DEMO=1` (first) | First match recording | native end | Amber, 1,258 s; demo file 87.7 MB | D | `run62-sustain-demo-6875-2x-` |
| 74 | 11.27 08:01 | f5defde | 6877 (first) | Ours / Valve | Null-leg delegation | exited | none | D | `run74-null-leg-delegation-6877-1x-` |
| 81 | 11.27 10:28 | b96c318 | 6880 (first) | Valve / Valve, 2x | Ending support | native end | Sapphire, 1,414 s | D | `run81-FAB-ending-support-6880-2x-` |
| **100** | 11.27 19:49 | 33333cf | 6880 | `VALVE_ONLY_BASELINE=1`, Valve / Valve, 2x | Valve-only reference | native end | Sapphire, 1,068 s (17:48) | D | `run100-valve-only-baseline-6880-2x-` |
| **105 (demo)** | 11.27 23:01 | c65205a | 6880 | Valve executor with our utility ("FAB"), native aim, 1x, demo on, USER client present | USER demo run, "one value unit" | stopped-error, server watchdog at 3,193 s; **no native end** | censored at game 40:43; demo file 182.9 MB | D (exit, no end); U ("censored 40:43", n9 and n5 mail) | `run105-FAB-one-value-unit-6880-1x-` |
| 106 | 11.28 02:53 | f450ca0 | 6882 (first) | 1x | Safe area, curse, plinth | native end | Amber, 2,779 s | D | `run106-FAB-safe-area-curse-plinth-6882-1x-` |
| 107 | 11.28 04:27 | bf0048b | 6882 | **B**: Ours / Ours, native aim off, Valve AI off | First Option B run | exited, game 480 s | none | D | `run107-B-quick-bf0048b-6882-1x-` |
| **109** | 11.28 05:16 | 84adc00 | 6882 | **B**, `B_AIM=1`, AI guard `aiByte:false` (224 of 224 readbacks) | First B 6v6: our code moves, aims and fires | native end | Sapphire, 1,109 s | D | `run109-B-6v6-84adc00-6882-1x-` |
| **125** | 11.28 09:54 | 6d0eee5 | 6882 | B | B 6v6 | native end | Sapphire, 1,340 s; `aiByte:false` 276 of 276 | D | `run125-B-6v6-6d0eee5-6882-1x-` |
| **127** | 11.28 10:34 | b9562a5 | 6882 | B | B 6v6 | native end | Amber, 1,286 s | D | `run127-B-6v6-b9562a5-6882-1x-` |
| **130** | 11.28 11:11 | abb04cb | 6882 | B | B 6v6 | native end | Amber, 1,176 s; `aiByte:false` 238 of 238 | D | `run130-B-6v6-abb04cb-6882-1x-` |
| 133 | 11.28 12:31 | 5512499 | 6882 | B, frozen demo build | Rehearsal of the USER demo | native end | Amber, 1,518 s | D | `run133-B-6v6-5512499-6882-1x-` |
| **134** | 11.28 13:14 | 5512499 | 6882 | B, frozen demo build | Live USER demo (13:30) | stopped-error after 937 s; no end | none | D | `run134-B-6v6-5512499-6882-1x-` |
| 142 | 11.28 14:19 | 6793318 | 6882 | REF smoke, `NATIVE_BRAIN_OBSERVE=1` (first observe run) | Observe Valve's brain | exited, game 120 s | none | D | `run142-REF-smoke6v6-6793318-6882-1x-` |
| 145 | 11.28 14:44 | dd7e946 | 6882 | REF 6v6, pure Valve, observe | Observe baseline for replay | native end | Amber, 1,428 s; offline replay "strict 65.1 to 66.2 %" | D (end); U (replay scores, n7 mail) | `run145-REF-6v6-dd7e946-6882-1x-` |
| **146** | 11.28 15:11 | bf1cc64 | 6882 | REF 6v6, `VALVE_REPLICA=1` (**first live shadow**) | Replica beside Valve | native end | Amber, 1,674 s; live shadow agreement 25.6 % (0-10:00), offline replay 72.3 % strict | D (end, flags); U (agreement figures, mail only; pre-dates rule (A) scoring) | `run146-REF-6v6-bf1cc64-6882-1x-` |
| 148 | 11.28 16:46 | 4053a01 | **6883 (first)** | REF smoke, replica shadow | First 6883 run | exited, game 120 s | none | D | `run148-REF-smoke6v6-4053a01-6883-1x-` |
| **149** | 11.28 17:07 | ee081ba | 6883 | REF 6v6, **EXACT** (first) | First run built for rule (A) | stopped-error at game 62 s | none | D | `run149-REF-6v6-ee081ba-6883-1x-` |

Numbers absent from `bot/logs`: 3, 4, 26, 41, 42, 141 (no files); 43-51 are in `bot-6871/logs/` (43-46 under bakeoff labels); 135, 136, 137 and 147 hold only `comparison-exit.json` and a `demo.json` with `exists:false` (never launched). Build switches on the isolated server: 6868 (runs 5-40), 6871 (43-51), 6875 (52-73), 6877 (74-80), 6880 (81-105), 6882 (106-147), 6883 (148 onward).

## 2. Runs 150 to 183

All runs in this section: isolated server game build 6883 (`steam.inf`), map `dl_midtown`, leashing fixture 6v6 (`LEASHING_SLICE=1`, `M1_SIX_V_SIX=1`), `VALVE_REPLICA=1`, `NATIVE_BRAIN_OBSERVE=1`. "Live" is the live Steam install's build at launch.

### 2.1 Observe and shadow runs (REF), 150-161

| Run | Local date, time | Commit (subject, abridged) | Speed req. / achieved | Live | Mode / flags | Purpose | Outcome | Rule (A) result | Tag | Log prefix |
|---|---|---|---|---|---|---|---|---|---|---|
| 150 | 11.28 17:25 | 0ba6cdb (rule 05 reads Valve's +0x1898; lane picks captured) | 1 / 0.99 | 6883 | REF, EXACT | Shadow | 0 exited, game 1,446 s | not scored (team: plausibility defect found on this run) | D; T | `run150-REF-6v6-0ba6cdb-6883-1x` |
| 151 | 11.28 17:52 | a9738cc (pin lane-objective range) | 1 | 6883 | REF, EXACT | Shadow | stopped-error at game 1.2 s | none | D | `run151-REF-6v6-a9738cc-6883-1x` |
| 152 | 11.28 17:58 | a9738cc | 1 / 0.99 | 6883 | REF, EXACT | Shadow (rerun of 151) | 0 exited, game 1,419 s | not scored | D | `run152-REF-6v6-a9738cc-6883-1x` |
| 153 | 11.28 18:25 | 822bf24 (live enemy-memory reader, pick LOS trace) | 1 / 0.99 | 6883 | REF, EXACT | Shadow | 0 exited, game 1,446 s | not scored (null inputs from a merge defect, fixed in 154; `identity.py:153` comment) | D; T | `run153-REF-6v6-822bf24-6883-1x` |
| **154** | 11.28 19:00 | 74bda43 (rule 12 / D2 modifier inputs) | 1 / 0.99 | 6883 | REF, EXACT | Rule (A) scoring | 0 exited, game 1,504 s | 7,138 re-selections: VALID 0, IDENTICAL 0, FAIL 0, NOT SHOWN; diagnostic schedule mismatch 1,325 (18.6 %) | D\* (`identity.v10.py`) | `run154-REF-6v6-74bda43-6883-1x` |
| 155 | 11.28 19:29 | 74bda43 | **4 / 1.66** | 6883 | REF, EXACT | 4x speed check plus scoring | 0 exited, game 1,327 s | 6,860: VALID 0, all BNE | D (speed); T (score) | `run155-REF-6v6-74bda43-6883-4x` |
| 156 | 11.28 19:44 | 6bb4968 (lane paths 1 / 3 BNE) | **4 / 0.96** | 6883 | REF, EXACT | Scoring | 0 exited, game 1,965 s | 9,100: VALID 0, all BNE | D (speed); T (score) | `run156-REF-6v6-6bb4968-6883-ts4` |
| **157** | 11.28 20:20 | 189398e (+0x1898, +0x1880 class A) | **4 / 0.93** | 6883 | REF, EXACT | Scoring; source of the feature matrix's per-rule diagnostics | 0 exited, game 1,385 s | 7,162: VALID 0, NOT SHOWN; diagnostic schedule mismatch 1,266 (17.7 %) | D\* | `run157-REF-6v6-189398e-6883-ts4` |
| 158 | 11.28 20:46 | ad5abff (safeSpotTests INTERPRETED) | 4 | 6883 | REF, EXACT | Scoring | stopped-error at game 43 s (row-contract writer threw; fixed in bc9a64d) | none | D; commit subject | `run158-REF-6v6-ad5abff-6883-ts4` |
| 159 | 11.28 22:49 | 189398e | 4 | 6883 | REF, EXACT | Scoring | stopped-error, no game time | none | D | `run159-REF-6v6-189398e-6883-ts4` |
| 160 | 11.30 about 05:45 | bc9a64d | 4 | 6889 | REF, EXACT | Scoring | **refused before launch** (live 6889 against isolated 6883 failed build parity; `runtimeExit 3`); no manifest | none | D (`comparison-exit.json`); reason from 2026.11.30-05.48 instance-thinking | `run160-REF-6v6-bc9a64d-6883-ts4` |
| **161** | 11.30 05:59 | bc9a64d (record orbTarget input) | **4 / 0.93** | **6889** | REF, EXACT; first run under the build-parity fallback | Latest rule (A) scoring | 255 exited, game 884 s | 4,831: VALID 0, NOT SHOWN; diagnostic schedule mismatch 1,234 (25.5 %); 3,872 rows circular enemy retention | D\* | `run161-REF-6v6-bc9a64d-6883-ts4` |

### 2.2 Control runs (REPLICA_CONTROL), 162-183

All with team 2 on Delegation, team 3 on Valve, `LEASH_NATIVE_AIM=1`, `B_AIM=0`, EXACT off, speed 1x. Flags listed are those switched on beyond `REPLICA_CONTROL` (cumulative where repeated). Control columns: **Steer** = replica-steered / Valve inside our Move / released, share of team-2 frames; **Toward** = toward replica goal / decoy / Valve's goal (n7 jank5 definition); **R17** = reason-17 re-asserts per actor-minute; **Hold** = longest team-2 stay within 30 u.

| Run | Local time 11.30 | Commit (subject, abridged) | Live | Extra flags | Purpose | Outcome (game s, exit) | Steer | Toward | R17 | Hold | Other | Tag | Log prefix |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 162 | 06:17 | 12610ea (LOS probe built lazily) | 6889 | none | First REPLICA_CONTROL launch (still labelled REF) | 46, stopped-error | none | none | none | none | Every order row lost to a non-finite deadline (fb62e25 subject) | D | `run162-REF-6v6-12610ea-6883-1x` |
| 163 | 06:21 | 12610ea | 6889 | none | Control attempt | 528, 255 | not applied | none | none | none | 175 order rows without an `applied` field; no seating receipt | D | `run163-REF-6v6-12610ea-6883-1x` |
| 164 | 06:33 | fb62e25 (no non-finite numbers in rows) | 6889 | none | Plumbing check | 136, 255 | not applied | none | none | none | 36 order rows, no `applied` field | D | `run164-CONTROLPLUMB-6v6-fb62e25-6883-1x` |
| 165 | 06:39 | 8e030d8 (lane = controller's AssignedLane only) | 6889 | none | Control | 557, 255 | not applied | none | none | none | 228 order rows, no `applied` field; enemy-retention fix not scored under rule (A) | D | `run165-CONTROL-6v6-8e030d8-6883-1x` |
| 166 | 06:56 | 046933c (goal refresh rule) | 6889 | none | Control | 185, 255 | not applied | none | none | none | 42 order rows, all `applied:false` | D | `run166-CONTROL-6v6-046933c-6883-1x` |
| 167 | 07:17 | 53595ef (observer sees team 3; bypasses refused) | 6889 | none | Control | 25, 255 | not applied | none | none | none | `N5_REPLICA_CONTROL_SKIPPED`: fixture never started (`ReplicaSeating.cs:15`) | D | `run167-CONTROL-6v6-53595ef-6883-1x` |
| **168** | 07:36 | 53595ef | 6889 | none | **First applied control** | 17, 255 (plumbing only) | 19 / 74 / 6 % | 36 / 38 / 25 % (96 s) | 10-22 per actor in 16 s | not scored | First `SEATED` receipt; 24 applied order rows | D (seated, applied); T (shares) | `run168-CONTROL-6v6-53595ef-6883-1x` |
| 169 | 07:50 | 53595ef | 6889 | none | Control | stopped-error before game clock | none | none | none | none | Network guard: HTTPS endpoint [endpoint omitted] | D (exit); T (endpoint) | `run169-CONTROL-6v6-53595ef-6883-1x` |
| **170** | 07:55 | 53595ef | 6889 | none | First full-length control | 567, 255 | 22 / 40 / 38 % | 25 / 25 / 34 % | 21.8 | about 350 s (one bot) | Re-assert loop: Valve overwrites our Move about 47 ms after each MoveTo | T | `run170-CONTROL-6v6-53595ef-6883-1x` |
| 171 | none | none | none | none | none | **no files in `bot/logs`** | none | none | none | none | none | U (number unused or unlogged) | none |
| 172 | 08:07 | df10e53 (NAV_SNAP diagnostic; reason 17 renamed) | 6889 | GOAL_NAV_SNAP | Goal snap | 575, 255 | 37 / 25 / 37 % | 27 / 22 / 32 % | 30.9 | 18 s | 5 of 6 seated; also carries a seating change (confound) | T | `run172-CONTROL-6v6-df10e53-6883-1x` |
| 173 | 08:28 | 533ec7b (snap geometry on the sent goal) | 6889 | GOAL_NAV_SNAP | Snap geometry | 596, 255 | 28 / 27 / 46 % | 21 / 19 / 31 % | 5.0 | 99 s | Arrive-stop / resume tug-of-war (1,658 resumes) | T | `run173-CONTROL-6v6-533ec7b-6883-1x` |
| 174 | 08:45 | d691c1e (ARRIVE_RELEASE) | 6889 | GOAL_NAV_SNAP, ARRIVE_RELEASE | Arrival release | 570, 255 | 37 / 30 / 34 % | 32 / 26 / 37 % | 3.3 | 4 s | Hold gone | T | `run174-CONTROL-6v6-d691c1e-6883-1x` |
| 175 | 08:59 | 2bd3d3d (ARRIVAL_COMPLETES) | 6889 | GOAL_NAV_SNAP, ARRIVAL_COMPLETES (ARRIVE_RELEASE off again) | Arrival completes the Move | 590, 255 | 18 / 7 / 75 % | 39 / 33 / 49 % | 3.8 | 8 s | Stuck Yield: 20 of 20 multi-task Yields last of their life | T | `run175-CONTROL-6v6-2bd3d3d-6883-1x` |
| 176 | 09:15 | 70b0c94 (WORKING_LANE) | 6889 | + WORKING_LANE | Valve's working lane as input | 563, 255 | 16 / 3 / 81 % | 36 / 33 / 50 % | 1.8 | 10 s | Lane input equals Valve's on 2,276 of 2,276 rows (wiring); stuck Yield persists | T | `run176-CONTROL-6v6-70b0c94-6883-1x` |
| **177** | 09:26 | b4e6ca2 (YIELD_ENDS) | 6889 | + YIELD_ENDS | End whole schedule on Yield | 556, 255 | 62 / 9 / 29 % | 48 / 35 / 35 % | 5.1 | 26 s | Stuck Yield fixed; new zipline retreat loop (2,816 applied Retreat Moves); demo recorded (not play-verified) | T | `run177-CONTROL-6v6-b4e6ca2-6883-1x` |
| 178 | none | none | none | none | none | **no files in `bot/logs`** | none | none | none | none | none | U | none |
| 179 | 10:01 | 77b287d (front-drop diagnostics) | 6889 | + NATIVE_FRONT_DROP | Native-style front drop | 85, 255, **stopped by its own rule; not a result** | not scored | not scored | not scored | not scored | First live minute: 96.7 % of drops failed; after 61 s 0.9 % (26 s of data) | D (exit); T (drop split) | `run179-CONTROL-6v6-77b287d-6883-1x` |
| 180 | 10:18 | 40a1370 (ASSUMED20_ZIPLINE) | 6889 | + ASSUMED20_ZIPLINE (no front drop) | Zipline loop fix | 255, 255, **stopped by a mis-specified stop rule; not a result** | not scored | not scored | not scored | not scored | In 257 s: zipline-interrupt retreat-walk rows 186 (177, same window) to 0 | D (exit); T | `run180-CONTROL-6v6-40a1370-6883-1x` |
| 181 | 10:33 | 40a1370 | **6890** | as 180 | Full-length rerun of 180 | 1.3, stopped-error: network guard ([endpoint omitted] from our own server process) | none | none | none | none | First run with live 6890 | D (exit, live build); T (endpoint) | `run181-CONTROL-6v6-40a1370-6883-1x` |
| **182** | 10:43 | 40a1370 | 6890 | as 180 | Full-length zipline-fix run | 686, 255 (stop overran 540 s window) | 50 / 17 / 32 % | 44 / 33 / 36 % | 9.8 | 23 s | Zipline loop gone (n9: 12 applied rows, bar 20); MoveTo 58.6; Resume 2.15 (bar 1, FAIL); snapNull 29 (bar 5, FAIL); deaths 8 vs 32 | D\* (all shares, R17, hold, snapNull, deaths recomputed); T (zipline, Resume) | `run182-CONTROL-6v6-40a1370-6883-1x` |
| **183** | 11:10 | 3f7f431 (front drop up trace, nearer hit wins) | 6890 | + NATIVE_FRONT_DROP, FRONT_DROP_UP_TRACE | Up-trace front drop | 621, **0 exited** | 43 / 19 / 39 % | 36 / 29 / 35 % | 11.4 (window) | **261 s** (one actor, PushLane Move / TaskFailed Hold loop about every 3 s) | Front drop failed 18.1 % after 61 s (bar at most 10 %, **FAIL**) and 97.6 % in the first 60 s; snapNull 14 (FAIL); NativeRefused stops 107 (182: 28); MoveTo 54.1; deaths 11 vs 35; demo 46.8 MB, `playbackProven: false` | D\* (`score_control.py`, `jank5.py`, `fd183.py`); no team score exists yet | `run183-CONTROL-6v6-3f7f431-6883-1x` |

### 2.3 Notes on the register

1. Rows marked T take their control numbers from 2026.11.30-11.08_helper_rule-a-standing-and-control-runs-168-182.md (n9's `score_control.py` and n7's `jank5.py`). Builds differ between consecutive runs, often by more than one change, so differences between rows are confounded and are not attributed to single commits.
2. Speed: `host_timescale 4` (155-161) did not produce 4x after run 155 (achieved rate from the manifest's `effectiveRate`, startup included, and from `N5_CLOCK_READBACK`).
3. Live build: the live Steam install read 6889 from run 161 to run 180 (`liveVersionsBefore`, and `liveVersionsAfter` of run 180 at 10:22) and 6890 from run 181 (10:33). The isolated server stayed 6883 throughout.
4. No control run carries rule (A) credit; no run after 161 has been, or under the current design can be, scored for rule (A) (see [../chapters/07_status-and-evidence.md](system-docs-r2/docs-r2/chapters/D32_07_status-and-evidence.md), section 7.3.1).
5. Flags were read from each manifest's `effectiveN5`. They are not strictly cumulative: ARRIVE_RELEASE ran only in 174.
