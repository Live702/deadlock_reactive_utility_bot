using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using System.Numerics;
// Fix H (USER base assault order + pit rules). Default OFF; N5_BASE_ASSAULT_ORDER=1.
// In: shrines before the Patron (both destroyed), shrine attack from the plinth (radius proxy),
// step off the plinth / exit the pit while the Patron's aoe_wave is in its cast delay plus a hold,
// focus pit defenders while the Patron is invulnerable with two defenders inferred in the pit,
// and two of our bots holding our own Patron's pit during ENDING.
internal static partial class LeashingNativeController
{
    internal static readonly bool BaseAssaultOrderEnabled=Environment.GetEnvironmentVariable("N5_BASE_ASSAULT_ORDER")=="1";
    internal const double CurseWaveHoldSeconds=1.5; // after the cast delay ends: developer prior for the expanding wave
    private static readonly HashSet<uint> DestroyedEnemyShrines=[];
    private static readonly Dictionary<int,double> CurseWaveUntil=new();
    private static float BaseAssaultLastClock=float.NegativeInfinity;
    private static readonly Dictionary<int,OwnBaseThreat> OwnBaseThreats=new(); // per team, shared
    private static readonly PitDwellTracker PitDwell=new(); // H3: enemy hero handle -> continuous dwell inside its own Patron pit volume
    private static BaseAssaultFacts AssessBaseAssault(Actor a,PolicyFrame frame)
    {
        float clock=GameRules.GameClock;double now=GlobalVars.CurTime;
        if(clock<BaseAssaultLastClock){DestroyedEnemyShrines.Clear();CurseWaveUntil.Clear();}BaseAssaultLastClock=clock;
        int alive=0;Vector3? patron=null;int enemy=a.Team==2?3:2;
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind!="Structure"&&e.Kind!="NeutralUnit"||e.Team==a.Team||!e.Fields.HasFlag(PolicyField.StructureIdentity))continue;
            if(e.StructureRole=="shrine"){if(e.Alive==false)DestroyedEnemyShrines.Add(e.Handle);else if(e.Alive==true&&!DestroyedEnemyShrines.Contains(e.Handle))alive++;}
            else if(e.StructureRole=="patron")
            {
                if(e.Fields.HasFlag(PolicyField.Position))patron=e.Position;
                if(e.Fields.HasFlag(PolicyField.EndingObjective)&&e.EndingObjective?.CurseWaveCasting==true)CurseWaveUntil[enemy]=now+CurseWaveHoldSeconds;
            }
        }
        int defenders=0;uint focus=0;float nearest=float.PositiveInfinity;bool inRange=false;
        if(a.Scene.Self.HasValue)
            foreach(var e in frame.AdmittedEntities)
            {
                if(e.Kind!="EnemyHero"||!e.Fields.HasFlag(PolicyField.Position))continue;
                bool inside=e.Alive==true&&e.Dormant!=true&&PatronPitVolume.Inside(enemy,e.Position.X,e.Position.Y,e.Position.Z);
                PitDwell.Observe(e.Handle,inside,now);
                if(inside&&PitDwell.Qualified(e.Handle,now))
                {
                    defenders++;float d=Vector3.Distance(a.Scene.Self.Value,e.Position);
                    if(d<nearest){nearest=d;focus=e.Handle;inRange=d<=a.Range&&e.Fields.HasFlag(PolicyField.SelfLineOfFire)&&e.SelfLineOfFire;}
                }
            }
        var troopers=frame.AdmittedEntities.Where(e=>e.Kind=="Trooper"&&e.Team==a.Team&&e.Alive==true&&e.Dormant!=true&&e.Fields.HasFlag(PolicyField.Position)).Select(e=>World(e.Position)).ToArray();
        return new(alive,DestroyedEnemyShrines.Count,CurseWaveUntil.TryGetValue(enemy,out var until)&&now<until,defenders,
            focus!=0?new(true,new(new(focus),new(1),a.UtilityMatch)):default,inRange){FriendlyTroopers=troopers};
    }
    private static EndingCandidate ApplyBaseAssault(Actor a,in BaseAssaultFacts facts,in EndingCandidate candidate,in EndingObjective objective)
        =>BaseAssaultOrderEnabled&&a.Scene.Self.HasValue?BaseAssaultPolicy.Apply(candidate,objective,World(a.Scene.Self.Value),facts):candidate;
    // H-owned destination (plinth, curse-wave exit): snapped and offered without lane-wave staging.
    private static bool OfferBaseAssaultDirect(Actor a,in EndingCandidate candidate)
    {
        if(!candidate.Available||!a.Scene.Self.HasValue)return false;
        var self=a.Scene.Self.Value;var proposed=Vector(candidate.Destination);proposed.Z=self.Z;
        a.Snaps++;if(Nav.GetNearestPoint(proposed,maxDistance:400,hull:0) is not{} ground||!PositionEstimate.Finite(ground))return false;
        float score=candidate.Score-ScoreStructurePoint(a,self,ground).Total;
        var point=new PositionChoice(true,0,PositionEstimate.From(ground,SourceId.NativeRouteSample,estimated:true),Estimate.From(score,SourceId.Utility,estimated:true),false,EstimateStatus.Estimated);
        uint focus=candidate.Focus.HasValue?(uint)candidate.Focus.Value.Id.Value:0;
        return OfferPhasePlan(a,new(PhaseOption.BaseAssault,ActivityKind.BaseAttack,point,focus,candidate.RequestFire,score,candidate.Reason,(int)candidate.Kind),
            null,UtilityWinnerLabel.End(candidate.Action,candidate.Kind));
    }
    // Defenders: during ENDING two of our bots strongly want to be in our own Patron's pit
    // (USER: two defenders in the pit make the Patron invulnerable). Pit membership is inferred by distance.
    private static void OfferPitDefence(Actor a,PolicyFrame frame,PhaseGateDecision gate)
    {
        if(!BaseAssaultOrderEnabled||gate.Phase!=GamePhase.ENDING||!gate.CanOffer(PhaseOption.BaseAssault)||!a.Scene.Self.HasValue)return;
        var self=a.Scene.Self.Value;
        var own=frame.AdmittedEntities.FirstOrDefault(e=>e.Kind is "Structure" or "NeutralUnit"&&e.Team==a.Team&&e.Alive!=false&&e.Fields.HasFlag(PolicyField.StructureIdentity)&&e.StructureRole=="patron"&&e.Fields.HasFlag(PolicyField.Position));
        if(own is null)return;var (pitX,pitY)=PatronPitVolume.Centre(a.Team);var pit=new Vector3(pitX,pitY,own.Position.Z);
        // H2: only when OUR base is actually threatened; G also latches ENDING on the enemy's T3.
        if(!OwnBaseThreats.TryGetValue(a.Team,out var threat))OwnBaseThreats[a.Team]=threat=new();
        double now=GlobalVars.CurTime;
        foreach(var e in frame.AdmittedEntities)
            if(e.Kind is "Structure" or "NeutralUnit"&&e.Team==a.Team&&e.Fields.HasFlag(PolicyField.StructureIdentity)&&e.StructureRole is "shrine" or "barrack" or "patron"&&e.Fields.HasFlag(PolicyField.VisibleResources)&&e.VisibleHealth is{} h)
                threat.Observe(e.Handle,h,now);
        int intruders=frame.AdmittedEntities.Count(e=>e.Kind=="EnemyHero"&&e.Alive==true&&e.Fields.HasFlag(PolicyField.Position)&&Vector3.Distance(e.Position,pit)<=OwnBaseThreat.BaseRadius);
        if(!threat.Threatened(now,intruders))return;
        float Flat(Vector3 p)=>Vector2.Distance(new(p.X,p.Y),new(pit.X,pit.Y));
        bool In(Vector3 p)=>PatronPitVolume.Inside(a.Team,p.X,p.Y,p.Z);
        var allies=frame.AdmittedEntities.Where(e=>e.Kind=="AlliedHero"&&e.Team==a.Team&&e.Alive==true&&e.Handle!=a.Handle&&e.Fields.HasFlag(PolicyField.Position)).Select(e=>(In:In(e.Position),D:Flat(e.Position))).ToArray();
        bool selfIn=In(self);
        int inPit=allies.Count(x=>x.In)+(selfIn?1:0);
        int rank=selfIn?-1:allies.Count(x=>!x.In&&x.D<Flat(self));
        bool defend=BaseAssaultPolicy.ShouldDefendPit(inPit,selfIn,rank);
        if(GlobalVars.TickCount>=a.Ending.NextReceipt-32||defend)
            EvidenceJournalWorker.EnqueueDiagnostic("N5_BASE_PIT_DEFENCE",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,inPit,selfIn,rank,defend,intruders,ownStructureDamaged=threat.Damaged(now),baseRadius=OwnBaseThreat.BaseRadius,
                pitVolumeRadius=PatronPitVolume.Radius,scope="pit membership from the trigger_tier3phase2_shield hull approximation (n8); defenders stay to pass the AllyPitTimeMin dwell (default Unknown)"});
        if(!defend)return;
        var proposed=new Vector3(pit.X,pit.Y,self.Z);a.Snaps++;
        if(Nav.GetNearestPoint(proposed,maxDistance:600,hull:0) is not{} ground||!PositionEstimate.Finite(ground))return;
        float score=BaseAssaultPolicy.DefendPitScore-ScoreStructurePoint(a,self,ground).Total;
        var point=new PositionChoice(true,0,PositionEstimate.From(ground,SourceId.NativeRouteSample,estimated:true),Estimate.From(score,SourceId.Utility,estimated:true),false,EstimateStatus.Estimated,HoldOnly:selfIn);
        OfferPhasePlan(a,new(PhaseOption.BaseAssault,ActivityKind.BaseDefense,point,0,false,score,selfIn?"HoldOwnPatronPit":"EnterOwnPatronPit",0){StableSubject=1},
            null,UtilityWinnerLabel.Phase(PhaseOption.BaseAssault,"DefendPatronPit"));
    }
}
