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
    internal static readonly bool ChaseLastSeenEnabled=Environment.GetEnvironmentVariable("N5_CHASE_LAST_SEEN")=="1";
    private const int KillChaseCandidateId=950;
    static void CollectKillConfirmChase(Actor a,PolicyFrame frame,PhaseGateDecision gate)
    {
        if(!KillConfirmChaseEnabled||!PhaseGateEnabled||a.PhaseDecision is null)return;
        if(!a.Scene.Health.TryValue(out float hp)||!a.Scene.MaximumHealth.TryValue(out float max)||max<=0)return;
        var chase=KillChases.GetValue(a,_=>new(){LostLimit=ChaseLastSeenEnabled?KillConfirmChase.LastSeenLostSeconds:KillConfirmChase.LostSeconds,Pursue=ChasePursueRetreatEnabled,FleeingBegin=ChaseFleeingEnabled});var self=frame.Self.Position;double now=frame.Time;
        var seen=new List<KillConfirmSighting>(5);
        foreach(var e in frame.AdmittedEntities)
        {
            // N5_CHASE_TEAM_SIGHT (n2 2b): for the ACTIVE chase target, any admitted sighting (own LOS, ally LOS, native team
            // reveal memory) up to the chase's lost limit old keeps it, from its own observation time. Beginning needs fresh sight.
            bool chased=ChaseTeamSightEnabled&&chase.Active&&e.Handle==chase.Target;
            float maxAge=chased?(float)chase.LostLimit:.25f;
            if(e.Kind!="EnemyHero"||e.Alive!=true||e.Team==a.Team||!(e.EvidenceAt is{} at&&float.IsFinite(at)&&frame.Time>=at&&frame.Time-at<=maxAge))continue;
            var estimate=KillValueFor(a,true,e,null,hp,FightFocusFireEnabled?AlliedHeroesNear(a,frame,e.Position):0);
            seen.Add(new(e.Handle,estimate,World(e.Position),Vector3.Distance(self,e.Position),e.VisibleHealthFraction,chased?e.EvidenceAt:null));
        }
        string? pursuitWhy=null;
        bool wasActive=chase.Active;uint target=chase.Target;
        bool dead=wasActive&&CBaseEntity.FromHandle(target) is not{IsValid:true,IsAlive:true};
        var end=chase.Step(now,a.Life,hp/max,dead,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(seen));
        if(end!=KillConfirmEnd.None){Receipt("End",target,end,null,null,null);if(chase.Active)Receipt("Begin",chase.Target,KillConfirmEnd.None,null,null,null);}
        else if(!wasActive&&chase.Active)Receipt("Begin",chase.Target,KillConfirmEnd.None,null,null,null);
        if(!chase.Active)return;
        var last=new Vector3(chase.LastPosition.X,chase.LastPosition.Y,chase.LastPosition.Z);
        var offset=self-last;if(offset.LengthSquared()>.01f)offset=Vector3.Normalize(offset)*MathF.Min(a.Range*.8f,700);
        var point=last+offset;float travel=Vector3.Distance(self,point)/RoamingSpeedPrior;
        double unseen=now-chase.LastSeenAt;string? pursuit=null;
        if(ChasePursueRetreatEnabled&&unseen>.3)
        {
            var pr=PursuitTarget(a,frame,gate,chase,self,hp/max,unseen);
            if(pr.End is{} pend){Receipt("End",chase.Target,pend,null,null,null);chase.Stop(pend);return;}
            point=pr.Point;travel=Vector3.Distance(self,point)/RoamingSpeedPrior;pursuit=pr.Why;pursuitWhy=pursuit;
        }
        float value=TargetKillValue.WithTravel(chase.LastEstimate,travel);
        // Pursuit decay: the kill gets less likely the longer the enemy has been out of sight.
        if(ChasePursueRetreatEnabled&&unseen>.3){float ttk=float.IsFinite(chase.LastEstimate.TimeToKill)&&chase.LastEstimate.TimeToKill>0?chase.LastEstimate.TimeToKill:1;value*=ttk/(ttk+(float)unseen);}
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
                ownHealth=hp/max,pursuit=ChasePursueRetreatEnabled?pursuitWhy:null,heading=chase.LastHeading is{} hd?new{hd.X,hd.Y}:null,lostSeconds=ChaseLastSeenEnabled?KillConfirmChase.LastSeenLostSeconds:KillConfirmChase.LostSeconds,beginRadius=KillConfirmChase.BeginRadius,
                scope="committed candidate re-priced each plan by the one formula; competes with every option; not a movement, hit or kill proof"});
    }
}
internal static partial class LeashingNativeController
{
    internal static readonly bool ChasePursueRetreatEnabled=Environment.GetEnvironmentVariable("N5_CHASE_PURSUE_RETREAT")=="1";
    internal static readonly bool ChaseFleeingEnabled=Environment.GetEnvironmentVariable("N5_CHASE_FLEEING")=="1";
    // The pursuit point for an unseen chase target, with n2's caps: an untanked enemy tower's player range (stop at its
    // edge), the enemy base before ENDING (OwnBaseThreat.BaseRadius around its pit), and our projected HP over the travel
    // (recent damage rate) not below the 30% floor. Public facts only: last seen point/heading, structure positions.
    private static (Vector3 Point,KillConfirmEnd? End,string Why) PursuitTarget(Actor a,PolicyFrame frame,PhaseGateDecision gate,KillConfirmChase chase,Vector3 self,float hpFraction,double unseen)
    {
        var last=new Vector3(chase.LastPosition.X,chase.LastPosition.Y,chase.LastPosition.Z);
        int enemy=a.Team==2?3:2;
        Vector3? tower=null;float bd=float.PositiveInfinity;
        foreach(var e in frame.AdmittedEntities)
            if(e.Kind=="Structure"&&e.Team==enemy&&e.Alive==true&&e.Fields.HasFlag(PolicyField.Position)&&e.StructureRole is "guardian" or "walker" or "barrack")
            {float d=Vector3.Distance(e.Position,last);if(d<bd){bd=d;tower=e.Position;}}
        var (px,py)=PatronPitVolume.Centre(enemy);var basePt=new Vector3(px,py,last.Z);
        // n2 10:46 (run 127: 124 phase-A offers vs 4 phase-B): no 150 u gate. The advancing retreat-line point IS the
        // last-seen point at 0 s unseen and moves at hero speed from there, so the bot never chases a stale point.
        var (p,atEnd,line)=KillConfirmChase.PursuitPoint(last,chase.LastHeading,tower,basePt,unseen);
        string why=line==1?"B:BaseLine":line==0?"B:TowerLine":"B:NoLine";
        // Cap: untanked tower edge (never inside: USER's rule).
        foreach(var hz in a.StructureHazards)
        {
            if(hz.Tanked)continue;float r=Bot.Utility.LaneTowerEdge.PlayerRange(hz.Walker)+Bot.Utility.LaneTowerEdge.Margin;
            if(Vector2.Distance(new(p.X,p.Y),new(hz.Position.X,hz.Position.Y))<r)
            {
                if(Bot.Utility.RetreatRouteSafety.ExitStand(p,hz.Position,r-Bot.Utility.LaneTowerEdge.Margin) is{} edge)p=edge;
                if(Vector3.Distance(self,p)<=150)return (p,KillConfirmEnd.PursuitReachedTowerEdge,why);
                return (p,null,why+";TowerEdge");
            }
        }
        // Cap: the enemy base before ENDING.
        if(gate.Phase!=GamePhase.ENDING&&Vector2.Distance(new(p.X,p.Y),new(px,py))<OwnBaseThreat.BaseRadius)
        {
            var away=new Vector2(p.X-px,p.Y-py);if(away.LengthSquared()<1)away=new(last.X-px,last.Y-py);
            if(away.LengthSquared()>=1){away=Vector2.Normalize(away)*OwnBaseThreat.BaseRadius;p=new(px+away.X,py+away.Y,p.Z);}
            if(Vector3.Distance(self,p)<=150)return (p,KillConfirmEnd.PursuitReachedTowerEdge,why+";Base");
            why+=";BaseEdge";
        }
        // Cap: projected HP over the travel at our recent damage rate.
        float travel=Vector3.Distance(self,p)/RoamingSpeedPrior;float rate=float.IsFinite(a.HotView.DamageFractionPerSecond)?Math.Max(0,a.HotView.DamageFractionPerSecond):0;
        if(hpFraction-rate*travel<SustainedRetreatPolicy.HealthFloor)return (p,KillConfirmEnd.PursuitHealthCap,why);
        if(atEnd&&Vector3.Distance(self,p)<=150)return (p,KillConfirmEnd.PursuitExhausted,why);
        return (p,null,why);
    }
}
