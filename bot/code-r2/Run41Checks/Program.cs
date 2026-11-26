using System.Numerics;
using MetaBot.Decision.Motor;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
var self=Vector3.Zero;var raw=new Vector3(1000,0,0);int calls=0,rows=0;
var p=RetreatLegSnap.Resolve(self,raw,q=>{calls++;return new Vector3(900,0,10);},(q,p,a)=>rows++);
Check(p==new Vector3(900,0,10));Check(calls==1&&rows==1);
calls=0;p=RetreatLegSnap.Resolve(self,raw,q=>{calls++;return calls==1?null:q;},(q,p,a)=>{});
Check(p==new Vector3(500,0,0)&&calls==2);
calls=0;p=RetreatLegSnap.Resolve(self,raw,q=>{calls++;return q+new Vector3(0,300,0);},(q,p,a)=>{});Check(p==null&&calls==2);
p=RetreatLegSnap.Resolve(self,raw,q=>new Vector3(float.NaN,0,0),(q,p,a)=>{});Check(p==null);
p=RetreatLegSnap.Resolve(self,raw,q=>Vector3.Zero,(q,p,a)=>{});Check(p==null);
var adapter=new GoalDelegationAdapter();int snaps=0;
MetaBot.Decision.PositionEstimate P(Vector3 v)=>MetaBot.Decision.PositionEstimate.From(v,MetaBot.Decision.SourceId.OwnNative);
Vector3? Snap(Vector3 from,Vector3 to){snaps++;return to-new Vector3(50,0,0);}
var first=adapter.Update(1,99,1,1,0,P(self),P(new(2000,0,0)),true,false,snapIntermediate:Snap);
Check(first.Goal==new Vector3(950,0,0)&&snaps==1);
var pending=adapter.Update(1,99,1,2,.1f,P(self),P(new(2000,0,0)),true,false,snapIntermediate:Snap);
Check(pending.Action==DelegationAction.None&&snaps==1);
var retry=adapter.Update(1,99,1,3,3.1f,P(self),P(new(2000,0,0)),true,false,snapIntermediate:Snap);
Check(retry.Goal==first.Goal&&snaps==1);
var plain=new GoalDelegationAdapter();Check(plain.Update(1,99,1,1,0,P(self),P(new(2000,0,0)),true,false).Goal==raw);
var rejected=new GoalDelegationAdapter();Check(rejected.Update(1,99,1,1,0,P(self),P(new(2000,0,0)),true,false,snapIntermediate:(a,b)=>null).Action!=DelegationAction.MoveTo);
Console.WriteLine($"PASS {checks} bounded snap/fallback/displacement/invalid geometry checks");
