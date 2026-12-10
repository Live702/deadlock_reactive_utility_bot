using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision.Activities;
using MetaBot.Model;
using Actor=LeashingNativeController.Actor;
internal static class NullLegChecks
{
 internal static void Run()
 {
  int checks=0;void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
  var a=new Actor{Lane=4,RouteUnavailable=true};var pawn=new CCitadelPlayerPawn{Position=new(1585.65625f,-1287.8125f,383.8125f)};
  var goal=new Vector3(63.757202f,-2395.3699f,379.2497f);
  void Frame(int tick,bool hold=false,Vector3? stand=null,ulong epoch=1)
  {
   GlobalVars.TickCount=tick;GlobalVars.CurTime=tick/64f;a.Port.Parameters.Epoch=epoch;
   LeashingNativeController.Run(a,pawn,new(),new(a.Handle,tick,epoch,hold,!hold,new(true,stand??goal)));
  }
  CCitadelUserCmdPB Command(int tick,int? decision=null)
  {
   var cmd=new CCitadelUserCmdPB();cmd.Base!.Forwardmove=.75f;cmd.Base.Leftmove=-.25f;
   var d=decision??tick;LeashingNativeController.ExecuteCommandNative(a,pawn,new ScalarCommandIntent(d,d+2,true,0,0,0,0,0,0,0,0),tick,true,cmd);return cmd;
  }
  Frame(100);
  bool enabled=Environment.GetEnvironmentVariable("N5_OWN_NULL_LEG_DELEGATION")=="1";
  Check(a.OwnNullLegDelegated==enabled,"null authored leg delegates only with named flag ON");
  Check(pawn.BotBrain!.Moves==(enabled?1:0),"run71 far move reaches existing Valve native MoveTo");
  var before=a.Port.Command;var pb=Command(101,100);
  Check(pb.Base!.Forwardmove==(enabled?.75f:0)&&pb.Base.Leftmove==(enabled?-.25f:0),"T-1/T missing-leg handoff preserves real native axes instead of cached zeros");
  Check(a.Port.Command==before,"motor delegation cannot change utility command");
  if(enabled)
  {
   Check(!a.OwnArrivalInhibited,"missing route delegation is not actual arrival");
   int moves=pawn.BotBrain.Moves;Frame(101);Check(pawn.BotBrain.Moves==moves,"stable fallback keeps existing re-path cadence");
   Frame(102,true);Check(!a.OwnNullLegDelegated,"explicit Hold ends delegation");
   var held=Command(102);Check(held.Base!.Forwardmove==0&&held.Base.Leftmove==0,"Hold still owns zero axes");
   Check(pawn.BotBrain.Stops==1,"Hold uses one existing Stop owner after delegation");
   Frame(103);Check(a.OwnNullLegDelegated&&pawn.BotBrain.Moves>moves,"fresh far Move releases common Stop and resumes native movement");
   a.RouteUnavailable=false;Frame(104);Check(!a.OwnNullLegDelegated&&a.NativeWorldMove.Length()>0,"approved own route resumes OWN axes");
   a.RouteUnavailable=true;Frame(105);Check(a.OwnNullLegDelegated,"later null leg can delegate again");
   a.Port.Parameters.Epoch=9;var old=Command(106,105);Check(old.Base!.Forwardmove==0&&old.Base.Leftmove==0,"old-epoch fallback cannot retain native ownership");
   Frame(106,epoch:9);Check(a.OwnNullLegDelegated,"new goal epoch binds a fresh fallback");
   a.Life=2;var oldLife=Command(107,106);Check(oldLife.Base!.Forwardmove==.75f&&oldLife.Base.Leftmove==-.25f,"old-life input RELEASES existing native axes instead of freezing");
   Frame(108,stand:pawn.Position,epoch:10);Check(!a.OwnNullLegDelegated,"actual arrival does not delegate");
  }
  Console.WriteLine($"Null-leg delegation: {checks} PASS (flag={enabled}; real production frame/command/Stop ports, inert native MoveTo)");
 }
}
