# Code map r4 (handover; replaces CODE_MAP-r3.md, CODE_MAP-r2.md and CODE_MAP.md, which now live in repos/2026.12.01-18.07_deadlock_bot_superseded/bot/)

Repo: `code-r2/` (fresh local clone built by fetching every local branch except one; `code/` is the earlier clone and is not the one to hand over). No remote, nothing pushed, no history rewritten, nothing deleted. HEAD = `n1/native-bridge-3f7f431` (bb8d7f0).

## Branch omitted, and why
`n8/phase-native-facts-6875` (e36e462) is NOT in `code-r2`. n2's scan found on it 26 raw objdump `.asm` files and verbatim Valve game data (`heroes.vdata`, `bot_difficulty.vdata`), which the handover must not carry. Objects reachable only from that branch were never fetched. The proof is in the mail that accompanies this file.

## What does NOT work / is NOT shown (read first)
- Rule A (replica agrees with Valve's brain): NOT SHOWN.
- Who drives the bots in the CONTROL runs: our adapter (`FirstBot/Decision/Motor/GoalDelegationAdapter.cs`) chooses goals and issues native move orders; Valve's native movement executor and native aim drive the bots. The adapter's own header says so: "Owns requests and cadence only. Valve's movement executor owns path finding, stick values/keys, view, traversal and recovery" (`GoalDelegationAdapter.cs:33-34` at 40a1370, read from the code). Our aim motor (`ValveAimMotor.cs`) has never driven a CONTROL run.
- Run 183 (commit 3f7f431) FINISHED: runtimeExit 0, gateExit 0. Its front drop was scored by n2 at 18.1% and FAILS; the run is not fully scored. Runs 184 to 187 exist (as reported by n1 and n2; I have not read their scoring). Last completed run overall: 187 (6b57a8a, on `n1/move-reconstruct`; that branch head is now ab79a34). Last completed CONTROL run: 183. Last fully scored run: 182 (commit 40a1370).
- `e2300ba` (ZIPLINE_CONDITION_ALIGN, branch `n6/zip-interrupt-gate`) is NOT accepted. The zipline fix that ran is ASSUMED20_ZIPLINE on 40a1370 (run 182).
- Test counts below are offline unit tests (supported: the code matches our reading of the decode). They are not in-game results (tested live).

## 1. Pure replica (decoded Valve brain as plain C#, no game API): `code-r2/src/Utility/ValveReplica/` (51 files)
Schedule: ValveScheduleLadder.cs, ValveSchedules.cs, ValveScheduler.cs, ValveBrainDisabledGate.cs. Lane: ValveDirector.cs, ValvePushLane.cs, ValveObjectives.cs, ValveLaneNodes.cs, ValveLanePathTable.cs, ValveGroundDrop.cs. Retreat/zipline: ValveRetreat.cs, ValveSafeSpotScore.cs, ValveZiplineFinder.cs, ValveZiplineTasks.cs, ValveZipFromBase.cs. Targeting: ValveTargeting.cs, ValvePickLos.cs, ReplicaEnemyState.cs. Aim/gun model: ValveAim.cs, ValveGun.cs. Shop/abilities/idols: ValveShopAndAbilities.cs, ValveAbilityRule.cs, ValveIdolAssignment.cs, ValveReturnIdol.cs. Verification: ValveShadow.cs, ValveReplay.cs, ValveReplayHost.cs, ValveRowContract.cs. Tests: `tests/TargetChoice.Tests` (1,865 cases on commit 3f7f431).

## 2. Game-side host (reads the engine, feeds the pure layer): `FirstBot/`
NativeBrainObserver.cs, NativeFieldReader.cs, NativeCandidateInventory.cs, NativeFrontDrop.cs, NativePickLos.cs, ValveReplicaFlag.cs (shadow flags), ReplicaControl.cs (CONTROL flags and plan application).

## 3. Our adapters and motors
- Movement requests: `FirstBot/Decision/Motor/GoalDelegationAdapter.cs`, `FirstBot/LeashingNativeController.Delegation.cs`. They decide the goal and when to re-send; Valve's native executor performs the movement.
- Aim motor (not used in CONTROL runs): `FirstBot/Decision/Motor/ValveAimMotor.cs`, `LeashingNativeController.BAim.cs`, `LeashingNativeController.NativeAim.cs`, `ValveAimResearchAdapter.cs`; flag N5_B_AIM (default OFF). Tests: `tests/BAim.Tests` (25 cases). Head chance and shot error are unauthored guesses (decode says UNKNOWN).
- Seating: `src/Utility/ValveReplica/ReplicaSeating.cs`, ReplicaBypassEnv.cs. CONTROL is refused unless native AI stays on (N5_LEASH_NATIVE_AIM=1); CONTROL on our aim would need a seating change that is not built.

## 4. Branch pointers (heads at clone time)
n1/native-bridge-3f7f431 bb8d7f0 (HEAD) | n1/native-bridge a9a5803 | n1/aim-reconstruct eac6877 | n1/move-reconstruct ab79a34 | n6/front-drop-up-r40 3f7f431 (commit run 183 used) | n6/goal-resend-r40 3bb9578 | n6/retreat-zip 40a1370 | n6/zip-interrupt-gate e2300ba (NOT accepted). Other groups: n4-* (feature branches), n5/n7/n8/n9 (per-agent work; n8's `phase-native-facts-6875` omitted), integration.
