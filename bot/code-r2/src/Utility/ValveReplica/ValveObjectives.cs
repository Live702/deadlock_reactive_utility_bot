using System.Numerics;
namespace Bot.Utility.ValveReplica;
// N5_VALVE_REPLICA spec 4 (n8 _scratch/valve-replica/spec/2026.11.28-13.02_spec_valve-objective-choice.md): the objective
// predicates of the SelectSchedule ladder, re-implemented from the prose only. Each returns whether it claims its step
// and the target it would fill (brain +0x1714). The ladder order itself is n6's (spec 1); these are the step bodies.
public static class ValveObjectiveData
{
    public const float AttackLeashPastFront=1200;    // brain +0xcb8
    public const float DefendBaseRadius=ValveDefendBase.Radius; // brain +0xcbc, 2-D to our base point (one constant)
    public const float ZiplineFromBaseEnemyMetres=30;  // 30 x the unit scale of 0x1803d75e0, read as metres (inference)
    public static float ZiplineFromBaseEnemyUnits=>ZiplineFromBaseEnemyMetres*ValveLaneData.MetresToUnits;   // ~1181 u
}
public readonly record struct ValveUnit(ulong Id,Vector3 Position,bool Alive);
public readonly record struct ValveClaim(bool Claims,Vector3? Target,ulong? Subject,string Reason)
{
    public static ValveClaim No(string why)=>new(false,null,null,why);
}

public static class ValveObjectives
{
    static float H(Vector3 a,Vector3 b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));

    // Step 10 DEFEND_BASE (0x81c350, outline): any live enemy unit within 2000 u (2-D) of our base point; the nearest is
    // picked (the ranking key is not fully decoded: nearest is the spec's replica rule); the target is a random angle at a
    // radius around it (0x82d930: not decoded, so the host supplies it), through SafeSpot.
    // ONE entry point (n1/n2 13:24): the predicate and the target choice are n6's ValveDefendBase.Test; this is the step
    // body (the stand around the target through SafeSpot). Valve's rule reads every unit: valveOmniscient = true.
    // Reference §6.1 / gap 11 (n6 826ecff): the stand radius is enemy_hero_engage_distance (10 m = 394 u) and only the k
    // allies nearest the base respond; ValveDefendDispatcher.Dispatch is the one definition of WHO defends and WHERE.
    // This claim body is the per-bot "would claim" view (no responder rank); use the dispatcher's radius here too.
    public static ValveClaim DefendBase(Vector3 ownBase,ReadOnlySpan<ValveUnit> enemies,IValveRandom rng,IValveSpotTests tests)
        =>DefendBase(ownBase,enemies,ValveDefendDispatcher.EngageRadius,rng,tests);
    public static ValveClaim DefendBase(Vector3 ownBase,ReadOnlySpan<ValveUnit> enemies,float aroundRadius,IValveRandom rng,IValveSpotTests tests)
        =>DefendBaseVia(ownBase,enemies,seen:null,valveOmniscient:true,aroundRadius,rng,tests,"EnemyWithin2000OfBase","NoEnemyWithin2000OfBase");
    static ValveClaim DefendBaseVia(Vector3 ownBase,ReadOnlySpan<ValveUnit> enemies,bool? seen,bool valveOmniscient,float aroundRadius,IValveRandom rng,IValveSpotTests tests,string yes,string no)
    {
        var units=new ValveEnemyUnit[enemies.Length];
        for(int i=0;i<enemies.Length;i++)units[i]=new(enemies[i].Position,enemies[i].Alive,seen);
        var r=ValveDefendBase.Test(ownBase,units,valveOmniscient);
        if(!r.Fires||r.Target is not{} tu)return ValveClaim.No(no);
        int best=-1;for(int i=0;i<enemies.Length;i++)if(enemies[i].Alive&&enemies[i].Position==tu.Position){best=i;break;}
        var t=enemies[best];float a=rng.Float(0,360)*MathF.PI/180;
        var s=new Vector3(t.Position.X+MathF.Cos(a)*aroundRadius,t.Position.Y+MathF.Sin(a)*aroundRadius,t.Position.Z);
        return new(true,ValveSafeSpot.Pick(s,rng,tests).Point,t.Id,yes);
    }

    // DEFEND_BASE as Valve reads it: ANY live enemy unit near our base, seen or not. Tagged OMNISCIENT.
    public const ValveInfo DefendBaseInformation=ValveInfo.Omniscient;   // the one tag scheme: ValveInfo / ValveFairInfo.Tags
    // The FAIR substitute (n2 13:13): only enemies ADMITTED by team sight, plus our own structures' HP loss (the
    // BASE_UNDER_ATTACK HUD fact). With an admitted enemy within 2000 u it is Valve's rule on admitted units; else, when
    // an own base structure is losing HP, the target is that structure through SafeSpot (no enemy position invented).
    public const ValveInfo DefendBaseFairInformation=ValveInfo.TeamSight;
    public static ValveClaim DefendBaseFair(Vector3 ownBase,ReadOnlySpan<ValveUnit> admittedEnemies,Vector3? attackedOwnStructure,float aroundRadius,IValveRandom rng,IValveSpotTests tests)
    {
        var seen=DefendBaseVia(ownBase,admittedEnemies,seen:true,valveOmniscient:false,aroundRadius,rng,tests,"Fair:AdmittedEnemyWithin2000OfBase","Fair:NoAdmittedEnemy");
        if(seen.Claims)return seen;
        if(attackedOwnStructure is{} p)return new(true,ValveSafeSpot.Pick(p,rng,tests).Point,null,"Fair:OwnStructureHpLoss");
        return ValveClaim.No("Fair:NoAdmittedEnemyNoHpLoss");
    }

    // Step 12 USE_ZIPLINE_FROM_BASE (0x81e3f0, entry decoded): in IN_FRIENDLY_BASE (state 54), not ShouldRetreat, no live
    // current enemy within ~30 m (3-D; the metric is not stated, inference), and a reachable zipline node for our lane.
    public static ValveClaim ZiplineFromBase(bool inFriendlyBase,bool shouldRetreat,Vector3 pawn,ValveUnit? currentEnemy,Vector3? laneZipBoardingPoint,bool nodeReachable)
    {
        if(!inFriendlyBase)return ValveClaim.No("NotInFriendlyBase");
        if(shouldRetreat)return ValveClaim.No("ShouldRetreat");
        if(currentEnemy is{Alive:true} e&&Vector3.Distance(e.Position,pawn)<ValveObjectiveData.ZiplineFromBaseEnemyUnits)return ValveClaim.No("EnemyWithin30m");
        if(laneZipBoardingPoint is not{} b||!nodeReachable)return ValveClaim.No("NoReachableLaneZipNode");
        return new(true,b,null,"LeaveBaseByZipline");   // the ladder clears the retreat latch on success
    }

    // Step 13 RETURN_IDOL (0x81e200, entry decoded): HOLDING_IDOL (state 155), then the nearest reachable return site.
    public static ValveClaim ReturnIdol(bool holdingIdol,Vector3 pawn,ReadOnlySpan<(Vector3 Site,bool Reachable)> sites)
    {
        if(!holdingIdol)return ValveClaim.No("NotHoldingIdol");
        int best=-1;float bd=float.PositiveInfinity;
        for(int i=0;i<sites.Length;i++){if(!sites[i].Reachable)continue;float d=Vector3.Distance(sites[i].Site,pawn);if(d<bd){bd=d;best=i;}}
        return best<0?ValveClaim.No("NoReachableReturnSite"):new(true,sites[best].Site,null,"ReturnIdol");
    }

    // Step 14 TAKEOVER_SUPPORT_ALLY: only for a bot that took over a human's hero. Ours never are.
    public static ValveClaim TakeoverSupportAlly(bool takeoverBot)=>ValveClaim.No(takeoverBot?"TakeoverNotReplicated":"NotATakeoverBot");

    // Step 15 ATTACK_ENEMY gate (0x81bad0, decoded): the current enemy, alive; NPCs must pass the validity test; the
    // game-phase test must be false; hostile; and the LEASH: decline when our front is valid, the enemy is more than
    // 1200 u (2-D) from it AND farther from our base than the front is. The target is the attack position (0x827aa0, not
    // decoded yet), supplied by the host.
    public readonly record struct AttackFacts(ValveUnit? Enemy,bool EnemyIsPlayer,bool NpcTargetValid,bool PhaseTest,int Relationship,Vector3 OwnBase,Vector3? OwnFront,Vector3? AttackPosition,int Priority=0); // Priority: always 0 on 6882 -> rule 15 DEAD (n8 14:47)
    public static ValveClaim AttackGate(in AttackFacts f)
    {
        // The decision is n6's ValveAttackGate (one rule, defined once); this body names the refusal and fills the target.
        var e=f.Enemy;
        bool? fires=ValveAttackGate.Test(new(e.HasValue,e is{Alive:true},f.EnemyIsPlayer,f.NpcTargetValid,f.PhaseTest,f.Relationship>=1,
            e?.Position??default,f.OwnBase,f.OwnFront){Priority=f.Priority});
        if(fires==true)return new(true,f.AttackPosition,e!.Value.Id,"AttackEnemy");
        return ValveClaim.No(e is not{Alive:true}?"NoLiveEnemy":f.Priority<1?"PriorityZeroDead":!f.EnemyIsPlayer&&!f.NpcTargetValid?"NpcTargetInvalid":f.PhaseTest?"GamePhase":f.Relationship<1?"NotHostile":"Beyond1200PastFront");
    }

    // Step 16 DEFEND_OBJECTIVE: only with controller lane mode 2 (meaning not decoded), using LaneGoal's target.
    public static ValveClaim DefendObjective(int laneMode,in ValveLaneGoal.Result laneGoal)
        =>laneMode!=2?ValveClaim.No("LaneModeNot2")
          :laneGoal.Verdict is ValveLaneGoal.Verdict.Push or ValveLaneGoal.Verdict.PushLeg?new(true,laneGoal.Target,null,"DefendObjective"):ValveClaim.No("LaneGoalFalse");

    // Step 17 RETRIEVE_IDOL: outline only; out of MVP scope unless USER adds idols.
    public static ValveClaim RetrieveIdol()=>ValveClaim.No("OutOfScope");
}
