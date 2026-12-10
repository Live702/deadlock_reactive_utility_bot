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
bool Step(HoldDeliveryState s,int tick,float nf=1,float nl=0,float of=0,float ol=0,bool joined=true,uint life=1,ulong epoch=1,uint brain=10,float? time=null)
{
 s.Begin(1,life,epoch,tick,1,tick,epoch,true,true);
 s.StopOwner.ObserveNoTranslation(1,life,brain,tick,true,NoTranslationReason.Hold);
 bool fire=s.ObserveNativeIntent(1,life,brain,tick,joined,nf,nl,of,ol,time??tick/64f);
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
 for(int t=32;t<39;t++)Check(!Step(s,t,time:3+t/64f),"new scope still waits K");Check(Step(s,39,time:3+39/64f)&&s.RetaskStopAttempts==2,"actual movement handoff permits one new re-Stop");
}
{
 var s=Core();int calls=0;
 Check(s.StopOwner.DeliverGrantedRetask(false,()=>calls++) is null&&calls==0,"shared port refuses an ungranted extra Stop");
 var denied=new NoTranslationStopOwner();
 Check(denied.DeliverGrantedRetask(true,()=>calls++) is null&&calls==0,"shared port refuses missing current entry acknowledgement");
}
// Live run56 ordering: command T consumes frame T-1, then frame T runs.
// Execute the actual dispatcher and command binding, not a fabricated joined flag.
{
 var a=new Subject.Actor{Handle=1497270987,Executor=LeashMovementExecutor.Ours};var pawn=new CCitadelPlayerPawn();
 GlobalVars.TickCount=263;GlobalVars.CurTime=263/64f;
 Subject.Run(a,pawn,new(),new(a.Handle,263,1,true,false));
 for(int tick=264;tick<=287;tick++)
 {
  GlobalVars.TickCount=tick;GlobalVars.CurTime=tick/64f;
  var command=new CCitadelUserCmdPB();command.Base!.Forwardmove=1;
  command.Base.ButtonsPb!.Buttonstate1=(ulong)(InputButton.Attack|InputButton.Reload);
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(tick-1,tick+1,true,0,0,0,0,0,0,0,0),tick,true,command);
  Check(a.HoldDelivery.JoinedCommands==tick-263,"live T-1/T command joins the delivered Hold lease");
  Check(a.HoldDelivery.NativeIntentSamples==(enabled?tick-263:0),"live T-1/T sample is accepted rather than OwnerGap");
  Check(pawn.BotBrain!.Stops==(enabled&&tick>=271?2:1),"live order invokes one shared-port re-Stop exactly at eighth post-entry command");
  Check(command.Base.Forwardmove==0&&command.Base.Leftmove==0&&pawn.BotBrain.Moves==0,"live Hold re-Stop adds no MoveTo or translation");
  Subject.Run(a,pawn,new(),new(a.Handle,tick,1,true,false));
 }
 Check(a.HoldDelivery.RetaskStopAttempts==(enabled?1:0)&&a.HoldDelivery.StopOwner.RetaskPortCalls==(enabled?1:0),"live pattern uses one quota and the common Stop owner");
 var old=new CCitadelUserCmdPB();old.Base!.Forwardmove=1;
 GlobalVars.TickCount=288;GlobalVars.CurTime=288/64f;
 Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(286,289,true,0,0,0,0,0,0,0,0),288,true,old);
 Check(!a.HoldDelivery.Fresh&&!a.HoldDelivery.StopOwner.Active,"mismatched old scalar still RELEASES instead of actuating");
}
// A scalar can still fit the existing two-tick lease while its W1 frame is too old.
{
 var a=new Subject.Actor{Handle=1497270987,Executor=LeashMovementExecutor.Ours};var pawn=new CCitadelPlayerPawn();
 GlobalVars.TickCount=263;GlobalVars.CurTime=263/64f;Subject.Run(a,pawn,new(),new(a.Handle,263,1,true,false));
 GlobalVars.TickCount=265;GlobalVars.CurTime=265/64f;var command=new CCitadelUserCmdPB();command.Base!.Forwardmove=1;
 Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(263,266,true,0,0,0,0,0,0,0,0),265,true,command);
 Check(a.HoldDelivery.JoinedCommands==1,"T-2 fixture exercises existing scalar lease, not a fabricated joined flag");
 Check(a.HoldDelivery.NativeIntentSamples==0&&a.HoldDelivery.RetaskStopAttempts==0&&pawn.BotBrain!.Stops==1,"T-2 scalar lease is never a fresh W1 witness or re-Stop");
}
// The one-tick allowance is not an unbounded age/owner waiver.
{
 var old=Core();
 Check(!old.ObserveNativeIntent(1,1,10,2,true,1,0,0,0,2/64f)&&old.NativeIntentSamples==0,"two-tick-old frame remains a gap");
 var future=Core();future.Begin(1,1,1,3,1,3,1,true,true);future.StopOwner.ObserveNoTranslation(1,1,10,3,true,NoTranslationReason.Hold);
 Check(!future.ObserveNativeIntent(1,1,10,2,true,1,0,0,0,2/64f)&&future.NativeIntentSamples==0,"future frame/owner remains a gap");
 var prior=Core();prior.Begin(1,1,1,1,1,1,1,true,true);
 Check(!prior.ObserveNativeIntent(1,1,10,2,true,1,0,0,0,2/64f)&&prior.NativeIntentSamples==0,"owner older than joined frame remains a gap");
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
  GlobalVars.TickCount=t;GlobalVars.CurTime=3+t/64f;Subject.Run(a,pawn,new(),new(1,t,1,true,true));var cmd=new CCitadelUserCmdPB();cmd.Base!.Forwardmove=1;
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
  GlobalVars.TickCount=tick;GlobalVars.CurTime=tick/64f;Subject.Run(a,pawn,new(),new(1,tick,1,true,true));
  var command=new CCitadelUserCmdPB();command.Base!.Forwardmove=1;
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(tick,tick+2,true,0,0,0,0,0,0,0,0),tick,true,command);
 }
 GlobalVars.TickCount=3;Subject.Run(a,pawn,new(),new(1,3,1,false,false));
 string receipt=JsonSerializer.Serialize(EvidenceJournalWorker.Last);
 Check(a.HoldDelivery.EntryIntentLatencyCensored&&receipt.Contains("\"phase\":\"hold-end\"")&&receipt.Contains("\"EntryIntentLatencyCensored\":true"),"Hold end immediately receipts unresolved latency as censored");
}
// F1: spend the OLD quota before respawn; otherwise removing its reset is masked.
if(enabled)
{
 var a=new Subject.Actor();var pawn=new CCitadelPlayerPawn();
 for(int tick=0;tick<=20;tick++)
 {
  GlobalVars.TickCount=tick;GlobalVars.CurTime=tick/64f;Subject.Run(a,pawn,new(),new(1,tick,1,true,true));
  var cmd=new CCitadelUserCmdPB();cmd.Base!.Forwardmove=1;
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(tick,tick+2,true,0,0,0,0,0,0,0,0),tick,true,cmd);
 }
 var oldBrain=pawn.BotBrain!;Check(oldBrain.Stops==2&&a.HoldDelivery.RetaskStopAttempts==1,"F1 life1 spends entry plus its one re-Stop");
 pawn.IsAlive=false;GlobalVars.TickCount=21;
 Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(20,22,true,0,0,0,0,0,0,0,0),21,false,new());
 Check(JsonSerializer.Serialize(EvidenceJournalWorker.Last).Contains("LifeEnd"),"F2 actual death receipt distinguishes life-end censor from Hold-end headline");
 a.Life=2;pawn.IsAlive=true;pawn.BotBrain=new Brain{EntityHandle=22};long before=a.HoldDelivery.RetaskStopAttempts;
 for(int tick=200;tick<=232;tick++)
 {
  GlobalVars.TickCount=tick;GlobalVars.CurTime=tick/64f;Subject.Run(a,pawn,new(),new(1,tick,1,true,true));
  var cmd=new CCitadelUserCmdPB();cmd.Base!.Leftmove=1;
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(tick,tick+2,true,0,0,0,0,0,0,0,0),tick,true,cmd);
  Check(pawn.BotBrain.Stops==(tick<208?1:2),"F1 life2 waits K, then exactly one re-Stop through continued persistence");
 }
 Check(a.HoldDelivery.RetaskStopAttempts-before==1&&oldBrain.Stops==2&&pawn.BotBrain.Stops==2,"F1 new life renews quota exactly once; old life unchanged");
}
{
 var s=Core();for(int tick=1;tick<=8;tick++)Step(s,tick);
 Check(s.RetaskStopAttempts==1,"F1 epoch fixture spends old quota first");
 for(int tick=10;tick<17;tick++)Check(!Step(s,tick,epoch:2,time:3+tick/64f),"F3 epoch change does not mint a second quota");
 Check(!Step(s,17,epoch:2,time:3+17/64f)&&s.RetaskStopAttempts==1,"F3 epoch change alone does not end the physical Hold episode");
 for(int tick=18;tick<35;tick++)Check(!Step(s,tick,epoch:2,time:3+tick/64f),"F3 continuous episode quota cannot repeat across epochs");
}
// F2: pure callback gap, without stale/unjoined, scope change or intervention.
{
 var s=Core();Step(s,1);Check(!Step(s,5,0),"F2 zero after three unobserved callbacks cannot trigger");
 Check(s.EntryIntentLatencyCensored&&s.EntryIntentZeroLatencyTicks is null&&s.EntryIntentCensorReasons==HoldIntentCensorReason.CallbackGap,"F2 callback gap ALONE censors rather than reporting five unobserved ticks as exact latency");
}
{
 var s=Core();for(int tick=1;tick<=8;tick++)Step(s,tick);Step(s,9);
 Step(s,13,0);Check(s.RetaskIntentLatencyCensored&&s.RetaskIntentZeroLatencyTicks is null&&s.RetaskIntentCensorReasons==HoldIntentCensorReason.CallbackGap,"F2 re-Stop latency independently censors callback gaps");
}
{
 var s=Core();Step(s,1);Step(s,5);
 s.Begin(1,1,1,6,1,6,1,false,true);
 Check(s.EntryIntentCensorReasons==(HoldIntentCensorReason.CallbackGap|HoldIntentCensorReason.HoldEnd),"F2 Hold end cannot erase an earlier gap; exclude this from uninterrupted Hold-end headline");
 s.CloseIntentTelemetry();Check(s.EntryIntentCensorReasons.HasFlag(HoldIntentCensorReason.CallbackGap),"F2 capture end also preserves earlier reasons");
}
if(enabled)
{
 var a=new Subject.Actor();var pawn=new CCitadelPlayerPawn();
 for(int tick=0;tick<=5;tick++)
 {
  GlobalVars.TickCount=tick;GlobalVars.CurTime=tick/64f;Subject.Run(a,pawn,new(),new(1,tick,1,true,true));
  if(tick is 2 or 3 or 4)continue; // Fresh Hold frames keep arriving; only usercmd callback is missing.
  var cmd=new CCitadelUserCmdPB();cmd.Base!.Forwardmove=tick<5?1:0;
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(tick,tick+2,true,0,0,0,0,0,0,0,0),tick,true,cmd);
 }
 string receipt=JsonSerializer.Serialize(EvidenceJournalWorker.Last);
 Check(a.HoldDelivery.EntryIntentLatencyCensored&&a.HoldDelivery.EntryIntentZeroLatencyTicks is null,"F2 actual command seam observes only callback gap censor");
 Check(receipt.Contains("\"entryCensorReason\":\"CallbackGap\""),"F2 detached receipt names the censor reason");
}
{
 var s=Core();Step(s,4,0);
 Check(s.EntryIntentLatencyCensored&&s.EntryIntentZeroLatencyTicks is null&&s.EntryIntentCensorReasons==HoldIntentCensorReason.CallbackGap,"F2 first available callback after a three-tick gap is censored too");
}
foreach(float separation in new[]{1f,2.1f})
{
 var s=Core();for(int tick=1;tick<=8;tick++)Step(s,tick,time:tick*.01f);
 Check(s.RetaskStopAttempts==1,"F3 first episode spends its re-Stop");
 s.ReleaseForMovement(1,1,9,StopIntervalRelease.Translation);
 s.Begin(1,1,1,10,1,10,1,true,true);s.StopOwner.ObserveNoTranslation(1,1,10,10,true,NoTranslationReason.Hold);
 Check(s.StopOwner.TryClaimEntry(),"F3 second episode has its own shared entry");s.StopOwner.CompleteEntry(true,false);s.RecordSharedStopReturned(10);
 for(int tick=11;tick<18;tick++)Check(!Step(s,tick,time:separation+.01f*(tick-10)),"F3 rate fixture still needs K fresh ticks");
 bool fired=Step(s,18,time:separation+.08f);
 Check(fired==(separation>2)&&s.RetaskStopAttempts==(separation>2?2:1)&&s.RetaskRateLimitedEpisodes==(separation>2?0:1),"F3 episodes 1s apart: one Stop plus one rate-limited window; 2.1s apart: two Stops");
 if(separation==1)
 {
  for(int tick=19;tick<=25;tick++)Check(!Step(s,tick,time:1.08f+(tick-18)*.01f),"F3 continued suppression makes no native call");
  Check(s.RetaskRateLimitedEpisodes==1&&s.RetaskRateLimitedTicks==8,"F3 one suppression event, qualified blocked ticks counted separately");
  Check(Step(s,26,time:2.18f)&&s.RetaskStopAttempts==2,"F3 unspent episode quota can deliver later once actor cooldown clears");
 }
}
// Rate bound is checked through the real callback's game-time projection too.
if(enabled)foreach(float separation in new[]{1f,2.1f})
{
 var a=new Subject.Actor();var pawn=new CCitadelPlayerPawn();
 for(int tick=0;tick<=8;tick++)
 {
  GlobalVars.TickCount=tick;GlobalVars.CurTime=tick*.01f;Subject.Run(a,pawn,new(),new(1,tick,1,true,true));
  var command=new CCitadelUserCmdPB();command.Base!.Forwardmove=1;
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(tick,tick+2,true,0,0,0,0,0,0,0,0),tick,true,command);
 }
 a.HoldDelivery.ReleaseForMovement(1,1,9,StopIntervalRelease.Translation);
 for(int tick=10;tick<=18;tick++)
 {
  GlobalVars.TickCount=tick;GlobalVars.CurTime=separation+(tick-10)*.01f;Subject.Run(a,pawn,new(),new(1,tick,1,true,true));
  var command=new CCitadelUserCmdPB();command.Base!.Leftmove=1;
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(tick,tick+2,true,0,0,0,0,0,0,0,0),tick,true,command);
 }
 Check(pawn.BotBrain!.Stops==(separation>2?4:3),"F3 actual callback: two entries plus only allowed re-Stops");
 Check(a.HoldDelivery.StopOwner.RetaskPortCalls==(separation>2?2:1)&&a.HoldDelivery.RetaskRateLimitedEpisodes==(separation>2?0:1),"F3 actual shared port obeys game-time rate bound");
}
{
 var s=Core();for(int tick=1;tick<=8;tick++)Step(s,tick,time:tick*.01f);
 s.Begin(1,2,1,10,1,10,1,true,true);s.StopOwner.ObserveNoTranslation(1,2,20,10,true,NoTranslationReason.Hold);
 Check(s.StopOwner.TryClaimEntry(),"F3 new life can claim entry independently of actor rate bound");s.StopOwner.CompleteEntry(true,false);s.RecordSharedStopReturned(10);
 for(int tick=11;tick<18;tick++)Check(!Step(s,tick,life:2,brain:20,time:1+(tick-10)*.01f),"F3 new-life persistence still needs K");
 Check(!Step(s,18,life:2,brain:20,time:1.08f)&&s.RetaskRateLimitedEpisodes==1&&s.RetaskStopAttempts==1,"F3 life reset renews quota but cannot bypass actor-wide rate bound");
}
{
 var s=Core();Step(s,1);Check(!Step(s,2,time:float.NaN),"nonfinite game clock cannot grant W1");
 Check(s.EntryIntentCensorReasons.HasFlag(HoldIntentCensorReason.ClockUnknown),"nonfinite clock has explicit censor reason");
}
// Combined binding: arrived Move and epoch changes cannot replenish either Stop permit.
if(enabled)
{
 var a=new Subject.Actor();var pawn=new CCitadelPlayerPawn();
 void Apply(int tick,bool hold,ulong epoch)
 {
  GlobalVars.TickCount=tick;GlobalVars.CurTime=tick/64f;a.Port.Parameters.Epoch=epoch;
  Subject.Run(a,pawn,new(),new(1,tick,epoch,hold,!hold,new(true,Vector3.Zero)));
  var pb=new CCitadelUserCmdPB();pb.Base!.Forwardmove=1;
  Subject.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(tick,tick+2,true,0,0,0,0,0,0,0,0),tick,true,pb);
 }
 for(int tick=0;tick<=8;tick++)Apply(tick,true,1);
 Check(pawn.BotBrain!.Stops==2,"combined initial Hold has entry plus one W1 re-Stop");
 var interval=a.HoldDelivery.StopOwner.Interval;
 Apply(9,false,2);
 for(int tick=10;tick<=30;tick++)Apply(tick,true,3);
 Check(pawn.BotBrain.Stops==2&&a.HoldDelivery.StopOwner.Interval==interval,"combined arrived Move and epoch retain entry and spent W1 quota");
 Check(pawn.BotBrain.Moves==0,"combined arrived Move never sends hidden facing navigation");
 Subject.CloseForTest(a);
 Check(a.HoldDelivery.RetaskIntentCensorReasons.HasFlag(HoldIntentCensorReason.CaptureEnd),"actual final telemetry closes pending re-Stop latency");
 string end=JsonSerializer.Serialize(EvidenceJournalWorker.Last);
 Check(end.Contains("CaptureEnd")&&end.Contains("\"phase\":\"finish\""),"actual final receipt discloses capture-end censor");
}
var report=new{schema="hold-native-intent-witness-v1",verdict=failures.Count==0?"PASS":"DIVERGED",enabled,checks,failures,
 scope="exact production Hold frame and command composition plus shared-owner W1 state; native Stop effect remains unmeasured"};
int option=Array.IndexOf(args,"--output");if(option>=0)File.WriteAllText(args[option+1],JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine(JsonSerializer.Serialize(new{report.verdict,enabled,checks,failures}));return failures.Count==0?0:1;
