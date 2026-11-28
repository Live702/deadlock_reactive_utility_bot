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
    internal static readonly bool BaseUnderAttackEnabled=Environment.GetEnvironmentVariable("N5_BASE_UNDER_ATTACK")=="1";
    private static readonly Dictionary<int,BaseUnderAttack> BaseAttacks=new();
    private static readonly Dictionary<int,int> BaseAttackObservedTick=new();
    private static readonly int[] OwnBaseCategories=[NativeCandidateInventory.Barrack,NativeCandidateInventory.Patron,NativeCandidateInventory.Building];
    private const int BaseUnderAttackCandidateId=960;
    // Own base structures' HP, once per tick per team (own HUD fact). Returns the attacked ones.
    private static List<(uint Handle,string Role,Vector3 Position,float Rate,double Since,float? Fraction)> AttackedOwnBase(int team,double now)
    {
        if(!BaseAttacks.TryGetValue(team,out var t))BaseAttacks[team]=t=new();
        var list=new List<(uint,string,Vector3,float,double,float?)>();
        bool fresh=!BaseAttackObservedTick.TryGetValue(team,out int seen)||seen!=GlobalVars.TickCount;BaseAttackObservedTick[team]=GlobalVars.TickCount;
        foreach(int category in OwnBaseCategories)
        foreach(var e in NativeCandidateInventory.For(category))
        {
            if(!e.IsValid||e.TeamNum!=team)continue;
            var fact=NativeTargetFacts.Observe(e,2);if(fact.StructureRole is not("barrack" or "shrine" or "patron"))continue;
            if(!e.IsAlive||e.Health<=0){t.Forget(e.EntityHandle);continue;}
            if(fresh)t.Observe(e.EntityHandle,e.Health,now);
            if(t.Attacked(e.EntityHandle)&&t.Since(e.EntityHandle) is{} since)
                list.Add((e.EntityHandle,fact.StructureRole!,e.Position,t.Rate(e.EntityHandle),since,e.MaxHealth>0?(float)e.Health/e.MaxHealth:null));
        }
        return list;
    }
    // n2 10:18: opens base defence for every alive bot; survive at 1/8 stays above; no invented target (the structure's
    // defence stand, then the normal defence/fight options take over once attackers are admitted); releases when quiet.
    static void CollectBaseUnderAttack(Actor a,PolicyFrame frame,PhaseGateDecision gate)
    {
        if(!BaseUnderAttackEnabled||!PhaseGateEnabled||a.PhaseDecision is null)return;
        if(!a.Scene.Health.TryValue(out float hp)||!a.Scene.MaximumHealth.TryValue(out float max)||max<=0)return;
        double now=GlobalVars.CurTime;var attacked=AttackedOwnBase(a.Team,now);if(attacked.Count==0)return;
        var tracker=BaseAttacks[a.Team];var self=frame.Self.Position;float fraction=hp/max;
        (uint Handle,string Role,Vector3 Position,float Rate,double Since,float? Fraction)? best=null;float bestScore=float.NegativeInfinity;int admitted=0;
        foreach(var s in attacked)
        {
            bool hostileNear=frame.AdmittedEntities.Any(x=>x.Alive==true&&x.Team!=a.Team&&x.Kind is "EnemyHero" or "Trooper"&&Vector3.Distance(x.Position,s.Position)<=HeroAttackReach);
            if(tracker.TryRelease(s.Handle,now,hostileNear)){Receipt(s,"Released",null,0);continue;}
            if(hostileNear){admitted++;continue;} // the normal defence and fight options take over
            float score=LaningPlayPolicy.DefendBasisFor(SafePositionKind.BaseStructure,s.Role=="shrine")+s.Rate*LaningPlayPolicy.DefendDpsWeight-(1-Math.Clamp(fraction,0,1))*3;
            if(score>bestScore){bestScore=score;best=s;}
        }
        if(best is not{} b)return;
        if(fraction<=ChooserPriority.SurviveFraction){Receipt(b,"SurviveAbove",bestScore,0);return;} // USER: survive at 1/8 stays above it
        var stand=b.Position;var toSelf=self-b.Position;if(toSelf.LengthSquared()>1)stand=b.Position+Vector3.Normalize(toSelf)*MathF.Min(a.Range*.6f,500);
        a.Snaps++;if(Nav.GetNearestPoint(stand,maxDistance:300,hull:0) is not{} snapped)return;
        float arrive=Vector3.Distance(self,snapped)/RoamingSpeedPrior;
        var choice=new PositionChoice(true,BaseUnderAttackCandidateId,PositionEstimate.From(snapped,SourceId.NativeRouteSample,estimated:true),Estimate.From(bestScore,SourceId.Utility),false,EstimateStatus.Estimated);
        OfferPhasePlan(a,new(PhaseOption.DefendOwnStructure,ActivityKind.BaseDefense,choice,0,false,bestScore,"BaseUnderAttack_OwnHpLoss",BaseUnderAttackCandidateId),null,UtilityWinnerLabel.Phase(PhaseOption.DefendOwnStructure));
        Receipt(b,"Offer",bestScore,arrive);

        void Receipt((uint Handle,string Role,Vector3 Position,float Rate,double Since,float? Fraction) s,string what,float? score,float arriveSeconds)
        {
            if(what=="Offer"&&GlobalVars.TickCount<a.BaseAttackNextReceipt)return;if(what=="Offer")a.BaseAttackNextReceipt=GlobalVars.TickCount+64;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_BASE_UNDER_ATTACK",new{actor=a.Handle,life=a.Life,team=a.Team,tick=GlobalVars.TickCount,what,structure=s.Handle,role=s.Role,
                hpLossRate=s.Rate,structureHealth=s.Fraction,since=s.Since,ownHealth=fraction,score,arriveSeconds,distance=Vector3.Distance(self,s.Position),attackersAdmittedElsewhere=admitted,
                minimumRate=BaseUnderAttack.MinimumRate,scope="own base structure HP loss (HUD fact); no enemy position read; stand is the structure's defence stand; offer, not selection"});
        }
    }
}
