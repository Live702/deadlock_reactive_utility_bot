from pathlib import Path
import re,json,hashlib,sys
here=Path(__file__).resolve().parent;root=here.parents[1]
def block(text,signature):
 start=text.index(signature);opening=text.index('{',start);depth=0
 for token in re.finditer(r'//[^\n]*|/\*[\s\S]*?\*/|"(?:\\.|[^"\\])*"|[{}]',text[opening:]):
  if token.group()=='{':depth+=1
  elif token.group()=='}':depth-=1
  if depth==0:return text[start:opening+token.end()]
 raise ValueError(signature)
paths=['FirstBot/LeashingNativeController.NativeAim.cs','FirstBot/LeashingNativeController.Delegation.cs','FirstBot/LeashingNativeController.HoldDelivery.cs','FirstBot/Movement/Legacy/HoldDeliveryState.cs','FirstBot/Movement/Legacy/NoTranslationStopOwner.cs','FirstBot/Decision/Motor/GoalDelegationAdapter.cs','FirstBot/Decision/Motor/NativeMovementOrder.cs','FirstBot/LeashingNativeController.cs','FirstBot/ValveAimResearchAdapter.cs','FirstBot/LeashingNativeController.StopSeam.cs','FirstBot/Movement/Legacy/OwnArrivalInhibit.cs','FirstBot/LeashingNativeController.cs','FirstBot/LeashingNativeController.NullLegDelegation.cs','FirstBot/LeashingNativeController.ShortHold.cs','FirstBot/Movement/Legacy/OwnShortHoldContinuation.cs']
pins={p:hashlib.sha256((root/p).read_bytes()).hexdigest() for p in paths}
native=(root/paths[0]).read_text();delegation=(root/paths[1]).read_text();adapter=(root/'FirstBot/ValveAimResearchAdapter.cs').read_text()
full=block(native,'private static bool ApplyNativeAim(')
finish=block((root/'FirstBot/LeashingNativeController.cs').read_text(),'internal static void Finish(')
finishPrefix=finish[finish.index('{')+1:finish.index('foreach(var a in Actors.Values)EvidenceJournalWorker')]
finishBoundary='internal static void FinishBoundary(){'+finishPrefix+'}\n'
# Exact legacy Apply movement branch, with aim/firing value providers outside
# this pin-test boundary. Include the REAL preceding Hold delivery call.
legacy=(root/'FirstBot/LeashingNativeController.cs').read_text()
apply=block(legacy,'internal static bool Apply(')
legacyStart=apply.index('        var b=cmd.Base!;b.Forwardmove=0;')
legacyEnd=apply.index('        // ApplyMovement supplies locomotion/jump only.',legacyStart)
legacyHold=next(line for line in apply.splitlines() if 'bool holdDelivered=ApplyHoldFrame(' in line)
legacyMove=next(line for line in apply.splitlines() if 'Vector3 move=intent.Stand.HasValue?' in line)
legacyBoundary='internal static void ExecuteLegacyMovement(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB cmd,in LeashCommand intent) {\n a.Port.Command=intent;\n'+legacyHold+'\n'+legacyMove+'\n var motor=new MotorOutput(0,0);\n'+apply[legacyStart:legacyEnd]+'\n}\n'

delmethod=block(delegation,'private static bool ApplyDelegatedMovement(')
delmethod=delmethod[:delmethod.index('        if(order.Action!=DelegationAction.None')]+ '\n_=cancelledBeforeMove;return true;\n}'
start=native.index('        bool ownCommandGuard=');end=native.index('        if(CommandReceiptSampler.ShouldEmit',start)
command='internal static void ExecuteCommandNative(Actor a,CCitadelPlayerPawn pawn,MetaBot.Model.ScalarCommandIntent intent,int tick,bool running,CCitadelUserCmdPB command) {var b=command.Base!;\n'+native[start:end]+'\n}'
flag=next(line for line in delegation.splitlines() if 'private static readonly bool DelegationHoldExperiment=' in line)
arrivalFlag=next(line for line in native.splitlines() if 'private static readonly bool OwnArrivalInhibitEnabled=' in line)
text='''// Exact production NativeAim frame method, delegated actuator prefix and final command composition slice.
// SDK/perception/aim value providers are inert; diagnostics beyond delegated request prefix excluded.
using System.Numerics;using System.Diagnostics;using DeadworksManaged.Api;using MetaBot.Decision;using MetaBot.Decision.Motor;using MetaBot.Decision.Activities;
internal static partial class LeashingNativeController {\n'''+flag+'\n'+arrivalFlag+'\n'+full+'\n'+finishBoundary+'\n'+legacyBoundary+'\n'+delmethod+'\n'+command+'\n}\n'
receipt=adapter[adapter.index('    public sealed record CommandReceipt('):adapter.index('\n\n',adapter.index('    public sealed record CommandReceipt('))]
text+='internal static class ValveAimResearchAdapter {\n'+receipt+'\n'+'\n'.join(block(adapter,sig) for sig in ['public static CommandReceipt ComposeNative(','public static CommandReceipt ObserveCommand(','public static bool TryProjectAxes('])+'\npublic static ulong MaskButtons(ulong nativeButtons)=>nativeButtons & (ulong)(InputButton.Attack|InputButton.Reload);\ninternal static string RequestValveMove(CCitadelPlayerPawn pawn,Vector3 goal,bool run,float tolerance){pawn.BotBrain!.MoveTo();return "REQUESTED: inert native port";}\n}\n'
if '--review-repin' in sys.argv:
 if '--reason' not in sys.argv:raise SystemExit('explicit review reason required')
 (here/'source-pins.json').write_text(json.dumps({'reason':sys.argv[sys.argv.index('--reason')+1],'sources':pins},indent=2)+'\n');(here/'Subject.Generated.cs').write_text(text)
if json.loads((here/'source-pins.json').read_text())['sources']!=pins:raise SystemExit('SOURCE HASH DRIFT')
if (here/'Subject.Generated.cs').read_text()!=text:raise SystemExit('GENERATED SOURCE DRIFT')
print('Verified production Hold/native-frame/delegated-actuation/command sources')
