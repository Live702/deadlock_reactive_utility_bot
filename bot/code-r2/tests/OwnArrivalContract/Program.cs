using System.Numerics;
using System.Text.Json;
using MetaBot.Decision.Motor;
int checks=0;
void Check(bool pass,string label){checks++;if(!pass)throw new Exception(label);}
var reproduction=new List<object>();
foreach(var goal in new[]{Vector3.Zero,new Vector3(25,0,0),new Vector3(0,0,54)})
{
 var actor=new Actor();var pawn=new Pawn();GlobalVars.CurTime=0;
 var axes=LegacySubject.Execute(actor,pawn,new(true,new(true,goal)));
 Check(axes==Vector2.Zero,"arrived follower/fallback emits0axes");
 Check(pawn.BotBrain.Moves==1,"legacy still sends native MoveTo at zero/near XY distance");
 Check(pawn.BotBrain.Stops==0,"legacy does not cancel because MoveRequested remains true");
 reproduction.Add(new{goal,axes,pawn.BotBrain.Moves,pawn.BotBrain.Stops});
}
// Step5's explicit Hold removes the request side of the contradiction, using
// the SAME extracted adapter branch and its real order structs.
var pending=new Actor();var ownedPawn=new Pawn();GlobalVars.CurTime=0;
LegacySubject.Execute(pending,ownedPawn,new(true,new(true,new(1000,0,0))));
Check(ownedPawn.BotBrain.Moves==1&&pending.NativeFacingOrder.Active,"pending facing/navigation order exists");
GlobalVars.CurTime=1;var holdAxes=LegacySubject.Execute(pending,ownedPawn,new(false,new(true,Vector3.Zero),true));
Check(ownedPawn.BotBrain.Stops==1&&ownedPawn.BotBrain.Moves==1,"Hold cancels ONCE, no new MoveTo");
Check(holdAxes==Vector2.Zero&&!pending.NativeOrder.Active&&!pending.NativeFacingOrder.Active&&!pending.NeedsJump,"Hold clears adapter movement state");
GlobalVars.CurTime=2;LegacySubject.Execute(pending,ownedPawn,new(false,new(true,Vector3.Zero),true));
Check(ownedPawn.BotBrain.Stops==1,"repeated Hold does not spam Stop");
// SDK is copied verbatim: Update consumes even elevated Jump/Climb waypoints
// inside its XY arrival radius before the following ShouldJump query.
foreach(var traverse in new[]{NavTraverse.Jump,NavTraverse.Climb})
foreach(float xy in new[]{0f,24.999f,25f})
{
 var f=new NavPathFollower(new NavPath(new[]{new NavWaypoint(Vector3.Zero),new NavWaypoint(new(xy,0,80),traverse)}),25);
 Check(f.Update(Vector3.Zero) is null,"SDK already arrived on XY");
 Check(!f.ShouldJump(Vector3.Zero),"SDK ShouldJump false AFTER arrived update");
}
var outside=new NavPathFollower(new NavPath(new[]{new NavWaypoint(Vector3.Zero),new NavWaypoint(new(26,0,80),NavTraverse.Jump)}),25);
Check(outside.Update(Vector3.Zero).HasValue&&outside.ShouldJump(Vector3.Zero),"outside real elevated traversal remains eligible");
// Changed initial orders occur even when arrived; later same-goal inside-radius
// retry does not manufacture a managed Jump or a stall request.
var order=new NativeMovementOrder();Check(order.Update(1,2,Vector3.Zero,Vector3.Zero,0,25)==MoveOrderReason.Goal,"first arrived request still Goal");
Check(order.Update(1,2,Vector3.Zero,Vector3.Zero,4,25)==MoveOrderReason.None,"no inside-radius stall retry");
var proposed=new List<object>();
foreach(float xy in new[]{0f,1f,24.999f,25f})
foreach(float z in new[]{0f,5f,-5f})
{
 if(Vector3.Distance(Vector3.Zero,new(xy,0,z))>25)continue;
 var d=ArrivalDesign.Decide(true,true,true,Vector3.Zero,new(xy,0,z),true,25,true,false,true);
 Check(d.InhibitTraversal&&d.CancelOwnedGoal&&!d.RequestRoute&&!d.RequestNativeMove,"arrived within explicit XYZ radius even with MoveRequested true");
 // Adversarial native producer repeatedly asks for BOTH jump and mantle while stopped.
 // Neither PB presence nor native intent is assumed to cooperate.
 int jumps=0,mantles=0;
 for(int tick=0;tick<600;tick++)
 {
  ulong[] raw={ArrivalDesign.Jump|ArrivalDesign.Mantle|ArrivalDesign.Attack,ArrivalDesign.Jump|ArrivalDesign.Mantle|ArrivalDesign.Reload,ArrivalDesign.Jump|ArrivalDesign.Mantle};
  var final=ArrivalDesign.NativeAbilityConsumer(raw,d.InhibitTraversal)!;
  jumps+=final.Count(x=>(x&ArrivalDesign.Jump)!=0);mantles+=final.Count(x=>(x&ArrivalDesign.Mantle)!=0);
  Check((final[0]&ArrivalDesign.Attack)!=0&&(final[1]&ArrivalDesign.Reload)!=0,"firing/reload preserved");
 }
 Check(jumps==0&&mantles==0,"ZERO jump/mantle masks inside arrival radius over600ticks");
 proposed.Add(new{xy,z,jumps,mantles});
}
Check(!ArrivalDesign.Decide(true,true,true,Vector3.Zero,new(0,0,54),true,25,true,false,false).InhibitTraversal,"vertical-only OUTSIDE XYZ arrival remains travel, not false completion");
Check(ArrivalDesign.Decide(true,true,true,Vector3.Zero,new(0,0,54),true,25,true,false,true,flatArrival:true).InhibitTraversal,"explicit mechanical XY arrival differs from XYZ goal arrival");
var leave=ArrivalDesign.Decide(true,true,true,Vector3.Zero,new(25.001f,0,0),true,25,true,false,false);
Check(!leave.InhibitTraversal&&leave.RequestRoute&&leave.RequestNativeMove,"new outside goal resumes");
Check(ArrivalDesign.NativeAbilityConsumer(new[]{ArrivalDesign.Jump},leave.InhibitTraversal)![0]==ArrivalDesign.Jump,"outside traversal not globally disabled");
var hold=ArrivalDesign.Decide(true,true,true,Vector3.Zero,new(1000,0,0),true,25,false,true,true);
Check(hold.InhibitTraversal&&hold.CancelOwnedGoal,"explicit Hold cancels pending prior goal");
Check(!ArrivalDesign.Decide(false,true,true,Vector3.Zero,Vector3.Zero,true,25,true,false,true).InhibitTraversal,"defaultOFF preserves legacy");
Check(!ArrivalDesign.Decide(true,false,true,Vector3.Zero,Vector3.Zero,true,25,true,false,true).InhibitTraversal,"Valve unaffected");
foreach(bool known in new[]{true,false})
{
 var invalid=ArrivalDesign.Decide(true,true,false,Vector3.Zero,Vector3.Zero,known,25,true,false,true);
 Check(invalid.InhibitTraversal&&!invalid.RequestNativeMove,"stale/life-mismatched input cannot initiate traversal");
}
Check(ArrivalDesign.Decide(true,true,true,Vector3.Zero,new(float.NaN,0,0),true,25,true,false,true).InhibitTraversal,"invalid geometry does not travel");
Check(ArrivalDesign.NativeAbilityConsumer(null,true) is null,"unobserved native masks stay UNKNOWN, never zero proof");
Console.WriteLine(JsonSerializer.Serialize(new{schema="n6-own-arrival-contract-v1",checks,legacyReproduction=reproduction,proposedContract=proposed,verdict="PASS_CONSTRUCTED_CONTRACT_ONLY",nativePhysicalZeroHop="UNPROVEN_requires_native_binding_and_takeoff_witness",deployment="NOT_WIRED_no_runtime_change"},new JsonSerializerOptions{IncludeFields=true,WriteIndented=true}));
