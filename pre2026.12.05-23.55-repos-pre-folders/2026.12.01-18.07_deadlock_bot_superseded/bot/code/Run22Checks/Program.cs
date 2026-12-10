using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Motor;
int count=0;void Check(bool value,string why){count++;if(!value)throw new Exception(why);}
PositionEstimate Self(float x,float z=0)=>PositionEstimate.From(new(x,0,z),SourceId.OwnNative);
PositionEstimate Goal(float x,float z=0)=>PositionEstimate.From(new(x,0,z),SourceId.NativeRouteSample);
var a=new GoalDelegationAdapter();var replay=new List<object>();
DelegationOrder Step(int tick,float x,float target=0,ulong epoch=1,ulong urgent=0,bool threat=false,uint life=1,uint brain=99)
{
 var r=a.Update(life,brain,epoch,tick,tick/64f,Self(x),Goal(target),true,false,urgent,threat);
 replay.Add(new{tick,selfX=x,goalX=target,action=r.Action.ToString(),reason=r.Reason.ToString(),ongoingIncumbent=a.MayRetainIncumbent(Goal(target)),completed=a.IsCompleted(Goal(target).Value)});return r;
}
Check(Step(0,-200).Action==DelegationAction.MoveTo,"first useful goal starts normally");
Check(a.MayRetainIncumbent(Goal(0)),"ongoing goal can be incumbent");
Check(Step(26,-45).Action==DelegationAction.Stop&&a.IsCompleted(Vector3.Zero),"observed arrival stops once and records completion");
Check(!a.MayRetainIncumbent(Goal(0)),"completed world point cannot earn incumbent retention");
Check(Step(52,63).Action==DelegationAction.None,"drift past60u does not resurrect completed goal");
Check(Step(78,-63,epoch:2).Action==DelegationAction.None,"new selector epoch alone does not resurrect same completed world point");
Check(Step(260,80).Action==DelegationAction.None,"completed goal never becomes an active-stall retry after3s");
Check(Step(273,80,30).Action==DelegationAction.None,"within40u tolerance remains same completed goal");
Check(Step(286,80,200).Action==DelegationAction.MoveTo&&a.MayRetainIncumbent(Goal(200)),"genuinely new utility destination starts new ongoing request");
Step(299,160,200);Check(a.IsCompleted(new Vector3(200,0,0)),"new goal can independently complete");
Check(Step(312,270,200,urgent:1,threat:true).Action==DelegationAction.MoveTo,"real safety cancellation can restart same point");
Check(Step(313,260,200,urgent:1,threat:true).Action==DelegationAction.None,"persistent safety state does not spam per-frame requests");
a=new();Step(0,-200);Step(13,-45);Check(Step(26,63,life:2).Action==DelegationAction.MoveTo,"new life clears old completion");
a=new();Step(0,-200);Step(13,-45);Check(Step(26,63,brain:100).Action==DelegationAction.MoveTo,"new brain generation clears completion");
a=new();Step(100,-200);Step(113,-45);Check(Step(1,63).Action==DelegationAction.MoveTo,"clock rollback clears completion");
a=new();Check(Step(0,0,5000).Action==DelegationAction.MoveTo,"long journey starts bounded leg");
Check(Step(64,960,5000).Reason==DelegationReason.NextLeg&&!a.IsCompleted(new Vector3(5000,0,0)),"intermediate leg arrival never retires final utility goal");
Check(Step(260,960,5000).Reason==DelegationReason.StallRetry,"real active journey retains bounded stall recovery");
a=new();Step(0,0,500);var cancel=a.Update(1,99,1,13,.203125f,Self(0),default,false,false);
Check(cancel.Action==DelegationAction.Stop&&!a.IsCompleted(new Vector3(500,0,0)),"nonarrival cancellation is not forged completion");
Check(Step(26,0,500).Action==DelegationAction.MoveTo,"cancelled uncompleted intent can resume");
a=new();var vertical=a.Update(1,99,1,0,0,Self(0),Goal(0,100),true,false);
Check(vertical.Action==DelegationAction.MoveTo&&!a.IsCompleted(new Vector3(0,0,100)),"retirement uses3D arrival, not an XY-only shortcut");
Console.WriteLine(JsonSerializer.Serialize(new{scope="SYNTHETIC actual run22 adapter transitions; own positions supplied, no engine motion/native calls",checks=count,replay}));
Console.WriteLine($"PASS {count} run22 completion/ongoing-incumbent/new-intent/safety/lifecycle/stall checks.");
