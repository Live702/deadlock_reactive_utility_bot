namespace Bot.Utility;

// FIX E (danger is option-specific) and FIX F (safe positions; structure defence as an objective).
// n1 assignment 2026.11.27; USER rulings in the root FAB meta record ("How USER would model it").
// Pure rules, no native reads. Numbers are developer priors in utility-score units chosen to meet
// USER's ordering rules; none is a measured game constant.
public enum SafePositionKind { Wave, Guardian, BaseStructure, Walker }
// HealthFraction is the structure's own health fraction when admitted (null = unknown); Behind is
// "just behind or under it" relative to our base along its lane.
public readonly record struct SafePosition(SafePositionKind Kind,float Distance,float Range,bool Behind,float? HealthFraction);
public readonly record struct LaningThreatPicture(float OwnHealthFraction,int EnemyHeroesNear,int AlliedHeroesNear,bool EnemyHeroStronger);
// One enemy unit estimated to be hitting our structure: its estimated DPS on it and its health
// (null = unknown; the host's existing hero/trooper health priors apply).
public readonly record struct StructureAttacker(uint Handle,bool Hero,float DpsOnStructure,float? Health);
public readonly record struct DefendStructureInput(float OwnHealthFraction,LaningThreatPicture Heroes,float? StructureHealthFraction,
    IReadOnlyList<StructureAttacker> Attackers,float OwnDps,SafePositionKind Kind=SafePositionKind.Guardian,bool Shrine=false);
public readonly record struct DefendAssessment(bool Eligible,float Score,uint Focus,float IncomingDps,string Reason);
public readonly record struct LaningFightInput(float OwnHealthFraction,float? EnemyHealthFraction,bool EnemyInsideOwnStructureRange,
    bool DestinationInsideEnemyStructureRange,LaningThreatPicture Heroes,float TravelSeconds)
{
    // N5_FIGHT_COMMIT (J5): this actor is already fighting this enemy (same life). The "beatable" test then uses the
    // stay band instead of the entry band; every safety exit is unchanged.
    public bool Committed{get;init;}
    // N5_FIGHT_FOCUS_FIRE (run 111: 12 hero engagements in 13 min, none below 1/4 HP, 0 kills): compare SIDES, not
    // single HP bars: ours = own HP fraction x (1 + allied heroes near), theirs = enemy HP fraction x (enemy heroes near).
    // 1v1 is unchanged; an even-HP 2v1 becomes beatable, which is how lane kills start (focus fire, B spec).
    public bool FocusFire{get;init;}
}
public readonly record struct LaningAssessment(bool Eligible,float Score,string Reason);

public static class LaningPlayPolicy
{
    // ---- Danger weighting (E) ----
    // USER: dying to troopers is only considered at about 1 to 3 percent HP; above that trooper
    // damage barely counts. Enemy players and losing the tower are the real fears.
    public const float TrooperLethalHealthFraction=.03f,TrooperDangerScale=.1f;
    public static float TrooperDpsScale(bool enabled,float ownHealthFraction)
        =>!enabled||!float.IsFinite(ownHealthFraction)||ownHealthFraction<=TrooperLethalHealthFraction?1f:TrooperDangerScale;

    // An escape option is credited with the danger it leaves, instead of sharing the destination
    // penalty every other option pays. Inputs are the existing non-negative structure-danger totals.
    public static float EscapeAdjustment(bool enabled,float currentDanger,float destinationDanger)
    {
        if(!enabled||!float.IsFinite(currentDanger)||!float.IsFinite(destinationDanger)||currentDanger<0||destinationDanger<0)return 0;
        return destinationDanger+MathF.Max(0,currentDanger-destinationDanger);
    }

    // N5_DANGER_REAL_THREAT (n2 20:12 condition a; default OFF). The escape credit is the REAL threat it avoids:
    // expected incoming damage over the next N seconds, relative to current HP, at our position minus at the
    // escape destination, from admitted facts only (the same damage field every option's threat cost uses).
    // Weighted by the shared activity ThreatWeight, the same weight LanePresence and Pressure pay per HP fraction,
    // so a healthy bot facing troopers only, or covered by its own tower (tanked: zero exposure), earns about 0.
    // No flat cap and no phase term. Unknown exposure uses the shared UnknownThreatFraction prior (per second).
    public static float RealThreatEscapeCredit(float threatWeight,float? selfDamagePerSecond,float? destinationDamagePerSecond,
        float health,float horizonSeconds,float unknownThreatFraction)
    {
        if(!float.IsFinite(threatWeight)||threatWeight<=0||!float.IsFinite(health)||health<=0||!float.IsFinite(horizonSeconds)||horizonSeconds<=0)return 0;
        float Rate(float? d)=>d is{} v&&float.IsFinite(v)&&v>=0?v/health:float.IsFinite(unknownThreatFraction)&&unknownThreatFraction>=0?unknownThreatFraction:0;
        float avoided=MathF.Max(0,Rate(selfDamagePerSecond)-Rate(destinationDamagePerSecond))*horizonSeconds;
        return threatWeight*MathF.Min(1,avoided); // at most the whole HP is at stake over the horizon
    }

    // ---- Safe positions (F) ----
    // USER ranking: under our Walker > just behind our T3s in base > just behind a Guardian > our wave.
    public static float Strength(SafePositionKind kind)=>kind switch
        {SafePositionKind.Walker=>1f,SafePositionKind.BaseStructure=>.8f,SafePositionKind.Guardian=>.6f,_=>.4f};
    public const float SafeWeight=6f,JustBehindRadius=700f,FairlyHealthyFraction=.5f;
    // A structure is a full safe position while fairly healthy and fades as it falls; unknown health counts as healthy.
    public static float HealthScale(float? fraction)=>fraction is{} f&&float.IsFinite(f)?Math.Clamp(f/FairlyHealthyFraction,0,1):1;
    public static bool Covers(SafePosition p)
        =>float.IsFinite(p.Distance)&&float.IsFinite(p.Range)&&p.Range>0&&p.Distance>=0&&
          (p.Kind==SafePositionKind.Walker?p.Distance<=p.Range:p.Behind&&p.Distance<=MathF.Min(p.Range,JustBehindRadius));
    static float Value(SafePosition p)=>Strength(p.Kind)*(p.Kind==SafePositionKind.Wave?1:HealthScale(p.HealthFraction));
    public static float Safety(ReadOnlySpan<SafePosition> positions)
    {
        float best=0;
        foreach(var p in positions)if(Covers(p))best=MathF.Max(best,Value(p));
        return best;
    }
    // Position bonus: structures outrank the wave only while contested. A wave can push and a structure
    // cannot, so with no enemy on our structure only the wave keeps its value (no tower camping).
    public static float PositionBonus(ReadOnlySpan<SafePosition> positions,bool structureContested)
    {
        float best=0;
        foreach(var p in positions)
            if(Covers(p)&&(p.Kind==SafePositionKind.Wave||structureContested))best=MathF.Max(best,Value(p));
        return best*SafeWeight;
    }

    // ---- Structure defence objective (F) ----
    public const float StructureExtremelyLowFraction=.1f,DiveDeathHealthFraction=.25f;
    public const float DefendBasis=12f,DefendDpsWeight=.02f,DefendMargin=1f;
    // USER (behaviour 7): base defence is ALWAYS the highest objective and everyone stops to defend base;
    // the shrine has ABSOLUTE preference. FAB: defending a threatened Walker is top priority in ROAMING.
    public const float ShrineDefendBasis=40f,BaseDefendBasis=32f,WalkerDefendBasis=20f;
    public static float DefendBasisFor(SafePositionKind kind,bool shrine)=>kind switch
        {SafePositionKind.BaseStructure=>shrine?ShrineDefendBasis:BaseDefendBasis,SafePositionKind.Walker=>WalkerDefendBasis,_=>DefendBasis};
    // How far away a bot still answers: base defence calls everyone; a Walker calls nearby lanes.
    public const float WalkerCallRadius=4000f;
    public static bool Answers(SafePositionKind kind,float distance,float range)
        =>float.IsFinite(distance)&&distance>=0&&kind switch{SafePositionKind.BaseStructure=>true,SafePositionKind.Walker=>distance<=WalkerCallRadius,_=>distance<=range+2*JustBehindRadius};
    public static bool VeryDiveable(LaningThreatPicture h)
        =>h.EnemyHeroesNear>=h.AlliedHeroesNear+2||h.EnemyHeroesNear>h.AlliedHeroesNear&&h.EnemyHeroStronger;
    public static bool ImmediateDeathThreat(float hp,LaningThreatPicture h)
        =>hp<=TrooperLethalHealthFraction||VeryDiveable(h)&&hp<=DiveDeathHealthFraction;
    // USER (core to the defensive posture): focus the threat with the highest (DPS on our structure)
    // divided by (our time to kill it), aiming to take the structure's incoming damage to ZERO, then the
    // next. Re-ranked every decision, so the next threat follows when the first dies.
    public const float HeroHealthPrior=1000f,TrooperHealthPrior=200f;
    public static float TimeToKill(StructureAttacker t,float ownDps)
    {
        float health=t.Health is{} h&&float.IsFinite(h)&&h>0?h:t.Hero?HeroHealthPrior:TrooperHealthPrior;
        return float.IsFinite(ownDps)&&ownDps>0?health/ownDps:float.PositiveInfinity;
    }
    public static float Priority(StructureAttacker t,float ownDps)
    {
        float ttk=TimeToKill(t,ownDps);
        return float.IsFinite(t.DpsOnStructure)&&t.DpsOnStructure>0&&float.IsFinite(ttk)&&ttk>0?t.DpsOnStructure/ttk:0;
    }
    // Purpose: reduce the structure's incoming DPS. USER exit rule: leave only when the bot is under
    // immediate threat of death AND the structure is extremely low.
    public static DefendAssessment DefendStructure(DefendStructureInput x)
    {
        if(!float.IsFinite(x.OwnHealthFraction))return new(false,0,0,0,"OwnHealthUnknown");
        if(!float.IsFinite(x.OwnDps)||x.OwnDps<=0)return new(false,0,0,0,"OwnDpsUnknown");
        float incoming=0,bestPriority=0;uint focus=0;
        foreach(var t in x.Attackers)
        {
            if(!float.IsFinite(t.DpsOnStructure)||t.DpsOnStructure<=0)continue;
            incoming+=t.DpsOnStructure;float priority=Priority(t,x.OwnDps);
            if(priority>bestPriority||priority==bestPriority&&priority>0&&t.Handle<focus){bestPriority=priority;focus=t.Handle;}
        }
        if(focus==0)return new(false,0,0,0,"NothingHittingStructure");
        bool low=x.StructureHealthFraction is{} s&&float.IsFinite(s)&&s<=StructureExtremelyLowFraction;
        if(ImmediateDeathThreat(x.OwnHealthFraction,x.Heroes)&&low)return new(false,0,0,incoming,"ExitImmediateDeathAndStructureExtremelyLow");
        float score=DefendBasisFor(x.Kind,x.Shrine)+incoming*DefendDpsWeight-(1-Math.Clamp(x.OwnHealthFraction,0,1))*3;
        return new(true,score,focus,incoming,x.Kind==SafePositionKind.BaseStructure?x.Shrine?"DefendShrineAbsolute":"DefendBase":"FocusHighestStructureDpsPerTimeToKill");
    }
    // While defence is eligible it outranks every walk-away option (USER: never walk away).
    public static float DefendFloor(float score,float bestWalkAway)
        =>float.IsFinite(bestWalkAway)?MathF.Max(score,bestWalkAway+DefendMargin):score;

    // ---- Fight an enemy I can beat (F; FAB ALWAYS) ----
    public const float FightBasis=10f,DiverBonus=6f,FightEnterRatio=.9f,FightStayRatio=1.1f;
    // A committed fight remembers the enemy HP bar it saw this long (human-observable memory, not a hidden read).
    public const float FightSightMemorySeconds=1f;
    public static LaningAssessment Fight(LaningFightInput x)
    {
        if(!float.IsFinite(x.OwnHealthFraction))return new(false,0,"OwnHealthUnknown");
        if(x.OwnHealthFraction<=TrooperLethalHealthFraction)return new(false,0,"WouldDieAtOnce");
        if(VeryDiveable(x.Heroes))return new(false,0,"VeryDiveable");
        if(x.DestinationInsideEnemyStructureRange&&!x.EnemyInsideOwnStructureRange)return new(false,0,"WouldDiveEnemyStructure");
        if(!float.IsFinite(x.TravelSeconds)||x.TravelSeconds<0)return new(false,0,"InvalidTravel");
        bool diver=x.EnemyInsideOwnStructureRange&&x.OwnHealthFraction>=.25f;
        // Hysteresis (J5, run 106: 76% of fight exits were the option vanishing, not being outscored). Enter while the enemy
        // is below 0.9 x our HP fraction; once committed, stay until it is at or above 1.1 x. Both bars fall mid-fight, so
        // a single 0.9 threshold flickered plan to plan. The score is unchanged: one formula, only the open set is stickier.
        float ratio=x.Committed?FightStayRatio:FightEnterRatio;
        float ours=x.OwnHealthFraction*(x.FocusFire?1+Math.Max(0,x.Heroes.AlliedHeroesNear):1);
        float theirs(float e)=>e*(x.FocusFire?Math.Max(1,x.Heroes.EnemyHeroesNear):1);
        bool weaker=x.EnemyHealthFraction is{} e&&float.IsFinite(e)&&theirs(e)<ours*ratio;
        if(!diver&&!weaker)return new(false,0,x.EnemyHealthFraction is null?"EnemyHealthUnknown":"NotBeatable");
        bool held=x.Committed&&!diver&&!(x.EnemyHealthFraction is{} he&&theirs(he)<ours*FightEnterRatio);
        float score=FightBasis+(diver?DiverBonus:0)-MathF.Log(1+x.TravelSeconds)*.65f-(1-Math.Clamp(x.OwnHealthFraction,0,1))*3;
        return new(true,score,diver?"DiverInsideOwnStructureRange":held?"EnemyWeaker_CommittedStayBand":"EnemyWeaker");
    }
}
