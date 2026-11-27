using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Fixtures;
using MetaBot.Model;
using MetaBot.Movement.Legacy;
using Actor=LeashingNativeController.Actor;
internal static class ShortHoldChecks
{
 internal static void Run()
 {
  int checks=0;void Check(bool x,string label){checks++;if(!x)throw new Exception(label);}
  bool enabled=Environment.GetEnvironmentVariable("N5_OWN_SHORT_HOLD_CONTINUE")=="1";
  void Frame(Actor a,CCitadelPlayerPawn p,int tick,bool hold,ulong epoch=1,int? intentTick=null,Vector3? stand=null)
  {
   GlobalVars.TickCount=tick;GlobalVars.CurTime=tick/64f;a.Port.Parameters.Epoch=epoch;
   LeashingNativeController.Run(a,p,new(),new(a.Handle,intentTick??tick,epoch,hold,!hold,new(true,stand??(hold?p.Position:new Vector3(500,0,0)))));
  }
  CCitadelUserCmdPB Command(Actor a,CCitadelPlayerPawn p,int tick,int decisionTick)
  {
   GlobalVars.TickCount=tick;GlobalVars.CurTime=tick/64f;
   var c=new CCitadelUserCmdPB();c.Base!.Forwardmove=.9f;c.Base.Leftmove=.3f;
   c.Base.ButtonsPb!.Buttonstate1=(ulong)(InputButton.Attack|InputButton.Reload);
   c.Base.Viewangles!.Y=123;
   LeashingNativeController.ExecuteCommandNative(a,p,new(decisionTick,decisionTick+2,true,a.NativeWorldMove.X,a.NativeWorldMove.Y,0,0,0,0,0,0),tick,p.IsAlive,c);
   return c;
  }
  var a=new Actor();var p=new CCitadelPlayerPawn();Frame(a,p,100,false);int moves=p.BotBrain!.Moves,walks=a.WalkCalls;
  Frame(a,p,101,true);var original=a.Port.Command;var c=Command(a,p,102,101);
  Check(a.Port.Command==original,"continuation cannot mutate utility Hold/epoch/goal");
  Check(c.Base!.Viewangles!.Y==123&&(c.Base.ButtonsPb!.Buttonstate1&(ulong)(InputButton.Attack|InputButton.Reload))==(ulong)(InputButton.Attack|InputButton.Reload),"native aim/fire channels unchanged");
  if(!enabled)
  {
   Check(a.NativeWorldMove==Vector2.Zero&&p.BotBrain.Stops==1&&a.HoldDelivery.Requested,"default OFF keeps real Hold Stop and zero axes");
   Check(!a.ShortHold.FrameWasContinuation,"OFF never authorizes a continuation");
   Console.WriteLine($"SHORT_HOLD OFF PASS {checks}");return;
  }
  Check(a.NativeWorldMove.X>0&&c.Base.Forwardmove!=0,"frameT/commandT+1 continues actual cached leg axes");
  Check(!a.OwnArrivalInhibited&&!a.HoldDelivery.Requested&&p.BotBrain.Stops==0,"grace is disclosed continuation, not delivered/inhibited Hold");
  Check(p.BotBrain.Moves==moves&&a.WalkCalls==walks,"short Hold issues no MoveTo or Walk/replan");
  for(int t=102;t<=113;t++)Frame(a,p,t,true,(ulong)t);
  Check(p.BotBrain.Stops==0&&a.ShortHold.FrameWasContinuation,"epoch renewals cannot prematurely cancel a bounded grace");
  var boundary=Command(a,p,114,113);
  Check(boundary.Base!.Forwardmove==0&&boundary.Base.Leftmove==0,"T+1 command stops exactly when wall/simulation grace expires");
  Frame(a,p,114,true,999);
  Check(p.BotBrain.Stops==1&&a.HoldDelivery.Requested&&a.NativeWorldMove==Vector2.Zero,"long Hold reaches existing Stop owner after0.2s");
  for(int t=115;t<145;t++)Frame(a,p,t,true,(ulong)t);
  Check(p.BotBrain.Stops==1&&!a.ShortHold.FrameWasContinuation,"continued Hold epochs cannot re-arm or spam Stops");
  Frame(a,p,145,false);Frame(a,p,146,true);
  Check(a.ShortHold.FrameWasContinuation&&p.BotBrain.Stops==1,"actual fresh Move can re-arm the next independent short Hold");
  foreach(string bad in new[]{"arrival","missing-leg","life","brain","stale","safety","urgent","pending","death","no-pose","gap","vertical-only"})
  {
   var x=new Actor();var y=new CCitadelPlayerPawn();Frame(x,y,200,false);
   switch(bad)
   {
    case "arrival":y.Position=new(475,0,0);break; // inclusive25u bound
    case "vertical-only":y.Position=new(500,0,-40);break;
    case "missing-leg":x.RouteUnavailable=true;Frame(x,y,201,false);break;
    case "life":x.Life=2;break;
    case "brain":y.BotBrain!.EntityHandle++;break;
    case "safety":x.HotCancelNative=true;break;
    case "urgent":x.UtilityGoals.UrgentRevision++;break;
    case "pending":x.PendingIntervalCancellation=true;break;
    case "death":y.IsAlive=false;break;
    case "no-pose":x.SelfPoseKnown=false;break;
   }
   int next=bad=="missing-leg"?202:bad=="gap"?203:201;
   Frame(x,y,next,true,intentTick:bad=="stale"?next-1:null);
   Check(!x.ShortHold.FrameWasContinuation,$"{bad} forbids old-leg continuation");
  }
  var edge=new Actor();var edgePawn=new CCitadelPlayerPawn();Frame(edge,edgePawn,250,false);edgePawn.Position=new(474.99f,0,0);Frame(edge,edgePawn,251,true);
  Check(edge.ShortHold.FrameWasContinuation,"25.01XYu is outside the inclusive25u leg-arrival inhibit");
  // Command freshness/life/brain/epoch are checked independently of the frame.
  foreach(string bad in new[]{"epoch","life","brain","stale","safety"})
  {
   var x=new Actor();var y=new CCitadelPlayerPawn();Frame(x,y,300,false);Frame(x,y,301,true);
   if(bad=="epoch")x.Port.Parameters.Epoch++;
   if(bad=="life")x.Life++;
   if(bad=="brain")y.BotBrain!.EntityHandle++;
   if(bad=="safety")x.HotCancelNative=true;
   var z=Command(x,y,bad=="stale"?304:302,301);
   Check(bad=="safety"?z.Base!.Forwardmove==0:z.Base!.Forwardmove==.9f,$"{bad}: safety zeros, stale/ownership loss releases native axes");
  }
  var valve=new Actor{Executor=LeashMovementExecutor.Valve};var vp=new CCitadelPlayerPawn();Frame(valve,vp,400,false);Frame(valve,vp,401,true);
  Check(!valve.ShortHold.FrameWasContinuation&&vp.BotBrain!.Stops==1,"Valve adapter unchanged even with prototype ON");
  var empty=new Actor();var ep=new CCitadelPlayerPawn();Frame(empty,ep,500,true);
  Check(ep.BotBrain!.Moves==0&&ep.BotBrain.Stops==1&&!empty.ShortHold.FrameWasContinuation,"Hold without previous movement never invents a leg");
  // Pure deadline/clock tests exercise exact doubles beyond the live64Hz grid.
  var state=new OwnShortHoldContinuation();state.RememberMove(1,1,10,0,0,Vector3.Zero,new(500,0,0));
  Check(state.Continue(1,1,10,1,1,.01,Vector3.Zero,true,false,false),"pure setup");
  Check(state.CommandAxes(1,1,10,1,1,2,.01+OwnShortHoldContinuation.MaximumSeconds,true,false)==Vector2.Zero,"exact0.2s boundary cannot leak cached axes");
  Check(state.CommandAxes(1,1,10,1,1,2,-1,true,false)==null,"clock rewind releases command axes");
  Check(!state.Continue(1,1,10,2,2,-1,Vector3.Zero,true,false,false),"frame clock rewind cancels old leg");
  Check(!state.Continue(1,1,10,3,3,1,Vector3.Zero,true,false,false),"clock recovery without a fresh Move cannot re-arm old leg");
  Console.WriteLine($"SHORT_HOLD ON PASS {checks}");
 }
}
