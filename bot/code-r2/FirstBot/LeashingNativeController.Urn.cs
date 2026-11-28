using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using System.Numerics;
// FAB ROAMING "run the Urn", first pass (N5_URN, default OFF until n2 passes). See src/Utility/UrnPolicy.cs.
// Native reads: our OWN brain's current schedule (the same own-brain readback Delegation/ZiplineWitness use) and
// our OWN pawn's HoldingIdol modifier state. No enemy or idol entity is admitted, so no perception lease is used
// outside CollectUrnCandidates (which reads the live leash-plan frame only for the hero picture).
// Native writes: at most one CancelNativeOrder per Urn commitment, cancelling OUR forced order so the brain
// can resume its own idol schedule. No SetSchedule, no MoveTo, no melee input.
internal static partial class LeashingNativeController
{
    internal static readonly bool UrnEnabled=Environment.GetEnvironmentVariable("N5_URN")=="1";
    private sealed class UrnState
    {
        public string? Schedule;public bool? Holding;public float LastIdolScheduleAt=float.NegativeInfinity;
        public bool CancelIssued,Owning;public float NextReceipt;
    }
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,UrnState> UrnStates=new();

    private static UrnState ObserveUrnNative(Actor a,CCitadelPlayerPawn pawn)
    {
        var s=UrnStates.GetValue(a,_=>new());
        s.Schedule=pawn.BotBrain is{IsValid:true} brain?brain.Schedule:null;
        s.Holding=pawn.ModifierProp?.HasModifierState(EModifierState.HoldingIdol);
        if(UrnPolicy.Classify(s.Schedule)!=UrnNativeState.None){s.LastIdolScheduleAt=GlobalVars.CurTime;s.CancelIssued=false;}
        return s;
    }

    private static void CollectUrnCandidates(Actor a,CCitadelPlayerPawn pawn,PolicyFrame frame,PhaseGateDecision gate)
    {
        if(!UrnEnabled||!gate.CanOffer(PhaseOption.RunUrn)||!a.Scene.Health.TryValue(out float hp)||!a.Scene.MaximumHealth.TryValue(out float max)||max<=0)return;
        var s=ObserveUrnNative(a,pawn);float fraction=hp/max;var self=frame.Self.Position;
        var assessed=UrnPolicy.Assess(new(gate.Phase,fraction,HeroPicture(a,frame,self,fraction),s.Schedule,s.Holding,GlobalVars.CurTime-s.LastIdolScheduleAt));
        bool interesting=assessed.State!=UrnNativeState.None||s.Holding==true;
        if(interesting)EvidenceJournalWorker.EnqueueDiagnostic("N5_URN",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,clock=GameRules.GameClock,phase=gate.Phase.ToString(),
            schedule=s.Schedule,holding=s.Holding,sinceIdolSchedule=GlobalVars.CurTime-s.LastIdolScheduleAt,activity=a.Activity.ToString(),
            assessed.Eligible,assessed.Score,state=assessed.State.ToString(),assessed.CancelOwnOrder,assessed.Reason,
            scope="own brain schedule + own HoldingIdol only; idol position/owner not admitted; Valve brain owns pickup, carry and cash-in"});
        if(!assessed.Eligible)return;
        var choice=new PositionChoice(true,950,PositionEstimate.From(self,SourceId.OwnNative,estimated:true),Estimate.From(assessed.Score,SourceId.Utility),false,EstimateStatus.Estimated);
        OfferPhasePlan(a,new(PhaseOption.RunUrn,ActivityKind.Urn,choice,0,true,assessed.Score,assessed.Reason,950),null,UtilityWinnerLabel.Phase(PhaseOption.RunUrn));
    }

    // Executor: while Urn is the running activity, the native idol schedule owns locomotion (template:
    // RunePlatformOwnsClimb / TryZiplineTravel). Returns true when this tick must issue no MoveTo/Stop.
    private static bool UrnOwnsLocomotion(Actor a,CCitadelPlayerPawn pawn)
    {
        if(!UrnEnabled)return false;
        var s=ObserveUrnNative(a,pawn);
        bool running=a.Runner.Running&&a.Activity==ActivityKind.Urn;
        bool own=false;string action="none";
        if(running&&UrnPolicy.NativeOwns(s.Schedule,s.Holding)){own=true;action="yield-native-idol";}
        else if(running&&s.Schedule==UrnPolicy.ForcedGoSchedule&&GlobalVars.CurTime-s.LastIdolScheduleAt<=UrnPolicy.PreemptedLatchSeconds)
        {
            own=true;
            if(!s.CancelIssued){s.CancelIssued=true;action=CancelNativeOrder(a,pawn)?"cancel-own-forced-go":"cancel-own-forced-go-deferred";}
            else action="await-native-reselect";
        }
        if(own!=s.Owning||action.StartsWith("cancel",StringComparison.Ordinal)||own&&GlobalVars.CurTime>=s.NextReceipt)
        {
            s.NextReceipt=GlobalVars.CurTime+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_URN_EXEC",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,clock=GameRules.GameClock,
                running,own,action,schedule=s.Schedule,holding=s.Holding,sinceIdolSchedule=GlobalVars.CurTime-s.LastIdolScheduleAt});
        }
        s.Owning=own;
        return own;
    }
}
