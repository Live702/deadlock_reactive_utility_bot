using System.Reflection;
using DeadworksManaged.Api;
using MetaBot.Model;

internal static partial class LeashingNativeController
{
    private static readonly string AimTelemetrySource=typeof(LeashingNativeController).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion??"UNKNOWN";
    private static void CaptureAimAdmission(Actor a,CCitadelPlayerPawn pawn,int tick,long auditId,uint chosen,uint? observer,System.Numerics.Vector3 point,string kind)
    {
        try
        {
            // Capture already froze this observer's view. This copies the cache only.
            var view=TeamKnowledge.CopyOwnView(pawn);
            a.AimTelemetry.Admit(new(a.Life,tick,auditId,chosen,observer,point,view.Alive?view.Eye:null,a.Scene.Self.HasValue?a.Scene.Self.Value:null,kind));
        }
        catch{a.AimTelemetry.Fault();}
    }
    private static void CaptureAimCommand(Actor a,CCitadelUserCmdPB command,int tick)
    {
        try{var view=command.Base?.Viewangles;a.AimTelemetry.NativeCommand(new(a.Life,tick,a.NativeInputCalls,view?.Y,view?.X));}
        catch{a.AimTelemetry.Fault();}
    }
    private static void CaptureAimCorrection(Actor a,ValveAimResearchAdapter.TargetReceipt receipt,int tick,string phase)
    {
        try
        {
            a.AimTelemetry.Readback(new(a.Life,receipt.Tick,receipt.Brain,receipt.Chosen,receipt.EnemyBefore,receipt.EnemyAfter,receipt.SetEnemyIssued,receipt.Status));
            if(receipt.SetEnemyIssued)EmitAimObservation(a,false,tick,0,phase);
        }
        catch{a.AimTelemetry.Fault();}
    }
    private static void EmitAimObservation(Actor a,bool shot,int tick,uint recipient,string phase="modifier-event")
    {
        try
        {
            if(a.AimTelemetry.Capture(shot,tick,a.Life,a.Handle,a.NativeChosen,recipient) is{} observation)
                a.AimTelemetry.Queued(EvidenceJournalWorker.EnqueueDiagnostic("N5_AIM_ADAPTER_OBSERVATION",new{version=1,sourcePin=AimTelemetrySource,actor=a.Handle,controller=a.Controller,team=a.Team,lane=a.Lane,phase,commandAnglePhase="cached command callback entry; order within tick unproved",eyeSource="cached TeamKnowledge own EyePosition; independent semantics UNKNOWN",rootSource="cached scene self pose; freshness not certified",observation},includeFields:true));
        }
        catch{a.AimTelemetry.Fault();}
    }
    internal static void FinishAimTelemetry()
    {
        foreach(var a in Actors.Values)
            try{EvidenceJournalWorker.EnqueueDiagnostic("N5_AIM_ADAPTER_TELEMETRY_SUMMARY",new{actor=a.Handle,life=a.Life,summary=a.AimTelemetry.Summary()});}
            catch{a.AimTelemetry.Fault();}
    }
}
