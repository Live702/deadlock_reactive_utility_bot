using Bot.Contracts;
using Bot.Perception;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using System.Runtime.CompilerServices;

internal static partial class LeashingNativeController
{
    private static readonly bool ZiplineMetricsEnabled=Environment.GetEnvironmentVariable("N5_ZIPLINE_METRICS")=="1";
    private sealed class ZiplineMetricHost
    {
        internal uint Life;internal int NextReceipt;internal string Stage="";
        internal readonly ZiplineTripMetrics Counts=new();
    }
    private static readonly ConditionalWeakTable<Actor,ZiplineMetricHost> ZiplineMetrics=new();
    private static void BeginZiplineMetrics(Actor a,ZiplineTravelHost trip,WorldPoint origin,WorldPoint goal,double now)
    {
        if(!ZiplineMetricsEnabled)return;
        var m=ZiplineMetrics.GetValue(a,_=>new());
        if(m.Counts.Active){m.Counts.Censor("CensoredByNewTripOrLife");EmitZiplineMetrics(a,m,null,"CensoredByNewTripOrLife");}
        m.Life=a.Life;m.Stage="Approach";m.NextReceipt=0;
        m.Counts.Begin(trip.Route,origin,goal,World(trip.Exit),now);
        EmitZiplineMetrics(a,m,null,"TripStarted");
    }
    private static void RecordZiplineMetricRequest(Actor a,bool board,bool accepted=true)
    {
        if(!ZiplineMetricsEnabled||!ZiplineMetrics.TryGetValue(a,out var m)||m.Life!=a.Life)return;
        if(board)m.Counts.Board(accepted);else m.Counts.Dismount();
        EmitZiplineMetrics(a,m,null,board?"BoardRequestReturned":"DismountInputRequested");
    }
    private static void ObserveZiplineTripMetrics(AbilityAttemptEvent e,bool requestPosition=false)
    {
        if(!ZiplineMetricsEnabled)return;
        var c=e.Controller;if(c is not{IsValid:true}||!Controllers.TryGetValue(c.EntityHandle,out var seat))return;
        var pawn=c.GetHeroPawn();if(pawn is not{IsValid:true}||!Actors.TryGetValue(pawn.EntityHandle,out var a)||a.Controller!=c.EntityHandle
            ||!ZiplineMetrics.TryGetValue(a,out var m)||!m.Counts.Active)return;
        if(m.Life!=a.Life||a.Life!=seat.Life||!pawn.IsAlive)
        {m.Counts.Censor("LifeOrDeathCensored");EmitZiplineMetrics(a,m,null,"LifeOrDeathCensored");return;}
        if(!ZiplineTrips.TryGetValue(a,out var trip)||trip.Path==null)return;
        var zip=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.Ability_ZipLine)?.Schema as Schema.CCitadel_Ability_ZipLine;
        var position=World(pawn.Position);
        if(!float.IsFinite(position.X)||!float.IsFinite(position.Y)||!float.IsFinite(position.Z))
        {m.Counts.Censor("OwnPositionNonfinite");EmitZiplineMetrics(a,m,null,"OwnPositionNonfinite");return;}
        int nearest=-1;float nearestDistance=float.PositiveInfinity;
        foreach(var node in trip.Path.Nodes.AsSpan())
        {
            float d=Bot.Utility.ZiplineTravelPolicy.Distance(position,node.Position);
            if(d<nearestDistance){nearestDistance=d;nearest=node.Index;}
        }
        if(!float.IsFinite(nearestDistance))
        {m.Counts.Censor("NodeDistanceUnknown");EmitZiplineMetrics(a,m,null,"NodeDistanceUnknown");return;}
        var sample=new ZiplineMetricObservation(GlobalVars.TickCount,GlobalVars.CurTime,
            pawn.ModifierProp?.HasModifierState(EModifierState.UsingZipline),zip is null?null:(int)zip.m_eAttachState,zip?.m_iAttachedZipLineLane,
            position,pawn.Schema is Schema.CCitadelPlayerPawn physical?physical.m_hGroundEntity is{IsValid:true}:null,
            ZiplineCatalogue.Progress(trip.Path,position),nearest,nearestDistance,trip.Trip.Stage.ToString());
        string? change=m.Counts.Observe(sample);bool stageChanged=m.Stage!=sample.ControlStage;m.Stage=sample.ControlStage;
        if(requestPosition||change!=null||stageChanged||sample.Tick>=m.NextReceipt)
        {m.NextReceipt=sample.Tick+64;EmitZiplineMetrics(a,m,sample,change??(requestPosition?"DismountRequestPosition":stageChanged?"ControlStageChanged":"PhysicalSample"));}
    }
    private static void EmitZiplineMetrics(Actor a,ZiplineMetricHost m,ZiplineMetricObservation? sample,string reason)
    {
        var x=m.Counts;double now=GlobalVars.CurTime;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_ZIPLINE_METRIC",new{actor=a.Handle,life=m.Life,team=a.Team,lane=a.Lane,trip=x.Trip,
            tick=GlobalVars.TickCount,time=now,reason,stage=m.Stage,outcome=x.Outcome,x.Active,
            path=x.Route.Path,entryNode=x.Route.Entry,intendedExitNode=x.Route.Exit,x.Route.Direction,
            origin=x.Origin,goal=x.Goal,intendedExit=x.Exit,started=x.Started,elapsed=x.Elapsed(now),
            plannedWalkSeconds=x.Route.WalkSeconds,plannedRideSeconds=x.Route.RideSeconds,plannedSaving=x.Route.Saving,
            walkToExitModel=x.WalkToExitModel,savingToExitModel=x.SavingToExitModel(now),
            projectedTotalSavingModel=sample is{} s?x.ProjectedTotalSavingModel(now,s.Position):null,
            x.BoardAttempts,x.ScheduleAccepted,x.DismountRequests,x.Mounted,x.MountedAt,x.DetachedAt,
            x.DetachNearestNode,x.DetachNodeDistance,x.DetachGrounded,x.WrongLaneObserved,x.NoProgressObserved,x.MaximumDropAfterDetach,
            x.Samples,x.UnknownSamples,x.GapTicks,physical=sample,
            scope="OBSERVER ONLY; actor/life/trip join. Schedule accepted is not mount; grounded exit is not final goal. Walk savings are MODEL counterfactual, not measured walking. Gaps/death/end-of-record censor, airborne detach alone is not a proven fall."});
    }
}
