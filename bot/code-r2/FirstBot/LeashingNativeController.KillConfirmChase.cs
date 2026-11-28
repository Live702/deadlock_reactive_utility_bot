using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using System.Numerics;
// N5_KILL_CONFIRM_CHASE (default OFF). The chase is a FightWinnable/FightHero phase candidate (the lane-fight option,
// unlocked in every phase) toward the committed hero's last SEEN position, scored by the one formula:
//   TargetKillValue.WithTravel(seen kill estimate, travel) - destination danger - health cost (the roaming Offer terms).
// It reads only the admitted frame plus the public alive state of the committed handle (death is public).
internal static partial class LeashingNativeController
{
    internal static readonly bool ChaseTeamSightEnabled=Environment.GetEnvironmentVariable("N5_CHASE_TEAM_SIGHT")=="1";
    internal static readonly bool KillConfirmChaseEnabled=Environment.GetEnvironmentVariable("N5_KILL_CONFIRM_CHASE")=="1";
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,KillConfirmChase> KillChases=new();
    private const int KillChaseCandidateId=950;
    static void CollectKillConfirmChase(Actor a,PolicyFrame frame,PhaseGateDecision gate)
    {
        if(!KillConfirmChaseEnabled||!PhaseGateEnabled||a.PhaseDecision is null)return;
        if(!a.Scene.Health.TryValue(out float hp)||!a.Scene.MaximumHealth.TryValue(out float max)||max<=0)return;
        var chase=KillChases.GetValue(a,_=>new());var self=frame.Self.Position;double now=frame.Time;
        var seen=new List<KillConfirmSighting>(5);
        foreach(var e in frame.AdmittedEntities)
        {
            // N5_CHASE_TEAM_SIGHT (n2 2b): for the ACTIVE chase target, any admitted sighting (own LOS, ally LOS, native team
            // reveal memory) up to LostSeconds old keeps it, from its own observation time. Beginning still needs fresh sight.
            bool chased=ChaseTeamSightEnabled&&chase.Active&&e.Handle==chase.Target;
            float maxAge=chased?(float)KillConfirmChase.LostSeconds:.25f;
            if(e.Kind!="EnemyHero"||e.Alive!=true||e.Team==a.Team||!(e.EvidenceAt is{} at&&float.IsFinite(at)&&frame.Time>=at&&frame.Time-at<=maxAge))continue;
            var estimate=KillValueFor(a,true,e,null,hp,FightFocusFireEnabled?AlliedHeroesNear(a,frame,e.Position):0);
            seen.Add(new(e.Handle,estimate,World(e.Position),Vector3.Distance(self,e.Position),e.VisibleHealthFraction,chased?e.EvidenceAt:null));
        }
        bool wasActive=chase.Active;uint target=chase.Target;
        bool dead=wasActive&&CBaseEntity.FromHandle(target) is not{IsValid:true,IsAlive:true};
        var end=chase.Step(now,a.Life,hp/max,dead,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(seen));
        if(end!=KillConfirmEnd.None){Receipt("End",target,end,null,null,null);if(chase.Active)Receipt("Begin",chase.Target,KillConfirmEnd.None,null,null,null);}
        else if(!wasActive&&chase.Active)Receipt("Begin",chase.Target,KillConfirmEnd.None,null,null,null);
        if(!chase.Active)return;
        var last=new Vector3(chase.LastPosition.X,chase.LastPosition.Y,chase.LastPosition.Z);
        var offset=self-last;if(offset.LengthSquared()>.01f)offset=Vector3.Normalize(offset)*MathF.Min(a.Range*.8f,700);
        var point=last+offset;float travel=Vector3.Distance(self,point)/RoamingSpeedPrior;
        float value=TargetKillValue.WithTravel(chase.LastEstimate,travel);
        float danger=OneValueUnitEnabled?DestinationRealThreat(a,frame,point,hp):ScoreStructurePoint(a,self,point).Total;
        float healthCost=(1-hp/max)*8;float score=value-danger-healthCost;
        if(chase.Priced(score) is var priced&&priced!=KillConfirmEnd.None){Receipt("End",target,priced,value,danger,healthCost);return;}
        a.Snaps++;if(Nav.GetNearestPoint(point,maxDistance:250,hull:0) is not{} snapped)return;
        var choice=new PositionChoice(true,KillChaseCandidateId,PositionEstimate.From(snapped,SourceId.NativeRouteSample,estimated:true),Estimate.From(score,SourceId.Utility),false,EstimateStatus.Estimated);
        OfferPhasePlan(a,new(PhaseOption.FightWinnable,ActivityKind.FightHero,choice,chase.Target,true,score,"KillConfirmChase_OneFormula",KillChaseCandidateId),null,UtilityWinnerLabel.Phase(PhaseOption.FightWinnable));
        if(GlobalVars.TickCount>=chase.NextReceiptTick){chase.NextReceiptTick=GlobalVars.TickCount+64;Receipt("Offer",chase.Target,KillConfirmEnd.None,value,danger,healthCost);}

        void Receipt(string what,uint handle,KillConfirmEnd reason,float? v,float? d,float? h)
            =>EvidenceJournalWorker.EnqueueDiagnostic("N5_KILL_CONFIRM_CHASE",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,what,target=handle,end=reason.ToString(),
                value=v,danger=d,healthCost=h,score=v-d-h,started=chase.StartedAt,lastSeen=chase.LastSeenAt,unseenFor=now-chase.LastSeenAt,
                estimate=new{chase.LastEstimate.Value,chase.LastEstimate.Souls,chase.LastEstimate.Health,chase.LastEstimate.HealthSeen,chase.LastEstimate.TimeToKill,chase.LastEstimate.KillProbability},
                ownHealth=hp/max,lostSeconds=KillConfirmChase.LostSeconds,beginRadius=KillConfirmChase.BeginRadius,
                scope="committed candidate re-priced each plan by the one formula; competes with every option; not a movement, hit or kill proof"});
    }
}
