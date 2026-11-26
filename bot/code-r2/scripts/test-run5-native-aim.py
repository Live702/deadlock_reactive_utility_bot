"""Source/channel boundary checks only: no engine invocation or native-success claim."""
from pathlib import Path
r=Path(__file__).resolve().parents[1]
source=(r/'FirstBot/LeashingNativeController.NativeAim.cs').read_text()
hook=source.split('internal static void ApplyNativeInput(',1)[1].split('private static void ObserveNativeActions(',1)[0]
for forbidden in ['Viewangles!.X=','Viewangles.X=','brain.ApplyMovement(','.Motor.Apply(','proof.Allows(']:assert forbidden not in hook,forbidden
assert 'ValveAimResearchAdapter.ComposeNative(command,world)' in hook
assert 'Viewangles' not in hook
target=source.split('private static void SetNativeEnemy(',1)[1].split('private static bool ApplyNativeAim(',1)[0]
assert 'NativeAdapter.TickTarget(pawn,chosen)' in target
null_branch=target.split('if(chosen==null)',1)[1].split('var receipt=NativeAdapter.TickTarget',1)[0]
assert 'return;' in null_branch and 'status="no-choice -> native free"' in null_branch
assert 'SetEnemy(' not in null_branch and 'TickTarget(' not in null_branch
assert 'PolicyPerception.Capture(pawn,a.NativeCandidate' in source
guard=(r/'FirstBot/LeashAiGuard.cs').read_text()
assert 'movement.GetBool()' in guard and 'movement.Set' not in guard
assert 'solo.SetBool(false);los.SetFloat(0)' in guard and 'PreviousLos' in guard
assert 'Bots.SetAiEnabled(true)' not in guard
assert 'forceSchedule== -1&&puppet==0' in guard
assert 'ValveAimResearchAdapter.RequestValveMove' in source
assert 'F17 exception' in (r/'scripts/runtime-run.py').read_text()
assert 'LeashAiGuard.NativeAim' in (r/'FirstBot/FirstBot.cs').read_text()
print('PASS run5 native command ownership/research boundary source checks; runtime hook delivery remains unverified')
