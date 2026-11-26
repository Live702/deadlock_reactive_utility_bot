using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Selection;
internal static partial class LeashingNativeController
{
    private static readonly bool RetreatMovementWindowEnabled=Environment.GetEnvironmentVariable("N5_RETREAT_MOVEMENT_WINDOW")=="1";
    private static bool UpdateRetreatWindow(Actor a,uint brain,in LeashCommand intent,PositionEstimate self,Vector3? velocity,bool valid,DelegationNativeState native)
    {
        if(!RetreatMovementWindowEnabled)return false;
        float range=1300;
        if(a.EnemyGuardian.HasValue)foreach(var hazard in a.StructureHazards)
            if(!hazard.Walker&&Vector3.Distance(hazard.Position,a.EnemyGuardian.Value)<128)range=MathF.Max(range,hazard.GuardianRange);
        bool available=valid&&a.Team==2&&a.Executor==LeashMovementExecutor.Delegation&&!DelegationHoldExperiment&&intent.MoveRequested&&!intent.HoldOnly&&native.Schedule!=null&&Bots.AiEnabled;
        a.RetreatWindow.Update(new(a.Life,brain,GlobalVars.TickCount,GlobalVars.CurTime,available,a.Activity==ActivityKind.RetreatHeal,
            native.Schedule=="SCHED_MOVE_WITHOUT_GOAL",native.Schedule=="SCHED_FORCED_GO"&&native.TaskIndex>0,self,intent.Stand,a.EnemyGuardian,range,velocity??default,velocity.HasValue));
        return a.RetreatWindow.Active;
    }
    internal static void CancelRetreatWindow(uint actor,string reason)
    {if(RetreatMovementWindowEnabled&&Actors.TryGetValue(actor,out var a))a.RetreatWindow.Cancel(GlobalVars.CurTime,reason);}
    private static bool TryApplyRetreatWindow(Actor a,CCitadelUserCmdPB command,int tick,bool running,out ValveAimResearchAdapter.CommandReceipt? receipt)
    {
        receipt=null;if(!RetreatMovementWindowEnabled||a.Executor!=LeashMovementExecutor.Delegation)return false;
        if(!running||a.Activity!=ActivityKind.RetreatHeal){a.RetreatWindow.Cancel(GlobalVars.CurTime,"command-invalid-or-retreat-ended");return false;}
        if(!a.RetreatWindow.TryMove(a.Life,tick,GlobalVars.CurTime,out var move))return false;
        receipt=ValveAimResearchAdapter.ComposeRetreatMovement(command,move);
        if(!receipt.MovementAxesWritten)a.RetreatWindow.Cancel(GlobalVars.CurTime,"command-projection-unavailable");
        return true;
    }
}
