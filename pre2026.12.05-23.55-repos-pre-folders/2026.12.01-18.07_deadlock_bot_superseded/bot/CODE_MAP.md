# Code map (handover; first-party, for n2 review)

Repo: `code/` (fresh local clone, all 510 branches, `origin` removed, nothing pushed). HEAD = `n1/native-bridge-3f7f431` (bb8d7f0). The run 183 build is `n6/front-drop-up-r40` (3f7f431), NOT this branch. Run 182 was the last completed run; 183 never finished.

## What does NOT work / is NOT shown (read first)
- Rule A (replica agrees with Valve's brain): NOT SHOWN.
- In the CONTROL runs, Valve's native brain drives AIM, and our movement executor (Delegation) executes the replica's movement. Our own aim motor has never driven a CONTROL run (see Aim).
- Test counts below are offline unit tests (supported: the code matches our reading of the decode). They are not in-game results (tested live).

## 1. Pure replica (decoded Valve brain as plain C#, no game API): `code/src/Utility/ValveReplica/` (51 files)
Schedule: ValveScheduleLadder.cs, ValveSchedules.cs, ValveScheduler.cs, ValveBrainDisabledGate.cs. Lane: ValveDirector.cs, ValvePushLane.cs, ValveObjectives.cs, ValveLaneNodes.cs, ValveLanePathTable.cs, ValveGroundDrop.cs. Retreat/zipline: ValveRetreat.cs, ValveSafeSpotScore.cs, ValveZiplineFinder.cs, ValveZiplineTasks.cs, ValveZipFromBase.cs. Targeting: ValveTargeting.cs, ValvePickLos.cs, ReplicaEnemyState.cs. Aim/gun model: ValveAim.cs, ValveGun.cs. Shop/abilities/idols: ValveShopAndAbilities.cs, ValveAbilityRule.cs, ValveIdolAssignment.cs, ValveReturnIdol.cs. Verification: ValveShadow.cs, ValveReplay.cs, ValveReplayHost.cs, ValveRowContract.cs. Tests: `code/tests/TargetChoice.Tests` (1,865 cases on the 183 build).

## 2. Game-side host (reads the engine, feeds the pure layer): `code/FirstBot/`
NativeBrainObserver.cs, NativeFieldReader.cs, NativeCandidateInventory.cs, NativeFrontDrop.cs, NativePickLos.cs, ValveReplicaFlag.cs (shadow flags), ReplicaControl.cs (CONTROL flags and plan application).

## 3. Executors (our code, not Valve's)
- Movement: `FirstBot/Decision/Motor/GoalDelegationAdapter.cs`, `FirstBot/LeashingNativeController.Delegation.cs` (our homebrew pathing and delegation).
- Aim: `FirstBot/Decision/Motor/ValveAimMotor.cs`, `FirstBot/LeashingNativeController.BAim.cs`, `FirstBot/LeashingNativeController.NativeAim.cs`, `FirstBot/ValveAimResearchAdapter.cs`; flag N5_B_AIM (default OFF). Tests: `code/tests/BAim.Tests` (25 cases). Head chance and shot error are unauthored guesses (decode says UNKNOWN). Aim is not under REPLICA_CONTROL.
- Seating: `src/Utility/ValveReplica/ReplicaSeating.cs`, ReplicaBypassEnv.cs. CONTROL is refused unless native AI stays on (N5_LEASH_NATIVE_AIM=1), so CONTROL on our aim needs a seating change that is not built.

## 4. Branch pointers (heads at clone time)
n1/native-bridge-3f7f431 bb8d7f0 (HEAD) | n1/native-bridge a9a5803 | n1/aim-reconstruct eac6877 | n1/move-reconstruct ab79a34 | n6/front-drop-up-r40 3f7f431 (183) | n6/goal-resend-r40 3bb9578 | n6/zip-interrupt-gate e2300ba | n6/retreat-zip 40a1370. Other groups: n4-* (feature branches), n5/n7/n8/n9 (per-agent work), integration.
