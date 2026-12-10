using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Motor;
int n=0;void Check(bool v,string why){n++;if(!v)throw new Exception(why);}
PositionEstimate P(Vector3 v)=>PositionEstimate.From(v,SourceId.OwnNative);
var free=new DelegationNativeReceipt(true,false,0,default,default,false,true);
var a=new GoalDelegationAdapter();var goal=new Vector3(800,0,0);
DelegationOrder S(int tick,float now,Vector3 self,DelegationNativeReceipt receipt,Vector3? stand=null,uint life=1,uint brain=99)=>a.Update(life,brain,1,tick,now,P(self),P(stand??goal),true,false,native:receipt);
S(0,0,Vector3.Zero,free);S(1,.1f,goal,free);
Check(!a.HasActiveRequest&&a.IsCompleted(goal),"arrival closes request");
Check(S(2,.74f,Vector3.Zero,free).Action==DelegationAction.None,"minimum interval respected");
Check(S(3,.75f,new(200,0,0),free).Action==DelegationAction.None,"600 boundary not far");
Check(S(4,.76f,Vector3.Zero,default).Action==DelegationAction.None,"unknown receipt cannot reacquire");
Check(S(5,.77f,Vector3.Zero,free with{FreeMovement=false}).Action==DelegationAction.None,"other schedule unchanged");
Check(S(6,.78f,Vector3.Zero,free with{ForcedGo=true}).Action==DelegationAction.None,"forced task0 protected");
Check(S(7,.8125f,Vector3.Zero,free).Reason==DelegationReason.StandReacquire&&a.HasActiveRequest&&a.StandReacquisitions==1,"far completed stand rearmed exactly once");
Check(S(8,1f,Vector3.Zero,free).Action==DelegationAction.None,"pending throttle not duplicate reacquisition");
Check(S(9,1.5625f,Vector3.Zero,free).Reason==DelegationReason.NativeOwnershipLost,"active lost request stays existing retry path");
Check(S(10,2.3125f,Vector3.Zero,free).Action==DelegationAction.MoveTo,"third bounded attempt");
Check(S(11,3.0625f,Vector3.Zero,free).Reason==DelegationReason.NativeRefused&&a.NativeRefusals==1,"cap3 not bypassed");
Check(S(12,4f,Vector3.Zero,free).Action==DelegationAction.None&&a.NativeRefusals==1,"refusal terminal remains suppressed");
// Retained receipt geometry is conditional replay, not reconstructed hidden adapter state.
using var doc=JsonDocument.Parse(File.ReadAllText("Run36Checks/retained.json"));int retained=0,completed=0,pending=0;
Vector3 V(JsonElement e)=>new(e.GetProperty("x").GetSingle(),e.GetProperty("y").GetSingle(),e.GetProperty("z").GetSingle());
foreach(var r in doc.RootElement.EnumerateArray())
{
 retained++;var self=V(r.GetProperty("physical"));goal=V(r.GetProperty("utilityStand"));a=new();
 if(r.GetProperty("Reason").GetInt32()==15)
 {
  completed++;S(0,0,goal,free);Check(S(1,1,self,free).Reason==DelegationReason.StandReacquire,"retained completed/free/far geometry re-arms");
 }
 else
 {
  pending++;S(0,0,self,free);Check(S(1,.5f,self,free).Action==DelegationAction.None,"retained pending NONE may be inside0.75 interval");Check(S(2,.75f,self,free).Reason==DelegationReason.NativeOwnershipLost,"pending geometry already retries at interval");
 }
}
Check(retained==16&&completed>0&&pending>0,"29/29r/31 retained cohorts both represented");
using var all=JsonDocument.Parse(File.ReadAllText("Run36Checks/completed_receipts.json"));int recovered=0;
foreach(var r in all.RootElement.EnumerateArray())
{
 goal=V(r.GetProperty("utilityStand"));a=new();S(0,0,goal,free);
 Check(S(1,1,V(r.GetProperty("physical")),free).Reason==DelegationReason.StandReacquire,"all retained eligible completed geometries rearm");recovered++;
}
Check(recovered==93,"all34/26/33 observed completed rows replayed conditionally");
Console.WriteLine($"PASS {n} run36 checks; retained={retained},completed={completed},pending={pending}; conditional supplied state, no native recovery proof");
