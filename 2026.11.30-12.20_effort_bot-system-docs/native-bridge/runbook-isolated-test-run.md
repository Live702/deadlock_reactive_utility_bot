**Interface:** 2026.11.23-02.04_spec_alphalisk-headerv1.md (Last known at file-time, leaf dominant, root truth)
**Author:** /mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
**Created:** 2026.11.30-15.27
**Updated:** 2026.11.30-15.27
**Purpose:** Exact steps to launch, observe, stop and restore a short isolated test run of the native bridge plugin and a pure-Valve benchmark game.
**Audience:** The engineer running the native bridge tests.
**PII Exposure:** 0
**Machine Exposure:** 1 (absolute paths required by the procedure)

```tags
RM.doc.kind: helper
RM.lifecycle.stage: draft
RM.prov.author: runbook agent for n1
RM.prov.grounding: read-only reads on 2026.11.30 of bot-6883/prep/fixed-server-swap-6883.py and swap-no-rehash-6883.json; _scratch/n5-lr-ab-prep/scripts (paired-runs.py, runtime-settled.py, fixed_swap_profile.py, paired_profile.py, launch_hold.py, swap_settle.py, wall_backstop.py, outcome_recording.py, native-env-6871.ps1, observe-recording.ps1) at tooling commit 206ef04; bot-6875/prep/guards-6875; /var/tmp/deadlock-scratch/n5c (make_ref_attempt_6883_ctl.py, stage_next2.sh, dispatch_b.py, ready_b.py, mon183.sh, stop166.sh, run160/cp.sh, run160/r3wait.sh, run160/r3-evidence.sh, carry-2026.11.30/chain158.sh); run 182/183 attempt folders, manifests and logs; _scratch/n5-guard-outcomes.md; mailbox to-claude 2026.11.30 and archive 2026.11.27-2026.11.28; FirstBot source at 3f7f431; worktree _scratch/n1-native-bridge
```

# Runbook: isolated test runs 184 (native bridge smoke) and 185 (pure-Valve benchmark)

This runbook drives the same harness that launched runs 182 and 183 on the isolated 6883 server. Every step below is either a command that harness already runs, or a read of a file it already writes. Nothing here changes the firewall, the live Steam install, Windows security or the user's game client. Nothing in it hashes game files.

Two words are used precisely. **Supported** means the code or a log shows it; **tested** means a recent run exercised it. Anything neither supported nor tested is marked **UNVERIFIED**.

## 1. Blocking a run today

Read these before starting. The first two stop run 184 outright; the others are setup.

1. **The loader does not exist yet, and its branch is stale.** Branch `n1/native-bridge` (worktree `R/_scratch/n1-native-bridge`) sits at `a9a5803` (2026-11-25), 506 commits behind `3f7f431`, the build used for run 183. No file in that worktree mentions `N1_NATIVE_BRIDGE`. That base also has no `tests/TargetChoice.Tests`, which the stager builds and runs, so staging fails at `make_ref_attempt_6883_ctl.py:57`. Create the branch from `3f7f431` (or the current accepted head) instead.
2. **FirstBot has no "yield to the bridge" switch.** With the Valve AI off, bots are seated and owned by FirstBot's leash fixture, and FirstBot's own controller drives them (`FirstBot.cs:95`, `FirstBot.LeashingFixture.cs:69-75`). Either FirstBot needs a flag that keeps the seating and the AI-off guard but stops its own usercmd writes for owned seats, or the loader must seat its own bots. Neither exists. See section 6, item 1.
3. **A global hold is in place.** `R/_scratch/n5-HOLD.json` (written 11:10:39 by `cp.sh:7` when run 183 started) blocks every launch at `launch_hold.py:21` and `runtime-settled.py:463-465`. It must be released by renaming it (step 5).
4. **The live client and the isolated server are on different builds.** Live `steam.inf` reads 6890; `bot-6883/server` reads 6883. A run therefore needs `allowFallbackBuildMismatch` in its plan (`runtime-settled.py:184-191`; n1 ruling mail `2026.11.30-05.48.51_claude-command-1_3253870.md`). Client join is unsupported, so the runs are headless.
5. **The C++ DLL build route is not established.** The research doc records MSVC 14.51 on Windows, but no script builds a native DLL from WSL (`2026.11.30-14.58_research_native-bridge-choice.md`, evidence table). This runbook takes a built DLL path as input. **UNVERIFIED**
6. **The process receipts misattribute their author.** The `rename-`/`launch-n1-process.json` files are written by n5's script but say `"checker": "n1 ..."` (`run160/r3-evidence.sh:17`). n2 and n1 asked for this to be fixed (`to-claude/2026.11.30-05.52.11_claude-command-2_3263746.md:16`, `2026.11.30-05.52.40_claude-command-1_3265102.md:11`); run 183's receipts still carry it.

## 2. The harness at a glance

| Piece | Path | What it does |
|---|---|---|
| Stager | `/var/tmp/deadlock-scratch/n5c/make_ref_attempt_6883_ctl.py` | Makes a detached worktree, builds, runs TargetChoice tests, bundles 9 files, writes a HELD attempt folder (`:44-101`) |
| Dispatcher | `/var/tmp/deadlock-scratch/n5c/dispatch_b.py` | Waits for `RESTORED`, runs the launcher, writes `QUEUE-EXIT.json`, mails (`:5-16`) |
| Launcher | `R/_scratch/n5-lr-ab-prep/scripts/paired-runs.py --launch-plan` | Hold, settle and reference checks; swap; guard; bundle install; runs the runtime; restores (`:137-191`) |
| Swap scope | `R/_scratch/n5-lr-ab-prep/scripts/fixed_swap_profile.py` | Wraps the swap primitive, asks for the rename receipt, restores the bundle overlay (`:42-78`) |
| Swap primitive | `R/bot-6883/prep/fixed-server-swap-6883.py` with profile `swap-no-rehash-6883.json` | Rename-only install and restore of `bot-6883/server` into `bot/server` (`:241-314`) |
| Runtime | `R/_scratch/n5-lr-ab-prep/scripts/runtime-settled.py` | Guard, DNS/TLS/prefix setup, launch receipt, server process, 1 s socket guard, live-metadata compare (`:244-567`) |
| Guards | `R/bot-6875/prep/guards-6875/` (`assert-runtime.ps1`, `observe-runtime.ps1`, pinned in `pins.json`) | Read-only firewall, process and socket reads; `-StopOwned` kills only the owned `deadworks.exe` |
| Receipt writer | `/var/tmp/deadlock-scratch/n5c/run160/r3wait.sh` and `r3-evidence.sh` | Writes `rename-`/`launch-n1-process.json` when the launcher requests them |
| Checkpoint | `/var/tmp/deadlock-scratch/n5c/run160/cp.sh` | Replica-run first-row checks at game 40 s; aborts on failure; re-applies the global hold |
| Stop monitor | `/var/tmp/deadlock-scratch/n5c/mon183.sh` (replica rules), `stop166.sh` (game time only) | Owned stop at a game-time bar |

The tooling worktree `R/_scratch/n5-lr-ab-prep` is a git worktree at `206ef04`, clean; the launcher refuses to run if its HEAD differs from the plan's `toolingCommit` or it is dirty (`paired-runs.py:152`). The brief called these scripts untracked; they are tracked.

## 3. Variables used below

```bash
R=/mnt/c/Users/{username}/source/context/2026.11.24-18.08_deadlock-bot-mod-v1
N5C=/var/tmp/deadlock-scratch/n5c
RW='C:\Users\{username}\source\context\2026.11.24-18.08_deadlock-bot-mod-v1'
COMMIT=<bridge commit in the R/bot repository>          # must contain tests/TargetChoice.Tests
C7=${COMMIT:0:7}
BRIDGE_DLL_WIN='<Windows path of the built native DLL, outside the server tree>'
FALLBACK_AUTH="n1 ruling 2026.11.30 05:48 (mail 2026.11.30-05.48.51_claude-command-1_3253870.md): allowFallbackBuildMismatch for headless 6883 runs; live 6889; clientJoinSupported false"
```

The fallback text is copied verbatim from `stage_next2.sh:7`. It says 6889; live now reads 6890. The text is a provenance string only and the check does not read it.

## 4. Environment for the two runs

### How the Valve AI flag is set

The flag is the match-wide `Bots.AiEnabled`, which is off by default on a server without a matchmaking lobby (`FirstBot.ObserveFixture.cs:57-63` comment).

For **run 184 (AI off, our bot drives)**, the leash fixture seats the bots and calls `Bots.SetAiEnabled(false)` when `N5_LEASH_NATIVE_AIM` is not 1 (`FirstBot.LeashingFixture.cs:69`). `LeashAiGuard` then reads back `aiByte` and `citadel_solo_bot_match` every 5 s, prints `N5_LEASH_AI_GUARD {...}` to the server log, and quits the server if either is on (`LeashAiGuard.cs:34-46`, called from `FirstBot.cs:402`).

For **run 185 (AI on, we observe)**, the observe fixture adds twelve Infernus bots with the same native add call, owns none of them, and makes one `Bots.SetAiEnabled(true)` call with a logged readback `observe-ai-enabled` (`FirstBot.ObserveFixture.cs:64-74`, `:99`). It refuses to run if any leash, lane or probe fixture is enabled (`:78-79`).

### How bots are seated

| Variable | Run 184 | Run 185 | Read at |
|---|---|---|---|
| `N5_LEASHING_SLICE` | `1` (leash fixture) | `0` | `FirstBot.cs:95`, `LeashingNativeController.cs:26` |
| `N5_PROBE_AUTOSTART` | `1` (triggers the fixture) | `0` (else the observe fixture refuses) | `FirstBot.cs:405`, `FirstBot.ObserveFixture.cs:78` |
| `N5_LANE_AUTOSTART` | `0` | `0` | `FirstBot.cs:96` |
| `N5_OBSERVE_FIXTURE` | unset | `1` | `FirstBot.ObserveFixture.cs:18` |
| `N5_OBSERVE_FIXTURE_SEATS` | unset | `12` (unset also means 12; `0`, `1`, `2` are the other choices) | `src/Utility/ObserveFixtureSeats.cs:2-24` |
| `N5_M1_SIX_V_SIX` | `1` from the `6v6` profile (12 actors) | `1` | `LeashingFixture.cs:32`, stager `:28` |
| `N5_LEASH_NATIVE_AIM` | `0` (AI off) | `0` (inert without the leash) | `LeashAiGuard.cs:8` |
| `N5_LEASH_TEAM2_EXECUTOR` / `TEAM3` | `ours` / `ours`; AI off is match-wide, so a `valve` team would stand idle (inference, not tested) | `valve` / `valve` | `runtime-settled.py:61-64` |
| `N5_LEASH_TEAM2_PERSONA` / `TEAM3` | `leash-aggressive` / `leash-cautious` | unset | `LeashingFixture.cs:35` |
| `N5_LEASH_TRACE_FILE` | `RW\bot\logs\<label>-leash-trace.jsonl` | unset | snapshot mode injects no trace file, persona or executor; the plan is the only source (`n5-guard-outcomes.md:24`) |
| `N5_NATIVE_BRAIN_OBSERVE` | optional; its rows with the Valve AI off are **UNVERIFIED** | `1` (aim telemetry) | `NativeBrainObserver.cs:19` |
| `N5_RUN_SECONDS` | `600` | `600` | FirstBot quits cleanly at this game time (`FirstBot.cs:377-395`) |
| `N1_NATIVE_BRIDGE` | `1` | `0` (same bundle, loader idle) | not implemented anywhere yet |
| `N1_NATIVE_BRIDGE_DLL` | `$BRIDGE_DLL_WIN` (Windows form; WSLENV passes it without translation) | unset | not implemented anywhere yet |

Run 185 reuses the flag set of run 159, the most recent pure-Valve reference (`R/_scratch/n5-run159/attempt-REF-6v6-2026.11.28-22.47.13/composition.json`), plus the seat count and the run length.

The stager sets every `N5_*` key it does not receive as an argument to `0` (`make_ref_attempt_6883_ctl.py:92-94`). Run 167 failed to seat for exactly that reason (`n5-guard-outcomes.md:22`). Pass every `N5_*` key above explicitly. Keys with other prefixes (`N1_`, `N4_`, `N7_`) are not zeroed.

## 5. Procedure

### Step 1. Build, bundle and stage a HELD attempt (one command per run)

The stager builds from a fresh detached worktree of `R/bot` at `$COMMIT` with `/home/{username}/.local/bin/dotnet build FirstBot -c Release -p:NuGetAudit=false -p:DeadworksManagedDir=<6883 managed>` (`:13`, `:44-47`), requires 0 errors and 0 warnings (`:50-56`), runs `tests/TargetChoice.Tests` (`:57-58`), copies 9 files into `R/_scratch/n5c-run92-bundle/bundle-<c7>-6883` (`:23`, `:59-62`), and writes `R/_scratch/n5-run<N>/attempt-<KIND>-<profile>-<stamp>/` containing `HOLD.json`, `plan.json`, `plan.sha256`, `release.json`, `composition.json` and template copies of `READY.json` and `post-landing-non-firewall.json` (`:63-101`). It never releases. The plan's mode is always `observe`, its executors `valve`/`valve` (`:70-71`); the real executors travel in `nativeFlags`, as in runs 165-183.

Run 184:

```bash
cd $N5C
N5_STAGE_KIND=BRIDGE N5_STAGE_CONTROL=1 N5_STAGE_TIMESCALE=1 N5_STAGE_FALLBACK_AUTH="$FALLBACK_AUTH" \
python3 make_ref_attempt_6883_ctl.py 184 6v6 $COMMIT \
  "<go authority text: who said go, when>" "run 184 = native bridge smoke on $C7; Valve AI off; our bot drives; 600 game s" \
  N5_LEASHING_SLICE=1 N5_PROBE_AUTOSTART=1 N5_LANE_AUTOSTART=0 N5_LEASH_NATIVE_AIM=0 \
  N5_LEASH_TEAM2_EXECUTOR=ours N5_LEASH_TEAM3_EXECUTOR=ours \
  N5_LEASH_TEAM2_PERSONA=leash-aggressive N5_LEASH_TEAM3_PERSONA=leash-cautious \
  "N5_LEASH_TRACE_FILE=$RW\\bot\\logs\\run184-BRIDGE-6v6-$C7-6883-1x-leash-trace.jsonl" \
  N5_RUN_SECONDS=600 N1_NATIVE_BRIDGE=1 "N1_NATIVE_BRIDGE_DLL=$BRIDGE_DLL_WIN" \
  > run160/stage184.log 2>&1; tail -1 run160/stage184.log
```

`N5_STAGE_CONTROL=1` empties the stager's brain-on refusal list (`:38`); without it the stager refuses `N5_LEASH_NATIVE_AIM=0` with `ours` executors (`:31`, `:41-42`). The label becomes `run184-BRIDGE-6v6-<c7>-6883-1x` (`:69`).

Run 185 (same `$COMMIT`, so the same build):

```bash
cd $N5C
N5_STAGE_TIMESCALE=1 N5_STAGE_FALLBACK_AUTH="$FALLBACK_AUTH" \
python3 make_ref_attempt_6883_ctl.py 185 6v6 $COMMIT \
  "<go authority text>" "run 185 = pure-Valve benchmark on $C7 (Valve AI on, observe only); aim comparison with 184; 600 game s" \
  N5_NATIVE_BRAIN_OBSERVE=1 N5_OBSERVE_FIXTURE=1 N5_OBSERVE_FIXTURE_SEATS=12 \
  N5_VALVE_REPLICA=1 N5_VALVE_REPLICA_EXACT_INPUTS=1 N5_NATIVE_OBSERVE_EXTRA=1 N5_NATIVE_LANE_MARKERS=1 \
  N7_VALVE_PICK_LOS=1 N7_VALVE_EXACT_LANE_PATHS=1 N4_SAMPLER_IDENTITY_CHECK=1 \
  N5_PROBE_AUTOSTART=0 N5_LANE_AUTOSTART=0 N5_LEASHING_SLICE=0 N5_RUN_SECONDS=600 N1_NATIVE_BRIDGE=0 \
  > run160/stage185.log 2>&1; tail -1 run160/stage185.log
```

`N5_STAGE_CONTROL` stays unset, so the stager enforces brain-on values (`N5_LEASH_NATIVE_AIM=0`, executors `valve`). The second run reuses the bundle folder because it already exists (`:60`).

Why `6v6` with `N5_RUN_SECONDS=600`: the `6v6` profile gives both runs the same 12 seats, the extra overrides the 3000 s game stop in `nativeFlags` (`:87`, `:94`), and `durationSeconds` stays at 3000, which `paired-runs.py:128-130` requires for the `reference-pure-valve` experiment. The wall backstop is then 3000/0.6+300 = 5300 s (`wall_backstop.py:9-13`); the game clock is what ends the run.

### Step 2. Place the native DLL and, if needed, the loader assembly

Keep the native DLL **outside** the server tree and give its absolute Windows path in `N1_NATIVE_BRIDGE_DLL`. The DLL is then not part of the swap or the bundle, and nothing under `bot/server` changes for it. Whether Deadworks tolerates a native DLL inside `managed/plugins/` was not checked. **UNVERIFIED**

If the loader is a class inside the FirstBot assembly deriving `N5PluginBase`, nothing more is needed: it ships in `FirstBot.dll`. If it is a separate assembly, the stager will not bundle it (`:23`). Copy it into the bundle folder and add it to the plan, then re-stamp the plan hash that the launcher checks (`paired-runs.py:154`):

```bash
A=$(ls -d $R/_scratch/n5-run184/attempt-BRIDGE-6v6-* | tail -1)
B=$R/_scratch/n5c-run92-bundle/bundle-$C7-6883
cp <worktree>/<LoaderProject>/bin/Release/net10.0/<Loader>.dll $B/
python3 - "$A/plan.json" "$B" <<'PY'
import json,sys,hashlib
from pathlib import Path
p=Path(sys.argv[1]);b=Path(sys.argv[2]);plan=json.loads(p.read_text())
plan['bundle']['files']={f.name:dict(bytes=f.stat().st_size,sha256=None) for f in sorted(b.iterdir())}
p.write_text(json.dumps(plan,indent=2)+'\n')
(p.parent/'plan.sha256').write_text(hashlib.sha256(p.read_bytes()).hexdigest()+'\n')
PY
```

The bundle installer copies flat into `bot/server/game/bin/win64/managed/plugins/` with no subfolders (`paired_profile.py:79-86`). Files that were not already there are listed in `added-files.json` and moved out to the backup folder at restore (`fixed_swap_profile.py:71-75`). The bundle folder is shared with run 185, so both runs carry the loader. That is the "same build".

### Step 3. Pre-flight (critical files only; reads, no hashing)

```bash
cd $R
tasklist.exe 2>/dev/null | grep -ci deadworks                                   # expect 0
python3 -c "import json;print(json.load(open('bot/swap-state.json'))['phase'])"  # expect RESTORED
ls bot-swap.lock 2>/dev/null; ls -d bot/server-*-parked-* 2>/dev/null           # expect nothing
grep -h ServerVersion bot/server/game/citadel/steam.inf bot-6883/server/game/citadel/steam.inf   # 6868, 6883
ls bot-6883/server/game/bin/win64/deadworks.exe bot-6883/server/game/citadel/cfg/deadworks_mem.jsonc \
   bot-6883/server/game/bin/win64/managed/DeadworksManaged.Api.dll
python3 -c "import json;print(json.load(open('bot/runtime-hold.json'))['status'])" # expect lifted
git -C _scratch/n5-lr-ab-prep rev-parse --short HEAD; git -C _scratch/n5-lr-ab-prep status --porcelain  # 206ef04, empty
python3 -c "import json;print(json.load(open('$A/plan.json'))['toolingCommit'][:7])"                     # 206ef04
sha256sum /tmp/n5-6871-swap/scripts/lock-aware-launch.py | cut -c1-16           # 65fac11121fdb423
ls $A/HOLD.json _scratch/n5-HOLD.json                                          # both present until step 5
ls $A/QUEUE-EXIT.json $A/*-n1-process*.json 2>/dev/null                         # expect nothing (fresh attempt)
ls "$(wslpath -u "$BRIDGE_DLL_WIN")"                                           # run 184 only
df -h /mnt/c | tail -1                                                          # about 1.4 GB of logs per 10 min
```

Where each item comes from: the swap refuses an unrestored marker or a lock (`fixed-server-swap-6883.py:243-246`); the guard refuses a running server (`assert-runtime.ps1:34`); the runtime refuses an unlifted hold policy (`runtime-settled.py:263-264`); the launcher imports the `/tmp` lease module by pinned hash even for fixed-swap runs (`paired-runs.py:155-159`), and `/tmp` is RAM, so a reboot removes it; a stale receipt or `QUEUE-EXIT.json` broke run 161's retries (`n5-guard-outcomes.md:15`, `:17`). Run 183 wrote 1.4 GB to `bot/logs` in about 620 game seconds (measured from its files).

The firewall needs no separate step. The harness reads the exact-path inbound Block itself, read-only, twice: before the bundle install (`paired-runs.py:165-169`, receipt `bot/prep/<label>-install-guard.json`) and before launch (`runtime-settled.py:382-392`, receipt `bot/logs/<label>-guard.json`). A guard that finds no qualifying Block refuses (`assert-runtime.ps1:32`).

### Step 4. Go tokens (existing practice, not code)

For runs 182 and 183 the launch went ahead on n2's `N2-LAUNCH-OK <commit>` for that plan path and n1's first-hand process read (`to-claude/2026.11.30-11.09.00_claude-servitor-5_1716153.md:8`; `release.json` authority in the 183 attempt folder). The code checks only that `release.json` exists (`paired-runs.py:147-149`).

### Step 5. Release the holds, start the companions, launch

Run from `$R`; `dispatch_b.py` uses the current directory as the project root (`:3`). Pattern from `carry-2026.11.30/chain158.sh:14-26`. Run the first three lines, write the monitor (the heredoc block below), then run the rest.

```bash
cd $R
N=184; A=$(ls -d $R/_scratch/n5-run$N/attempt-* | tail -1); LABEL=$(python3 -c "import json;print(json.load(open('$A/plan.json'))['label'])")
T=$(date +%Y.%m.%d-%H.%M.%S)
mv $A/release.json $A/release.superseded-$T.json
python3 -c "import json;open('$A/release.json','w').write(json.dumps({'authority':'<N2-LAUNCH-OK text and time>','product':'$COMMIT'}))"
mv $A/HOLD.json $A/HOLD-released-$T.json                                         # launch_hold.py:11 release by rename
[ -f _scratch/n5-HOLD.json ] && mv _scratch/n5-HOLD.json _scratch/n5-HOLD-released-$T.json
nohup bash $N5C/run160/r3wait.sh $A $N > $N5C/run160/r3wait$N.log 2>&1 &           # writes rename/launch receipts on request
nohup bash $N5C/mon$N.sh > $N5C/run160/mon$N.out 2>&1 &                            # game-time backstop, below
nohup python3 -u $N5C/dispatch_b.py $A > _scratch/n5-run$N/dispatch.log 2>&1 &
```

For run 185, also start the existing first-row checkpoint, which fits a pure-Valve plan with run 159's flags: `nohup bash $N5C/run160/cp.sh $A bot/logs/$LABEL > $N5C/run160/cp$N.log 2>&1 &`. Do **not** start `cp.sh` for run 184: it would abort the run (section 6, item 9). `cp.sh` also writes the global hold back when the server comes up (`cp.sh:5-7`); that is intended.

The game-time backstop (`mon184.sh` / `mon185.sh`), modelled on `stop166.sh:3-6` and `mon183.sh:5`, without the replica rules:

```bash
cat > $N5C/mon$N.sh <<EOF
#!/bin/bash
cd $R
P=bot/logs/$LABEL
while true; do
  [ -f $A/QUEUE-EXIT.json ] && exit 0
  g=\$(python3 $N5C/speed.py \$P 2>&1 | grep -o '\->[0-9.]*' | head -1 | tr -d '\->')
  [ -n "\$g" ] && python3 -c "import sys;sys.exit(0 if float('\$g')>=660 else 1)" && break
  sleep 5
done
powershell.exe -NoProfile -ExecutionPolicy Bypass -File '$RW\_scratch\n5-lr-ab-prep\scripts\observe-recording.ps1' -ExpectedExecutable '$RW\bot\server\game\bin\win64\deadworks.exe' -BaseObserver '$RW\_scratch\n5-lr-ab-prep\scripts\observe-runtime.ps1' -StopOwned 2>&1 | tr -d '\r' | grep -o '"stopped":\[[0-9]*\]'
echo "stopped game>=660 at \$(date +%T) by backstop" >> _scratch/n5-run$N/STOPPED.txt
EOF
```

The bar is 660 s so that FirstBot's own clean quit at 600 s comes first. Run 182's monitor fired about 150 game seconds late (`_scratch/n5c-endreason182.txt`), so treat this only as a backstop.

What happens after `dispatch_b.py` starts, in order:

1. It waits for `bot/swap-state.json` to read `RESTORED` (`dispatch_b.py:5-9`), then runs `paired-runs.py --launch-plan $A/plan.json --firewall-evidence _scratch/n5-run52-fixed-swap/firewall-pre-swap.json --n1-release $A/release.json --announcement $A/release.json --l4-signature bot/prep/paired-runtime-2026.11.26-23.01.54/l4-signature.txt`, logging to `$A/launcher.log` (`:13-14`).
2. The launcher checks for holds (`paired-runs.py:140`), waits until the marker has read `RESTORED` for 30 s (`:142`, `swap_settle.py:10-25`), and validates the role and duration (`:144`), the attempt files (`:145-149`), the static firewall evidence (`:150-151`), the tooling pin (`:152`), the signature (`:153`) and the plan hash (`:154`).
3. **Swap in.** `launch_scope` enters the swap (`paired-runs.py:161`, `fixed_swap_profile.py:58`). The swap takes an exclusive flock on `R/bot-swap.gate` (`fixed-server-swap-6883.py:169-175`), writes `R/bot-swap.lock`, and, before the first rename, writes `$A/rename-n1-process.requested.json`, mails n1 and waits for `$A/rename-n1-process.json` no older than 60 s (`fixed_swap_profile.py:23-40`, `:54`). `r3wait.sh` writes it (`run160/r3wait.sh:10-12`). The swap also runs its own process check, no older than 5 s, before each rename (`fixed-server-swap-6883.py:189-196`). It renames `bot/server` to `bot/server-6868-parked-<transaction>`, then `bot-6883/server` to `bot/server`, and checks the versions and the presence of the critical files (`:249-273`, `:232-238`). The marker reads `SWAPPED-COMPLETE`.
4. The fresh firewall and process guard runs (`paired-runs.py:165-169`). The bundle is installed into `bot/server/game/bin/win64/managed/plugins/`, with a backup in `bot/prep/<label>-bundle-backup` (`:170`, `paired_profile.py:79-86`).
5. `runtime-settled.py 3000 <label> --mode snapshot` runs (`paired-runs.py:171`; `observe` maps to `snapshot` at `:119-121`). It checks the guard pins, staging, build parity, the hold policy and that the source is clean (`runtime-settled.py:255-269`). It sets the file and run variables (`:282-283`), applies the plan's `nativeFlags` last (`:303-304`), and forwards every `nativeFlags` key, `N1_*` included, through `WSLENV` (`:309-310`). It runs the firewall/process guard (`:382-392`), records live metadata (`:393-394`), resolves Windows DNS and fetches the TLS chain and the RIPEstat AS32590 prefixes (`:410-421`; these are outbound reads the harness has always made). It requests the launch receipt (`:460-462`), checks the hold one last time (`:463-465`) and starts the server (`:466`).

The server command line, exactly as run 183 recorded it (`bot/logs/run183-...-manifest.json` `argv`; built at `runtime-settled.py:312-321`, `outcome_recording.py` `pin_flags`):

```
R\bot\server\game\bin\win64\deadworks.exe -dedicated -console -nomaster -insecure -allow_no_lobby_connect -ip 127.0.0.1 -port 27067 +ip 127.0.0.1 +sv_lan 1 +hostport 27067 +sv_hibernate_when_empty 0 +sv_matchmaking_enabled 0 +spec_replay_enable 0 +citadel_upload_replay_enabled 0 +citadel_upload_metadata_enabled 0 +citadel_send_gc_match_info_s 0 +host_timescale 1 +tv_enable 0 +tv_enable1 0 +tv_enable_dynamic 1 +tv_port 27068 +tv_maxclients 0 +tv_maxclients_relayreserved 0 +tv_autorecord 0 +tv_citadel_auto_record 0 +tv_broadcast 0 +tv_broadcast1 0 +tv_advertise_watchable 0 +tv_dispatchmode 0 +tv_record_immediate 1 +tv_delay 0 +tv_transmitall 1 +tv_snapshotrate 20 +tv_include_usercommands 1 +tv_enable_delta_frames 1 +tv_relayvoice 0 +tv_window_size 40 +map dl_midtown +tv_enable 1 +tv_status
```

Do not run that line by hand. The harness's guards, receipts and restore exist only on the `dispatch_b.py` path.

### Step 6. Confirm the server is up, isolated and doing the right thing

All reads. `L=bot/logs/$LABEL`.

| Check | Command | Expect | Source |
|---|---|---|---|
| One owned server | `tasklist.exe \| grep -i deadworks` | exactly 1 | `cp.sh:5` |
| Swap active | `python3 -c "import json;print(json.load(open('bot/swap-state.json'))['phase'])"` | `SWAPPED-COMPLETE` | `fixed-server-swap-6883.py:273` |
| Guard passed | `python3 -c "import json;print(json.load(open('$L-manifest.json'))['guard']['passed'])"` | `True` | `runtime-settled.py:390-392` |
| Running | same file, key `outcome` | `running` | `:439` |
| Socket guard | `grep -c '"unexpected": \[\]' $L-sockets.jsonl` vs `wc -l` | every sample empty | `:519-524`; a non-empty sample stops the run |
| Plugins loaded | `grep -ac 'Loaded plugin' $L-server.log` | 20 on run 183 | `cp.sh:21` |
| Game running | `grep -a GameInProgress $L-server.log \| head -1`; `python3 $N5C/speed.py $L` | a row; ratio near 1.0 | `ready_b.py:13`, `speed.py` |
| AI off (184) | `grep -a 'N5_LEASH_AI_GUARD' $L-server.log \| tail -1` | `"aiByte":false`, `"passed":true` every 5 s | `LeashAiGuard.cs:43` |
| Seated (184) | `grep -ac 'N5_LEASH_REGISTER' $L-server.log` | 12 | `ready_b.py:10-13` |
| AI on, seated (185) | `grep -a 'observe-ai-enabled\|observe-fixture-roster' $L-server.log \| tail -2` | `observed:true`; `complete:true, actors:12, owned:0` | `FirstBot.ObserveFixture.cs:72`, `:109` |
| Bridge loaded (184) | a load row printed by the loader | define one (for example `N1_NATIVE_BRIDGE_LOAD {...}` with DLL path, ABI version and status) | **UNVERIFIED**, not implemented |

Isolation comes from the user's exact-path inbound Block on `R\bot\server\game\bin\win64\deadworks.exe`, not from the bind flags; the server binds wildcard (`runtime-settled.py:334`, `bot/runtime-hold.json` `observedBind`).

### Step 7. Where logs land

Everything is under `R/bot/logs/<label>-*`: `manifest.json` (everything, including `effectiveN5`, `effectiveWSLENV`, `argv`, guard, outcome), `server.log` (console), `evidence-completions.jsonl` and `.diagnostics.log` (plugin journal; `N5_NATIVE_BRAIN_OBSERVE`, `N5_CLOCK_READBACK`), `frame-costs.jsonl`, `snapshots.jsonl`, `leash-trace.jsonl` (leash only), `perception-audit.jsonl`, `guard.json`, `guard-output.log`, `sockets.jsonl`, `socket-list.json`, `live-before.json`, `live-after.json`, `dns-allowed-names.json`, `valve-prefix-response.json`, `timing-receipts.jsonl`, `steam.inf`, `native-farming-evidence.json`, `comparison-exit.json`, `demo.json`, and `stop-owned.log` after an error stop (`runtime-settled.py:282`, `:385-394`, `:469`, `:522`, `:534-535`, `:558-563`; `paired-runs.py:175`, `:190`). The demo is copied to `R/bot/demos/<label>/recording.dem` (`outcome_recording.py:99-105`; run 183 mail `2026.11.30-11.22.12_codex-servitor-5_1820046.md:6`). The swap receipts go to `R/bot/swap-state.json` and `.history.jsonl`. Launcher, dispatcher and receipt logs go to the attempt folder `$A`, `R/_scratch/n5-run<N>/dispatch.log` and `$N5C/run160/`.

### Step 8. Stop cleanly

1. **Normal end.** At `N5_RUN_SECONDS` of game time FirstBot logs `run-ended`, flushes its audit, drains the evidence worker and quits the server (`FirstBot.cs:377-395`). The runtime then sees the process exit and records `outcome: exited` (`runtime-settled.py:531`). This drain is the only clean stop; it needs FirstBot loaded, which both runs have.
2. **Early stop (owned kill).** This is the stop the monitors use:
   ```bash
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$RW\_scratch\n5-lr-ab-prep\scripts\observe-recording.ps1" -ExpectedExecutable "$RW\bot\server\game\bin\win64\deadworks.exe" -BaseObserver "$RW\_scratch\n5-lr-ab-prep\scripts\observe-runtime.ps1" -StopOwned
   ```
   It calls `Stop-Process -Force` on the `deadworks.exe` whose path is exactly the isolated one and nothing else (`observe-runtime.ps1:5`, `:15`). The evidence drain is skipped.
3. **Abort through the launcher.** Send `kill -INT` to the `runtime-settled.py` child of `paired-runs.py --launch-plan`. Its error path runs the owned stop and records `stopped-error` (`runtime-settled.py:532-538`; `cp.sh:88`). `deadworks.exe` ignores SIGINT (`n5-guard-outcomes.md:20`).

Never stop the swap or the launcher process itself mid-run: the restore runs in the launcher's `finally` (step 9).

### Step 9. Restore the swap, and verify it

**Automatic.** When the runtime returns, `launch_scope` copies the backed-up plugin files back over the bundle, moves files the bundle added into the backup folder as `*.created-preserved` (`fixed_swap_profile.py:61-75`), and exits the swap context. The restore renames `bot/server` back to `bot-6883/server` and the parked tree back to `bot/server`, checks the versions, writes `RESTORED`, and renames the lock to `bot/swap-lock-<transaction>.restored.json` (`fixed-server-swap-6883.py:276-314`, `:329-337`). A restore failure records `RESTORE_FAILED` and raises (`:332-334`).

**Manual recovery** (only if the marker is not `RESTORED` and no launcher is running). This is the only swap action the command line allows; install is refused outside n5's leased context (`:349-357`):

```bash
cd $R && python3 bot-6883/prep/fixed-server-swap-6883.py --profile bot-6883/prep/swap-no-rehash-6883.json \
  --profile-sha256 777edbe61ec814c73ed2ddb1d6c37dc7b0ef0a05839711c1da210f1cedeb3627 --recover
```

It infers the topology from the marker and the folder identities, refuses foreign or ambiguous states, and needs a fresh process check (`:276-307`, `:340-346`).

**Verify restoration** (the same reads as pre-flight, plus the run outcome):

```bash
cd $R
python3 -c "import json;s=json.load(open('bot/swap-state.json'));print(s['phase'],s['transaction'])"   # RESTORED <tx>
ls bot/swap-lock-<tx>.restored.json; ls bot-swap.lock 2>/dev/null; ls -d bot/server-*-parked-* 2>/dev/null  # first only
grep -h ServerVersion bot/server/game/citadel/steam.inf bot-6883/server/game/citadel/steam.inf   # 6868, 6883
tasklist.exe | grep -ci deadworks                                                                   # 0
python3 -c "import json;m=json.load(open('bot/logs/$LABEL-manifest.json'));print(m['outcome'],m.get('serverExit'),m['liveUnchanged'],m.get('error'))"  # exited 0 True None
cat $A/QUEUE-EXIT.json; ls bot/prep/$LABEL-bundle-backup                                           # exit 0; backup present
```

`liveUnchanged` compares the size and mtime of three live files before and after; with `skipLaunchRehash` no hash is taken (`runtime-settled.py:79-85`, `:562-564`). A change raises `LIVE HASH OR METADATA CHANGED; PAUSE and mail n1`.

### Step 10. Between run 184 and run 185

Wait for run 184's `QUEUE-EXIT.json` and `RESTORED`. The dispatcher and the launcher's 30 s settle both wait on their own. Then repeat step 5 with `N=185`. The global hold that `cp.sh` re-applies is released in that step.

## 6. Hard-wired to the replica/leash modes: what the new loader needs

| # | File:line | What is fixed | Needed for the loader |
|---|---|---|---|
| 1 | `FirstBot.cs:95`, `:405`; `FirstBot.LeashingFixture.cs:69-75`; `LeashingNativeController.cs:138` | With the AI off, only the leash fixture seats bots, and FirstBot's controller drives every owned seat | A flag (for example honouring `N1_NATIVE_BRIDGE=1`) that keeps seating and `LeashAiGuard` but hands the seats' commands to the bridge; or the loader seats its own bots and prints an equivalent AI-off receipt |
| 2 | `runtime-settled.py:378-380` | Any class in `FirstBot/*.cs` deriving `DeadworksPluginBase` other than `N5PluginBase` refuses the launch | Derive the loader from `N5PluginBase`, or keep it out of the top level of `FirstBot/` |
| 3 | `make_ref_attempt_6883_ctl.py:23`, `:59-62` | The bundle is exactly 9 named files, built once per commit | Add the loader assembly (step 2), or extend `FILES` |
| 4 | `make_ref_attempt_6883_ctl.py:57` | The stager requires `tests/TargetChoice.Tests` | Base the branch on `3f7f431` or later |
| 5 | `make_ref_attempt_6883_ctl.py:92-94` | Unnamed `N5_*` keys are forced to `0` | Pass every `N5_*` key explicitly (section 4) |
| 6 | `make_ref_attempt_6883_ctl.py:31`, `:38`, `:41-42`, `:70-71` | The plan is always `observe` with `valve` executors; brain-off values need `N5_STAGE_CONTROL=1` | Use the env var; the plan's `executors` field then misstates who drives, and only `nativeFlags` is true |
| 7 | `paired-runs.py:105-113`, `:117`, `:124` | Only the modes `native-aim`, `leash` and `observe` exist, each tied to an executor pair | A `bridge` mode would need entries here; the `observe` route above avoids it |
| 8 | `paired-runs.py:126-130`, `:182-185` | Duration is checked against the experiment name; only four experiments skip the run-53 behavioural comparison | Keep `experiment=reference-pure-valve` (the stager's value) or add a new name to both lists |
| 9 | `run160/cp.sh:21-88` | The checkpoint requires `N5_NATIVE_BRAIN_OBSERVE` rows with replica fields and "purity" (no `N5_DIRECTION_COMMAND`, `N5_UTILITY_WINNER`, `SCHED_FORCED_GO`), else it sends SIGINT and does an owned stop | Do not run it on 184; write a bridge checkpoint |
| 10 | `mon183.sh:8-27` | Replica stop rules, including "no `N5_PROBE` trigger row by game 15 s" | Run 185 has no autostart trigger, so this would stop it at 15 s; use the game-time monitor in step 5 |
| 11 | `runtime-settled.py:20`, `:309-310`; `:445-459` with `native-env-6871.ps1:7-8`, `:27-29` | In the `leash`/`native-aim` harness modes the server gets only `ENV_KEYS` and the `N5_*` keys through the shim, so `N1_*` would be dropped; the `observe`/`snapshot` route forwards every `nativeFlags` key | Use the `observe` route (as above), or add `N1_NATIVE_BRIDGE*` to `ENV_KEYS` and let the shim pass `N1_*` |
| 12 | `runtime-settled.py:45-54`, `:340`, `:499-501`, `:529-530` | In harness leash modes the run stops unless `N5_LEASH_AI_GUARD` arrives at least every 35 s | Only matters if the leash harness mode is used |
| 13 | `runtime-settled.py:331`, `:404`; `digest` at `:23-31` | The only plugin identity recorded is `FirstBot.dll`, from the plan, not re-hashed | Record the loader and native DLL path, size and mtime in the manifest (no hashing) |
| 14 | `paired-runs.py:155-159` | A sha-pinned module in `/tmp` (RAM) is imported on every launch | Copy it to `/var/tmp` and repoint, or a reboot blocks launches |
| 15 | `make_ref_attempt_6883_ctl.py:84` vs `paired-runs.py:152` | The plan's tooling commit is read from `_scratch/n5-lr-observe-wt`; the launcher compares it with `_scratch/n5-lr-ab-prep` | Any harness edit must be committed and both worktrees moved together |
| 16 | `ready_b.py:3`, `:10-14` | READY needs `N5_LEASH_REGISTER` count equal to the fixture actors, and reads `-native-effective-environment.json`, which only the shim path writes | Run 183's `ready-watch.log` is empty; expect no `READY-NATIVE.json` on the observe route. **UNVERIFIED** whether it errors |
| 17 | `run160/r3-evidence.sh:13`, `:17` | The forbidden-path list omits `bot-6883\server` (but forbids `deadworks.exe` by name); the checker field names n1 | Fix the checker field per n2's 05:52 mail |
| 18 | `paired_profile.py:79-86` | The bundle installs flat into `managed/plugins/` | A native DLL in a subfolder is not supported; keep it outside the tree (step 2) |

## 7. Failure modes seen in recent runs

| Run | What happened | Cause | Fix or practice | Source |
|---|---|---|---|---|
| 93 | Swap rename `bot/server` to parked: `PermissionError`, 7 s after run 92's restore | A short-lived Windows handle on the just-restored tree (supported, not proven) | Swap rolled back cleanly; one retry; the launcher now waits 30 s after `RESTORED` | `archive/2026.11.27-16.14.26_claude-servitor-5_992856.md:11-15`; `swap_settle.py`; `paired-runs.py:142` |
| 158 | Aborted at game 40 s: `nativeFields` NULL on 300 of 300 think rows ("LaneObjective never read") | Build `ad5abff` lost the native reader (merge loss suspected) | Owned stop; swap restored; build withdrawn; re-ran known-good `189398e` as 159; `cp.sh` now also checks re-select rows and non-null `nativeFields`. Root-cause fix: **UNVERIFIED** (no mail found) | `archive/2026.11.28-22.46.42_claude-servitor-5_1219376.md:10-13`, `:21-22`; `2026.11.28-22.49.03_...:10-12`; `run160/cp.sh` diff vs `carry-2026.11.30/cp.sh` |
| 160 | Build-parity guard refused (live 6889, pinned 6883); no server | Steam updated the live client | Fresh plan copy with `allowFallbackBuildMismatch` (n1 05:48 ruling); guard code untouched | `n5-guard-outcomes.md:13`; `runtime-settled.py:184-191` |
| 161 | Try 1 and 3: `PermissionError` (EACCES) renaming `bot-6883/server` to `bot/server` | Open handle on `bot-6883/server/game/citadel/bin/win64`, holder not found; cleared after about 6 minutes | Swap rolled back; `lockwatch161.sh` probed the folder rename and relaunched when it cleared; no permission or ACL change | `to-claude/2026.11.30-05.52.11_...:10-12`; `2026.11.30-05.59.29_claude-servitor-5_3292032.md:12-15`; `n5-guard-outcomes.md:14` |
| 161 | Try 2: launcher refused a stale rename receipt (over 60 s) | Receipt and request files left by try 1 | Move `*-n1-process*.json` and `QUEUE-EXIT.json` aside before any relaunch | `n5-guard-outcomes.md:15`, `:17`; `fixed_swap_profile.py:31-39` |
| 163-168 | Global hold refused a launch; SIGINT to the server ignored | `cp.sh` re-applies the hold at server start | Rename the hold before launch; stop with `-StopOwned` | `n5-guard-outcomes.md:20` |
| 167 | No bots seated | Stager zeroed `N5_PROBE_AUTOSTART`; trace file and personas absent in snapshot mode | Pass every key explicitly; per-key checklist | `n5-guard-outcomes.md:22-24` |
| 168 | False stop by the monitor | The monitor grepped the server log; `N5_PROBE` rows live in the diagnostics log | Grep the journal, not the console | `n5-guard-outcomes.md:26` |
| 169, 181 | Endpoint guard stop at about game 2 s on an Akamai/CDN `:443` address | Address outside the allowed DNS set and re-resolution | Guard untouched; restage under the next run number | `n5-guard-outcomes.md:27`, `:37`; `_scratch/n5c-guard181.txt` |
| 182 | Monitor fired at game 687 s instead of 540 s | The monitor's slow loop (inference) | Cut scoring at the bar; use the game-clock quit (`N5_RUN_SECONDS`) as the primary stop | `_scratch/n5c-endreason182.txt` |

## 8. Post-run checklist (critical files only)

1. `bot/swap-state.json` reads `RESTORED`; `bot/swap-lock-<tx>.restored.json` exists; `R/bot-swap.lock` is absent; there is no `bot/server-*-parked-*` folder.
2. `bot/server` `steam.inf` reads 6868 and `bot-6883/server` reads 6883; `bot-6883/server/game/bin/win64/deadworks.exe` exists.
3. `bot-6883/server/game/bin/win64/managed/plugins/` lists the same names as before the run; added files sit in `bot/prep/<label>-bundle-backup/*.created-preserved`.
4. Zero `deadworks.exe` processes.
5. Manifest: `outcome` `exited`, `liveUnchanged` `true`, `error` absent; `guard.passed` `true`; every socket sample has empty `unexpected`.
6. Run 184: the last `N5_LEASH_AI_GUARD` row reads `passed:true, aiByte:false`; the bridge's own load and shutdown rows are present (define them first).
7. Run 185: `observe-ai-enabled observed:true`; roster `complete:true, actors:12, owned:0`.
8. The run number is spent once the server process has started, even on an abort (`archive/2026.11.28-22.49.03_claude-servitor-5_1225833.md:11`). The next free number is 186.

## 9. Not verified here

1. Whether Deadworks loads or rejects a native DLL placed in `managed/plugins/`.
2. How the native DLL is built and deployed from WSL.
3. Whether the `ours` executor still runs on 6883 at `3f7f431`. Brain-off (option B) runs were last on 6882 (`make_b_attempt.py:12-22`).
4. Whether `N5_NATIVE_BRAIN_OBSERVE` produces useful aim rows with the Valve AI off, which matters for comparing 184 with 185 on the same metric.
5. Why run 183's monitor reported `"stopped":[]` while the manifest shows `exited 0` at game about 621 s (`run160/mon183.out`).
6. That the user's inbound Block rule is still present. The harness reads it at launch; this runbook did not query the firewall.
