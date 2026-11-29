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
    public static float ZiplineFromBaseEnemyUnits=>ValveLaneData.MetresDivided(ZiplineFromBaseEnemyMetres);   // 1181.10 u: 0x3d75e0 = x / 0.0254 (n8 19:43; n2 19:59 audit)
}
public readonly record struct ValveUnit(ulong Id,Vector3 Position,bool Alive);
public readonly record struct ValveClaim(bool Claims,Vector3? Target,ulong? Subject,string Reason)
{
    public static ValveClaim No(string why)=>new(false,null,null,why);
}

public static class ValveObjectives
{
    static float H(Vector3 a,Vector3 b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));

    // Step 10 DEFEND_BASE (0x81c350, DECODED 13:40; GAP 11 wiring n6 per n2 14:06). Threats: live enemy units < 2000 u
    // (2-D) of our base. ONLY the dispatched responders claim: our heroes ranked by distance to base, rank within the
    // threat count (default literal reading: k+1). The stand is enemy_hero_engage_distance (10 m = 394 u) around the
    // nearest threat at a random angle, through SafeSpot. Valve's rule reads every unit: valveOmniscient = true.
    // ONE entry point: ValveDefendDispatcher.Dispatch (which uses ValveDefendBase's radius and threat test).
    public static ValveClaim DefendBase(Vector3 ownBase,ReadOnlySpan<ValveUnit> enemies,in ValveDefendResponders who,IValveRandom rng,IValveSpotTests tests)
        =>DefendBaseVia(ownBase,enemies,seen:null,valveOmniscient:true,who,rng,tests,"EnemyWithin2000OfBase","NoEnemyWithin2000OfBase");
    static ValveClaim DefendBaseVia(Vector3 ownBase,ReadOnlySpan<ValveUnit> enemies,bool? seen,bool valveOmniscient,in ValveDefendResponders who,IValveRandom rng,IValveSpotTests tests,string yes,string no)
    {
        var units=new ValveEnemyUnit[enemies.Length];
        for(int i=0;i<enemies.Length;i++)units[i]=new(enemies[i].Position,enemies[i].Alive,seen);
        var d=ValveDefendDispatcher.Dispatch(ownBase,units,who.OurHeroes,who.Self,rng,p=>ValveSafeSpot.Pick(p,rng,tests).Point,valveOmniscient,who.Reading);
        if(d.Threats==0||d.NearestThreat is not{} tu)return ValveClaim.No(no);
        if(!d.Defends)return ValveClaim.No("NotDispatched:"+d.Reason);
        ulong? subject=null;for(int i=0;i<enemies.Length;i++)if(enemies[i].Alive&&enemies[i].Position==tu.Position){subject=enemies[i].Id;break;}
        return new(true,d.Stand,subject,yes);
    }

    // DEFEND_BASE as Valve reads it: ANY live enemy unit near our base, seen or not. Tagged OMNISCIENT.
    public const ValveInfo DefendBaseInformation=ValveInfo.Omniscient;   // the one tag scheme: ValveInfo / ValveFairInfo.Tags
    // The FAIR substitute (n2 13:13): only enemies ADMITTED by team sight, plus our own structures' HP loss (the
    // BASE_UNDER_ATTACK HUD fact). With an admitted enemy within 2000 u it is Valve's rule on admitted units; else, when
    // an own base structure is losing HP, the target is that structure through SafeSpot (no enemy position invented).
    public const ValveInfo DefendBaseFairInformation=ValveInfo.TeamSight;
    // The HP-loss branch is dispatched as ONE threat (k = 1) by the same ranking, so it also never pulls every bot.
    public static ValveClaim DefendBaseFair(Vector3 ownBase,ReadOnlySpan<ValveUnit> admittedEnemies,Vector3? attackedOwnStructure,in ValveDefendResponders who,IValveRandom rng,IValveSpotTests tests)
    {
        var seen=DefendBaseVia(ownBase,admittedEnemies,seen:true,valveOmniscient:false,who,rng,tests,"Fair:AdmittedEnemyWithin2000OfBase","Fair:NoAdmittedEnemy");
        if(seen.Claims||seen.Reason.StartsWith("NotDispatched",StringComparison.Ordinal))return seen;
        if(attackedOwnStructure is{} p)
        {
            var order=who.OurHeroes.Where(h=>h.Alive).OrderBy(h=>H(h.Position,ownBase)).ThenBy(h=>h.Id).ToList();ulong self=who.Self;int index=order.FindIndex(h=>h.Id==self);
            bool within=index>=0&&(who.Reading==ValveDispatchReading.KNearest?index+1<=1:index<=1);
            if(!within)return ValveClaim.No("NotDispatched:Fair:OwnStructureHpLoss");
            return new(true,ValveSafeSpot.Pick(p,rng,tests).Point,null,"Fair:OwnStructureHpLoss");
        }
        return ValveClaim.No("Fair:NoAdmittedEnemyNoHpLoss");
    }

    // Step 12 USE_ZIPLINE_FROM_BASE (0x81e3f0, entry decoded): in IN_FRIENDLY_BASE (state 54), not ShouldRetreat, no live
    // current enemy within ~30 m (2-D, strict: n8 16:58 I-4), and a reachable zipline node for our lane.
    public static ValveClaim ZiplineFromBase(bool inFriendlyBase,bool shouldRetreat,Vector3 pawn,ValveUnit? currentEnemy,Vector3? laneZipBoardingPoint,bool nodeReachable)
    {
        if(!inFriendlyBase)return ValveClaim.No("NotInFriendlyBase");
        if(shouldRetreat)return ValveClaim.No("ShouldRetreat");
        if(currentEnemy is{Alive:true} e&&H(e.Position,pawn)<ValveObjectiveData.ZiplineFromBaseEnemyUnits)return ValveClaim.No("EnemyWithin30m");   // I-4 CORRECTED: 2-D (n8 16:58)
        if(laneZipBoardingPoint is not{} b||!nodeReachable)return ValveClaim.No("NoReachableLaneZipNode");
        return new(true,b,null,"LeaveBaseByZipline");   // the ladder clears the retreat latch on success
    }

    // Step 13 RETURN_IDOL (0x81e200, entry decoded): HOLDING_IDOL (state 155), then the nearest reachable return site.
    // I-3 CORRECTED (n8 17:21, 0x81e200): walk the return-site list, skip disabled sites, keep the NEAREST to the pawn (replace
    // only on strictly smaller distance: ties keep the earlier entry); then ONE reachability test on that site only. If it
    // fails, no claim (no fallback to the next site). Target = the site origin with z + 32.
    public const float ReturnSiteZOffset=32;
    public static ValveClaim ReturnIdol(bool holdingIdol,Vector3 pawn,ReadOnlySpan<(Vector3 Site,bool Reachable)> sites)
        =>ReturnIdol(holdingIdol,pawn,sites,default);
    public static ValveClaim ReturnIdol(bool holdingIdol,Vector3 pawn,ReadOnlySpan<(Vector3 Site,bool Reachable)> sites,ReadOnlySpan<bool> disabled)
    {
        if(!holdingIdol)return ValveClaim.No("NotHoldingIdol");
        int best=-1;float bd=float.PositiveInfinity;
        for(int i=0;i<sites.Length;i++){if(i<disabled.Length&&disabled[i])continue;float d=Vector3.Distance(sites[i].Site,pawn);if(d<bd){bd=d;best=i;}}
        if(best<0)return ValveClaim.No("NoReturnSite");
        if(!sites[best].Reachable)return ValveClaim.No("NearestReturnSiteUnreachable");
        var site=sites[best].Site;return new(true,new Vector3(site.X,site.Y,site.Z+ReturnSiteZOffset),null,"ReturnIdol");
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

    // Step 17 RETRIEVE_IDOL (0x81df20, CORE 13:42; REQUIRED per n2 14:37), from n8's spec 4 prose:
    //  1. NOT late game: game time <= late_game_time_minutes x 360 (the literal Valve unit, ValveObjectivePlanner.LateGame);
    //  2. the Director's pawn -> target assignment (written by housekeeping 0x872cb0 within idol_care_distance 4500; the
    //     assignment rule itself is not decoded, so the host supplies the assignment); none -> no claim;
    //  3. the target's class must be 44 (the idol) or 15 (read as a carried/dropped idol state, inference);
    //  4. the approach point is the target's world-space centre offset at a random angle (RandomFloat x 360; the offset
    //     radius is not stated, so it is a parameter, default 0 = the centre); it must pass the reachability test (host,
    //     hull 18 x 0.5 + 71, step 16, limit 10000);
    //  5. COND_HOLDING_IDOL then interrupts RETRIEVE_IDOL and the ladder reaches RETURN_IDOL (spec 8; ValveSchedules.Interrupts).
    public readonly record struct ValveIdolAssignment(ulong Target,int TargetClass,Vector3 Centre);
    public const int IdolClass=44,IdolCarriedOrDroppedClass=15;
    public static ValveClaim RetrieveIdol(float gameTimeSeconds,ValveIdolAssignment? assignment,Func<Vector3,bool> reachable,IValveRandom rng,float approachRadius=0)
    {
        if(ValveObjectivePlanner.LateGame(gameTimeSeconds))return ValveClaim.No("LateGame");
        if(assignment is not{} a)return ValveClaim.No("NoIdolAssignment");
        if(a.TargetClass is not(IdolClass or IdolCarriedOrDroppedClass))return ValveClaim.No("NotAnIdolClass");
        float ang=rng.Float(0,1)*360*MathF.PI/180;
        var p=new Vector3(a.Centre.X+MathF.Cos(ang)*approachRadius,a.Centre.Y+MathF.Sin(ang)*approachRadius,a.Centre.Z);
        if(!reachable(p))return ValveClaim.No("IdolUnreachable");
        return new(true,p,a.Target,"RetrieveIdol");
    }
}
