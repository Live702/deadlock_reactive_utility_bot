using System.Numerics;
using System.Text.Json;
using MetaBot.Decision.Motor;
try
{
int checks=0;
void Check(bool pass,string label){checks++;if(!pass)throw new ContractDifference(label);}
bool enabled=Environment.GetEnvironmentVariable("N5_OWN_ARRIVAL_INHIBIT")=="1";
var reproduction=new List<object>();
foreach(var goal in new[]{Vector3.Zero,new Vector3(25,0,0),new Vector3(0,0,54)})
{
 var actor=new Actor();var pawn=new Pawn();GlobalVars.CurTime=0;
 var axes=LegacySubject.Execute(actor,pawn,new(true,new(true,goal)));
 Check(axes==Vector2.Zero,"arrived follower/fallback emits0axes");
 Check(pawn.BotBrain.Moves==(enabled?0:1),"production flag changes only native movement request");
 Check(actor.WalkCalls==(enabled&&Vector3.Distance(Vector3.Zero,goal)<=25?0:1),"arrival guard must precede route work, including exact25u");
 Check(!actor.NeedsJump,"no own jump request with arrived/unavailable route");
 Check(pawn.BotBrain.Stops==(enabled&&Vector3.Distance(Vector3.Zero,goal)<=25?1:0),"arrival entry Stop once; flagOFF legacy has no Stop");
 reproduction.Add(new{goal,axes,pawn.BotBrain.Moves,pawn.BotBrain.Stops,actor.WalkCalls,actor.NeedsJump});
}
// Step5's explicit Hold removes the request side of the contradiction, using
// the SAME extracted adapter branch and its real order structs.
var pending=new Actor{RouteAnswer=[new(Vector3.Zero),new(new(1000,0,0))]};var ownedPawn=new Pawn();GlobalVars.CurTime=0;
LegacySubject.Execute(pending,ownedPawn,new(true,new(true,new(1000,0,0))));
Check(ownedPawn.BotBrain.Moves==1&&pending.NativeFacingOrder.Active,"pending facing/navigation order exists");
GlobalVars.CurTime=1;var holdAxes=LegacySubject.Execute(pending,ownedPawn,new(false,new(true,Vector3.Zero),true));
Check(ownedPawn.BotBrain.Stops==1&&ownedPawn.BotBrain.Moves==1,"Hold cancels ONCE, no new MoveTo");
Check(holdAxes==Vector2.Zero&&!pending.NativeOrder.Active&&!pending.NativeFacingOrder.Active&&!pending.NeedsJump,"Hold clears adapter movement state");
GlobalVars.CurTime=2;LegacySubject.Execute(pending,ownedPawn,new(false,new(true,Vector3.Zero),true));
Check(ownedPawn.BotBrain.Stops==1,"repeated Hold does not spam Stop");
if(enabled)
{
 // Adversarial supplied route tries to advance and jump even though the requested
 // destination is already within radius. The guard must run BEFORE that provider.
 foreach(float near in new[]{0f,25f})
 {
  var adversarial=new Actor{RouteAnswer=[new(Vector3.Zero),new(new(100,0,80),NavTraverse.Jump)]};var adversarialPawn=new Pawn();GlobalVars.CurTime=0;
  LegacySubject.Execute(adversarial,adversarialPawn,new(true,new(true,new(near,0,0))));
  Check(adversarial.WalkCalls==0&&adversarialPawn.BotBrain.Moves==0&&!adversarial.NeedsJump&&adversarial.NativeWorldMove==Vector2.Zero,"arrived intent rejects malicious route/traversal service answer before any request");
 }
 // A pending prior goal must be cancelled even if MoveRequested remains true.
 var arrived=new Actor();var movingPawn=new Pawn();GlobalVars.CurTime=0;
 arrived.RouteAnswer=[new(Vector3.Zero),new(new(1000,0,0))];
 LegacySubject.Execute(arrived,movingPawn,new(true,new(true,new(1000,0,0))));
 Check(movingPawn.BotBrain.Moves==1,"outside own route still requests native navigation as in legacy travel");
 int walks=arrived.WalkCalls;GlobalVars.CurTime=1;
 LegacySubject.Execute(arrived,movingPawn,new(true,new(true,new(25,0,0))));
 Check(movingPawn.BotBrain.Stops==1&&movingPawn.BotBrain.Moves==1&&arrived.WalkCalls==walks,"arrival cancels prior hint once without Walk or MoveTo");
 for(int tick=0;tick<600;tick++)
 {
  GlobalVars.CurTime=2+tick/64f;GlobalVars.TickCount=tick;LegacySubject.Execute(arrived,movingPawn,new(true,new(true,new(25,0,0)),Tick:tick));
  Check(!arrived.NeedsJump&&arrived.NativeWorldMove==Vector2.Zero,"ZERO OWN jump request and translation for600 arrived callbacks");
 }
 Check(movingPawn.BotBrain.Stops==1&&movingPawn.BotBrain.Moves==1&&arrived.WalkCalls==walks,"repeated arrived callback cannot spam requests");
 GlobalVars.TickCount=0;
 // Route-unavailable is NOT an entered Hold lease; its later Hold still needs Stop.
 var noRoute=new Actor();var noRoutePawn=new Pawn();GlobalVars.CurTime=0;
 LegacySubject.Execute(noRoute,noRoutePawn,new(true,new(true,new(1000,0,0))));
 Check(noRoute.OwnArrivalInhibited&&noRoutePawn.BotBrain.Stops==0,"zero-propulsion is not a falsely acknowledged Stop lease");
 GlobalVars.CurTime=.1f;LegacySubject.Execute(noRoute,noRoutePawn,new(true,new(true,new(60,0,0)),true));
 Check(noRoutePawn.BotBrain.Stops==1,"entering explicit Hold after unavailable route sends exactly one Stop");
 GlobalVars.CurTime=.2f;LegacySubject.Execute(noRoute,noRoutePawn,new(true,new(true,new(60,0,0)),true,Epoch:2));
 Check(noRoutePawn.BotBrain.Stops==2,"fresh replacement Hold epoch has its own single Stop");
 var unavailable=new Actor();var unavailablePawn=new Pawn();unavailablePawn.BotBrain.IsValid=false;
 LegacySubject.Execute(unavailable,unavailablePawn,new(true,new(true,Vector3.Zero)));
 Check(!unavailable.OwnArrivalStopRequested,"invalid brain cannot acknowledge Stop");
 unavailablePawn.BotBrain.IsValid=true;LegacySubject.Execute(unavailable,unavailablePawn,new(true,new(true,Vector3.Zero)));
 Check(unavailablePawn.BotBrain.Stops==1&&unavailable.OwnArrivalStopRequested,"available replacement brain gets pending entry Stop");
 var urgentHold=new Actor();var urgentPawn=new Pawn();urgentPawn.BotBrain.Stop();
 LegacySubject.Execute(urgentHold,urgentPawn,new(true,new(true,Vector3.Zero)),hotOrderCancelled:true);
 Check(urgentPawn.BotBrain.Stops==1&&urgentHold.OwnArrivalStopRequested,"existing urgent cancellation counts once, not a second Stop");
 // Explicit Hold60: distance alone and !MoveRequested must not hide the Hold predicate.
 var farHold=new Actor{RouteAnswer=[new(Vector3.Zero),new(new(60,0,80),NavTraverse.Jump)]};var farHoldPawn=new Pawn();GlobalVars.CurTime=0;
 LegacySubject.Execute(farHold,farHoldPawn,new(true,new(true,new(60,0,0)),true));
 Check(farHold.WalkCalls==0&&farHoldPawn.BotBrain.Moves==0&&farHoldPawn.BotBrain.Stops==1&&!farHold.NeedsJump,"production H6 Hold60 independently inhibits");
 // H5: stale input must RELEASE immediately, not be accepted as a fresh Move or Hold.
 var staleActor=new Actor{RouteAnswer=[new(Vector3.Zero),new(new(1000,0,0))]};var staleOwner=new Pawn();GlobalVars.TickCount=0;GlobalVars.CurTime=0;
 LegacySubject.Execute(staleActor,staleOwner,new(true,new(true,new(1000,0,0)),Tick:99));
 Check(staleActor.WalkCalls==0&&staleActor.OwnArrivalFreshness.Released&&staleOwner.BotBrain.Stops==0,"production H5 stale releases immediately, without Stop or traversal");
 GlobalVars.CurTime=.99f;LegacySubject.Execute(staleActor,staleOwner,new(true,new(true,new(1000,0,0)),Tick:99));
 Check(staleActor.OwnArrivalFreshness.Released&&staleOwner.BotBrain.Stops==0,"stale release has zero lease extension");
 GlobalVars.CurTime=1;LegacySubject.Execute(staleActor,staleOwner,new(true,new(true,new(1000,0,0)),Tick:99));
 Check(staleActor.OwnArrivalFreshness.Released&&staleActor.OwnArrivalFreshness.StaleCalls==3&&staleActor.OwnArrivalFreshness.ReleaseTransitions==1,"immediate release counts stale frames without repeated release transitions");
 GlobalVars.CurTime=2;LegacySubject.Execute(staleActor,staleOwner,new(true,new(true,new(1000,0,0)),Tick:99));
 Check(staleActor.OwnArrivalFreshness.Released&&staleActor.OwnArrivalFreshness.ReleaseTransitions==1,"stale release cannot relatch or repeat");
 GlobalVars.CurTime=3;LegacySubject.Execute(staleActor,staleOwner,new(true,new(true,new(1000,0,0))));
 Check(!staleActor.OwnArrivalFreshness.Released&&staleActor.WalkCalls==1,"fresh evidence resumes OWN route next callback");
 // Stale release must not cancel a previously active native order or claim an arrival Stop.
 var staleActive=new Actor{RouteAnswer=[new(Vector3.Zero),new(new(1000,0,0))]};var staleActivePawn=new Pawn();GlobalVars.TickCount=0;GlobalVars.CurTime=0;
 LegacySubject.Execute(staleActive,staleActivePawn,new(true,new(true,new(1000,0,0))));
 Check(staleActivePawn.BotBrain.Moves==1,"fresh setup creates owned native facing order");
 LegacySubject.Execute(staleActive,staleActivePawn,new(true,new(true,new(1000,0,0)),Tick:99));
 Check(staleActive.OwnArrivalFreshness.Released&&staleActivePawn.BotBrain.Stops==0&&!staleActive.OwnArrivalStopRequested,"stale release issues no Stop even with tracked native goal");
 // Threat replaces Hold with a new escape waypoint on the next tick; traversal remains available.
 farHold.RouteAnswer=[new(Vector3.Zero),new(new(100,0,80),NavTraverse.Jump)];GlobalVars.TickCount=1;GlobalVars.CurTime=1;
 LegacySubject.Execute(farHold,farHoldPawn,new(true,new(true,new(100,0,80)),false,Tick:1));
 Check(farHold.NeedsJump&&farHold.NativeWorldMove.X>0&&farHoldPawn.BotBrain.Moves==1,"threat/escape Move releases Hold and permits outside traversal next tick");
 GlobalVars.TickCount=0;
 var oldLife=new Actor{Life=2,OwnArrivalIntentLife=1};var lifePawn=new Pawn();GlobalVars.CurTime=0;
 LegacySubject.Execute(oldLife,lifePawn,new(true,new(true,new(1000,0,0))));
 Check(oldLife.WalkCalls==0&&lifePawn.BotBrain.Moves==0,"old-life cached command cannot resume route");
 oldLife.OwnArrivalIntentLife=2;GlobalVars.CurTime=.1f;LegacySubject.Execute(oldLife,lifePawn,new(true,new(true,new(1000,0,0))));
 Check(oldLife.WalkCalls==1,"current-life replacement command resumes route");
 // A real outside elevated SDK waypoint can still request traversal.
 var obstacle=new Actor{RouteAnswer=[new(Vector3.Zero),new(new(26,0,80),NavTraverse.Jump)]};
 var obstaclePawn=new Pawn();GlobalVars.CurTime=0;
 var obstacleAxes=LegacySubject.Execute(obstacle,obstaclePawn,new(true,new(true,new(26,0,80))));
 Check(obstacle.WalkCalls==1&&obstacle.NeedsJump&&obstacleAxes.X>0&&obstaclePawn.BotBrain.Moves==1,"legitimate outside Jump waypoint remains available");
 var vertical=new Actor();var verticalPawn=new Pawn();GlobalVars.CurTime=0;
 LegacySubject.Execute(vertical,verticalPawn,new(true,new(true,new(0,0,54))));
 Check(vertical.WalkCalls==1&&verticalPawn.BotBrain.Moves==0,"vertical-only outsideXYZ must use route but never fallback MoveTo when it yields zeroXY");
 var justOutside=new Actor();var outsidePawn=new Pawn();
 LegacySubject.Execute(justOutside,outsidePawn,new(true,new(true,new(25.001f,0,0))));
 Check(justOutside.WalkCalls==1,"25.001 is not inside arrival");
 foreach(var intent in new[]{new Intent(true,new(true,new(1000,0,0)),Actor:9),new Intent(true,new(true,new(1000,0,0)),Tick:1)})
 {
  var stale=new Actor();var stalePawn=new Pawn();LegacySubject.Execute(stale,stalePawn,intent);
  Check(stale.WalkCalls==0&&stalePawn.BotBrain.Moves==0&&!stale.NeedsJump,"stale identity/tick cannot re-arm traversal");
 }
 var valve=new Actor{Executor=LeashMovementExecutor.Valve};var valvePawn=new Pawn();
 LegacySubject.Execute(valve,valvePawn,new(true,new(true,Vector3.Zero)));
 Check(valvePawn.BotBrain.Moves==1,"flag does not change Valve executor");
}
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
// H5/H6: isolate the term under test instead of also triggering !moveRequested/arrival.
var staleDecision=ArrivalDesign.Decide(true,true,false,Vector3.Zero,new(60,0,0),true,25,true,false,true);
Check(staleDecision.InhibitTraversal&&staleDecision.CancelOwnedGoal,"H5 stale evidence alone inhibits before bounded release");
var hold60=ArrivalDesign.Decide(true,true,true,Vector3.Zero,new(60,0,0),true,25,true,true,true);
Check(hold60.InhibitTraversal&&hold60.CancelOwnedGoal&&!hold60.RequestRoute,"H6 explicit Hold60u must inhibit even with MoveRequested true");
// Actual production release/verification helpers: no new veto is implemented.
Check(MetaBot.Movement.Legacy.OwnArrivalInhibit.ObservedRecoveryBits(0,1UL<<44,0)==1UL<<44,"Innate1 changed-bit verification is mandatory");
Check(MetaBot.Movement.Legacy.OwnArrivalInhibit.ObservedRecoveryBits(0,0,1UL<<48)==1UL<<48,"Mantle scroll/pressed verification");
Check(MetaBot.Movement.Legacy.OwnArrivalInhibit.ObservedRecoveryBits(2,0,0)==2,"Jump held verification");
Check(MetaBot.Movement.Legacy.OwnArrivalInhibit.ObservedRecoveryBits(1,1UL<<13,0)==0,"Attack/Reload are not recovery evidence");
Check(!MetaBot.Movement.Legacy.OwnArrivalInhibit.CommandIsFresh(true,99,100,2,2),"old-life cached scalar timestamp cannot pass new life stamp");
Check(!MetaBot.Movement.Legacy.OwnArrivalInhibit.CommandIsFresh(true,100,100,1,2),"scalar life mismatch rejected even if timestamp valid");
Check(MetaBot.Movement.Legacy.OwnArrivalInhibit.CommandIsFresh(true,100,100,2,2),"new-life scalar replacement accepted");
var independentFrameFreshness=new MetaBot.Movement.Legacy.OwnArrivalFreshness();
var independentCommandFreshness=new MetaBot.Movement.Legacy.OwnArrivalFreshness();
for(int i=0;i<11;i++){independentFrameFreshness.Observe(1,i*.1f,true);independentCommandFreshness.Observe(1,i*.1f,false);}
Check(!independentFrameFreshness.Released&&independentCommandFreshness.Released,"fresh frame cannot hide stale command feed; command channel independently releases");
independentCommandFreshness.Observe(2,2,true);Check(!independentCommandFreshness.Released&&independentCommandFreshness.CurrentLife==2,"fresh new life resets stale state");
independentCommandFreshness.Observe(2,2,false);Check(independentCommandFreshness.Released&&independentCommandFreshness.StaleCalls==1&&independentCommandFreshness.ReleaseTransitions==1,"first stale command in new life releases immediately, with new-life counts");
Check(MetaBot.Movement.Legacy.OwnArrivalInhibit.CommandOverride(true,true,false,new(1,1)) is null,"released stale feed relinquishes OWN axes instead of zeroing forever");
Check(MetaBot.Movement.Legacy.OwnArrivalInhibit.CommandOverride(false,true,false,new(1,1))==Vector2.Zero,"STOP/death/window guard wins over release");
Check(MetaBot.Movement.Legacy.OwnArrivalInhibit.CommandOverride(true,false,false,new(1,1)) is null,"stale command immediately releases even before freshness observer runs");
Check(MetaBot.Movement.Legacy.OwnArrivalInhibit.CommandOverride(true,false,true,new(1,0))==new Vector2(1,0),"fresh travel command preserved");
Check(ArrivalDesign.Decide(true,true,true,Vector3.Zero,new(0,0,50),true,50,true,false,true).InhibitTraversal,"common50XYZ accepts a50u ledge as arrived; disclosed limitation");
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
Console.WriteLine(JsonSerializer.Serialize(new{schema="n6-own-arrival-contract-v1",checks,enabled,productionReplay=reproduction,proposedContract=proposed,verdict="PASS",nativePhysicalZeroHop="UNPROVEN_requires_native_binding_and_takeoff_witness", scope="exact-source executor replay plus proposed-consumer contract, no native execution",deployment="DEFAULT_OFF_arrival_and_zero_propulsion_guard_only; AbilityAttempt_veto_PARKED"},new JsonSerializerOptions{IncludeFields=true,WriteIndented=true}));

return 0;
}
catch(ContractDifference error)
{
 Console.WriteLine(JsonSerializer.Serialize(new{verdict="DIVERGED",error=error.GetType().Name,firstDifference=error.Message}));return 1;
}

catch(Exception error)
{
 Console.WriteLine(JsonSerializer.Serialize(new{verdict="ERROR",error=error.GetType().Name,message=error.Message}));return 2;
}
