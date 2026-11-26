"""Source/channel boundary checks only: no engine invocation or native-success claim."""
from pathlib import Path
import re
r=Path(__file__).resolve().parents[1]
source=(r/'FirstBot/LeashingNativeController.NativeAim.cs').read_text()
hook=source.split('internal static void ApplyNativeInput(',1)[1].split('private static void ObserveNativeActions(',1)[0]
for forbidden in ['Viewangles!.X=','Viewangles.X=','brain.ApplyMovement(','.Motor.Apply(','proof.Allows(']:assert forbidden not in hook,forbidden
assert 'ValveAimResearchAdapter.ComposeNative(command,world)' in hook
# Run17 reads copied native angles for its versioned command trace. Reads are
# allowed; direct writes or writes through the observed view alias are not.
def writes_view(text):
    aliases=re.findall(r'\bvar\s+(\w+)\s*=\s*\w+\.Viewangles\s*;',text)
    roots='Viewangles[!?]?'+''.join('|'+re.escape(a) for a in aliases)
    return bool(re.search(r'\b(?:'+roots+r')\s*\.\s*[XYZ]\s*(?:=(?!=)|[+*/-]=|\+\+|--)|\.Viewangles\s*=(?!=)',text))
assert not writes_view(hook),'native view write in command hook'
assert not writes_view('var view=b.Viewangles; float? yaw=view?.Y;')
for mutation in ['b.Viewangles.X=1;', 'b.Viewangles!.Y += 1;', 'b.Viewangles = other;', 'var view=b.Viewangles; view.Y=1;']:
    assert writes_view(mutation),mutation
target=source.split('private static void SetNativeEnemy(',1)[1].split('private static bool ApplyNativeAim(',1)[0]
assert 'NativeAdapter.TickTarget(pawn,chosen)' in target
null_branch=target.split('if(chosen==null)',1)[1].split('var receipt=NativeAdapter.TickTarget',1)[0]
assert 'return;' in null_branch and 'status="no-choice -> native free"' in null_branch
assert 'SetEnemy(' not in null_branch and 'TickTarget(' not in null_branch
assert 'PolicyPerception.Capture(pawn,a.NativeCandidate' in source
guard=(r/'FirstBot/LeashAiGuard.cs').read_text()
assert 'movement.GetBool()' in guard and 'movement.Set' not in guard
assert 'solo.SetBool(false);los.SetFloat(0)' in guard and 'PreviousLos' in guard
setup=guard.split('if(NativeAim&&!NativeStarted)',1)[1].split('aiByte=Bots.AiEnabled;',1)[0]
assert setup.index('PreviousAi=Bots.AiEnabled;')<setup.index('NativeStarted=true;')<setup.index('Bots.SetAiEnabled(true)')
assert 'if(!Bots.SetAiEnabled(true)||!Bots.AiEnabled)throw' in setup
assert 'Bots.SetAiEnabled(PreviousAi)' in guard
assert 'forceSchedule== -1&&puppet==0' in guard
assert 'ValveAimResearchAdapter.RequestValveMove' in source
assert 'F17 exception' in (r/'scripts/runtime-run.py').read_text()
assert 'LeashAiGuard.NativeAim' in (r/'FirstBot/FirstBot.cs').read_text()
print('PASS run5 native command ownership/research boundary source checks; runtime hook delivery remains unverified')

# Run8's native-facing hint is separated from the route order and uses only OUR goal.
apply=source.split('private static bool ApplyNativeAim(',1)[1].split('internal static void ApplyNativeInput(',1)[0]
ours=apply.split('if(a.Executor==LeashMovementExecutor.Ours)',1)[1].split('else if(reason!=MoveOrderReason.None)',1)[0]
assert 'move=Walk(a,pawn,destination)' in ours and 'NativeFacingOrder.Update' in ours
assert 'RequestValveMove(pawn,facingGoal' in ours and 'facingGoal=Vector3.DistanceSquared(move,pawn.Position)>1?move:destination' in ours
for forbidden in ['ApplyMovement(','.Viewangles','.ButtonsPb','SetEnemy(']:assert forbidden not in ours,forbidden
assert 'Console.WriteLine' not in source and 'JsonSerializer.Serialize' not in source
assert 'PolicyFields.VisibleHealthIfAdmitted(seen)' in source
assert 'a.NativeFacingOrder.Clear();a.NativeOrder.Clear();' in apply
print('PASS run8 bounded OUR-goal native-facing hint, axes/view ownership and worker-only native receipt formatting source checks')
