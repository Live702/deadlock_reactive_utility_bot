"""Source ownership guard only; protobuf/controller behavior tested in C# checks."""
from pathlib import Path
r=Path(__file__).resolve().parents[1]
source=(r/'FirstBot/LeashingNativeController.NativeAim.cs').read_text()
hook=source.split('internal static void ApplyNativeInput(',1)[1].split('private static void ObserveNativeActions(',1)[0]
assert '?ValveAimResearchAdapter.ObserveCommand(command):ValveAimResearchAdapter.ComposeNative(command,world)' in hook
binding=(r/'FirstBot/LeashingNativeController.Delegation.cs').read_text()
for forbidden in ['ApplyMovement(','.SetState(','.SetModifierState(','.Teleport(','.Health=', 'NativeInterop','unsafe','Marshal','ReadServiceButtons','ServiceSnapshot','Console.WriteLine','JsonSerializer.Serialize']:
 assert forbidden not in binding,forbidden
assert binding.count('.SetSchedule(')==1 and 'brain.SetSchedule("SCHED_BOT_IDLE")' in binding
assert 'DelegationHoldExperiment&&!threatOverride' in binding
assert 'ValveAimResearchAdapter.RequestValveMove' in binding and 'brain.Stop()' in binding
assert 'pawn.BodyComponent?.SceneNode!=null' in binding
assert 'MovementTask,string MovementTaskStatus' in binding and 'schedule-local index' in binding
assert 'self-position' not in (r/'FirstBot/LeashAiGuard.cs').read_text()
observe=(r/'FirstBot/ValveAimResearchAdapter.cs').read_text().split('public static CommandReceipt ObserveCommand(',1)[1].split('public static ulong MaskButtons',1)[0]
for field in ['ButtonsPb=','Buttonstate1=','Buttonstate2=','Buttonstate3=','Viewangles=','Forwardmove=','Leftmove=']:
 assert field not in observe,field
print('PASS delegation native command/goal ownership boundary; no runtime authority/adherence claim')

# Merge contract: detector edges/releases and life refresh feed the production hook.
hot=(r/"FirstBot/LeashingNativeController.HotStove.cs").read_text()
assert hot.count("SetDelegatedThreatOverride(a.Handle,a.HotView.Active);")==2
assert "SetDelegatedThreatOverride(a.Handle,a.HotView.Active);" in (r/"FirstBot/LeashingNativeController.cs").read_text()
assert "if(active&&!owned.DelegationThreatOverride)owned.DelegationUrgentRevision++;" in binding
assert "if(order.CancelBeforeMove(threatOverride))" in binding
assert binding.index("if(!hotOrderCancelled)brain.Stop();cancelledBeforeMove=true;")<binding.index("RequestValveMove(pawn,order.Goal")
assert "intent,hotOrderCancelled)" in source and "hotOrderCancelled=true;" in source
cancel=source.split("private static bool ApplyNativeAim(",1)[1].split("Vector3 destination=",1)[0]
assert cancel.index("hotBrain.Stop()")<cancel.index("ReactHotStoveFromCopiedPoints")<cancel.index("ApplyDelegatedMovement")
print("PASS hot-stove entry/release/life and typed cancellation ordering source wiring; no engine timing proof")
