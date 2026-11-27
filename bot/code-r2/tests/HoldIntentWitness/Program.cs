using System.Numerics;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Decision.Activities;
using MetaBot.Model;
using MetaBot.Movement.Legacy;
using Subject=LeashingNativeController;
int checks=0;var failures=new List<string>();
void Check(bool value,string text){checks++;if(!value)failures.Add(text);}
bool enabled=Environment.GetEnvironmentVariable("N5_HOLD_RETASK_W1")=="1";
HoldDeliveryState Core(bool returned=true)
{
 var s=new HoldDeliveryState();s.Begin(1,1,1,0,1,0,1,true,true);
 s.StopOwner.ObserveNoTranslation(1,1,10,0,true,NoTranslationReason.Hold);
 Check(s.StopOwner.TryClaimEntry(),"core entry gets shared owner permit");s.StopOwner.CompleteEntry(returned,false);
 s.ObserveSharedEntry(returned,false);if(returned)s.RecordSharedStopReturned(0);return s;
}
bool Step(HoldDeliveryState s,int tick,float nf=1,float nl=0,float of=0,float ol=0,bool joined=true,uint life=1,ulong epoch=1,uint brain=10)
{
 s.Begin(1,life,epoch,tick,1,tick,epoch,true,true);
 s.StopOwner.ObserveNoTranslation(1,life,brain,tick,true,NoTranslationReason.Hold);
 bool fire=s.ObserveNativeIntent(1,life,brain,tick,joined,nf,nl,of,ol);
 if(fire){s.CompleteRetaskStop(true);s.RecordSharedStopReturned(tick,true);}return fire;
}
// Exact K boundary, entry-tick exclusion, one quota even with zero/nonzero alternation.
{
 var s=Core();Check(!Step(s,0),"entry Stop tick is not a persistence tick");
 for(int t=1;t<8;t++)Check(!Step(s,t),$"never before K: {t}");
 Check(Step(s,8)&&s.RetaskStopAttempts==1&&s.RetaskTriggerTick==8,"eighth fresh post-return tick grants one re-Stop");
 for(int t=9;t<=160;t++)Check(!Step(s,t,t%17==0?0:1),"persistence after quota is count-only");
 Check(s.EntryIntentLatencyCensored&&s.EntryIntentZeroLatencyTicks is null,"re-Stop intervention censors entry attribution");
 Check(s.NativeIntentWindowStarts>1&&s.NativeIntentWindowResets>1,"K-window starts and resets are counted");
 Check(s.RetaskStopAttempts==1&&s.UnsupportedContinuation>100,"quota cannot refill on a new persistence or zero crossing");
 Check(s.RetaskIntentZeroLatencyTicks==9,"returned re-Stop to first observed native zero measured in engine ticks");
}
{
 var s=Core(false);for(int t=1;t<32;t++)Check(!Step(s,t),"failed entry Stop never enables W1");
 Check(s.RetaskStopAttempts==0&&s.EntryStopIntentTick is null,"failure has no fabricated return/latency origin");
}
{
 var s=Core(false);s.RecordSharedStopReturned(0); // Telemetry alone is not the owner's ACK.
 for(int tick=1;tick<24;tick++)Check(!Step(s,tick),"only shared owner ACK is authority, even with a telemetry origin");
}
foreach(bool gap in new[]{false,true})
{
 var s=Core();for(int t=1;t<=4;t++)Check(!Step(s,t),"partial streak before interruption");
 Check(!Step(s,5,gap?1:0,joined:!gap),"zero or unjoined callback breaks streak");
 for(int t=6;t<13;t++)Check(!Step(s,t),"full new K required after break");
 Check(Step(s,13),"eighth new sample after break triggers");
}
{
 var s=Core();for(int t=1;t<=4;t++)Step(s,t);
 for(int i=0;i<20;i++)Check(!Step(s,4),"same-tick duplicate never advances persistence");
 Check(s.NativeIntentStreak==4&&s.NativeIntentDuplicates==20,"duplicate count and streak exact");
 Check(!Step(s,6)&&s.NativeIntentStreak==1,"skipped tick breaks continuity");
 for(int t=7;t<13;t++)Check(!Step(s,t),"gap cannot shorten K");Check(Step(s,13),"K fresh ticks after gap trigger");
 Step(s,14,0);Check(s.EntryIntentLatencyCensored&&s.EntryIntentZeroLatencyTicks is null,"gap cannot fabricate a latency");
}
foreach(var axes in new[]{new Vector2(1,0),new Vector2(0,1)})
{
 var s=Core();for(int t=1;t<16;t++)Check(!Step(s,t,1,0,axes.X,axes.Y),"our nonzero axis vetoes W1");
 Check(s.RetaskStopAttempts==0&&s.OwnedAxesNonzeroFrames==15,"both owned axis gates counted");
 for(int t=16;t<23;t++)Check(!Step(s,t,0,1),"left-only native intent also requires K fresh ticks");
 Check(Step(s,23,0,1),"native left alone is a movement-intent witness");
}
{
 var s=Core();Check(!Step(s,1,0)&&s.EntryIntentZeroLatencyTicks==1,"entry Stop to native zero exact one tick");
 Check(!Step(s,2,float.NaN)&&s.NativeIntentStreak==0,"nonfinite native axis is unknown");
 Check(!Step(s,3,1,0,float.PositiveInfinity)&&s.NativeIntentStreak==0,"nonfinite owned axis is unknown");
 for(int t=4;t<11;t++)Check(!Step(s,t),"unknown samples cannot shorten K");Check(Step(s,11),"full fresh window after unknown");
 Check(!Step(s,12,0)&&s.RetaskIntentZeroLatencyTicks==1,"re-Stop to zero measured independently");
}
{
 var s=Core();for(int t=1;t<8;t++)Step(s,t);
 Check(!Step(s,8,brain:11)&&s.RetaskStopAttempts==0,"old brain entry ACK cannot authorize replacement brain");
 Check(!Step(s,9,life:2,brain:12)&&s.RetaskStopAttempts==0,"old-life ACK cannot cross respawn");
}
{
 var s=Core();for(int t=1;t<=8;t++)Step(s,t);
 s.Begin(1,1,1,9,1,9,1,false,true); // Arrived Move is not translation.
 for(int t=10;t<30;t++)Check(!Step(s,t),"logical Move without mechanical release cannot replenish quota");
 s.ReleaseForMovement(1,1,30,StopIntervalRelease.OutsideArrivalHandoff);
 s.Begin(1,1,1,31,1,31,1,true,true);s.StopOwner.ObserveNoTranslation(1,1,10,31,true,NoTranslationReason.Hold);
 Check(s.StopOwner.TryClaimEntry(),"actual handoff permits a new shared entry");s.StopOwner.CompleteEntry(true,false);s.RecordSharedStopReturned(31);
 for(int t=32;t<39;t++)Check(!Step(s,t),"new scope still waits K");Check(Step(s,39)&&s.RetaskStopAttempts==2,"actual movement handoff permits one new re-Stop");
}
{
 var s=Core();int calls=0;
 Check(s.StopOwner.DeliverGrantedRetask(false,()=>calls++) is null&&calls==0,"shared port refuses an ungranted extra Stop");
 var denied=new NoTranslationStopOwner();
 Check(denied.DeliverGrantedRetask(true,()=>calls++) is null&&calls==0,"shared port refuses missing current entry acknowledgement");
}
// Actual production NativeAim dispatcher + before/after command callback, native-free.
foreach(var executor in Enum.GetValues<LeashMovementExecutor>())
{
 var a=new Subject.Actor{Executor=executor};var pawn=new CCitadelPlayerPawn();
 for(int t=0;t<=32;t++)
 {
  GlobalVars.TickCount=t;GlobalVars.CurTime=t/64f;
  Subject.Run(a,pawn,new(),new(1,t,1,true,true,FireRequested:true));
  var cmd=new CCitadelUserCmdPB();cmd.Base!.Forwardmove=1;cmd.Base.Leftmove=0;cmd.Base.Viewangles!.Y=37;
  cmd.Base.ButtonsPb!.Buttonstate1=(ulong)(InputButton.Attack|InputButton.Reload);
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(t,t+2,true,1,1,0,0,0,0,0,0),t,true,cmd);
  bool triggers=enabled&&executor==LeashMovementExecutor.Ours&&t>=8;
  Check(pawn.BotBrain!.Stops==(triggers?2:1),$"{executor} real callback exact K/quota at{t}");
  Check(cmd.Base.Viewangles.Y==37&&(cmd.Base.ButtonsPb.Buttonstate1&8193)==8193,"re-Stop preserves aim/fire/reload");
  Check(pawn.BotBrain.Moves==0,"W1 emits no hidden MoveTo");
 }
 Check(a.AimCalls==33,"W1 does not skip aim lifecycle");
 if(enabled&&executor==LeashMovementExecutor.Ours)Check(a.HoldDelivery.RetaskIntentZeroLatencyTicks is null&&a.HoldDelivery.UnsupportedContinuation>0,"never-zero native stream remains pending, counted not claimed successful");
}
foreach(string physical in new[]{"knockback","zipline","push"})
foreach(bool ownedNonzero in new[]{false,true})
{
 var a=new Subject.Actor{Executor=ownedNonzero?LeashMovementExecutor.Valve:LeashMovementExecutor.Ours};var pawn=new CCitadelPlayerPawn();
 for(int t=0;t<24;t++)
 {
  GlobalVars.TickCount=t;GlobalVars.CurTime=t/64f;
  pawn.AbsVelocity=physical=="knockback"?new(500,0,100):physical=="zipline"?new(0,0,1200):new(0,40,0);
  pawn.Position+=pawn.AbsVelocity/64f;pawn.IsOnGround=physical=="push";
  Subject.Run(a,pawn,new(),new(1,t,1,true,true));
  var cmd=new CCitadelUserCmdPB();cmd.Base!.Forwardmove=ownedNonzero?1:0; // Zero native intent or nonzero final owned axes.
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(t,t+2,true,0,0,0,0,0,0,0,0),t,true,cmd);
 }
 Check(pawn.BotBrain!.Stops==1&&a.HoldDelivery.RetaskStopAttempts==0,physical+" pose/velocity cannot trigger native-intent witness; ownedNonzero="+ownedNonzero);
}
if(enabled)
{
 var a=new Subject.Actor();var pawn=new CCitadelPlayerPawn();
 for(int t=0;t<=4;t++)
 {
  GlobalVars.TickCount=t;Subject.Run(a,pawn,new(),new(1,t,1,true,true));
  var cmd=new CCitadelUserCmdPB();cmd.Base!.Forwardmove=t<2?1:0;
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(t,t+2,true,0,0,0,0,0,0,0,0),t,true,cmd);
 }
 Check(a.HoldDelivery.EntryIntentZeroLatencyTicks==2,"actual callback measures first-zero latency");
 string receipt=JsonSerializer.Serialize(EvidenceJournalWorker.Last);
 Check(receipt.Contains("\"EntryIntentZeroLatencyTicks\":2")&&receipt.Contains("\"w1Threshold\":8"),"detached receipt exposes latency and fixed K");
 // Death invalidates the join; fresh respawn needs its own shared owner entry.
 GlobalVars.TickCount=5;pawn.IsAlive=false;
 Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(4,6,true,0,0,0,0,0,0,0,0),5,false,new());
 Check(!a.HoldDelivery.Fresh&&a.HoldDelivery.RetaskStopAttempts==0,"death cannot complete old persistence");
 a.Life=2;pawn.IsAlive=true;pawn.BotBrain=new Brain{EntityHandle=20};
 for(int t=6;t<=14;t++)
 {
  GlobalVars.TickCount=t;Subject.Run(a,pawn,new(),new(1,t,1,true,true));var cmd=new CCitadelUserCmdPB();cmd.Base!.Forwardmove=1;
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(t,t+2,true,0,0,0,0,0,0,0,0),t,true,cmd);
  Check(pawn.BotBrain.Stops==(t==14?2:1),"respawn K uses new-life shared ACK only");
 }
}
{
 var s=Core();Step(s,1);s.CloseIntentTelemetry();
 Check(s.EntryIntentLatencyCensored&&s.EntryIntentZeroLatencyTicks is null,"finish marks an unresolved Stop-to-zero latency censored");
}
if(enabled)
{
 var a=new Subject.Actor();var pawn=new CCitadelPlayerPawn();
 for(int t=0;t<30;t++)
 {
  GlobalVars.TickCount=t;pawn.BotBrain!.Throws=t>0;
  Subject.Run(a,pawn,new(),new(1,t,1,true,true));var cmd=new CCitadelUserCmdPB();cmd.Base!.Forwardmove=1;
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(t,t+2,true,0,0,0,0,0,0,0,0),t,true,cmd);
 }
 Check(pawn.BotBrain!.Stops==2&&a.HoldDelivery.RetaskStopFailures==1&&a.HoldDelivery.RetaskStopReturned==0,"throwing re-Stop consumes quota without retry or fabricated return");
 Check(a.HoldDelivery.StopOwner.RetaskPortCalls==1&&a.HoldDelivery.StopOwner.RetaskPortFailures==1,"extra Stop passes through shared owner port once");
 Check(a.HoldDelivery.RetaskStopIntentTick is null,"failed re-Stop has no returned latency origin");
}
if(enabled)
{
 var a=new Subject.Actor();var pawn=new CCitadelPlayerPawn();
 for(int tick=0;tick<3;tick++)
 {
  GlobalVars.TickCount=tick;Subject.Run(a,pawn,new(),new(1,tick,1,true,true));
  var command=new CCitadelUserCmdPB();command.Base!.Forwardmove=1;
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(tick,tick+2,true,0,0,0,0,0,0,0,0),tick,true,command);
 }
 GlobalVars.TickCount=3;Subject.Run(a,pawn,new(),new(1,3,1,false,false));
 string receipt=JsonSerializer.Serialize(EvidenceJournalWorker.Last);
 Check(a.HoldDelivery.EntryIntentLatencyCensored&&receipt.Contains("\"phase\":\"hold-end\"")&&receipt.Contains("\"EntryIntentLatencyCensored\":true"),"Hold end immediately receipts unresolved latency as censored");
}
var report=new{schema="hold-native-intent-witness-v1",verdict=failures.Count==0?"PASS":"DIVERGED",enabled,checks,failures,
 scope="exact production Hold frame and command composition plus shared-owner W1 state; native Stop effect remains unmeasured"};
int option=Array.IndexOf(args,"--output");if(option>=0)File.WriteAllText(args[option+1],JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine(JsonSerializer.Serialize(new{report.verdict,enabled,checks,failures}));return failures.Count==0?0:1;
