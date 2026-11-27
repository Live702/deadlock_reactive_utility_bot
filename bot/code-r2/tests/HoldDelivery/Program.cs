using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Decision.Activities;
using MetaBot.Model;
using MetaBot.Movement.Legacy;
using Subject=LeashingNativeController;
int checks=0;var failures=new List<string>();
void Check(bool pass,string message){checks++;if(!pass)failures.Add(message);}
bool enabled=Environment.GetEnvironmentVariable("N5_HOLD_DELIVERY")=="1";
foreach(var executor in Enum.GetValues<LeashMovementExecutor>())
{
 var a=new Subject.Actor{Executor=executor};var pawn=new CCitadelPlayerPawn();var scratch=new CCitadelUserCmdPB();
 for(int i=0;i<3840;i++)
 {
  GlobalVars.TickCount=i;
  bool consumed=Subject.Frame(a,pawn,scratch,new(1,i,1,true,true));
  Check(consumed==enabled,$"{executor} Hold consumes stale MoveRequested at{i}");
  if(!enabled)continue;
  Check(pawn.BotBrain!.Stops==1,$"{executor} exactly one entry Stop at{i}");
  Check(!a.NativeOrder.Active&&!a.NativeFacingOrder.Active&&a.Follower==null&&!a.NeedsJump,$"{executor} clears movement mechanics");
  var cmd=new CCitadelUserCmdPB();cmd.Base!.Forwardmove=200;cmd.Base.Leftmove=-150;
  ulong native=(ulong)(InputButton.Attack|InputButton.Reload|InputButton.Jump|InputButton.Forward|InputButton.Mantle);
  cmd.Base.ButtonsPb!.Buttonstate1=cmd.Base.ButtonsPb.Buttonstate2=cmd.Base.ButtonsPb.Buttonstate3=native;
  var scalar=new ScalarCommandIntent(i,i+2,true,1,1,0,0,0,0,0,0);
  Check(Subject.Command(a,scalar,i,true,cmd),"current scalar lease joins");
  if(executor==LeashMovementExecutor.Ours)
  {Check(cmd.Base.Forwardmove==0&&cmd.Base.Leftmove==0,"Own hold zeros axes");Check(cmd.Base.ButtonsPb.Buttonstate1==(native&~(ulong)InputButton.Forward)&&cmd.Base.ButtonsPb.Buttonstate2==cmd.Base.ButtonsPb.Buttonstate1&&cmd.Base.ButtonsPb.Buttonstate3==cmd.Base.ButtonsPb.Buttonstate1,"only directional bits suppressed; aim/recovery preserved");}
  else Check(cmd.Base.Forwardmove==200&&cmd.Base.ButtonsPb.Buttonstate1==native,"Valve/delegation native channels remain unsupported and untouched");
  Check(cmd.Base.View==new Vector3(5,45,0),"Hold preserves native aim view");
 }
 if(!enabled)continue;
 Check(a.HoldDelivery.ExpectedCommandFrames==3840&&a.HoldDelivery.JoinedCommandFrames==3840&&a.HoldDelivery.JoinedCommands==3840&&a.HoldDelivery.MissingCommandFrames==0,"all requested60s frame/command joins accounted");
 GlobalVars.TickCount=3840;Check(!Subject.Frame(a,pawn,scratch,new(1,3840,1,false,true)),"fresh movement replacement releases Hold");
 Check(!a.HoldDelivery.Active,"release clears Hold latch");
 GlobalVars.TickCount=3841;Subject.Frame(a,pawn,scratch,new(1,3841,1,true,true));Check(pawn.BotBrain!.Stops==1,"logical Move without mechanical handoff cannot mint another shared entry Stop");
 GlobalVars.TickCount=3842;a.Port.Parameters.Epoch=2;Subject.Frame(a,pawn,scratch,new(1,3842,2,true,true));Check(pawn.BotBrain.Stops==1&&a.HoldDelivery.Edge==3,"replacement epoch changes Hold edge without minting shared entry Stop");
 var stale=new ScalarCommandIntent(3842,3844,true,0,0,0,0,0,0,0,0);
 Check(!Subject.Command(a,stale,3845,true,scratch)&&a.HoldDelivery.GapCommands==1,"expired scalar is counted gap, never success");
 a.Life=2;Check(!Subject.Command(a,stale,3842,true,scratch)&&a.HoldDelivery.GapCommands==2,"old life scalar cannot join");
 GlobalVars.TickCount=3843;Subject.Frame(a,pawn,scratch,new(1,3843,2,true,true));Check(pawn.BotBrain.Stops==2,"respawn fresh Hold has its own shared entry");
 GlobalVars.TickCount=3844;Subject.Frame(a,pawn,scratch,new(9,3844,2,true,true));Check(pawn.BotBrain.Stops==2&&!a.HoldDelivery.Active,"wrong actor cannot get a Stop or active lease");
 Check(a.HoldDelivery.InvalidFrames==1,"invalid Hold denominator retained");
}
if(enabled)
{
 var pending=new Subject.Actor();var pawn=new CCitadelPlayerPawn();var cmd=new CCitadelUserCmdPB();GlobalVars.TickCount=1;pawn.BotBrain!.IsValid=false;
 Subject.Frame(pending,pawn,cmd,new(1,1,1,true,true));Check(pending.HoldDelivery.StopAttempts==0,"missing brain cannot falsely acknowledge Stop");
 GlobalVars.TickCount=2;pawn.BotBrain.IsValid=true;Subject.Frame(pending,pawn,cmd,new(1,2,1,true,true));Check(pawn.BotBrain.Stops==1,"pending Stop delivered when brain appears");
 GlobalVars.TickCount=5;Subject.Frame(pending,pawn,cmd,new(1,5,1,true,true));Check(pending.HoldDelivery.MissingCommandFrames==2&&pending.HoldDelivery.UnknownFrameTicks==2,"missing command callbacks and missing frame ticks retained");
 var fault=new Subject.Actor();var broken=new CCitadelPlayerPawn();broken.BotBrain!.Throws=true;GlobalVars.TickCount=10;Subject.Frame(fault,broken,cmd,new(1,10,1,true,true));
 GlobalVars.TickCount=11;Subject.Frame(fault,broken,cmd,new(1,11,1,true,true));Check(broken.BotBrain.Stops==1&&fault.HoldDelivery.StopFailures==1&&fault.HoldDelivery.StopReturned==0,"throwing Stop is one failed attempt, never success or spam");
 var urgent=new Subject.Actor();var cancelled=new CCitadelPlayerPawn();cancelled.BotBrain!.Stop();Subject.Frame(urgent,cancelled,cmd,new(1,11,1,true,true),true);
 Check(cancelled.BotBrain.Stops==1&&urgent.HoldDelivery.CoalescedStops==1,"prior same-callback cancellation coalesces instead of second Stop");
}
// Execute the production dispatcher and delegated actuator prefix, not a test-side
// if(Hold) shim. The scripted native port only counts requests and supplies values.
foreach(var executor in Enum.GetValues<LeashMovementExecutor>())
{
 var a=new Subject.Actor{Executor=executor};var pawn=new CCitadelPlayerPawn();var cmd=new CCitadelUserCmdPB();
 GlobalVars.TickCount=0;GlobalVars.CurTime=0;
 Subject.Run(a,pawn,cmd,new(1,0,1,false,true,new(true,new(1000,0,0))));
 Check(pawn.BotBrain!.Moves==1,$"{executor} real dispatcher initial movement");
 for(int tick=1;tick<=120;tick++)
 {
  GlobalVars.TickCount=tick;GlobalVars.CurTime=tick/64f;
  // Repeated hot cancellation must coalesce with the common edge, not add Stops.
  a.HotCancelNative=true;
  Subject.Run(a,pawn,cmd,new(1,tick,1,true,true,new(true,new(60,0,0)),FireRequested:true));
  if(enabled)Check(!a.Delegation.HasActiveRequest&&pawn.BotBrain.Stops==1&&pawn.BotBrain.Moves==1&&a.WalkCalls==(executor==LeashMovementExecutor.Ours?1:0),$"{executor} actual actuator held: no route, MoveTo, repeated Stop");
  var native=new CCitadelUserCmdPB();native.Base!.Forwardmove=500;native.Base.Leftmove=-300;
  native.Base.ButtonsPb!.Buttonstate1=(ulong)(InputButton.Attack|InputButton.Reload|InputButton.Forward);
  native.Base.Viewangles!.Y=35;
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(tick,tick+2,true,1,1,0,0,0,0,0,0),tick,true,native);
  Check(native.Base.Viewangles.Y==35,"actual command composition preserves native view");
  Check((native.Base.ButtonsPb.Buttonstate1&(ulong)(InputButton.Attack|InputButton.Reload))==(ulong)(InputButton.Attack|InputButton.Reload),"actual Hold preserves aim fire/reload");
  if(enabled&&executor==LeashMovementExecutor.Ours)Check(native.Base.Forwardmove==0&&native.Base.Leftmove==0&&(native.Base.ButtonsPb.Buttonstate1&1544UL)==0,"actual final Own Hold translation is zero");
 }
 GlobalVars.TickCount=121;GlobalVars.CurTime=2;
 Subject.Run(a,pawn,cmd,new(1,121,1,false,true,new(true,new(1000,0,0))));
 if(enabled)Check(pawn.BotBrain.Moves==2&&pawn.BotBrain.Stops==1,$"{executor} release immediately resumes real actuator");
 if(enabled&&executor==LeashMovementExecutor.Ours)
 {
  var released=new CCitadelUserCmdPB();
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(121,123,true,1,0,0,0,0,0,0,0),121,true,released);
  Check(released.Base!.Forwardmove!=0,"fresh movement command releases zero-axis override");
 }
 Check(a.AimCalls==122,"movement Hold does not skip independent aim delegation");
}
if(enabled)
{
 var a=new Subject.Actor();var pawn=new CCitadelPlayerPawn();var cmd=new CCitadelUserCmdPB();
 for(int i=0;i<4;i++){GlobalVars.TickCount=i;pawn.IsOnGround=i is 0 or 3;Subject.Frame(a,pawn,cmd,new(1,i,1,true,false));}
 Check(a.HoldDelivery.VerticalTakeoffs==1&&a.HoldDelivery.VerticalLandings==1&&a.HoldDelivery.MotionGaps==0,"contiguous Hold motion witnesses one vertical cycle");
 GlobalVars.TickCount=7;pawn.IsOnGround=false;Subject.Frame(a,pawn,cmd,new(1,7,1,true,false));
 Check(a.HoldDelivery.MotionGaps==3&&a.HoldDelivery.VerticalTakeoffs==1,"motion trace gaps cannot manufacture zero or a new cycle");
 GlobalVars.TickCount=8;a.SelfPoseKnown=false;Subject.Frame(a,pawn,cmd,new(1,8,1,true,false));
 Check(a.HoldDelivery.MotionGaps==4,"unknown own pose counted instead of grounded zero");
}
if(enabled)
{
 foreach(var executor in Enum.GetValues<LeashMovementExecutor>())
 {
  var a=new Subject.Actor{Executor=executor};var pawn=new CCitadelPlayerPawn();var cmd=new CCitadelUserCmdPB();
  GlobalVars.TickCount=0;pawn.BotBrain!.Schedule="SCHED_BOT_IDLE";Subject.Run(a,pawn,cmd,new(1,0,1,true,true));
  Check(pawn.BotBrain.Stops==1,"retask baseline one entry Stop");
  GlobalVars.TickCount=1;pawn.BotBrain.Schedule="SCHED_BOT_PUSH_LANE";Subject.Run(a,pawn,cmd,new(1,1,1,true,true));
  Check(pawn.BotBrain.Stops==1&&a.HoldDelivery.RetaskStopAttempts==0,"native name-only idle->movement cannot fire without certified witness");
  Check(a.HoldDelivery.RetaskBeforeSchedule==null&&a.HoldDelivery.RetaskAfterSchedule==null,"UNKNOWN witness has no fabricated retask receipt");
  for(int i=2;i<30;i++){GlobalVars.TickCount=i;pawn.BotBrain.Schedule=i%2==0?"SCHED_BOT_IDLE":"SCHED_BOT_PUSH_LANE";Subject.Run(a,pawn,cmd,new(1,i,1,true,true));}
  Check(pawn.BotBrain.Stops==1&&a.HoldDelivery.IdleWitnessUnknownFrames==30,"all missing witness frames counted; zero extra Stops");
  Check(pawn.BotBrain.Moves==0&&a.AimCalls==30,"retask handling never injects MoveTo or skips independent aim");
  var expired=new ScalarCommandIntent(29,31,true,0,0,0,0,0,0,0,0);Subject.Command(a,expired,32,true,cmd);
  Check(!a.HoldDelivery.Fresh&&!a.HoldDelivery.Active,"expiry immediately relinquishes active Hold");
  GlobalVars.TickCount=33;pawn.BotBrain.Schedule="SCHED_BOT_IDLE";Subject.Run(a,pawn,cmd,new(1,33,1,true,true));
  GlobalVars.TickCount=34;pawn.BotBrain.Schedule="SCHED_BOT_PUSH_LANE";Subject.Run(a,pawn,cmd,new(1,34,1,true,true));
  Check(a.HoldDelivery.RetaskStopAttempts==0,"stale Release cannot create an unknown witness");
  a.Life=2;GlobalVars.TickCount=35;pawn.BotBrain.Schedule="SCHED_BOT_IDLE";Subject.Run(a,pawn,cmd,new(1,35,1,true,true));
  GlobalVars.TickCount=36;pawn.BotBrain.Schedule="SCHED_BOT_PUSH_LANE";Subject.Run(a,pawn,cmd,new(1,36,1,true,true));
  Check(a.HoldDelivery.RetaskStopAttempts==0,"new life cannot fabricate a native inactivity witness");
 }
 var gap=new Subject.Actor();var bp=new CCitadelPlayerPawn();var cp=new CCitadelUserCmdPB();GlobalVars.TickCount=0;
 bp.BotBrain!.Schedule="SCHED_BOT_IDLE";Subject.Run(gap,bp,cp,new(1,0,1,true,true));
 GlobalVars.TickCount=1;bp.BotBrain.Schema=null;Subject.Run(gap,bp,cp,new(1,1,1,true,true));
 GlobalVars.TickCount=2;bp.BotBrain.Schema=new DeadworksManaged.Game.Schema.CAI_BaseNPC();bp.BotBrain.Schedule="SCHED_BOT_PUSH_LANE";Subject.Run(gap,bp,cp,new(1,2,1,true,true));
 Check(bp.BotBrain.Stops==1&&gap.HoldDelivery.NativeReadbackGaps==3&&gap.HoldDelivery.RawNativeReadFailures==1,"every incomplete control witness and native read failure is explicit");
}
if(enabled)
{
 var a=new Subject.Actor();var pawn=new CCitadelPlayerPawn();var cmd=new CCitadelUserCmdPB();GlobalVars.TickCount=100;
 Subject.Frame(a,pawn,cmd,new(1,100,1,true,false));a.Life=2;
 var scalar=new ScalarCommandIntent(100,102,true,0,0,0,0,0,0,0,0);
 Check(!Subject.Command(a,scalar,100,true,cmd)&&a.HoldDelivery.GapCommands==1,"old life independently rejected before any expiry can mask the gate");
}
if(enabled)
{
 var state=new HoldDeliveryState();
 state.Begin(1,1,1,0,1,0,1,true,true);state.ClaimStop();state.CompleteStop(true,false);
 state.ObserveNative(true,true,false,"SCHED_BOT_IDLE",0,0,0);
 Check(state.ObserveNative(true,false,true,"SCHED_BOT_PUSH_LANE",0,0,1),"first retask permit exercised");state.CompleteRetaskStop(true);
 state.Begin(1,1,1,2,1,2,1,false,true); // Mechanical outcome is already-arrived, not a handoff.
 state.Begin(1,1,1,3,1,3,1,true,true);state.ClaimStop();state.CompleteStop(true,false);
 state.ObserveNative(true,true,false,"SCHED_BOT_IDLE",0,0,3);
 Check(!state.ObserveNative(true,false,true,"SCHED_BOT_PUSH_LANE",0,0,4),"arrived Move/reason change cannot replenish same-life/epoch retask quota");
 state.ReleaseForMovement(1,1,5,StopIntervalRelease.OutsideArrivalHandoff);
 state.Begin(1,1,1,6,1,6,1,true,true);state.ClaimStop();state.CompleteStop(true,false);
 state.ObserveNative(true,true,false,"SCHED_BOT_IDLE",0,0,6);
 Check(state.ObserveNative(true,false,true,"SCHED_BOT_PUSH_LANE",0,0,7),"genuine outside-arrival handoff ends previous Hold scope");
}
if(enabled)
{
 foreach(var executor in Enum.GetValues<LeashMovementExecutor>())
 {
  var a=new Subject.Actor{Executor=executor};var pawn=new CCitadelPlayerPawn();var scratch=new CCitadelUserCmdPB();
  GlobalVars.TickCount=200;GlobalVars.CurTime=200/64f;pawn.BotBrain!.Schedule="SCHED_BOT_IDLE";
  Subject.Run(a,pawn,scratch,new(1,200,1,true,true,new(true,new(60,0,0)),FireRequested:true));
  GlobalVars.TickCount=201;pawn.BotBrain.Schedule="SCHED_BOT_PUSH_LANE";
  Subject.Run(a,pawn,scratch,new(1,201,1,true,true,new(true,new(60,0,0)),FireRequested:true));
  Check(pawn.BotBrain.Stops==1&&a.HoldDelivery.RetaskStopAttempts==0,"old life has entry only while native witness is UNKNOWN");
  var oldBrain=pawn.BotBrain;var oldScalar=new ScalarCommandIntent(201,203,true,1,1,0,0,0,1,1,0);
  pawn.IsAlive=false;GlobalVars.TickCount=202;
  var dead=new CCitadelUserCmdPB();dead.Base!.Forwardmove=500;dead.Base.Leftmove=-300;dead.Base.ButtonsPb!.Buttonstate1=8193;
  // Apply's dead-pawn guard skips frame production; the actual consumer tail must
  // revoke the old scalar lease and zero the stopped command, not renew Hold.
  Subject.ExecuteCommandNative(a,pawn,oldScalar,202,false,dead);
  Check(!a.HoldDelivery.Active&&!a.HoldDelivery.Fresh&&a.HoldDelivery.GapCommands==1,"death releases Hold immediately and counts the command gap");
  Check(oldBrain.Stops==1&&oldBrain.Moves==0,"death cannot issue another Stop or hidden MoveTo");
  Check(dead.Base.Forwardmove==0&&dead.Base.Leftmove==0&&dead.Base.ButtonsPb.Buttonstate1==0,"actual dead-command cleanup clears translation and fire");
  a.Life=2;pawn.IsAlive=true;pawn.BotBrain=new Brain{EntityHandle=0x20000002,Schedule="SCHED_BOT_IDLE"};GlobalVars.TickCount=203;
  var beforeFresh=new CCitadelUserCmdPB();Subject.ExecuteCommandNative(a,pawn,oldScalar,203,true,beforeFresh);
  Check(pawn.BotBrain.Stops==0&&a.HoldDelivery.GapCommands==2,"respawn cannot reuse old-life command as a fresh Hold");
  Subject.Run(a,pawn,scratch,new(1,203,1,true,true,new(true,new(60,0,0)),FireRequested:true));
  var alive=new CCitadelUserCmdPB();alive.Base!.Viewangles!.Y=35;alive.Base.ButtonsPb!.Buttonstate1=8193;
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(203,205,true,0,0,0,0,0,0,0,0),203,true,alive);
  Check(pawn.BotBrain.Stops==1&&pawn.BotBrain.Moves==0,"fresh respawn Hold gets exactly one new entry Stop");
  Check(alive.Base.Viewangles.Y==35&&alive.Base.ButtonsPb.Buttonstate1==8193,"respawn Hold preserves active native aim/fire with no facing MoveTo");
  GlobalVars.TickCount=204;pawn.BotBrain.Schedule="SCHED_BOT_PUSH_LANE";
  Subject.Run(a,pawn,scratch,new(1,204,1,true,true,new(true,new(60,0,0)),FireRequested:true));
  Check(pawn.BotBrain.Stops==1&&pawn.BotBrain.Moves==0&&a.HoldDelivery.RetaskStopAttempts==0,"respawn remains entry-only without certified witness");
 }
}
if(enabled)
{
 // Structural positive logic remains tested separately; a moving observation
 // without a preceding known idle MUST NOT spend the future retask permit.
 var state=new HoldDeliveryState();state.Begin(1,1,1,0,1,0,1,true,true);state.ClaimStop();state.CompleteStop(true,false);
 Check(!state.ObserveNative(true,false,true,"SCHED_BOT_PUSH_LANE",0,0,0),"entry Stop return alone is not idle");
 Check(!state.ObserveNative(true,false,true,"SCHED_BOT_PUSH_LANE",0,0,1)&&state.RetaskStopAttempts==0,"Gap B never triggers speculative retry");
}
var report=new{schema="hold-delivery-tests-v1",verdict=failures.Count==0?"PASS":"DIVERGED",enabled,checks,failures,scope="actual production Hold frame/Stop and command-filter methods plus lifecycle; actual native frame dispatch, delegated request prefix and final command composition executed"};
int output=Array.IndexOf(args,"--output");if(output>=0)File.WriteAllText(args[output+1],JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine(JsonSerializer.Serialize(new{report.verdict,enabled,checks,failures=failures.Count}));
return failures.Count==0?0:1;
