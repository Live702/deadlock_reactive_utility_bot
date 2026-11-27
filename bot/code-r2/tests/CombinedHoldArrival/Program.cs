using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Model;
using MetaBot.Movement.Legacy;
using Actor=LeashingNativeController.Actor;

if(args is ["--short-hold"]){ShortHoldChecks.Run();return 0;}

if(args is ["--null-leg"]){NullLegChecks.Run();return 0;}

try
{
int checks=0;
void Check(bool pass,string label){checks++;if(!pass)throw new ContractDifference(label);}
bool hold=Environment.GetEnvironmentVariable("N5_HOLD_DELIVERY")=="1";
bool arrival=Environment.GetEnvironmentVariable("N5_OWN_ARRIVAL_INHIBIT")=="1";
void Frame(Actor a,CCitadelPlayerPawn p,int tick,bool isHold,Vector3 destination,ulong epoch=1,int? intentTick=null)
{
 GlobalVars.TickCount=tick;GlobalVars.CurTime=tick/64f;a.Port.Parameters.Epoch=epoch;
 var intent=new LeashCommand(a.Handle,intentTick??tick,epoch,isHold,!isHold,new(true,destination));
 LeashingNativeController.Run(a,p,new(),intent);
}
void Command(Actor a,CCitadelPlayerPawn p,int tick,int? decisionTick=null)
{
 var pb=new CCitadelUserCmdPB();pb.Base!.Forwardmove=1;pb.Base.Leftmove=.5f;
 pb.Base.ButtonsPb!.Buttonstate1=(ulong)(InputButton.Forward|InputButton.Attack|InputButton.Reload);
 var scalar=new ScalarCommandIntent(decisionTick??tick,(decisionTick??tick)+2,true,a.NativeWorldMove.X,a.NativeWorldMove.Y,0,0,0,0,0,0);
 LeashingNativeController.ExecuteCommandNative(a,p,scalar,tick,p.IsAlive,pb);
 if(hold&&a.HoldDelivery.Requested&&decisionTick is null)
 {
  Check(a.AimCalls>0,"aim remains active while Hold owns translation");
  Check(pb.Base.Viewangles!.Y==45,"Hold never writes native aim yaw");
  Check((pb.Base.ButtonsPb.Buttonstate1&(ulong)(InputButton.Attack|InputButton.Reload))==(ulong)(InputButton.Attack|InputButton.Reload),"Hold retains native gun channels");
  if(a.Executor==LeashMovementExecutor.Ours)
   Check(pb.Base.Forwardmove==0&&pb.Base.Leftmove==0,"fresh Hold consumes zero OWN axes");
 }
}
// OFF is the actual legacy actuator, not an empty reference implementation.
var off=new Actor();var offPawn=new CCitadelPlayerPawn();Frame(off,offPawn,0,false,Vector3.Zero);
Check(offPawn.BotBrain!.Moves==(arrival?0:1),"arrived Move flag OFF retains legacy facing request");
Check(offPawn.BotBrain.Stops==(arrival?1:0),"arrival entry uses the common owner exactly once");
if(hold&&arrival)
{
 foreach(bool startHold in new[]{true,false})
 {
  var a=new Actor();var p=new CCitadelPlayerPawn();
  Frame(a,p,0,startHold,Vector3.Zero);Command(a,p,0);
  var interval=a.HoldDelivery.StopOwner.Interval;
  Frame(a,p,1,!startHold,new(25,0,0),2);Command(a,p,1);
  Frame(a,p,2,startHold,Vector3.Zero,3);Command(a,p,2);
  Check(p.BotBrain!.Stops==1&&p.BotBrain.Moves==0,"Hold/arrived Move handoffs never issue a second Stop or MoveTo");
  Check(a.HoldDelivery.StopOwner.Interval==interval,"arrived Move and epoch changes preserve common Stop interval");
  Check(a.HoldDelivery.StopOwner.Attempts==1,"one Stop owner across both entry orders");
  Check(a.OwnArrivalInhibited&&a.OwnArrivalObservedTick==2,"early Hold return preserves current arrival-mask observation");
  for(int t=3;t<67;t++)Frame(a,p,t,(t&1)==0,Vector3.Zero,(ulong)t);
  Check(p.BotBrain.Stops==1,"repeated reason and epoch changes cannot spam Stop");
 }
 // Leaving a moving route for an arrived stand cancels once and clears cached axes.
 var moving=new Actor();var movingPawn=new CCitadelPlayerPawn();
 Frame(moving,movingPawn,70,false,new(1000,0,0));
 Check(moving.NativeWorldMove.X>0,"moving setup has cached propulsion");
 Frame(moving,movingPawn,71,false,Vector3.Zero);
 Check(moving.NativeWorldMove==Vector2.Zero&&movingPawn.BotBrain!.Stops==1,"arrival clears old propulsion and cancels facing once");
 Frame(moving,movingPawn,72,true,new(60,0,0));
 Check(movingPawn.BotBrain!.Stops==1,"facing cancellation and following Hold share one owner");
 var hot=new Actor{HotCancelNative=true};var hotPawn=new CCitadelPlayerPawn();
 Frame(hot,hotPawn,73,true,Vector3.Zero);
 Check(hotPawn.BotBrain!.Stops==1,"hot-stove Hold cancellation coalesces with shared entry");
 // N9: hot cancellation must not bypass an ACTIVE arrival Stop interval.
 var cancel=new Actor();var cancelPawn=new CCitadelPlayerPawn();
 Frame(cancel,cancelPawn,80,false,Vector3.Zero);var cancelInterval=cancel.HoldDelivery.StopOwner.Interval;
 for(int tick=81;tick<=82;tick++)
 {
  cancel.HotCancelNative=true;Frame(cancel,cancelPawn,tick,false,Vector3.Zero);
  Check(cancelPawn.BotBrain!.Stops==1&&cancel.HoldDelivery.StopOwner.Interval==cancelInterval,"hot-stove cancellation during arrival cannot issue an uncounted Stop");
 }
 Check(cancel.PendingIntervalCancellation&&cancel.CommonCancellationDeferred==2,"coalesced cancellation is counted and retained once");
 cancel.RouteUnavailable=true;Frame(cancel,cancelPawn,83,false,new(1000,0,0));
 Check(cancelPawn.BotBrain!.Stops==1&&cancel.PendingIntervalCancellation&&cancel.HoldDelivery.StopOwner.Active,"failed route cannot drain cancellation or release an arrival interval");
 cancel.RouteUnavailable=false;Frame(cancel,cancelPawn,84,false,new(1000,0,0));
 Check(cancelPawn.BotBrain!.Stops==2&&cancelPawn.BotBrain.Moves==1&&!cancel.HoldDelivery.StopOwner.Active&&!cancel.PendingIntervalCancellation&&cancel.CommonCancellationDrained==1,"one deferred cancellation drains after release and before real travel");
 Frame(cancel,cancelPawn,85,false,new(1000,0,0));
 Check(cancelPawn.BotBrain.Stops==2&&cancel.CommonCancellationDrained==1,"travel cannot drain the same cancellation twice");
 // Every remaining legacy caller uses this same real production cancellation port.
 var legacyCancel=new Actor();var legacyPawn=new CCitadelPlayerPawn();Frame(legacyCancel,legacyPawn,86,false,Vector3.Zero);
 for(int i=0;i<3;i++)Check(!LeashingNativeController.CancelForTest(legacyCancel,legacyPawn),"legacy caller coalesces through active owner");
 Check(legacyPawn.BotBrain!.Stops==1&&legacyCancel.CommonCancellationDeferred==3,"all legacy cancellation paths preserve one Stop per active interval");
 Frame(legacyCancel,legacyPawn,87,true,Vector3.Zero,intentTick:86);
 Check(!legacyCancel.PendingIntervalCancellation&&legacyCancel.CommonCancellationDropped==1,"stale input drops deferred actuation without a Stop");
 // Delegation must wait for the ACTUAL MoveTo branch, rather than treating any outside25 stand as travel.
 var delegateArrived=new Actor();var delegatePawn=new CCitadelPlayerPawn();Frame(delegateArrived,delegatePawn,90,false,Vector3.Zero);
 delegateArrived.Executor=LeashMovementExecutor.Delegation;
 delegateArrived.Delegation.Update(1,10,1,90,90/64f,new(true,Vector3.Zero),new(true,new(1000,0,0)),true,false);
 Frame(delegateArrived,delegatePawn,91,false,new(40,0,0));
 Check(delegatePawn.BotBrain!.Stops==1&&delegatePawn.BotBrain.Moves==0&&delegateArrived.HoldDelivery.StopOwner.Active,"delegate arrived40 order cannot fabricate a handoff or bypass owner");
 // Deferred requests are bound to the requesting life and brain, never a respawn.
 foreach(bool changeLife in new[]{true,false})
 {
  var oldCancel=new Actor();var oldCancelPawn=new CCitadelPlayerPawn();Frame(oldCancel,oldCancelPawn,92,false,Vector3.Zero);
  oldCancel.HotCancelNative=true;Frame(oldCancel,oldCancelPawn,93,false,Vector3.Zero);
  if(changeLife)oldCancel.Life=2;else oldCancelPawn.BotBrain!.EntityHandle=20;
  Frame(oldCancel,oldCancelPawn,94,true,Vector3.Zero);Frame(oldCancel,oldCancelPawn,95,false,new(1000,0,0));
  Check(oldCancelPawn.BotBrain!.Stops==2&&!oldCancel.PendingIntervalCancellation&&oldCancel.CommonCancellationDropped==1,"life and brain independently reject a deferred cancellation from the previous owner");
 }
 // N9 pin: actual Delegation cancel-before-move call site after release.
 var pinDelegate=new Actor{Executor=LeashMovementExecutor.Delegation,DelegationThreatOverride=true};var pinDelegatePawn=new CCitadelPlayerPawn();
 Frame(pinDelegate,pinDelegatePawn,400,true,Vector3.Zero);
 Check(pinDelegate.HoldDelivery.StopOwner.Active&&pinDelegatePawn.BotBrain!.Stops==1,"delegate pin starts in a real Hold interval");
 var delegateStopOwners=new List<bool>();pinDelegatePawn.BotBrain!.OnStop=()=>delegateStopOwners.Add(pinDelegate.HoldDelivery.StopOwner.Active);
 GlobalVars.TickCount=401;GlobalVars.CurTime=401/64f;
 LeashingNativeController.DelegatedForTest(pinDelegate,pinDelegatePawn,new(1,401,1,false,true,new(true,new(1000,0,0))));
 Check(delegateStopOwners.SequenceEqual(new[]{false})&&!pinDelegate.HoldDelivery.StopOwner.Active,"Delegation cancel-before-move physical Stop observes owner inactive after actual MoveTo handoff");
 Check(pinDelegatePawn.BotBrain.Stops==2&&pinDelegatePawn.BotBrain.Moves==1,"delegate pin has one Hold entry plus one intentional travel cancellation");
 // Negative boundary input: the proposed request has an old epoch after the
 // authoritative parameter epoch advances. The real outer dispatcher normally
 // rejects it first; this pins the Stop site's own stale-authority defence.
 pinDelegate.Port.Parameters.Epoch=2;pinDelegate.DelegationUrgentRevision++;
 GlobalVars.TickCount=402;GlobalVars.CurTime=402/64f;int beforeDelegate=pinDelegatePawn.BotBrain.Stops;
 LeashingNativeController.DelegatedForTest(pinDelegate,pinDelegatePawn,new(1,402,1,false,true,new(true,new(1000,0,0))));
 Check(pinDelegatePawn.BotBrain.Stops==beforeDelegate&&delegateStopOwners.Count==1,"Delegation cancel-before-move sends no Stop for stale epoch authority");
 // N9 pin: exact legacy Apply movement branch, including its preceding Hold call.
 var pinLegacy=new Actor();var pinLegacyPawn=new CCitadelPlayerPawn();GlobalVars.TickCount=410;GlobalVars.CurTime=410/64f;
 LeashingNativeController.ExecuteLegacyMovement(pinLegacy,pinLegacyPawn,new(),new(1,410,1,true,false,new(true,Vector3.Zero)));
 Check(pinLegacyPawn.BotBrain!.Stops==1&&!pinLegacy.NativeOrder.Active&&pinLegacyPawn.BotBrain.ApplyCalls==0,"legacy Apply Hold entry clears order and bypasses legacy cancellation/movement");
 GlobalVars.TickCount=411;GlobalVars.CurTime=411/64f;
 LeashingNativeController.ExecuteLegacyMovement(pinLegacy,pinLegacyPawn,new(),new(1,411,1,false,false));
 Check(pinLegacyPawn.BotBrain.Stops==1,"legacy no-goal after Hold has no tracked order and cannot double the entry Stop");
 var legacyTravel=new Actor();var legacyTravelPawn=new CCitadelPlayerPawn();var legacyStopOwners=new List<bool>();
 legacyTravelPawn.BotBrain!.OnStop=()=>legacyStopOwners.Add(legacyTravel.HoldDelivery.StopOwner.Active);
 GlobalVars.TickCount=420;GlobalVars.CurTime=420/64f;
 LeashingNativeController.ExecuteLegacyMovement(legacyTravel,legacyTravelPawn,new(),new(1,420,1,false,true,new(true,new(1000,0,0))));
 Check(legacyTravel.NativeOrder.Active&&!legacyTravel.HoldDelivery.StopOwner.Active,"legacy Apply moving request has no Hold interval");
 GlobalVars.TickCount=421;GlobalVars.CurTime=421/64f;
 LeashingNativeController.ExecuteLegacyMovement(legacyTravel,legacyTravelPawn,new(),new(1,421,1,false,false));
 Check(legacyStopOwners.SequenceEqual(new[]{false})&&legacyTravelPawn.BotBrain.Stops==1,"legacy Apply intentional no-goal Stop observes owner inactive");
 GlobalVars.TickCount=422;GlobalVars.CurTime=422/64f;
 LeashingNativeController.ExecuteLegacyMovement(legacyTravel,legacyTravelPawn,new(),new(1,422,1,false,true,new(true,new(1000,0,0))));
 Check(legacyTravel.NativeOrder.Active,"legacy stale pin has a tracked order before cancellation");
 GlobalVars.TickCount=423;GlobalVars.CurTime=423/64f;
 LeashingNativeController.ExecuteLegacyMovement(legacyTravel,legacyTravelPawn,new(),new(1,422,1,false,false));
 Check(legacyTravelPawn.BotBrain.Stops==1&&legacyStopOwners.Count==1,"legacy Apply stale tick gives no Stop at actual cancellation site");
 // Zero-propulsion after Hold is not a real movement release.
 var noRoute=new Actor{RouteUnavailable=true};var noRoutePawn=new CCitadelPlayerPawn();
 Frame(noRoute,noRoutePawn,0,true,Vector3.Zero);
 Frame(noRoute,noRoutePawn,1,false,new(1000,0,0));
 Frame(noRoute,noRoutePawn,2,true,Vector3.Zero);
 Check(noRoutePawn.BotBrain!.Stops==1&&noRoutePawn.BotBrain.Moves==0,"failed route/no-propulsion cannot reset the Hold interval or send a facing fallback");
 // Real route propulsion ends the interval; the following Hold gets one new Stop.
 noRoute.RouteUnavailable=false;Frame(noRoute,noRoutePawn,3,false,new(1000,0,0));
 Check(!noRoute.HoldDelivery.StopOwner.Active&&noRoutePawn.BotBrain.Moves==1,"real outside route propulsion releases Stop interval");
 Frame(noRoute,noRoutePawn,4,true,Vector3.Zero);
 Check(noRoutePawn.BotBrain.Stops==2,"new Hold after actual translation gets one new entry Stop");
 // Stale frame releases immediately without a native Stop or hidden movement request.
 int before=noRoutePawn.BotBrain.Stops,moves=noRoutePawn.BotBrain.Moves;
 Frame(noRoute,noRoutePawn,5,true,Vector3.Zero,intentTick:4);
 Check(!noRoute.HoldDelivery.StopOwner.Active&&noRoutePawn.BotBrain.Stops==before&&noRoutePawn.BotBrain.Moves==moves,"stale Hold releases in the frame without native actuation");
 Frame(noRoute,noRoutePawn,6,true,Vector3.Zero);
 Check(noRoutePawn.BotBrain.Stops==before+1,"fresh Hold after stale release establishes a new bounded interval");
 Command(noRoute,noRoutePawn,6,4);
 Check(!noRoute.HoldDelivery.StopOwner.Active,"stale scalar callback releases common owner immediately");
 var gap=new Actor{Executor=LeashMovementExecutor.Valve};var gapPawn=new CCitadelPlayerPawn();
 Frame(gap,gapPawn,15,true,Vector3.Zero);Command(gap,gapPawn,15,14);
 Check(!gap.HoldDelivery.StopOwner.Active,"Valve stale scalar releases common owner without an OWN guard");
 // Life/brain changes get their own owner, while old commands cannot join it.
 var life=new Actor();var lifePawn=new CCitadelPlayerPawn();Frame(life,lifePawn,20,true,Vector3.Zero);Command(life,lifePawn,20);
 lifePawn.IsAlive=false;Frame(life,lifePawn,21,true,Vector3.Zero);Command(life,lifePawn,21,20);
 Check(!life.HoldDelivery.StopOwner.Active,"death releases Hold ownership");
 lifePawn.IsAlive=true;life.Life=2;lifePawn.BotBrain!.EntityHandle=22;Frame(life,lifePawn,22,true,Vector3.Zero);
 Command(life,lifePawn,22,20);Check(!life.HoldDelivery.Fresh,"old-life cached scalar command cannot join new Hold");
 Frame(life,lifePawn,23,true,Vector3.Zero);Command(life,lifePawn,23);
 Check(life.HoldDelivery.Fresh&&life.HoldDelivery.StopOwner.Life==2&&life.HoldDelivery.StopOwner.Brain==22,"respawn current command joins current owner");
 // An absent or throwing native brain never fabricates a returned entry.
 var missing=new Actor();var missingPawn=new CCitadelPlayerPawn();missingPawn.BotBrain!.IsValid=false;
 Frame(missing,missingPawn,30,true,Vector3.Zero);Check(!missing.HoldDelivery.StopOwner.EntryReturned,"missing brain is not an ACK");
 missingPawn.BotBrain.IsValid=true;Frame(missing,missingPawn,31,false,Vector3.Zero);
 Check(missingPawn.BotBrain.Stops==1,"arrival supplies pending shared entry when brain becomes available");
 var failure=new Actor();var failurePawn=new CCitadelPlayerPawn();failurePawn.BotBrain!.Throws=true;
 Frame(failure,failurePawn,32,true,Vector3.Zero);Frame(failure,failurePawn,33,false,Vector3.Zero);
 Check(failurePawn.BotBrain.Stops==1&&!failure.HoldDelivery.StopOwner.EntryReturned,"failed entry is counted and not retried on a reason handoff");
 // Native Valve and Delegation outside-arrival handoffs release the same owner.
 foreach(var executor in new[]{LeashMovementExecutor.Valve,LeashMovementExecutor.Delegation})
 {
  var a=new Actor{Executor=executor};var p=new CCitadelPlayerPawn();
  Frame(a,p,40,true,Vector3.Zero);Frame(a,p,41,false,new(1000,0,0));
  Check(!a.HoldDelivery.StopOwner.Active,"outside native handoff releases common interval");
  Frame(a,p,42,true,Vector3.Zero);Check(p.BotBrain!.Stops==2,"each adapter shares the same two entry Stops around real travel");
 }
}
if(hold&&!arrival)
{
 var a=new Actor{RouteUnavailable=true};var p=new CCitadelPlayerPawn();
 Frame(a,p,97,true,Vector3.Zero);Frame(a,p,98,false,new(1000,0,0));
 Check(a.HoldDelivery.StopOwner.Active,"Hold-only mode cannot treat zero OWN route outcome as a mechanical release");
 Frame(a,p,99,true,Vector3.Zero);
 Check(p.BotBrain!.Stops==1,"Hold-only failed route retains one entry permit");
}
if(arrival)
{
 Check(OwnArrivalInhibit.AttemptFrameIsFresh(263,264,1,1,7,7),"arrival attempt command T accepts current frame T-1");
 Check(OwnArrivalInhibit.AttemptFrameIsFresh(264,264,1,1,7,7),"arrival attempt same-tick phase remains valid");
 Check(!OwnArrivalInhibit.AttemptFrameIsFresh(262,264,1,1,7,7),"arrival attempt T-2 frame remains unknown");
 Check(!OwnArrivalInhibit.AttemptFrameIsFresh(265,264,1,1,7,7),"arrival attempt future frame remains unknown");
 Check(!OwnArrivalInhibit.AttemptFrameIsFresh(263,264,1,2,7,7),"arrival attempt old life remains unknown");
 Check(!OwnArrivalInhibit.AttemptFrameIsFresh(263,264,1,1,6,7),"arrival attempt old epoch remains unknown");

 var unknownPose=new Actor{SelfPoseKnown=false};var unknownPawn=new CCitadelPlayerPawn();Frame(unknownPose,unknownPawn,59,false,Vector3.Zero);
 Check(unknownPose.OwnArrivalFreshness.Released&&unknownPawn.BotBrain!.Stops==0,"unknown own pose releases without a Stop");
 // Isolate command freshness and release helpers from the independent frame guards.
 Check(!OwnArrivalInhibit.CommandIsFresh(true,99,100,2,2),"pre-life scalar cannot pass freshness");
 Check(!OwnArrivalInhibit.CommandIsFresh(true,100,100,1,2),"old-life scalar cannot pass freshness");
 Check(OwnArrivalInhibit.CommandOverride(true,false,false,new(1,0)) is null,"stale scalar releases native axes without zeroing");
 Check(OwnArrivalInhibit.CommandOverride(true,true,true,new(1,0)) is null,"released frame releases native axes even with scalar lease");
 var freshness=new OwnArrivalFreshness();
 Check(freshness.Observe(1,0,false)&&freshness.ReleaseTransitions==1,"first stale observation releases immediately");
 Check(freshness.Observe(1,.1f,false)&&freshness.ReleaseTransitions==1,"stale release counted once");
 Check(!freshness.Observe(1,.2f,true),"fresh evidence resumes route without a new stuck state");
 if(!hold)
 {
  var explicitHold=new Actor();var explicitPawn=new CCitadelPlayerPawn();GlobalVars.TickCount=59;GlobalVars.CurTime=59/64f;
  LeashingNativeController.Run(explicitHold,explicitPawn,new(),new(1,59,1,true,true,new(true,new(60,0,0))));
  Check(explicitHold.WalkCalls==0&&explicitPawn.BotBrain!.Moves==0&&explicitPawn.BotBrain.Stops==1,"Hold60 with MoveRequested true independently inhibits route");
 }

 foreach(float d in new[]{0f,24.999f,25f})
 {
  var a=new Actor();var p=new CCitadelPlayerPawn();Frame(a,p,60,false,new(d,0,0));
  Check(p.BotBrain!.Moves==0&&a.WalkCalls==0&&p.BotBrain.Stops==1&&!a.NeedsJump,"arrival inclusive25 rejects route and jump before provider");
 }
 var outer=new Actor();var outerPawn=new CCitadelPlayerPawn();Frame(outer,outerPawn,61,false,new(25.001f,0,0));
 Check(outer.WalkCalls==1&&outerPawn.BotBrain!.Moves==1,"outside25 still travels");
 var vertical=new Actor{RouteUnavailable=true};var verticalPawn=new CCitadelPlayerPawn();Frame(vertical,verticalPawn,62,false,new(0,0,54));
 Check(vertical.WalkCalls==1&&verticalPawn.BotBrain!.Moves==0,"vertical-only goal cannot create fallback native navigation with zero route XY");
 Check(OwnArrivalInhibit.ObservedRecoveryBits(2,1UL<<44,1UL<<48)==(2UL|(1UL<<44)|(1UL<<48)),"Jump Mantle Innate1 remain observed, never vetoed");
}
Console.WriteLine(JsonSerializer.Serialize(new{verdict="PASS",checks,hold,arrival,scope="exact combined production actuator extraction; native calls inert; physical adherence not proven"}));
return 0;
}
catch(ContractDifference failure)
{Console.WriteLine(JsonSerializer.Serialize(new{verdict="KILLED",reason=failure.Message}));return 1;}
