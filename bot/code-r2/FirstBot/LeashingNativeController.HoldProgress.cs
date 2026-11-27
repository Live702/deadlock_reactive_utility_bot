using Bot.Utility;
using MetaBot.Decision.Activities;
using MetaBot.Model;
using System.Numerics;
using DeadworksManaged.Api;
internal static partial class LeashingNativeController
{
    private static readonly bool HoldProgressEnabled=Environment.GetEnvironmentVariable("N5_HOLD_PROGRESS")=="1";
    private static readonly bool HoldProgressRecoveryEnabled=Environment.GetEnvironmentVariable("N5_HOLD_PROGRESS_RECOVERY")=="1";
    private sealed class HoldProgressMemory
    {
        internal readonly HoldProgressPolicy Policy=new();
        internal HoldProgressDecision Decision=new(false,"NotObserved",0);
        internal float NextReceipt;
    }
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,HoldProgressMemory> HoldProgressMemories=new();
    private static void ObserveHoldProgress(Actor a,CCitadelPlayerPawn pawn)
    {
        if(!HoldProgressEnabled)return;
        var memory=HoldProgressMemories.GetValue(a,_=>new());
        float? lag=a.FrontObservedTick==GlobalVars.TickCount&&a.Front.TryValue(out float front)?front-LaneGeometryCatalog.Current[a.Lane].ProjectXY(pawn.Position,a.Team).Progress:null;
        bool useful=a.Targets.Any(t=>t.Alive&&t.AdmittedTick==GlobalVars.TickCount&&t.Position.HasValue&&
            Vector3.Distance(pawn.Position,t.Position.Value)<=Math.Min(a.Range,1200)&&a.Admitted.TryGetValue(t.Handle,out var seen)&&CurrentShotAdmission.Own(seen,a.Handle,GlobalVars.CurTime));
        var previous=memory.Decision;
        memory.Decision=memory.Policy.Observe(true,new(a.UtilityGoals.Actor,GlobalVars.CurTime,World(pawn.Position),lag,useful,
            a.HotView.DamageFractionPerSecond>0,a.UtilityGoals.ThreatOverride,a.NativeGunFired));
        if(memory.Decision.SuppressCurrentPose!=previous.SuppressCurrentPose||GlobalVars.CurTime>=memory.NextReceipt)
        {
            memory.NextReceipt=GlobalVars.CurTime+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_HOLD_PROGRESS",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,decision=memory.Decision,
                recoveryFix=HoldProgressRecoveryEnabled,recoveryHoldExpired=HoldProgressPolicy.ExpireRecoveryHold(HoldProgressRecoveryEnabled,memory.Decision,
                    a.Scene.Health.TryValue(out float ownHealth)?ownHealth:null,a.Scene.MaximumHealth.TryValue(out float ownMaximum)?ownMaximum:null),frontLag=lag,usefulTarget=useful,ownShots=a.NativeGunFired,underFire=a.HotView.DamageFractionPerSecond>0,safety=a.UtilityGoals.ThreatOverride,
                scope="shared expired current-pose exclusion: LanePresence and flagged full-health recovery only; existing snapped alternatives and structure costs decide; no forced waypoint or native completion"});
        }
    }
    private static bool SuppressStalledCurrentPose(Actor a,int purpose,Vector3 point)
    {
        if(!HoldProgressEnabled||!CurrentPoseHold(a,point)||!HoldProgressMemories.TryGetValue(a,out var memory)||!memory.Decision.SuppressCurrentPose)return false;
        return purpose==0||purpose==2&&HoldProgressPolicy.ExpireRecoveryHold(HoldProgressRecoveryEnabled,memory.Decision,
            a.Scene.Health.TryValue(out float hp)?hp:null,a.Scene.MaximumHealth.TryValue(out float maximum)?maximum:null);
    }
}
